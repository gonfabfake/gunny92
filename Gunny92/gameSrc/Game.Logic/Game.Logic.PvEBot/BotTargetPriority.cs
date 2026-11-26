using System.Collections.Generic;
using System.Linq;
using Game.Logic.Phy.Object;

namespace Game.Logic.PvEBot
{
    /// <summary>Sistema de pontuação e seleção de alvos</summary>
    public class BotTargetPriority
    {
        private static readonly int BOSS_SCORE = 100;
        private static readonly int DANGEROUS_ENEMY_SCORE = 80;
        private static readonly int LOW_HEALTH_ENEMY_SCORE = 60;
        private static readonly int CLOSE_ENEMY_SCORE = 30;
        private static readonly int VULNERABLE_ENEMY_SCORE = 40;
        private static readonly int FROZEN_ENEMY_PENALTY = -20;
        private static readonly int INVULNERABLE_PENALTY = -1000;
        private static readonly int OUT_OF_RANGE_PENALTY = -500;

        /// <summary>Seleciona o melhor alvo para o bot com base em pontuação</summary>
        public static Living SelectBestTarget(BotBrain bot, BaseGame game)
        {
            if (bot == null || game == null)
                return null;

            List<Living> candidates = new List<Living>();
            foreach (Living living in game.FindAllNpcLiving())
            {
                if (living.IsLiving && !living.IsFrost)
                {
                    candidates.Add(living);
                }
            }

            // Também incluir bosses do turn queue
            foreach (TurnedLiving turned in game.TurnQueue)
            {
                if (turned is SimpleBoss && turned.IsLiving && !turned.IsFrost)
                {
                    if (!candidates.Contains(turned))
                        candidates.Add(turned);
                }
            }

            // Fallback para PVP (bot vs bot): se não há NPCs, considerar jogadores inimigos (time diferente)
            if (candidates.Count == 0 && bot != null && bot.LivingPlayer != null)
            {
                foreach (Player p in game.GetAllFightPlayers())
                {
                    if (p != null && p.IsLiving && !p.IsFrost && p.Team != bot.LivingPlayer.Team)
                    {
                        candidates.Add(p);
                    }
                }
            }

            if (candidates.Count == 0)
                return null;

            // Remover duplicatas
            candidates = candidates.Distinct().ToList();

            Living bestTarget = null;
            int bestScore = int.MinValue;

            foreach (Living target in candidates)
            {
                int score = EvaluateTarget(bot, target, game);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestTarget = target;
                }
            }

            return bestTarget;
        }

        /// <summary>Avalia um alvo e retorna sua pontuação</summary>
        public static int EvaluateTarget(BotBrain bot, Living target, BaseGame game)
        {
            if (target == null || !target.IsLiving)
                return int.MinValue;

            int score = 0;

            // Chefe tem prioridade
            if (target is SimpleBoss)
                score += BOSS_SCORE;

            // Verificar se é um inimigo perigoso (dano alto)
            if (target is SimpleBoss boss)
            {
                if (boss.NpcInfo != null && boss.NpcInfo.BaseDamage > 5000)
                    score += DANGEROUS_ENEMY_SCORE;
            }

            // Inimigo com pouca vida
            double healthPercent = (double)target.Blood / target.MaxBlood;
            if (healthPercent < 0.2)
                score += LOW_HEALTH_ENEMY_SCORE;

            // Distância do bot
            double distance = bot.GetDistanceTo(target);
            if (distance < 400)
                score += CLOSE_ENEMY_SCORE;

            // Verificar se está vulnerável (sem shield)
            if (!target.IsNoHole)
                score += VULNERABLE_ENEMY_SCORE;

            // Congelado - reduz prioridade
            if (target.IsFrost)
                score += FROZEN_ENEMY_PENALTY;

            // Invulnerável
            if (target.IsNoHole)
                score += INVULNERABLE_PENALTY;

            // Fora de alcance (distância muito grande)
            if (distance > 2000)
                score += OUT_OF_RANGE_PENALTY;

            return score;
        }
    }
}
