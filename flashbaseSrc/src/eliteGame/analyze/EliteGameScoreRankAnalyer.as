package eliteGame.analyze
{
   import com.pickgliss.loader.DataAnalyzer;
   import eliteGame.info.EliteGameAllScoreRankInfo;
   import eliteGame.info.EliteGameScroeRankInfo;

   public class EliteGameScoreRankAnalyer extends DataAnalyzer
   {
      public var scoreRankInfo:EliteGameAllScoreRankInfo;
      public var success:Boolean = false;

      public function EliteGameScoreRankAnalyer(callback:Function)
      {
         super(callback);
      }

      override public function analyze(data:*) : void
      {
         this.success = false;
         this.scoreRankInfo = new EliteGameAllScoreRankInfo();
         try
         {
            var xml:XML = new XML(data);
            var result:String = String(xml.@value).toLowerCase();
            if(result != "true" && result != "1")
               throw new Error(String(xml.@message) != "" ? String(xml.@message) : "Resposta de ranking sem confirmação de sucesso.");
            this.scoreRankInfo.lassUpdateTime = String(xml.@lastUpdateTime);
            var sets:XMLList = xml.ItemSet;
            var recognized:int = 0;
            for each(var setNode:XML in sets)
            {
               var category:int = int(setNode.@value) - 1;
               if(category < 0 || category > 4) continue;
               recognized++;
               var list:Vector.<EliteGameScroeRankInfo> = this.scoreRankInfo.listForCategory(category);
               for each(var node:XML in setNode.Item)
               {
                  var rank:Number = Number(node.@PlayerRank);
                  var score:Number = Number(node.@PlayerScore);
                  if(node.@PlayerRank.length() == 0 || node.@PlayerScore.length() == 0 || !isFinite(rank) || rank <= 0 || rank > int.MAX_VALUE || rank != int(rank) || !isFinite(score) || score != int(score)) continue;
                  var row:EliteGameScroeRankInfo = new EliteGameScroeRankInfo();
                  row.nickName = String(node.@PlayerName);
                  row.rank = int(rank);
                  row.scroe = int(score);
                  list.push(row);
               }
               list.sort(this.compare);
            }
            if(sets.length() > 0 && recognized == 0) throw new Error("Nenhuma categoria reconhecida no XML de ranking.");
            this.success = true;
         }
         catch(error:Error)
         {
            message = error.message;
            onAnalyzeError();
         }
         // Mantém o contrato de conclusão do analyzer original, inclusive em caso de erro.
         onAnalyzeComplete();
      }

      private function compare(a:EliteGameScroeRankInfo,b:EliteGameScroeRankInfo) : Number
      {
         return a.rank < b.rank ? -1 : a.rank > b.rank ? 1 : 0;
      }
   }
}
