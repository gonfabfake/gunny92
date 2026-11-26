package consortion.view.selfConsortia
{
   import com.pickgliss.events.FrameEvent;
   import com.pickgliss.ui.LayerManager;
   import com.pickgliss.ui.controls.Frame;
   import consortion.data.GuildSkillConfig;
   import ddt.events.GuildTierEvent;
   import ddt.events.PlayerPropertyEvent;
   import ddt.manager.PlayerManager;
   import ddt.manager.SocketManager;
   import flash.display.Sprite;
   import flash.events.MouseEvent;
   import flash.events.TimerEvent;
   import flash.text.TextField;
   import flash.text.TextFormat;
   import flash.text.TextFormatAlign;
   import flash.utils.Timer;

   /** Weekly guild skill: selection is local; activation and state are server-authoritative. */
   public class GuildSkillFrame extends Frame
   {
      private static var _instance:GuildSkillFrame;
      private var _selected:int = 1;
      private var _activeTier:int = 0;
      private var _guildLevel:int = 0;
      private var _contribution:Number = 0;
      private var _active:Boolean = false;
      private var _expires:Date;
      private var _loaded:Boolean = false;
      private var _pending:int = -1;
      private var _guildId:int;
      private var _disposed:Boolean = false;
      private var _message:String = "";
      private var _timeout:Timer;
      private var _clock:Timer;
      private var _status:TextField;
      private var _details:TextField;
      private var _tiers:Array = [];
      private var _activate:Sprite;
      private var _retry:Sprite;
      private var _close:Sprite;

      public static function get isOpen():Boolean { return _instance != null; }
      public static function open():void
      {
         if(_instance != null || PlayerManager.Instance.Self.ConsortiaID <= 0) return;
         _instance = new GuildSkillFrame();
         LayerManager.Instance.addToLayer(_instance,LayerManager.GAME_DYNAMIC_LAYER,true,LayerManager.ALPHA_BLOCKGOUND,true);
         _instance.request(0);
      }
      public function GuildSkillFrame()
      {
         super();
         width = 480; height = 350;
         escEnable = true; disposeChildren = true;
         _guildId = PlayerManager.Instance.Self.ConsortiaID;
         var panel:Sprite = new Sprite();
         panel.graphics.lineStyle(3,0xD2A360);
         panel.graphics.beginFill(0x3B281B);
         panel.graphics.drawRoundRect(2,2,476,346,12,12);
         panel.graphics.endFill();
         panel.graphics.lineStyle(1,0xA77D48);
         panel.graphics.beginFill(0x523B27);
         panel.graphics.drawRoundRect(12,49,456,239,8,8);
         panel.graphics.endFill();
         addToContent(panel);
         var heading:TextField = text(12,13,456,30,21,0xFFE2A2,true,true);
         heading.text = "HABILIDADE SEMANAL DA GUILDA";
         addToContent(heading);
         _status = text(22,59,436,43,13,0xFFE0A3,false);
         addToContent(_status);
         for(var i:int = 1; i <= GuildSkillConfig.MAX_TIER; i++)
         {
            var tab:Sprite = button(23+(i-1)*48,109,44,35,String(i));
            tab.name = String(i);
            tab.addEventListener(MouseEvent.CLICK,onSelect);
            _tiers.push(tab); addToContent(tab);
         }
         _details = text(22,155,436,126,14,0xFFFFFF,false);
         addToContent(_details);
         _activate = button(20,300,170,35,"Ativar habilidade");
         _retry = button(200,300,145,35,"Atualizar estado");
         _close = button(355,300,105,35,"Fechar");
         addToContent(_activate); addToContent(_retry); addToContent(_close);
         _activate.addEventListener(MouseEvent.CLICK,onActivate);
         _retry.addEventListener(MouseEvent.CLICK,onRetry);
         _close.addEventListener(MouseEvent.CLICK,onClose);
         addEventListener(FrameEvent.RESPONSE,onFrameResponse);
         SocketManager.Instance.addEventListener(GuildTierEvent.GUILD_TIER,onGuildTier);
         PlayerManager.Instance.Self.addEventListener(PlayerPropertyEvent.PROPERTY_CHANGE,onPlayerChange);
         _timeout = new Timer(8000,1);
         _timeout.addEventListener(TimerEvent.TIMER_COMPLETE,onTimeout);
         _clock = new Timer(1000);
         _clock.addEventListener(TimerEvent.TIMER,onTick); _clock.start();
         refresh();
      }
      private function maxTier():int { return Math.max(0,Math.min(_guildLevel,GuildSkillConfig.MAX_TIER)); }
      private function sameGuild():Boolean { return _guildId > 0 && PlayerManager.Instance.Self.ConsortiaID == _guildId; }
      private function authorized():Boolean
      {
         var duty:int = PlayerManager.Instance.Self.DutyLevel;
         return sameGuild() && ((duty == 1 || duty == 2) ||
            PlayerManager.Instance.Self.consortiaInfo.ChairmanID == PlayerManager.Instance.Self.ID);
      }
      private function connected():Boolean { return SocketManager.Instance.socket != null && SocketManager.Instance.socket.connected; }
      private function canActivate():Boolean
      {
         return _loaded && _pending == -1 && !_active && _contribution > 0 && authorized() && connected() && GuildSkillConfig.isTierAvailable(_selected,_guildLevel);
      }
      private function request(action:int):void
      {
         if(_disposed || _pending != -1 || !sameGuild()) return;
         if(action == 1 && !canActivate()) return;
         if(!connected()) { _loaded = false; _message = "Sem conexão. Atualize o estado quando reconectar."; refresh(); return; }
         _pending = action;
         _message = action == 1 ? "Solicitando ativação ao servidor..." : "Consultando estado da habilidade...";
         _timeout.reset(); _timeout.start(); refresh();
         try { SocketManager.Instance.out.sendGuildTierRequest(action, action == 1 ? _selected : 1); }
         catch(error:Error) { _timeout.stop(); _pending = -1; _loaded = false; _message = "Falha de comunicação. Atualize o estado."; refresh(); }
      }
      private function onGuildTier(e:GuildTierEvent):void
      {
         if(_disposed || !sameGuild() || e == null) return;
         if(_pending != -1 && e.action != -1 && e.action != _pending) return;
         if(e.guildLevel < 0 || e.tier < 0 || e.tier > GuildSkillConfig.MAX_TIER || isNaN(e.contribution) || (e.active && !GuildSkillConfig.isTierAvailable(e.tier,e.guildLevel)))
         {
            _timeout.stop(); _pending = -1; _loaded = false; _message = "Resposta inválida. Atualize o estado."; refresh(); return;
         }
         var wasActivation:Boolean = _pending == 1;
         _timeout.stop(); _pending = -1;
         _guildLevel = e.guildLevel; _contribution = e.contribution; _active = e.active;
         _activeTier = e.active ? e.tier : 0; _expires = e.date; _loaded = true;
         if(_active) _selected = _activeTier;
         else _selected = Math.max(1,Math.min(_selected,maxTier()));
         if(wasActivation) _message = _active ? "Servidor confirmou a habilidade ativa." : "Ativação não confirmada pelo servidor. Consulte as condições.";
         else _message = "";
         refresh();
      }
      private function onTimeout(e:TimerEvent):void
      {
         var wasActivation:Boolean = _pending == 1;
         _pending = -1; _loaded = false;
         _message = wasActivation ? "Ativação sem confirmação. Atualize antes de tentar novamente." : "Servidor não respondeu. Atualize o estado.";
         refresh();
      }
      private function onPlayerChange(e:PlayerPropertyEvent):void { if(!sameGuild()) dispose(); else refresh(); }
      private function onTick(e:TimerEvent):void { if(!sameGuild()) dispose(); else refresh(); }
      private function onSelect(e:MouseEvent):void
      {
         var tier:int = int(Sprite(e.currentTarget).name);
         if(_loaded && _pending == -1 && !_active && GuildSkillConfig.isTierAvailable(tier,_guildLevel)) { _selected = tier; _message = ""; refresh(); }
      }
      private function onActivate(e:MouseEvent):void { request(1); }
      private function onRetry(e:MouseEvent):void { request(0); }
      private function onClose(e:MouseEvent):void { dispose(); }
      private function onFrameResponse(e:FrameEvent):void { if(e.responseCode == FrameEvent.CLOSE_CLICK || e.responseCode == FrameEvent.ESC_CLICK || e.responseCode == FrameEvent.CANCEL_CLICK) dispose(); }
      private function refresh():void
      {
         if(_disposed) return;
         var limit:int = maxTier();
         var state:String = _message;
         if(state == "")
         {
            if(!_loaded) state = "Aguardando consulta do servidor.";
            else if(_active) state = "Habilidade ativa. Não é possível acumular tiers.";
            else if(limit == 0) state = "Nenhum tier disponível para esta guilda.";
            else if(!authorized()) state = "Somente líder e vice-líder podem ativar.";
            else if(_contribution <= 0) state = "É necessária contribuição positiva.";
            else state = "Selecione um tier disponível e confirme a ativação.";
         }
         _status.text = state;
         for(var i:int = 0; i < _tiers.length; i++)
         {
            var tab:Sprite = _tiers[i] as Sprite;
            var tier:int = i+1;
            tab.mouseEnabled = _loaded && _pending == -1 && !_active && tier <= limit;
            tab.alpha = !_loaded || tier > limit ? 0.38 : 1;
            paint(tab,44,35,tier == _selected ? 0xB27A2E : 0x60462D);
         }
         if(!_loaded) _details.text = "Consulte o servidor para carregar níveis, contribuição e estado real da habilidade.";
         else if(limit == 0) _details.text = "Nível da guilda: " + _guildLevel + "\nNão há tiers disponíveis.";
         else _details.text = "Nível da guilda: " + _guildLevel + "   |   Tier selecionado: " + _selected + " / " + limit +
            "\nContribuição: " + _contribution + "\nHP: +" + GuildSkillConfig.hpPercent(_selected) + "%" +
            "   |   Ataque, Defesa, Agilidade e Sorte: +" + GuildSkillConfig.attributePercent(_selected) + "%" +
            "\nDuração: 7 dias" + (_active ? "   |   Tier ativo: " + _activeTier + "\nExpiração: " + formatDate(_expires) + "\nRestante: " + remaining(_expires) : "\nEstado: inativo");
         enable(_activate,canActivate()); enable(_retry,_pending == -1);
      }
      private function formatDate(value:Date):String { return value == null || isNaN(value.time) ? "não informada" : value.toLocaleString(); }
      private function remaining(value:Date):String
      {
         if(value == null || isNaN(value.time)) return "não informado";
         var s:Number = Math.floor((value.time - new Date().time)/1000);
         if(s <= 0) return "prazo encerrado; atualize o estado";
         return int(s/86400)+"d "+int(s%86400/3600)+"h "+int(s%3600/60)+"min";
      }
      private function enable(b:Sprite,value:Boolean):void { b.mouseEnabled = value; b.alpha = value ? 1 : 0.45; }
      private function text(x:Number,y:Number,w:Number,h:Number,size:int,color:uint,bold:Boolean,center:Boolean=false):TextField
      {
         var t:TextField = new TextField(); var fmt:TextFormat = new TextFormat("_sans",size,color,bold);
         fmt.align = center ? TextFormatAlign.CENTER : TextFormatAlign.LEFT;
         t.defaultTextFormat = fmt; t.x=x; t.y=y; t.width=w; t.height=h;
         t.multiline=true; t.wordWrap=true; t.selectable=false; t.mouseEnabled=false; return t;
      }
      private function paint(b:Sprite,w:Number,h:Number,color:uint):void
      {
         b.graphics.clear(); b.graphics.lineStyle(1,0xD2A360); b.graphics.beginFill(color); b.graphics.drawRoundRect(0,0,w,h,7,7); b.graphics.endFill();
      }
      private function button(x:Number,y:Number,w:Number,h:Number,caption:String):Sprite
      {
         var b:Sprite = new Sprite(); b.x=x; b.y=y; paint(b,w,h,0x77502B);
         var t:TextField = text(2,7,w-4,h-8,13,0xFFF0CB,true,true); t.text=caption; b.addChild(t); b.buttonMode=true; b.mouseChildren=false; return b;
      }
      override public function dispose():void
      {
         if(_disposed) return; _disposed = true;
         if(_instance == this) _instance = null;
         SocketManager.Instance.removeEventListener(GuildTierEvent.GUILD_TIER,onGuildTier);
         PlayerManager.Instance.Self.removeEventListener(PlayerPropertyEvent.PROPERTY_CHANGE,onPlayerChange);
         removeEventListener(FrameEvent.RESPONSE,onFrameResponse);
         for each(var b:Sprite in _tiers) b.removeEventListener(MouseEvent.CLICK,onSelect);
         _activate.removeEventListener(MouseEvent.CLICK,onActivate); _retry.removeEventListener(MouseEvent.CLICK,onRetry); _close.removeEventListener(MouseEvent.CLICK,onClose);
         _timeout.stop(); _timeout.removeEventListener(TimerEvent.TIMER_COMPLETE,onTimeout);
         _clock.stop(); _clock.removeEventListener(TimerEvent.TIMER,onTick);
         super.dispose();
      }
   }
}
