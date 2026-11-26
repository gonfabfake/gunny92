package eliteGame.view
{
   import bagAndInfo.info.PlayerInfoViewControl;
   import com.pickgliss.events.FrameEvent;
   import com.pickgliss.ui.ComponentFactory;
   import com.pickgliss.ui.controls.Frame;
   import com.pickgliss.utils.ObjectUtils;
   import ddt.data.player.PlayerInfo;
   import ddt.events.PlayerPropertyEvent;
   import ddt.manager.LanguageMgr;
   import ddt.manager.PlayerManager;
   import ddt.manager.SocketManager;
   import ddt.manager.SoundManager;
   import ddt.view.PlayerPortraitView;
   import eliteGame.EliteGameController;
   import eliteGame.EliteGameEvent;
   import eliteGame.EliteGameModel;
   import eliteGame.info.EliteGameTopSixteenInfo;
   import flash.display.Bitmap;
   import flash.events.Event;
   import flash.events.TextEvent;
   import flash.utils.getTimer;
   import road7th.data.DictionaryData;

   public class EliteGamePaarungFrame extends Frame
   {
      private var _tilteBmp:Bitmap;
      private var _bg:Bitmap;
      private var _championBg:Bitmap;
      private var _tip1:Bitmap;
      private var _tip2:Bitmap;
      private var _tip3:Bitmap;
      private var _tip4:Bitmap;

      private var _tabs:EliteGameCategoryTabs;
      private var _disposed:Boolean = false;
      private var _visualRange:int = -1;

      private var _lastRequest:Array = [-10000,-10000,-10000,-10000,-10000];

      private var _texts:Object;
      private var _topSixteen:Vector.<EliteGameTopSixteenInfo>;
      private var _paarungRound:DictionaryData;
      private var _protrait:PlayerPortraitView;
      private var _playerInfo:PlayerInfo;

      public function EliteGamePaarungFrame()
      {
         super();
         this.initView();
      }

      private function initView() : void
      {
         titleText = LanguageMgr.GetTranslation("eliteGame.readyFrame.title");
         this._tilteBmp = ComponentFactory.Instance.creatBitmap("EliteGame.pauungview.title");
         this._bg = ComponentFactory.Instance.creatBitmap("EliteGame.pauungview.BG");
         this._championBg = ComponentFactory.Instance.creatBitmap("EliteGame.pauungview.championBG");
         this._tip1 = ComponentFactory.Instance.creatBitmap("EliteGame.pauungview.16");
         this._tip2 = ComponentFactory.Instance.creatBitmap("EliteGame.pauungview.8");
         this._tip3 = ComponentFactory.Instance.creatBitmap("EliteGame.pauungview.4");
         this._tip4 = ComponentFactory.Instance.creatBitmap("EliteGame.pauungview.2");
         addToContent(this._tilteBmp);
         addToContent(this._bg);
         addToContent(this._championBg);
         addToContent(this._tip1);
         addToContent(this._tip2);
         addToContent(this._tip3);
         addToContent(this._tip4);

         this._texts = new Object();
         this.createText(1,16);
         this.createText(2,8);
         this.createText(3,4);
         this.createText(4,2);
         this.createText(5,1);

         this._tabs = new EliteGameCategoryTabs();
         this._tabs.x = this._bg.x + 8;
         this._tabs.y = this._bg.y + 6;
         this._tabs.layout(Math.max(100,this._bg.width - 16),22,4);
         addToContent(this._tabs);
         this._visualRange = EliteGameController.Instance.getCategoryIndexForGrade(PlayerManager.Instance.Self == null ? -1 : PlayerManager.Instance.Self.Grade);
         this._tabs.selectedIndex = Math.max(0,this._visualRange);

         EliteGameController.Instance.addEventListener(EliteGameEvent.TOP_SIXTEEN_READY,this.__dataReady);
         this._tabs.addEventListener(Event.CHANGE,this.__changeHandler);
         addEventListener(FrameEvent.RESPONSE,this.__responsehandler);

         this.loadCurrentCategory();
      }

      private function createText(param1:int, param2:int) : void
      {
         var _loc3_:EliteGamePaarungText = null;
         this._texts[param1] = new Vector.<EliteGamePaarungText>();
         for(var i:int = 1; i <= param2; i++)
         {
            _loc3_ = ComponentFactory.Instance.creatComponentByStylename("eliteGame.paarungView." + param1 + "." + i);
            if(_loc3_ != null)
            {
               _loc3_.addEventListener(TextEvent.LINK,this.__onTextClicked);
               _loc3_.mouseEnabled = true;
               addToContent(_loc3_);
               this._texts[param1].push(_loc3_);
            }
         }
      }

      protected function __onTextClicked(param1:TextEvent) : void
      {
         var _loc2_:EliteGamePaarungText = param1.currentTarget as EliteGamePaarungText;
         SoundManager.instance.play("008");
         if(_loc2_.playerId > 0)
         {
            PlayerInfoViewControl.viewByID(_loc2_.playerId);
            PlayerInfoViewControl.isOpenFromBag = false;
         }
      }

      protected function __responsehandler(param1:FrameEvent) : void
      {
         SoundManager.instance.play("008");
         switch(param1.responseCode)
         {
            case FrameEvent.ESC_CLICK:
            case FrameEvent.CLOSE_CLICK:
               this.dispose();
         }
      }

      protected function __changeHandler(param1:Event) : void
      {
         SoundManager.instance.play("008");
         this.loadCurrentCategory();
      }


      private function getSelectedCat() : int
      {
         return this._tabs == null ? Math.max(0,this._visualRange) : this._tabs.selectedIndex;
      }


      private function loadCurrentCategory() : void
      {
         var cat:int = this.getSelectedCat();
         if(cat < 0 || cat > 4) return;
         this.setDataByCat(cat);
         // Permite nova consulta ao trocar de categoria; sem bloqueio permanente.
         if(getTimer() - int(this._lastRequest[cat]) < 1000) return;
         try
         {
            SocketManager.Instance.out.sendGetPaarungDetail(cat + 1);
            this._lastRequest[cat] = getTimer();
         }
         catch(error:Error) { trace("[EliteGame] Consulta TOP 16: " + error.message); }
      }

      private function setDataByCat(cat:int):void
      {
         var model:EliteGameModel = EliteGameController.Instance.Model;
         if(cat == 0) this.setData(model.topSixteen20_30, model.paarungRound20_30);
         else if(cat == 1) this.setData(model.topSixteen31_40, model.paarungRound31_40);
         else if(cat == 2) this.setData(model.topSixteen41_50, model.paarungRound41_50);
         else if(cat == 3) this.setData(model.topSixteen51_60, model.paarungRound51_60);
         else if(cat == 4) this.setData(model.topSixteen61_70, model.paarungRound61_70);
         else this.setData(null, null);
      }

      protected function __dataReady(param1:EliteGameEvent) : void
      {
         this.setDataByCat(this.getSelectedCat());
      }

      public function setData(param1:Vector.<EliteGameTopSixteenInfo>, param2:DictionaryData) : void
      {
         var _loc3_:* = null;
         if(this._playerInfo != null) this._playerInfo.removeEventListener(PlayerPropertyEvent.PROPERTY_CHANGE,this.__infoHandler);
         this._playerInfo = null;
         this._topSixteen = param1;
         this._paarungRound = param2;
         if(Boolean(this._protrait))
         {
            this._protrait.visible = false;
         }
         this.emptyText();
         if(Boolean(this._paarungRound))
         {
            for(_loc3_ in this._paarungRound)
            {
               this.addText(String(_loc3_), this._paarungRound[_loc3_] as Vector.<int>);
            }
         }
      }

      private function emptyText() : void
      {
         var _loc1_:* = null;
         var _loc2_:int = 0;
         for(_loc1_ in this._texts)
         {
            var vec:Vector.<EliteGamePaarungText> = this._texts[_loc1_] as Vector.<EliteGamePaarungText>;
            if(vec != null)
            {
               for(_loc2_ = 0; _loc2_ < vec.length; _loc2_++)
               {
                  if(vec[_loc2_] != null) { vec[_loc2_].text = ""; vec[_loc2_].playerId = 0; }
               }
            }
         }
      }

      private function clearTexts() : void
      {
         var _loc1_:* = null;
         var _loc2_:int = 0;
         if(this._texts == null) return;
         for(_loc1_ in this._texts)
         {
            var vec:Vector.<EliteGamePaarungText> = this._texts[_loc1_] as Vector.<EliteGamePaarungText>;
            if(vec != null)
            {
               for(_loc2_ = 0; _loc2_ < vec.length; _loc2_++)
               {
                  if(vec[_loc2_] != null) { vec[_loc2_].removeEventListener(TextEvent.LINK,this.__onTextClicked); ObjectUtils.disposeObject(vec[_loc2_]); }
               }
            }
            this._texts[_loc1_] = null;
         }
         this._texts = null;
      }

      private function addText(param1:String, param2:Vector.<int>) : void
      {
         if(param2 == null || param2.length == 0) return;
         var _loc3_:int = 0;
         var _loc4_:int = 0;
         if(param1 == "5")
         {
            if(this._protrait == null)
            {
               this._protrait = ComponentFactory.Instance.creatCustomObject("eliteGame.GiftBannerPortrait",["right"]);
               addToContent(this._protrait);
            }
            this._protrait.visible = true;
            if(param2.length > 0 && this._topSixteen != null)
            {
               this._playerInfo = PlayerManager.Instance.findPlayer(param2[0]);
               if(this._playerInfo != null && this._playerInfo.Style == null)
               {
                  SocketManager.Instance.out.sendItemEquip(param2[0],false);
                  this._playerInfo.addEventListener(PlayerPropertyEvent.PROPERTY_CHANGE,this.__infoHandler);
               }
               else if(this._playerInfo != null)
               {
                  this._protrait.info = this._playerInfo;
               }
               var name5:String = this.getNameWithId(param2[0]);
               if(this._texts["5"] != null && this._texts["5"].length > 0)
               {
                  this._texts["5"][0].htmlText = "<a href=\"event:\">" + escapeName(name5) + "</a>";
                  this._texts["5"][0].playerId = param2[0];
               }
            }
         }
         else
         {
            _loc3_ = 0;
            while(_loc3_ < param2.length)
            {
               _loc4_ = 0;
               var vec:Vector.<EliteGamePaarungText> = this._texts[param1] as Vector.<EliteGamePaarungText>;
               if(vec != null)
               {
                  while(_loc4_ < vec.length)
                  {
                     if(vec[_loc4_] != null && vec[_loc4_].canAccept(this.getRankWithId(param2[_loc3_])))
                     {
                        vec[_loc4_].htmlText = "<a href=\"event:\">" + escapeName(this.getNameWithId(param2[_loc3_])) + "</a>";
                        vec[_loc4_].playerId = param2[_loc3_];
                        break;
                     }
                     _loc4_++;
                  }
               }
               _loc3_++;
            }
         }
      }

      protected function __infoHandler(param1:PlayerPropertyEvent) : void
      {
         if(this._playerInfo != null) this._playerInfo.removeEventListener(PlayerPropertyEvent.PROPERTY_CHANGE,this.__infoHandler);
         if(this._protrait != null && this._playerInfo != null) this._protrait.info = this._playerInfo;
      }

      private function getRankWithId(param1:int) : int
      {
         if(this._topSixteen == null) return 0;
         for(var i:int = 0; i < this._topSixteen.length; i++)
         {
            if(this._topSixteen[i] != null && param1 == this._topSixteen[i].id) return this._topSixteen[i].rank;
         }
         return 0;
      }

      private function getNameWithId(param1:int) : String
      {
         if(this._topSixteen == null) return "";
         for(var i:int = 0; i < this._topSixteen.length; i++)
         {
            if(this._topSixteen[i] != null && param1 == this._topSixteen[i].id) return this._topSixteen[i].name;
         }
         return "";
      }

      private function escapeName(value:String) : String
      {
         return value == null ? "" : value.replace(/&/g,"&amp;").replace(/</g,"&lt;").replace(/>/g,"&gt;");
      }

      override public function dispose() : void
      {
         if(this._disposed) return;
         this._disposed = true;
         if(this._playerInfo != null) this._playerInfo.removeEventListener(PlayerPropertyEvent.PROPERTY_CHANGE,this.__infoHandler);
         this._playerInfo = null;
         if(this._protrait != null) ObjectUtils.disposeObject(this._protrait);
         this._protrait = null;
         EliteGameController.Instance.removeEventListener(EliteGameEvent.TOP_SIXTEEN_READY,this.__dataReady);
         if(this._tabs != null) { this._tabs.removeEventListener(Event.CHANGE,this.__changeHandler); this._tabs.dispose(); this._tabs = null; }
         removeEventListener(FrameEvent.RESPONSE,this.__responsehandler);
         if(Boolean(this._tilteBmp)) ObjectUtils.disposeObject(this._tilteBmp);
         this._tilteBmp = null;
         if(Boolean(this._bg)) ObjectUtils.disposeObject(this._bg);
         this._bg = null;
         if(Boolean(this._championBg)) ObjectUtils.disposeObject(this._championBg);
         this._championBg = null;
         if(Boolean(this._tip1)) ObjectUtils.disposeObject(this._tip1);
         this._tip1 = null;
         if(Boolean(this._tip2)) ObjectUtils.disposeObject(this._tip2);
         this._tip2 = null;
         if(Boolean(this._tip3)) ObjectUtils.disposeObject(this._tip3);
         this._tip3 = null;
         if(Boolean(this._tip4)) ObjectUtils.disposeObject(this._tip4);
         this._tip4 = null;
         this.clearTexts();
         this._texts = null;
         this._topSixteen = null;
         this._paarungRound = null;
         super.dispose();
      }
   }
}
