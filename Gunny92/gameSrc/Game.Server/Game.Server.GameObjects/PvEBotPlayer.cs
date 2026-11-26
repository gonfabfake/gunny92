using System;
using System.Collections.Generic;
using Bussiness;
using Bussiness.Managers;
using Game.Base.Packets;
using Game.Logic;
using Game.Logic.Phy.Object;
using Game.Logic.PvEBot;
using Game.Server.Managers;
using Game.Server.Rooms;
using log4net;
using SqlDataProvider.Data;
using System.Reflection;

namespace Game.Server.GameObjects
{
    /// <summary>
    /// Representa um bot PVE controlado pelo servidor.
    /// Extende RobotGamePlayer para funcionar como um jogador virtual na sala.
    /// </summary>
    internal class PvEBotPlayer : RobotGamePlayer, IBotPlayer
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>Jogador real que chamou este bot</summary>
        public GamePlayer OwnerPlayer { get; private set; }

        /// <summary>Papel do bot na batalha</summary>
        public eBotRole BotRole { get; set; } = eBotRole.Attacker;

        /// <summary>Cérebro de IA deste bot</summary>
        public BotBrain Brain { get; private set; }

        /// <summary>Timestamp de criação</summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>Indica se o bot está ativo e na batalha</summary>
        public bool IsInBattle { get; set; } = false;

        public PvEBotPlayer(int playerId, PlayerInfo info, GamePlayer owner, eBotRole role)
            : base(playerId, info)
        {
            // owner pode ser null em partidas de teste (bot vs bot / replay test), onde não há jogador real
            OwnerPlayer = owner;
            BotRole = role;
            CreatedAt = DateTime.Now;

            // Configurar PacketLib customizado que roteia pacotes via sala
            SetPacketLib(new PvEBotPacketLib(this));

            // Inicializar cérebro de IA
            string botName = info?.NickName ?? $"Bot_{playerId}";
            Brain = new BotBrain(playerId, botName, role)
            {
                OwnerPlayerId = (owner != null && owner.PlayerCharacter != null) ? owner.PlayerCharacter.ID : playerId
            };

            log.Info($"[BOT] PvEBotPlayer criado: {botName} (ID={playerId}), dono={(owner != null ? owner.PlayerCharacter?.NickName : "NENHUM (teste)")} , papel={role}");
        }

        /// <summary>
        /// No-op de propósito. BaseGame.SendToAll/BaseRoom.SendToAll já percorrem TODOS os
        /// jogadores da sala/luta (bot incluído) e chamam PlayerDetail.SendTCP em cada um - o host
        /// (jogador real) já recebe o pacote pela PRÓPRIA entrada dele nesse loop. A versão antiga
        /// desse método reencaminhava o mesmo pacote pro host de novo (room.SendToHost) sempre que
        /// o motor mandava algo pro bot, fazendo o host receber CADA pacote de broadcast em
        /// duplicidade (tiro, cura, troca de turno, virar carta, ...) - por isso ataques, curas e a
        /// tela de recompensa apareciam "duplicados"/travados só quando havia bot na sala.
        /// </summary>
        public override void SendTCP(GSPacketIn pkg)
        {
        }

        /// <summary>
        /// Configura os atributos do bot baseados no jogador dono.
        /// Copia apenas os valores efetivos, não itens/inventário.
        /// Equipa arma para que o bot entre na fila de turnos.
        /// </summary>
        public void SetBotAttributes(PlayerInfo ownerInfo)
        {
            if (ownerInfo == null || PlayerCharacter == null) return;

            double attrMult = BotConfig.Instance.BotAttributeMultiplier;
            double healthMult = BotConfig.Instance.BotHealthMultiplier;
            double damageMult = BotConfig.Instance.BotDamageMultiplier;
            double defenseMult = BotConfig.Instance.BotDefenseMultiplier;

            PlayerCharacter.Attack = (int)(ownerInfo.Attack * attrMult);
            PlayerCharacter.Defence = (int)(ownerInfo.Defence * defenseMult);
            PlayerCharacter.Agility = (int)(ownerInfo.Agility * attrMult);
            PlayerCharacter.Luck = (int)(ownerInfo.Luck * attrMult);
            PlayerCharacter.hp = (int)(ownerInfo.hp * healthMult);
            PlayerCharacter.FightPower = ownerInfo.FightPower;
            PlayerCharacter.Grade = ownerInfo.Grade;
            PlayerCharacter.Repute = ownerInfo.Repute;

            // Copiar aparência visual
            PlayerCharacter.Style = ownerInfo.Style;
            PlayerCharacter.Colors = ownerInfo.Colors;
            PlayerCharacter.Skin = ownerInfo.Skin;
            PlayerCharacter.Hide = ownerInfo.Hide;

            // Copiar o pet equipado do dono para que skills de pet espelhadas existam no Player
            // físico do bot quando a batalha for criada.
            if (OwnerPlayer?.Pet != null)
            {
                UpdatePet(OwnerPlayer.Pet);
            }

            // Equipar arma do dono para o bot poder entrar na fila de turno.
            // Equip() nunca lança exceção agora (retorna false em caso de falha), mas mesmo
            // assim garantimos aqui que o bot NUNCA fique sem MainWeapon: um bot sem arma
            // derruba a sala inteira quando a batalha começa (NullReferenceException em
            // Player.Reset -> m_weapon.TemplateID), então sempre há um fallback final.
            bool equipped = false;
            try
            {
                ItemInfo ownerWeapon = OwnerPlayer?.MainWeapon;
                if (ownerWeapon != null && ownerWeapon.TemplateID > 0)
                {
                    equipped = Equip(ownerWeapon.TemplateID, ownerWeapon.StrengthenLevel, 0);
                }

                if (!equipped)
                {
                    // Extrair template da arma do style string ou usar padrão
                    int weaponTemplateId = ExtractWeaponFromStyle(ownerInfo.Style);
                    if (weaponTemplateId > 0)
                        equipped = Equip(weaponTemplateId, 0, 0);
                }

                // Copiar também a arma secundária do dono quando existir, para o modo espelho
                // conseguir repetir o uso de escudo/cura secundária no turno do bot.
                ItemInfo ownerSecondWeapon = OwnerPlayer?.SecondWeapon;
                if (ownerSecondWeapon != null && ownerSecondWeapon.TemplateID > 0)
                {
                    Equip(ownerSecondWeapon.TemplateID, ownerSecondWeapon.StrengthenLevel, 0);
                }
            }
            catch (Exception ex)
            {
                log.Warn($"[BOT] Falha ao equipar arma do dono/style para bot {PlayerCharacter?.NickName}: {ex.Message}");
            }

            if (!equipped)
            {
                try
                {
                    equipped = Equip(11001, 0, 0); // Arma padrão
                }
                catch (Exception ex)
                {
                    log.Error($"[BOT] Falha ao equipar arma padrão (11001) para bot {PlayerCharacter?.NickName}: {ex.Message}");
                }
            }

            if (!equipped || MainWeapon == null)
            {
                log.Error($"[BOT] Bot {PlayerCharacter?.NickName} ficou SEM ARMA equipada. Ele será removido da sala para não travar a batalha.");
            }

            log.Info($"[BOT SYSTEM] Atributos do bot {PlayerCharacter.NickName} copiados do jogador ID {ownerInfo.ID}.");
        }

        /// <summary>
        /// Quando o bot recebe o turno, ativa o cérebro de IA.
        /// Chamado pelo sistema de batalha.
        /// </summary>
        public void OnBotTurn()
        {
            if (Brain == null) return;

            // NÃO re-buscar o Player de física aqui. PVEGame.FindPlayer(id) procura na tabela
            // m_players, que é indexada pelo ID FÍSICO da luta (Player.Id, um contador interno tipo
            // 1,2,3...), não pelo PlayerCharacter.ID do bot (um ID negativo tipo -1000). Chamar
            // FindPlayer(PlayerCharacter.ID) sempre retornava null e sobrescrevia o Brain.LivingPlayer
            // correto (já setado pelo hook de BeginAttacking em PVEGame.cs) com null - por isso o bot
            // recebia o turno mas nunca chegava a jogar: a condição abaixo falhava sempre e
            // Brain.OnTurn() nunca era chamado. Quem registra o hook já passa o Player certo; aqui só
            // atualizamos a referência do jogo.
            var game = CurrentRoom?.Game as PVEGame;
            if (game != null)
            {
                Brain.CurrentGame = game;
            }

            if (Brain.LivingPlayer != null && Brain.LivingPlayer.IsLiving)
            {
                Brain.OnTurn();
            }
        }

        /// <summary>Limpa recursos do bot quando a batalha termina</summary>
        public void Cleanup()
        {
            try
            {
                IsInBattle = false;

                if (Brain != null)
                {
                    Brain.CurrentGame = null;
                    Brain.LivingPlayer = null;
                }

                log.Info($"[BOT SYSTEM] Bot {PlayerCharacter?.NickName} limpou recursos.");
            }
            catch (Exception ex)
            {
                log.Error($"[BOT SYSTEM] Erro ao limpar bot {PlayerCharacter?.NickName}: {ex.Message}");
            }
        }

        /// <summary>Extrai o template ID da arma do style string (ex: "11001|0|0|0|...")</summary>
        private int ExtractWeaponFromStyle(string style)
        {
            if (string.IsNullOrEmpty(style)) return 0;
            try
            {
                string[] parts = style.Split('|');
                if (parts.Length > 0 && int.TryParse(parts[0], out int result))
                    return result;
            }
            catch { }
            return 0;
        }

        // Implementação explícita de IBotPlayer
        int IBotPlayer.BotId => PlayerCharacter?.ID ?? 0;
        string IBotPlayer.BotName => PlayerCharacter?.NickName ?? "Bot";
        int IBotPlayer.OwnerPlayerId => OwnerPlayer?.PlayerCharacter.ID ?? 0;

        public override string ToString()
        {
            return $"[PvEBotPlayer: {PlayerCharacter?.NickName}, ID={PlayerCharacter?.ID}, Role={BotRole}]";
        }
    }
}
