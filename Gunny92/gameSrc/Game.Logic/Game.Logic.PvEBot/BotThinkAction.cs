using System;
using Game.Logic.Actions;

namespace Game.Logic.PvEBot
{
    /// <summary>
    /// Dá um tempo de "pensamento" antes de executar uma ação de bot/autoplay, igual um jogador de
    /// verdade levaria pra mirar. Sem isso o bot decidia e atirava no mesmíssimo instante em que o
    /// turno começava (dentro do próprio Living.StartAttacking()), então ele nunca esperava o tempo
    /// de turno como os outros jogadores da sala. Usa o mesmo mecanismo de ação com atraso do motor
    /// (BaseAction / TickHelper), sem bloquear nenhuma thread com Sleep.
    /// </summary>
    internal class BotThinkAction : BaseAction
    {
        private readonly Action _callback;

        public BotThinkAction(Action callback, int delayMilliseconds)
            : base(delayMilliseconds)
        {
            _callback = callback;
        }

        protected override void ExecuteImp(BaseGame game, long tick)
        {
            _callback?.Invoke();
            Finish(tick);
        }
    }
}
