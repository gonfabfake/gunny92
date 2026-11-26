import sys

p = sys.argv[1]
s = open(p, encoding="utf-8").read()

start = s.index("     this._iconBox.x = this._mainIcon.x;")
end = s.index("   private function tweenLiteSmallCloseComplete() : void")

new_block = '''                if(this.submenuLayer != null)
                {
                   this._externalSubmenu = true;
                   if(this._iconBox.parent && this._iconBox.parent != this.submenuLayer)
                   {
                      this._iconBox.parent.removeChild(this._iconBox);
                   }
                   if(!this._iconBox.parent)
                   {
                      this.submenuLayer.addChild(this._iconBox);
                   }
                   var _loc4_:Point = this.submenuLayer.globalToLocal(this.localToGlobal(new Point(this._mainIcon.x,0)));
                   var _loc5_:Point = this.submenuLayer.globalToLocal(this.localToGlobal(new Point(_loc3_,_loc2_)));
                   this._iconBox.x = _loc4_.x;
                   this._iconBox.y = _loc4_.y;
                   this._iconBox.scaleX = 0;
                   this._iconBox.scaleY = 0;
                   this._iconBox.alpha = 0;
                   this._iconBox.visible = true;
                   this.tweenLiteMax = TweenLite.to(this._iconBox,0.2,{
                      "x":_loc5_.x,
                      "y":_loc5_.y,
                      "alpha":1,
                      "scaleX":1,
                      "scaleY":1,
                      "onComplete":this.tweenLiteMaxCloseComplete
                   });
                }
                else
                {
                   this._iconBox.x = this._mainIcon.x;
                   this._iconBox.y = 0;
                   this._iconBox.scaleX = 0;
                   this._iconBox.scaleY = 0;
                   this._iconBox.alpha = 0;
                   this._iconBox.visible = true;
                   this.tweenLiteMax = TweenLite.to(this._iconBox,0.2,{
                      "x":_loc3_,
                      "y":_loc2_,
                      "alpha":1,
                      "scaleX":1,
                      "scaleY":1,
                      "onComplete":this.tweenLiteMaxCloseComplete
                   });
                }
             }
             else
             {
                if(this._externalSubmenu && this.submenuLayer != null && this._iconBox.parent == this.submenuLayer)
                {
                   var _loc6_:Point = this.submenuLayer.globalToLocal(this.localToGlobal(new Point(this._mainIcon.x,0)));
                   this.tweenLiteSmall = TweenLite.to(this._iconBox,0.2,{
                      "x":_loc6_.x,
                      "y":_loc6_.y,
                      "alpha":0,
                      "scaleX":0,
                      "scaleY":0,
                      "onComplete":this.tweenLiteSmallCloseComplete
                   });
                }
                else
                {
                   this.tweenLiteSmall = TweenLite.to(this._iconBox,0.2,{
                      "x":this._mainIcon.x,
                      "y":0,
                      "alpha":0,
                      "scaleX":0,
                      "scaleY":0,
                      "onComplete":this.tweenLiteSmallCloseComplete
                   });
                }
             }
          }
       }

       private function tweenLiteSmallCloseComplete() : void
       {
          this.killTweenLiteSmall();
          this._iconBox.visible = false;
          if(this._externalSubmenu && this.submenuLayer != null && Boolean(this._iconBox.parent) && this._iconBox.parent == this.submenuLayer)
          {
             this._iconBox.parent.removeChild(this._iconBox);
             addChild(this._iconBox);
             this._externalSubmenu = false;
          }
'''

s = s[:start] + new_block + s[end:]
open(p, "w", encoding="utf-8").write(s)
print("done")
