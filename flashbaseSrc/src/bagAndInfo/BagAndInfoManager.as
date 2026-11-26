package bagAndInfo
{
   import bagAndInfo.bag.ring.data.RingDataAnalyzer;
   import bagAndInfo.bag.ring.data.RingSystemData;
   import com.pickgliss.events.FrameEvent;
   import com.pickgliss.events.UIModuleEvent;
   import com.pickgliss.loader.UIModuleLoader;
   import com.pickgliss.ui.ComponentFactory;
   import com.pickgliss.ui.LayerManager;
   import com.pickgliss.ui.controls.alert.BaseAlerFrame;
   import com.pickgliss.ui.vo.AlertInfo;
   import ddt.data.UIModuleTypes;
   import ddt.data.goods.InventoryItemInfo;
   import ddt.events.CrazyTankSocketEvent;
   import ddt.manager.ItemManager;
   import ddt.manager.LanguageMgr;
   import ddt.manager.MessageTipManager;
   import ddt.manager.PlayerManager;
   import ddt.manager.PathManager;
   import ddt.manager.SocketManager;
   import ddt.manager.SoundManager;
   import ddt.view.bossbox.AwardsView;
   import explorerManual.ExplorerManualManager;
   import flash.display.Bitmap;
   import flash.events.Event;
   import flash.events.EventDispatcher;
   import flash.utils.Dictionary;
   import road7th.comm.PackageIn;
   
   public class BagAndInfoManager extends EventDispatcher
   {
      
      private static var _instance:bagAndInfo.BagAndInfoManager;
       
      
      private var _bagAndGiftFrame:bagAndInfo.BagAndGiftFrame;
      
      private var _frame:BaseAlerFrame;
      
      private var _progress:int = 0;
      
      private var infos:Array;
      
       private var _type:int = 0;
       
       private var _param2:String = "";
       
       private var _bagLoadPending:Boolean = false;
       
       public var RingData:Dictionary;
      
      public function BagAndInfoManager(param1:SingletonForce)
      {
         super();
      }
      
      public static function get Instance() : bagAndInfo.BagAndInfoManager
      {
         if(_instance == null)
         {
            _instance = new bagAndInfo.BagAndInfoManager(new SingletonForce());
         }
         return _instance;
      }
      
      public function get isShown() : Boolean
      {
         if(!this._bagAndGiftFrame)
         {
            return false;
         }
         return true;
      }
      
      public function setup() : void
      {
         SocketManager.Instance.addEventListener(CrazyTankSocketEvent.ITEM_OPENUP,this.__openPreviewListFrame);
      }
      
      protected function __openPreviewListFrame(param1:CrazyTankSocketEvent) : void
      {
         var _loc5_:PackageIn = null;
         var _loc2_:int = 0;
         var _loc3_:* = null;
         var _loc4_:int = 0;
         (_loc5_ = param1.pkg).position = 20;
         var _loc6_:String = _loc5_.readUTF();
         var _loc7_:int = _loc5_.readInt();
         this.infos = [];
         _loc2_ = 0;
         while(_loc2_ < _loc7_)
         {
            (_loc3_ = new InventoryItemInfo()).TemplateID = _loc5_.readInt();
            (_loc3_ = ItemManager.fill(_loc3_)).Count = _loc5_.readInt();
            _loc3_.IsBinds = _loc5_.readBoolean();
            _loc3_.ValidDate = _loc5_.readInt();
            _loc3_.StrengthenLevel = _loc5_.readInt();
            _loc3_.AttackCompose = _loc5_.readInt();
            _loc3_.DefendCompose = _loc5_.readInt();
            _loc3_.AgilityCompose = _loc5_.readInt();
            _loc3_.LuckCompose = _loc5_.readInt();
            this.infos.push(_loc3_);
            _loc2_++;
         }
         var _loc8_:int = _loc5_.readInt();
         var _loc9_:int = _loc5_.readInt();
         var _loc10_:int = _loc5_.readInt();
         var _loc11_:Array = [];
         _loc4_ = 0;
         while(_loc4_ < _loc10_)
         {
            _loc11_.push(_loc5_.readInt());
            _loc4_++;
         }
         if(_loc11_.length > 0)
         {
            ExplorerManualManager.instance.cachNewChapter = _loc11_;
         }
         if(_loc9_ == 72 || _loc9_ == 71)
         {
            this.explorerManualPrompt(_loc8_,_loc6_);
         }
         else
         {
            this.infos = this.mergeInfos(this.infos);
            this.showPreviewFrame(_loc6_,this.infos);
          }
       }
      
      private function explorerManualPrompt(param1:int, param2:String) : void
      {
         var _loc3_:String = LanguageMgr.GetTranslation("explorerManual.manualOpen.goodPrompt",param1,param2);
         MessageTipManager.getInstance().show(_loc3_,0,true);
      }
      
      private function mergeInfos(param1:Array) : Array
      {
         var _loc8_:* = undefined;
         var _loc2_:int = 0;
         var _loc3_:* = null;
         var _loc4_:Dictionary = new Dictionary();
         var _loc5_:Array = [];
         var _loc6_:int = int(this.infos.length);
         _loc2_ = 0;
         while(_loc2_ < _loc6_)
         {
            if((_loc3_ = this.infos[_loc2_]).CategoryID == 69)
            {
               _loc5_.push(_loc3_);
            }
            else if(_loc4_[_loc3_.TemplateID] == null)
            {
               _loc4_[_loc3_.TemplateID] = this.infos[_loc2_];
            }
            else
            {
               _loc4_[_loc3_.TemplateID].Count += this.infos[_loc2_].Count;
            }
            _loc2_++;
         }
         param1.length = 0;
         param1 = null;
         var _loc7_:Array = [];
         for each(_loc8_ in _loc4_)
         {
            _loc7_.push(_loc8_);
         }
         return _loc7_.concat(_loc5_);
      }
      
      public function showPreviewFrame(param1:String, param2:Array) : void
      {
         var _loc4_:Bitmap = null;
         var _loc3_:AwardsView = new AwardsView();
         _loc3_.goodsList = param2;
         _loc3_.boxType = 4;
         _loc4_ = ComponentFactory.Instance.creatBitmap("asset.bagAndInfo.itemOpenUp");
         this._frame = ComponentFactory.Instance.creatComponentByStylename("bagAndInfo.ItemPreviewListFrame");
         var _loc5_:AlertInfo = new AlertInfo(param1);
         _loc5_.showCancel = false;
         _loc5_.moveEnable = false;
         this._frame.info = _loc5_;
         this._frame.addToContent(_loc3_);
         this._frame.addToContent(_loc4_);
         this._frame.addEventListener(FrameEvent.RESPONSE,this.__frameClose);
         LayerManager.Instance.addToLayer(this._frame,LayerManager.GAME_DYNAMIC_LAYER,true,LayerManager.BLCAK_BLOCKGOUND);
      }
      
      private function __frameClose(param1:FrameEvent) : void
      {
         var _loc2_:BaseAlerFrame = null;
         switch(param1.responseCode)
         {
            case FrameEvent.SUBMIT_CLICK:
            case FrameEvent.ENTER_CLICK:
               SoundManager.instance.play("008");
               _loc2_ = param1.currentTarget as BaseAlerFrame;
               _loc2_.removeEventListener(FrameEvent.RESPONSE,this.__frameClose);
               _loc2_.dispose();
               SocketManager.Instance.out.sendClearStoreBag();
         }
      }
      
         private function __createBag(param1:UIModuleEvent) : void
        {
           var _loc2_:bagAndInfo.BagAndGiftFrame = null;
           if(param1.module == UIModuleTypes.BAG && this._bagLoadPending)
           {
               UIModuleLoader.Instance.removeEventListener(UIModuleEvent.UI_MODULE_COMPLETE,this.__createBag);
               UIModuleLoader.Instance.removeEventListener(UIModuleEvent.UI_MODULE_ERROR,this.__bagLoadError);
               this._bagLoadPending = false;
                if(!this.hasRequiredBagStyles())
                {
                   trace("[BAG][ERROR] module=" + param1.module + " completed without valid bag styles");
                   return;
                }
               try
               {
                  _loc2_ = ComponentFactory.Instance.creatComponentByStylename("bagAndGiftFrame");
                  if(!_loc2_)
                  {
                     trace("[BAG][ERROR] module=" + param1.module + " returned empty bag frame");
                     return;
                  }
                  _loc2_.show(this._type,this._param2);
                  this._bagAndGiftFrame = _loc2_;
               }
               catch(e:Error)
               {
                  trace("[BAG][ERROR] module=" + param1.module + " create=" + e.message);
                  return;
               }
               trace("[BAG][LOAD] module=" + param1.module + " styles=ready type=" + this._type);
              dispatchEvent(new Event(Event.OPEN));
           }
        }

         private function __bagLoadError(param1:UIModuleEvent) : void
         {
            if(param1.module == UIModuleTypes.BAG && this._bagLoadPending)
            {
               UIModuleLoader.Instance.removeEventListener(UIModuleEvent.UI_MODULE_COMPLETE,this.__createBag);
               UIModuleLoader.Instance.removeEventListener(UIModuleEvent.UI_MODULE_ERROR,this.__bagLoadError);
               this._bagLoadPending = false;
               trace("[BAG][ERROR] module=" + param1.module + " load failed");
            }
         }
      
          private function hasRequiredBagStyles() : Boolean
          {
              var _loc1_:Array = null;
              var _loc2_:String = null;
              var _loc3_:Function = null;
              var _loc4_:Function = null;
              var result:Boolean = false;
              try
              {
                 if(!ComponentFactory.Instance.hasOwnProperty("hasComponentStyle") || !(ComponentFactory.Instance["hasComponentStyle"] is Function))
                 {
                    result = true;
                 }
                 else if(!ComponentFactory.Instance.hasOwnProperty("validateComponentStyle") || !(ComponentFactory.Instance["validateComponentStyle"] is Function))
                 {
                    result = true;
                 }
                 else
                 {
                   _loc3_ = ComponentFactory.Instance["hasComponentStyle"] as Function;
                   _loc4_ = ComponentFactory.Instance["validateComponentStyle"] as Function;
                   _loc1_ = ["bagAndGiftFrame","bagAndGiftFrame.infoBtn","bagAndGiftFrame.texpBtn","bagAndGiftFrame.giftBtn","bagAndGiftFrame.petBtn","bagAndInfoFrame.bg"];
                   if(PathManager.solveGemstoneSwitch)
                   {
                      _loc1_.push("bagAndGiftFrame.GemstoneBtn");
                   }
                   result = true;
                   for each(_loc2_ in _loc1_)
                   {
                      if(!_loc3_.call(ComponentFactory.Instance,_loc2_) || !_loc4_.call(ComponentFactory.Instance,_loc2_))
                      {
                         trace("[BAG][STYLE] missing or invalid style=" + _loc2_);
                         result = false;
                         break;
                      }
                   }
                   if(result)
                    {
                       trace("[BAG][STYLE] required styles validated");
                    }
                  }
                  return result;
               }
              catch(e:Error)
                {
                   trace("[BAG][STYLE] protected validation failed: " + e.message);
                 }
              return false;
             }
       
         public function showBagAndInfo(param1:int = 0, param2:String = "") : void
        {
           var _loc3_:bagAndInfo.BagAndGiftFrame = null;
           if(this._bagAndGiftFrame == null)
           {
               if(this._bagLoadPending)
               {
                  trace("[BAG][LOAD] request coalesced pending=true type=" + param1);
                  return;
               }
              this._type = param1;
              this._param2 = param2;
               if(!this.hasRequiredBagStyles())
               {
                this._bagLoadPending = true;
                   trace("[BAG][LOAD] requesting module=" + UIModuleTypes.BAG + " type=" + param1);
                   UIModuleLoader.Instance.addEventListener(UIModuleEvent.UI_MODULE_COMPLETE,this.__createBag);
                   UIModuleLoader.Instance.addEventListener(UIModuleEvent.UI_MODULE_ERROR,this.__bagLoadError);
                  UIModuleLoader.Instance.addUIModlue(UIModuleTypes.BAG);
                  return;
               }
              try
              {
                 _loc3_ = ComponentFactory.Instance.creatComponentByStylename("bagAndGiftFrame");
                 _loc3_.show(param1,param2);
                 this._bagAndGiftFrame = _loc3_;
              }
              catch(e:Error)
              {
                 trace("[BAG][ERROR] immediate create=" + e.message);
                 return;
              }
             dispatchEvent(new Event(Event.OPEN));
          }
          else
         {
              this._bagAndGiftFrame.show(param1,param2);
            dispatchEvent(new Event(Event.OPEN));
         }
      }
      
      public function hideBagAndInfo() : void
      {
         if(Boolean(this._bagAndGiftFrame))
         {
            this._bagAndGiftFrame.dispose();
            this._bagAndGiftFrame = null;
            dispatchEvent(new Event(Event.CLOSE));
         }
      }
      
      public function clearReference() : void
      {
         this._bagAndGiftFrame = null;
         dispatchEvent(new Event(Event.CLOSE));
      }
      
      public function loadRingSystemInfo(param1:RingDataAnalyzer) : void
      {
         this.RingData = param1.data;
      }
      
      public function getCurrentRingData() : RingSystemData
      {
         var _loc1_:* = null;
         var _loc2_:int = 0;
         var _loc3_:int = PlayerManager.Instance.Self.RingExp;
         _loc2_ = 1;
         while(_loc2_ <= RingSystemData.TotalLevel)
         {
            if(_loc3_ <= 0)
            {
               _loc1_ = this.RingData[1];
               break;
            }
            if(_loc3_ < this.RingData[_loc2_].Exp)
            {
               _loc1_ = this.RingData[_loc2_ - 1];
               break;
            }
            if(_loc2_ == RingSystemData.TotalLevel && _loc3_ >= this.RingData[_loc2_].Exp)
            {
               _loc1_ = this.RingData[_loc2_];
            }
            _loc2_++;
         }
         return _loc1_;
      }
      
      public function getRingData(param1:int) : RingSystemData
      {
         var _loc2_:* = null;
         var _loc3_:int = 0;
         var _loc4_:* = param1;
         _loc3_ = 1;
         while(_loc3_ <= RingSystemData.TotalLevel)
         {
            if(_loc4_ <= 0)
            {
               _loc2_ = this.RingData[1];
               break;
            }
            if(_loc4_ < this.RingData[_loc3_].Exp)
            {
               _loc2_ = this.RingData[_loc3_ - 1];
               break;
            }
            if(_loc3_ == RingSystemData.TotalLevel && _loc4_ >= this.RingData[_loc3_].Exp)
            {
               _loc2_ = this.RingData[_loc3_];
            }
            _loc3_++;
         }
         return _loc2_;
      }
   }
}

class SingletonForce
{
    
   
   public function SingletonForce()
   {
      super();
   }
}
