package eliteGame.view
{
   import com.pickgliss.ui.ComponentFactory;
   import com.pickgliss.ui.controls.SimpleBitmapButton;
   import com.pickgliss.ui.core.Disposeable;
   import com.pickgliss.ui.image.ScaleBitmapImage;
   import com.pickgliss.utils.ObjectUtils;
   import ddt.manager.PlayerManager;
   import ddt.manager.SoundManager;
   import eliteGame.EliteGameController;
   import eliteGame.EliteGameEvent;
   import flash.display.Bitmap;
   import flash.display.Sprite;
   import flash.events.Event;
   import flash.events.MouseEvent;
   
   public class EliteGameRuleView extends Sprite implements Disposeable
   {
       
      
      private var _ruleBmp:Bitmap;
      
      private var _btnBG:ScaleBitmapImage;
      
      private var _joinScoreRoom:SimpleBitmapButton;
      
      private var _showRank:SimpleBitmapButton;
      private var _disposed:Boolean = false;
      
      public function EliteGameRuleView()
      {
         super();
         this.initView();
      }
      
      private function initView() : void
      {
         this._ruleBmp = ComponentFactory.Instance.creatBitmap("EliteGame.ruleBmp");
         this._btnBG = ComponentFactory.Instance.creatComponentByStylename("eliteGame.ruleview.btnBG");
         this._joinScoreRoom = ComponentFactory.Instance.creatComponentByStylename("eliteGame.ruleview.joinRoom");
         this._showRank = ComponentFactory.Instance.creatComponentByStylename("eliteGame.ruleview.showRank");
         addChild(this._ruleBmp);
         addChild(this._btnBG);
         addChild(this._joinScoreRoom);
         addChild(this._showRank);
         this._joinScoreRoom.enable = false;
         this.checkState();
         this._joinScoreRoom.addEventListener(MouseEvent.CLICK,this.__joinHandler);
         this._showRank.addEventListener(MouseEvent.CLICK,this.__showHandler);
         EliteGameController.Instance.addEventListener(EliteGameEvent.ELITEGAME_STATE_CHANGE,this.__stateChangeHandler);
      }
      
       private function checkState() : void
       {
            var _loc1_:int = PlayerManager.Instance.Self == null ? -1 : PlayerManager.Instance.Self.Grade;
             this._joinScoreRoom.enable = EliteGameController.Instance.getVisualRangeForGrade(_loc1_) >= 0 && (EliteGameController.Instance.isScorePhaseOpenForGrade(_loc1_) || EliteGameController.Instance.isChampionPhaseOpenForGrade(_loc1_));
        }
      
      protected function __stateChangeHandler(param1:Event) : void
      {
         this.checkState();
      }
      
      protected function __showHandler(param1:MouseEvent) : void
      {
         SoundManager.instance.play("008");
         EliteGameController.Instance.alertPaarungFrame();
      }
      
      protected function __joinHandler(param1:MouseEvent) : void
      {
         SoundManager.instance.play("008");
         EliteGameController.Instance.joinEliteGame();
      }
      
      public function dispose() : void
      {
         if(this._disposed) return;
         this._disposed = true;
         this._joinScoreRoom.removeEventListener(MouseEvent.CLICK,this.__joinHandler);
         this._showRank.removeEventListener(MouseEvent.CLICK,this.__showHandler);
         EliteGameController.Instance.removeEventListener(EliteGameEvent.ELITEGAME_STATE_CHANGE,this.__stateChangeHandler);
         if(Boolean(this._ruleBmp))
         {
            ObjectUtils.disposeObject(this._ruleBmp);
         }
         this._ruleBmp = null;
         if(Boolean(this._btnBG))
         {
            ObjectUtils.disposeObject(this._btnBG);
         }
         this._btnBG = null;
         if(Boolean(this._joinScoreRoom))
         {
            ObjectUtils.disposeObject(this._joinScoreRoom);
         }
         this._joinScoreRoom = null;
         if(Boolean(this._showRank))
         {
            ObjectUtils.disposeObject(this._showRank);
         }
         this._showRank = null;
         if(Boolean(parent))
         {
            parent.removeChild(this);
         }
      }
   }
}
