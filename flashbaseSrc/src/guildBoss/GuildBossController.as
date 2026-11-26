package guildBoss {
 import com.pickgliss.ui.LayerManager;
 import ddt.manager.PlayerManager;
 import ddt.manager.MessageTipManager;
 import flash.utils.Dictionary;
 public final class GuildBossController {
  public static const DEMO:Boolean=true;
  private static var models:Dictionary=new Dictionary();
  private static var frame:GuildBossFrame;
  public static function open():void {
   var p:Object=PlayerManager.Instance.Self;
   if(!p || p.ConsortiaID<=0) { tip("Entre em uma guilda primeiro."); return; }
   if(p.Grade<20) { tip("Nível mínimo: 20."); return; }
   if(!DEMO) { tip("Servidor do Chefe da Guilda ainda não integrado."); return; }
   if(frame && frame.parent) return;
   var key:String=String(p.ID)+":"+String(p.ConsortiaID);
   var model:GuildBossModel=models[key] as GuildBossModel;
   if(!model) { model=new GuildBossModel(p.ConsortiaID,p.NickName); models[key]=model; }
   frame=new GuildBossFrame(model);
   LayerManager.Instance.addToLayer(frame,LayerManager.GAME_DYNAMIC_LAYER,true,LayerManager.BLCAK_BLOCKGOUND);
   trace("[GUILDBOSS] Interface DEMO aberta. Guilda="+p.ConsortiaID);
  }
  public static function tip(s:String):void { MessageTipManager.getInstance().show(s); }
 }
}
