package battlePass
{
   import com.pickgliss.ui.LayerManager;
   import com.pickgliss.ui.ComponentSetting;
   import com.pickgliss.toplevel.StageReferance;
   import com.pickgliss.ui.core.Disposeable;
   import flash.display.Sprite;
   import flash.display.DisplayObject;
   import flash.display.Loader;
   import flash.display.Stage;
   import flash.events.Event;
   import flash.events.MouseEvent;
   import flash.events.IOErrorEvent;
   import flash.events.SecurityErrorEvent;
   import flash.events.TimerEvent;
   import flash.net.URLRequest;
   import flash.system.ApplicationDomain;
   import flash.system.LoaderContext;
   import flash.text.TextField;
   import flash.text.TextFormat;
   import flash.utils.Timer;
   import ddt.manager.MessageTipManager;

   // The external SWF owns its visual layout; this class owns its lifetime.
   public final class BattlePassSwfWindow extends Sprite implements Disposeable
   {
      private var manager:BattlePassManager;
      private var loader:Loader;
      private var ui:DisplayObject;
      private var api:Object;
      private var status:Sprite;
      private var stageRef:Stage;
      private var timeout:Timer;
      private var disposed:Boolean = false;
      private var url:String;

      public function BattlePassSwfWindow(owner:BattlePassManager)
      {
         super();
         manager = owner;
         addEventListener(Event.ADDED_TO_STAGE, added);
         addEventListener(Event.REMOVED_FROM_STAGE, removed);
         showLoading();
      }

      public function start():void
      {
         if(disposed || loader || ui) return;
         try
         {
            var base:String = ComponentSetting.FLASHSITE;
            if(base == null || base.length == 0) throw new Error("FLASHSITE nao configurado");
            if(base.charAt(base.length-1) != "/") base += "/";
            url = base + ComponentSetting.getUISourcePath(BattlePassConfig.SWF_MODULE);
            trace("[BATTLEPASS] Carregando " + url);
            loader = new Loader();
            loader.contentLoaderInfo.addEventListener(Event.COMPLETE, loaded);
            loader.contentLoaderInfo.addEventListener(IOErrorEvent.IO_ERROR, failed);
            loader.contentLoaderInfo.addEventListener(SecurityErrorEvent.SECURITY_ERROR, failed);
            timeout = new Timer(20000,1);
            timeout.addEventListener(TimerEvent.TIMER_COMPLETE, timedOut);
            timeout.start();
            // Child domain keeps the external assets out of the game's main domain.
            loader.load(new URLRequest(url), new LoaderContext(false, new ApplicationDomain(ApplicationDomain.currentDomain)));
         }
         catch(error:Error) { fail(error.message); }
      }

      private function loaded(e:Event):void
      {
         if(disposed || !loader) return;
         stopTimer();
         detachLoaderListeners();
         try
         {
            var domain:ApplicationDomain = loader.contentLoaderInfo.applicationDomain;
            var linkage:String = BattlePassConfig.SWF_CLASS;
            if(!domain || !domain.hasDefinition(linkage)) throw new Error("Classe ausente: " + linkage);
            var type:Class = domain.getDefinition(linkage) as Class;
            if(!type) throw new Error("Linkage nao e uma classe");
            api = new type();
            ui = api as DisplayObject;
            if(!ui) throw new Error("Classe principal nao e DisplayObject");
            if(!(api.open is Function) || !(api.showPage is Function) || !(api.updateProgress is Function) || !(api.setMissions is Function) || !(api.setProducts is Function)) throw new Error("API do SWF incompleta");
            ui.addEventListener("battlePassClose", onClose);
            ui.addEventListener("battlePassElite", onPreviewAction);
            ui.addEventListener("battlePassBuy", onPreviewAction);
            if(status && status.parent) removeChild(status);
            status = null;
            addChild(ui);
            api.open();
            center();
            trace("[BATTLEPASS] Interface externa aberta em modo visual");
         }
         catch(error:Error) { fail(error.message); }
      }

      private function showLoading():void
      {
         status = new Sprite();
         status.graphics.beginFill(0x211A38);
         status.graphics.lineStyle(2,0xD9B659);
         status.graphics.drawRoundRect(280,240,440,120,12);
         status.graphics.endFill();
         var text:TextField = new TextField();
         text.defaultTextFormat = new TextFormat("Arial",18,0xFFFFFF,true);
         text.text = "Carregando Passe de Batalha...";
         text.x = 305; text.y = 260; text.width = 390; text.height = 35;
         text.selectable = false; text.mouseEnabled = false;
         status.addChild(text);
         var cancel:Sprite = new Sprite();
         cancel.graphics.beginFill(0x69458A);
         cancel.graphics.drawRoundRect(0,0,130,30,6); cancel.graphics.endFill();
         var label:TextField = new TextField();
         label.defaultTextFormat = new TextFormat("Arial",14,0xFFFFFF,true);
         label.text = "Cancelar"; label.x=30; label.y=4; label.width=100; label.height=25;
         label.mouseEnabled=false; label.selectable=false;
         cancel.addChild(label); cancel.x=435; cancel.y=310; cancel.buttonMode=true;
         cancel.addEventListener(MouseEvent.CLICK,onClose,false,0,true);
         status.addChild(cancel); addChild(status);
      }

      private function added(e:Event):void
      {
         stageRef = stage;
         if(stageRef) stageRef.addEventListener(Event.RESIZE,resized);
         center();
      }
      private function resized(e:Event):void { center(); }
      private function removed(e:Event):void { dispose(); }
      private function center():void
      {
         if(!stageRef) return;
         var w:Number = StageReferance.stageWidth > 0 ? StageReferance.stageWidth : stageRef.stageWidth;
         var h:Number = StageReferance.stageHeight > 0 ? StageReferance.stageHeight : stageRef.stageHeight;
         scaleX = scaleY = Math.max(0.01,Math.min(1,(w-12)/1000,(h-12)/600));
         x = Math.round((w-1000*scaleX)/2); y = Math.round((h-600*scaleY)/2);
      }
      private function onClose(e:Event):void { if(manager) manager.close(); }
      private function onPreviewAction(e:Event):void
      {
         e.stopPropagation();
         MessageTipManager.getInstance().show("Passe em modo visual. Operacao indisponivel ate integrar o servidor.");
      }
      private function failed(e:Event):void { fail(e.toString()); }
      private function timedOut(e:TimerEvent):void { fail("Tempo de carregamento excedido"); }
      private function fail(reason:String):void
      {
         trace("[BATTLEPASS][ERROR] " + url + " : " + reason);
         if(manager) manager.close();
         MessageTipManager.getInstance().show("Nao foi possivel abrir o Passe de Batalha. Confira o log.");
      }
      private function stopTimer():void
      {
         if(timeout) { timeout.stop(); timeout.removeEventListener(TimerEvent.TIMER_COMPLETE,timedOut); timeout=null; }
      }
      private function detachLoaderListeners():void
      {
         if(!loader) return;
         loader.contentLoaderInfo.removeEventListener(Event.COMPLETE,loaded);
         loader.contentLoaderInfo.removeEventListener(IOErrorEvent.IO_ERROR,failed);
         loader.contentLoaderInfo.removeEventListener(SecurityErrorEvent.SECURITY_ERROR,failed);
      }
      public function dispose():void
      {
         if(disposed) return;
         disposed=true;
         removeEventListener(Event.ADDED_TO_STAGE,added);
         removeEventListener(Event.REMOVED_FROM_STAGE,removed);
         if(stageRef) stageRef.removeEventListener(Event.RESIZE,resized);
         stageRef=null;
         stopTimer(); detachLoaderListeners();
         if(ui)
         {
            ui.removeEventListener("battlePassClose",onClose);
            ui.removeEventListener("battlePassElite",onPreviewAction);
            ui.removeEventListener("battlePassBuy",onPreviewAction);
            if(ui.parent==this) removeChild(ui);
         }
         ui=null; api=null;
         if(loader)
         {
            try { loader.close(); } catch(ignoreClose:Error) {}
            try { loader.unloadAndStop(true); } catch(ignoreUnload:Error) {}
            loader=null;
         }
         while(numChildren>0) removeChildAt(numChildren-1);
         status=null;
         if(parent) parent.removeChild(this);
         var owner:BattlePassManager=manager; manager=null;
         if(owner) owner.onSwfRemoved(this);
      }
   }
}
