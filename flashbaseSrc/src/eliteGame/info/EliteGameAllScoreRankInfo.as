package eliteGame.info
{
   public class EliteGameAllScoreRankInfo
   {
      public var lassUpdateTime:String;

      public var rank20_30:Vector.<eliteGame.info.EliteGameScroeRankInfo>;
      public var rank31_40:Vector.<eliteGame.info.EliteGameScroeRankInfo>;
      public var rank41_50:Vector.<eliteGame.info.EliteGameScroeRankInfo>;
      public var rank51_60:Vector.<eliteGame.info.EliteGameScroeRankInfo>;
      public var rank61_70:Vector.<eliteGame.info.EliteGameScroeRankInfo>;

      public function listForCategory(category:int) : Vector.<EliteGameScroeRankInfo>
      {
         switch(category)
         {
            case 0: return this.rank20_30;
            case 1: return this.rank31_40;
            case 2: return this.rank41_50;
            case 3: return this.rank51_60;
            case 4: return this.rank61_70;
         }
         return new Vector.<EliteGameScroeRankInfo>();
      }

      public function EliteGameAllScoreRankInfo()
      {
         super();
         this.rank20_30 = new Vector.<EliteGameScroeRankInfo>();
         this.rank31_40 = new Vector.<EliteGameScroeRankInfo>();
         this.rank41_50 = new Vector.<EliteGameScroeRankInfo>();
         this.rank51_60 = new Vector.<EliteGameScroeRankInfo>();
         this.rank61_70 = new Vector.<EliteGameScroeRankInfo>();
      }
   }
}
