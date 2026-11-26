package com.pickgliss.utils
{
   import flash.display.Bitmap;
   import flash.display.BitmapData;
   import flash.display.DisplayObject;
   import flash.system.ApplicationDomain;

   public final class SwfIconResolver
   {
      public static function create(name:String, w:int = 70, h:int = 70):DisplayObject
      {
         if(!name) return null;
         var domains:Array = [ClassUtils.uiSourceDomain, ApplicationDomain.currentDomain];
         for each(var domain:ApplicationDomain in domains)
         {
            if(!domain || !domain.hasDefinition(name)) continue;
            var cls:Class = domain.getDefinition(name) as Class;
            if(!cls) continue;
            var asset:Object;
            try { asset = new cls(); }
            catch(first:Error)
            {
               try { asset = new cls(w,h); }
               catch(second:Error) { trace("[ICON] " + name + ": " + second.message); continue; }
            }
            if(asset is BitmapData && BitmapData(asset).width > 0 && BitmapData(asset).height > 0) return new Bitmap(asset as BitmapData,"auto",true);
            if(asset is DisplayObject) return asset as DisplayObject;
            trace("[ICON] Tipo incompatível: " + name);
         }
         return null;
      }
   }
}
