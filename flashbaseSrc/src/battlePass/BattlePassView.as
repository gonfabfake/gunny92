package battlePass
{
   import com.pickgliss.toplevel.StageReferance;
   import com.pickgliss.ui.core.Disposeable;
   import flash.display.Sprite;
   import flash.display.Stage;
   import flash.events.Event;
   import flash.events.MouseEvent;
   import flash.text.TextField;
   import flash.text.TextFormat;
   import flash.text.TextFormatAlign;

   public final class BattlePassView extends Sprite implements Disposeable
   {
      private static const W:int=760;
      private static const H:int=540;
      private var manager:BattlePassManager;
      private var tab:int=0;
      private var page:int=0;
      private var shopTab:int=0;
      private var missionPage:int=0;
      private var stageRef:Stage;
      private var actions:Array=[];
      private var disposed:Boolean=false;
      private var confirmation:String="";
      private var confirmAction:Function;
      public function BattlePassView(m:BattlePassManager)
      {
         manager=m;
         addEventListener(Event.ADDED_TO_STAGE,added);
         addEventListener(Event.REMOVED_FROM_STAGE,removed);
         render();
      }
      private function added(e:Event):void { stageRef=stage; stageRef.addEventListener(Event.RESIZE,resize); center(); }
      private function removed(e:Event):void { dispose(); }
      private function resize(e:Event):void { center(); }
      public function center():void {
         if(!stage) return;
         var sw:Number=StageReferance.stageWidth > 0 ? StageReferance.stageWidth : stage.stageWidth;
         var sh:Number=StageReferance.stageHeight > 0 ? StageReferance.stageHeight : stage.stageHeight;
         scaleX=scaleY=Math.min(1,Math.max(.1,(sw-12)/W),Math.max(.1,(sh-12)/H));
         x=Math.round((sw-W*scaleX)/2); y=Math.round((sh-H*scaleY)/2);
      }
      private function rect(x:Number,y:Number,w:Number,h:Number,fill:uint,line:uint=0x43546A):void {
         graphics.lineStyle(1,line); graphics.beginFill(fill); graphics.drawRoundRect(x,y,w,h,8); graphics.endFill();
      }
      private function text(value:String,x:Number,y:Number,w:Number,h:Number,size:int=13,color:uint=0xE6EDF6,bold:Boolean=false,align:String="left"):TextField {
         var t:TextField=new TextField();
         t.defaultTextFormat=new TextFormat("_sans",size,color,bold,null,null,null,null,align);
         t.x=x; t.y=y; t.width=w; t.height=h; t.selectable=false; t.mouseEnabled=false;
         t.wordWrap=true; t.multiline=true; t.text=value; addChild(t); return t;
      }
      private function button(label:String,x:Number,y:Number,w:Number,h:Number,fn:Function,enabled:Boolean=true,fill:uint=0x344D69):void {
         var b:Sprite=new Sprite(); b.x=x; b.y=y;
         b.graphics.lineStyle(1,enabled?0x8A9AB0:0x3C4754); b.graphics.beginFill(enabled?fill:0x303844); b.graphics.drawRoundRect(0,0,w,h,8); b.graphics.endFill();
         var t:TextField=new TextField(); t.defaultTextFormat=new TextFormat("_sans",12,enabled?0xFFFFFF:0x9BA6B2,true,null,null,null,null,TextFormatAlign.CENTER);
         t.width=w-4; t.height=h-2; t.x=2; t.y=2; t.multiline=true; t.wordWrap=true; t.selectable=false; t.mouseEnabled=false; t.text=label; b.addChild(t);
         b.mouseChildren=false; b.mouseEnabled=enabled; b.buttonMode=enabled;
         if(enabled) { b.addEventListener(MouseEvent.CLICK,fn); actions.push({button:b,fn:fn}); }
         addChild(b);
      }
      private function clear():void {
         for each(var a:Object in actions) a.button.removeEventListener(MouseEvent.CLICK,a.fn);
         actions=[]; while(numChildren>0) removeChildAt(numChildren-1); graphics.clear();
      }
      private function selectTab(n:int):Function { return function(e:MouseEvent):void { tab=n; confirmation=""; render(); }; }
      private function changePage(n:int):Function { return function(e:MouseEvent):void { if(n<0||n>=20) return; page=n; confirmation=""; if(BattlePassConfig.OPCODE>0) manager.request(BattlePassManager.SNAPSHOT,0,0,page); else render(); }; }
      private function changeShop(n:int):Function { return function(e:MouseEvent):void { shopTab=n; confirmation=""; render(); }; }
      private function changeMission(n:int):Function { return function(e:MouseEvent):void { missionPage=n; render(); }; }
      private function act(action:int,a:int,b:int):Function { return function(e:MouseEvent):void { manager.request(action,a,b,page); }; }
      private function confirm(label:String,action:int,a:int,b:int):Function { return function(e:MouseEvent):void { confirmation=label; confirmAction=act(action,a,b); render(); }; }
      private function yes(e:MouseEvent):void { var f:Function=confirmAction; confirmation=""; confirmAction=null; if(f!=null) f(e); render(); }
      private function no(e:MouseEvent):void { confirmation=""; confirmAction=null; render(); }
      private function close(e:MouseEvent):void { manager.close(); }
      public function render():void {
         if(disposed) return;
         clear(); var s:Object=manager.state;
         rect(0,0,W,H,0x172537,0xC6A057);
         text("PASSE DE BATALHA",16,8,420,32,24,0xF5D486,true);
         text(s?String(s.title)+" | Fim: "+String(s.ends):"Temporada de 30 dias • prévia sem servidor",18,43,600,22,13);
         button("X",712,10,34,26,close);
         var progress:Number=s && s.nextXp>0?Math.min(1,s.xp/s.nextXp):0;
         if(s && s.level==100) progress=1;
         text(s?"Nível "+s.level+" / 100    EXP: "+s.xp+" / "+s.nextXp:"Nível — / 100    EXP —",18,66,465,22,14,0xFFFFFF,true);
         rect(18,91,466,10,0x314157); if(progress>0) rect(18,91,466*progress,10,0xDDB35D,0xDDB35D);
         button("Atualizar",494,69,100,30,act(BattlePassManager.SNAPSHOT,0,0),BattlePassConfig.OPCODE>0&&!manager.busy);
         var canBuy:Boolean=Boolean(s&&manager.live&&!manager.busy&&!s.elite&&s.canActivate);
         var buyLabel:String=s&&s.elite?"ELITE ATIVO":"ATIVAR ELITE";
         button(buyLabel,604,69,142,30,confirm(s?"Ativar Elite por "+s.elitePrice+" "+s.eliteCurrency+"?":"",BattlePassManager.ACTIVATE,0,0),canBuy,0x9C7737);
         var labels:Array=["RECOMPENSAS","MISSÕES","LOJA DA TEMPORADA"];
         for(var i:int=0;i<3;i++) button(labels[i],18+i*242,112,236,30,selectTab(i),true,i==tab?0x99743B:0x344D69);
         if(tab==0) rewards(s); else if(tab==1) missions(s); else shop(s);
         text(manager.status,18,505,724,28,12,0xF6D28A);
         if(confirmation!="") {
            rect(140,188,480,150,0x202D40,0xE5B65D);
            text(confirmation,154,204,452,58,16,0xFFFFFF,true,TextFormatAlign.CENTER);
            button("CONFIRMAR",170,286,204,32,yes,!manager.busy,0x98743B);
            button("CANCELAR",386,286,204,32,no);
            // modal local: bloqueia botões inferiores sem alterar o Hall
            var count:int=actions.length; var modalButtons:int=manager.busy?1:2; for(i=0;i<count-modalButtons;i++) actions[i].button.mouseEnabled=false;
         }
      }
      private function rewards(s:Object):void {
         var by:Object={}; var o:Object;
         if(s && int(s.page)==page) for each(o in s.rewards) by[o.level+":"+o.track]=o;
         var start:int=page*5+1;
         for(var col:int=0;col<5;col++) text("NÍVEL "+(start+col),130+col*122,149,116,20,12,0xF5D486,true,TextFormatAlign.CENTER);
         for(var row:int=0;row<7;row++) {
            var yy:int=173+row*42;
            rect(18,yy,108,38,row<2?0x265C4C:0x654E2A);
            text(row<2?"GRÁTIS "+(row+1):"ELITE "+(row-1),22,yy+9,100,22,12,0xFFFFFF,true,TextFormatAlign.CENTER);
            for(col=0;col<5;col++) {
               var lv:int=start+col; o=by[lv+":"+row];
               var label:String=o?(o.claimed?"RESGATADO":String(o.name).substr(0,32)):(s?"—":"Vazio");
               var allowed:Boolean=Boolean(o&&o.claimable&&!o.claimed&&manager.live&&!manager.busy&&s.level>=lv&&(row<2||s.elite));
               button(label,130+col*122,yy,116,38,act(BattlePassManager.CLAIM,lv,row),allowed,row<2?0x26785B:0x96733A);
            }
         }
         button("< Anterior",18,470,115,28,changePage(page-1),page>0&&!manager.busy);
         text("Níveis "+start+"–"+(start+4)+"   |   Página "+(page+1)+" / 20",145,473,470,22,13,0xFFFFFF,true,TextFormatAlign.CENTER);
         button("Próxima >",630,470,116,28,changePage(page+1),page<19&&!manager.busy);
      }
      private function missions(s:Object):void {
         var list:Array=s?s.missions:[];
         var maxPage:int=Math.max(0,Math.ceil(list.length/6)-1);
         missionPage=Math.min(missionPage,maxPage);
         if(!list.length) text("Nenhuma missão carregada. O servidor define objetivos e concede EXP.",25,163,700,50,15);
         for(var i:int=0;i<6&&missionPage*6+i<list.length;i++) {
            var m:Object=list[missionPage*6+i]; var yy:int=152+i*51;
            rect(18,yy,728,47,0x263A50);
            text(String(m.name),26,yy+3,370,21,13,0xFFFFFF,true);
            text(m.progress+" / "+m.target+"  •  "+m.xp+" EXP",26,yy+24,400,20,12);
            button(m.claimed?"CONCLUÍDA":"RESGATAR",602,yy+8,134,30,act(BattlePassManager.MISSION,int(m.id),0),manager.live&&!manager.busy&&m.claimable&&!m.claimed);
         }
         button("< Anterior",18,470,115,28,changeMission(missionPage-1),missionPage>0);
         text("Página "+(missionPage+1)+" / "+(maxPage+1),145,473,470,22,13,0xFFFFFF,true,TextFormatAlign.CENTER);
         button("Próxima >",630,470,116,28,changeMission(missionPage+1),missionPage<maxPage);
      }
      private function shop(s:Object):void {
         var categories:Array=["Estrelas","Coroas","Cupons","Especiais"];
         var items:Object={}; var item:Object;
         if(s) for each(item in s.shop) if(int(item.tab)==shopTab) items[item.slot]=item;
         for(var i:int=0;i<4;i++) button(categories[i],18+i*182,152,176,28,changeShop(i),true,i==shopTab?0x96733A:0x344D69);
         for(i=0;i<6;i++) {
            var xx:int=18+(i%3)*243; var yy:int=190+int(i/3)*140;
            item=items[i]; rect(xx,yy,232,130,0x263A50);
            text(item?String(item.name):"Espaço vazio",xx+8,yy+9,216,45,15,0xFFFFFF,true,TextFormatAlign.CENTER);
            text(item?item.cost+" "+item.currency:"—",xx+8,yy+60,216,26,13,0xF5D486,true,TextFormatAlign.CENTER);
            button("COMPRAR",xx+40,yy+91,152,30,confirm(item?"Comprar "+item.name+" por "+item.cost+" "+item.currency+"?":"",BattlePassManager.BUY,item?int(item.id):0,0),Boolean(item&&item.available&&manager.live&&!manager.busy));
         }
      }
      public function dispose():void {
         if(disposed) return; disposed=true;
         removeEventListener(Event.ADDED_TO_STAGE,added); removeEventListener(Event.REMOVED_FROM_STAGE,removed);
         if(stageRef) stageRef.removeEventListener(Event.RESIZE,resize); stageRef=null;
         clear(); confirmation=""; confirmAction=null;
         if(parent) parent.removeChild(this);
         manager.onRemoved(this); manager=null;
      }
   }
}
