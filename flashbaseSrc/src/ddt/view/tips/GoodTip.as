package ddt.view.tips
{
   import AvatarCollection.AvatarCollectionManager;
   import GodSyah.SyahManager;
   import GodSyah.SyahTip;
   import bagAndInfo.BagAndInfoManager;
   import bagAndInfo.bag.ring.RingSystemTip;
   import bagAndInfo.info.PlayerInfoViewControl;
   import com.pickgliss.toplevel.StageReferance;
   import com.pickgliss.ui.ComponentFactory;
   import com.pickgliss.ui.core.Disposeable;
   import com.pickgliss.ui.image.Image;
   import com.pickgliss.ui.image.MovieImage;
   import com.pickgliss.ui.image.ScaleFrameImage;
    import com.pickgliss.ui.text.FilterFrameText;
    import com.pickgliss.ui.tip.BaseTip;
    import com.pickgliss.ui.tip.ITip;
    import com.pickgliss.utils.ObjectUtils;
    import ddt.bagStore.BagStore;
    import ddt.data.BagInfo;
    import ddt.data.EquipType;
   import ddt.data.goods.InventoryItemInfo;
   import ddt.data.goods.ItemTemplateInfo;
   import ddt.data.goods.QualityType;
   import ddt.data.goods.ShopItemInfo;
   import ddt.data.player.PlayerInfo;
   import ddt.data.store.FineSuitVo;
   import ddt.manager.FineSuitManager;
   import ddt.manager.ItemManager;
   import ddt.manager.LanguageMgr;
   import ddt.manager.PathManager;
   import ddt.manager.PlayerManager;
   import ddt.manager.TimeManager;
   import ddt.utils.PositionUtils;
   import ddt.utils.StaticFormula;
   import ddt.view.SimpleItem;
   import flash.display.Bitmap;
   import flash.display.DisplayObject;
   import flash.display.Sprite;
   import flash.geom.Point;
    import flash.text.TextFormat;
   import gemstone.GemstoneManager;
   import gemstone.items.GemstonTipItem;
   import latentEnergy.LatentEnergyTipItem;
   import road7th.utils.DateUtils;
   import road7th.utils.StringHelper;
   import store.data.StoreEquipExperience;
   import store.equipGhost.EquipGhostManager;
   import store.equipGhost.data.GhostPropertyData;
   
   public class GoodTip extends BaseTip implements Disposeable, ITip
   {
      
      public static const BOUND:uint = 1;
      
      public static const UNBOUND:uint = 2;
      
      public static const ITEM_NORMAL_COLOR:uint = 16777215;
      
      public static const ITEM_BADGE_COLOR:uint = 65280;
      
       public static const ITEM_PROPERTIES_COLOR:uint = 16766720;
      
      public static const ITEM_HOLES_COLOR:uint = 16777215;
      
      public static const ITEM_HOLE_RESERVE_COLOR:uint = 16776960;
      
      public static const ITEM_HOLE_GREY_COLOR:uint = 6710886;
      
      public static const ITEM_FIGHT_PROP_CONSUME_COLOR:uint = 14520832;
      
      public static const ITEM_NEED_LEVEL_COLOR:uint = 13421772;
      
      public static const ITEM_NEED_LEVEL_FAILED_COLOR:uint = 16711680;
      
      public static const ITEM_UPGRADE_TYPE_COLOR:uint = 10092339;
      
      public static const ITEM_NEED_SEX_COLOR:uint = 10092339;
      
      public static const ITEM_NEED_SEX_FAILED_COLOR:uint = 16711680;
      
      public static const ITEM_ETERNAL_COLOR:uint = 16776960;
      
      public static const ITEM_PAST_DUE_COLOR:uint = 16711680;
      
      private static const PET_SPECIAL_FOOD:int = 334100;
      
       public static const ITEM_NECKLACE_COLOR:uint = 16750899;

        private static const PROPERTY_BETTER_COLOR:uint = 0x80FF00;

        private static const PROPERTY_WORSE_COLOR:uint = 0xFF3333;
       
      
      private var _strengthenLevelImage:MovieImage;
      
      private var _fusionLevelImage:MovieImage;
      
      private var _boundImage:ScaleFrameImage;
      
      private var _nameTxt:FilterFrameText;
      
      private var _qualityItem:SimpleItem;
      
      private var _typeItem:SimpleItem;
      
      private var _expItem:SimpleItem;
      
      private var _mainPropertyItem:SimpleItem;
      
      private var _armAngleItem:SimpleItem;
      
      private var _otherHp:SimpleItem;
      
      private var _necklaceItem:FilterFrameText;
      
      private var _attackTxt:FilterFrameText;
      
      private var _defenseTxt:FilterFrameText;
      
      private var _agilityTxt:FilterFrameText;
      
      private var _luckTxt:FilterFrameText;
      
      private var _needLevelTxt:FilterFrameText;
      
      private var _needSexTxt:FilterFrameText;
      
      private var _holes:Vector.<FilterFrameText>;
      
      private var _upgradeType:FilterFrameText;
      
      private var _descriptionTxt:FilterFrameText;
      
      private var _bindTypeTxt:FilterFrameText;
      
      private var _remainTimeTxt:FilterFrameText;
      
      private var _goldRemainTimeTxt:FilterFrameText;
      
      private var _fightPropConsumeTxt:FilterFrameText;
      
      private var _boxTimeTxt:FilterFrameText;
      
      private var _info:ItemTemplateInfo;
      
      private var _bindImageOriginalPos:Point;
      
      private var _maxWidth:int;
      
      private var _minWidth:int = 196;
      
      private var _isArmed:Boolean;
      
      private var _displayList:Vector.<DisplayObject>;
      
      private var _displayIdx:int;
      
      private var _lines:Vector.<Image>;
      
      private var _lineIdx:int;
      
      private var _isReAdd:Boolean;
      
      private var _remainTimeBg:Bitmap;
      
      private var _gp:FilterFrameText;
      
      private var _maxGP:FilterFrameText;
      
      private var _levelTxt:FilterFrameText;
      
      private var _laterEquipmentView:ddt.view.tips.LaterEquipmentGoodView;
      
      protected var syahTip:SyahTip;
      
      private var _addition:RingSystemTip;
      
      private var _suitIcon:ScaleFrameImage;
      
      private var _nameContent:Sprite;
      
      private var _exp:int;
      
      private var _UpExp:int;
      
      private var _autoGhostWidth:int;
      
      private var _ghostPropertyData:GhostPropertyData;
      
      private var _ghostStartsContainer:ddt.view.tips.GhostStarContainer = null;
      
       private var _avatarTxt:FilterFrameText;

       protected var _evolutionTipMode:Boolean = false;
      
       public function GoodTip()
      {
         this._holes = new Vector.<FilterFrameText>();
         super();
      }
      
      override protected function init() : void
      {
         this._lines = new Vector.<Image>();
         this._displayList = new Vector.<DisplayObject>();
         _tipbackgound = ComponentFactory.Instance.creat("core.GoodsTipBg");
         this._strengthenLevelImage = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemNameMc");
         this._fusionLevelImage = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTrinketLevelMc");
         this._boundImage = ComponentFactory.Instance.creatComponentByStylename("core.goodTip.BoundImage");
         this._bindImageOriginalPos = new Point(this._boundImage.x,this._boundImage.y);
         this._nameContent = new Sprite();
         this._suitIcon = ComponentFactory.Instance.creatComponentByStylename("fineSuit.tips.image");
         this._nameTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemNameTxt");
         this._qualityItem = ComponentFactory.Instance.creatComponentByStylename("core.goodTip.QualityItem");
         this._typeItem = ComponentFactory.Instance.creatComponentByStylename("core.goodTip.TypeItem");
         this._expItem = ComponentFactory.Instance.creatComponentByStylename("core.goodTip.EXPItem");
         this._mainPropertyItem = ComponentFactory.Instance.creatComponentByStylename("core.goodTip.MainPropertyItem");
         this._armAngleItem = ComponentFactory.Instance.creatComponentByStylename("core.goodTip.armAngleItem");
         this._otherHp = ComponentFactory.Instance.creatComponentByStylename("core.goodTip.otherHp");
         this._necklaceItem = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._attackTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._defenseTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._agilityTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._luckTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._levelTxt = ComponentFactory.Instance.creatComponentByStylename("core.goodTip.LimitGradeTxt");
         this._gp = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._maxGP = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._holes = new Vector.<FilterFrameText>();
         var _loc1_:int = 0;
         while(_loc1_ < 6)
         {
            this._holes.push(ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt"));
            _loc1_++;
         }
         this._needLevelTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._needSexTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._upgradeType = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._descriptionTxt = ComponentFactory.Instance.creatComponentByStylename("core.goodTip.DescriptionTxt");
         this._bindTypeTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._remainTimeTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemDateTxt");
         this._goldRemainTimeTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipGoldItemDateTxt");
         this._remainTimeBg = ComponentFactory.Instance.creatBitmap("asset.core.tip.restTime");
         this._fightPropConsumeTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._boxTimeTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemTxt");
         this._laterEquipmentView = new ddt.view.tips.LaterEquipmentGoodView();
         this._laterEquipmentView.visible = false;
         this._avatarTxt = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTip.avatarItemTxt");
      }
      
      override public function get tipData() : Object
      {
         return _tipData;
      }
      
      override public function set tipData(param1:Object) : void
      {
         var _loc2_:ItemTemplateInfo = null;
         if(Boolean(param1))
         {
            if(param1 is GoodTipInfo)
            {
               _tipData = param1 as GoodTipInfo;
               this.showTip(_tipData.itemInfo,_tipData.typeIsSecond);
               if(PathManager.suitEnable)
               {
                  this.showSuitTip(_tipData.itemInfo);
               }
               else
               {
                  this._laterEquipmentView.visible = false;
               }
               if(SyahManager.Instance.isOpen)
               {
                  this.showSyahTip();
               }
            }
            else if(param1 is ShopItemInfo)
            {
               _tipData = param1 as ShopItemInfo;
               this.showTip(_tipData.TemplateInfo);
               this._laterEquipmentView.visible = false;
            }
            visible = true;
         }
         else
         {
            _tipData = null;
            visible = false;
            this._laterEquipmentView.visible = false;
         }
      }
      
      private function showSyahTip() : void
      {
         var _loc1_:* = null;
         if(Boolean(SyahManager.Instance.getSyahModeByInfo(_tipData.itemInfo)))
         {
            this.syahTip = new SyahTip();
            this.syahTip.setTipInfo(_tipData.itemInfo);
            if(this._laterEquipmentView.visible)
            {
               this.syahTip.setBGWidth(this._laterEquipmentView.getBGWidth());
            }
            else
            {
               this.syahTip.setBGWidth(228);
            }
            addChild(this.syahTip);
            this.positionSecondaryTips();
         }
      }
      
      public function showTip(param1:ItemTemplateInfo, param2:Boolean = false) : void
      {
         this._displayIdx = 0;
         this._displayList = new Vector.<DisplayObject>();
         this._lineIdx = 0;
         this._isReAdd = false;
         this._maxWidth = 0;
         this._autoGhostWidth = 0;
         this._info = param1;
         this._ghostPropertyData = this.getGhostPropertyData();
         this.updateView();
      }
      
      public function showSuitTip(param1:ItemTemplateInfo) : void
      {
         param1 = _tipData.itemInfo;
         if(param1 is InventoryItemInfo)
         {
            if(param1.SuitId != 0)
            {
               this._laterEquipmentView.visible = true;
               this.laterEquipment(param1);
               this.positionSecondaryTips();
            }
            else
            {
               this._laterEquipmentView.visible = false;
            }
         }
         else
         {
            this._laterEquipmentView.visible = false;
         }
      }
      
      private function updateView() : void
      {
         if(this._info == null)
         {
            return;
         }
         this.clear();
         this._isArmed = false;
         this.createItemName();
         this.createQualityItem();
         this.createCategoryItem();
          if(this.isEvolutionTipMode())
          {
             careteEXP();
          }
         this.createMainProperty();
         this.seperateLine();
         this.createAvatarState();
         this.seperateLine();
         this.createNecklaceItem();
         this.createProperties();
         this.creatLevel();
         this.seperateLine();
         this.creatGemstone();
         this.seperateLine();
         this.createLatentEnergy();
         this.seperateLine();
         this.createHoleItem();
         this.createOperationItem();
         this.seperateLine();
         this.createDescript();
         this.createBindType();
         this.createRemainTime();
         this.createGoldRemainTime();
         this.createFightPropConsume();
         this.createBoxTimeItem();
         this.addChildren();
          this.createStrenthLevel();
          if(this.isEvolutionTipMode())
          {
             this.createRingAddition();
             this.createTrinketIndicator();
          }
       }

       public function set evolutionTipMode(param1:Boolean) : void
       {
          this._evolutionTipMode = param1;
       }

       protected function isEvolutionTipMode() : Boolean
       {
          return this._evolutionTipMode;
       }
      
      private function createAvatarState() : void
      {
//         var _loc1_:* = null;
//         if(this._info != null)
//         {
//            if(AvatarCollectionManager.instance.isCollectionGoodsByTemplateID(this._info.TemplateID))
//            {
//               _loc1_ = LanguageMgr.GetTranslation("ddt.goodsTip.avatarState").split(",");
//               if(this.isAvatarActivated(this._info.TemplateID))
//               {
//                  this._avatarTxt.htmlText = _loc1_[0];
//               }
//               else
//               {
//                  this._avatarTxt.htmlText = _loc1_[1];
//               }
//               var _loc2_:* = this._displayIdx++;
//               this._displayList[_loc2_] = this._avatarTxt;
//            }
//         }
      }
      
      public function isAvatarActivated(param1:int) : Boolean
      {
         var _loc5_:* = undefined;
         var _loc6_:* = undefined;
         var _loc7_:* = undefined;
         var _loc8_:* = undefined;
         var _loc9_:* = undefined;
         var _loc10_:* = undefined;
         var _loc2_:Array = AvatarCollectionManager.instance.maleUnitList;
         var _loc3_:Array = AvatarCollectionManager.instance.femaleUnitList;
         var _loc4_:Array = AvatarCollectionManager.instance.weaponUnitList;
         for each(_loc5_ in _loc2_)
         {
            for each(_loc8_ in _loc5_.totalItemList)
            {
               if(_loc8_.itemInfo.TemplateID == param1)
               {
                  return _loc8_.isActivity;
               }
            }
         }
         for each(_loc6_ in _loc3_)
         {
            for each(_loc9_ in _loc6_.totalItemList)
            {
               if(_loc9_.itemInfo.TemplateID == param1)
               {
                  return _loc9_.isActivity;
               }
            }
         }
         for each(_loc7_ in _loc4_)
         {
            for each(_loc10_ in _loc7_.totalItemList)
            {
               if(_loc10_.itemInfo.TemplateID == param1)
               {
                  return _loc10_.isActivity;
               }
            }
         }
         return false;
      }
      
        private function createRingAddition() : void
        {
           var _loc1_:* = null;
           var _loc2_:int = 0;
           var _loc3_:int = 0;
           var _loc4_:ItemTemplateInfo = null;
           var _loc5_:int = -1;
           if(this._info is InventoryItemInfo && EquipType.isWeddingRing(this._info))
           {
               if(BagAndInfoManager.Instance == null || BagAndInfoManager.Instance.RingData == null)
               {
                  return;
               }
               _loc1_ = BagAndInfoManager.Instance.getRingData(InventoryItemInfo(this._info).RingExp);
               if(PlayerManager.Instance.Self.ID == InventoryItemInfo(this._info).UserID)
               {
                  _loc1_ = BagAndInfoManager.Instance.getRingData(PlayerManager.Instance.Self.RingExp);
               }
               if(_loc1_ == null)
              {
                 return;
              }
              _loc2_ = int(_loc1_.Level);
              if(BagAndInfoManager.Instance.RingData != null && BagAndInfoManager.Instance.RingData[_loc2_ + 1] != null)
              {
                 _loc3_ = int(_loc2_ + 1);
              }
              this._addition = new RingSystemTip();
               this._addition.setAdditiontext([this._info.Attack * _loc1_.Attack,this._info.Defence * _loc1_.Defence,this._info.Agility * _loc1_.Agility,this._info.Luck * _loc1_.Luck],_loc2_,_loc3_);
           }
           else if(this.isEvolvingTrinket(this._info))
           {
              // Pulseiras, an�is n�o matrimoniais e vers�es tempor�rias usam
              // somente a cadeia de templates; nunca RingExp/RingSystemData.
              _loc2_ = this.getTrinketLevel(this._info.Property1);
              if(_loc2_ < 0)
              {
                 return;
              }
              _loc4_ = this.getNextTrinketTemplate(this._info);
              if(_loc4_ != null)
              {
                 _loc5_ = this.getTrinketLevel(_loc4_.Property1);
                 if(_loc5_ < 0)
                 {
                    _loc4_ = null;
                 }
              }
              this._addition = new RingSystemTip();
              this._addition.setEvolutionText(this._info.Name,_loc2_,_loc4_ == null ? null : _loc4_.Name,_loc5_);
           }
           else
           {
              return;
           }
           this._addition.x = this._attackTxt.x + 130;
           this._addition.y = this._attackTxt.y + 3;
           addChild(this._addition);
        }

          private function isEvolvingTrinket(param1:ItemTemplateInfo) : Boolean
          {
             var _loc1_:ItemTemplateInfo = null;
             var _loc2_:String = null;
             if(param1 == null)
             {
                return false;
             }
             if(param1.CategoryID == EquipType.RING || param1.CategoryID == EquipType.ARMLET || param1.CategoryID == EquipType.TEMPRING || param1.CategoryID == EquipType.TEMPARMLET)
             {
                return true;
             }
             _loc1_ = this.getFusionTemplate(param1);
             if(_loc1_ != null && (_loc1_.CategoryID == EquipType.RING || _loc1_.CategoryID == EquipType.ARMLET || _loc1_.CategoryID == EquipType.TEMPRING || _loc1_.CategoryID == EquipType.TEMPARMLET))
             {
                return true;
             }
             _loc2_ = param1.Name == null ? "" : param1.Name.toLowerCase();
             return _loc2_.indexOf("ring") >= 0 || _loc2_.indexOf("anel") >= 0 || _loc2_.indexOf("armlet") >= 0 || _loc2_.indexOf("bracelet") >= 0 || _loc2_.indexOf("pulseira") >= 0;
          }

         private function getTrinketLevel(param1:String) : int
        {
           var _loc1_:Number = NaN; if(param1 == null || param1.length == 0) { return -1; } _loc1_ = Number(param1);
           if(isNaN(_loc1_) || _loc1_ != int(_loc1_) || _loc1_ < 0)
           {
              return -1;
           }
           return int(_loc1_);
        }

         private function getNextTrinketTemplate(param1:ItemTemplateInfo) : ItemTemplateInfo
         {
            var _loc1_:int = 0;
            if(param1 == null || param1.FusionType <= 0 || ItemManager.Instance == null)
            {
               return null;
            }
            _loc1_ = int(param1.FusionType);
            if(_loc1_ == param1.TemplateID)
            {
               return null;
            }
            return ItemManager.Instance.getTemplateById(_loc1_);
         }
       
         private function getFusionTemplate(param1:ItemTemplateInfo) : ItemTemplateInfo
         {
            var _loc1_:ItemTemplateInfo = param1;
            var _loc2_:Object = {};
            var _loc3_:int = 0;
            var _loc4_:int = 0;
            if(_loc1_ == null || ItemManager.Instance == null)
            {
               return null;
            }
            while(_loc1_ != null && _loc1_.FusionType > 0 && _loc3_ < 32)
            {
               _loc4_ = int(_loc1_.FusionType);
               if(_loc4_ == _loc1_.TemplateID || _loc2_[_loc4_] === true)
               {
                  return null;
               }
               _loc2_[_loc4_] = true;
               _loc1_ = ItemManager.Instance.getTemplateById(_loc4_);
               _loc3_++;
               if(_loc1_ != null)
               {
                  return _loc1_;
               }
            }
            return null;
         }

        private function createLatentEnergy() : void
      {
         var _loc5_:* = undefined;
         var _loc1_:InventoryItemInfo = null;
         var _loc2_:Array = null;
         var _loc3_:int = 0;
         var _loc4_:LatentEnergyTipItem = null;
         if(this._info is InventoryItemInfo)
         {
            _loc1_ = this._info as InventoryItemInfo;
            if(_loc1_.isHasLatentEnergy)
            {
               _loc2_ = _loc1_.latentEnergyCurList;
               _loc3_ = 0;
               while(_loc3_ < 4)
               {
                  _loc4_ = new LatentEnergyTipItem();
                  _loc4_.setView(_loc3_,_loc2_[_loc3_]);
                  _loc5_ = this._displayIdx++;
                  this._displayList[_loc5_] = _loc4_;
                  _loc3_++;
               }
            }
         }
      }
      
      private function laterEquipment(param1:ItemTemplateInfo) : void
      {
         if(!this._laterEquipmentView)
         {
            this._laterEquipmentView = new ddt.view.tips.LaterEquipmentGoodView();
         }
         this._laterEquipmentView.tipData = param1;
      }
      
      private function clear() : void
      {
         var _loc1_:DisplayObject = null;
          while(numChildren > 0)
          {
            _loc1_ = getChildAt(0) as DisplayObject;
            if(Boolean(_loc1_.parent))
            {
               _loc1_.parent.removeChild(_loc1_);
            }
         }
      }
      
      override protected function addChildren() : void
      {
         var _loc1_:DisplayObject = null;
         var _loc2_:int = int(this._displayList.length);
         var _loc3_:Point = new Point(6,8);
         var _loc4_:int = 6;
         var _loc5_:int = this._maxWidth;
         var _loc6_:int = 0;
         while(_loc6_ < _loc2_)
         {
            _loc1_ = this._displayList[_loc6_] as DisplayObject;
            if(this._lines.indexOf(_loc1_) < 0 && _loc1_ != this._descriptionTxt)
            {
               _loc5_ = Math.max(_loc1_.width,_loc5_);
            }
            PositionUtils.setPos(_loc1_,_loc3_);
            addChild(_loc1_);
            _loc3_.y = _loc1_.y + _loc1_.height + _loc4_;
            _loc6_++;
         }
         this._maxWidth = Math.max(this._minWidth,_loc5_);
         if(this._descriptionTxt.width != this._maxWidth)
         {
            this._descriptionTxt.width = this._maxWidth;
            this._descriptionTxt.height = this._descriptionTxt.textHeight + 10;
            this.addChildren();
            return;
         }
         if(!this._isReAdd)
         {
            _loc6_ = 0;
            while(_loc6_ < this._lines.length)
            {
               this._lines[_loc6_].width = this._maxWidth;
               if(_loc6_ + 1 < this._lines.length && this._lines[_loc6_ + 1].parent != null && Math.abs(this._lines[_loc6_ + 1].y - this._lines[_loc6_].y) <= 10)
               {
                  this._displayList.splice(this._displayList.indexOf(this._lines[_loc6_ + 1]),1);
                  this._lines[_loc6_ + 1].parent.removeChild(this._lines[_loc6_ + 1]);
                  this._isReAdd = true;
               }
               _loc6_++;
            }
            if(this._isReAdd)
            {
               this.addChildren();
               return;
            }
         }
         if(_loc2_ > 0)
         {
            _width = _tipbackgound.width = this._maxWidth + 8;
            _height = _tipbackgound.height = _loc1_.y + _loc1_.height + 8;
         }
         if(Boolean(_tipbackgound))
         {
            addChildAt(_tipbackgound,0);
         }
         if(Boolean(this._remainTimeBg.parent))
         {
            this._remainTimeBg.x = this._remainTimeTxt.x + 2;
            this._remainTimeBg.y = this._remainTimeTxt.y + 2;
            this._remainTimeBg.parent.addChildAt(this._remainTimeBg,1);
         }
         if(Boolean(this._remainTimeBg.parent))
         {
            this._goldRemainTimeTxt.x = this._remainTimeTxt.x + 2;
            this._goldRemainTimeTxt.y = this._remainTimeTxt.y + 22;
            this._remainTimeBg.parent.addChildAt(this._goldRemainTimeTxt,1);
         }
         if(Boolean(this._laterEquipmentView))
         {
            addChild(this._laterEquipmentView);
         }
         this.positionSecondaryTips();
         this.clampTooltipToViewport();
      }
      
      private function createItemName() : void
      {
         var _loc1_:GoodTipInfo = null;
         var _loc2_:int = 0;
         var _loc3_:int = 0;
         var _loc4_:FineSuitVo = null;
         var _loc5_:int = 0;
         var _loc6_:Array = null;
         var _loc7_:int = 0;
         var _loc8_:int = 0;
         var _loc9_:TextFormat = null;
         this._nameTxt.text = String(this._info.Name);
           if(this.isEvolutionTipMode() && this.isEvolvingTrinket(this._info))
          {
             _loc2_ = this.getTrinketLevel(this._info.Property1);
             if(_loc2_ >= 0)
             {
                this._nameTxt.text += " +" + _loc2_;
             }
          }
          if(this._addition != null)
          {
             ObjectUtils.disposeObject(this._addition);
             this._addition = null;
          }
          if(this.syahTip != null)
          {
             ObjectUtils.disposeObject(this.syahTip);
             this.syahTip = null;
          }
          while(this._nameContent != null && this._nameContent.numChildren > 0)
          {
             this._nameContent.removeChildAt(0);
          }
         var _loc10_:InventoryItemInfo = this._info as InventoryItemInfo;
         if(Boolean(_loc10_) && _loc10_.StrengthenLevel > 0)
         {
            if(_loc10_.isGold)
            {
               if(_loc10_.StrengthenLevel > PathManager.solveStrengthMax())
               {
                  this._nameTxt.text += LanguageMgr.GetTranslation("store.view.exalt.goodTips",_loc10_.StrengthenLevel - 12);
               }
               else
               {
                  this._nameTxt.text += LanguageMgr.GetTranslation("wishBead.StrengthenLevel");
               }
            }
            else if(_loc10_.StrengthenLevel <= PathManager.solveStrengthMax())
            {
               this._nameTxt.text += "(+" + (this._info as InventoryItemInfo).StrengthenLevel + ")";
            }
            else if(_loc10_.StrengthenLevel > PathManager.solveStrengthMax())
            {
               this._nameTxt.text += LanguageMgr.GetTranslation("store.view.exalt.goodTips",_loc10_.StrengthenLevel - 12);
            }
         }
         var _loc11_:int = this._nameTxt.text.indexOf("+");
         if(_loc11_ > 0)
         {
            _loc9_ = ComponentFactory.Instance.model.getSet("core.goodTip.ItemNameNumTxtFormat");
            this._nameTxt.setTextFormat(_loc9_,_loc11_,_loc11_ + 1);
         }
         if(Boolean(PlayerInfoViewControl.currentPlayer))
         {
            if(_loc10_ && _loc10_.Place == 12 && _loc10_.UserID == PlayerInfoViewControl.currentPlayer.ID && PlayerInfoViewControl.currentPlayer.necklaceLevel > 0 && _loc10_.CategoryID == EquipType.NECKLACE)
            {
               this._nameTxt.text += LanguageMgr.GetTranslation("bagAndInfo.bag.NecklacePtetrochemicalView.goodTip",PlayerInfoViewControl.currentPlayer.necklaceLevel);
            }
         }
         this._nameTxt.textColor = QualityType.QUALITY_COLOR[this._info.Quality];
         if(_tipData is GoodTipInfo && _loc10_ && Boolean(_loc10_.UserID))
         {
            _loc1_ = _tipData as GoodTipInfo;
            if(_loc1_.suitIcon)
            {
               if(_loc10_.CategoryID == 1 || _loc10_.CategoryID == 2 || _loc10_.CategoryID == 3 || _loc10_.CategoryID == 4 || _loc10_.CategoryID == 5 || _loc10_.CategoryID == 6 || _loc10_.CategoryID == 8 || _loc10_.CategoryID == 9 || _loc10_.CategoryID == 13 || _loc10_.CategoryID == 14 || _loc10_.CategoryID == 15)
               {
                  _loc2_ = PlayerManager.Instance.findPlayer(_loc10_.UserID).fineSuitExp;
                  _loc3_ = FineSuitManager.Instance.getSuitVoByLevel(1).exp;
                  _loc4_ = FineSuitManager.Instance.getSuitVoByExp(_loc2_);
                  _loc5_ = _loc4_.level;
                  if(_loc5_ > 14)
                  {
                     _loc5_ = int(_loc5_ % 14) == 0 ? int(14) : int(int(_loc5_ % 14));
                  }
                  _loc6_ = [0,1,2,3,4,5,11,13,12,16,9,10,7,8];
                  _loc7_ = _loc6_.indexOf(_loc10_.Place) + 1;
                  _loc8_ = _loc4_.type;
                  if(_loc7_ > _loc5_)
                  {
                     _loc8_--;
                  }
                  if(_loc2_ < _loc3_ || _loc8_ <= 0)
                  {
                     var _loc13_:* = this._displayIdx++;
                     this._displayList[_loc13_] = this._nameTxt;
                     return;
                  }
                  this._suitIcon.setFrame(_loc8_);
                  this._nameContent.addChild(this._suitIcon);
                  this._nameContent.addChild(this._nameTxt);
                  this._suitIcon.x = 0;
                  this._suitIcon.y = 0;
                  this._nameTxt.x = 30;
                  this._nameTxt.y = 8;
                  _loc13_ = this._displayIdx++;
                  this._displayList[_loc13_] = this._nameContent;
                  return;
               }
            }
         }
         var _loc12_:* = this._displayIdx++;
         this._displayList[_loc12_] = this._nameTxt;
      }
      
      private function createNecklaceItem() : void
      {
         var _loc3_:* = undefined;
         var _loc1_:InventoryItemInfo = null;
         var _loc2_:int = 0;
         if(this._info.CategoryID == 14)
         {
            this._necklaceItem.text = LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.life") + ":" + LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.advance") + this._info.Property1 + "%";
            _loc1_ = this._info as InventoryItemInfo;
            if(_loc1_ && _loc1_.Place == 12 && _loc1_.UserID == PlayerInfoViewControl.currentPlayer.ID && PlayerInfoViewControl.currentPlayer.necklaceLevel > 0)
            {
               _loc2_ = StoreEquipExperience.getNecklaceStrengthPlus(PlayerInfoViewControl.currentPlayer.necklaceLevel);
               this._necklaceItem.text += LanguageMgr.GetTranslation("bagAndInfo.bag.NecklacePtetrochemicalView.goodTipII",_loc2_);
            }
            this._necklaceItem.textColor = ITEM_NECKLACE_COLOR;
            _loc3_ = this._displayIdx++;
            this._displayList[_loc3_] = this._necklaceItem;
         }
         else if(this._info.CategoryID == EquipType.HEALSTONE)
         {
            this._necklaceItem.text = LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.life") + ":" + LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.reply") + this._info.Property2;
            this._necklaceItem.textColor = ITEM_NECKLACE_COLOR;
            _loc3_ = this._displayIdx++;
            this._displayList[_loc3_] = this._necklaceItem;
         }
      }
      
      private function createQualityItem() : void
      {
         var _loc1_:FilterFrameText = this._qualityItem.foreItems[0] as FilterFrameText;
         _loc1_.text = QualityType.QUALITY_STRING[this._info.Quality];
         _loc1_.textColor = QualityType.QUALITY_COLOR[this._info.Quality];
         var _loc2_:* = this._displayIdx++;
         this._displayList[_loc2_] = this._qualityItem;
      }
      
      private function createCategoryItem() : void
      {
         var _loc1_:FilterFrameText = this._typeItem.foreItems[0] as FilterFrameText;
         var _loc2_:Array = EquipType.PARTNAME;
         _loc1_.text = EquipType.PARTNAME[this._info.CategoryID];
         var _loc3_:* = this._displayIdx++;
         this._displayList[_loc3_] = this._typeItem;
      }
      
      private function createMainProperty() : void
      {
         var _loc1_:String = "";
         var _loc2_:int = 0;
         var _loc3_:FilterFrameText = this._mainPropertyItem.foreItems[0] as FilterFrameText;
         var _loc4_:ScaleFrameImage = this._mainPropertyItem.backItem as ScaleFrameImage;
         var _loc5_:InventoryItemInfo = this._info as InventoryItemInfo;
         GhostStarContainer(this._mainPropertyItem.foreItems[1]).visible = false;
         GhostStarContainer(this._armAngleItem.foreItems[1]).visible = false;
         this._autoGhostWidth = 0;
         var _loc6_:uint = 0;
          var _loc7_:* = NaN;
          var _loc8_:* = NaN;
          var _property7Difference:int = 0;
         var _loc9_:PlayerInfo = PlayerInfoViewControl.currentPlayer || PlayerManager.Instance.Self;
         if(EquipType.isArm(this._info))
         {
            _loc7_ = 0;
            if(Boolean(_loc5_) && _loc5_.StrengthenLevel > 0)
            {
               _loc2_ = _loc5_.isGold ? int(_loc5_.StrengthenLevel + 1) : int(_loc5_.StrengthenLevel);
               _loc7_ = Number(StaticFormula.getHertAddition(int(_loc5_.Property7),_loc2_));
            }
            _loc4_.setFrame(1);
            _loc1_ = (_loc6_ = uint(_loc7_ + (!!this._ghostPropertyData ? this._ghostPropertyData.mainProperty : 0))) > 0 ? "(+" + _loc6_ + ")" : "";
             _property7Difference = this.getProperty7Difference(_loc5_);
             _loc3_.htmlText = " " + this._info.Property7.toString() + _loc1_ + this.formatPropertyDifference(_property7Difference);
            FilterFrameText(this._armAngleItem.foreItems[0]).text = " " + this._info.Property5 + "°~" + this._info.Property6 + "°";
            var _loc10_:* = this._displayIdx++;
            this._displayList[_loc10_] = this._mainPropertyItem;
            var _loc11_:* = this._displayIdx++;
            this._displayList[_loc11_] = this._armAngleItem;
            if(this._ghostPropertyData != null)
            {
               this._ghostStartsContainer = this._armAngleItem.foreItems[1] as GhostStarContainer;
               this._ghostStartsContainer.x = this._armAngleItem.foreItems[0].width + this._armAngleItem.foreItems[0].x;
               this._ghostStartsContainer.y = this._armAngleItem.foreItems[0].y + 8;
               this._ghostStartsContainer.maxLv = EquipGhostManager.getInstance().model.topLvDic[this._info.CategoryID == 27 ? 7 : this._info.CategoryID];
               this._ghostStartsContainer.level = _loc9_.getGhostDataByCategoryID(this._info.CategoryID).level;
               this._ghostStartsContainer.visible = true;
               this._autoGhostWidth = this._ghostStartsContainer.x + this._ghostStartsContainer.width;
            }
         }
         else if(EquipType.isHead(this._info) || EquipType.isCloth(this._info))
         {
            _loc8_ = 0;
            if(Boolean(_loc5_) && _loc5_.StrengthenLevel > 0)
            {
               _loc2_ = _loc5_.isGold ? int(_loc5_.StrengthenLevel + 1) : int(_loc5_.StrengthenLevel);
               _loc8_ = Number(StaticFormula.getDefenseAddition(int(_loc5_.Property7),_loc2_));
            }
            _loc4_.setFrame(2);
            _loc1_ = (_loc6_ = uint(_loc8_ + (this._ghostPropertyData != null ? this._ghostPropertyData.mainProperty : 0))) > 0 ? "(+" + _loc6_ + ")" : "";
             _property7Difference = this.getProperty7Difference(_loc5_);
             _loc3_.htmlText = " " + this._info.Property7.toString() + _loc1_ + this.formatPropertyDifference(_property7Difference);
            _loc10_ = this._displayIdx++;
            this._displayList[_loc10_] = this._mainPropertyItem;
            if(Boolean(_loc5_) && _loc5_.isGold)
            {
               FilterFrameText(this._otherHp.foreItems[0]).text = _loc5_.Boold.toString();
               _loc11_ = this._displayIdx++;
               this._displayList[_loc11_] = this._otherHp;
            }
            if(this._ghostPropertyData != null)
            {
               this._ghostStartsContainer = this._mainPropertyItem.foreItems[1] as GhostStarContainer;
               this._ghostStartsContainer.maxLv = EquipGhostManager.getInstance().model.topLvDic[this._info.CategoryID == 27 ? 7 : this._info.CategoryID];
               this._ghostStartsContainer.x = this._mainPropertyItem.foreItems[0].width + this._mainPropertyItem.foreItems[0].x;
               this._ghostStartsContainer.y = this._mainPropertyItem.foreItems[0].y + 8;
               this._ghostStartsContainer.level = _loc9_.getGhostDataByCategoryID(this._info.CategoryID).level;
               this._ghostStartsContainer.visible = true;
               this._autoGhostWidth = this._ghostStartsContainer.x + this._ghostStartsContainer.width;
            }
         }
         else if(StaticFormula.isDeputyWeapon(this._info))
         {
            if(this._info.Property3 == "32")
            {
               if(Boolean(_loc5_) && _loc5_.StrengthenLevel > 0)
               {
                  _loc2_ = _loc5_.isGold ? int(_loc5_.StrengthenLevel + 1) : int(_loc5_.StrengthenLevel);
                  _loc1_ = "(+" + StaticFormula.getRecoverHPAddition(int(_loc5_.Property7),_loc2_) + ")";
               }
               _loc4_.setFrame(3);
            }
            else
            {
               if(Boolean(_loc5_) && _loc5_.StrengthenLevel > 0)
               {
                  _loc2_ = _loc5_.isGold ? int(_loc5_.StrengthenLevel + 1) : int(_loc5_.StrengthenLevel);
                  _loc1_ = "(+" + StaticFormula.getDefenseAddition(int(_loc5_.Property7),_loc2_) + ")";
               }
               _loc4_.setFrame(4);
            }
             _property7Difference = this.getProperty7Difference(_loc5_);
             _loc3_.htmlText = " " + this._info.Property7.toString() + _loc1_ + this.formatPropertyDifference(_property7Difference);
            _loc10_ = this._displayIdx++;
            this._displayList[_loc10_] = this._mainPropertyItem;
         }
      }
	  
	  private function careteEXP() : void
      {
         var _loc1_:FilterFrameText = _expItem.foreItems[0] as FilterFrameText;
         if(EquipType.canBringUp(_info))
         {
            _loc1_.text = _exp + "/" + _UpExp;
            _displayList[_displayIdx++] = _expItem;
         }
      }
      
       private function createProperties() : void
       {
          var item:InventoryItemInfo = this._info as InventoryItemInfo;
          var template:ItemTemplateInfo = tooltipCompositionFreeTemplate(this._info);
          var source:ItemTemplateInfo = template != null ? template : this._info;
          var target:InventoryItemInfo = null;
          if(item != null && !this.isCurrentlyEquipped(item))
          {
             // Use one equipped reference for all four attributes.
             target = this.getEquippedItemForComparison(item,0);
          }
          var labels:Array = ["Ataque","Defesa","Agilidade","Sorte"];
          var fields:Array = [this._attackTxt,this._defenseTxt,this._agilityTxt,this._luckTxt];
          var ghost:Array = [0,0,0,0];
          if(this._ghostPropertyData != null)
          {
             ghost = [this._ghostPropertyData.attack,this._ghostPropertyData.defend,this._ghostPropertyData.agility,this._ghostPropertyData.lucky];
          }
          for(var i:int = 0; i < fields.length; i++)
          {
             var field:FilterFrameText = fields[i] as FilterFrameText;
             var baseValue:int = tooltipBaseProperty(source,i);
             var compose:int = tooltipComposeProperty(item,i);
             var difference:int = target != null && !this.isEvolutionTipMode() ? this.getPropertyDifference(item,target,i) : 0;
             field.text = "";
             if(baseValue != 0 || compose != 0 || difference != 0 || ghost[i] > 0)
             {
                field.htmlText = tooltipAttributeWithComposition(labels[i],baseValue,compose) + (ghost[i] > 0 ? LanguageMgr.GetTranslation("equipGhost.tip",String(ghost[i])) : "") + this.formatPropertyDifference(difference);
                field.width = Math.ceil(field.textWidth) + 6;
                field.height = Math.ceil(field.textHeight) + 4;
                this._displayList[this._displayIdx++] = field;
             }
          }
       }

       // Composition is display-only here; never write to InventoryItemInfo.
       public static function tooltipComposeProperty(item:InventoryItemInfo,index:int) : int
       {
          if(item == null) return 0;
          switch(index)
          {
             case 0: return item.AttackCompose;
             case 1: return item.DefendCompose;
             case 2: return item.AgilityCompose;
             case 3: return item.LuckCompose;
          }
          return 0;
       }

       public static function tooltipCompositionFreeTemplate(info:ItemTemplateInfo) : ItemTemplateInfo
       {
          if(info == null) return null;
          if(!(info is InventoryItemInfo)) return info;
          if(ItemManager.Instance == null) return null;
          var template:ItemTemplateInfo = ItemManager.Instance.getTemplateById(info.TemplateID);
          return template != null && !(template is InventoryItemInfo) && template.CategoryID == info.CategoryID ? template : null;
       }

       public static function tooltipBaseProperty(info:ItemTemplateInfo,index:int) : int
       {
          if(info == null) return 0;
          switch(index)
          {
             case 0: return info.Attack;
             case 1: return info.Defence;
             case 2: return info.Agility;
             case 3: return info.Luck;
          }
          return 0;
       }

       public static function tooltipAttributeWithComposition(label:String,baseValue:int,compose:int) : String
       {
          var result:String = "<font color='#FFD700'>" + label + ": " + baseValue + "</font>";
          if(compose != 0)
          {
             result += " <font color='#C88CFF'>(" + (compose > 0 ? "+" : "") + compose + ")</font>";
          }
          return result;
       }

       private function createTrinketIndicator() : void
       {
          var frame:int = 0;
          this._fusionLevelImage.visible = false;
          if(this._info == null)
          {
             return;
          }
          if(EquipType.isRongLing(this._info))
          {
             frame = 3;
          }
          else if(this._info.CategoryID == EquipType.RING || this._info.CategoryID == EquipType.TEMPRING)
          {
             frame = 2;
          }
          else if(this._info.CategoryID == EquipType.ARMLET || this._info.CategoryID == EquipType.TEMPARMLET)
          {
             frame = 1;
          }
          if(frame > 0)
          {
             this._fusionLevelImage.setFrame(frame);
             this._fusionLevelImage.visible = true;
             this._fusionLevelImage.x = this._nameTxt.x + this._nameTxt.textWidth + 4;
             this._fusionLevelImage.y = this._nameTxt.y;
             addChild(this._fusionLevelImage);
          }
       }

         private function getEquippedItemForComparison(param1:InventoryItemInfo, param2:int = 0) : InventoryItemInfo
         {
            var slots:Array = null;
            var candidate:InventoryItemInfo = null;
            var equipped:InventoryItemInfo = null;
              var best:int = int.MIN_VALUE;
            var value:int = 0;
            var i:int = 0;
            if(param1 == null || param1.BagType != BagInfo.EQUIPBAG || !param1.CanEquip)
            {
               return null;
            }
            slots = this.getComparisonSlots(param1);
            while(i < slots.length)
            {
               candidate = PlayerManager.Instance.Self.Bag.getItemAt(int(slots[i]));
                if(candidate != null && candidate.CanEquip && !this.isSameItem(candidate,param1) && this.isComparableEquipment(candidate,param1))
                {
                   value = this.getComparableProperty(candidate,param2);
                    if(equipped == null || value > best)
                  {
                     equipped = candidate;
                     best = value;
                  }
               }
               i++;
            }
            return equipped;
         }

         private function getPropertyDifference(param1:InventoryItemInfo, param2:InventoryItemInfo, param3:int) : int
         {
            if(param1 == null || this.isCurrentlyEquipped(param1)) return 0;
            if(param2 == null) param2 = this.getEquippedItemForComparison(param1,param3);
            if(param3 != 4)
            {
               if(param2 == null || this.isSameItem(param1,param2) || !this.isComparableEquipment(param1,param2)) return 0;
               if(tooltipCompositionFreeTemplate(param1) == null || tooltipCompositionFreeTemplate(param2) == null) return 0;
            }
            return this.getComparableProperty(param1,param3) - this.getComparableProperty(param2,param3);
         }

         private function getComparableProperty(param1:InventoryItemInfo, param2:int) : int
         {
            if(param1 == null) return 0;
            if(param2 == 4) return this.getProperty7Value(param1);
            return tooltipBaseProperty(tooltipCompositionFreeTemplate(param1),param2);
         }

          private function getComparisonSlots(param1:InventoryItemInfo):Array
         {
            var slots:Array = EquipType.CategeryIdToPlace(param1.CategoryID).concat();
            if(EquipType.isWeddingRing(param1) && slots.indexOf(16) < 0)
            {
               slots.push(16);
            }
             return slots;
          }

          private function isComparableEquipment(param1:InventoryItemInfo,param2:InventoryItemInfo):Boolean
          {
             if(param1 == null || param2 == null)
             {
                return false;
             }
             if(param1.CategoryID == param2.CategoryID)
             {
                return true;
             }
             return (param1.CategoryID == EquipType.RING || param1.CategoryID == EquipType.TEMPRING) &&
                    (param2.CategoryID == EquipType.RING || param2.CategoryID == EquipType.TEMPRING) ||
                    (param1.CategoryID == EquipType.ARMLET || param1.CategoryID == EquipType.TEMPARMLET) &&
                    (param2.CategoryID == EquipType.ARMLET || param2.CategoryID == EquipType.TEMPARMLET);
          }

         private function isSameItem(param1:InventoryItemInfo,param2:InventoryItemInfo):Boolean
         {
            return param1 == param2 || (param1 != null && param2 != null && param1.ItemID > 0 && param1.ItemID == param2.ItemID);
         }

         private function isCurrentlyEquipped(param1:InventoryItemInfo):Boolean
         {
            var slots:Array = this.getComparisonSlots(param1);
            var i:int = 0;
            while(i < slots.length)
            {
               if(this.isSameItem(PlayerManager.Instance.Self.Bag.getItemAt(int(slots[i])),param1))
               {
                  return true;
               }
               i++;
            }
            return false;
         }

         private function getProperty7Difference(param1:InventoryItemInfo):int
         {
            return this.getPropertyDifference(param1,null,4);
         }

         private function getProperty7Value(param1:InventoryItemInfo):int
         {
            var base:int = int(param1.Property7);
            var level:int = param1.isGold ? param1.StrengthenLevel + 1 : param1.StrengthenLevel;
            if(level <= 0)
            {
               return base;
            }
            if(EquipType.isArm(param1))
            {
               return base + int(StaticFormula.getHertAddition(base,level));
            }
            if(EquipType.isHead(param1) || EquipType.isCloth(param1))
            {
               return base + int(StaticFormula.getDefenseAddition(base,level));
            }
            if(StaticFormula.isDeputyWeapon(param1))
            {
               return base + (param1.Property3 == "32" ? int(StaticFormula.getRecoverHPAddition(base,level)) : int(StaticFormula.getDefenseAddition(base,level)));
            }
            return base;
         }

        private function formatPropertyDifference(param1:int) : String
        {
           var label:String = LanguageMgr.GetTranslation("goodTip.equipComparison");
           if(label == null || label.length == 0 || label == "goodTip.equipComparison")
           {
              label = "Ao equipar";
           }
           if(param1 > 0)
           {
                return " <font color='#" + this.formatColor(PROPERTY_BETTER_COLOR) + "'>(+" + String(param1) + " " + label + ")</font>";
           }
           if(param1 < 0)
           {
                return " <font color='#" + this.formatColor(PROPERTY_WORSE_COLOR) + "'>(" + String(param1) + " " + label + ")</font>";
          }
          return "";
        }

        private function formatColor(param1:uint) : String
        {
           var color:String = param1.toString(16).toUpperCase();
           while(color.length < 6)
           {
              color = "0" + color;
           }
           return color;
        }
       
       private function createHoleItem() : void
      {
         var _loc1_:Array = null;
         var _loc2_:Array = null;
         var _loc3_:InventoryItemInfo = null;
         var _loc4_:int = 0;
         var _loc5_:String = null;
         var _loc6_:Array = null;
         var _loc7_:FilterFrameText = null;
         var _loc8_:int = 0;
         if(!StringHelper.isNullOrEmpty(this._info.Hole))
         {
            _loc1_ = [];
            _loc2_ = this._info.Hole.split("|");
            _loc3_ = this._info as InventoryItemInfo;
            if(_loc2_.length > 0 && String(_loc2_[0]) != "" && _loc3_ != null)
            {
               _loc4_ = 0;
               while(_loc4_ < _loc2_.length)
               {
                  _loc5_ = String(_loc2_[_loc4_]);
                  _loc6_ = _loc5_.split(",");
                  if(_loc4_ < 4)
                  {
                     if(int(_loc6_[0]) > 0 && int(_loc6_[0]) - _loc3_.StrengthenLevel <= 3 || this.getHole(_loc3_,_loc4_ + 1) >= 0)
                     {
                        _loc8_ = int(_loc6_[0]);
                        _loc7_ = this.createSingleHole(_loc3_,_loc4_,_loc8_,_loc6_[1]);
                        var _loc9_:* = this._displayIdx++;
                        this._displayList[_loc9_] = _loc7_;
                     }
                  }
                  else if(_loc3_["Hole" + (_loc4_ + 1) + "Level"] >= 1 || _loc3_["Hole" + (_loc4_ + 1)] > 0)
                  {
                     _loc7_ = this.createSingleHole(_loc3_,_loc4_,int.MAX_VALUE,_loc6_[1]);
                     _loc9_ = this._displayIdx++;
                     this._displayList[_loc9_] = _loc7_;
                  }
                  _loc4_++;
               }
            }
         }
      }
      
      private function creatLevel() : void
      {
         if(this._info.CategoryID == 50 || this._info.CategoryID == 51 || this._info.CategoryID == 52)
         {
            this._levelTxt.text = LanguageMgr.GetTranslation("ddt.petEquipLevel",this._info.Property2);
            var _loc1_:* = this._displayIdx++;
            this._displayList[_loc1_] = this._levelTxt;
         }
      }
      
      private function creatGemstone() : void
      {
         var _loc11_:* = undefined;
         var _loc1_:InventoryItemInfo = null;
         var _loc2_:int = 0;
         var _loc3_:FilterFrameText = null;
         var _loc4_:GemstonTipItem = null;
         var _loc5_:int = 0;
         var _loc6_:String = null;
         var _loc7_:int = 0;
         var _loc8_:Object = null;
         var _loc9_:* = null;
         var _loc10_:* = null;
         if(this._info is InventoryItemInfo)
         {
            _loc1_ = this._info as InventoryItemInfo;
            if(Boolean(_loc1_.gemstoneList))
            {
               if(_loc1_.gemstoneList.length == 0)
               {
                  return;
               }
               _loc2_ = 0;
               _loc9_ = LanguageMgr.GetTranslation("ddt.gemstone.curInfo.GoldenAddAttack");
               _loc10_ = LanguageMgr.GetTranslation("ddt.gemstone.curInfo.GoldenReduceDamage");
               while(_loc2_ < 3)
               {
                  if(_loc1_.gemstoneList[_loc2_].level > 0)
                  {
                     _loc3_ = ComponentFactory.Instance.creatComponentByStylename("core.GoodsTipItemNameTxtString");
                     _loc4_ = new GemstonTipItem();
                     _loc11_ = this._displayIdx++;
                     this._displayList[_loc11_] = _loc4_;
                     _loc5_ = _loc1_.gemstoneList[_loc2_].level;
                     if(_loc1_.gemstoneList[_loc2_].fightSpiritId == 100001)
                     {
                        if(_loc1_.gemstoneList[_loc2_].level == 6)
                        {
                           _loc6_ = LanguageMgr.GetTranslation("ddt.gemstone.curInfo.goldenGemstoneAtc",GemstoneManager.Instance.redInfoList[_loc5_].attack + _loc9_);
                        }
                        else
                        {
                           _loc6_ = LanguageMgr.GetTranslation("ddt.gemstone.curInfo.redGemstoneAtc",_loc5_,GemstoneManager.Instance.redInfoList[_loc5_].attack);
                        }
                        _loc7_ = GemstoneManager.Instance.redInfoList[_loc5_].attack;
                     }
                     else if(_loc1_.gemstoneList[_loc2_].fightSpiritId == 100002)
                     {
                        if(_loc1_.gemstoneList[_loc2_].level == 6)
                        {
                           _loc6_ = LanguageMgr.GetTranslation("ddt.gemstone.curInfo.goldenGemstoneDef",GemstoneManager.Instance.bluInfoList[_loc5_].defence + _loc10_);
                        }
                        else
                        {
                           _loc6_ = LanguageMgr.GetTranslation("ddt.gemstone.curInfo.bluGemstoneDef",_loc5_,GemstoneManager.Instance.bluInfoList[_loc5_].defence);
                        }
                        _loc7_ = GemstoneManager.Instance.bluInfoList[_loc5_].defence;
                     }
                     else if(_loc1_.gemstoneList[_loc2_].fightSpiritId == 100003)
                     {
                        if(_loc1_.gemstoneList[_loc2_].level == 6)
                        {
                           _loc6_ = LanguageMgr.GetTranslation("ddt.gemstone.curInfo.goldenGemstoneAgi",GemstoneManager.Instance.greInfoList[_loc5_].agility + _loc9_);
                        }
                        else
                        {
                           _loc6_ = LanguageMgr.GetTranslation("ddt.gemstone.curInfo.gesGemstoneAgi",_loc5_,GemstoneManager.Instance.greInfoList[_loc5_].agility);
                        }
                        _loc7_ = GemstoneManager.Instance.greInfoList[_loc5_].agility;
                     }
                     else if(_loc1_.gemstoneList[_loc2_].fightSpiritId == 100004)
                     {
                        if(_loc1_.gemstoneList[_loc2_].level == 6)
                        {
                           _loc6_ = LanguageMgr.GetTranslation("ddt.gemstone.curInfo.goldenGemstoneLuk",GemstoneManager.Instance.yelInfoList[_loc5_].luck + _loc10_);
                        }
                        else
                        {
                           _loc6_ = LanguageMgr.GetTranslation("ddt.gemstone.curInfo.yelGemstoneLuk",_loc5_,GemstoneManager.Instance.yelInfoList[_loc5_].luck);
                        }
                        _loc7_ = GemstoneManager.Instance.yelInfoList[_loc5_].luck;
                     }
                     else if(_loc1_.gemstoneList[_loc2_].fightSpiritId == 100005)
                     {
                        if(_loc1_.gemstoneList[_loc2_].level == 6)
                        {
                           _loc6_ = LanguageMgr.GetTranslation("ddt.gemstone.curInfo.goldenGemstoneHp",GemstoneManager.Instance.purpleInfoList[_loc5_].blood + _loc10_);
                        }
                        else
                        {
                           _loc6_ = LanguageMgr.GetTranslation("ddt.gemstone.curInfo.purpleGemstoneLuk",_loc5_,GemstoneManager.Instance.purpleInfoList[_loc5_].blood);
                        }
                        _loc7_ = GemstoneManager.Instance.purpleInfoList[_loc5_].blood;
                     }
                     _loc8_ = new Object();
                     _loc8_.id = _loc1_.gemstoneList[_loc2_].fightSpiritId;
                     _loc8_.str = _loc6_;
                     _loc4_.setInfo(_loc8_);
                  }
                  _loc2_++;
               }
            }
         }
      }
      
      private function createSingleHole(param1:InventoryItemInfo, param2:int, param3:int, param4:int) : FilterFrameText
      {
         var _loc5_:ItemTemplateInfo = null;
         var _loc6_:int = 0;
         var _loc7_:FilterFrameText = this._holes[param2];
         var _loc8_:int = this.getHole(param1,param2 + 1);
         if(param1.StrengthenLevel >= param3)
         {
            if(_loc8_ <= 0)
            {
               _loc7_.text = this.getHoleType(param4) + ":" + LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.holeenable");
               _loc7_.textColor = ITEM_HOLES_COLOR;
            }
            else
            {
               _loc5_ = ItemManager.Instance.getTemplateById(_loc8_);
               if(Boolean(_loc5_))
               {
                  _loc7_.text = _loc5_.Data;
                  _loc7_.textColor = ITEM_HOLE_RESERVE_COLOR;
               }
            }
         }
         else if(param2 >= 4)
         {
            _loc6_ = int(param1["Hole" + (param2 + 1) + "Level"]);
            if(_loc8_ > 0)
            {
               _loc5_ = ItemManager.Instance.getTemplateById(_loc8_);
               _loc7_.text = _loc5_.Data + LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.holeLv",param1["Hole" + (param2 + 1) + "Level"]);
               if(Math.floor(_loc5_.Level + 1 >> 1) <= _loc6_)
               {
                  _loc7_.textColor = ITEM_HOLE_RESERVE_COLOR;
               }
               else
               {
                  _loc7_.textColor = ITEM_HOLE_GREY_COLOR;
               }
            }
            else
            {
               _loc7_.text = this.getHoleType(param4) + StringHelper.format(LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.holeLv",param1["Hole" + (param2 + 1) + "Level"]));
               _loc7_.textColor = ITEM_HOLES_COLOR;
            }
         }
         else if(_loc8_ <= 0)
         {
            _loc7_.text = this.getHoleType(param4) + StringHelper.format(LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.holerequire"),param3.toString());
            _loc7_.textColor = ITEM_HOLE_GREY_COLOR;
         }
         else
         {
            _loc5_ = ItemManager.Instance.getTemplateById(_loc8_);
            if(Boolean(_loc5_))
            {
               _loc7_.text = _loc5_.Data + StringHelper.format(LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.holerequire"),param3.toString());
               _loc7_.textColor = ITEM_HOLE_GREY_COLOR;
            }
         }
         return _loc7_;
      }
      
      public function getHole(param1:InventoryItemInfo, param2:int) : int
      {
         return int(param1["Hole" + param2.toString()]);
      }
      
      private function getHoleType(param1:int) : String
      {
         switch(param1)
         {
            case 1:
               return LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.trianglehole");
            case 2:
               return LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.recthole");
            case 3:
               return LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.ciclehole");
            default:
               return LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.unknowhole");
         }
      }
      
      private function createOperationItem() : void
      {
         var _loc1_:uint = 0;
         if(this._info.NeedLevel > 1)
         {
            if(PlayerManager.Instance.Self.Grade >= this._info.NeedLevel)
            {
               _loc1_ = ITEM_NEED_LEVEL_COLOR;
            }
            else
            {
               _loc1_ = ITEM_NEED_LEVEL_FAILED_COLOR;
            }
            this._needLevelTxt.text = LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.need") + ":" + String(this._info.NeedLevel);
            this._needLevelTxt.textColor = _loc1_;
            var _loc3_:* = this._displayIdx++;
            this._displayList[_loc3_] = this._needLevelTxt;
         }
         if(this._info.NeedSex == 1)
         {
            this._needSexTxt.text = LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.man");
            this._needSexTxt.textColor = PlayerManager.Instance.Self.Sex ? uint(ITEM_NEED_SEX_COLOR) : uint(ITEM_NEED_SEX_FAILED_COLOR);
            _loc3_ = this._displayIdx++;
            this._displayList[_loc3_] = this._needSexTxt;
         }
         else if(this._info.NeedSex == 2)
         {
            this._needSexTxt.text = LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.woman");
            this._needSexTxt.textColor = PlayerManager.Instance.Self.Sex ? uint(ITEM_NEED_SEX_FAILED_COLOR) : uint(ITEM_NEED_SEX_COLOR);
            _loc3_ = this._displayIdx++;
            this._displayList[_loc3_] = this._needSexTxt;
         }
         var _loc2_:String = "";
         if(this._info.CanStrengthen && this._info.CanCompose)
         {
            _loc2_ = LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.may");
            if(EquipType.isRongLing(this._info))
            {
               _loc2_ += LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.melting");
            }
            this._upgradeType.text = _loc2_;
            this._upgradeType.textColor = ITEM_UPGRADE_TYPE_COLOR;
            _loc3_ = this._displayIdx++;
            this._displayList[_loc3_] = this._upgradeType;
         }
         else if(this._info.CanCompose)
         {
            _loc2_ = LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.compose");
            if(EquipType.isRongLing(this._info))
            {
               _loc2_ += LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.melting");
            }
            this._upgradeType.text = _loc2_;
            this._upgradeType.textColor = ITEM_UPGRADE_TYPE_COLOR;
            _loc3_ = this._displayIdx++;
            this._displayList[_loc3_] = this._upgradeType;
         }
         else if(this._info.CanStrengthen)
         {
            _loc2_ = LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.strong");
            if(EquipType.isRongLing(this._info))
            {
               _loc2_ += LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.melting");
            }
            this._upgradeType.text = _loc2_;
            this._upgradeType.textColor = ITEM_UPGRADE_TYPE_COLOR;
            _loc3_ = this._displayIdx++;
            this._displayList[_loc3_] = this._upgradeType;
         }
         else if(EquipType.isRongLing(this._info))
         {
            _loc2_ += LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.canmelting");
            this._upgradeType.text = _loc2_;
            this._upgradeType.textColor = ITEM_UPGRADE_TYPE_COLOR;
            _loc3_ = this._displayIdx++;
            this._displayList[_loc3_] = this._upgradeType;
         }
      }
      
      private function createDescript() : void
      {
         if(this._info.Description == "")
         {
            return;
         }
         this._descriptionTxt.text = this._info.Description;
         this._descriptionTxt.height = this._descriptionTxt.textHeight + 10;
         var _loc1_:* = this._displayIdx++;
         this._displayList[_loc1_] = this._descriptionTxt;
      }
      
      private function ShowBound(param1:InventoryItemInfo) : Boolean
      {
         return param1.CategoryID != EquipType.SEED && param1.CategoryID != EquipType.MANURE && param1.CategoryID != EquipType.VEGETABLE;
      }
      
      private function createBindType() : void
      {
         if(SyahManager.Instance.inView)
         {
            return;
         }
         var _loc1_:InventoryItemInfo = this._info as InventoryItemInfo;
         if(_loc1_ && this.ShowBound(_loc1_) && _loc1_.isShowBind)
         {
            if(_loc1_.IsVisleBound == true)
            {
               this._boundImage.setFrame(_loc1_.IsBinds ? int(BOUND) : int(UNBOUND));
               PositionUtils.setPos(this._boundImage,this._bindImageOriginalPos);
               addChild(this._boundImage);
            }
            if(!_loc1_.IsBinds)
            {
               if(_loc1_.BindType == 3)
               {
                  this._bindTypeTxt.text = LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.bangding");
                  this._bindTypeTxt.textColor = ITEM_NORMAL_COLOR;
                  var _loc2_:* = this._displayIdx++;
                  this._displayList[_loc2_] = this._bindTypeTxt;
               }
               else if(this._info.BindType == 2)
               {
                  this._bindTypeTxt.text = LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.zhuangbei");
                  this._bindTypeTxt.textColor = ITEM_NORMAL_COLOR;
                  _loc2_ = this._displayIdx++;
                  this._displayList[_loc2_] = this._bindTypeTxt;
               }
               else if(this._info.BindType == 4)
               {
                  if(Boolean(this._boundImage.parent))
                  {
                     this._boundImage.parent.removeChild(this._boundImage);
                  }
               }
            }
         }
         else if(Boolean(this._boundImage.parent))
         {
            this._boundImage.parent.removeChild(this._boundImage);
         }
      }
      
      private function createRemainTime() : void
      {
         var _loc1_:Number = NaN;
         var _loc2_:InventoryItemInfo = null;
         var _loc3_:Number = NaN;
         var _loc4_:Number = NaN;
         var _loc5_:String = null;
         var _loc6_:Number = NaN;
         var _loc7_:String = null;
         var _loc8_:String = null;
         var _loc9_:uint = 0;
         if(Boolean(this._remainTimeBg.parent))
         {
            this._remainTimeBg.parent.removeChild(this._remainTimeBg);
         }
         if(this._info is InventoryItemInfo)
         {
            _loc2_ = this._info as InventoryItemInfo;
            _loc3_ = _loc2_.getRemainDate();
            _loc4_ = _loc2_.getColorValidDate();
            _loc5_ = _loc2_.CategoryID == EquipType.ARM ? LanguageMgr.GetTranslation("bag.changeColor.tips.armName") : "";
            if(_loc4_ > 0 && _loc4_ != int.MAX_VALUE)
            {
               if(_loc4_ >= 1)
               {
                  this._remainTimeTxt.text = (_loc2_.IsUsed ? LanguageMgr.GetTranslation("bag.changeColor.tips.name") + LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.less") : LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.time")) + Math.ceil(_loc4_) + LanguageMgr.GetTranslation("shop.ShopIIShoppingCarItem.day");
                  this._remainTimeTxt.textColor = ITEM_NORMAL_COLOR;
                  var _loc10_:* = this._displayIdx++;
                  this._displayList[_loc10_] = this._remainTimeTxt;
               }
               else
               {
                  _loc6_ = Math.floor(_loc4_ * 24);
                  if(_loc6_ < 1)
                  {
                     _loc6_ = 1;
                  }
                  this._remainTimeTxt.text = (_loc2_.IsUsed ? LanguageMgr.GetTranslation("bag.changeColor.tips.name") + LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.less") : LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.time")) + _loc6_ + LanguageMgr.GetTranslation("hours");
                  this._remainTimeTxt.textColor = ITEM_NORMAL_COLOR;
                  _loc10_ = this._displayIdx++;
                  this._displayList[_loc10_] = this._remainTimeTxt;
               }
            }
            if(_loc3_ == int.MAX_VALUE)
            {
               this._remainTimeTxt.text = LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.use");
               this._remainTimeTxt.textColor = ITEM_ETERNAL_COLOR;
               _loc10_ = this._displayIdx++;
               this._displayList[_loc10_] = this._remainTimeTxt;
            }
            else if(_loc3_ > 0)
            {
               if(_loc3_ > 1)
               {
                  _loc1_ = Math.ceil(_loc3_);
                  this._remainTimeTxt.text = (_loc2_.IsUsed ? _loc5_ + LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.less") : LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.time")) + "  " + _loc1_ + "  " + LanguageMgr.GetTranslation("shop.ShopIIShoppingCarItem.day");
                  this._remainTimeTxt.textColor = ITEM_NORMAL_COLOR;
                  _loc10_ = this._displayIdx++;
                  this._displayList[_loc10_] = this._remainTimeTxt;
               }
               else
               {
                  _loc1_ = Math.floor(_loc3_ * 24);
                  _loc1_ = _loc1_ < 1 ? Number(1) : Number(_loc1_);
                  this._remainTimeTxt.text = (_loc2_.IsUsed ? _loc5_ + LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.less") : LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.time")) + "  " + _loc1_ + "  " + LanguageMgr.GetTranslation("hours");
                  this._remainTimeTxt.textColor = ITEM_NORMAL_COLOR;
                  _loc10_ = this._displayIdx++;
                  this._displayList[_loc10_] = this._remainTimeTxt;
               }
               addChild(this._remainTimeBg);
            }
            else if(!isNaN(_loc3_))
            {
               this._remainTimeTxt.text = LanguageMgr.GetTranslation("tank.view.bagII.GoodsTipPanel.over");
               this._remainTimeTxt.textColor = ITEM_PAST_DUE_COLOR;
               _loc10_ = this._displayIdx++;
               this._displayList[_loc10_] = this._remainTimeTxt;
            }
            _loc7_ = null;
            _loc8_ = null;
            _loc9_ = 0;
            if(_loc2_.isHasLatentEnergy)
            {
               _loc7_ = TimeManager.Instance.getMaxRemainDateStr(_loc2_.latentEnergyEndTime,2);
               _loc8_ = this._remainTimeTxt.text;
               _loc8_ += LanguageMgr.GetTranslation("ddt.latentEnergy.tipRemainDateTxt",_loc7_);
               _loc9_ = this._remainTimeTxt.textColor;
               this._remainTimeTxt.text = _loc8_;
               this._remainTimeTxt.textColor = _loc9_;
            }
         }
      }
      
      private function createGoldRemainTime() : void
      {
         var _loc1_:Number = NaN;
         var _loc2_:InventoryItemInfo = null;
         var _loc3_:Number = NaN;
         var _loc4_:Number = NaN;
         var _loc5_:String = null;
         if(SyahManager.Instance.inView)
         {
            return;
         }
         if(Boolean(this._remainTimeBg.parent))
         {
            this._remainTimeBg.parent.removeChild(this._remainTimeBg);
         }
         if(this._info is InventoryItemInfo)
         {
            _loc2_ = this._info as InventoryItemInfo;
            _loc3_ = _loc2_.getGoldRemainDate();
            _loc4_ = _loc2_.goldValidDate;
            _loc5_ = _loc2_.goldBeginTime;
            if((this._info as InventoryItemInfo).isGold)
            {
               if(_loc3_ >= 1)
               {
                  _loc1_ = Math.ceil(_loc3_);
                  this._goldRemainTimeTxt.text = LanguageMgr.GetTranslation("wishBead.GoodsTipPanel.txt1") + _loc1_ + LanguageMgr.GetTranslation("wishBead.GoodsTipPanel.txt2");
               }
               else
               {
                  _loc1_ = Math.floor(_loc3_ * 24);
                  _loc1_ = _loc1_ < 1 ? Number(1) : Number(_loc1_);
                  this._goldRemainTimeTxt.text = LanguageMgr.GetTranslation("wishBead.GoodsTipPanel.txt1") + _loc1_ + LanguageMgr.GetTranslation("wishBead.GoodsTipPanel.txt3");
               }
               addChild(this._remainTimeBg);
               this._goldRemainTimeTxt.textColor = ITEM_NORMAL_COLOR;
               var _loc6_:* = this._displayIdx++;
               this._displayList[_loc6_] = this._goldRemainTimeTxt;
            }
         }
      }
      
      private function createFightPropConsume() : void
      {
         if(this._info.CategoryID == EquipType.FRIGHTPROP)
         {
            this._fightPropConsumeTxt.text = " " + LanguageMgr.GetTranslation("tank.view.common.RoomIIPropTip.consume") + this._info.Property4;
            this._fightPropConsumeTxt.textColor = ITEM_FIGHT_PROP_CONSUME_COLOR;
            var _loc1_:* = this._displayIdx++;
            this._displayList[_loc1_] = this._fightPropConsumeTxt;
         }
      }
      
      private function createBoxTimeItem() : void
      {
         var _loc1_:Date = null;
         var _loc2_:int = 0;
         var _loc3_:int = 0;
         var _loc4_:int = 0;
         if(EquipType.isTimeBox(this._info))
         {
            _loc1_ = DateUtils.getDateByStr((this._info as InventoryItemInfo).BeginDate);
            _loc2_ = int(this._info.Property3) * 60 - (TimeManager.Instance.Now().getTime() - _loc1_.getTime()) / 1000;
            if(_loc2_ > 0)
            {
               _loc3_ = _loc2_ / 3600;
               _loc4_ = _loc2_ % 3600 / 60;
               _loc4_ = _loc4_ > 0 ? int(_loc4_) : int(1);
               this._boxTimeTxt.text = LanguageMgr.GetTranslation("ddt.userGuild.boxTip",_loc3_,_loc4_);
               this._boxTimeTxt.textColor = ITEM_NORMAL_COLOR;
               var _loc5_:* = this._displayIdx++;
               this._displayList[_loc5_] = this._boxTimeTxt;
            }
         }
      }
      
      private function createStrenthLevel() : void
      {
         var _loc1_:InventoryItemInfo = this._info as InventoryItemInfo;
         if(Boolean(_loc1_) && _loc1_.StrengthenLevel > 0)
         {
            if(_loc1_.isGold)
            {
               this._strengthenLevelImage.setFrame(16);
            }
            else
            {
               this._strengthenLevelImage.setFrame(_loc1_.StrengthenLevel);
            }
            addChild(this._strengthenLevelImage);
            if(Boolean(this._boundImage.parent))
            {
               this._boundImage.x = this._strengthenLevelImage.x + this._strengthenLevelImage.displayWidth / 2 - this._boundImage.width / 2;
               this._boundImage.y = this._lines[0].y + 4;
            }
            this._maxWidth = Math.max(this._strengthenLevelImage.x + this._strengthenLevelImage.displayWidth,this._maxWidth);
            if(EquipType.isHead(this._info) || EquipType.isCloth(this._info))
            {
               this._strengthenLevelImage.y = 90;
            }
            else
            {
               this._strengthenLevelImage.y = 119;
            }
            _width = _tipbackgound.width = this._maxWidth + 8;
            if(Boolean(this._ghostStartsContainer))
            {
               this._ghostStartsContainer.x = this._strengthenLevelImage.x + (this._strengthenLevelImage.displayWidth - this._ghostStartsContainer.width >> 1) - 23;
               this._autoGhostWidth = this._ghostStartsContainer.x + this._ghostStartsContainer.width;
            }
         }
      }
      
      private function positionSecondaryTips() : void
      {
         if(Boolean(this._laterEquipmentView) && this._laterEquipmentView.visible)
         {
            this.positionAttachedTip(this._laterEquipmentView,!BagStore.instance._isStoreOpen && this.shouldPreferRightForCurrentItem());
         }
         if(Boolean(this.syahTip) && Boolean(this.syahTip.parent))
         {
            this.positionAttachedTip(this.syahTip,this.shouldPreferRightForCurrentItem());
            if(Boolean(this._laterEquipmentView) && this._laterEquipmentView.visible && this.syahTip.x == this._laterEquipmentView.x)
            {
               this.syahTip.y = Math.max(0,this._laterEquipmentView.y - this.syahTip.displayHeight - 6);
            }
         }
      }

      private function shouldPreferRightForCurrentItem() : Boolean
      {
         var _loc1_:InventoryItemInfo = this._info as InventoryItemInfo;
         if(_loc1_ == null)
         {
            return true;
         }
         return !(_loc1_.Place >= 0 && _loc1_.Place < 20) || !BagStore.instance._isStoreOpen;
      }

      private function positionAttachedTip(param1:DisplayObject, param2:Boolean = true) : void
      {
         var _loc3_:Number = NaN;
         var _loc4_:Number = NaN;
         var _loc5_:Point = null;
         var _loc6_:Point = null;
         var _loc7_:Number = 8;
         var _loc8_:Number = _tipbackgound != null ? _tipbackgound.width : _width;
         var _loc9_:Number = _tipbackgound != null ? _tipbackgound.height : _height;
         if(param1 == null)
         {
            return;
         }
         _loc3_ = param2 ? _loc8_ + _loc7_ : -(param1.width + _loc7_);
         _loc4_ = Math.max(0,_loc9_ - param1.height);
         param1.x = _loc3_;
         param1.y = _loc4_;
         _loc5_ = localToGlobal(new Point(param1.x,param1.y));
         if(StageReferance.stageWidth > 0)
         {
            if(_loc5_.x + param1.width > StageReferance.stageWidth - 4)
            {
               param1.x = -(param1.width + _loc7_);
            }
            else if(_loc5_.x < 4)
            {
               param1.x = _loc8_ + _loc7_;
            }
         }
         _loc6_ = localToGlobal(new Point(param1.x,param1.y));
         if(StageReferance.stageHeight > 0)
         {
            if(_loc6_.y < 4)
            {
               param1.y += 4 - _loc6_.y;
            }
            if(_loc6_.y + param1.height > StageReferance.stageHeight - 4)
            {
               param1.y -= _loc6_.y + param1.height - (StageReferance.stageHeight - 4);
            }
         }
         if(param1.y < 0)
         {
            param1.y = 0;
         }
      }

      private function clampTooltipToViewport() : void
      {
         var _loc1_:Point = null;
         var _loc2_:Number = NaN;
         var _loc3_:Number = NaN;
         if(parent == null)
         {
            return;
         }
         _loc1_ = localToGlobal(new Point(0,0));
         if(StageReferance.stageWidth > 0)
         {
            _loc2_ = StageReferance.stageWidth - (_tipbackgound != null ? _tipbackgound.width : width) - 4;
            if(_loc1_.x < 4)
            {
               this.x += 4 - _loc1_.x;
            }
            else if(_loc1_.x > _loc2_)
            {
               this.x -= _loc1_.x - _loc2_;
            }
         }
         if(StageReferance.stageHeight > 0)
         {
            _loc3_ = StageReferance.stageHeight - (_tipbackgound != null ? _tipbackgound.height : height) - 4;
            if(_loc1_.y < 4)
            {
               this.y += 4 - _loc1_.y;
            }
            else if(_loc1_.y > _loc3_)
            {
               this.y -= _loc1_.y - _loc3_;
            }
         }
      }

      private function getGhostPropertyData() : GhostPropertyData
      {
         var _loc1_:GhostPropertyData = null;
         var _loc2_:InventoryItemInfo = this._info as InventoryItemInfo;
         if(_loc2_ == null)
         {
            return null;
         }

          var _loc3_:PlayerInfo = PlayerInfoViewControl.currentPlayer || PlayerManager.Instance.Self;
         var _loc4_:* = _loc3_.ID != PlayerManager.Instance.Self.ID;
         var _loc5_:Boolean = _loc2_.BagType == 0 && _loc2_.Place <= 30;
         if(_loc4_)
         {
            _loc1_ = _loc5_ ? EquipGhostManager.getInstance().getPorpertyData(_loc2_,_loc3_) : null;
         }
         else
         {
            _loc1_ = _loc2_.fromBag && (_loc5_ || EquipGhostManager.getInstance().isEquipGhosting()) ? EquipGhostManager.getInstance().getPorpertyData(_loc2_,_loc3_) : null;
         }
         return _loc1_;
      }
      
      private function seperateLine() : void
      {
         var _loc1_:Image = null;
         ++this._lineIdx;
         if(this._lines.length < this._lineIdx)
         {
            _loc1_ = ComponentFactory.Instance.creatComponentByStylename("HRuleAsset");
            this._lines.push(_loc1_);
         }
         var _loc2_:* = this._displayIdx++;
         this._displayList[_loc2_] = this._lines[this._lineIdx - 1];
      }
   }
}


