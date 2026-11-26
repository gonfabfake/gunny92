namespace Game.Logic.PvEBot
{
    /// <summary>
    /// Interface para jogadores bot no sistema de batalha.
    /// Implementada por PvEBotPlayer em Game.Server.
    /// </summary>
    public interface IBotPlayer
    {
        /// <summary>ID do bot (negativo para não conflitar com IDs reais)</summary>
        int BotId { get; }

        /// <summary>Nome do bot</summary>
        string BotName { get; }

        /// <summary>ID do jogador dono que chamou o bot</summary>
        int OwnerPlayerId { get; }

        /// <summary>Papel do bot na batalha (atacante, suporte, defensor)</summary>
        eBotRole BotRole { get; }

        /// <summary>Cérebro de IA do bot</summary>
        BotBrain Brain { get; }

        /// <summary>Método chamado quando é o turno do bot</summary>
        void OnBotTurn();

        /// <summary>Limpa recursos do bot ao final da batalha</summary>
        void Cleanup();
    }
}
