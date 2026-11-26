using Game.Logic.Phy.Object;

namespace Game.Logic.PvEBot
{
    /// <summary>Interface para estratégias específicas de instância</summary>
    public interface IBotStrategy
    {
        /// <summary>Verifica se esta estratégia pode lidar com a sala/instância atual</summary>
        bool CanHandle(BaseGame game);

        /// <summary>Obtém uma decisão especial para o bot nesta instância</summary>
        BotAction GetSpecialAction(BotBrain bot, BaseGame game);

        /// <summary>Seleciona alvo prioritário para esta instância</summary>
        Living SelectPriorityTarget(BotBrain bot, BaseGame game);

        /// <summary>Verifica se deve usar habilidade especial</summary>
        bool ShouldUseSpecialSkill(BotBrain bot, BaseGame game);
    }
}
