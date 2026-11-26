package eliteGame.view
{
   import com.pickgliss.ui.ComponentFactory;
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
      private var _tabs:EliteGameCategoryTabs;
      private var _disposed:Boolean = false;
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
         setChildIndex(this._updateTimeText,numChildren - 1);

         this._tabs = new EliteGameCategoryTabs();
         addChild(this._tabs);

          PositionUtils.setPos(this._mySRBG1,"eliteGame.scoreRank.myRankbg.pos");
          PositionUtils.setPos(this._mySRBG2,"eliteGame.scoreRank.myscroebg.pos");
          PositionUtils.setPos(this._myRankText,"eliteGame.scoreRank.myRankText.pos");
          PositionUtils.setPos(this._myScoreText,"eliteGame.scoreRank.myScoreText.pos");
         this.__selfRankReady(null);
         this.layoutCategoryButtons();
         this._visualRange = EliteGameController.Instance.getCategoryIndexForGrade(PlayerManager.Instance.Self == null ? -1 : PlayerManager.Instance.Self.Grade);
         this._tabs.selectedIndex = Math.max(0,this._visualRange);

         this._allInfo = EliteGameController.Instance.Model.scoreRankInfo;
         this.currentPage = 1;
         if(Boolean(this._allInfo))
         {
            this._updateTimeText.text = LanguageMgr.GetTranslation("tank.tofflist.view.lastUpdateTime") + this._allInfo.lassUpdateTime;
         }
         this.showCurrentCat();
         this.updateRankStatus();
        }


      private function layoutCategoryButtons() : void
      {
         var gap:Number = 4;
         var margin:Number = 8;
         var topPadding:Number = 36;
         var bottomPadding:Number = 6;
         var minTopPadding:Number = 6;
         var availableWidth:Number = Math.max(100,this._bg1.width - margin * 2);
         this._tabs.layout(availableWidth,22,gap);
         var tableTop:Number = Math.min(this._rankBmp.y,this._nameBmp.y,this._scoreBmp.y);
         var desiredY:Number = this._bg1.y + topPadding;
         var minY:Number = this._bg1.y + minTopPadding;
         var maxY:Number = tableTop > 0 ? tableTop - this._tabs.height - bottomPadding : desiredY;
         if(maxY < minY)
         {
            maxY = minY;
         }
         this._tabs.x = this._bg1.x + margin;
         this._tabs.y = Math.max(minY,Math.min(desiredY,maxY));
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
         this._tabs.addEventListener(Event.CHANGE,this.__betweenChangeHandler);
         this._updateTimeText.mouseEnabled = true;
         this._updateTimeText.selectable = false;
         this._updateTimeText.addEventListener(MouseEvent.CLICK,this.__retryRank);
         EliteGameController.Instance.Model.addEventListener(EliteGameEvent.RANK_LOAD_STATE_CHANGE,this.__rankStatus);
         EliteGameController.Instance.Model.addEventListener(EliteGameEvent.SCORERANK_DATAREADY,this.__dataReady);
         EliteGameController.Instance.Model.addEventListener(EliteGameEvent.SELF_RANK_SCORE_READY,this.__selfRankReady);
      }

      private function removeEvent() : void
      {
         this._prePage.removeEventListener(MouseEvent.CLICK,this.__prePageHandler);
         this._nextPage.removeEventListener(MouseEvent.CLICK,this.__nextPagehandler);
         this._tabs.removeEventListener(Event.CHANGE,this.__betweenChangeHandler);
         this._updateTimeText.removeEventListener(MouseEvent.CLICK,this.__retryRank);
         EliteGameController.Instance.Model.removeEventListener(EliteGameEvent.RANK_LOAD_STATE_CHANGE,this.__rankStatus);
         EliteGameController.Instance.Model.removeEventListener(EliteGameEvent.SCORERANK_DATAREADY,this.__dataReady);
         EliteGameController.Instance.Model.removeEventListener(EliteGameEvent.SELF_RANK_SCORE_READY,this.__selfRankReady);
      }


      private function __selfRankReady(param1:EliteGameEvent) : void
      {
         var model:eliteGame.EliteGameModel = EliteGameController.Instance.Model;
         this._myRankText.text = model.selfRankLoaded && model.selfRank > 0 ? model.selfRank.toString() : "--";
         this._myScoreText.text = model.selfRankLoaded ? model.selfScore.toString() : "--";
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
         this.showCurrentCat();
         this.updateRankStatus();
      }

      private function __rankStatus(event:Event) : void { this.updateRankStatus(); }

      private function __retryRank(event:MouseEvent) : void
      {
         EliteGameController.Instance.refreshPlayerState();
         EliteGameController.Instance.getScoreRankData();
      }

      private function updateRankStatus() : void
      {
         var model:eliteGame.EliteGameModel = EliteGameController.Instance.Model;
         if(model.rankLoadState == "loading") this._updateTimeText.text = "Carregando ranking...";
         else if(model.rankLoadState == "error") this._updateTimeText.text = "Falha no ranking. Clique para tentar novamente.";
         else if(this._allInfo != null && (this._list == null || this._list.length == 0)) this._updateTimeText.text = "Sem classificados nesta categoria. Clique para atualizar.";
         else if(this._allInfo != null) this._updateTimeText.text = LanguageMgr.GetTranslation("tank.tofflist.view.lastUpdateTime") + this._allInfo.lassUpdateTime;
         else this._updateTimeText.text = "Clique para carregar o ranking.";
      }


      protected function __betweenChangeHandler(param1:Event) : void
      {
         SoundManager.instance.play("008");
         this._visualRange = this._tabs.selectedIndex;
         this.showCurrentCat();
         this.updateRankStatus();
      }


      private function getSelectedCat() : int
      {
         return this._tabs == null ? Math.max(0,this._visualRange) : this._tabs.selectedIndex;
      }


      private function showCurrentCat() : void
      {
         this.setTypeData(this._allInfo == null ? null : this._allInfo.listForCategory(this.getSelectedCat()));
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
          param1 = Math.max(1,Math.min(param1,this._totalPage));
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
          if(this._disposed) return;
          this._disposed = true;
          this.removeEvent();
          this._tabs.dispose();
          this._tabs = null;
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
