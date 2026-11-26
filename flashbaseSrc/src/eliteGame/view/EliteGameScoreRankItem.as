package eliteGame.view
{
   import com.pickgliss.ui.ComponentFactory;
   import com.pickgliss.ui.core.Disposeable;
   import com.pickgliss.ui.image.ScaleFrameImage;
   import com.pickgliss.ui.text.FilterFrameText;
   import com.pickgliss.utils.ObjectUtils;
   import eliteGame.info.EliteGameScroeRankInfo;
   import flash.display.Sprite;
   import flash.text.TextFormat;
   
   public class EliteGameScoreRankItem extends Sprite implements Disposeable
   {
       
      
      private var _topThree:ScaleFrameImage;
      
      private var _rank:FilterFrameText;
      
      private var _name:FilterFrameText;
      
      private var _score:FilterFrameText;
      
      public function EliteGameScoreRankItem()
      {
         super();
         this.initView();
      }
      
      private function initView() : void
      {
         try { this._topThree = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.topThree"); }
         catch(error:Error) { this._topThree = null; }
         this._rank = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreItem.rank");
         this._name = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreItem.name");
         this._score = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreItem.score");
         this._rank.autoSize = "none";
         var rankFormat:TextFormat = this._rank.defaultTextFormat;
         rankFormat.align = "center";
         this._rank.defaultTextFormat = rankFormat;
         this._score.autoSize = "none";
         var scoreFormat:TextFormat = this._score.defaultTextFormat;
         scoreFormat.align = "center";
         this._score.defaultTextFormat = scoreFormat;
         this._name.autoSize = "none";
         this._name.isAutoFitLength = true;
         if(this._score.x > this._name.x)
         {
            this._name.width = Math.max(1,this._score.x - this._name.x - 4);
         }
         if(this._topThree != null) addChild(this._topThree);
         addChild(this._rank);
         addChild(this._name);
         addChild(this._score);
         if(this._topThree != null) this._topThree.visible = false;
      }


      public function set info(param1:EliteGameScroeRankInfo) : void
      {
         if(param1 == null) return;
         this._rank.text = param1.rank + "º";
         this._rank.visible = true;
         if(this._topThree != null)
         {
            this._topThree.visible = false;
            if(param1.rank >= 1 && param1.rank <= 3)
            {
               try
               {
                  this._topThree.setFrame(param1.rank);
                  this._topThree.visible = true;
                  this._rank.visible = false;
               }
               catch(error:Error) { this._topThree.visible = false; }
            }
         }
         this._name.text = param1.nickName;
         this._score.text = param1.scroe.toString();
      }
      
      public function dispose() : void
      {
         if(Boolean(this._rank))
         {
            ObjectUtils.disposeObject(this._rank);
         }
         this._rank = null;
         if(Boolean(this._name))
         {
            ObjectUtils.disposeObject(this._name);
         }
         this._name = null;
         if(Boolean(this._score))
         {
            ObjectUtils.disposeObject(this._score);
         }
         this._score = null;
         if(Boolean(this._topThree))
         {
            ObjectUtils.disposeObject(this._topThree);
         }
         this._topThree = null;
         if(Boolean(parent))
         {
            parent.removeChild(this);
         }
      }
   }
}
