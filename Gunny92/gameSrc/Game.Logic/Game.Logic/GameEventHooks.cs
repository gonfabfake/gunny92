using System;

namespace Game.Logic
{
    /// <summary>
    /// Hooks estáticos para que Game.Server (e outros) possam reagir à criação/fim de partidas
    /// sem dependência circular (Game.Logic não referencia Game.Server).
    /// </summary>
    public static class GameEventHooks
    {
        public static event Action<BaseGame> GameCreated;
        public static event Action<BaseGame> GameEnded;

        public static void NotifyCreated(BaseGame game)
        {
            try { GameCreated?.Invoke(game); } catch { }
        }

        public static void NotifyEnded(BaseGame game)
        {
            try { GameEnded?.Invoke(game); } catch { }
        }
    }
}
