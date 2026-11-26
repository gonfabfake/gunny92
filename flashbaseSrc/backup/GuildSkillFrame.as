package consortion.view.selfConsortia
{
   import com.pickgliss.ui.controls.Frame;
   import ddt.events.CrazyTankSocketEvent;
   import ddt.events.GuildTierEvent;
   import ddt.manager.SocketManager;
   import flash.display.Sprite;
   import flash.events.MouseEvent;
   import flash.text.TextField;
   import flash.text.TextFormat;

   /** Painel AS3 sem assets novos. A autorização final deve ser feita pelo servidor. */
   public class GuildSkillFrame extends Frame
   {
      private var _tier:int = 1;
      private var _guildLevel:int = 1;
      private var _contribution:Number = 0;
      private var _active:Boolean = false;
      private var _endTime:String = "—";
      private var _status:TextField;
      private var _activate:Sprite;
      private var _renew:Sprite;
      private var _details:TextField;

      public function GuildSkillFrame()
      {
         super();
         titleText = "Habilidade da guilda";
         escEnable = true;
         disposeChildren = true;
         _details = text(24, 58, 360, 176, 15);
         _status = text(24, 239, 360, 44, 14);
         _activate = button(24, 300, "Ativar");
         _renew = button(190, 300, "Renovar");
         addToContent(_details);
         addToContent(_status);
         addToContent(_activate);
         addToContent(_renew);
          _activate.addEventListener(MouseEvent.CLICK, onActivate);
          _renew.addEventListener(MouseEvent.CLICK, onRenew);
          SocketManager.Instance.addEventListener(CrazyTankSocketEvent.GUILD_TIER, onGuildTier);
          refresh();
          SocketManager.Instance.out.sendGuildTierRequest(0, _tier);
      }

      /** Atualização da tela a partir dos dados conhecidos pelo cliente; guildLevel limita o tier. */
      public function setGuildSkillState(guildLevel:int, contribution:Number, active:Boolean, endDateTime:String, tier:int):void
      {
         _guildLevel = Math.max(1, guildLevel);
         _contribution = contribution;
         _active = active;
         _endTime = endDateTime == null || endDateTime.length == 0 ? "—" : endDateTime;
         _tier = Math.max(1, Math.min(tier, _guildLevel));
         refresh();
      }

      private function refresh():void
      {
         var attrs:int = Math.min(3 * _tier, 12);
         _details.text = "Tier: " + _tier + " / " + _guildLevel + " (máximo pelo nível da guilda)\n" +
            "Efeito: HP +" + _tier + "% | Atributos +" + attrs + "%\n" +
            "Duração até: " + _endTime + "\n" +
            "Custo por tier: Honra 3.000–35.000 | Gold 20.000–80.000";
         _status.text = "Contribuição guilda: " + _contribution + " (necessário: maior que 0)" +
            (_active ? "\nHabilidade ativa — controles temporariamente desabilitados." : "");
         _activate.mouseEnabled = _renew.mouseEnabled = !_active && _contribution > 0;
         _activate.alpha = _renew.alpha = _active || _contribution <= 0 ? 0.45 : 1;
      }

      private function onActivate(e:MouseEvent):void
      {
         if (!_active && _contribution > 0) SocketManager.Instance.out.sendGuildTierRequest(1, _tier);
      }
      private function onRenew(e:MouseEvent):void
      {
         if (!_active && _contribution > 0) SocketManager.Instance.out.sendGuildTierRequest(1, _tier);
      }

      private function onGuildTier(e:GuildTierEvent):void
      {
         var endTime:String = e.date == null ? "—" : e.date.toLocaleString();
         setGuildSkillState(e.guildLevel, e.contribution, e.active, endTime, e.tier);
      }

      private function text(x:Number, y:Number, w:Number, h:Number, size:int):TextField
      {
         var t:TextField = new TextField();
         t.x = x; t.y = y; t.width = w; t.height = h; t.multiline = true; t.wordWrap = true;
         t.selectable = false; t.defaultTextFormat = new TextFormat("Arial", size, 0xFFFFFF);
         return t;
      }
      private function button(x:Number, y:Number, caption:String):Sprite
      {
         var b:Sprite = new Sprite();
         b.x = x; b.y = y; b.graphics.beginFill(0x34495E); b.graphics.drawRoundRect(0, 0, 145, 36, 8, 8); b.graphics.endFill();
         var t:TextField = text(4, 8, 137, 23, 14); t.text = caption; t.setTextFormat(new TextFormat("Arial", 14, 0xFFFFFF, true));
         b.addChild(t); b.buttonMode = true; return b;
      }

      override public function dispose():void
      {
         if (_activate) _activate.removeEventListener(MouseEvent.CLICK, onActivate);
         if (_renew) _renew.removeEventListener(MouseEvent.CLICK, onRenew);
         SocketManager.Instance.removeEventListener(CrazyTankSocketEvent.GUILD_TIER, onGuildTier);
         super.dispose();
         _activate = null; _renew = null; _details = null; _status = null;
      }
   }
}
