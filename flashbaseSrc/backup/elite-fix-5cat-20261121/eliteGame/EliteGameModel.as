package eliteGame
{
   import eliteGame.info.EliteGameAllScoreRankInfo;
   import eliteGame.info.EliteGameTopSixteenInfo;
   import flash.events.EventDispatcher;
   import road7th.data.DictionaryData;
   
   public class EliteGameModel extends EventDispatcher
   {
       
      
      public var selfRank:int;
      
      public var selfScore:int;
      
      private var _scoreRankInfo:EliteGameAllScoreRankInfo;
      
       public var topSixteen20_40:Vector.<EliteGameTopSixteenInfo>;
      
       public var paarungRound20_40:DictionaryData;
      
       public var topSixteen41_100:Vector.<EliteGameTopSixteenInfo>;
      
       public var paarungRound41_100:DictionaryData;

       public function get topSixteen30_40() : Vector.<EliteGameTopSixteenInfo> { return this.topSixteen20_40; }
       public function set topSixteen30_40(param1:Vector.<EliteGameTopSixteenInfo>) : void { this.topSixteen20_40 = param1; }
       public function get paarungRound30_40() : DictionaryData { return this.paarungRound20_40; }
       public function set paarungRound30_40(param1:DictionaryData) : void { this.paarungRound20_40 = param1; }
       public function get topSixteen41_50() : Vector.<EliteGameTopSixteenInfo> { return this.topSixteen41_100; }
       public function set topSixteen41_50(param1:Vector.<EliteGameTopSixteenInfo>) : void { this.topSixteen41_100 = param1; }
       public function get paarungRound41_50() : DictionaryData { return this.paarungRound41_100; }
       public function set paarungRound41_50(param1:DictionaryData) : void { this.paarungRound41_100 = param1; }
      
      public function EliteGameModel()
      {
         super();
      }
      
      public function get scoreRankInfo() : EliteGameAllScoreRankInfo
      {
         return this._scoreRankInfo;
      }
      
      public function set scoreRankInfo(param1:EliteGameAllScoreRankInfo) : void
      {
         this._scoreRankInfo = param1;
         dispatchEvent(new EliteGameEvent(EliteGameEvent.SCORERANK_DATAREADY));
      }
   }
}
