package ddt.events
{
   import flash.events.Event;

   /**
    * Evento de estado da Habilidade de Guilda (tier) recebido do servidor.
    * Campos conforme parse em SocketManager.createConsortiaEvent (GUILD_TIER).
    */
   public class GuildTierEvent extends Event
   {
      public static const GUILD_TIER:String = "guildTier";

      public var tier:int;
      public var action:int;
      public var date:Date;
      public var active:Boolean;
      public var guildLevel:int;
      public var contribution:Number;

      public function GuildTierEvent(tier:int, date:Date, active:Boolean, guildLevel:int, contribution:Number, action:int = -1)
      {
         super(GUILD_TIER, false, false);
         this.tier = tier;
         this.action = action;
         this.date = date;
         this.active = active;
         this.guildLevel = guildLevel;
         this.contribution = contribution;
      }

      override public function clone():Event
      {
         return new GuildTierEvent(tier, date, active, guildLevel, contribution, action);
      }
   }
}
