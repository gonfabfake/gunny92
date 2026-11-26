package consortion.view.selfConsortia
{
   import flash.events.Event;

   /** Contrato público da UI para ativação/renovação; o servidor continua sendo autoridade. */
   public class GuildSkillEvent extends Event
   {
      public static const ACTION:String = "guildSkillAction";
      public static const ACTIVATE:String = "activate";
      public static const RENEW:String = "renew";
      public static const DEACTIVATE:String = "deactivate";

      public var action:String;
      public var tier:int;

      public function GuildSkillEvent(action:String, tier:int)
      {
         super(ACTION, true, false);
         this.action = action;
         this.tier = tier;
      }

      override public function clone():Event
      {
         return new GuildSkillEvent(action, tier);
      }
   }
}
