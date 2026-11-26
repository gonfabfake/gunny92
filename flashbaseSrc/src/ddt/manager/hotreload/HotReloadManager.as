package ddt.manager.hotreload
{
   import flash.display.BitmapData;
   import flash.display.Loader;
   import flash.events.*;
   import flash.net.*;
   import flash.system.ApplicationDomain;
   import flash.system.LoaderContext;
   import flash.utils.Dictionary;
   import flash.utils.Timer;
   import flash.geom.Matrix;
   import flash.geom.Point;
   import com.pickgliss.ui.ComponentSetting;

   public final class HotReloadManager extends EventDispatcher
   {
      public static const UPDATED:String = "streetankResourceUpdated";
      public static const instance:HotReloadManager = new HotReloadManager();
      private static const ALLOWED:Object = {
         hall: ["assets.hallIcon.DDPlayIcon", "assets.hallIcon.DDTMatch", "assets.hallIcon.GizliYerIcon", "assets.hallIcon.IlkyuklemeIcon", "assets.hallIcon.MemoryGameIcon", "assets.hallIcon.accumulativeLoginIcon", "assets.hallIcon.angelInvestmentIcon", "assets.hallIcon.bankIcon", "assets.hallIcon.battleIcon", "assets.hallIcon.battlePassIcon", "assets.hallIcon.boguAdventureIcon", "assets.hallIcon.bombTurnTable.icon", "assets.hallIcon.braveDoor.icon", "assets.hallIcon.buriedIcon", "assets.hallIcon.campIcon", "assets.hallIcon.catchInsect", "assets.hallIcon.chickActivationIcon", "assets.hallIcon.christmasIcon", "assets.hallIcon.cityBattle", "assets.hallIcon.cloudbuylotteryIcon", "assets.hallIcon.conRechargeIcon", "assets.hallIcon.condiscountIcon", "assets.hallIcon.consortiaBattleEntryIcon", "assets.hallIcon.ddQiYuanIcon", "assets.hallIcon.ddtKingWayIcon", "assets.hallIcon.defendDDTIslandIcon", "assets.hallIcon.diceIcon", "assets.hallIcon.entertainmentIcon", "assets.hallIcon.escortEntryIcon", "assets.hallIcon.fightFootballTimeIcon", "assets.hallIcon.fishingIcon", "assets.hallIcon.flowerGivingIcon", "assets.hallIcon.godCard", "assets.hallIcon.godOfWealthIcon", "assets.hallIcon.godsRoadsIcon", "assets.hallIcon.goldmineIcon", "assets.hallIcon.groupPurchaseIcon", "assets.hallIcon.growthPachageIcon", "assets.hallIcon.guildmemberweekIcon", "assets.hallIcon.halloweenIcon", "assets.hallIcon.happyRecharge", "assets.hallIcon.horseRace", "assets.hallIcon.hotNumBg", "assets.hallIcon.hotSpring", "assets.hallIcon.indianaIcon", "assets.hallIcon.kingDivisionIcon", "assets.hallIcon.lanternriddlesIcon", "assets.hallIcon.leagueIcon", "assets.hallIcon.lightRoadIcon", "assets.hallIcon.limitActivityIcon", "assets.hallIcon.littleGameNoteIcon", "assets.hallIcon.lotteryTicketIcon", "assets.hallIcon.luckStoneIcon", "assets.hallIcon.luckyStarIcon", "assets.hallIcon.magpiebridge", "assets.hallIcon.moneyTree", "assets.hallIcon.moneyTreeIcon", "assets.hallIcon.mysteriousRouletteIcon", "assets.hallIcon.newChickenBoxIcon", "assets.hallIcon.newYearRiceIcon", "assets.hallIcon.numIconBg", "assets.hallIcon.odullerIcon", "assets.hallIcon.oldPlayerComeBack", "assets.hallIcon.oldPlayerRegressIcon", "assets.hallIcon.panicBuyingIcon", "assets.hallIcon.petIsland", "assets.hallIcon.prayIndianaIcon", "assets.hallIcon.pyramidIcon", "assets.hallIcon.redEnvelope", "assets.hallIcon.renshenIcon", "assets.hallIcon.rescue", "assets.hallIcon.ringStationIcon", "assets.hallIcon.rouletteGunIcon", "assets.hallIcon.saleShopIcon", "assets.hallIcon.sevenDayTargetIcon", "assets.hallIcon.sevenDoubleEntryIcon", "assets.hallIcon.sevendayIcon", "assets.hallIcon.signActivity", "assets.hallIcon.superWinnerEntryIcon", "assets.hallIcon.survivalIcon", "assets.hallIcon.syahIcon", "assets.hallIcon.transnationalIcon", "assets.hallIcon.treasureHuntingIcon", "assets.hallIcon.treasureLostIcon", "assets.hallIcon.treasurePuzzleIcon", "assets.hallIcon.witchBlessingIcon", "assets.hallIcon.worldBossEntrance_1", "assets.hallIcon.worldBossEntrance_2", "assets.hallIcon.worldBossEntrance_4", "assets.hallIcon.worshipTheMoon", "assets.hallIcon.zodiacIcon"],
         guild: ["asset.building.bank", "asset.building.bg", "asset.building.cfguilda", "asset.building.chairmanChanel", "asset.building.exit", "asset.building.light1", "asset.building.light2", "asset.building.manager", "asset.building.shop", "asset.building.skill", "asset.building.store", "asset.building.takeIn", "asset.building.tax"]
      };
      private var timer:Timer = new Timer(5000);
      private var timeout:Timer = new Timer(20000,1);
      private var base:String;
      private var request:URLLoader;
      private var loader:Loader;
      private var domain:ApplicationDomain;
      private var queue:Array = [];
      private var active:Object;
      private var versions:Object = {};
      private var templates:Object = {};
      private var tracked:Dictionary = new Dictionary(true);
      private var running:Boolean = false;
      private var busy:Boolean = false;
      public var lastModule:String = "";
      public var lastStatus:String = "";

      public function HotReloadManager()
      {
         timer.addEventListener(TimerEvent.TIMER,poll);
         timeout.addEventListener(TimerEvent.TIMER_COMPLETE,onTimeout);
      }
      public function start():void
      {
         if(running) return;
         base = ComponentSetting.FLASHSITE;
         if(!base) return;
         if(base.charAt(base.length-1) != "/") base += "/";
         running = true;
         timer.start();
         poll(null);
      }
      public function stop():void
      {
         running = false; timer.stop(); queue = []; cleanup(); busy = false;
      }
      public function hasBitmap(name:String):Boolean { return templates[name] is BitmapData; }
      public function createBitmap(name:String):BitmapData
      {
         if(!hasBitmap(name)) return null;
         var result:BitmapData = BitmapData(templates[name]).clone();
         track(name,result); return result;
      }
      public function track(name:String,value:*):void
      {
         if(value is BitmapData && (name.indexOf("assets.hallIcon.")==0 || name.indexOf("asset.building.")==0))
            tracked[value] = name;
      }
      private function poll(e:TimerEvent):void
      {
         if(!running || busy) return;
         busy = true;
         request = new URLLoader();
         request.addEventListener(Event.COMPLETE,onManifest);
         request.addEventListener(IOErrorEvent.IO_ERROR,onError);
         request.addEventListener(SecurityErrorEvent.SECURITY_ERROR,onError);
         try { arm(); request.load(new URLRequest(base+"hotreload/resource-version.json?t="+new Date().time)); }
         catch(err:Error) { fail(err.message); }
      }
      private function onManifest(e:Event):void
      {
         try
         {
            var data:Object = JSON.parse(request.data as String);
            if(data.enabled !== true) { cleanup(); busy=false; return; }
            queue=[];
            for each(var item:Object in data.resources)
            {
               if(!ALLOWED.hasOwnProperty(item.id)) continue;
               var version:String = String(item.version);
               if(!/^[a-f0-9]{64}$/.test(version)) continue;
               if(versions[item.id] == version) continue;
               queue.push({id:String(item.id),version:version});
            }
            cleanup(); next();
         }
         catch(err:Error) { fail(err.message); }
      }
      private function next():void
      {
         if(!running || queue.length==0) { busy=false; return; }
         active=queue.shift();
         // No parent client domain: prevent returning the already loaded old definition.
         domain=new ApplicationDomain(null);
         loader=new Loader();
         loader.contentLoaderInfo.addEventListener(Event.COMPLETE,onSwf);
         loader.contentLoaderInfo.addEventListener(IOErrorEvent.IO_ERROR,onError);
         loader.contentLoaderInfo.addEventListener(SecurityErrorEvent.SECURITY_ERROR,onError);
         try
         {
            arm(); loader.load(new URLRequest(base+"hotreload/"+active.id+"-"+active.version+".swf"),new LoaderContext(false,domain));
         }
         catch(err:Error) { fail(err.message); }
      }
      private function onSwf(e:Event):void
      {
         var staged:Object={};
         try
         {
            var actual:ApplicationDomain=loader.contentLoaderInfo.applicationDomain;
            var names:Array=ALLOWED[active.id] as Array;
            for each(var name:String in names)
            {
               var required:Boolean = (name=="assets.hallIcon.battlePassIcon" || name=="asset.building.cfguilda");
               var asset:BitmapData=null;
               try
               {
                  if(!actual.hasDefinition(name)) throw new Error("Simbolo ausente: "+name);
                  var cls:Class=actual.getDefinition(name) as Class;
                  try { asset=new cls() as BitmapData; } catch(first:Error) {}
                  if(!OfficialIconAssets.valid(asset))
                  {
                     if(asset) asset.dispose();
                     asset=new cls(0,0) as BitmapData;
                  }
                  if(!OfficialIconAssets.valid(asset) || asset.width>4096 || asset.height>4096) throw new Error("Bitmap invalido: "+name);
                  staged[name]=asset.clone();
               }
               catch(symbolError:Error)
               {
                  if(required) throw symbolError;
                  trace("[HOTRELOAD] Opcional ignorado: "+name+" "+symbolError.message);
               }
               finally { if(asset) { try { asset.dispose(); } catch(disposeError:Error) {} } }

            }
         }
         catch(err:Error)
         {
            for each(var abandoned:BitmapData in staged) abandoned.dispose();
            fail(err.message); return;
         }
         // Commit only after the entire allowlist has passed validation.
         for(var key:String in staged)
         {
            if(templates[key] is BitmapData) BitmapData(templates[key]).dispose();
            templates[key]=staged[key];
         }
         versions[active.id]=active.version;
         lastModule=active.id;
         // Existing bitmaps keep dimensions, references and layout. Disposed objects are ignored.
         for(var object:* in tracked)
         {
            var symbol:String=tracked[object];
            if(!staged.hasOwnProperty(symbol)) continue;
            try
            {
               var dst:BitmapData=object as BitmapData;
               var fresh:BitmapData=staged[symbol] as BitmapData;
               dst.fillRect(dst.rect,0);
               if(dst.width==fresh.width && dst.height==fresh.height)
                  dst.copyPixels(fresh,fresh.rect,new Point());
               else dst.draw(fresh,new Matrix(dst.width/fresh.width,0,0,dst.height/fresh.height),null,null,null,true);
            }
            catch(ignored:Error) { delete tracked[object]; }
         }
         lastStatus="[HOTRELOAD] Atualizado: "+lastModule+" "+active.version;
         trace(lastStatus);
         cleanup();
         try { dispatchEvent(new Event(UPDATED)); } catch(uiError:Error) { trace("[HOTRELOAD] UI: "+uiError.message); }
         next();
      }
      private function arm():void { timeout.reset(); timeout.start(); }
      private function onTimeout(e:TimerEvent):void { fail("Tempo limite excedido"); }
      private function onError(e:ErrorEvent):void { fail(e.text); }
      private function fail(message:String):void
      {
         lastStatus="[HOTRELOAD] Falha; versao anterior mantida: "+message;
         trace(lastStatus); cleanup(); queue=[]; busy=false;
      }
      private function cleanup():void
      {
         timeout.reset();
         if(request)
         {
            request.removeEventListener(Event.COMPLETE,onManifest);
            request.removeEventListener(IOErrorEvent.IO_ERROR,onError);
            request.removeEventListener(SecurityErrorEvent.SECURITY_ERROR,onError);
            try { request.close(); } catch(a:Error) {}
            request=null;
         }
         if(loader)
         {
            loader.contentLoaderInfo.removeEventListener(Event.COMPLETE,onSwf);
            loader.contentLoaderInfo.removeEventListener(IOErrorEvent.IO_ERROR,onError);
            loader.contentLoaderInfo.removeEventListener(SecurityErrorEvent.SECURITY_ERROR,onError);
            try { loader.close(); } catch(b:Error) {}
            try { loader.unloadAndStop(true); } catch(c:Error) { try { loader.unload(); } catch(d:Error) {} }
            loader=null; domain=null;
         }
      }
   }
}
