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
      public var selfRankLoaded:Boolean = false;
      public var rankLoadState:String = "idle";
      public var rankLoadError:String = "";

      public function setSelfRank(rank:int,score:int) : void
      {
         this.selfRank = rank;
         this.selfScore = score;
         this.selfRankLoaded = true;
         dispatchEvent(new EliteGameEvent(EliteGameEvent.SELF_RANK_SCORE_READY));
      }

      public function setRankLoadState(state:String,error:String) : void
      {
         this.rankLoadState = state;
         this.rankLoadError = error;
         dispatchEvent(new EliteGameEvent(EliteGameEvent.RANK_LOAD_STATE_CHANGE));
      }

      private var _scoreRankInfo:EliteGameAllScoreRankInfo;

      public var topSixteen20_30:Vector.<EliteGameTopSixteenInfo>;
      public var paarungRound20_30:DictionaryData;
      public var topSixteen31_40:Vector.<EliteGameTopSixteenInfo>;
      public var paarungRound31_40:DictionaryData;
      public var topSixteen41_50:Vector.<EliteGameTopSixteenInfo>;
      public var paarungRound41_50:DictionaryData;
      public var topSixteen51_60:Vector.<EliteGameTopSixteenInfo>;
      public var paarungRound51_60:DictionaryData;
      public var topSixteen61_70:Vector.<EliteGameTopSixteenInfo>;
      public var paarungRound61_70:DictionaryData;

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
         this.setRankLoadState("ready", "");
         dispatchEvent(new EliteGameEvent(EliteGameEvent.SCORERANK_DATAREADY));
      }
   }
}
