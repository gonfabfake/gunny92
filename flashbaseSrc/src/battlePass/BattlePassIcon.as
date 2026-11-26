package battlePass
{
 import com.pickgliss.ui.core.Disposeable;
 import com.pickgliss.utils.ClassUtils;
 import ddt.manager.hotreload.HotReloadManager;
 import ddt.manager.hotreload.OfficialIconAssets;
 import flash.display.*;
 import flash.events.*;
 import flash.text.*;
 import flash.utils.Timer;
 public final class BattlePassIcon extends Sprite implements Disposeable
 {
  private const SYMBOL:String = "assets.hallIcon.battlePassIcon";
  private var visual:Bitmap;
  private var fallback:TextField;
  private var timer:Timer = new Timer(1000);
  public function BattlePassIcon()
  {
   buttonMode=true; mouseChildren=false;
   graphics.beginFill(0x70421D); graphics.lineStyle(1,0xEAC56B); graphics.drawRoundRect(0,0,68,68,8,8); graphics.endFill();
   fallback=new TextField(); fallback.defaultTextFormat=new TextFormat("_sans",12,0xFFF0C0,true,null,null,null,null,"center");
   fallback.width=68; fallback.height=56; fallback.y=12; fallback.multiline=true; fallback.selectable=false; fallback.mouseEnabled=false; fallback.text="PASSE DE\nBATALHA"; addChild(fallback);
   addEventListener(MouseEvent.CLICK,onClick);
   HotReloadManager.instance.addEventListener(HotReloadManager.UPDATED,onReload,false,0,true);
   timer.addEventListener(TimerEvent.TIMER,onRetry); if(!refresh()) timer.start();
  }
  private function refresh():Boolean
  {
   var data:BitmapData = OfficialIconAssets.create(SYMBOL);
         if(!data || data.width<1 || data.height<1) return false;
   if(visual) { removeChild(visual); visual.bitmapData.dispose(); }
   visual=new Bitmap(data,"auto",true); var s:Number=Math.min(68/data.width,68/data.height); visual.scaleX=visual.scaleY=s; visual.x=(68-visual.width)/2; visual.y=(68-visual.height)/2; addChild(visual); fallback.visible=false; graphics.clear(); timer.stop(); trace("[BATTLEPASS] Icone carregado"); return true;
  }
  private function onRetry(e:TimerEvent):void { refresh(); }
  private function onReload(e:Event):void { if(HotReloadManager.instance.lastModule=="hall") refresh(); }
  private function onClick(e:MouseEvent):void { e.stopPropagation(); BattlePassManager.instance.open(); }
  public function dispose():void { timer.stop(); timer.removeEventListener(TimerEvent.TIMER,onRetry); HotReloadManager.instance.removeEventListener(HotReloadManager.UPDATED,onReload); removeEventListener(MouseEvent.CLICK,onClick); if(visual) { visual.bitmapData.dispose(); visual.bitmapData=null; } if(parent) parent.removeChild(this); }
 }
}
