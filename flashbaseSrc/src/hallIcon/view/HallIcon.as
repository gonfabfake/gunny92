package hallIcon.view
{
   import ddt.manager.hotreload.HotReloadManager;
   import com.pickgliss.ui.ComponentFactory;
   import com.pickgliss.ui.core.Disposeable;
   import com.pickgliss.ui.core.ITipedDisplay;
   import com.pickgliss.ui.text.FilterFrameText;
   import com.pickgliss.utils.ClassUtils;
   import com.pickgliss.utils.ObjectUtils;
   import ddt.utils.PositionUtils;
   import flash.display.Bitmap;
   import flash.display.DisplayObject;
   import flash.display.MovieClip;
   import flash.display.Sprite;
   import flash.events.Event;
   import hallIcon.info.HallIconInfo;
   import hallIcon.HallEventRoutes;
   import flash.text.TextField;
   import flash.text.TextFormat;
   import flash.text.TextFormatAlign;
   
   public class HallIcon extends Sprite implements Disposeable, ITipedDisplay
   {
      
      public static const WONDERFULPLAY:int = 1;
      
      public static const ACTIVITY:int = 2;
       
      
      private var _timeTxt:FilterFrameText;
      
      private var _glowMovie:MovieClip;
      
      private var _icon:DisplayObject;
      
      private var _iconString:String;
      
      private var _iconNumBg:Bitmap;
      
      private var _iconTxt:FilterFrameText;
      
      private var _tipStyle:String;
      
      private var _tipDirctions:String;
      
      private var _tipData:Object;
      
      private var _tipGapH:int;
      
      private var _tipGapV:int;
      
      public var iconInfo:HallIconInfo;
      
      public function HallIcon(param1:String, param2:HallIconInfo)
      {
         super();
         this._iconString = param1;
         this.iconInfo = param2;
         this.initView();
         this.buttonCursorMode(true);
         this.mouseChildren = false;
         HotReloadManager.instance.addEventListener(HotReloadManager.UPDATED,onHotReload,false,0,true);
      }
      
      public function initView() : void
      {
         try
         {
            if(this._iconString)
            {
               this._icon = ComponentFactory.Instance.creat(this._iconString) as DisplayObject;
            }
         }
         catch(error:Error)
         {
            trace("[HALL][ASSET] " + this.iconInfo.icontype + ": " + error.message);
         }
         if(!this._icon)
         {
            this._icon = makeFallback(HallEventRoutes.label(this.iconInfo.icontype));
         }
         addChild(this._icon);
         try
         {
            this._timeTxt = ComponentFactory.Instance.creatComponentByStylename("hallicon.IconTimeTxt");
            if(this._timeTxt) addChild(this._timeTxt);
         }
         catch(timeError:Error) { trace("[HALL][ASSET] time: " + timeError.message); }
         var glow:String = "assets.hallIcon.iconGlow" + this.iconInfo.halltype;
         try
         {
            if(ClassUtils.uiSourceDomain && ClassUtils.uiSourceDomain.hasDefinition(glow))
            {
               this._glowMovie = ClassUtils.CreatInstance(glow) as MovieClip;
               if(this._glowMovie)
               {
                  this._glowMovie.stop();
                  this._glowMovie.visible = false;
                  PositionUtils.setPos(this._glowMovie,"hallIcon.iconGlowPos" + this.iconInfo.halltype);
                  addChild(this._glowMovie);
               }
            }
         }
         catch(glowError:Error) { trace("[HALL][ASSET] glow: " + glowError.message); }
         try
         {
            this._iconNumBg = ComponentFactory.Instance.creatBitmap("assets.hallIcon.numIconBg");
            this._iconTxt = ComponentFactory.Instance.creatComponentByStylename("assets.hallIcon.numTxt");
            if(this._iconNumBg) { this._iconNumBg.visible = false; addChild(this._iconNumBg); }
            if(this._iconTxt) { this._iconTxt.visible = false; addChild(this._iconTxt); }
         }
         catch(numError:Error) { trace("[HALL][ASSET] counter: " + numError.message); }
      }

      private function onHotReload(e:Event):void
      {
         if(HotReloadManager.instance.lastModule != "hall" || !this._iconString) return;
         if(!HotReloadManager.instance.hasBitmap(this._iconString)) return;
         try
         {
            var replacement:DisplayObject = ComponentFactory.Instance.creat(this._iconString) as DisplayObject;
            if(!replacement || replacement.width<=0 || replacement.height<=0) return;
            var old:DisplayObject=this._icon;
            var index:int=old && old.parent==this ? getChildIndex(old) : 0;
            if(old) { replacement.x=old.x; replacement.y=old.y; }
            addChildAt(replacement,index);
            this._icon=replacement;
            if(old) ObjectUtils.disposeObject(old);
         }
         catch(err:Error) { trace("[HOTRELOAD][HALL] "+err.message); }
      }

      public static function makeFallback(label:String) : Sprite
      {
         var tile:Sprite = new Sprite();
         tile.graphics.beginFill(0x573B29);
         tile.graphics.lineStyle(1,0xD4AF37);
         tile.graphics.drawRoundRect(0,0,66,62,8,8);
         tile.graphics.endFill();
         var tf:TextField = new TextField();
         var fmt:TextFormat = new TextFormat("Arial",11,0xFFFFFF,true);
         fmt.align = TextFormatAlign.CENTER;
         tf.defaultTextFormat = fmt;
         tf.width = 62;
         tf.height = 57;
         tf.x = 2;
         tf.y = 4;
         tf.wordWrap = true;
         tf.multiline = true;
         tf.selectable = false;
         tf.mouseEnabled = false;
         tf.text = label;
         tile.addChild(tf);
         tile.mouseChildren = false;
         return tile;
      }
      
      public function updateIcon(param1:HallIconInfo) : void
      {
         this.iconInfo = param1;
         if(this.iconInfo.timemsg == null)
         {
            this.iconInfo.timemsg = "";
         }
         this.setTimeTxt(this.iconInfo.timemsg);
         if(this.iconInfo.timemsg == "")
         {
            this.setFightState(this.iconInfo.fightover);
         }
         if(this.iconInfo.timemsg == "" && !this.iconInfo.fightover)
         {
            this.setGlow(true);
         }
         else
         {
            this.setGlow(false);
         }
         this.setNumShow(this.iconInfo.num);
      }
      
      private function setTimeTxt(param1:String) : void
      {
         if(param1 == "")
         {
            this._icon.alpha = 1;
            this.buttonCursorMode(true);
         }
         else
         {
            this._icon.alpha = 0.6;
            this.buttonCursorMode(false);
         }
         if(this._timeTxt) this._timeTxt.text = param1;
      }
      
       private function setGlow(param1:Boolean) : void
       {
          if(!this._glowMovie)
          {
             return;
          }
          if(param1)
         {
            this._glowMovie.play();
            this._glowMovie.visible = true;
         }
         else if(Boolean(this._glowMovie))
         {
            this._glowMovie.stop();
            this._glowMovie.visible = false;
         }
      }
      
      private function setFightState(param1:Boolean) : void
      {
         if(param1)
         {
            this._icon.alpha = 0.6;
         }
         else
         {
            this._icon.alpha = 1;
         }
      }
      
      private function setNumShow(param1:int) : void
      {
         if(!this._iconTxt || !this._iconNumBg) return;
         this._iconTxt.text = param1.toString();
         if(param1 > -1)
         {
            this._iconNumBg.visible = true;
            this._iconTxt.visible = true;
         }
         else
         {
            this._iconNumBg.visible = false;
            this._iconTxt.visible = false;
         }
      }
      
      private function buttonCursorMode(param1:Boolean) : void
      {
         this.buttonMode = param1;
         this.mouseEnabled = param1;
      }
      
      public function get tipStyle() : String
      {
         return this._tipStyle;
      }
      
      public function get tipData() : Object
      {
         return this._tipData;
      }
      
      public function get tipDirctions() : String
      {
         return this._tipDirctions;
      }
      
      public function get tipGapV() : int
      {
         return this._tipGapV;
      }
      
      public function get tipGapH() : int
      {
         return this._tipGapH;
      }
      
      public function set tipStyle(param1:String) : void
      {
         this._tipStyle = param1;
      }
      
      public function set tipData(param1:Object) : void
      {
         this._tipData = param1;
      }
      
      public function set tipDirctions(param1:String) : void
      {
         this._tipDirctions = param1;
      }
      
      public function set tipGapV(param1:int) : void
      {
         this._tipGapV = param1;
      }
      
      public function set tipGapH(param1:int) : void
      {
         this._tipGapH = param1;
      }
      
      public function asDisplayObject() : DisplayObject
      {
         return this;
      }
      
      public function dispose() : void
      {
         HotReloadManager.instance.removeEventListener(HotReloadManager.UPDATED,onHotReload);
         ObjectUtils.disposeObject(this._timeTxt);
         this._timeTxt = null;
         if(Boolean(this._glowMovie))
         {
            this._glowMovie.stop();
            ObjectUtils.disposeObject(this._glowMovie);
            this._glowMovie = null;
         }
         ObjectUtils.disposeObject(this._iconNumBg);
         this._iconNumBg = null;
         ObjectUtils.disposeObject(this._iconTxt);
         this._iconTxt = null;
         ObjectUtils.disposeObject(this._icon);
         this._icon = null;
         if(Boolean(parent))
         {
            parent.removeChild(this);
         }
      }
   }
}
