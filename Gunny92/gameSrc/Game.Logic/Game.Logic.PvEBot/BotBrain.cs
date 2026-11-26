using System;
using System.Collections.Generic;
using System.Linq;
using Bussiness.Managers;
using Game.Base.Packets;
using Game.Logic.Actions;
using Game.Logic.Effects;
using Game.Logic;
using Game.Logic.Phy.Object;
using log4net;
using System.Reflection;
using SqlDataProvider.Data;

namespace Game.Logic.PvEBot
{
    /// <summary>Cérebro de IA do bot. Controla decisões em batalha.</summary>
    public class BotBrain
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly Random m_random = new Random();

        // Referências
        public int BotId { get; private set; }
        public string BotName { get; private set; }
        public eBotRole Role { get; set; } = eBotRole.Attacker;
        public eBotState State { get; set; } = eBotState.Waiting;

        // Jogador que chamou o bot
        public int OwnerPlayerId { get; set; }

        // Entidade de combate associada
        public Player LivingPlayer { get; set; }

        // Batalha atual
        public BaseGame CurrentGame { get; set; }

        // Estratégia atual
        public IBotStrategy Strategy { get; set; }

        /// <summary>Texto pronto com a última trajetória calculada, pra mostrar no chat sob demanda (@bot trajeto)</summary>
        public string LastTrajectoryInfo { get; private set; }

        // Config
        private BotConfig Config => BotConfig.Instance;

        // Aliados na batalha
        private List<Player> Allies => CurrentGame?.GetAllFightPlayers()
            .Where(p => p.Team == LivingPlayer?.Team && p.IsLiving && p.PlayerDetail != null)
            .ToList() ?? new List<Player>();

        // Jogador dono (owner)
        public Player OwnerPlayer => CurrentGame?.GetAllFightPlayers()
            .FirstOrDefault(p => p.PlayerDetail?.PlayerCharacter?.ID == OwnerPlayerId);

        public BotBrain(int botId, string botName, eBotRole role)
        {
            BotId = botId;
            BotName = botName;
            Role = role;
            Strategy = new DefaultBotStrategy();
        }

        /// <summary>Distância até um living</summary>
        public double GetDistanceTo(Living target)
        {
            if (LivingPlayer == null || target == null) return double.MaxValue;
            return LivingPlayer.Distance(target.X, target.Y);
        }

        /// <summary>Método principal chamado quando o bot recebe o turno</summary>
        public void OnTurn()
        {
            try
            {
                log.Info($"[BOT TURN] {BotName} recebeu o turno. LivingPlayer={(LivingPlayer != null)}, IsLiving={LivingPlayer?.IsLiving}, CurrentGame={(CurrentGame != null)}");

                if (LivingPlayer == null || !LivingPlayer.IsLiving || CurrentGame == null)
                {
                    State = eBotState.Dead;
                    log.Info($"[BOT TURN] {BotName} abortou: sem LivingPlayer/CurrentGame ou morto.");
                    return;
                }

                State = eBotState.AnalyzingBattle;

                // Verificar se a batalha terminou
                if (CurrentGame.GameState != eGameState.Playing)
                {
                    State = eBotState.Finished;
                    log.Info($"[BOT TURN] {BotName} abortou: GameState={CurrentGame.GameState} (esperado Playing).");
                    return;
                }

                // Antes da IA própria, tenta espelhar a última jogada real do dono do bot.
                if (Config.EnableMirrorOwnerActions && TryExecuteMirrorTurn())
                {
                    return;
                }

                // Decidir ação
                BotAction action = DecideAction();

                log.Info($"[BOT TURN] {BotName} decidiu ação: {(action == null ? "NULL" : action.Type.ToString())}");

                if (action == null || action.Type == BotAction.ActionType.None || action.Type == BotAction.ActionType.Skip)
                {
                    FinalizeTurn();
                    return;
                }

                // Executar ação
                ExecuteAction(action);
            }
            catch (Exception ex)
            {
                log.Error($"[BOT BRAIN] Error in OnTurn for bot {BotName}: {ex.Message}\n{ex.StackTrace}");
                FinalizeTurn();
            }
        }

        /// <summary>Árvore de decisão principal</summary>
        private BotAction DecideAction()
        {
            State = eBotState.SelectingAction;

            // 1. Verificar se o jogador dono está morto
            if (OwnerPlayer != null && !OwnerPlayer.IsLiving)
            {
                // Verificar ressurreição
                if (Config.EnableResurrectionSkill)
                {
                    BotAction resAction = TryResurrection();
                    if (resAction != null) return resAction;
                }

                // Aplicar força se disponível
                if (Config.EnableStrengthSkill)
                {
                    BotAction strAction = TryStrengthBuff();
                    if (strAction != null) return strAction;
                }
            }

            // 2. Verificar necessidade de cura
            if (Config.EnableHealSkill)
            {
                BotAction healAction = TryHeal();
                if (healAction != null) return healAction;
            }

            // 3. Verificar necessidade de proteção
            if (Config.EnableShieldSkill)
            {
                BotAction shieldAction = TryShield();
                if (shieldAction != null) return shieldAction;
            }

            // 4. Verificar necessidade de gelo
            if (Config.EnableIceSkill)
            {
                BotAction iceAction = TryIce();
                if (iceAction != null) return iceAction;
            }

            // 5. Verificar necessidade de buff de força
            if (Config.EnableStrengthSkill)
            {
                BotAction strAction = TryStrengthBuff();
                if (strAction != null) return strAction;
            }

            // 6. Selecionar alvo e atirar - sempre ataca contanto que exista algum inimigo vivo,
            // não importa a distância.
            ShotSolution bestShot = FindBestAttackShot(out Living bestTarget);
            if (bestShot != null && bestTarget != null)
            {
                log.Info($"[BOT DECIDE] {BotName} melhor tiro: {bestTarget.Name} score={bestShot.Score}, ang={bestShot.Angle}, force={bestShot.Force}, dir={bestShot.Direction}");
                LogTrajectory(bestShot, bestTarget);
                return BotAction.CreateShoot(bestShot.Direction, bestShot.Angle, bestShot.Force, bestTarget.Id);
            }

            // 7. Estratégia especial da instância
            if (Strategy != null)
            {
                BotAction specialAction = Strategy.GetSpecialAction(this, CurrentGame);
                if (specialAction != null)
                    return specialAction;
            }

            return BotAction.CreateSkip();
        }

        /// <summary>
        /// Testa o alvo prioritário e, se não houver solução de tiro válida pra ele (fora do
        /// alcance real), tenta os demais inimigos vivos - nunca desiste só por causa da
        /// distância. Público também pra dar pra usar como "calculadora" fora da IA do bot (ex:
        /// comando @bot mira pro dono ver a sugestão de tiro sem disparar de verdade).
        /// </summary>
        public ShotSolution FindBestAttackShot(out Living bestTarget)
        {
            bestTarget = null;

            State = eBotState.SelectingTarget;
            Living target = SelectTarget();
            log.Info($"[BOT DECIDE] {BotName} alvo prioritário: {(target == null ? "NENHUM" : target.Name + " (Id=" + target.Id + ", IsLiving=" + target.IsLiving + ")")}");

            var candidates = new List<Living>();
            if (target != null && target.IsLiving)
                candidates.Add(target);
            var npcEnemies = CurrentGame?.FindAllNpcLiving()?.Where(n => n.IsLiving && !n.IsFrost && !candidates.Contains(n));
            if (npcEnemies != null)
                candidates.AddRange(npcEnemies);

            // PVP (bot vs bot): adicionar jogadores inimigos como candidatos alternativos
            if (candidates.Count < 3 && LivingPlayer != null)
            {
                var playerEnemies = CurrentGame?.GetAllFightPlayers()
                    ?.Where(p => p != null && p.IsLiving && !p.IsFrost && p.Team != LivingPlayer.Team && !candidates.Contains(p));
                if (playerEnemies != null)
                    candidates.AddRange(playerEnemies);
            }

            if (candidates.Count == 0)
                return null;

            State = eBotState.CalculatingShot;

            // SolveShot é um cálculo analítico exato (mesma fórmula que a IA de NPC usa pra
            // acertar o jogador), não uma busca por "melhor pontuação" - ou existe uma solução
            // válida pra alcançar o candidato (respeitando o limite real de força, 2000) ou não
            // existe. Por isso testa os candidatos em ordem de prioridade e usa o primeiro que
            // resolver, em vez de comparar pontuação entre eles.
            foreach (var candidate in candidates)
            {
                ShotSolution shot = CalculateShot(candidate);
                if (shot != null)
                {
                    bestTarget = candidate;
                    return shot;
                }
            }

            return null;
        }

        /// <summary>
        /// Loga a trajetória completa do tiro escolhido (origem, alvo, ponto de impacto real e
        /// caminho amostrado) pra dar pra conferir/printar exatamente por onde a bola vai passar.
        /// </summary>
        private void LogTrajectory(ShotSolution shot, Living target)
        {
            if (LivingPlayer == null) return;

            int distToTarget = target != null
                ? (int)Math.Sqrt(Math.Pow(shot.ImpactX - target.X, 2) + Math.Pow(shot.ImpactY - target.Y, 2))
                : -1;

            string info = $"origem=({LivingPlayer.X},{LivingPlayer.Y}) alvo={target?.Name}({target?.X},{target?.Y}) " +
                          $"impacto=({shot.ImpactX},{shot.ImpactY}) distanciaDoAlvo={distToTarget} ang={shot.Angle} force={shot.Force} dir={shot.Direction} " +
                          $"caminho: {BotTrajectory.FormatPath(shot)}";

            LastTrajectoryInfo = info;
            log.Info($"[BOT TRAJECTORY] {BotName}: {info}");
        }

        /// <summary>Tenta curar um aliado necessitado</summary>
        private BotAction TryHeal()
        {
            // Só o Supporter ("Curandeiro") deve curar aliados. Antes disso, QUALQUER papel
            // (inclusive Defender/"Guardião") entrava no ramo crítico e podia curar o mesmo alvo,
            // então dois bots diferentes acabavam curando o mesmo aliado em turnos seguidos e a
            // sobreposição de +cura aparecia pro jogador como "duplicado". Fora do Supporter, o bot
            // agora só cura em emergência (dono crítico), nunca aliados.
            if (Role != eBotRole.Supporter)
            {
                if (OwnerPlayer != null && OwnerPlayer.IsLiving)
                {
                    double ownerHealthEmergency = (double)OwnerPlayer.Blood / OwnerPlayer.MaxBlood;
                    if (ownerHealthEmergency <= Config.CriticalHealThreshold)
                        return BotAction.CreateHeal(OwnerPlayer.Id);
                }
                return null;
            }

            var allies = Allies;
            if (allies.Count == 0) return null;

            // Jogador owner tem prioridade
            if (OwnerPlayer != null && OwnerPlayer.IsLiving)
            {
                double ownerHealth = (double)OwnerPlayer.Blood / OwnerPlayer.MaxBlood;
                if (ownerHealth <= Config.CriticalHealThreshold)
                    return BotAction.CreateHeal(OwnerPlayer.Id);
                if (ownerHealth <= Config.AutoHealThreshold)
                    return BotAction.CreateHeal(OwnerPlayer.Id);
            }

            // Curar o aliado com menos vida (só um por turno, e só se realmente precisar)
            var lowestAlly = allies.OrderBy(a => (double)a.Blood / a.MaxBlood).FirstOrDefault();
            if (lowestAlly != null)
            {
                double health = (double)lowestAlly.Blood / lowestAlly.MaxBlood;
                if (health <= Config.AutoHealThreshold)
                    return BotAction.CreateHeal(lowestAlly.Id);
            }

            return null;
        }

        /// <summary>Tenta usar escudo/proteção</summary>
        private BotAction TryShield()
        {
            if (Role != eBotRole.Defender) return null;

            if (OwnerPlayer != null && OwnerPlayer.IsLiving)
            {
                double health = (double)OwnerPlayer.Blood / OwnerPlayer.MaxBlood;
                if (health <= Config.ProtectPlayerThreshold)
                    return BotAction.CreateShield(OwnerPlayer.Id);
            }

            // Proteger o grupo se todos estiverem com pouca vida
            var livingAllies = Allies.Where(a => a.IsLiving).ToList();
            if (livingAllies.Count > 0)
            {
                double avgHealth = livingAllies.Average(a => (double)a.Blood / a.MaxBlood);
                if (avgHealth < 0.4)
                    return BotAction.CreateShield();
            }

            return null;
        }

        /// <summary>Tenta congelar inimigo perigoso</summary>
        private BotAction TryIce()
        {
            // Encontrar o inimigo mais perigoso
            var enemies = CurrentGame?.FindAllNpcLiving();
            if (enemies == null || enemies.Length == 0) return null;

            foreach (var enemy in enemies)
            {
                if (enemy.IsFrost || !enemy.IsLiving) continue;

                // Congelar chefes
                if (enemy is SimpleBoss)
                    return BotAction.CreateIce(enemy.Id);

                // Congelar inimigos próximos ao jogador
                if (OwnerPlayer != null && OwnerPlayer.IsLiving)
                {
                    double dist = enemy.Distance(OwnerPlayer.X, OwnerPlayer.Y);
                    if (dist < 300)
                        return BotAction.CreateIce(enemy.Id);
                }
            }

            return null;
        }

        /// <summary>
        /// Tenta aplicar buff de força. Só dispara ocasionalmente (chance + limite de Dander) para
        /// não travar o bot em loop de buff eterno e nunca deixá-lo atacar.
        /// </summary>
        private BotAction TryStrengthBuff()
        {
            if (LivingPlayer == null) return null;

            const double buffChance = 0.25;
            const int danderCap = 100;

            // Aplicar em si mesmo se for atacante
            if (Role == eBotRole.Attacker)
            {
                if (LivingPlayer.Dander < danderCap && m_random.NextDouble() < buffChance)
                    return BotAction.CreateStrength(LivingPlayer.Id);
                return null;
            }

            // Aplicar no jogador dono
            if (OwnerPlayer != null && OwnerPlayer.IsLiving)
            {
                if (OwnerPlayer.Dander < danderCap && m_random.NextDouble() < buffChance)
                    return BotAction.CreateStrength(OwnerPlayer.Id);
            }

            return null;
        }

        /// <summary>
        /// Ressurreição em batalha não existe no motor de jogo atual (jogador morto fica fora
        /// até o fim da partida). Mantido como no-op até que o motor suporte a mecânica.
        /// </summary>
        private BotAction TryResurrection()
        {
            return null;
        }

        /// <summary>Seleciona o melhor alvo</summary>
        private Living SelectTarget()
        {
            // Tentar estratégia específica primeiro
            if (Strategy != null)
            {
                Living specialTarget = Strategy.SelectPriorityTarget(this, CurrentGame);
                if (specialTarget != null) return specialTarget;
            }

            return BotTargetPriority.SelectBestTarget(this, CurrentGame);
        }

        /// <summary>Encontra um alvo alternativo</summary>
        private Living FindAlternativeTarget(Living excludeTarget)
        {
            var npcs = CurrentGame?.FindAllNpcLiving()?.Where(n => n != excludeTarget && n.IsLiving && !n.IsFrost).ToList();
            if (npcs != null && npcs.Count > 0)
            {
                // Pegar o mais próximo
                return npcs.OrderBy(n => GetDistanceTo(n)).FirstOrDefault();
            }
            return null;
        }

        /// <summary>Resolve a trajetória exata (força/ângulo) pra acertar um alvo, se existir uma</summary>
        private ShotSolution CalculateShot(Living target)
        {
            if (LivingPlayer == null || CurrentGame?.Map == null || target == null) return null;

            var ball = LivingPlayer.CurrentBall;
            if (ball == null) return null;

            return BotTrajectory.SolveShot(LivingPlayer, target, CurrentGame.Map, ball);
        }

        /// <summary>Executa a ação decidida</summary>
        private void ExecuteAction(BotAction action)
        {
            try
            {
                if (LivingPlayer == null || !LivingPlayer.IsAttacking) return;

                int delay = new Random().Next(Config.MinimumActionDelayMilliseconds, Config.MaximumActionDelayMilliseconds);

                switch (action.Type)
                {
                    case BotAction.ActionType.Shoot:
                        ExecuteShoot(action, delay);
                        break;

                    case BotAction.ActionType.Heal:
                        ExecuteHeal(action);
                        FinalizeTurn();
                        break;

                    case BotAction.ActionType.Ice:
                        ExecuteIce(action);
                        FinalizeTurn();
                        break;

                    case BotAction.ActionType.Shield:
                        ExecuteShield(action);
                        FinalizeTurn();
                        break;

                    case BotAction.ActionType.Strength:
                        ExecuteStrength(action);
                        FinalizeTurn();
                        break;

                    case BotAction.ActionType.Skip:
                    default:
                        FinalizeTurn();
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error($"[BOT BRAIN] ExecuteAction error for {BotName}: {ex.Message}");
                FinalizeTurn();
            }
        }

        /// <summary>
        /// Tenta executar o turno como espelho do dono: repete itens/pet/arma secundária e mira no
        /// mesmo alvo que o player acertou na última jogada. Se ainda não existir jogada do dono,
        /// retorna false para a IA normal assumir.
        /// </summary>
        private bool TryExecuteMirrorTurn()
        {
            try
            {
                BotMirrorSnapshot mirror = BotMirrorTracker.GetLastAction(CurrentGame, OwnerPlayerId);
                if (mirror == null && Config.MirrorFallbackToLastRoomAction)
                {
                    mirror = BotMirrorTracker.GetLastRoomAction(CurrentGame);
                    if (mirror != null && Config.EnableDetailedLogs)
                    {
                        log.Warn($"[BOT MIRROR] {BotName} não achou jogada do dono {OwnerPlayerId}; usando última jogada real da sala (owner={mirror.OwnerPlayerId}).");
                    }
                }
                if (mirror == null || (!mirror.HasShot && (mirror.Steps == null || mirror.Steps.Count == 0)))
                {
                    if (Config.EnableDetailedLogs)
                        log.Info($"[BOT MIRROR] {BotName} sem jogada do dono {OwnerPlayerId}; IA normal assumirá.");
                    return false;
                }

                if (LivingPlayer == null || !LivingPlayer.IsAttacking)
                    return false;

                State = eBotState.SelectingAction;
                int delay = m_random.Next(Config.MinimumActionDelayMilliseconds, Config.MaximumActionDelayMilliseconds);

                if (mirror.Direction != 0 && mirror.Direction != LivingPlayer.Direction)
                    LivingPlayer.ChangeDirection(mirror.Direction, delay);

                ExecuteMirrorSteps(mirror);

                if (LivingPlayer == null || !LivingPlayer.IsAttacking)
                {
                    State = eBotState.Waiting;
                    return true;
                }

                if (mirror.HasShot)
                {
                    ExecuteMirrorShoot(mirror, delay);
                }
                else
                {
                    FinalizeTurn();
                }

                return true;
            }
            catch (Exception ex)
            {
                log.Error($"[BOT MIRROR] Erro ao espelhar turno do dono para {BotName}: {ex.Message}");
                FinalizeTurn();
                return true;
            }
        }

        private void ExecuteMirrorSteps(BotMirrorSnapshot mirror)
        {
            if (mirror?.Steps == null || mirror.Steps.Count == 0)
                return;

            foreach (BotMirrorStep step in mirror.Steps.OrderBy(s => s.Order))
            {
                if (LivingPlayer == null || !LivingPlayer.IsAttacking)
                    return;

                switch (step.Type)
                {
                    case BotMirrorStepType.Prop:
                        ExecuteMirrorProp(step);
                        break;
                    case BotMirrorStepType.PetSkill:
                        ExecuteMirrorPetSkill(step);
                        break;
                    case BotMirrorStepType.SecondWeapon:
                        ExecuteMirrorSecondWeapon();
                        break;
                    case BotMirrorStepType.SpecialSkill:
                        ExecuteMirrorSpecialSkill();
                        break;
                }
            }
        }

        private void ExecuteMirrorProp(BotMirrorStep step)
        {
            if (step == null || step.TemplateId <= 0 || LivingPlayer == null)
                return;

            ItemTemplateInfo item = ItemMgr.FindItemTemplate(step.TemplateId);
            if (item == null)
            {
                if (Config.EnableDetailedLogs)
                    log.Warn($"[BOT MIRROR] Item {step.TemplateId} não encontrado para {BotName}.");
                return;
            }

            if (step.TemplateId == 10001 || step.TemplateId == 10002 || step.TemplateId == 10003)
                LivingPlayer.CanFly = false;

            bool used = false;
            try
            {
                if (LivingPlayer.Energy < item.Property4)
                {
                    LivingPlayer.Energy = item.Property4;
                }
                used = LivingPlayer.UseItem(item, step.Place);
                if (!used)
                    used = LivingPlayer.UseItem(item);
            }
            catch (Exception ex)
            {
                log.Error($"[BOT MIRROR] Erro ao usar item espelhado {step.TemplateId} em {BotName}: {ex.Message}");
                return;
            }

            if (!used)
                return;

            switch (step.TemplateId)
            {
                case 10001:
                    LivingPlayer.Prop1++;
                    if (LivingPlayer.Prop < step.TemplateId * 2)
                        LivingPlayer.Prop += step.TemplateId;
                    break;
                case 10003:
                    LivingPlayer.Prop2++;
                    break;
                case 10004:
                    if (LivingPlayer.Prop < step.TemplateId * 2)
                        LivingPlayer.Prop += step.TemplateId;
                    break;
            }

            if (step.TemplateId == 10015 || item.CategoryID == 17)
                LivingPlayer.ShootCount = 1;
        }

        private void ExecuteMirrorPetSkill(BotMirrorStep step)
        {
            if (step == null || LivingPlayer == null || step.SkillId <= 0 || LivingPlayer.YHM_UsePow)
                return;

            try
            {
                LivingPlayer.CanUsePetSkill = true;
                if (LivingPlayer.PetMP < LivingPlayer.PetMaxMP)
                {
                    LivingPlayer.PetMP = LivingPlayer.PetMaxMP;
                }
                LivingPlayer.PetUseKill(step.SkillId, step.PetType);
            }
            catch (Exception ex)
            {
                log.Error($"[BOT MIRROR] Erro ao usar skill pet espelhada {step.SkillId} em {BotName}: {ex.Message}");
            }
        }

        private void ExecuteMirrorSecondWeapon()
        {
            if (LivingPlayer?.DeputyWeapon == null || LivingPlayer.DeputyWeapon.Template == null)
                return;

            try
            {
                if (LivingPlayer.Energy < LivingPlayer.DeputyWeapon.Template.Property4)
                {
                    LivingPlayer.Energy = LivingPlayer.DeputyWeapon.Template.Property4;
                }
                LivingPlayer.UseSecondWeapon();
            }
            catch (Exception ex)
            {
                log.Error($"[BOT MIRROR] Erro ao usar arma secundária espelhada em {BotName}: {ex.Message}");
            }
        }

        private void ExecuteMirrorSpecialSkill()
        {
            if (LivingPlayer == null || !LivingPlayer.IsAttacking || LivingPlayer.YHM_UseSkillPet)
                return;

            try
            {
                if (LivingPlayer.Dander < 200)
                {
                    LivingPlayer.SetDander(200);
                }
                LivingPlayer.UseSpecialSkill();
                if (LivingPlayer.CurrentBall != null)
                {
                    LivingPlayer.CurrentShootMinus *= (float)LivingPlayer.CurrentBall.Power;
                }
                LivingPlayer.YHM_UsePow = true;
            }
            catch (Exception ex)
            {
                log.Error($"[BOT MIRROR] Erro ao usar especial espelhado em {BotName}: {ex.Message}");
            }
        }

        private void ExecuteMirrorShoot(BotMirrorSnapshot mirror, int delay)
        {
            if (LivingPlayer == null || !LivingPlayer.IsAttacking)
                return;

            int direction = mirror.Direction != 0 ? mirror.Direction : LivingPlayer.Direction;
            int angle = mirror.Angle;
            int force = mirror.Force;

            Living target = FindMirrorTarget(mirror);
            if (!Config.MirrorOwnerShotPowerAngle && target != null && target.IsLiving)
            {
                ShotSolution shot = CalculateShot(target);
                if (shot != null)
                {
                    direction = shot.Direction;
                    angle = shot.Angle;
                    force = shot.Force;
                    LogTrajectory(shot, target);
                }
                else
                {
                    direction = target.X >= LivingPlayer.X ? 1 : -1;
                }
            }

            if (Config.MirrorOwnerShotPowerAngle && target != null && Config.EnableDetailedLogs)
            {
                log.Info($"[BOT MIRROR] {BotName} repetindo disparo bruto do dono {mirror.OwnerPlayerId} contra {target.Name}: angle={angle}, force={force}, dir={direction}");
            }

            if (force <= 0)
            {
                FinalizeTurn();
                return;
            }

            if (direction != LivingPlayer.Direction)
                LivingPlayer.ChangeDirection(direction, delay);

            var muzzle = BotTrajectory.GetMuzzlePoint(LivingPlayer, direction);
            int speedTime = mirror.SpeedTime <= 0 ? 1 : Math.Max(1, Math.Min(255, mirror.SpeedTime));

            LivingPlayer.PrepareShoot((byte)speedTime);
            LivingPlayer.Shoot(muzzle.X, muzzle.Y, force, angle);
            try { ReplayRecorder.RecordShot(CurrentGame, LivingPlayer, muzzle.X, muzzle.Y, force, angle); } catch { }

            if (LivingPlayer.IsAttacking)
                LivingPlayer.StopAttacking();

            if (Config.EnableDetailedLogs)
            {
                string targetInfo = target == null ? "sem alvo registrado" : $"alvo={target.Name}({target.Id})";
                log.Info($"[BOT MIRROR] {BotName} espelhou dono {OwnerPlayerId}: {targetInfo}, angle={angle}, force={force}, dir={direction}");
            }
        }

        private Living FindMirrorTarget(BotMirrorSnapshot mirror)
        {
            if (mirror == null || CurrentGame == null)
                return null;

            Living target = FindLivingById(mirror.TargetId);
            if (target != null && target.IsLiving)
                return target;

            List<Living> candidates = GetMirrorTargetCandidates();
            if (candidates.Count == 0)
                return null;

            if (mirror.TargetNpcTemplateId > 0)
            {
                List<Living> sameNpc = candidates.Where(l => GetNpcTemplateId(l) == mirror.TargetNpcTemplateId).ToList();
                if (sameNpc.Count > 0)
                    candidates = sameNpc;
            }

            if (mirror.TargetX != 0 || mirror.TargetY != 0)
            {
                return candidates.OrderBy(l => Math.Pow(l.X - mirror.TargetX, 2) + Math.Pow(l.Y - mirror.TargetY, 2)).FirstOrDefault();
            }

            return candidates.OrderBy(GetDistanceTo).FirstOrDefault();
        }

        private List<Living> GetMirrorTargetCandidates()
        {
            Dictionary<int, Living> result = new Dictionary<int, Living>();
            if (CurrentGame == null)
                return new List<Living>();

            SimpleNpc[] npcs = CurrentGame.FindAllNpcLiving();
            if (npcs != null)
            {
                foreach (SimpleNpc npc in npcs)
                {
                    if (npc != null && npc.IsLiving && !result.ContainsKey(npc.Id))
                        result.Add(npc.Id, npc);
                }
            }

            List<Living> bosses = CurrentGame.FindAllTurnBossLiving();
            if (bosses != null)
            {
                foreach (Living boss in bosses)
                {
                    if (boss != null && boss.IsLiving && !result.ContainsKey(boss.Id))
                        result.Add(boss.Id, boss);
                }
            }

            List<SimpleBoss> allBosses = CurrentGame.FindAllTurnBoss();
            if (allBosses != null)
            {
                foreach (SimpleBoss boss in allBosses)
                {
                    if (boss != null && boss.IsLiving && !result.ContainsKey(boss.Id))
                        result.Add(boss.Id, boss);
                }
            }

            foreach (Player player in CurrentGame.GetAllFightPlayers())
            {
                if (player != null && player.IsLiving && LivingPlayer != null && player.Team != LivingPlayer.Team && !result.ContainsKey(player.Id))
                    result.Add(player.Id, player);
            }

            return result.Values.ToList();
        }

        private int GetNpcTemplateId(Living living)
        {
            if (living is SimpleNpc npc && npc.NpcInfo != null)
                return npc.NpcInfo.ID;
            if (living is SimpleBoss boss && boss.NpcInfo != null)
                return boss.NpcInfo.ID;
            return 0;
        }

        /// <summary>Executa o tiro calculado</summary>
        private void ExecuteShoot(BotAction action, int delay)
        {
            if (LivingPlayer == null) return;

            // Ajustar direção
            if (action.Direction != LivingPlayer.Direction)
                LivingPlayer.ChangeDirection(action.Direction, delay);

            // Se tiver força para usar itens antes do tiro
            if (Role == eBotRole.Attacker && BotConfig.Instance.BotDamageMultiplier > 1.0)
            {
                // Usar itens de dano (multi shot)
                UseItemSafe(10001, "multi shot");
            }

            // Executar o tiro
            var target = FindLivingById(action.TargetId);
            if (target != null)
            {
                // O servidor (Living.ShootImp) espera (x,y) = o ponto de onde o tiro SAI (a posição
                // do atirador), não a posição do alvo — era isso que fazia a bola nascer em cima do
                // inimigo em vez de percorrer o trajeto, "bugando" o acerto visualmente. O cliente
                // real manda GamePlayer.shootPoint() (posição do atirador) como x,y.
                //
                // action.Angle já vem no formato "cru" que o servidor espera (BotTrajectory.SolveShot
                // usa a mesma fórmula de Living.GetShootForceAndAngle/ComputeVx/ComputeVy), então não
                // precisa de nenhuma conversão de ângulo aqui.
                //
                // Mesmo offset de cano usado no cálculo (BotTrajectory.GetMuzzlePoint) - sem isso
                // a bola nascia quase em cima do pé do atirador (Y quase no chão) e colidia com o
                // terreno a poucos pixels de distância em qualquer tiro, então o bot nunca alcançava
                // o alvo de verdade e parecia "se acertar"/atirar em si mesmo.
                var muzzle = BotTrajectory.GetMuzzlePoint(LivingPlayer, action.Direction);

                LivingPlayer.PrepareShoot(1); // speedTime padrão
                LivingPlayer.Shoot(muzzle.X, muzzle.Y, action.Force, action.Angle);
                // Gravar para replay (anti-cheat)
                try { ReplayRecorder.RecordShot(CurrentGame, LivingPlayer, muzzle.X, muzzle.Y, action.Force, action.Angle); } catch { }
                if (action.TargetId > 0)
                {
                    try
                    {
                        Living t = FindLivingById(action.TargetId);
                        if (t != null) ReplayRecorder.RecordTarget(CurrentGame, LivingPlayer, t);
                    }
                    catch { }
                }
            }

            // Finalizar turno (Shoot já chama StopAttacking automaticamente quando shootCount chega a 0)
            if (LivingPlayer.IsAttacking)
            {
                LivingPlayer.StopAttacking();
            }

            if (Config.EnableDetailedLogs)
            {
                log.Info($"[BOT AIM] {BotName} shot: angle={action.Angle}, force={action.Force}, dir={action.Direction}");
            }
        }

        /// <summary>Cura o alvo diretamente (o sistema de itens do jogo só cura quem usa o item, nunca um aliado escolhido)</summary>
        private void ExecuteHeal(BotAction action)
        {
            Player target = FindPlayerById(action.TargetId) ?? LivingPlayer;
            if (target == null || !target.IsLiving) return;

            int healAmount = (int)(target.MaxBlood * Config.HealAmountPercent);
            if (healAmount < 1) healAmount = 1;
            target.AddBlood(healAmount);

            if (Config.EnableDetailedLogs)
                log.Info($"[BOT HEAL] {BotName} curou {target.PlayerDetail?.PlayerCharacter?.NickName ?? target.Name} em {healAmount} HP.");
        }

        /// <summary>Congela o alvo usando o efeito real do jogo (expira sozinho após algumas rodadas)</summary>
        private void ExecuteIce(BotAction action)
        {
            Living target = FindLivingById(action.TargetId);
            if (target == null || !target.IsLiving || target.IsFrost) return;

            new IceFronzeEffect(Config.IceDurationTurns).Start(target);

            if (Config.EnableDetailedLogs)
                log.Info($"[BOT ICE] {BotName} congelou {target.Name}.");
        }

        /// <summary>Aplica escudo (redução de dano) no alvo, ou no grupo inteiro quando não há alvo específico</summary>
        private void ExecuteShield(BotAction action)
        {
            if (action.TargetId > 0)
            {
                Player target = FindPlayerById(action.TargetId);
                if (target != null && target.IsLiving)
                    ApplyShield(target);
                return;
            }

            if (OwnerPlayer != null && OwnerPlayer.IsLiving)
                ApplyShield(OwnerPlayer);

            foreach (var ally in Allies.Where(a => a.IsLiving))
                ApplyShield(ally);
        }

        private void ApplyShield(Player target)
        {
            new AddGuardEquipEffect(Config.ShieldDamageReduction, Config.ShieldDurationTurns, false).Start(target);

            if (Config.EnableDetailedLogs)
                log.Info($"[BOT SHIELD] {BotName} protegeu {target.PlayerDetail?.PlayerCharacter?.NickName ?? target.Name}.");
        }

        /// <summary>Aplica o buff de força diretamente no alvo escolhido (owner ou o próprio bot)</summary>
        private void ExecuteStrength(BotAction action)
        {
            Player target = FindPlayerById(action.TargetId) ?? LivingPlayer;
            if (target == null || !target.IsLiving) return;

            target.AddDander(Config.StrengthDanderAmount);
        }

        /// <summary>Encontra um jogador (aliado/dono) pelo ID na batalha atual</summary>
        private Player FindPlayerById(int id)
        {
            return CurrentGame?.GetAllFightPlayers().FirstOrDefault(p => p.Id == id);
        }

        /// <summary>Finaliza o turno do bot</summary>
        private void FinalizeTurn()
        {
            try
            {
                if (LivingPlayer != null && LivingPlayer.IsAttacking)
                {
                    LivingPlayer.StopAttacking();
                }

                State = eBotState.Waiting;
            }
            catch (Exception ex)
            {
                log.Error($"[BOT BRAIN] FinalizeTurn error: {ex.Message}");
            }
        }

        /// <summary>Usa um item com segurança (null-check no template)</summary>
        private void UseItemSafe(int templateId, string itemName)
        {
            try
            {
                var item = ItemMgr.FindItemTemplate(templateId);
                if (item != null)
                {
                    LivingPlayer?.UseItem(item);
                }
                else if (Config.EnableDetailedLogs)
                {
                    log.Warn($"[BOT] Item template {templateId} ({itemName}) não encontrado para bot {BotName}");
                }
            }
            catch (Exception ex)
            {
                log.Error($"[BOT] Erro ao usar item {templateId} ({itemName}): {ex.Message}");
            }
        }

        /// <summary>Encontra um living pelo ID na batalha atual</summary>
        private Living FindLivingById(int id)
        {
            if (CurrentGame == null) return null;

            // Procurar em todas as listas
            var npcs = CurrentGame.FindAllNpcLiving();
            foreach (var n in npcs)
            {
                if (n.Id == id) return n;
            }

            foreach (var p in CurrentGame.GetAllFightPlayers())
            {
                if (p.Id == id) return p;
            }

            foreach (var t in CurrentGame.TurnQueue)
            {
                if (t.Id == id) return t;
            }

            return null;
        }
    }
}
