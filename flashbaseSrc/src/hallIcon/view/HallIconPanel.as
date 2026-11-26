package hallIcon.view
{
   import com.greensock.TweenLite;
   import com.pickgliss.toplevel.StageReferance;
   import com.pickgliss.ui.ComponentFactory;
   import com.pickgliss.ui.core.Disposeable;
   import com.pickgliss.ui.text.FilterFrameText;
   import com.pickgliss.utils.ObjectUtils;
   import ddt.manager.SoundManager;
   import flash.display.Bitmap;
   import flash.display.DisplayObject;
   import flash.display.DisplayObjectContainer;
   import flash.display.InteractiveObject;
   import flash.geom.Rectangle;
   import flash.geom.Point;
   import flash.display.Sprite;
   import flash.events.MouseEvent;
   import hallIcon.HallIconManager;
   
   public class HallIconPanel extends Sprite implements Disposeable
   {
      
      public static const LEFT:String = "left";
      
      public static const RIGHT:String = "right";
      
      public static const BOTTOM:String = "bottom";
       
      
      private var _mainIcon:DisplayObject;
      
      private var _mainIconString:String;
      
      private var _hotNumBg:Bitmap;
      
      private var _hotNum:FilterFrameText;
      
      private var _iconArray:Array;
      
      private var _iconBox:hallIcon.view.HallIconBox;
      
      private var direction:String;
      
      private var vNum:int;
      
      private var hNum:int;
      
      private var WHSize:Array;
      
      private var tweenLiteMax:TweenLite;
      
      private var tweenLiteSmall:TweenLite;
      
      private var isExpand:Boolean;

   public var submenuLayer:Sprite = null;

   private var _externalSubmenu:Boolean = false;
      
      public function HallIconPanel(param1:String, param2:String = "left", param3:int = -1, param4:int = -1, param5:Array = null)
      {
         super();
         this._mainIconString = param1;
         this.direction = param2;
         this.hNum = param3;
         this.vNum = param4;
         if(this.hNum == -1 && this.vNum == -1)
         {
            this.vNum = 1;
         }
         if(param5 == null)
         {
            param5 = [78,78];
         }
         this.WHSize = param5;
         this.initView();
         this.initEvent();
      }
      
      private function initView() : void
      {
         try { this._mainIcon = ComponentFactory.Instance.creat(this._mainIconString) as DisplayObject; }
         catch(error:Error) { trace("[HALL][ASSET] main: " + error.message); }
         if(!this._mainIcon)
         {
            this._mainIcon = HallIcon.makeFallback(this._mainIconString.indexOf("wonderfulPlay") >= 0 ? "Competições" : "Eventos");
         }
         if(this._mainIcon is Sprite)
         {
            Sprite(this._mainIcon).buttonMode = true;
            Sprite(this._mainIcon).mouseChildren = false;
         }
         addChild(this._mainIcon);
         try
         {
            this._hotNumBg = ComponentFactory.Instance.creatBitmap("assets.hallIcon.hotNumBg");
            if(this._hotNumBg) addChild(this._hotNumBg);
            this._hotNum = ComponentFactory.Instance.creatComponentByStylename("hallicon.hallIconPanel.hotNum");
            if(this._hotNum) this._hotNum.text = "0";
         }
         catch(counterError:Error) { trace("[HALL][ASSET] panel count: " + counterError.message); }
         if(this._hotNum is InteractiveObject)
         {
            InteractiveObject(this._hotNum).mouseEnabled = false;
         }
         if(this._hotNum) addChild(this._hotNum);
         this.updateHotNum();
         this._iconArray = new Array();
         this._iconBox = new hallIcon.view.HallIconBox();
         this._iconBox.visible = false;
         addChild(this._iconBox);
      }
      
      private function initEvent() : void
      {
         // O clique principal e tratado localmente; o stage apenas fecha ao clicar fora.
         addEventListener(MouseEvent.CLICK,this.__mainIconHandler);
         StageReferance.stage.addEventListener(MouseEvent.CLICK,this.__outsideClickHandler);
      }
      
      public function addIcon(param1:DisplayObject, param2:String, param3:int = 0, param4:Boolean = false) : DisplayObject
      {
         this._iconBox.addChild(param1);
         var _loc5_:Object = {};
         _loc5_.icon = param1;
         _loc5_.icontype = param2;
         _loc5_.orderId = param3;
         _loc5_.flag = param4;
         this._iconArray.push(_loc5_);
         this.arrange();
         return param1;
      }
      
      public function getIconByType(param1:String) : DisplayObject
      {
         var _loc2_:DisplayObject = null;
         var _loc3_:String = null;
         var _loc4_:int = 0;
         while(_loc4_ < this._iconArray.length)
         {
            _loc3_ = String(this._iconArray[_loc4_].icontype);
            if(_loc3_ == param1)
            {
               _loc2_ = this._iconArray[_loc4_].icon;
               break;
            }
            _loc4_++;
         }
         return _loc2_;
      }
      
      public function removeIconByType(param1:String) : void
      {
         var _loc2_:DisplayObject = null;
         var _loc3_:String = null;
         var _loc4_:int = 0;
         var _loc5_:int = 0;
         while(_loc5_ < this._iconArray.length)
         {
            _loc3_ = String(this._iconArray[_loc5_].icontype);
            if(_loc3_ == param1)
            {
               _loc2_ = this._iconArray[_loc5_].icon;
               this._iconArray.splice(_loc5_,1);
               break;
            }
            _loc5_++;
         }
         if(Boolean(_loc2_))
         {
            _loc4_ = this._iconBox.getChildIndex(_loc2_);
            if(_loc4_ != -1)
            {
               this._iconBox.removeChildAt(_loc4_);
            }
         }
         if(Boolean(_loc2_))
         {
            ObjectUtils.disposeObject(_loc2_);
         }
         this.arrange();
      }
      
      public function arrange() : void
      {
         this.iconSortOn();
         this.updateIconsPos();
         if(this.isExpand)
         {
            if(this._iconArray.length == 0)
            {
               this.expand(false);
            }
            else
            {
               this.updateDirectionPos();
            }
         }
         this.updateHotNum();
      }
      
      private function updateIconsPos() : void
      {
         var _loc1_:DisplayObject = null;
         var _loc2_:int = 0;
         while(_loc2_ < this._iconArray.length)
         {
            _loc1_ = this._iconArray[_loc2_].icon;
            if(this.hNum == -1)
            {
               _loc1_.x = _loc2_ * this.WHSize[0];
            }
            else
            {
               _loc1_.x = int(_loc2_ % this.hNum) * this.WHSize[0];
            }
            if(this.vNum == -1)
            {
               _loc1_.y = int(_loc2_ / this.hNum) * this.WHSize[1];
            }
            else
            {
               _loc1_.y = _loc2_ * this.WHSize[1];
            }
            _loc2_++;
         }
      }
      
      private function updateDirectionPos() : void
      {
         if(this._externalSubmenu && this.submenuLayer && this._iconBox.parent == this.submenuLayer)
         {
            this.positionExternalSubmenu();
            return;
         }
         if(this.direction == LEFT)
         {
            this._iconBox.x = -this.getIconSpriteWidth() - 10;
            this._iconBox.y = -(this.getIconSpriteHeight() - this.WHSize[1]) / 2;
         }
         else if(this.direction == RIGHT)
         {
            this._iconBox.x = this._mainIcon.x + this._mainIcon.width + 10;
            this._iconBox.y = -(this.getIconSpriteHeight() - this.WHSize[1]) / 2;
         }
         else if(this.direction == BOTTOM)
         {
            if(HallIconManager.instance.model.firstRechargeIsOpen && Boolean(this._iconArray[0].flag))
            {
               this._iconBox.x = -350;
            }
            else
            {
               this._iconBox.x = -(this.getIconSpriteWidth() - this.WHSize[0]);
            }
            this._iconBox.y = this._mainIcon.y + this.WHSize[1] + 5;
         }
      }
      
      public function iconSortOn() : void
      {
         if(this._iconArray.length > 1)
         {
            this._iconArray.sort(this.sortFunctin);
         }
      }
      
      private function sortFunctin(param1:Object, param2:Object) : Number
      {
         if(param1.orderId > param2.orderId)
         {
            return 1;
         }
         if(param1.orderId < param2.orderId)
         {
            return -1;
         }
         return 0;
      }
      
      public function expand(param1:Boolean) : void
      {
         if(!this._iconBox || !this._iconArray || this.isExpand == param1)
         {
            return;
         }
         if(param1 && this._iconArray.length == 0)
         {
            return;
         }
         this.killTweenLiteMax();
         this.killTweenLiteSmall();
         this.isExpand = param1;
         // O submenu do Hall fica fora da mascara do dock. Nao depende de tween
         // para receber cliques e nunca fica com escala zero apos uma troca rapida.
         if(this.submenuLayer || this._externalSubmenu)
         {
            if(param1 && this.submenuLayer)
            {
               this._externalSubmenu = true;
               if(this._iconBox.parent != this.submenuLayer)
               {
                  this.submenuLayer.addChild(this._iconBox);
               }
               this._iconBox.scaleX = this._iconBox.scaleY = 1;
               this._iconBox.alpha = 1;
               this.positionExternalSubmenu();
               this._iconBox.visible = true;
            }
            else
            {
               this._iconBox.visible = false;
               if(this._iconBox.parent != this)
               {
                  addChild(this._iconBox);
               }
               this._externalSubmenu = false;
            }
            return;
         }
         if(param1)
         {
            this.updateDirectionPos();
            var endX:Number = this._iconBox.x;
            var endY:Number = this._iconBox.y;
            this._iconBox.x = this._mainIcon.x;
            this._iconBox.y = 0;
            this._iconBox.scaleX = this._iconBox.scaleY = 0;
            this._iconBox.alpha = 0;
            this._iconBox.visible = true;
            this.tweenLiteMax = TweenLite.to(this._iconBox,0.2,{
               "x":endX,"y":endY,"alpha":1,"scaleX":1,"scaleY":1,
               "onComplete":this.tweenLiteMaxCloseComplete
            });
         }
         else
         {
            this.tweenLiteSmall = TweenLite.to(this._iconBox,0.2,{
               "x":this._mainIcon.x,"y":0,"alpha":0,"scaleX":0,"scaleY":0,
               "onComplete":this.tweenLiteSmallCloseComplete
            });
         }
      }

      private function positionExternalSubmenu() : void
      {
         if(!this.submenuLayer || !this._mainIcon || !this._iconBox)
         {
            return;
         }
         // Todas as medidas abaixo pertencem a mesma camada visual.
         var mainBounds:Rectangle = this._mainIcon.getBounds(this.submenuLayer);
         var menuWidth:Number = this.getIconSpriteWidth();
         var menuHeight:Number = this.getIconSpriteHeight();
         if(this.direction == LEFT)
         {
            this._iconBox.x = mainBounds.left - menuWidth - 10;
            this._iconBox.y = mainBounds.top + (mainBounds.height - menuHeight) / 2;
         }
         else if(this.direction == RIGHT)
         {
            this._iconBox.x = mainBounds.right + 10;
            this._iconBox.y = mainBounds.top + (mainBounds.height - menuHeight) / 2;
         }
         else
         {
            this._iconBox.x = mainBounds.right - menuWidth;
            this._iconBox.y = mainBounds.bottom + 5;
         }
         if(this.stage)
         {
            var p0:Point = this.submenuLayer.globalToLocal(new Point(0,0));
            var p1:Point = this.submenuLayer.globalToLocal(new Point(this.stage.stageWidth,this.stage.stageHeight));
            this._iconBox.x = Math.max(p0.x + 12,Math.min(this._iconBox.x,p1.x - menuWidth - 4));
            this._iconBox.y = Math.max(p0.y + 10,Math.min(this._iconBox.y,p1.y - menuHeight - 4));
         }
      }

      public function addSubmenuClickListener(listener:Function) : void
      {
         this._iconBox.addEventListener(MouseEvent.CLICK,listener);
      }

      public function removeSubmenuClickListener(listener:Function) : void
      {
         if(this._iconBox)
         {
            this._iconBox.removeEventListener(MouseEvent.CLICK,listener);
         }
      }

      private function tweenLiteSmallCloseComplete() : void
      {
         this.tweenLiteSmall = null;
         if(!this.isExpand && this._iconBox)
         {
            this._iconBox.visible = false;
         }
      }

      private function tweenLiteMaxCloseComplete() : void
      {
         this.tweenLiteMax = null;
      }

      private function getIconSpriteWidth() : Number
      {
         var _loc1_:Number = 0;
         if(this._iconArray.length == 0)
         {
            _loc1_ = 0;
         }
         else if(this.hNum == -1)
         {
            _loc1_ = this._iconArray.length * this.WHSize[0];
         }
         else if(this._iconArray.length >= this.hNum)
         {
            _loc1_ = this.hNum * this.WHSize[0];
         }
         else
         {
            _loc1_ = this._iconArray.length * this.WHSize[0];
         }
         return _loc1_;
      }
      
      private function getIconSpriteHeight() : Number
      {
         var _loc1_:int = 0;
         var _loc2_:Number = 0;
         if(this._iconArray.length == 0)
         {
            _loc2_ = 0;
         }
         else if(this.hNum == -1)
         {
            _loc2_ = Number(this.WHSize[1]);
         }
         else if(this._iconArray.length >= this.hNum)
         {
            _loc1_ = this._iconArray.length / this.hNum;
            if(Boolean(this._iconArray.length % this.hNum))
            {
               _loc1_ += 1;
            }
            _loc2_ = _loc1_ * this.WHSize[1];
         }
         else
         {
            _loc2_ = Number(this.WHSize[1]);
         }
         return _loc2_;
      }
      
      public function isMainIconTarget(target:Object) : Boolean
      {
         if(target == this || target == this._mainIcon || target == this._hotNum || target == this._hotNumBg)
         {
            return true;
         }
         return this._mainIcon is DisplayObjectContainer && target is DisplayObject &&
            DisplayObjectContainer(this._mainIcon).contains(DisplayObject(target));
      }

      private function __mainIconHandler(param1:MouseEvent) : void
      {
         if(this.isMainIconTarget(param1.target))
         {
            SoundManager.instance.play("008");
            this.expand(!this.isExpand);
         }
      }

      private function __outsideClickHandler(param1:MouseEvent) : void
      {
         if(!this.isExpand || this.isMainIconTarget(param1.target))
         {
            return;
         }
         var clicked:DisplayObject = param1.target as DisplayObject;
         if(clicked && this._iconBox && this._iconBox.contains(clicked) && !(clicked is HallIcon))
         {
            return;
         }
         this.expand(false);
      }

      private function updateHotNum() : void
      {
         var _loc1_:Boolean = false;
         if(!this._hotNum || !this._hotNumBg) return;
         if(Boolean(this._iconArray) && this._iconArray.length > 0)
         {
            _loc1_ = true;
            this._hotNum.text = this._iconArray.length + "";
         }
         else
         {
            this._hotNum.text = "0";
         }
         this._hotNumBg.visible = this._hotNum.visible = _loc1_;
      }
      
      public function get mainIcon() : DisplayObject
      {
         return this._mainIcon;
      }
      
      public function get count() : int
      {
         return this._iconArray.length;
      }
      
      override public function get height() : Number
      {
         if(Boolean(this._mainIcon))
         {
            return this._mainIcon.height;
         }
         return 0;
      }
      
      override public function get width() : Number
      {
         if(Boolean(this._mainIcon))
         {
            return this._mainIcon.width;
         }
         return 0;
      }
      
      private function killTweenLiteMax() : void
      {
         if(!this.tweenLiteMax)
         {
            return;
         }
         this.tweenLiteMax.kill();
         this.tweenLiteMax = null;
      }
      
      private function killTweenLiteSmall() : void
      {
         if(!this.tweenLiteSmall)
         {
            return;
         }
         this.tweenLiteSmall.kill();
         this.tweenLiteSmall = null;
      }
      
      private function removeEvent() : void
      {
         removeEventListener(MouseEvent.CLICK,this.__mainIconHandler);
         StageReferance.stage.removeEventListener(MouseEvent.CLICK,this.__outsideClickHandler);
      }
      
      public function dispose() : void
      {
         this.killTweenLiteMax();
         this.killTweenLiteSmall();
         this.removeEvent();
         ObjectUtils.disposeObject(this._mainIcon);
         this._mainIcon = null;
         ObjectUtils.disposeObject(this._hotNumBg);
         this._hotNumBg = null;
         ObjectUtils.disposeObject(this._hotNum);
         this._hotNum = null;
         ObjectUtils.disposeObject(this._iconBox);
         this._iconBox = null;
         if(Boolean(parent))
         {
            parent.removeChild(this);
         }
         this._iconArray = null;
         this.WHSize = null;
         this.direction = null;
         this._mainIconString = null;
         this.vNum = 0;
         this.hNum = 0;
      }
   }
}
