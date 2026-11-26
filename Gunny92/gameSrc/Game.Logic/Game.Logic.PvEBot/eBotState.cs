namespace Game.Logic.PvEBot
{
    /// <summary>Máquina de estados da IA do bot</summary>
    public enum eBotState
    {
        /// <summary>Aguardando turno</summary>
        Waiting,

        /// <summary>Analisando o campo de batalha</summary>
        AnalyzingBattle,

        /// <summary>Selecionando qual ação realizar</summary>
        SelectingAction,

        /// <summary>Selecionando alvo</summary>
        SelectingTarget,

        /// <summary>Calculando trajetória do tiro</summary>
        CalculatingShot,

        /// <summary>Usando habilidade de suporte</summary>
        UsingSupportSkill,

        /// <summary>Usando habilidade de ataque</summary>
        UsingAttackSkill,

        /// <summary>Executando tiro</summary>
        ExecutingShot,

        /// <summary>Aguardando animação do cliente</summary>
        WaitingAnimation,

        /// <summary>Morto</summary>
        Dead,

        /// <summary>Finalizado / batalha encerrada</summary>
        Finished
    }
}
