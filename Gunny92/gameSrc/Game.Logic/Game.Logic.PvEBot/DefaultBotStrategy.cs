using System.Linq;
using Game.Logic.Phy.Object;

namespace Game.Logic.PvEBot
{
    /// <summary>Estratégia padrão para instâncias sem comportamento especial</summary>
    public class DefaultBotStrategy : IBotStrategy
    {
        public bool CanHandle(BaseGame game)
        {
            return game is PVEGame;
        }

        public BotAction GetSpecialAction(BotBrain bot, BaseGame game)
        {
            // Estratégia padrão: nenhuma ação especial
            return null;
        }

        public Living SelectPriorityTarget(BotBrain bot, BaseGame game)
        {
            // Usar o sistema de pontuação padrão
            return BotTargetPriority.SelectBestTarget(bot, game);
        }

        public bool ShouldUseSpecialSkill(BotBrain bot, BaseGame game)
        {
            return false;
        }
    }
}
