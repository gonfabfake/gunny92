package bagAndInfo.bag.ring
{
import com.pickgliss.ui.ComponentFactory;
import com.pickgliss.ui.core.Disposeable;
import com.pickgliss.ui.text.FilterFrameText;
import com.pickgliss.utils.ObjectUtils;
import flash.display.Bitmap;
import flash.display.Sprite;
   
   public class RingSystemTip extends Sprite implements Disposeable
   {
       
      
       private var _addition:Vector.<FilterFrameText>;
       
       private var _ringBitmap:Vector.<Bitmap>;

       private var _nextLevel:FilterFrameText;

       private static const GOLD_COLOR:uint = 0xFFD700;
      
      public function RingSystemTip()
      {
         super();
          this._addition = new Vector.<FilterFrameText>(4);
          this._ringBitmap = new Vector.<Bitmap>(4);
          this.initView();
      }
      
      private function initView() : void
      {
         var _loc1_:int = 0;
         _loc1_ = 0;
         while(_loc1_ < this._addition.length)
         {
             this._ringBitmap[_loc1_] = ComponentFactory.Instance.creat("asset.bagAndInfo.bag.RingSystem.tipIcon");
             this._ringBitmap[_loc1_].x = 0;
             this._ringBitmap[_loc1_].scaleX = this._ringBitmap[_loc1_].scaleY = 1.15;
             addChild(this._ringBitmap[_loc1_]);
             this._addition[_loc1_] = ComponentFactory.Instance.creatComponentByStylename("bagAndInfo.bag.RingSystemView.tipData");
              this._addition[_loc1_].x = 22;
               addChild(this._addition[_loc1_]);
              this._addition[_loc1_].textColor = GOLD_COLOR;
              _loc1_++;
          }
          this._nextLevel = ComponentFactory.Instance.creatComponentByStylename("bagAndInfo.bag.RingSystemView.nextData");
          this._nextLevel.textColor = GOLD_COLOR;
          addChild(this._nextLevel);
       }
       
        public function setAdditiontext(param1:Array, param2:int = 0, param3:int = 0, param4:String = null, param5:String = null) : void
        {
         var _loc2_:int = 0;
         _loc2_ = 0;
         var _loc3_:* = 0;
         _loc2_ = 0;
            while(_loc2_ < this._addition.length)
          {
             if(param1 == null || _loc2_ >= param1.length)
             {
                 this._addition[_loc2_].text = "";
                 this._addition[_loc2_].visible = false;
                 this._ringBitmap[_loc2_].visible = false;
                 _loc2_++;
                 continue;
             }
             _loc3_ = Number(param1[_loc2_]) * 0.01;
             this._addition[_loc2_].text = "+" + int(_loc3_);
             this._addition[_loc2_].y = _loc2_ * 26 - 3;
             this._ringBitmap[_loc2_].y = _loc2_ * 26;
             this._addition[_loc2_].visible = true;
             this._ringBitmap[_loc2_].visible = true;
             _loc2_++;
          }
           this._nextLevel.text = param4 != null && param4.length > 0 ? (param5 != null && param5.length > 0 ? param4 + " > " + param5 : param4) : (param3 > 0 ? "Lv " + param2 + " > " + param3 : "Lv " + param2 + " MAX");
          this._nextLevel.x = 0;
           this._nextLevel.y = this._addition.length * 26;
        }

        /**
         * Texto do progresso dos trinkets (anel/pulseira) que evoluem por
         * FusionType. Mantém o mesmo componente/layout do tooltip antigo.
         */
        public function setEvolutionText(param1:String, param2:int, param3:String = null, param4:int = -1) : void
        {
           var _loc1_:int = 0;
           while(_loc1_ < this._addition.length)
           {
              this._addition[_loc1_].visible = false;
              this._ringBitmap[_loc1_].visible = false;
              _loc1_++;
           }
           this._nextLevel.x = 0;
           this._nextLevel.y = 0;
           this._nextLevel.text = param1 + " +" + param2;
           if(param3 != null && param3 != "" && param4 >= 0)
           {
              this._nextLevel.text += "\nPróxima evolução: " + param3 + " +" + param4;
           }
           else
           {
              this._nextLevel.text += "\nMAX";
           }
        }
      
      public function dispose() : void
      {
         var _loc1_:int = 0;
         _loc1_ = 0;
         while(_loc1_ < this._addition.length)
         {
              ObjectUtils.disposeObject(this._addition[_loc1_]);
              this._addition[_loc1_] = null;
              ObjectUtils.disposeObject(this._ringBitmap[_loc1_]);
              this._ringBitmap[_loc1_] = null;
              _loc1_++;
          }
          ObjectUtils.disposeObject(this._nextLevel);
          this._nextLevel = null;
       }
   }
}

