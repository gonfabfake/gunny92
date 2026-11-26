package eliteGame.info
{
   public class EliteGameTopSixteenInfo
   {
       
      
      public var rank:int;
      
      public var name:String;
      
      public var id:int;

      public function get valid() : Boolean { return this.id > 0 && this.rank > 0 && this.rank <= 16; }
      
      public function EliteGameTopSixteenInfo()
      {
         super();
      }
   }
}
