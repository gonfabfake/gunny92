package consortion.view.selfConsortia
{
   import ddt.manager.hotreload.HotReloadManager;
   import com.pickgliss.ui.ComponentFactory;
   import com.pickgliss.ui.core.Disposeable;
   import consortionBattle.ConsortiaBattleManager;
   import ddt.manager.GameInSocketOut;
   import ddt.manager.LanguageMgr;
   import ddt.manager.MessageTipManager;
   import ddt.manager.PlayerManager;
   import ddt.manager.SoundManager;
   import flash.display.Bitmap;
   import flash.display.Sprite;
   import flash.events.Event;
   import flash.events.MouseEvent;

   public class ConsortiaBattleGuildButton extends Sprite implements Disposeable
   {
      private static const ICON_CLASS:String = "asset.building.cfguilda";
      private var _icon:Bitmap;
      private var _enabledState:Boolean = false;

      public function ConsortiaBattleGuildButton()
      {
         super();
         buttonMode = true;
         mouseChildren = false;
         initView();
         HotReloadManager.instance.addEventListener(HotReloadManager.UPDATED,onHotReload,false,0,true);
         addEventListener(MouseEvent.CLICK,onClick);
         addEventListener(MouseEvent.MOUSE_OVER,onMouseOver);
         addEventListener(MouseEvent.MOUSE_OUT,onMouseOut);
         addEventListener(MouseEvent.MOUSE_DOWN,onMouseDown);
         addEventListener(MouseEvent.MOUSE_UP,onMouseUp);
         addEventListener(Event.ENTER_FRAME,onEnterFrame);
         refreshEnabled();
      }

      private function initView():void
      {
         try
         {
            _icon = ComponentFactory.Instance.creatBitmap(ICON_CLASS);
            addChild(_icon);
         }
         catch(error:Error)
         {
            trace("[CONSORTIA_BATTLE][GUILD_BUTTON] asset=" + ICON_CLASS + " erro=" + error.message);
         }
      }

      private function onHotReload(e:Event):void
      {
         if(HotReloadManager.instance.lastModule != "guild" || _icon) return;
         initView();
      }

      private function onEnterFrame(e:Event):void
      {
         refreshEnabled();
      }

      private function refreshEnabled():void
      {
         var value:Boolean = PlayerManager.Instance.Self.ConsortiaID > 0 &&
            ConsortiaBattleManager.instance.isCanEnter;
         if(value == _enabledState)
         {
            return;
         }
         _enabledState = value;
         mouseEnabled = value;
         filters = value ? null : ComponentFactory.Instance.creatFilters("grayFilter");
         alpha = value ? 1 : 0.65;
      }

      private function onMouseOver(e:MouseEvent):void
      {
         if(_enabledState)
         {
            filters = ComponentFactory.Instance.creatFilters("lightFilter");
         }
      }

      private function onMouseOut(e:MouseEvent):void
      {
         if(_enabledState)
         {
            filters = null;
         }
      }

      private function onMouseDown(e:MouseEvent):void
      {
         if(_enabledState)
         {
            alpha = 0.8;
         }
      }

      private function onMouseUp(e:MouseEvent):void
      {
         if(_enabledState)
         {
            alpha = 1;
         }
      }

      private function onClick(e:MouseEvent):void
      {
         if(!_enabledState)
         {
            return;
         }
         SoundManager.instance.play("008");
         if(ConsortiaBattleManager.instance.isCanEnter)
         {
            GameInSocketOut.sendSingleRoomBegin(4);
         }
         else if(PlayerManager.Instance.Self.ConsortiaID != 0)
         {
            MessageTipManager.getInstance().show(LanguageMgr.GetTranslation("ddt.consortiaBattle.cannotEnterTxt"));
         }
         else
         {
            MessageTipManager.getInstance().show(LanguageMgr.GetTranslation("ddt.consortiaBattle.cannotEnterTxt2"));
         }
      }

      public function dispose():void
      {
         HotReloadManager.instance.removeEventListener(HotReloadManager.UPDATED,onHotReload);
         removeEventListener(Event.ENTER_FRAME,onEnterFrame);
         removeEventListener(MouseEvent.CLICK,onClick);
         removeEventListener(MouseEvent.MOUSE_OVER,onMouseOver);
         removeEventListener(MouseEvent.MOUSE_OUT,onMouseOut);
         removeEventListener(MouseEvent.MOUSE_DOWN,onMouseDown);
         removeEventListener(MouseEvent.MOUSE_UP,onMouseUp);
         if(_icon)
         {
            _icon.bitmapData = null;
            _icon = null;
         }
         while(numChildren > 0)
         {
            removeChildAt(numChildren - 1);
         }
         if(parent)
         {
            parent.removeChild(this);
         }
      }
   }
}
