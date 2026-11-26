package hallIcon.view
{
   import GodSyah.SyahManager;
   import HappyRecharge.HappyRechargeManager;
   import accumulativeLogin.AccumulativeManager;
   import catchbeast.CatchBeastManager;
   import chickActivation.ChickActivationManager;
   import calendar.CalendarManager;
   import com.pickgliss.ui.core.Disposeable;
   import battlePass.BattlePassConfig;
   import battlePass.BattlePassIcon;
   import battlePass.BattlePassManager;
   import com.pickgliss.toplevel.StageReferance;
   import com.pickgliss.utils.ObjectUtils;
   import com.greensock.TweenLite;
   import consortionBattle.ConsortiaBattleManager;
   import cryptBoss.CryptBossManager;
   import ddt.manager.BossBoxManager;
   import ddt.manager.GameInSocketOut;
   import ddt.manager.LanguageMgr;
   import ddt.manager.MessageTipManager;
   import ddt.manager.PlayerManager;
   import ddt.manager.SharedManager;
   import ddt.manager.SocketManager;
   import ddt.manager.SoundManager;
   import ddt.manager.StateManager;
   import ddt.states.StateType;
   import ddt.view.bossbox.SmallBoxButton;
   import flash.display.DisplayObject;
   import flash.display.MovieClip;
   import flash.display.Sprite;
   import flash.events.MouseEvent;
   import flash.geom.Point;
   import flash.geom.Rectangle;
   import flash.utils.Dictionary;
   import flash.utils.getTimer;
   import flash.utils.getQualifiedClassName;
   import godCardRaise.GodCardRaiseManager;
   import hallIcon.HallIconManager;
   import hallIcon.HallEventRoutes;
   import firstRecharge.FirstRechargeManager;
   import vip.VipController;
   import worldboss.WorldBossManager;
   import hallIcon.HallIconType;
   import hallIcon.event.HallIconEvent;
   import hallIcon.info.HallIconInfo;
   import littleGame.LittleGameManager;
   import newChickenBox.controller.NewChickenBoxManager;
   import noviceactivity.NoviceActivityManager;
   import pyramid.PyramidManager;
   import roulette.LeftGunRouletteManager;
   import trainer.data.ArrowType;
   import trainer.view.NewHandContainer;
   import wonderfulActivity.WonderfulActivityManager;
   import signActivity.SignActivityMgr;

   public class HallRightIconView extends Sprite implements Disposeable
   {
      private var eventDockContainer:Sprite;

      private var _panelBg:Sprite;

      private var _iconViewport:Sprite;

      private var _iconMask:Sprite;

      private var _iconBox:Sprite;

      private var _scrollUp:Sprite;

      private var _scrollDown:Sprite;

      private var _scrollTween:TweenLite;

      private var _originalIconScales:Dictionary = new Dictionary(true);

      private var _currentPage:int = 0;

      private var _totalPages:int = 1;

      private static const VISIBLE_ICON_COUNT:int = 3;

      private static const DOCK_RIGHT_MARGIN:Number = 148;

      // Geometria unica para fundo, mascara, setas e paginacao.
      private static const PANEL_WIDTH:Number = 84;
      private static const ARROW_HEIGHT:Number = 20;
      private static const ARROW_WIDTH:Number = 30;
      private static const VIEW_TOP:Number = 28;
      private static const ICON_VERTICAL_STEP:Number = 88;
      private static const ICON_MAX_WIDTH:Number = 68;
      private static const ICON_MAX_HEIGHT:Number = 72;

      private static const PAGE_VERTICAL_STEP:Number = ICON_VERTICAL_STEP * VISIBLE_ICON_COUNT;
      private static const PANEL_HEIGHT:Number = VIEW_TOP * 2 + PAGE_VERTICAL_STEP;

      private var _boxButton:SmallBoxButton;

      private var _wonderFulPlay:hallIcon.view.HallIconPanel;

      private var _activity:hallIcon.view.HallIconPanel;

      private var _lastCreatTime:int = -1000;

      private var _lastClickedIcon:HallIcon;

      private var _showArrowSp:Sprite;

      private var _hallBounds:Rectangle;

      private var _submenuLayer:Sprite;

      public function HallRightIconView()
      {
         super();
         this.initView();
         this.initEvent();
         // Reaplica eventos que foram publicados durante a construção do painel.
         this.__updateBatchIconViewHandler(null);
      }

      private function initView() : void
      {
         this.eventDockContainer = new Sprite();
         this._panelBg = new Sprite();
         this.drawPanelBg();
         this.eventDockContainer.addChild(this._panelBg);

         this._iconViewport = new Sprite();
         this._iconMask = new Sprite();
         this._iconMask.graphics.beginFill(0);
         this._iconMask.graphics.drawRect(0,VIEW_TOP,PANEL_WIDTH,PAGE_VERTICAL_STEP);
         this._iconMask.graphics.endFill();
         this._iconViewport.addChild(this._iconMask);
         this._iconBox = new Sprite();
         this._iconViewport.addChild(this._iconBox);
         this._iconViewport.mask = this._iconMask;
         this.eventDockContainer.addChild(this._iconViewport);

         this._scrollUp = this.createArrow(true);
         this._scrollUp.x = (PANEL_WIDTH - ARROW_WIDTH) / 2;
         this._scrollUp.y = 4;
         this._scrollUp.addEventListener(MouseEvent.CLICK,this.__scrollUpClickHandler);
         this.eventDockContainer.addChild(this._scrollUp);

         this._scrollDown = this.createArrow(false);
         this._scrollDown.x = (PANEL_WIDTH - ARROW_WIDTH) / 2;
         this._scrollDown.y = PANEL_HEIGHT - ARROW_HEIGHT - 4;
         this._scrollDown.addEventListener(MouseEvent.CLICK,this.__scrollDownClickHandler);
         this.eventDockContainer.addChild(this._scrollDown);

         this._showArrowSp = new Sprite();
         this.eventDockContainer.addChild(this._showArrowSp);

         this._submenuLayer = new Sprite();
         addChild(this.eventDockContainer);
         addChild(this._submenuLayer);

         if(BattlePassConfig.SHOW_ICON) this.addChildBox(new BattlePassIcon());
         this.addCalendarButton();
         this.updateActivityIcon();
         this.updateWonderfulPlayIcon();
         SignActivityMgr.instance.showIcon();
         this.checkShowBossBox();
         this.updateDockPosition();
      }

      private function drawPanelBg() : void
      {
         this._panelBg.graphics.clear();
         this._panelBg.graphics.beginFill(0x6B4226,0.82);
         this._panelBg.graphics.drawRoundRect(0,0,PANEL_WIDTH,PANEL_HEIGHT,10,10);
         this._panelBg.graphics.endFill();
         this._panelBg.graphics.lineStyle(1.5,0xD4AF37,0.75);
         this._panelBg.graphics.drawRoundRect(1,1,PANEL_WIDTH - 2,PANEL_HEIGHT - 2,10,10);
         this._panelBg.graphics.lineStyle();
      }

      private function createArrow(param1:Boolean) : Sprite
      {
         var _loc2_:Sprite = new Sprite();
         _loc2_.buttonMode = true;
         _loc2_.graphics.beginFill(0x7A4A22,0.95);
         _loc2_.graphics.drawRoundRect(0,0,30,20,6,6);
         _loc2_.graphics.endFill();
         _loc2_.graphics.beginFill(0xFFFFFF);
         if(param1)
         {
            _loc2_.graphics.moveTo(15,5);
            _loc2_.graphics.lineTo(8,13);
            _loc2_.graphics.lineTo(22,13);
         }
         else
         {
            _loc2_.graphics.moveTo(8,7);
            _loc2_.graphics.lineTo(22,7);
            _loc2_.graphics.lineTo(15,15);
         }
         _loc2_.graphics.endFill();
         return _loc2_;
      }

      private function addCalendarButton() : void
      {
         var _loc1_:MovieClip = CalendarManager.getInstance().signButton;
         if(_loc1_ != null)
         {
            this.addChildBox(_loc1_);
         }
      }

      private function __scrollUpClickHandler(param1:MouseEvent) : void
      {
         this.changePage(-1);
      }

      private function __scrollDownClickHandler(param1:MouseEvent) : void
      {
         this.changePage(1);
      }

      private function __iconWheelHandler(param1:MouseEvent) : void
      {
         if(this._totalPages <= 1)
         {
            return;
         }
         this.changePage(param1.delta > 0 ? -1 : 1);
      }

      private function changePage(param1:int) : void
      {
         var _loc2_:int = this._currentPage + param1;
         if(_loc2_ < 0 || _loc2_ >= this._totalPages)
         {
            return;
         }
         this.closeEventSubmenus();
         this._currentPage = _loc2_;
         if(this._scrollTween)
         {
            this._scrollTween.kill();
         }
         this._scrollTween = TweenLite.to(this._iconBox,0.2,{"y":-this._currentPage * PAGE_VERTICAL_STEP,"onComplete":this.__scrollTweenComplete});
         this.updateArrows();
         this.logDiagnostics();
      }

      private function closeEventSubmenus() : void
      {
         if(this._activity)
         {
            this._activity.expand(false);
         }
         if(this._wonderFulPlay)
         {
            this._wonderFulPlay.expand(false);
         }
      }

      private function __scrollTweenComplete() : void
      {
         this._scrollTween = null;
      }

      private function updateArrows() : void
      {
         if(!this._scrollUp || !this._scrollDown)
         {
            return;
         }
         this._scrollUp.visible = this._totalPages > 1 && this._currentPage > 0;
         this._scrollDown.visible = this._totalPages > 1 && this._currentPage < this._totalPages - 1;
      }

      private function updatePagination() : void
      {
         this.stopScrollTween();
         this.closeEventSubmenus();
         var _loc1_:int = this._iconBox.numChildren;
         this._totalPages = Math.max(1,Math.ceil(_loc1_ / VISIBLE_ICON_COUNT));
         if(this._currentPage >= this._totalPages)
         {
            this._currentPage = this._totalPages - 1;
         }
         if(this._currentPage < 0)
         {
            this._currentPage = 0;
         }
         this._iconBox.y = -this._currentPage * PAGE_VERTICAL_STEP;
         this.updateArrows();
         trace("[HALL][DOCK] pagination icons=" + _loc1_ + " page=" + (this._currentPage + 1) + "/" + this._totalPages + " offsetY=" + this._iconBox.y);
         this.logDiagnostics();
      }

      private function addChildBox(param1:DisplayObject) : void
      {
         this._iconBox.addChild(param1);
         this.arrangeIcons();
         this.updateDockPosition();
      }

      public function addExternalIcon(icon:DisplayObject) : void
      {
         if(!icon || !this._iconBox || icon.parent == this._iconBox)
         {
            return;
         }
         this._iconBox.addChild(icon);
         trace("[HALL][DOCK] addExternalIcon class=" + getQualifiedClassName(icon) + " icons=" + this._iconBox.numChildren);
         this.updateDockPosition();
      }

      public function removeExternalIcon(icon:DisplayObject) : void
      {
         if(!icon || !this._iconBox || icon.parent != this._iconBox)
         {
            return;
         }
         this._iconBox.removeChild(icon);
         trace("[HALL][DOCK] removeExternalIcon class=" + getQualifiedClassName(icon) + " icons=" + this._iconBox.numChildren);
         var original:Point = this._originalIconScales[icon] as Point;
         if(original)
         {
            icon.scaleX = original.x;
            icon.scaleY = original.y;
         }
         delete this._originalIconScales[icon];
         this.updateDockPosition();
      }

      private function arrangeIcons() : void
      {
         var _loc1_:int = 0;
         var _loc2_:DisplayObject = null;
         _loc1_ = 0;
         while(_loc1_ < this._iconBox.numChildren)
         {
            _loc2_ = this._iconBox.getChildAt(_loc1_);
            // Mede o icone principal sem incluir o submenu externo.
            var visual:DisplayObject = _loc2_;
            if(_loc2_ is HallIconPanel && HallIconPanel(_loc2_).mainIcon is DisplayObject)
            {
               visual = HallIconPanel(_loc2_).mainIcon as DisplayObject;
            }
            var original:Point = this._originalIconScales[_loc2_] as Point;
            if(!original)
            {
               original = new Point(_loc2_.scaleX,_loc2_.scaleY);
               this._originalIconScales[_loc2_] = original;
            }
            _loc2_.scaleX = original.x;
            _loc2_.scaleY = original.y;
             var bounds:Rectangle = visual.getBounds(_loc2_);
            if(bounds.width > 0 && bounds.height > 0)
            {
               var factor:Number = Math.min(1,ICON_MAX_WIDTH / bounds.width,ICON_MAX_HEIGHT / bounds.height);
               _loc2_.scaleX = original.x * factor;
               _loc2_.scaleY = original.y * factor;
                bounds = visual.getBounds(this._iconBox);
                _loc2_.x += (PANEL_WIDTH - bounds.width) / 2 - bounds.left;
                _loc2_.y += VIEW_TOP + _loc1_ * ICON_VERTICAL_STEP + (ICON_VERTICAL_STEP - bounds.height) / 2 - bounds.top;
            }
            else
            {
               _loc2_.x = PANEL_WIDTH / 2;
               _loc2_.y = VIEW_TOP + (_loc1_ + 0.5) * ICON_VERTICAL_STEP;
            }
            _loc1_++;
         }
         this.updatePagination();
      }

      private function updateDockPosition() : void
      {
         this.arrangeIcons();
         this.updateExternalPosition();
         trace("[HALL][DOCK] resize panel=" + this._panelBg.width + "x" + this._panelBg.height + " viewport=" + this._iconViewport.width + "x" + this._iconViewport.height);
         this.logDiagnostics();
      }

      private function initEvent() : void
      {
         HallIconManager.instance.model.addEventListener(HallIconEvent.UPDATE_RIGHTICON_VIEW,this.__updateIconViewHandler);
         HallIconManager.instance.model.addEventListener(HallIconEvent.UPDATE_BATCH_RIGHTICON_VIEW,this.__updateBatchIconViewHandler);
         HallIconManager.instance.addEventListener(HallIconEvent.CHECK_HALLICONEXPERIENCEOPEN,this.__checkHallIconExperienceOpenHandler);
         this._iconViewport.addEventListener(MouseEvent.MOUSE_WHEEL,this.__iconWheelHandler);
      }

      private function __updateBatchIconViewHandler(param1:HallIconEvent) : void
      {
         var _loc2_:HallIconInfo = null;
         var _loc3_:Dictionary = HallIconManager.instance.model.cacheRightIconDic;
         for each(_loc2_ in _loc3_)
         {
            this.updateIconView(_loc2_);
         }
      }

      private function __updateIconViewHandler(param1:HallIconEvent) : void
      {
         var _loc2_:HallIconInfo = HallIconInfo(param1.data);
         this.updateIconView(_loc2_);
      }

      private function updateIconView(param1:HallIconInfo) : void
      {
         if(param1.halltype == HallIcon.WONDERFULPLAY && Boolean(this._wonderFulPlay))
         {
            this.commonUpdateIconPanelView(this._wonderFulPlay,param1,false);
         }
         else if(param1.halltype == HallIcon.ACTIVITY && Boolean(this._activity))
         {
            this.commonUpdateIconPanelView(this._activity,param1,true);
         }
         else
         {
            switch(param1.icontype)
            {
               case HallIconType.WONDERFULPLAY:
                  this.updateWonderfulPlayIcon();
                  break;
               case HallIconType.ACTIVITY:
                  this.updateActivityIcon();
                  SignActivityMgr.instance.showIcon();
            }
         }
      }

      private function commonUpdateIconPanelView(param1:hallIcon.view.HallIconPanel, param2:HallIconInfo, param3:Boolean = false) : void
      {
         var _loc4_:HallIcon = null;
         if(param2.isopen)
         {
            _loc4_ = param1.getIconByType(param2.icontype) as HallIcon;
            if(!_loc4_)
            {
               try
               {
                  _loc4_ = this.createHallIconPanelIcon(param2);
                  if(!_loc4_)
                  {
                     return;
                  }
                  param1.addIcon(_loc4_,param2.icontype,param2.orderid,param3);
               }
               catch(error:Error)
               {
                  trace("[HALL][EVENT] Falha ao criar " + param2.icontype + ": " + error.message);
                  return;
               }
            }
            _loc4_.updateIcon(param2);
         }
         else
         {
            param1.removeIconByType(param2.icontype);
         }
         param1.arrange();
      }

      private function updateWonderfulPlayIcon() : void
      {
         if(HallIconManager.instance.model.wonderFulPlayIsOpen)
         {
            if(this._wonderFulPlay == null)
            {
               this._wonderFulPlay = new hallIcon.view.HallIconPanel("assets.hallIcon.wonderfulPlayIcon",HallIconPanel.LEFT,6);
               this._wonderFulPlay.submenuLayer = this._submenuLayer;
               this._wonderFulPlay.addEventListener(MouseEvent.CLICK,this.__wonderFulPlayClickHandler);
               // O submenu e reparentado: escutar sua caixa real, nao apenas o painel.
               this._wonderFulPlay.addSubmenuClickListener(this.__wonderFulPlayClickHandler);
               this.addChildBox(this._wonderFulPlay);
            }
         }
         else
         {
            this.removeWonderfulPlayIcon();
         }
      }

      private function checkShowBossBox() : void
      {
         if(BossBoxManager.instance.isShowBoxButton())
         {
            if(this._boxButton == null)
            {
               this._boxButton = new SmallBoxButton(SmallBoxButton.HALL_POINT);
            }
            this.addChildBox(this._boxButton);
         }
         else
         {
            this.removeBossBox();
         }
      }

      private function __wonderFulPlayClickHandler(param1:MouseEvent) : void
      {
         var _loc2_:HallIcon = null;
         if(Boolean(this._wonderFulPlay) && param1.currentTarget == this._wonderFulPlay && this._wonderFulPlay.isMainIconTarget(param1.target))
         {
            this.topIndex();
            this.checkNoneActivity(this._wonderFulPlay.count);
            this.checkRightIconTaskClickHandler(HallIcon.WONDERFULPLAY);
            return;
         }
         // Se o submenu estiver dentro do painel, nao processar o bubbling duas vezes.
         if(!(param1.currentTarget is HallIconBox))
         {
            return;
         }
         if(param1.target is HallIcon)
         {
            _loc2_ = param1.target as HallIcon;
            if(_loc2_.iconInfo && _loc2_.iconInfo.halltype == HallIcon.WONDERFULPLAY && this.acceptEventClick(_loc2_))
            {
               try
               {
                  switch(_loc2_.iconInfo.icontype)
                  {
                     case HallIconType.WANTSTRONG:
                     case HallIconType.WORLDBOSSENTRANCE1:
                     case HallIconType.WORLDBOSSENTRANCE4:
                        SoundManager.instance.play("003");
                        if(!WorldBossManager.Instance.isOpen || !WorldBossManager.Instance.bossInfo)
                        {
                           MessageTipManager.getInstance().show("Chefe mundial indisponível.");
                           break;
                        }
                        StateManager.setState(StateType.WORLDBOSS_AWARD);
                        break;
                     case HallIconType.LITTLEGAMENOTE:
                        SoundManager.instance.play("008");
                        if(LittleGameManager.Instance.hasActive())
                        {
                           StateManager.setState(StateType.LITTLEHALL);
                        }
                        else
                        {
                           MessageTipManager.getInstance().show(LanguageMgr.GetTranslation("ddt.labyrinth.LabyrinthBoxIconTips.labelII"));
                        }
                        break;
                     case HallIconType.CONSORTIABATTLE:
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
                        break;
                     case HallIconType.CRYPT_BOSS:
                        if(PlayerManager.Instance.Self.Grade < 30)
                        {
                           MessageTipManager.getInstance().show(LanguageMgr.GetTranslation("ddt.functionLimitTip",30));
                           return;
                        }
                        CryptBossManager.instance.show();
                        break;
                     default:
                        this.openLegacyEvent(_loc2_.iconInfo);
                        break;
                  }
               }
               catch(error:Error)
               {
                  trace("[HALL][EVENT] Falha ao abrir " + _loc2_.iconInfo.icontype + ": " + error.message + "\n" + error.getStackTrace());
                  MessageTipManager.getInstance().show("Nao foi possivel abrir este evento.");
               }
            }
         }
      }

      private function updateActivityIcon() : void
      {
         if(HallIconManager.instance.model.activityIsOpen)
         {
            if(this._activity == null)
            {
               this._activity = new hallIcon.view.HallIconPanel("assets.hallIcon.activityIcon",HallIconPanel.LEFT,6);
               this._activity.submenuLayer = this._submenuLayer;
               this._activity.addEventListener(MouseEvent.CLICK,this.__activityClickHandler);
               // O submenu e reparentado: escutar sua caixa real, nao apenas o painel.
               this._activity.addSubmenuClickListener(this.__activityClickHandler);
               this.addChildBox(this._activity);
            }
         }
         else
         {
            this.removeActivityIcon();
         }
      }

      private function __activityClickHandler(param1:MouseEvent) : void
      {
         var _loc2_:HallIcon = null;
         if(Boolean(this._activity) && param1.currentTarget == this._activity && this._activity.isMainIconTarget(param1.target))
         {
            this.topIndex();
            this.checkNoneActivity(this._activity.count);
            this.checkRightIconTaskClickHandler(HallIcon.ACTIVITY);
            return;
         }
         // Se o submenu estiver dentro do painel, nao processar o bubbling duas vezes.
         if(!(param1.currentTarget is HallIconBox))
         {
            return;
         }
         if(param1.target is HallIcon)
         {
            _loc2_ = param1.target as HallIcon;
            if(_loc2_.iconInfo && _loc2_.iconInfo.halltype == HallIcon.ACTIVITY && this.acceptEventClick(_loc2_))
            {
               try
               {
                  switch(_loc2_.iconInfo.icontype)
                  {
                     case HallIconType.VIPLVL:
                        VipController.instance.show();
                        break;
                     case HallIconType.FIRSTRECHARGE:
                        FirstRechargeManager.instance.openFromHall();
                        break;
                     case HallIconType.EVERYDAYACTIVITY:
                        CalendarManager.getInstance().open();
                        break;
                     case HallIconType.ACCUMULATIVE_LOGIN:
                        AccumulativeManager.instance.showFrame();
                        break;
                     case HallIconType.PYRAMID:
                        PyramidManager.instance.onClickPyramidIcon(param1);
                        break;
                     case HallIconType.LIMITACTIVITY:
                        SoundManager.instance.play("008");
                        WonderfulActivityManager.Instance.clickWonderfulActView = true;
                        SocketManager.Instance.out.requestWonderfulActInit(1);
                        break;
                     case HallIconType.LEFTGUNROULETTE:
                        LeftGunRouletteManager.instance.showTurnplate();
                        break;
                     case HallIconType.WelfareCenterIcon:
                        NoviceActivityManager.instance.show();
                        break;
                     case HallIconType.HAPPYRECHARGE:
                        SoundManager.instance.play("008");
                        HappyRechargeManager.instance.loadResource();
                        break;
                     case HallIconType.SYAH:
                        SoundManager.instance.play("008");
                        SyahManager.Instance.showFrame();
                        break;
                     case HallIconType.NEWCHICKENBOX:
                        NewChickenBoxManager.instance.enterNewBoxView(param1);
                        break;
                     case HallIconType.GODCARD:
                        SoundManager.instance.play("008");
                        GodCardRaiseManager.Instance.show();
                        break;
                     case HallIconType.CATCHBEAST:
                        CatchBeastManager.instance.show();
                        break;
                     case HallIconType.CHICKACTIVATION:
                        SoundManager.instance.play("008");
                        if(PlayerManager.Instance.Self.Grade < 16)
                        {
                           MessageTipManager.getInstance().show(LanguageMgr.GetTranslation("ddt.functionLimitTip",16));
                           return;
                        }
                        ChickActivationManager.instance.showFrame();
                        break;
                     case HallIconType.SIGNACTIVITY:
                        if(!SignActivityMgr.instance.isOpen || !SignActivityMgr.instance.model ||
                           !SignActivityMgr.instance.model.actId || !WonderfulActivityManager.Instance.activityData ||
                           !WonderfulActivityManager.Instance.getActivityDataById(SignActivityMgr.instance.model.actId))
                        {
                           SocketManager.Instance.out.requestWonderfulActInit(2);
                           MessageTipManager.getInstance().show("Dados de presença indisponíveis. Aguarde a atualização e tente novamente.");
                           break;
                        }
                        SoundManager.instance.play("008");
                        SignActivityMgr.instance.show();
                        break;
                     default:
                        this.openLegacyEvent(_loc2_.iconInfo);
                        break;
                  }
               }
               catch(error:Error)
               {
                  trace("[HALL][EVENT] Falha ao abrir " + _loc2_.iconInfo.icontype + ": " + error.message + "\n" + error.getStackTrace());
                  MessageTipManager.getInstance().show("Nao foi possivel abrir este evento.");
               }
            }
         }
      }

      private function acceptEventClick(icon:HallIcon) : Boolean
      {
         var now:int = getTimer();
         if(this._lastClickedIcon == icon && now - this._lastCreatTime < 1000)
         {
            return false;
         }
         this._lastClickedIcon = icon;
         this._lastCreatTime = now;
         trace("[HALL][EVENT] Clique recebido: " + icon.iconInfo.icontype);
         return true;
      }

      // Tipos antigos sem controlador dedicado nesta versão: abre uma tela real,
      // sem inventar pacotes, métodos ou IDs de evento do servidor.
      private function openLegacyEvent(info:HallIconInfo) : void
      {
         var label:String = HallEventRoutes.label(info.icontype);
         trace("[HALL][EVENT][FALLBACK] " + info.icontype + " sem controlador próprio nesta versão");
         SoundManager.instance.play("008");
         if(info.halltype == HallIcon.WONDERFULPLAY)
         {
            MessageTipManager.getInstance().show(label + ": sem módulo próprio; consulte o calendário.");
            CalendarManager.getInstance().open();
         }
         else
         {
            MessageTipManager.getInstance().show(label + ": sem módulo próprio; consulte a central de eventos.");
            WonderfulActivityManager.Instance.clickWonderfulActView = true;
            SocketManager.Instance.out.requestWonderfulActInit(1);
         }
      }

      public function createHallIconPanelIcon(param1:HallIconInfo) : HallIcon
      {
         return new HallIcon(HallEventRoutes.asset(param1.icontype),param1);
      }

      public function getIconByType(param1:int, param2:String) : DisplayObject
      {
         if(param1 == HallIcon.WONDERFULPLAY && Boolean(this._wonderFulPlay))
         {
            return this._wonderFulPlay.getIconByType(param2);
         }
         if(param1 == HallIcon.ACTIVITY && Boolean(this._activity))
         {
            return this._activity.getIconByType(param2);
         }
         return null;
      }

      private function topIndex() : void
      {
         if(Boolean(this.parent) && this.parent.numChildren > 1)
         {
            this.parent.setChildIndex(this,this.parent.numChildren - 1);
         }
      }

      private function checkNoneActivity(param1:int) : void
      {
         if(param1 <= 0)
         {
            MessageTipManager.getInstance().show(LanguageMgr.GetTranslation("tank.calendar.NoneActivity"));
         }
      }

      public function __checkHallIconExperienceOpenHandler(param1:HallIconEvent) : void
      {
         this.updateRightIconTaskArrow();
      }

      private function updateRightIconTaskArrow() : void
      {
         var _loc1_:int = 0;
         var _loc2_:int = 0;
         var _loc3_:Object = HallIconManager.instance.model.cacheRightIconTask;
         if(_loc3_ && !_loc3_.isCompleted && SharedManager.Instance.halliconExperienceStep < 2)
         {
            _loc1_ = SharedManager.Instance.halliconExperienceStep;
            _loc2_ = 1;
            if(this._iconBox.numChildren == 3)
            {
               _loc2_ = 2;
            }
            else if(this._iconBox.numChildren == 4)
            {
               _loc2_ = 3;
            }
            else if(this._iconBox.numChildren == 5)
            {
               _loc2_ = 4;
            }
            if(_loc1_ == 1)
            {
               _loc2_ += 1;
            }
            NewHandContainer.Instance.showArrow(ArrowType.HALLICON_EXPERIENCE,-90,"hallIcon.hallIconExperiencePos" + _loc2_,"assets.hallIcon.experienceClickTxt","hallIcon.hallIconExperienceTxt" + _loc2_,this._showArrowSp,0,true);
         }
         else if(NewHandContainer.Instance.hasArrow(ArrowType.HALLICON_EXPERIENCE))
         {
            NewHandContainer.Instance.clearArrowByID(ArrowType.HALLICON_EXPERIENCE);
         }
      }

      private function checkRightIconTaskClickHandler(param1:int) : void
      {
         if(!HallIconManager.instance.model.cacheRightIconTask)
         {
            return;
         }
         if(param1 == HallIcon.WONDERFULPLAY && SharedManager.Instance.halliconExperienceStep == 0)
         {
            SharedManager.Instance.halliconExperienceStep = 1;
            this.updateRightIconTaskArrow();
            SharedManager.Instance.save();
         }
         else if(param1 == HallIcon.ACTIVITY && SharedManager.Instance.halliconExperienceStep == 1)
         {
            SharedManager.Instance.halliconExperienceStep = 2;
            this.updateRightIconTaskArrow();
            SharedManager.Instance.halliconExperienceStep = 0;
            SharedManager.Instance.save();
         }
      }

      private function removeWonderfulPlayIcon() : void
      {
         if(Boolean(this._wonderFulPlay))
         {
            this._wonderFulPlay.removeEventListener(MouseEvent.CLICK,this.__wonderFulPlayClickHandler);
            this._wonderFulPlay.removeSubmenuClickListener(this.__wonderFulPlayClickHandler);
            ObjectUtils.disposeObject(this._wonderFulPlay);
            this._wonderFulPlay = null;
            this.arrangeIcons();
            this.updateDockPosition();
         }
      }

      private function removeActivityIcon() : void
      {
         if(Boolean(this._activity))
         {
            this._activity.removeEventListener(MouseEvent.CLICK,this.__activityClickHandler);
            this._activity.removeSubmenuClickListener(this.__activityClickHandler);
            ObjectUtils.disposeObject(this._activity);
            this._activity = null;
            this.arrangeIcons();
            this.updateDockPosition();
         }
      }

      private function removeBossBox() : void
      {
         if(Boolean(this._boxButton))
         {
            ObjectUtils.disposeAllChildren(this._boxButton);
            ObjectUtils.disposeObject(this._boxButton);
            this._boxButton = null;
            this.arrangeIcons();
            this.updateDockPosition();
         }
      }

      public function positionAtHallBounds(param1:Rectangle) : void
      {
         this._hallBounds = param1 ? param1.clone() : null;
         this.updateExternalPosition();
      }

      private function updateExternalPosition() : void
      {
         if(!this.parent)
         {
            return;
         }
         if(!this._hallBounds || !this._panelBg)
         {
            return;
         }
          var _loc1_:Rectangle = this._panelBg.getBounds(this.parent);
          var _loc2_:Number = this._hallBounds.right - DOCK_RIGHT_MARGIN - _loc1_.width;
          var _loc3_:Number = this._hallBounds.top + (this._hallBounds.height - _loc1_.height) / 2;
          var _loc4_:Rectangle = this._panelBg.getBounds(this);
          this.x = _loc2_ - _loc4_.left;
          this.y = _loc3_ - _loc4_.top;
          trace("[HALL][DOCK] position hallBounds=" + this._hallBounds.toString() + " panelBounds=" + _loc1_.toString() + " to=" + this.x + "," + this.y);
         this.logDiagnostics();
      }

      private function logDiagnostics() : void
      {
         try
         {
            trace("[EventDock][Diag] hallBounds=" + (this._hallBounds ? this._hallBounds.toString() : "null"));
            trace("[EventDock][Diag] parent=" + (this.parent ? getQualifiedClassName(this.parent) : "null"));
            var _loc1_:Point = this.localToGlobal(new Point(0,0));
            trace("[EventDock][Diag] panel local=" + this.x + "," + this.y + " global=" + _loc1_.x + "," + _loc1_.y + " size=" + this.width + "x" + this.height);
            trace("[EventDock][Diag] icons=" + this._iconBox.numChildren + " page=" + (this._currentPage + 1) + "/" + this._totalPages);
            if(Boolean(this._scrollUp))
            {
               var _loc2_:Point = this._scrollUp.localToGlobal(new Point(0,0));
               trace("[EventDock][Diag] arrowUp global=" + _loc2_.x + "," + _loc2_.y);
            }
            if(Boolean(this._scrollDown))
            {
               var _loc3_:Point = this._scrollDown.localToGlobal(new Point(0,0));
               trace("[EventDock][Diag] arrowDown global=" + _loc3_.x + "," + _loc3_.y);
            }
            var _loc4_:int = 0;
            var _loc5_:DisplayObject = null;
            var _loc6_:Point = null;
            while(_loc4_ < this._iconBox.numChildren)
            {
               _loc5_ = this._iconBox.getChildAt(_loc4_);
               _loc6_ = _loc5_.localToGlobal(new Point(0,0));
               trace("[EventDock][Diag] icon[" + _loc4_ + "] global=" + _loc6_.x + "," + _loc6_.y + " size=" + _loc5_.width + "x" + _loc5_.height);
               _loc4_++;
            }
         }
         catch(_loc7_:Error)
         {
            trace("[EventDock][Diag] error: " + _loc7_.message);
         }
      }

      private function removeEvent() : void
      {
         HallIconManager.instance.model.removeEventListener(HallIconEvent.UPDATE_RIGHTICON_VIEW,this.__updateIconViewHandler);
         HallIconManager.instance.model.removeEventListener(HallIconEvent.UPDATE_BATCH_RIGHTICON_VIEW,this.__updateBatchIconViewHandler);
         HallIconManager.instance.removeEventListener(HallIconEvent.CHECK_HALLICONEXPERIENCEOPEN,this.__checkHallIconExperienceOpenHandler);
         if(Boolean(this._iconViewport))
         {
            this._iconViewport.removeEventListener(MouseEvent.MOUSE_WHEEL,this.__iconWheelHandler);
         }
         if(Boolean(this._scrollUp))
         {
            this._scrollUp.removeEventListener(MouseEvent.CLICK,this.__scrollUpClickHandler);
         }
         if(Boolean(this._scrollDown))
         {
            this._scrollDown.removeEventListener(MouseEvent.CLICK,this.__scrollDownClickHandler);
         }
      }

      public function dispose() : void
      {
         BattlePassManager.instance.close();
         this.removeEvent();
         this._lastClickedIcon = null;
         this.removeWonderfulPlayIcon();
         this.removeActivityIcon();
         this.removeBossBox();
         if(NewHandContainer.Instance.hasArrow(ArrowType.HALLICON_EXPERIENCE))
         {
            NewHandContainer.Instance.clearArrowByID(ArrowType.HALLICON_EXPERIENCE);
         }
         if(Boolean(this._showArrowSp))
         {
            ObjectUtils.disposeAllChildren(this._showArrowSp);
            ObjectUtils.disposeObject(this._showArrowSp);
            this._showArrowSp = null;
         }
         this.stopScrollTween();
         if(Boolean(this._iconBox))
         {
            ObjectUtils.disposeAllChildren(this._iconBox);
            ObjectUtils.disposeObject(this._iconBox);
            this._iconBox = null;
         }
         if(Boolean(this._iconViewport))
         {
            this._iconViewport.mask = null;
            ObjectUtils.disposeAllChildren(this._iconViewport);
            ObjectUtils.disposeObject(this._iconViewport);
            this._iconViewport = null;
            this._iconMask = null;
         }
         if(Boolean(this._panelBg))
         {
            ObjectUtils.disposeObject(this._panelBg);
            this._panelBg = null;
         }
         if(Boolean(this._scrollUp))
         {
            ObjectUtils.disposeObject(this._scrollUp);
            this._scrollUp = null;
         }
         if(Boolean(this._scrollDown))
         {
            ObjectUtils.disposeObject(this._scrollDown);
            this._scrollDown = null;
         }
         if(Boolean(this._submenuLayer) && Boolean(this._submenuLayer.parent))
         {
            this._submenuLayer.parent.removeChild(this._submenuLayer);
         }
         ObjectUtils.disposeObject(this._submenuLayer);
         this._submenuLayer = null;
         if(Boolean(this.eventDockContainer) && Boolean(this.eventDockContainer.parent))
         {
            this.eventDockContainer.parent.removeChild(this.eventDockContainer);
         }
         ObjectUtils.disposeObject(this.eventDockContainer);
         this.eventDockContainer = null;
         if(Boolean(parent))
         {
            parent.removeChild(this);
         }
      }

      private function stopScrollTween() : void
      {
         if(this._scrollTween)
         {
            this._scrollTween.kill();
            this._scrollTween = null;
         }
      }
   }
}
