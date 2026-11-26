package battlePass
{
   import com.pickgliss.ui.LayerManager;
   import com.pickgliss.toplevel.StageReferance;
   import ddt.manager.SocketManager;
   import flash.events.Event;
   import flash.events.TimerEvent;
   import flash.utils.Timer;
   import road7th.comm.PackageIn;
   import road7th.comm.PackageOut;

   public final class BattlePassManager
   {
      private static var _instance:BattlePassManager;
      private var _view:BattlePassView;
      private var _swfWindow:BattlePassSwfWindow;
      private var _state:Object;
      private var _pending:int = 0;
      private var _sequence:int = 0;
      private var _pendingPage:int = 0;
      private var _timeout:Timer;
      private var _status:String = "";
      public static const SNAPSHOT:int = 1;
      public static const CLAIM:int = 2;
      public static const BUY:int = 3;
      public static const ACTIVATE:int = 4;
      public static const MISSION:int = 5;

      public static function get instance():BattlePassManager
      {
         if(!_instance) _instance = new BattlePassManager();
         return _instance;
      }
      public function get state():Object { return _state; }
      public function get busy():Boolean { return _pending != 0; }
      public function get status():String { return _status; }
      public function get live():Boolean { return BattlePassConfig.OPCODE > 0 && _state != null && _state.active === true; }
      public function open():void
      {
         if(_swfWindow || !StageReferance.stage) return;
         close();
         _status = "Previa visual externa; servidor pendente";
         _swfWindow = new BattlePassSwfWindow(this);
         try
         {
            LayerManager.Instance.addToLayer(_swfWindow,LayerManager.GAME_TOP_LAYER,false,LayerManager.ALPHA_BLOCKGOUND,false);
            _swfWindow.start();
         }
         catch(error:Error)
         {
            trace("[BATTLEPASS][ERROR] " + error.message);
            close();
         }
      }
      public function close():void
      {
         stopTimeout(); _pending = 0; _state = null;
         if(_swfWindow) { var win:BattlePassSwfWindow = _swfWindow; _swfWindow = null; win.dispose(); }
         if(_view) { var old:BattlePassView = _view; _view = null; old.dispose(); }
      }
      public function onSwfRemoved(window:BattlePassSwfWindow):void
      {
         if(_swfWindow === window) _swfWindow = null;
      }
      public function onRemoved(view:BattlePassView):void
      {
         if(_view === view) { _view = null; _state = null; _pending = 0; stopTimeout(); }
      }
      public function request(action:int,a:int=0,b:int=0,page:int=0):void
      {
         if(!_view || busy || page<0 || page>=20) return;
         if(BattlePassConfig.OPCODE <= 0) { setStatus("Servidor ainda não integrado. Nenhuma operação foi enviada."); return; }
         if(!SocketManager.Instance.isLogin || !SocketManager.Instance.socket.connected) { setStatus("Conexão indisponível."); return; }
         if(action != SNAPSHOT && !live) return;
         if(action == CLAIM && (a < 1 || a > 100 || b < 0 || b >= 7)) return;
         if((action == BUY || action == MISSION) && a <= 0) return;
         if(action < SNAPSHOT || action > MISSION) return;
         try {
            _sequence = _sequence >= 2147483646 ? 1 : _sequence + 1;
            _pending = _sequence;
            _pendingPage = page;
            var packet:PackageOut = new PackageOut(BattlePassConfig.OPCODE);
            packet.writeByte(1); // versão
            packet.writeInt(_pending);
            packet.writeByte(action);
            packet.writeInt(action == SNAPSHOT ? 0 : int(_state.seasonId));
            packet.writeInt(a); packet.writeInt(b); packet.writeByte(page);
            stopTimeout();
            _timeout = new Timer(12000,1);
            _timeout.addEventListener(TimerEvent.TIMER_COMPLETE,onTimeout);
            _timeout.start();
            setStatus("Aguardando confirmação do servidor...");
            SocketManager.Instance.out.sendPackage(packet);
         } catch(e:Error) { stopTimeout(); _pending=0; setStatus("Falha ao enviar. Atualize o passe."); }
      }
      public function receive(packet:PackageIn):void
      {
         if(!_view || !_pending) return;
         try {
            if(packet.readUnsignedByte() != 1) throw new Error("Versão incompatível");
            var seq:int = packet.readInt();
            if(seq != _pending) return;
            var ok:Boolean = packet.readBoolean();
            var message:String = packet.readUTF();
            var raw:String = packet.readUTF();
            if(packet.bytesAvailable != 0 || packet.length > 30000) throw new Error("Pacote inválido");
            var next:Object = JSON.parse(raw);
            if(!valid(next) || int(next.page)!=_pendingPage) throw new Error("Dados inválidos");
            _state = next; stopTimeout(); _pending=0;
            setStatus(message.length ? message.substr(0,180) : (ok ? "Temporada sincronizada." : "Operação recusada."));
         } catch(e:Error) { stopTimeout(); _pending=0; _state=null; setStatus("Resposta incompatível. Atualize o passe."); }
      }
      private function valid(s:Object):Boolean
      {
         if(!s || !(s.seasonId is Number) || int(s.seasonId) < 0 || int(s.seasonId) != s.seasonId) return false;
         if(!(s.active is Boolean) || (s.active && s.seasonId==0) || !(s.elite is Boolean) || !(s.level is Number) || s.level < 1 || s.level > 100 || int(s.level)!=s.level) return false;
         if(!(s.xp is Number) || !(s.nextXp is Number) || s.xp < 0 || s.nextXp < 0 || int(s.xp)!=s.xp || int(s.nextXp)!=s.nextXp || (s.level<100 && (s.nextXp<1 || s.xp>=s.nextXp))) return false;
         if(!(s.title is String) || !(s.ends is String) || !(s.rewards is Array) || !(s.missions is Array) || !(s.shop is Array)) return false;
         if(!(s.page is Number) || s.page<0 || s.page>19 || int(s.page)!=s.page || !(s.elitePrice is Number) || s.elitePrice<0 || int(s.elitePrice)!=s.elitePrice || !(s.eliteCurrency is String) || !(s.canActivate is Boolean)) return false;
         if(s.rewards.length > 35 || s.missions.length > 60 || s.shop.length > 24) return false;
         var keys:Object={}; var o:Object; var key:String;
         for each(o in s.rewards) {
            if(!o || !(o.level is Number) || !(o.track is Number) || o.level<int(s.page)*5+1 || o.level>int(s.page)*5+5 || o.track<0 || o.track>6 || int(o.level)!=o.level || int(o.track)!=o.track || !(o.name is String) || !(o.claimed is Boolean) || !(o.claimable is Boolean)) return false;
            key=o.level+":"+o.track; if(keys[key]) return false; keys[key]=true;
         }
         keys={};
         for each(o in s.missions) {
            if(!o || !(o.id is Number) || o.id<=0 || int(o.id)!=o.id || !(o.name is String) || !(o.progress is Number) || !(o.target is Number) || !(o.xp is Number) || o.progress<0 || o.target<1 || o.xp<0 || int(o.progress)!=o.progress || int(o.target)!=o.target || int(o.xp)!=o.xp || !(o.claimable is Boolean) || !(o.claimed is Boolean)) return false;
            key=String(o.id); if(keys[key]) return false; keys[key]=true;
         }
         keys={}; var ids:Object={};
         for each(o in s.shop) {
            if(!o || !(o.id is Number) || o.id<=0 || int(o.id)!=o.id || !(o.tab is Number) || !(o.slot is Number) || o.tab<0 || o.tab>3 || o.slot<0 || o.slot>5 || int(o.tab)!=o.tab || int(o.slot)!=o.slot || !(o.name is String) || !(o.cost is Number) || o.cost<0 || int(o.cost)!=o.cost || !(o.currency is String) || !(o.available is Boolean)) return false;
            key=o.tab+":"+o.slot; if(keys[key] || ids[String(o.id)]) return false; keys[key]=true; ids[String(o.id)]=true;
         }
         return true;
      }
      private function onTimeout(e:TimerEvent):void { stopTimeout(); _pending=0; _state=null; setStatus("Sem resposta. Atualize antes de tentar novamente."); }
      private function stopTimeout():void { if(_timeout) { _timeout.stop(); _timeout.removeEventListener(TimerEvent.TIMER_COMPLETE,onTimeout); _timeout=null; } }
      private function setStatus(value:String):void { _status=value; if(_view) _view.render(); }
   }
}
