using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace Game.Logic.PvEBot
{
    /// <summary>Configuração central do sistema de bots PVE</summary>
    public class BotConfig
    {
        public bool Enabled { get; set; } = true;

        public bool AllowOnlyRoomLeader { get; set; } = true;

        public bool AllowDuringBattle { get; set; } = false;

        public int MaximumBotsPerRoom { get; set; } = 3;

        public double BotAttributeMultiplier { get; set; } = 1.0;

        public double BotHealthMultiplier { get; set; } = 1.0;

        public double BotDamageMultiplier { get; set; } = 1.0;

        public double BotDefenseMultiplier { get; set; } = 1.0;

        public bool FriendlyFireProtection { get; set; } = true;

        public double AutoHealThreshold { get; set; } = 0.70;

        public double CriticalHealThreshold { get; set; } = 0.30;

        public double ProtectPlayerThreshold { get; set; } = 0.50;

        // Desligado por padrão: gelo é uma mecânica específica de certas instâncias (ex: Arena do
        // Guerreiro, Redemoinho Espacial), não uma ação genérica de "não achei o que fazer". Um
        // script de missão que realmente precise disso deve ligar via IBotStrategy.GetSpecialAction,
        // não pelo fallback genérico em BotBrain.TryIce().
        public bool EnableIceSkill { get; set; } = false;

        public bool EnableShieldSkill { get; set; } = true;

        public bool EnableHealSkill { get; set; } = true;

        public bool EnableStrengthSkill { get; set; } = true;

        // Ressurreição em batalha não é suportada pelo motor de jogo atual; mantido desligado.
        public bool EnableResurrectionSkill { get; set; } = false;

        public bool ContinueAfterOwnerDeath { get; set; } = true;

        // Quando ativo, o bot tenta repetir a última jogada do dono: itens usados, pet/arma
        // secundária e o mesmo alvo atacado. Se não houver jogada do dono ainda, cai na IA normal.
        public bool EnableMirrorOwnerActions { get; set; } = true;

        // Mantém ângulo/força/direção do disparo original do dono. Assim o bot executa a mesma
        // entrada de ataque do jogador real, em vez de escolher outra mira pela IA.
        public bool MirrorOwnerShotPowerAngle { get; set; } = true;

        // Rede de segurança: se por algum motivo o ID do dono não bater, usa a última jogada real
        // registrada na sala para não cair na IA comum.
        public bool MirrorFallbackToLastRoomAction { get; set; } = true;

        // Percentual do HP máximo restaurado por uso de cura
        public double HealAmountPercent { get; set; } = 0.35;

        // Redução de dano (flat) aplicada pelo escudo
        public int ShieldDamageReduction { get; set; } = 20;

        // Duração do escudo em turnos próprios do alvo
        public int ShieldDurationTurns { get; set; } = 2;

        // Duração do congelamento em turnos próprios do alvo
        public int IceDurationTurns { get; set; } = 1;

        // Quantidade de "Dander" (medidor de habilidade especial) adicionada pelo buff de força
        public int StrengthDanderAmount { get; set; } = 40;

        public int MinimumActionDelayMilliseconds { get; set; } = 700;

        public int MaximumActionDelayMilliseconds { get; set; } = 1500;

        public bool EnableDetailedLogs { get; set; } = true;

        public int BotDecisionTimeoutMilliseconds { get; set; } = 3000;

        public bool AllowFriendlyDamageWhenNecessary { get; set; } = false;

        // IDs reservados para bots (negativos para não conflitar com players reais)
        public int BotIdStartRange { get; set; } = -1000;

        public int BotIdEndRange { get; set; } = -9999;

        // ---- Autoplay tracker (compartilhado entre Game.Logic e Game.Server) ----
        private static readonly Dictionary<int, bool> _autoplayRooms = new Dictionary<int, bool>();
        private static readonly object _autoplayLock = new object();

        /// <summary>Ativa/desativa autoplay em uma sala</summary>
        public static bool ToggleAutoplayRoom(int roomId)
        {
            lock (_autoplayLock)
            {
                bool current = _autoplayRooms.ContainsKey(roomId) && _autoplayRooms[roomId];
                _autoplayRooms[roomId] = !current;
                return _autoplayRooms[roomId];
            }
        }

        /// <summary>Verifica se autoplay está ativo numa sala</summary>
        public static bool IsAutoplayRoom(int roomId)
        {
            lock (_autoplayLock)
            {
                return _autoplayRooms.ContainsKey(roomId) && _autoplayRooms[roomId];
            }
        }

        /// <summary>Remove autoplay de uma sala</summary>
        public static void RemoveAutoplayRoom(int roomId)
        {
            lock (_autoplayLock)
            {
                _autoplayRooms.Remove(roomId);
            }
        }

        private static BotConfig _instance;
        private static readonly object _lock = new object();

        public static BotConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = LoadConfig();
                        }
                    }
                }
                return _instance;
            }
        }

        private static BotConfig LoadConfig()
        {
            try
            {
                string configPath = "config/botconfig.json";
                if (File.Exists(configPath))
                {
                    string json = File.ReadAllText(configPath);
                    return JsonConvert.DeserializeObject<BotConfig>(json) ?? new BotConfig();
                }
            }
            catch (System.Exception ex)
            {
                BaseGame.log?.Error("[BOT CONFIG] Failed to load config: " + ex.Message);
            }
            return new BotConfig();
        }

        public void Save()
        {
            try
            {
                string dir = "config";
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                string json = JsonConvert.SerializeObject(this, Formatting.Indented);
                File.WriteAllText(Path.Combine(dir, "botconfig.json"), json);
            }
            catch (System.Exception ex)
            {
                BaseGame.log?.Error("[BOT CONFIG] Failed to save config: " + ex.Message);
            }
        }
    }
}
