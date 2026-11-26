package consortion.view.selfConsortia
{
   import ddt.manager.MessageTipManager;
   import guildBoss.GuildBossController;
   import ddt.manager.PlayerManager;
   import flash.display.Sprite;
   import flash.display.Bitmap;
   import flash.display.BitmapData;
   import flash.events.Event;
   import flash.events.MouseEvent;
   import flash.events.TimerEvent;
   import flash.utils.Timer;
   import com.pickgliss.utils.ClassUtils;
   import ddt.manager.hotreload.HotReloadManager;
 import ddt.manager.hotreload.OfficialIconAssets;
   import flash.text.TextField;
   import flash.text.TextFormat;
   import flash.text.TextFormatAlign;
   import com.pickgliss.ui.core.Disposeable;

   /** Asset-independent entry. Bind the real guild boss controller when available. */
   public class GuildBossButton extends Sprite implements Disposeable
   {
      [Embed(source="../../../ddt/manager/hotreload/assets/guild.png")]
      private static const GuildIcon:Class;
      private static var _opener:Function;
      private var _bitmap:Bitmap;
      private var _label:TextField;
      private var _timer:Timer = new Timer(1000);
      public static function registerOpener(opener:Function):void { _opener = opener; }
      public static function openBoss():void
      {
         if(!PlayerManager.Instance.Self || PlayerManager.Instance.Self.ConsortiaID <= 0) { MessageTipManager.getInstance().show("Entre em uma guilda primeiro."); return; }
         if(_opener != null) { _opener(); return; }
         GuildBossController.open();
      }
      public function GuildBossButton()
      {
         super();
         buttonMode = true;
         mouseEnabled = true;
         alpha = 1;
         mouseChildren = false;
         graphics.lineStyle(2,0xE7BC70);
         graphics.beginFill(0x593319);
         graphics.drawRoundRect(1,1,70,66,9,9);
         graphics.endFill();
         graphics.lineStyle(1,0xE4C58B);
         graphics.beginFill(0xA24229);
         graphics.drawRoundRect(5,5,62,58,7,7);
         graphics.endFill();
         // Stylized monster silhouette.
         graphics.lineStyle(1,0x3B2014);
         graphics.beginFill(0xF2C669);
         graphics.moveTo(18,12); graphics.lineTo(28,17); graphics.lineTo(36,12);
         graphics.lineTo(44,17); graphics.lineTo(54,12); graphics.lineTo(51,28);
         graphics.lineTo(43,35); graphics.lineTo(29,35); graphics.lineTo(21,28);
         graphics.lineTo(18,12); graphics.endFill();
         graphics.lineStyle(0,0x3B2014);
         graphics.beginFill(0x3B2014); graphics.drawCircle(30,24,3); graphics.drawCircle(42,24,3); graphics.endFill();
         var label:TextField = new TextField();
         _label=label;
         var fmt:TextFormat = new TextFormat("_sans",12,0xFFF3D1,true);
         fmt.align = TextFormatAlign.CENTER;
         label.defaultTextFormat = fmt;
         label.width = 70; label.height = 32; label.x = 1; label.y = 35;
         label.multiline = true; label.selectable = false; label.mouseEnabled = false;
         label.text = "Chefe da\nGuilda";
         addChild(label);
         addEventListener(MouseEvent.CLICK,onClick);
         HotReloadManager.instance.addEventListener(HotReloadManager.UPDATED,onReload,false,0,true);
         _timer.addEventListener(TimerEvent.TIMER,onRetry);
         if(!refreshIcon()) _timer.start();
      }
      private function onClick(e:MouseEvent):void { e.stopPropagation(); openBoss(); }
      private function onRetry(e:TimerEvent):void { refreshIcon(); }
      private function onReload(e:Event):void { if(HotReloadManager.instance.lastModule=="guild") refreshIcon(); }
      private function refreshIcon():Boolean
      {
         var data:BitmapData;
         var image:Bitmap;
         if(HotReloadManager.instance.hasBitmap("asset.building.cfguilda"))
         {
            data = HotReloadManager.instance.createBitmap("asset.building.cfguilda");
         }
         if(!OfficialIconAssets.valid(data))
         {
            image = new GuildIcon() as Bitmap;
            if(image != null) data = image.bitmapData.clone();
         }
         if(!data || data.width<1 || data.height<1) return false;
         if(_bitmap) { removeChild(_bitmap); _bitmap.bitmapData.dispose(); }
         _bitmap=new Bitmap(data,"auto",true);
         var scale:Number=Math.min(70/data.width,66/data.height);
         _bitmap.scaleX=_bitmap.scaleY=scale; _bitmap.x=(72-_bitmap.width)/2; _bitmap.y=(68-_bitmap.height)/2;
         addChild(_bitmap); _label.visible=false; graphics.clear(); graphics.beginFill(0,0); graphics.drawRect(0,0,72,68); graphics.endFill(); _timer.stop(); trace("[GUILDBOSS V5.2] Icone carregado " + data.width + "x" + data.height); return true;
      }
      public function dispose():void
      {
         _timer.stop(); _timer.removeEventListener(TimerEvent.TIMER,onRetry);
         HotReloadManager.instance.removeEventListener(HotReloadManager.UPDATED,onReload);
         removeEventListener(MouseEvent.CLICK,onClick);
         if(_bitmap) { _bitmap.bitmapData.dispose(); _bitmap.bitmapData=null; }
         if(parent) parent.removeChild(this);
      }
   }
}
