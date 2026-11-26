package consortion.view.selfConsortia
{
   import com.pickgliss.ui.controls.Frame;
   import ddt.events.CrazyTankSocketEvent;
   import ddt.events.GuildTierEvent;
   import ddt.manager.SocketManager;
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
       private var _endTime:String = "N/A";
      private var _status:TextField;
       private var _activate:Sprite;
        private var _deactivate:Sprite;
       private var _details:TextField;
       private var _previous:Sprite;
       private var _next:Sprite;

      public function GuildSkillFrame()
      {
         super();
         titleText = "Habilidade da guilda";
         escEnable = true;
         disposeChildren = true;
          _details = text(24, 58, 360, 190, 15);
          _status = text(24, 252, 360, 44, 14);
          _previous = button(24, 300, "Tier anterior");
           _next = button(190, 300, "Proximo tier");
           _activate = button(24, 342, "Ativar");
           _deactivate = button(190, 342, "Desativar");
           addToContent(_details);
          addToContent(_status);
          addToContent(_previous);
          addToContent(_next);
          addToContent(_activate);
          addToContent(_deactivate);
            _activate.addEventListener(MouseEvent.CLICK, onActivate);
            _deactivate.addEventListener(MouseEvent.CLICK, onDeactivate);
           _previous.addEventListener(MouseEvent.CLICK, onPrevious);
           _next.addEventListener(MouseEvent.CLICK, onNext);
          SocketManager.Instance.addEventListener(CrazyTankSocketEvent.GUILD_TIER, onGuildTier);
          refresh();
          SocketManager.Instance.out.sendGuildTierRequest(0, 1);
      }

      /** Atualizacao da tela a partir dos dados conhecidos pelo cliente; guildLevel limita o tier. */
      public function setGuildSkillState(guildLevel:int, contribution:Number, active:Boolean, endDateTime:String, tier:int):void
      {
         _guildLevel = Math.max(1, guildLevel);
         _contribution = contribution;
         _active = active;
          _endTime = endDateTime == null || endDateTime.length == 0 || endDateTime == "N/A" ? "N/A" : endDateTime;
          _tier = Math.max(1, Math.min(tier, Math.min(_guildLevel, 9)));
         refresh();
      }

      private function refresh():void
      {
            _details.text = "Tier: " + _tier + " / " + _guildLevel + " (maximo pelo nivel da guilda)\n" +
                "Efeito: HP +" + GuildSkillConfig.hpPercent(_tier) + "%; Ataque/Defesa/Agilidade/Sorte +" + GuildSkillConfig.attributePercent(_tier) + "%\n" +
                "Custo: " + (GuildSkillConfig.COSTS_CONFIGURED ? "configurado pelo servidor" : "indisponivel: tabela oficial pendente") + "\n" +
                "Duracao: 7 dias (estado: " + (_active ? "ativo" : "inativo") + ")\n" +
               "Duracao ate: " + _endTime;
           _status.text = "RichesOffer da guilda: " + _contribution +
               (_active ? "\nHabilidade ativa; controles temporariamente desabilitados. Desativacao bloqueada: protocolo inexistente." : (_contribution > 0 ? "\nContribuicao positiva permite a ativacao." : "\nAtivacao disponivel somente com contribuicao positiva."));
            // O servidor valida custos e permissao; nao bloquear a solicitacao no cliente
            // enquanto a tabela de custos local nao estiver disponivel.
             _activate.mouseEnabled = !_active && _contribution > 0 && GuildSkillConfig.isTierAvailable(_tier, _guildLevel);
           _activate.alpha = _activate.mouseEnabled ? 1 : 0.45;
           // O protocolo existente nao possui comando de desativacao. O controle fica visivel,
           // mas bloqueado, sem inventar uma action ou alterar o servidor.
           _deactivate.mouseEnabled = false;
           _deactivate.alpha = 0.45;
          _previous.mouseEnabled = _tier > 1 && !_active;
          _previous.alpha = _previous.mouseEnabled ? 1 : 0.45;
          _next.mouseEnabled = _tier < Math.min(_guildLevel, 9) && !_active;
          _next.alpha = _next.mouseEnabled ? 1 : 0.45;
      }

      private function onPrevious(e:MouseEvent):void
      {
         if (!_active && _tier > 1) { _tier--; refresh(); }
      }
      private function onNext(e:MouseEvent):void
      {
          if (!_active && _tier < Math.min(_guildLevel, GuildSkillConfig.MAX_TIER)) { _tier++; refresh(); }
      }

       private function onActivate(e:MouseEvent):void
      {
             if (!_active && _contribution > 0 && GuildSkillConfig.isTierAvailable(_tier, _guildLevel))
           {
              dispatchEvent(new GuildSkillEvent(GuildSkillEvent.ACTIVATE, _tier));
              // O protocolo conhecido possui uma unica solicitacao action=1; nao distingue ativar de renovar.
              SocketManager.Instance.out.sendGuildTierRequest(1, _tier);
           }
       }

       private function onDeactivate(e:MouseEvent):void
       {
          // Intencionalmente bloqueado: somente action=0 (consulta) e action=1 (ativar/renovar)
          // existem no contrato de cliente atualmente conhecido.
       }

      private function onGuildTier(e:GuildTierEvent):void
      {
          var endTime:String = e.date == null ? "N/A" : e.date.toLocaleString();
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
           if (_deactivate) _deactivate.removeEventListener(MouseEvent.CLICK, onDeactivate);
          if (_previous) _previous.removeEventListener(MouseEvent.CLICK, onPrevious);
          if (_next) _next.removeEventListener(MouseEvent.CLICK, onNext);
         SocketManager.Instance.removeEventListener(CrazyTankSocketEvent.GUILD_TIER, onGuildTier);
         super.dispose();
          _activate = null; _deactivate = null; _details = null; _status = null; _previous = null; _next = null;
      }
   }
}
