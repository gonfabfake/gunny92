package game.objects
{
   import com.pickgliss.loader.BaseLoader;
   import com.pickgliss.loader.LoaderEvent;
   import com.pickgliss.loader.LoaderManager;
   import com.pickgliss.loader.ModuleLoader;
   import com.pickgliss.ui.core.Disposeable;
   import com.pickgliss.utils.ObjectUtils;
   import ddt.manager.PathManager;
   import ddt.utils.PositionUtils;
   import flash.display.Sprite;
   import flash.events.Event;
   import flash.geom.Point;
   import pet.date.PetInfo;
   import road.game.resource.ActionMovie;
   
   public class GamePetMovie extends Sprite implements Disposeable
   {
      
      public static const PlayEffect:String = "PlayEffect";
       
      
      private var _petInfo:PetInfo;
      
      private var _player:game.objects.GamePlayer;
      
       private var _petMovie:ActionMovie;
       
       private var _loader:BaseLoader;
      
      public function GamePetMovie(param1:PetInfo, param2:game.objects.GamePlayer)
      {
         super();
         this._petInfo = param1;
         this._player = param2;
         this.init();
         this.initEvent();
      }
      
      private function initEvent() : void
      {
         if(Boolean(this._petMovie))
         {
            this._petMovie.addEventListener("effect",this.__playPlayerEffect);
         }
      }
      
      protected function __playPlayerEffect(param1:Event) : void
      {
         dispatchEvent(new Event(PlayEffect));
      }
      
       public function init() : void
       {
          var _loc1_:Class = null;
          trace("[PET][INIT] GamePetMovie init pet=" + this.petRef(this._petInfo));
          if(this._petInfo.assetReady)
          {
             _loc1_ = ModuleLoader.getDefinition(this._petInfo.actionMovieName) as Class;
             if(!_loc1_)
             {
                trace("[PET][ERROR] definição ausente actionMovieName=" + this._petInfo.actionMovieName);
                return;
             }
             this._petMovie = new _loc1_();
             addChild(this._petMovie);
             trace("[PET][RESOURCE] GamePetMovie criado actionMovieName=" + this._petInfo.actionMovieName);
          }
          else
          {
             var _loc2_:String = PathManager.solvePetGameAssetUrl(this._petInfo.GameAssetUrl);
             trace("[PET][RESOURCE] carregando GamePetMovie url=" + _loc2_ + " pet=" + this.petRef(this._petInfo));
             this._loader = LoaderManager.Instance.creatLoader(_loc2_,BaseLoader.MODULE_LOADER);
             this._loader.addEventListener(LoaderEvent.COMPLETE,this.__onResourceComplete);
             LoaderManager.Instance.startLoad(this._loader);
          }
       }

       protected function __onResourceComplete(param1:LoaderEvent) : void
       {
          if(this._loader)
          {
             this._loader.removeEventListener(LoaderEvent.COMPLETE,this.__onResourceComplete);
             this._loader = null;
          }
          if(!this._petInfo.assetReady)
          {
             trace("[PET][ERROR] recurso concluído sem definição actionMovieName=" + this._petInfo.actionMovieName);
             return;
          }
          this.init();
          this.initEvent();
       }
      
      public function show(param1:int = 0, param2:int = 0) : void
      {
         this._player.map.addToPhyLayer(this);
         PositionUtils.setPos(this,new Point(param1,param2));
      }
      
      public function hide() : void
      {
         if(Boolean(this.parent))
         {
            this.parent.removeChild(this);
         }
      }
      
      public function get info() : PetInfo
      {
         return this._petInfo;
      }
      
      public function set direction(param1:int) : void
      {
         if(Boolean(this._petMovie))
         {
            this._petMovie.scaleX = -param1;
         }
      }
      
      public function doAction(param1:String, param2:Function = null, param3:Array = null) : void
      {
         if(Boolean(this._petMovie))
         {
            this._petMovie.doAction(param1,param2,param3);
         }
      }
      
       public function dispose() : void
       {
          if(Boolean(this._loader))
          {
             this._loader.removeEventListener(LoaderEvent.COMPLETE,this.__onResourceComplete);
             this._loader = null;
          }
          if(Boolean(this._petMovie))
         {
            this._petMovie.removeEventListener("effect",this.__playPlayerEffect);
         }
         ObjectUtils.disposeObject(this._petMovie);
          this._petMovie = null;
       }

       private function petRef(param1:PetInfo) : String
       {
          if(!param1)
          {
             return "null";
          }
          return "ID=" + param1.ID + ",Place=" + param1.Place + ",Asset=" + param1.GameAssetUrl;
       }
   }
}
