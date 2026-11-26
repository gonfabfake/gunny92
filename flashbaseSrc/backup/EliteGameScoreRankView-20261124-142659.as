package eliteGame.view
{
   import com.pickgliss.ui.ComponentFactory;
   import com.pickgliss.ui.controls.SelectedButtonGroup;
   import com.pickgliss.ui.controls.SelectedCheckButton;
   import com.pickgliss.ui.controls.SimpleBitmapButton;
   import com.pickgliss.ui.controls.container.VBox;
   import com.pickgliss.ui.core.Disposeable;
   import com.pickgliss.ui.image.CloneImage;
   import com.pickgliss.ui.image.ScaleBitmapImage;
   import com.pickgliss.ui.text.FilterFrameText;
   import com.pickgliss.utils.ObjectUtils;
   import ddt.manager.LanguageMgr;
   import ddt.manager.PlayerManager;
   import ddt.manager.SoundManager;
   import ddt.utils.PositionUtils;
   import eliteGame.EliteGameController;
   import eliteGame.EliteGameEvent;
   import eliteGame.info.EliteGameAllScoreRankInfo;
   import eliteGame.info.EliteGameScroeRankInfo;
   import flash.display.Bitmap;
   import flash.display.Sprite;
   import flash.events.Event;
   import flash.events.MouseEvent;

   public class EliteGameScoreRankView extends Sprite implements Disposeable
   {
      private var _betweenBtnGroup:SelectedButtonGroup;
      private var _buttons:Array;
      private var _visualRange:int = -1;

      private var _bg1:ScaleBitmapImage;
      private var _bg2:ScaleBitmapImage;
      private var _bg3:ScaleBitmapImage;
      private var _bg4:ScaleBitmapImage;
      private var _rankBmp:Bitmap;
      private var _nameBmp:Bitmap;
      private var _scoreBmp:Bitmap;
      private var _myRank:Bitmap;
      private var _myScore:Bitmap;
      private var _mySRBG1:Bitmap;
      private var _mySRBG2:Bitmap;
      private var _myRankText:FilterFrameText;
      private var _myScoreText:FilterFrameText;
      private var _nextPage:SimpleBitmapButton;
      private var _prePage:SimpleBitmapButton;
      private var _pageTextBG:ScaleBitmapImage;
      private var _pageText:FilterFrameText;
      private var _updateTimeText:FilterFrameText;
      private var _gridBG:CloneImage;
      private var _vbox:VBox;
      private var _items:Vector.<eliteGame.view.EliteGameScoreRankItem>;
      private var _allInfo:EliteGameAllScoreRankInfo;
      private var _list:Vector.<EliteGameScroeRankInfo>;
      private var _totalPage:int = 1;
      private var _currentPage:int;

      public function EliteGameScoreRankView()
      {
         super();
         this.initView();
         this.initEvent();
      }

      public function get currentPage() : int { return this._currentPage; }

      public function set currentPage(param1:int) : void
      {
         this._currentPage = param1;
         this._pageText.text = this._currentPage.toString();
         this._prePage.enable = this._currentPage > 1;
         this._nextPage.enable = this._currentPage < this._totalPage;
      }

      private function initView() : void
      {
         this._bg1 = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.bg1");
         this._bg2 = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.bg2");
         this._bg3 = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.bg3");
         this._bg4 = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.bg4");
         this._rankBmp = ComponentFactory.Instance.creatBitmap("EliteGame.scoreRank.rankBmp");
         this._nameBmp = ComponentFactory.Instance.creatBitmap("EliteGame.scoreRank.nameBmp");
         this._scoreBmp = ComponentFactory.Instance.creatBitmap("EliteGame.scoreRank.scorebmp");
         this._myRank = ComponentFactory.Instance.creatBitmap("EliteGame.scoreRank.myRank");
         this._myScore = ComponentFactory.Instance.creatBitmap("EliteGame.scoreRank.scoretitle");
         this._mySRBG1 = ComponentFactory.Instance.creatBitmap("EliteGame.scoreRank.mySRBG");
         this._mySRBG2 = ComponentFactory.Instance.creatBitmap("EliteGame.scoreRank.mySRBG");
         this._myRankText = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.rankAndScoreTxt");
         this._myScoreText = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.rankAndScoreTxt");
         this._nextPage = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.nextBtn");
         this._prePage = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.preBtn");
         this._pageTextBG = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.pageTextBG");
         this._pageText = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.pageText");
         this._updateTimeText = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.updateTimeTxt");
         this._gridBG = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreRankView.GridBG");
         this._vbox = ComponentFactory.Instance.creatComponentByStylename("eliteGame.scoreItem.vbox");
         addChild(this._bg1);
         addChild(this._bg2);
         addChild(this._bg3);
         addChild(this._bg4);
         addChild(this._rankBmp);
         addChild(this._nameBmp);
         addChild(this._scoreBmp);
         addChild(this._myRank);
         addChild(this._myScore);
         addChild(this._mySRBG1);
         addChild(this._mySRBG2);
         addChild(this._myRankText);
         addChild(this._myScoreText);
         addChild(this._nextPage);
         addChild(this._prePage);
         addChild(this._pageTextBG);
         addChild(this._pageText);
         addChild(this._updateTimeText);
         addChild(this._gridBG);
         addChild(this._vbox);

         this._betweenBtnGroup = new SelectedButtonGroup();
         this._buttons = [];
          var styleNames:Array = [
             "eliteGame.between20_30Btn",
             "eliteGame.between31_40Btn",
             "eliteGame.between41_50Btn",
             "eliteGame.between51_60Btn",
             "eliteGame.between61_70Btn"
          ];
          var labels:Array = [
             "Nv. 20–30",
             "Nv. 31–40",
             "Nv. 41–50",
             "Nv. 51–60",
             "Nv. 61–70"
          ];
          for(var i:int = 0; i < 5; i++)
          {
             var btn:SelectedCheckButton = ComponentFactory.Instance.creatComponentByStylename(styleNames[i]);
             btn.text = labels[i];
             this._buttons.push({btn: btn, cat: i});
             this._betweenBtnGroup.addSelectItem(btn);
             addChild(btn);
          }

          PositionUtils.setPos(this._mySRBG1,"eliteGame.scoreRank.myRankbg.pos");
          PositionUtils.setPos(this._mySRBG2,"eliteGame.scoreRank.myscroebg.pos");
          PositionUtils.setPos(this._myRankText,"eliteGame.scoreRank.myRankText.pos");
          PositionUtils.setPos(this._myScoreText,"eliteGame.scoreRank.myScoreText.pos");
           this._myRankText.text = EliteGameController.Instance.Model.selfRank.toString();
           this._myScoreText.text = EliteGameController.Instance.Model.selfScore.toString();
           this.centerSelfRankScore();
           this.layoutCategoryButtons();

         this._visualRange = EliteGameController.Instance.getCategoryIndexForGrade(PlayerManager.Instance.Self == null ? -1 : PlayerManager.Instance.Self.Grade);
         if(this._buttons.length > 0)
         {
            var sel:int = 0;
            for(var j:int = 0; j < this._buttons.length; j++)
            {
               if(this._buttons[j].cat == this._visualRange) { sel = j; break; }
            }
            this._betweenBtnGroup.selectIndex = sel;
         }

         this._allInfo = EliteGameController.Instance.Model.scoreRankInfo;
         this.currentPage = 1;
         if(Boolean(this._allInfo))
         {
            this._updateTimeText.text = LanguageMgr.GetTranslation("tank.tofflist.view.lastUpdateTime") + this._allInfo.lassUpdateTime;
         }
          if(this._buttons.length > 0) this.showCurrentCat();
       }

        private function layoutCategoryButtons() : void
        {
            var gap:Number = 6;
            var margin:Number = 12;
            var contentLeft:Number = this._bg1.x + margin;
            var contentRight:Number = this._bg1.x + (_bg1.width > 0 ? this._bg1.width : this.width) - margin;
            var contentWidth:Number = Math.max(0,contentRight - contentLeft);
            var buttonWidth:Number = Math.max(1,(contentWidth - gap * 4) / 5);
            var height:Number = 0;
            for each(var buttonData:Object in this._buttons)
            {
               height = Math.max(height,buttonData.btn.height);
            }
            height = Math.max(1,height);
            var categoryY:Number = Math.max(this._mySRBG1.y + this._mySRBG1.height,
               this._mySRBG2.y + this._mySRBG2.height) + gap;
            var tableTop:Number = Math.min(this._rankBmp.y,this._nameBmp.y,this._scoreBmp.y);
            if(tableTop > 0)
            {
              categoryY = Math.min(categoryY,tableTop - margin - height);
           }
           categoryY = Math.max(0,Math.min(categoryY,this._bg1.height - margin - height));
           for(var i:int = 0; i < this._buttons.length; i++)
           {
              var btn:SelectedCheckButton = this._buttons[i].btn;
              btn.width = buttonWidth;
              btn.x = contentLeft + i * (buttonWidth + gap);
              btn.y = categoryY + (height - btn.height) / 2;
            }
        }

       private function centerSelfRankScore() : void
       {
          this._myRankText.x = this._mySRBG1.x + (this._mySRBG1.width - this._myRankText.width) / 2;
          this._myScoreText.x = this._mySRBG2.x + (this._mySRBG2.width - this._myScoreText.width) / 2;
       }

      private function initEvent() : void
      {
         this._prePage.addEventListener(MouseEvent.CLICK,this.__prePageHandler);
         this._nextPage.addEventListener(MouseEvent.CLICK,this.__nextPagehandler);
         this._betweenBtnGroup.addEventListener(Event.CHANGE,this.__betweenChangeHandler);
         EliteGameController.Instance.Model.addEventListener(EliteGameEvent.SCORERANK_DATAREADY,this.__dataReady);
         EliteGameController.Instance.Model.addEventListener(EliteGameEvent.SELF_RANK_SCORE_READY,this.__selfRankReady);
      }

      private function removeEvent() : void
      {
         this._prePage.removeEventListener(MouseEvent.CLICK,this.__prePageHandler);
         this._nextPage.removeEventListener(MouseEvent.CLICK,this.__nextPagehandler);
         this._betweenBtnGroup.removeEventListener(Event.CHANGE,this.__betweenChangeHandler);
         EliteGameController.Instance.Model.removeEventListener(EliteGameEvent.SCORERANK_DATAREADY,this.__dataReady);
         EliteGameController.Instance.Model.removeEventListener(EliteGameEvent.SELF_RANK_SCORE_READY,this.__selfRankReady);
      }

       private function __selfRankReady(param1:EliteGameEvent) : void
       {
          this._myRankText.text = EliteGameController.Instance.Model.selfRank.toString();
          this._myScoreText.text = EliteGameController.Instance.Model.selfScore.toString();
          this.centerSelfRankScore();
       }

      private function __prePageHandler(param1:MouseEvent) : void
      {
         SoundManager.instance.play("008");
         this.setPage(this.currentPage - 1);
      }

      private function __nextPagehandler(param1:MouseEvent) : void
      {
         SoundManager.instance.play("008");
         this.setPage(this.currentPage + 1);
      }

      protected function __dataReady(param1:Event) : void
      {
         this._allInfo = EliteGameController.Instance.Model.scoreRankInfo;
         if(this._allInfo == null) return;
         this._updateTimeText.text = LanguageMgr.GetTranslation("tank.tofflist.view.lastUpdateTime") + this._allInfo.lassUpdateTime;
         this.showCurrentCat();
      }

      protected function __betweenChangeHandler(param1:Event) : void
      {
         SoundManager.instance.play("008");
         this.showCurrentCat();
      }

      private function getSelectedCat():int
      {
         if(this._buttons.length == 0) return this._visualRange;
         var idx:int = this._betweenBtnGroup.selectIndex;
         if(idx >= 0 && idx < this._buttons.length) return this._buttons[idx].cat;
         return this._visualRange;
      }

      private function showCurrentCat() : void
      {
         var cat:int = this.getSelectedCat();
         if(this._allInfo == null) { this.setTypeData(null); this.setPage(1); return; }
         if(cat == 0) this.setTypeData(this._allInfo.rank20_30);
         else if(cat == 1) this.setTypeData(this._allInfo.rank31_40);
         else if(cat == 2) this.setTypeData(this._allInfo.rank41_50);
         else if(cat == 3) this.setTypeData(this._allInfo.rank51_60);
         else if(cat == 4) this.setTypeData(this._allInfo.rank61_70);
         else this.setTypeData(null);
         this.setPage(1);
      }

      private function setTypeData(param1:Vector.<EliteGameScroeRankInfo>) : void
      {
         this._list = param1;
         if(this._list == null) this._totalPage = 1;
         else this._totalPage = Math.ceil(this._list.length / 8) == 0 ? int(1) : int(Math.ceil(this._list.length / 8));
      }

      private function setPage(param1:int) : void
      {
         this.currentPage = param1;
         if(Boolean(this._list) && this._list.length > 0)
         {
            var start:int = (param1 - 1) * 8;
            var end:int = param1 * 8 > this._list.length ? int(this._list.length) : int(param1 * 8);
            this.setPageData(this._list.slice(start, end));
         }
         else
         {
            this.setPageData(new Vector.<EliteGameScroeRankInfo>());
         }
      }

      private function setPageData(param1:Vector.<EliteGameScroeRankInfo>) : void
      {
         this.clearItems();
         this._items = new Vector.<EliteGameScoreRankItem>();
         for(var i:int = 0; i < param1.length; i++)
         {
            var item:eliteGame.view.EliteGameScoreRankItem = new eliteGame.view.EliteGameScoreRankItem();
            item.info = param1[i];
            this._vbox.addChild(item);
            this._items.push(item);
         }
      }

      private function clearItems() : void
      {
         if(Boolean(this._items))
         {
            for(var i:int = 0; i < this._items.length; i++)
            {
               if(this._items[i] != null) ObjectUtils.disposeObject(this._items[i]);
            }
         }
         this._items = null;
      }

      public function dispose() : void
      {
         this.removeEvent();
         if(this._buttons != null)
         {
            for(var i:int = 0; i < this._buttons.length; i++)
            {
               if(this._buttons[i] != null && this._buttons[i].btn != null) ObjectUtils.disposeObject(this._buttons[i].btn);
            }
         }
         this._buttons = null;
         if(Boolean(this._bg1)) ObjectUtils.disposeObject(this._bg1);
         this._bg1 = null;
         if(Boolean(this._bg2)) ObjectUtils.disposeObject(this._bg2);
         this._bg2 = null;
         if(Boolean(this._bg3)) ObjectUtils.disposeObject(this._bg3);
         this._bg3 = null;
         if(Boolean(this._bg4)) ObjectUtils.disposeObject(this._bg4);
         this._bg4 = null;
         if(Boolean(this._rankBmp)) ObjectUtils.disposeObject(this._rankBmp);
         this._rankBmp = null;
         if(Boolean(this._nameBmp)) ObjectUtils.disposeObject(this._nameBmp);
         this._nameBmp = null;
         if(Boolean(this._scoreBmp)) ObjectUtils.disposeObject(this._scoreBmp);
         this._scoreBmp = null;
         if(Boolean(this._myRank)) ObjectUtils.disposeObject(this._myRank);
         this._myRank = null;
         if(Boolean(this._myScore)) ObjectUtils.disposeObject(this._myScore);
         this._myScore = null;
         if(Boolean(this._mySRBG1)) ObjectUtils.disposeObject(this._mySRBG1);
         this._mySRBG1 = null;
         if(Boolean(this._mySRBG2)) ObjectUtils.disposeObject(this._mySRBG2);
         this._mySRBG2 = null;
         if(Boolean(this._myRankText)) ObjectUtils.disposeObject(this._myRankText);
         this._myRankText = null;
         if(Boolean(this._myScoreText)) ObjectUtils.disposeObject(this._myScoreText);
         this._myScoreText = null;
         if(Boolean(this._nextPage)) ObjectUtils.disposeObject(this._nextPage);
         this._nextPage = null;
         if(Boolean(this._prePage)) ObjectUtils.disposeObject(this._prePage);
         this._prePage = null;
         if(Boolean(this._pageTextBG)) ObjectUtils.disposeObject(this._pageTextBG);
         this._pageTextBG = null;
         if(Boolean(this._pageText)) ObjectUtils.disposeObject(this._pageText);
         this._pageText = null;
         if(Boolean(this._updateTimeText)) ObjectUtils.disposeObject(this._updateTimeText);
         this._updateTimeText = null;
         if(Boolean(this._gridBG)) ObjectUtils.disposeObject(this._gridBG);
         this._gridBG = null;
         this.clearItems();
         if(Boolean(this._vbox)) ObjectUtils.disposeObject(this._vbox);
         this._vbox = null;
         this._allInfo = null;
         this._list = null;
         if(Boolean(parent)) parent.removeChild(this);
      }
   }
}
