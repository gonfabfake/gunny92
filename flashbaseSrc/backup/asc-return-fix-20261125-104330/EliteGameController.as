package eliteGame
{
   import com.pickgliss.events.UIModuleEvent;
   import com.pickgliss.loader.BaseLoader;
   import com.pickgliss.loader.LoaderEvent;
   import com.pickgliss.loader.LoaderManager;
   import com.pickgliss.loader.UIModuleLoader;
   import com.pickgliss.ui.ComponentFactory;
   import com.pickgliss.ui.LayerManager;
   import ddt.data.UIModuleTypes;
   import ddt.events.CrazyTankSocketEvent;
   import ddt.manager.LanguageMgr;
   import ddt.manager.MessageTipManager;
   import ddt.manager.PlayerManager;
   import ddt.manager.PathManager;
   import ddt.manager.SocketManager;
   import ddt.manager.SoundManager;
   import ddt.manager.StateManager;
   import ddt.states.StateType;
   import ddt.view.UIModuleSmallLoading;
   import eliteGame.analyze.EliteGameScoreRankAnalyer;
   import eliteGame.info.EliteGameTopSixteenInfo;
   import eliteGame.view.EliteGamePaarungFrame;
   import eliteGame.view.EliteGamePreview;
   import eliteGame.view.EliteGameReadyFrame;
   import flash.events.Event;
   import flash.events.EventDispatcher;
   import flash.events.TimerEvent;
   import flash.net.URLVariables;
   import flash.utils.Timer;
   import flash.utils.getTimer;
   import road7th.comm.PackageIn;
   import road7th.data.DictionaryData;

   public class EliteGameController extends EventDispatcher
   {
      public static const ELITEGAME_CLOSE:int = 0;

      // Fases por categoria (5 categorias x 2 fases). Bits sequenciais.
      public static const SCORE_PHASE_20_30:int = 1;
      public static const CHAMPION_PHASE_20_30:int = 2;
      public static const SCORE_PHASE_31_40:int = 4;
      public static const CHAMPION_PHASE_31_40:int = 8;
      public static const SCORE_PHASE_41_50:int = 16;
      public static const CHAMPION_PHASE_41_50:int = 32;
      public static const SCORE_PHASE_51_60:int = 64;
      public static const CHAMPION_PHASE_51_60:int = 128;
      public static const SCORE_PHASE_61_70:int = 256;
      public static const CHAMPION_PHASE_61_70:int = 512;

      // Compatibilidade com nomes antigos (mapeia para 31-40/41-50 se usado em outro lugar)
      public static const SCORE_PHASE_20_40:int = SCORE_PHASE_31_40;
      public static const CHAMPION_PHASE_20_40:int = CHAMPION_PHASE_31_40;
      public static const SCORE_PHASE_41_100:int = SCORE_PHASE_41_50;
      public static const CHAMPION_PHASE_41_100:int = CHAMPION_PHASE_41_50;

      // Índices de faixa visual/categoria: 0=20-30,1=31-40,2=41-50,3=51-60,4=61-70
      public static const VISUAL_RANGE_20_30:int = 0;
      public static const VISUAL_RANGE_31_40:int = 1;
      public static const VISUAL_RANGE_41_50:int = 2;
      public static const VISUAL_RANGE_51_60:int = 3;
      public static const VISUAL_RANGE_61_70:int = 4;

      private static var _instance:eliteGame.EliteGameController;

      private var _eliteGameState:int = 0;
      private var _model:eliteGame.EliteGameModel;
      private var _timer:Timer;
      public var leftTime:int = 30;
      private var _isFirstPreview:Boolean = true;
      private var _readyFrame:EliteGameReadyFrame;
      private var _isalertReady:Boolean = false;
      private var _championJoinPending:Boolean = false;
      private var _scoreJoinPending:Boolean = false;
      private var _setupDone:Boolean = false;
      private var _moduleLoading:Boolean = false;
      private var _joinTimer:Timer;
      private var _rankLoader:BaseLoader;
      private var _rankTimer:Timer;
      private var _rankRequestId:uint = 0;
      private var _readyDeadline:int;
      private static const JOIN_TIMEOUT:int = 8000;
      private static const RANK_TIMEOUT:int = 15000;

      public function EliteGameController()
      {
         super();
         this._model = new eliteGame.EliteGameModel();
      }

      public static function get Instance() : eliteGame.EliteGameController
      {
         if(_instance == null)
         {
            _instance = new eliteGame.EliteGameController();
         }
         return _instance;
      }

      public function get Model() : eliteGame.EliteGameModel
      {
         return this._model;
      }

      public function setup() : void
      {
         if(this._setupDone) return;
         this._setupDone = true;
         this._timer = new Timer(1000);
         this._joinTimer = new Timer(JOIN_TIMEOUT,1);
         this._joinTimer.addEventListener(TimerEvent.TIMER_COMPLETE,this.__joinTimeout);
         this._rankTimer = new Timer(RANK_TIMEOUT,1);
         this._rankTimer.addEventListener(TimerEvent.TIMER_COMPLETE,this.__rankTimeout);
         this._timer.addEventListener(TimerEvent.TIMER,this.__timerHandler);
         SocketManager.Instance.addEventListener(CrazyTankSocketEvent.ELITE_MATCH_TYPE,this.__matchTypeHandler);
         SocketManager.Instance.addEventListener(CrazyTankSocketEvent.ELITE_MATCH_PLAYER_RANK,this.__selfRankHandler);
         SocketManager.Instance.addEventListener(CrazyTankSocketEvent.ELITE_MATCH_RANK_START,this.__gameStartHandler);
         SocketManager.Instance.addEventListener(CrazyTankSocketEvent.ELITE_MATCH_RANK_DETAIL,this.__detailHandler);
      }

      protected function __detailHandler(param1:CrazyTankSocketEvent) : void
      {
         var _loc2_:EliteGameTopSixteenInfo = null;
         var _loc3_:int = 0;
         var _loc4_:int = 0;
         var _loc5_:int = 0;
         var _loc6_:int = 0;
         var _loc7_:PackageIn = param1.pkg;
         try
         {
         var _loc8_:int = _loc7_.readInt();
         var _loc9_:int = _loc7_.readInt();
         if(_loc8_ < 1 || _loc8_ > 5 || _loc9_ < 0 || _loc9_ > 16)
         {
            trace("[EliteGame] Detalhe inválido: categoria=" + _loc8_ + ", total=" + _loc9_);
            return;
         }
         var _loc10_:Vector.<EliteGameTopSixteenInfo> = new Vector.<EliteGameTopSixteenInfo>();
         var _loc11_:DictionaryData = new DictionaryData();
         var _loc12_:int = 0;
         while(_loc12_ < _loc9_)
         {
            _loc2_ = new EliteGameTopSixteenInfo();
            _loc2_.id = _loc7_.readInt();
            _loc2_.name = _loc7_.readUTF();
            _loc2_.rank = _loc7_.readInt();
            _loc10_.push(_loc2_);
            _loc3_ = _loc7_.readInt();
            _loc4_ = _loc7_.readInt();
            _loc5_ = Math.max(0,Math.min(5,_loc4_ == 0 ? int(_loc3_ - 1) : int(_loc3_)));
            _loc6_ = 1;
            while(_loc6_ <= _loc5_)
            {
               if(_loc11_[_loc6_] == null)
               {
                  _loc11_[_loc6_] = new Vector.<int>();
               }
               (_loc11_[_loc6_] as Vector.<int>).push(_loc2_.id);
               _loc6_++;
            }
            _loc12_++;
         }
         if(_loc8_ == 1)
         {
            this._model.topSixteen20_30 = _loc10_;
            this._model.paarungRound20_30 = _loc11_;
         }
         else if(_loc8_ == 2)
         {
            this._model.topSixteen31_40 = _loc10_;
            this._model.paarungRound31_40 = _loc11_;
         }
         else if(_loc8_ == 3)
         {
            this._model.topSixteen41_50 = _loc10_;
            this._model.paarungRound41_50 = _loc11_;
         }
         else if(_loc8_ == 4)
         {
            this._model.topSixteen51_60 = _loc10_;
            this._model.paarungRound51_60 = _loc11_;
         }
         else if(_loc8_ == 5)
         {
            this._model.topSixteen61_70 = _loc10_;
            this._model.paarungRound61_70 = _loc11_;
         }
         dispatchEvent(new EliteGameEvent(EliteGameEvent.TOP_SIXTEEN_READY));
         }
         catch(error:Error)
         {
            trace("[EliteGame] Pacote de chaveamento inválido: " + error.message);
         }
      }


      protected function __timerHandler(param1:TimerEvent) : void
      {
         this.leftTime = Math.max(0,Math.ceil((this._readyDeadline - getTimer()) / 1000));
         if(this.leftTime > 0) return;
         this._timer.stop();
         if(this._readyFrame != null) this._readyFrame.dispose();
         if(StateManager.currentStateType == StateType.MATCH_ROOM)
            dispatchEvent(new EliteGameEvent(EliteGameEvent.READY_TIME_OVER));
      }


      protected function __gameStartHandler(param1:CrazyTankSocketEvent) : void
      {
         this.clearJoinPending();
         this.alertReadyFrame();
      }


      protected function __selfRankHandler(param1:CrazyTankSocketEvent) : void
      {
         try
         {
            var rank:int = param1.pkg.readInt();
            var score:int = param1.pkg.readInt();
            this._model.setSelfRank(rank,score);
            // Compatibilidade com consumidores antigos do controlador.
            dispatchEvent(new EliteGameEvent(EliteGameEvent.SELF_RANK_SCORE_READY));
         }
         catch(error:Error) { trace("[EliteGame] Rank pessoal inválido: " + error.message); }
      }


      protected function __matchTypeHandler(param1:CrazyTankSocketEvent) : void
      {
         try { this.eliteGameState = param1.pkg.readInt(); }
         catch(error:Error) { trace("[EliteGame] Estado inválido: " + error.message); }
      }

      public function get eliteGameState() : int
      {
         return this._eliteGameState;
      }

      public function set eliteGameState(param1:int) : void
      {
         if(this._eliteGameState == param1)
         {
            return;
         }
         this._eliteGameState = param1;
         this.clearJoinPending();
         dispatchEvent(new EliteGameEvent(EliteGameEvent.ELITEGAME_STATE_CHANGE));
      }

      public function getState() : Array
      {
         var _loc1_:Array = new Array();
         if(Boolean(this._eliteGameState & SCORE_PHASE_20_30)) _loc1_.push(SCORE_PHASE_20_30);
         if(Boolean(this._eliteGameState & CHAMPION_PHASE_20_30)) _loc1_.push(CHAMPION_PHASE_20_30);
         if(Boolean(this._eliteGameState & SCORE_PHASE_31_40)) _loc1_.push(SCORE_PHASE_31_40);
         if(Boolean(this._eliteGameState & CHAMPION_PHASE_31_40)) _loc1_.push(CHAMPION_PHASE_31_40);
         if(Boolean(this._eliteGameState & SCORE_PHASE_41_50)) _loc1_.push(SCORE_PHASE_41_50);
         if(Boolean(this._eliteGameState & CHAMPION_PHASE_41_50)) _loc1_.push(CHAMPION_PHASE_41_50);
         if(Boolean(this._eliteGameState & SCORE_PHASE_51_60)) _loc1_.push(SCORE_PHASE_51_60);
         if(Boolean(this._eliteGameState & CHAMPION_PHASE_51_60)) _loc1_.push(CHAMPION_PHASE_51_60);
         if(Boolean(this._eliteGameState & SCORE_PHASE_61_70)) _loc1_.push(SCORE_PHASE_61_70);
         if(Boolean(this._eliteGameState & CHAMPION_PHASE_61_70)) _loc1_.push(CHAMPION_PHASE_61_70);
         return _loc1_;
      }

      public function getCategoryIndexForGrade(param1:int) : int
      {
         if(param1 >= 20 && param1 <= 30) return VISUAL_RANGE_20_30;
         if(param1 >= 31 && param1 <= 40) return VISUAL_RANGE_31_40;
         if(param1 >= 41 && param1 <= 50) return VISUAL_RANGE_41_50;
         if(param1 >= 51 && param1 <= 60) return VISUAL_RANGE_51_60;
         if(param1 >= 61 && param1 <= 70) return VISUAL_RANGE_61_70;
         return -1;
      }

      public function getVisualRangeForGrade(param1:int) : int
      {
         return getCategoryIndexForGrade(param1);
      }

      public function isScorePhaseOpenForGrade(param1:int) : Boolean
      {
         var cat:int = getCategoryIndexForGrade(param1);
         if(cat < 0) return false;
         var arr:Array = getState();
         if(cat == 0) return arr.indexOf(SCORE_PHASE_20_30) >= 0;
         if(cat == 1) return arr.indexOf(SCORE_PHASE_31_40) >= 0;
         if(cat == 2) return arr.indexOf(SCORE_PHASE_41_50) >= 0;
         if(cat == 3) return arr.indexOf(SCORE_PHASE_51_60) >= 0;
         if(cat == 4) return arr.indexOf(SCORE_PHASE_61_70) >= 0;
         return false;
      }

      public function isChampionPhaseOpenForGrade(param1:int) : Boolean
      {
         var cat:int = getCategoryIndexForGrade(param1);
         if(cat < 0) return false;
         var arr:Array = getState();
         if(cat == 0) return arr.indexOf(CHAMPION_PHASE_20_30) >= 0;
         if(cat == 1) return arr.indexOf(CHAMPION_PHASE_31_40) >= 0;
         if(cat == 2) return arr.indexOf(CHAMPION_PHASE_41_50) >= 0;
         if(cat == 3) return arr.indexOf(CHAMPION_PHASE_51_60) >= 0;
         if(cat == 4) return arr.indexOf(CHAMPION_PHASE_61_70) >= 0;
         return false;
      }


      public function alertPreview() : void
      {
         this.setup();
         if(this._isFirstPreview)
         {
            this.loadModule(false);
            return;
         }
         var preview:EliteGamePreview = ComponentFactory.Instance.creatComponentByStylename("eliteGamePreview");
         LayerManager.Instance.addToLayer(preview,LayerManager.GAME_TOP_LAYER,true,LayerManager.ALPHA_BLOCKGOUND,true);
         this.refreshPlayerState();
         this.getScoreRankData();
      }

      public function refreshPlayerState() : void
      {
         this.setup();
         try
         {
            SocketManager.Instance.out.sendGetSelfRankSroce();
            SocketManager.Instance.out.sendGetEliteGameState();
         }
         catch(error:Error) { trace("[EliteGame] Atualização de estado: " + error.message); }
      }

      private function loadModule(ready:Boolean) : void
      {
         // O convite tem prioridade se chegar durante o carregamento da janela.
         if(ready) this._isalertReady = true;
         if(this._moduleLoading) return;
         this._moduleLoading = true;
         UIModuleSmallLoading.Instance.progress = 0;
         UIModuleSmallLoading.Instance.show();
         UIModuleSmallLoading.Instance.addEventListener(Event.CLOSE,this.__onSmallLoadingClose);
         UIModuleLoader.Instance.addEventListener(UIModuleEvent.UI_MODULE_COMPLETE,this.__onUIComplete);
         UIModuleLoader.Instance.addEventListener(UIModuleEvent.UI_MODULE_PROGRESS,this.__onUIProgress);
         try { UIModuleLoader.Instance.addUIModuleImp(UIModuleTypes.ELITEGAME); }
         catch(error:Error)
         {
            this.__onSmallLoadingClose(null);
            MessageTipManager.getInstance().show("Não foi possível carregar o Torneio Elite.");
            trace("[EliteGame] Módulo: " + error.message);
         }
      }


      public function alertReadyFrame() : void
      {
         this.setup();
         if(this._readyFrame != null) return;
         if(!StateManager.isExitGame(StateManager.currentStateType) || !StateManager.isExitRoom(StateManager.currentStateType) || StateManager.currentStateType == StateType.CHURCH_ROOM || StateManager.currentStateType == StateType.FIGHTING) return;
         if(this._isFirstPreview)
         {
            this.loadModule(true);
            return;
         }
         this.leftTime = 30;
         this._readyDeadline = getTimer() + 30000;
         this._timer.reset();
         try
         {
            this._readyFrame = ComponentFactory.Instance.creatComponentByStylename("eliteGameReadyFrame");
            SoundManager.instance.play("018");
            LayerManager.Instance.addToLayer(this._readyFrame,LayerManager.GAME_TOP_LAYER,true,LayerManager.BLCAK_BLOCKGOUND,true);
            this._timer.start();
         }
         catch(error:Error)
         {
            if(this._readyFrame != null) this._readyFrame.dispose();
            this._readyFrame = null;
            this._timer.stop();
            trace("[EliteGame] Janela de confirmação: " + error.message);
         }
      }

      public function setReadyFrame() : void
      {
         this._readyFrame = null;
      }

      public function alertPaarungFrame() : void
      {
         try
         {
            var frame:EliteGamePaarungFrame = ComponentFactory.Instance.creatComponentByStylename("eliteGamePaarungFrame");
            LayerManager.Instance.addToLayer(frame,LayerManager.GAME_TOP_LAYER,true,LayerManager.BLCAK_BLOCKGOUND);
         }
         catch(error:Error)
         {
            MessageTipManager.getInstance().show("Não foi possível abrir a chave do TOP 16.");
            trace("[EliteGame] Chaveamento: " + error.message);
         }
      }

      private function __onSmallLoadingClose(param1:Event) : void
      {
         this._moduleLoading = false;
         this._isalertReady = false;
         UIModuleSmallLoading.Instance.hide();
         UIModuleSmallLoading.Instance.removeEventListener(Event.CLOSE,this.__onSmallLoadingClose);
         UIModuleLoader.Instance.removeEventListener(UIModuleEvent.UI_MODULE_COMPLETE,this.__onUIComplete);
         UIModuleLoader.Instance.removeEventListener(UIModuleEvent.UI_MODULE_PROGRESS,this.__onUIProgress);
      }

      private function __onUIComplete(param1:UIModuleEvent) : void
      {
         if(param1.module == UIModuleTypes.ELITEGAME)
         {
            UIModuleSmallLoading.Instance.removeEventListener(Event.CLOSE,this.__onSmallLoadingClose);
            UIModuleLoader.Instance.removeEventListener(UIModuleEvent.UI_MODULE_COMPLETE,this.__onUIComplete);
            UIModuleLoader.Instance.removeEventListener(UIModuleEvent.UI_MODULE_PROGRESS,this.__onUIProgress);
            UIModuleSmallLoading.Instance.hide();
            this._isFirstPreview = false;
            this._moduleLoading = false;
            var ready:Boolean = this._isalertReady;
            this._isalertReady = false;
            if(ready)
            {
               this.alertReadyFrame();
            }
            else
            {
               this.alertPreview();
            }
         }
      }

      private function __onUIProgress(param1:UIModuleEvent) : void
      {
         if(param1.module == UIModuleTypes.ELITEGAME)
         {
            UIModuleSmallLoading.Instance.progress = param1.loader.progress * 100;
         }
      }


      public function joinEliteGame() : void
      {
         this.setup();
         var grade:int = PlayerManager.Instance.Self == null ? -1 : PlayerManager.Instance.Self.Grade;
         // O botão da janela de regras atende às duas fases.
         if(this.isScorePhaseOpenForGrade(grade)) this.requestJoin(false);
         else if(this.isChampionPhaseOpenForGrade(grade)) this.joinChampionEliteGame();
         else MessageTipManager.getInstance().show(grade < 20 || grade > 70 ? "Torneio Elite disponível para níveis 20 a 70." : "O torneio da sua categoria não está aberto.");
      }


      public function joinChampionEliteGame() : Boolean
      {
         this.setup();
         return this.requestJoin(true);
      }

      private function requestJoin(champion:Boolean) : Boolean
      {
          var grade:int = PlayerManager.Instance.Self == null ? -1 : PlayerManager.Instance.Self.Grade;
          var result:Boolean = false;
         if(!StateManager.isExitRoom(StateManager.currentStateType) || StateManager.currentStateType == StateType.CHURCH_ROOM || StateManager.currentStateType == StateType.FIGHTING)
         {
            MessageTipManager.getInstance().show("Saia da sala ou partida atual para entrar no Torneio Elite.");
            return false;
         }
         if(this.getCategoryIndexForGrade(grade) < 0 || (champion ? !this.isChampionPhaseOpenForGrade(grade) : !this.isScorePhaseOpenForGrade(grade)))
         {
            MessageTipManager.getInstance().show("A fase do Torneio Elite não está aberta para sua categoria.");
            return false;
         }
         if(this._scoreJoinPending || this._championJoinPending)
         {
            MessageTipManager.getInstance().show("Aguardando resposta do servidor do Torneio Elite.");
            return false;
         }
         this._championJoinPending = champion;
         this._scoreJoinPending = !champion;
         this._joinTimer.reset();
         this._joinTimer.start();
         try
         {
             trace("[EliteGame] Entrada: categoria=" + (this.getCategoryIndexForGrade(grade)+1) + ", fase=" + (champion ? "eliminatória" : "pontos") + ", estado=" + this._eliteGameState);
             SocketManager.Instance.out.sendEliteGameStart();
             result = true;
          }
          catch(error:Error)
          {
            this.clearJoinPending();
             MessageTipManager.getInstance().show("Falha ao solicitar entrada no Torneio Elite.");
             trace("[EliteGame] Entrada: " + error.message);
             result = false;
          }
          return result;
       }

      private function clearJoinPending() : void
      {
         this._scoreJoinPending = false;
         this._championJoinPending = false;
         if(this._joinTimer != null) this._joinTimer.stop();
      }

      private function __joinTimeout(event:TimerEvent) : void
      {
         this.clearJoinPending();
         if(StateManager.isExitRoom(StateManager.currentStateType))
         {
            MessageTipManager.getInstance().show("Sem confirmação de entrada. Confira o torneio e tente novamente.");
            this.refreshPlayerState();
         }
      }

      public function getScoreRankData() : void
      {
         this.setup();
         if(this._rankLoader != null) return;
         var requestId:uint = ++this._rankRequestId;
         var vars:URLVariables = new URLVariables();
         vars["new"] = Math.random();
         this._model.setRankLoadState("loading", "");
         try
         {
            var loader:BaseLoader = LoaderManager.Instance.creatLoader(PathManager.solveRequestPath("EliteMatchPlayerList.xml"),BaseLoader.COMPRESS_TEXT_LOADER,vars);
            this._rankLoader = loader;
            loader.loadErrorMessage = LanguageMgr.GetTranslation("EliteGame.loadScoreRank.fail");
            var controller:EliteGameController = this;
            loader.analyzer = new EliteGameScoreRankAnalyer(function(result:EliteGameScoreRankAnalyer):void
            {
               if(requestId != controller._rankRequestId) return;
               controller.finishRankRequest();
               if(result.success) controller._model.scoreRankInfo = result.scoreRankInfo;
               else
               {
                  controller._model.setRankLoadState("error",result.message);
                  trace("[EliteGame] XML de ranking: " + result.message);
               }
            });
            loader.addEventListener(LoaderEvent.LOAD_ERROR,this.__onLoadError);
            this._rankTimer.reset();
            this._rankTimer.start();
            LoaderManager.Instance.startLoad(loader);
         }
         catch(error:Error)
         {
            this.finishRankRequest();
            this._model.setRankLoadState("error",error.message);
            trace("[EliteGame] Ranking: " + error.message);
         }
      }

      private function finishRankRequest() : void
      {
         ++this._rankRequestId;
         if(this._rankTimer != null) this._rankTimer.stop();
         if(this._rankLoader != null) this._rankLoader.removeEventListener(LoaderEvent.LOAD_ERROR,this.__onLoadError);
         this._rankLoader = null;
      }

      private function __rankTimeout(event:TimerEvent) : void
      {
         this.finishRankRequest();
         this._model.setRankLoadState("error","Tempo limite ao consultar o ranking.");
      }

      private function __onLoadError(event:LoaderEvent) : void
      {
         if(event.loader != this._rankLoader) return;
         var detail:String = event.loader.loadErrorMessage;
         if(event.loader.analyzer != null && event.loader.analyzer.message)
            detail += " - " + event.loader.analyzer.message;
         this.finishRankRequest();
         this._model.setRankLoadState("error",detail);
         trace("[EliteGame] Ranking: " + detail);
      }
   }
}
