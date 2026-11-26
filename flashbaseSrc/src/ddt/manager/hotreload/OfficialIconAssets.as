package ddt.manager.hotreload
{
 import flash.display.Bitmap;
 import flash.display.BitmapData;
 import flash.geom.Point;
 import com.pickgliss.utils.ClassUtils;
 public final class OfficialIconAssets
 {
  [Embed(source="assets/battle.png")] private static const Battle:Class;
  [Embed(source="assets/guild.png")] private static const Guild:Class;
  public static function valid(data:BitmapData):Boolean
  {
   var result:Boolean = false;
   if(data != null)
   {
    try
    {
     result = data.width > 0 && data.height > 0 &&
              !data.getColorBoundsRect(0xFF000000, 0, false).isEmpty();
    }
    catch(e:Error)
    {
     result = false;
    }
   }
   return result;
  }
  public static function create(symbol:String):BitmapData
  {
   var data:BitmapData;
   try { data=ClassUtils.CreatInstance(symbol) as BitmapData; } catch(e:Error) { trace("[ICON V5] SWF: "+e.message); }
   if(!valid(data))
   {
    if(data) { try { data.dispose(); } catch(ignored:Error) {} }
    data=null;
    try { data=ClassUtils.CreatInstance(symbol,[0,0]) as BitmapData; } catch(e2:Error) {}
   }
   if(valid(data)) { trace("[ICON V5] SWF OK "+symbol); return data; }
   if(data) { try { data.dispose(); } catch(ignored2:Error) {} }
   var image:Bitmap;
   if(symbol=="assets.hallIcon.battlePassIcon") image=new Battle() as Bitmap;
   else if(symbol=="asset.building.cfguilda") image=new Guild() as Bitmap;
   else return null;
   trace("[ICON V5] EMBED OK "+symbol);
   return image.bitmapData.clone();
  }
 }
}
