package ddt.command
{
   import com.pickgliss.ui.core.Disposeable;
   import ddt.manager.SharedManager;
   import ddt.manager.SoundEffectManager;
   import flash.events.Event;
   import flash.events.EventDispatcher;
   import flash.media.Sound;
   import flash.media.SoundChannel;
   import flash.media.SoundTransform;
   import flash.utils.getTimer;
   
   public class SoundEffect extends EventDispatcher implements Disposeable
   {
       
      
      private var _id:String;
      
      private var _delay:int;
      
      private var _sound:Sound;
      
      private var _channel:SoundChannel;
      
      public function SoundEffect(param1:String)
      {
         super();
         this._id = param1;
         this.init();
      }
      
       private function init() : void
       {
          var _loc1_:* = SoundEffectManager.Instance.definition(this._id);
          this._sound = new _loc1_();
       }
       
       public function play() : Boolean
       {
          if(!SharedManager.Instance.allowSound || SharedManager.Instance.soundVolumn <= 0 || this._sound == null)
          {
             return false;
          }
          this._delay = getTimer();
          this._channel = this._sound.play();
          if(this._channel == null)
          {
             return false;
          }
          this._channel.soundTransform = new SoundTransform(Math.max(0,Math.min(1,SharedManager.Instance.soundVolumn / 100)));
          this._channel.addEventListener(Event.SOUND_COMPLETE,this.__onSoundComplete);
          return true;
      }
      
      public function get id() : String
      {
         return this._id;
      }
      
      public function get delay() : int
      {
         return this._delay;
      }
      
      private function __onSoundComplete(param1:Event) : void
      {
         dispatchEvent(new Event(Event.SOUND_COMPLETE));
      }
      
       public function dispose() : void
       {
          this._id = null;
          this._sound = null;
          if(Boolean(this._channel))
          {
             this._channel.removeEventListener(Event.SOUND_COMPLETE,this.__onSoundComplete);
             this._channel.stop();
          }
         this._channel = null;
      }
   }
}
