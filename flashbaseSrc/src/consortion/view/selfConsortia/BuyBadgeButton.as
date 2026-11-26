package consortion.view.selfConsortia
{
   import com.pickgliss.ui.ComponentFactory;
   import com.pickgliss.ui.LayerManager;
   import com.pickgliss.ui.ShowTipManager;
   import com.pickgliss.ui.core.Disposeable;
   import com.pickgliss.ui.core.ITipedDisplay;
   import com.pickgliss.utils.ObjectUtils;
   import ddt.manager.PlayerManager;
   import consortion.data.GuildSkillConfig;
   import ddt.manager.MessageTipManager;
   import ddt.manager.SoundManager;
   import ddt.events.CrazyTankSocketEvent;
   import ddt.events.GuildTierEvent;
   import ddt.manager.SocketManager;
   import ddt.utils.PositionUtils;
    import flash.display.Bitmap;
    import flash.display.DisplayObject;
    import flash.display.Sprite;
   import flash.events.MouseEvent;
   import road7th.utils.DateUtils;
   
   public class BuyBadgeButton extends Sprite implements Disposeable, ITipedDisplay
   {
       
      
      private var _bg:Bitmap;
      
      private var _buyBadgeTxt:Bitmap;
      
      private var _badge:consortion.view.selfConsortia.Badge;
      
      private var _badgeID:int = -1;
      private var _loaded:Boolean = false;
      private var _tipStyle:String = "ddt.view.tips.OneLineTip";
      private var _tier:int = 0;
      private var _guildLevel:int = 0;
      private var _active:Boolean = false;
      private var _expiresAt:Date;
      
      public function BuyBadgeButton()
      {
         super();
         this.initView();
         this.addEvent();
      }
      
      private function onClick(param1:MouseEvent) : void
      {
         var _loc2_:BadgeShopFrame = null;
         if(PlayerManager.Instance.Self.ConsortiaID <= 0) return;
          if(param1.shiftKey && PlayerManager.Instance.Self.consortiaInfo.ChairmanID == PlayerManager.Instance.Self.ID)
          {
            SoundManager.instance.playButtonSound();
            _loc2_ = ComponentFactory.Instance.creatComponentByStylename("consortion.badgeShopFrame");
             LayerManager.Instance.addToLayer(_loc2_,LayerManager.GAME_DYNAMIC_LAYER,true,LayerManager.ALPHA_BLOCKGOUND,true);
             return;
          }
          SoundManager.instance.playButtonSound();
          GuildSkillFrame.open();
      }
      
      private function onMouseOver(param1:MouseEvent) : void
      {
         filters = ComponentFactory.Instance.creatFilters("lightFilter");
      }
      
      private function onMouseOut(param1:MouseEvent) : void
      {
         filters = [];
      }
      
      private function initView() : void
      {
         buttonMode = true;
         this._bg = ComponentFactory.Instance.creatBitmap("asset.consortion.buyBadgeBtnBg");
         this._buyBadgeTxt = ComponentFactory.Instance.creatBitmap("asset.consortion.buyBadgeBtnTxt");
         this._badge = new consortion.view.selfConsortia.Badge(Badge.LARGE);
         addChild(this._bg);
         addChild(this._buyBadgeTxt);
          addChild(this._badge);
          PositionUtils.setPos(this._badge,"consortiaBadgeBtn.badge.pos");
          mouseChildren = false;
          ShowTipManager.Instance.addTip(this);
          SocketManager.Instance.addEventListener(CrazyTankSocketEvent.GUILD_TIER, onGuildTier);
          if (PlayerManager.Instance.Self.ConsortiaID > 0 && SocketManager.Instance.socket != null && SocketManager.Instance.socket.connected && !GuildSkillFrame.isOpen) SocketManager.Instance.out.sendGuildTierRequest(0, 1);
      }
      
      private function addEvent() : void
      {
         addEventListener(MouseEvent.CLICK,this.onClick);
         addEventListener(MouseEvent.MOUSE_OVER,this.onMouseOver);
         addEventListener(MouseEvent.MOUSE_OUT,this.onMouseOut);
      }
      
      private function removeEvent() : void
      {
         removeEventListener(MouseEvent.CLICK,this.onClick);
         removeEventListener(MouseEvent.MOUSE_OVER,this.onMouseOver);
         removeEventListener(MouseEvent.MOUSE_OUT,this.onMouseOut);
      }
      
      public function get badgeID() : int
      {
         return this._badgeID;
      }
      
      public function set badgeID(param1:int) : void
      {
         if(this._badgeID == param1)
         {
            return;
         }
         this._badgeID = param1;
         this._buyBadgeTxt.visible = this._badgeID == 0;
         if(PlayerManager.Instance.Self.consortiaInfo.BadgeID > 0)
         {
            this._badge.buyDate = DateUtils.dealWithStringDate(PlayerManager.Instance.Self.consortiaInfo.BadgeBuyTime);
            ShowTipManager.Instance.removeTip(this._badge);
         }
         this._badge.badgeID = param1;
         this._badge.visible = this._badgeID > 0;
      }
      
       public function dispose() : void
      {
          this.removeEvent();
          SocketManager.Instance.removeEventListener(CrazyTankSocketEvent.GUILD_TIER, onGuildTier);
         ShowTipManager.Instance.removeTip(this._badge);
         ShowTipManager.Instance.removeTip(this);
         this._badge.dispose();
         this._badge = null;
         ObjectUtils.disposeObject(this._buyBadgeTxt);
         this._buyBadgeTxt = null;
         ObjectUtils.disposeObject(this._bg);
         this._bg = null;
         if(Boolean(parent))
         {
            parent.removeChild(this);
          }
       }

       public function asDisplayObject() : DisplayObject
       {
          return this;
       }

       public function get tipStyle():String { return this._tipStyle; }
      public function set tipStyle(value:String):void { this._tipStyle = value; }
      private function onGuildTier(e:GuildTierEvent):void
      {
         if(e == null || e.guildLevel < 0 || e.tier < 0 || e.tier > GuildSkillConfig.MAX_TIER || (e.active && !GuildSkillConfig.isTierAvailable(e.tier,e.guildLevel))) return;
         _loaded = true;
         _tier = e.tier; _guildLevel = e.guildLevel; _active = e.active; _expiresAt = e.date;
      }
      public function get tipData():Object
      {
         if(!_loaded) return "Habilidade semanal: clique para consultar os tiers.";
         if(!_active) return "Habilidade semanal inativa. Clique para consultar ou ativar.";
         var expiry:String = _expiresAt == null ? "N/A" : _expiresAt.toLocaleString();
         var seconds:Number = _expiresAt == null ? 0 : Math.max(0, (_expiresAt.time - new Date().time) / 1000);
         var remaining:String = _expiresAt == null ? "N/A" : Math.floor(seconds / 86400) + "d " + Math.floor((seconds % 86400) / 3600) + "h";
         return "Habilidade semanal da guilda\nTier: " + _tier + " / nível " + _guildLevel +
            "\nHP: " + GuildSkillConfig.hpPercent(_tier) + "% | Ataque/Defesa/Agilidade/Sorte: " + GuildSkillConfig.attributePercent(_tier) + "%" +
            "\nExpira: " + expiry + "\nTempo restante: " + remaining + (seconds <= 0 ? "\nConsulte o servidor para atualizar." : "");
      }
      public function set tipData(value:Object):void { }
      public function get tipDirctions():String { return "7,6,5"; }
      public function set tipDirctions(value:String):void { }
      public function get tipGapH():int { return 5; }
      public function set tipGapH(value:int):void { }
      public function get tipGapV():int { return 5; }
      public function set tipGapV(value:int):void { }
      public function set showTip(value:Boolean):void
      {
         if (value) ShowTipManager.Instance.addTip(this); else ShowTipManager.Instance.removeTip(this);
      }
   }
}
