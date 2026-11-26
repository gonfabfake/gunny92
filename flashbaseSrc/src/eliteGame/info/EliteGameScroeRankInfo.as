package eliteGame.info
{
   public class EliteGameScroeRankInfo
   {
       
      
      public var rank:int;
      
      public var nickName:String;
      
      public var scroe:int;

      public function get score() : int { return this.scroe; }
      public function set score(value:int) : void { this.scroe = value; }
      
      public function EliteGameScroeRankInfo()
      {
         super();
      }
   }
}
