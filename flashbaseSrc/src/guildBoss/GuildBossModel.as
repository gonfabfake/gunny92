package guildBoss {
 public final class GuildBossModel {
  public var guildID:int;
  public var playerName:String;
  public var bossLevel:int=1;
  public var maxHP:Number=1000000;
  public var hp:Number=1000000;
  public var attempts:int=3;
  public var damage:Number=0;
  public var defeated:int=0;
  public var claimed:Boolean=false;
  public var roomSize:int=1;
  public var guildRank:Array=[];
  public function GuildBossModel(id:int, name:String) { guildID=id; playerName=name; }
  public function demoAttack():Number {
   if(attempts<=0 || hp<=0) return 0;
   attempts--;
   var hit:Number=Math.min(hp, 350000);
   hp-=hit; damage+=hit;
   if(hp==0) defeated++;
   return hit;
  }
  public function nextBoss():Boolean {
   if(hp>0 || !claimed) return false;
   bossLevel++; maxHP=Math.round(maxHP*1.25); hp=maxHP; claimed=false; return true;
  }
 }
}
