package consortion.view.selfConsortia
{
   import com.pickgliss.events.FrameEvent;
   import com.pickgliss.ui.controls.Frame;
   import ddt.events.CrazyTankSocketEvent;
    import ddt.events.GuildTierEvent;
    import ddt.manager.SocketManager;
    import ddt.manager.PlayerManager;
    import consortion.data.GuildSkillConfig;
   import flash.display.Sprite;
   import flash.events.MouseEvent;
   import flash.text.TextField;
   import flash.text.TextFormat;

   /** Painel AS3 sem assets novos. A autorizacao final deve ser feita pelo servidor. */
   public class GuildSkillFrame extends Frame
   {
      private var _tier:int = 1;
      private var _guildLevel:int = 1;
      private var _contribution:Number = 0;
      private var _active:Boolean = false;
      private var _date:Date;
      private var _hasState:Boolean = false;
      private var _details:TextField;
      private var _status:TextField;
      private var _previous:Sprite;
      private var _next:Sprite;
      private var _activate:Sprite;
      private var _close:Sprite;

      public function GuildSkillFrame()
      {
         super();
         width = 480;
         height = 330;
         titleText = "Habilidades da Guilda";
         escEnable = true;
         disposeChildren = true;

         var panel:Sprite = new Sprite();
         panel.graphics.beginFill(0x202B38, 0.96);
         panel.graphics.lineStyle(1, 0x61758A);
         panel.graphics.drawRoundRect(8, 8, 464, 292, 10, 10);
         panel.graphics.endFill();
         addToContent(panel);

         _details = text(24, 28, 432, 142, 15);
         _status = text(24, 174, 432, 38, 13);
         _previous = button(24, 222, 104, "Tier anterior");
         _next = button(136, 222, 104, "Proximo tier");
         _activate = button(248, 222, 104, "Ativar");
         _close = button(360, 222, 104, "Fechar");
         addToContent(_details);
         addToContent(_status);
         addToContent(_previous);
         addToContent(_next);
         addToContent(_activate);
         addToContent(_close);

         _previous.addEventListener(MouseEvent.CLICK, onPrevious);
         _next.addEventListener(MouseEvent.CLICK, onNext);
         _activate.addEventListener(MouseEvent.CLICK, onActivate);
         _close.addEventListener(MouseEvent.CLICK, onClose);
          addEventListener(FrameEvent.RESPONSE, onFrameResponse);
         SocketManager.Instance.addEventListener(CrazyTankSocketEvent.GUILD_TIER, onGuildTier);
         refresh();
         SocketManager.Instance.out.sendGuildTierRequest(0, 1);
      }

      private function refresh():void
      {
         if (!_hasState)
         {
            _details.text = "Aguardando dados da guilda...";
            _status.text = "Aguardando resposta do servidor.";
         }
         else
         {
            _details.text = "Tier: " + _tier + "\n" +
               "Nivel da guilda: " + _guildLevel + "\n" +
               "Contribuicao: " + _contribution + "\n" +
               "Data: " + formatDate(_date) + "\n" +
               "Tempo restante: " + remaining(_date);
            _status.text = _active
               ? "Habilidade ativa."
               : "Selecione um tier disponivel e ative-o.";
         }

          var maxTier:int = Math.min(_guildLevel, GuildSkillConfig.MAX_TIER);
          var available:Boolean = _hasState && _tier >= GuildSkillConfig.MIN_TIER && _tier <= maxTier;
          _previous.mouseEnabled = available && !_active && _tier > 1;
          _next.mouseEnabled = available && !_active && _tier < maxTier;
          _activate.mouseEnabled = available && !_active && _contribution > 0 &&
             PlayerManager.Instance.Self.DutyLevel <= 2;
         _previous.alpha = _previous.mouseEnabled ? 1 : 0.45;
         _next.alpha = _next.mouseEnabled ? 1 : 0.45;
         _activate.alpha = _activate.mouseEnabled ? 1 : 0.45;
      }

      private function onPrevious(e:MouseEvent):void
      {
         if (_hasState && !_active && _tier > 1)
         {
            requestTier(_tier - 1);
         }
      }

      private function onNext(e:MouseEvent):void
      {
          if (_hasState && !_active && _tier < Math.min(_guildLevel, GuildSkillConfig.MAX_TIER))
         {
            requestTier(_tier + 1);
         }
      }

      private function requestTier(tier:int):void
      {
         _hasState = false;
         _status.text = "Aguardando resposta do servidor.";
         refresh();
         SocketManager.Instance.out.sendGuildTierRequest(0, tier);
      }

       private function onActivate(e:MouseEvent):void
       {
           if (_activate.mouseEnabled && PlayerManager.Instance.Self.DutyLevel <= 2)
         {
            dispatchEvent(new GuildSkillEvent(GuildSkillEvent.ACTIVATE, _tier));
            _status.text = "Ativacao solicitada. Aguardando servidor.";
            SocketManager.Instance.out.sendGuildTierRequest(1, _tier);
         }
      }

      private function onClose(e:MouseEvent):void
      {
         dispatchEvent(new FrameEvent(FrameEvent.CLOSE_CLICK));
      }

       private function onFrameResponse(e:FrameEvent):void
      {
         if (e != null && (e.responseCode == FrameEvent.CLOSE_CLICK ||
            e.responseCode == FrameEvent.ESC_CLICK ||
            e.responseCode == FrameEvent.CANCEL_CLICK))
         {
            dispose();
         }
      }

      private function onGuildTier(e:GuildTierEvent):void
      {
         if (e == null || e.tier < 1 || e.guildLevel < 1 ||
            isNaN(e.contribution) || e.contribution < 0)
         {
            _hasState = false;
            refresh();
            _status.text = "Resposta invalida do servidor.";
            return;
         }
          _tier = Math.max(GuildSkillConfig.MIN_TIER,
             Math.min(e.tier, Math.min(e.guildLevel, GuildSkillConfig.MAX_TIER)));
         _date = e.date;
         _active = e.active;
         _guildLevel = e.guildLevel;
         _contribution = e.contribution;
         _hasState = true;
         refresh();
      }

      private function formatDate(value:Date):String
      {
         if (value == null)
         {
            return "indisponivel";
         }
         return value.getDate() + "/" + (value.getMonth() + 1) + "/" +
            value.getFullYear() + " " + two(value.getHours()) + ":" + two(value.getMinutes());
      }

      private function remaining(value:Date):String
      {
         if (value == null)
         {
            return "indisponivel";
         }
         var seconds:Number = Math.floor((value.time - new Date().time) / 1000);
         if (seconds <= 0)
         {
            return "encerrado";
         }
         var days:int = int(seconds / 86400);
         seconds %= 86400;
         var hours:int = int(seconds / 3600);
         seconds %= 3600;
         var minutes:int = int(seconds / 60);
         return days + "d " + two(hours) + "h " + two(minutes) + "min";
      }

      private function two(value:int):String
      {
         return value < 10 ? "0" + value : String(value);
      }

      private function text(x:Number, y:Number, w:Number, h:Number, size:int):TextField
      {
         var t:TextField = new TextField();
         t.x = x;
         t.y = y;
         t.width = w;
         t.height = h;
         t.multiline = true;
         t.wordWrap = true;
         t.selectable = false;
         t.defaultTextFormat = new TextFormat("Arial", size, 0xFFFFFF);
         return t;
      }

      private function button(x:Number, y:Number, w:Number, caption:String):Sprite
      {
         var b:Sprite = new Sprite();
         b.x = x;
         b.y = y;
         b.graphics.beginFill(0x34495E);
         b.graphics.drawRoundRect(0, 0, w, 36, 8, 8);
         b.graphics.endFill();
         var t:TextField = text(4, 8, w - 8, 23, 12);
         t.text = caption;
         t.setTextFormat(new TextFormat("Arial", 12, 0xFFFFFF, true));
         b.addChild(t);
         b.buttonMode = true;
         return b;
      }

      override public function dispose():void
      {
         if (_previous)
         {
            _previous.removeEventListener(MouseEvent.CLICK, onPrevious);
         }
         if (_next)
         {
            _next.removeEventListener(MouseEvent.CLICK, onNext);
         }
         if (_activate)
         {
            _activate.removeEventListener(MouseEvent.CLICK, onActivate);
         }
         if (_close)
         {
            _close.removeEventListener(MouseEvent.CLICK, onClose);
         }
          removeEventListener(FrameEvent.RESPONSE, onFrameResponse);
         SocketManager.Instance.removeEventListener(CrazyTankSocketEvent.GUILD_TIER, onGuildTier);
         super.dispose();
         _details = null;
         _status = null;
         _previous = null;
         _next = null;
         _activate = null;
         _close = null;
      }
   }
}
