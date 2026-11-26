package consortion.data
{
   /** Regras deterministicas. Custos ficam desativados ate a fonte oficial. */
   public class GuildSkillConfig
   {
      public static const MIN_TIER:int = 1;
      public static const MAX_TIER:int = 9;
      public static const DURATION_DAYS:int = 7;
      public static const COSTS_CONFIGURED:Boolean = false;

      public static function clampTier(tier:int, guildLevel:int):int
      {
         return Math.max(MIN_TIER, Math.min(tier, Math.min(MAX_TIER, Math.max(MIN_TIER, guildLevel))));
      }
      public static function hpPercent(tier:int):int { return clampTier(tier, MAX_TIER); }
      public static function attributePercent(tier:int):int { return Math.min(clampTier(tier, MAX_TIER) * 3, 12); }
      public static function isTierAvailable(tier:int, guildLevel:int):Boolean
      {
         return tier >= MIN_TIER && tier <= MAX_TIER && tier <= guildLevel;
      }
   }
}
