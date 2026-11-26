package guildBoss {
 import com.pickgliss.ui.core.Disposeable;
 import flash.display.Sprite;
 import flash.events.Event;
 import flash.events.MouseEvent;
 import flash.text.TextField;
 import flash.text.TextFormat;
 public final class GuildBossFrame extends Sprite implements Disposeable {
  private var model:GuildBossModel;
  private var content:Sprite=new Sprite();
  private var buttons:Array=[];
  private var tab:String="boss";
  private var notice:String="Selecione uma opção para testar.";
  private var disposed:Boolean=false;
  public function GuildBossFrame(m:GuildBossModel) {
   model=m; addChild(content); addEventListener(Event.REMOVED_FROM_STAGE,onRemoved); render();
  }
  private function rect(x:Number,y:Number,w:Number,h:Number,c:uint,b:uint=0xB99151):void {
   content.graphics.lineStyle(1,b); content.graphics.beginFill(c); content.graphics.drawRoundRect(x,y,w,h,9,9); content.graphics.endFill();
  }
  private function text(s:String,x:Number,y:Number,w:Number,h:Number,size:int=14,color:uint=0xFFF0CA,bold:Boolean=false):TextField {
   var t:TextField=new TextField(); t.defaultTextFormat=new TextFormat("_sans",size,color,bold); t.x=x;t.y=y;t.width=w;t.height=h;t.multiline=true;t.wordWrap=true;t.selectable=false;t.mouseEnabled=false;t.text=s;content.addChild(t);return t;
  }
  private function button(s:String,x:Number,y:Number,w:Number,action:Function,active:Boolean=true):void {
   var b:Sprite=new Sprite(); b.x=x;b.y=y;b.graphics.lineStyle(1,0xD4A75C);b.graphics.beginFill(active?0x925325:0x4D453B);b.graphics.drawRoundRect(0,0,w,34,8,8);b.graphics.endFill();
   var t:TextField=new TextField();t.defaultTextFormat=new TextFormat("_sans",13,active?0xFFF3D6:0xB6AEA2,true,null,null,null,null,"center");t.width=w;t.height=30;t.y=6;t.text=s;t.selectable=false;t.mouseEnabled=false;b.addChild(t);b.mouseChildren=false;b.buttonMode=active;
   if(active) { var handler:Function=function(e:MouseEvent):void { e.stopPropagation();action(); }; b.addEventListener(MouseEvent.CLICK,handler); buttons.push({b:b,f:handler}); }
   content.addChild(b);
  }
  private function clear():void { for each(var o:Object in buttons) o.b.removeEventListener(MouseEvent.CLICK,o.f);buttons=[];while(content.numChildren>0) content.removeChildAt(0);content.graphics.clear(); }
  private function render():void {
   if(disposed)return;clear();
   rect(0,0,690,445,0x38251B,0xE6B765);rect(10,10,670,54,0x6E3F22);
   text("CHEFE DA GUILDA",24,19,420,30,23,0xFFD579,true);text("DEMONSTRAÇÃO LOCAL",460,22,180,25,12,0xFFE1A1,true);button("X",644,20,28,dispose);
   button("Chefe",20,77,150,function():void{tab="boss";render();});button("Ranking",182,77,150,function():void{tab="rank";render();});button("Recompensas",344,77,150,function():void{tab="reward";render();});button("Sala",506,77,164,function():void{tab="room";render();});
   rect(20,122,650,253,0x4D3424);
   if(tab=="boss") drawBoss(); else if(tab=="rank") drawRank(); else if(tab=="reward") drawReward(); else drawRoom();
   text(notice,24,385,640,36,13,0xFFD787);text("Teste local • sem combate real, sem itens e sem alterações no servidor.",24,420,640,21,11,0xD5C0A6);
  }
  private function drawBoss():void {
   rect(32,136,190,224,0x2A1B17);
   // Original vector illustration; no additional SWF or embedded assets required.
   content.graphics.lineStyle(2,0xE4B56A);content.graphics.beginFill(0x9F3827);content.graphics.moveTo(48,170);content.graphics.lineTo(88,185);content.graphics.lineTo(125,155);content.graphics.lineTo(165,185);content.graphics.lineTo(205,170);content.graphics.lineTo(188,244);content.graphics.lineTo(125,285);content.graphics.lineTo(63,244);content.graphics.lineTo(48,170);content.graphics.endFill();
   content.graphics.lineStyle(0,0xFFD46D);content.graphics.beginFill(0xFFD46D);content.graphics.drawCircle(98,211,8);content.graphics.drawCircle(153,211,8);content.graphics.endFill();
   text("Dragão da Guilda",44,307,170,35,16,0xFFD579,true);
   text("Nível do chefe: "+model.bossLevel,240,139,420,30,21,0xFFD579,true);text("Vida: "+model.hp+" / "+model.maxHP,240,178,410,25);
   rect(240,210,405,22,0x261B16);if(model.hp>0)rect(242,212,401*model.hp/model.maxHP,18,0xB84636,0xB84636);
   text("Tentativas restantes: "+model.attempts+" / 3",240,246,400,25);text("Dano acumulado: "+model.damage,240,274,400,25);
   button("Simular ataque",240,317,185,attack,model.attempts>0 && model.hp>0);button("Próximo chefe",437,317,208,nextBoss,model.hp==0 && model.claimed);
  }
  private function attack():void { var hit:Number=model.demoAttack();notice="Ataque de teste: "+hit+" de dano.";if(model.hp==0)notice+=" Chefe derrotado!";render(); }
  private function nextBoss():void { if(model.nextBoss())notice="Chefe evoluído. Tentativas não foram renovadas.";render(); }
  private function drawRank():void {
   text("Ranking individual — dados locais",37,140,600,30,20,0xFFD579,true);text("Posição       Jogador                         Dano",37,188,600,28,15,0xE8C58B,true);
   text("1                 "+model.playerName+"                    "+model.damage,37,226,600,40,16);text("Ranking entre guildas: indisponível sem servidor. Nenhum outro jogador é simulado.",37,292,605,55,14,0xD5C0A6);
  }
  private function drawReward():void {
   text("Recompensas do evento",37,140,600,30,21,0xFFD579,true);text("Participação: "+(model.damage>0?"concluída":"pendente")+"\nDerrota do chefe: "+(model.hp==0?"concluída":"pendente")+"\nClassificação: calculada apenas no servidor real.",37,184,600,100,16);
   button(model.claimed?"Resgate simulado":"Simular resgate",37,317,230,function():void{model.claimed=true;notice="Resgate simulado. Nenhum item ou moeda foi entregue.";render();},model.hp==0 && !model.claimed);
  }
  private function drawRoom():void {
   text("Preparação da sala",37,140,600,30,21,0xFFD579,true);text("Jogador: "+model.playerName+"\nCapacidade escolhida: "+model.roomSize+"\nConvites e criação de sala real dependem do servidor.",37,182,600,100,16);
   button("Individual",37,289,170,function():void{model.roomSize=1;notice="Modo individual selecionado.";render();});button("Até 4 jogadores",219,289,180,function():void{model.roomSize=4;notice="Modo coletivo selecionado (prévia).";render();});button("Testar ataque",411,289,230,function():void{tab="boss";render();});
  }
  private function onRemoved(e:Event):void { if(e.target==this && !disposed) dispose(); }
  public function dispose():void { if(disposed)return;disposed=true;removeEventListener(Event.REMOVED_FROM_STAGE,onRemoved);clear();if(parent)parent.removeChild(this); }
 }
}
