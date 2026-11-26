package ddt.view.chat
{
   import com.pickgliss.ui.ComponentFactory;
   import com.pickgliss.utils.ObjectUtils;
    import ddt.manager.ChatManager;
    import flash.display.Sprite;
    import flash.events.MouseEvent;
    import flash.text.TextField;
    import flash.text.TextFormat;
   
   public class ChatView extends Sprite
   {
       
      
      private var _input:ddt.view.chat.ChatInputView;
      
      private var _output:ddt.view.chat.ChatOutputView;
      
      private var _state:int = -1;
      
       private var _stateArr:Vector.<ddt.view.chat.ChatViewInfo>;

       private var _guildToggle:Sprite;
       private var _guildToggleLabel:TextField;
      
      public function ChatView()
      {
         super();
         this.init();
      }
      
      public function get input() : ddt.view.chat.ChatInputView
      {
         return this._input;
      }
      
      public function get output() : ddt.view.chat.ChatOutputView
      {
         return this._output;
      }
      
      public function get state() : int
      {
         return this._state;
      }
      
      private function updateViewState(param1:int) : void
      {
         if(param1 == ChatManager.CHAT_TRAINER_STATE)
         {
            ChatManager.Instance.view.parent.removeChild(ChatManager.Instance.view);
         }
         if(param1 != ChatManager.CHAT_GAMEOVER_STATE)
         {
            if(this._stateArr[param1].inputVisible)
            {
               addChild(this._input);
            }
            else if(Boolean(this._input.parent))
            {
               this._input.parent.removeChild(this._input);
            }
         }
         this._input.faceEnabled = this._stateArr[param1].inputFaceEnabled;
         this._input.x = this._stateArr[param1].inputX;
         this._input.y = this._stateArr[param1].inputY;
         ChatManager.Instance.visibleSwitchEnable = this._stateArr[param1].inputVisibleSwitchEnabled;
         this._output.isLock = this._stateArr[param1].outputIsLock;
         this._output.lockEnable = this._stateArr[param1].outputLockEnabled;
         this._output.bg = this._stateArr[param1].outputBackground;
         this._output.contentField.chat_system::style = this._stateArr[param1].outputContentFieldStyle;
         if(this._stateArr[param1].outputChannel != -1)
         {
            this._output.channel = this._stateArr[param1].outputChannel;
         }
         this._output.x = this._stateArr[param1].outputX;
         this._output.y = this._stateArr[param1].outputY;
         if(this._state == ChatManager.CHAT_GAME_STATE)
         {
            this._input.enableGameState = true;
            this._output.enableGameState = true;
            this._output.functionEnabled = false;
         }
         else
         {
            this._output.enableGameState = false;
         }
         this._output.updateCurrnetChannel();
      }
      
      public function set state(param1:int) : void
      {
         if(this._state == param1)
         {
            return;
         }
         if(this._state == ChatManager.CHAT_GAME_STATE)
         {
            this._input.enableGameState = false;
            this._output.enableGameState = false;
         }
         var _loc2_:int = this._state;
         this._state = param1;
         this._output.contentField.contentWidth = ChatOutputField.NORMAL_WIDTH;
         ChatManager.Instance.setFocus();
         this._input.hidePanel();
         this.updateViewState(this._state);
         this._output.setChannelBtnVisible(!this._output.isLock);
          this._output.setLockBtnTipData(this._output.isLock);
          this.updateGuildToggle();
      }
      
      private function init() : void
      {
         var _loc1_:ddt.view.chat.ChatViewInfo = null;
         var _loc2_:XML = null;
         this._input = ComponentFactory.Instance.creatCustomObject("chat.InputView");
         this._output = ComponentFactory.Instance.creatCustomObject("chat.OutputView");
         this._stateArr = new Vector.<ChatViewInfo>();
         var _loc3_:int = 0;
         while(_loc3_ <= 30)
         {
            _loc1_ = new ddt.view.chat.ChatViewInfo();
            _loc2_ = ComponentFactory.Instance.getCustomStyle("chatViewInfo.state_" + String(_loc3_));
            if(!_loc2_)
            {
               this._stateArr.push(_loc1_);
            }
            else
            {
               ObjectUtils.copyPorpertiesByXML(_loc1_,_loc2_);
               this._stateArr.push(_loc1_);
            }
            _loc3_++;
         }
          addChild(this._output);
          addChild(this._input);
          this.createGuildToggle();
       }

       private function createGuildToggle():void
       {
          _guildToggle = new Sprite();
          _guildToggle.x = 250;
          _guildToggle.y = 4;
          _guildToggle.graphics.beginFill(0x34495E, 0.95);
          _guildToggle.graphics.drawRoundRect(0, 0, 112, 27, 7, 7);
          _guildToggle.graphics.endFill();
          _guildToggle.buttonMode = true;
          _guildToggleLabel = new TextField();
          _guildToggleLabel.width = 108;
          _guildToggleLabel.height = 23;
          _guildToggleLabel.x = 2;
          _guildToggleLabel.y = 4;
          _guildToggleLabel.selectable = false;
          _guildToggleLabel.defaultTextFormat = new TextFormat("Arial", 12, 0xFFFFFF, true);
          _guildToggle.addChild(_guildToggleLabel);
          _guildToggle.addEventListener(MouseEvent.CLICK, onGuildToggle);
          addChild(_guildToggle);
          updateGuildToggle();
       }

       private function onGuildToggle(e:MouseEvent):void
       {
          _output.setMinimized(!_output.isMinimized);
          updateGuildToggle();
       }

       private function updateGuildToggle():void
       {
          if (!_guildToggle || !_output)
          {
             return;
          }
          var guildState:Boolean = _state == ChatManager.CHAT_CONSORTIA_CHAT_VIEW || _state == ChatManager.CHAT_CONSORTIA_ALL;
          _guildToggle.visible = guildState;
          _guildToggleLabel.text = _output.isMinimized ? "Restaurar chat" : "Minimizar chat";
       }
   }
}
