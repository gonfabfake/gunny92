using Game.Base.Packets;
using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using Game.Logic;
using Game.Server.Managers.EliteGame;
using Game.Server.Rooms;

namespace Game.Server.Packets.Client
{
    [PacketHandler((int)ePackageType.ELITEGAME, "添加拍卖")]
    public class EliteGameHandler : IPacketHandler
    {
        private static Dictionary<int, Dictionary<int, PlayerEliteGameInfo>> m_elitePlayersList = new Dictionary<int, Dictionary<int, PlayerEliteGameInfo>>();
        public int HandlePacket(GameClient client, GSPacketIn packet)
        {
            byte cmd = packet.ReadByte();
            DateTime now = DateTime.Now;

            Console.WriteLine("//Elitegame CMD: " + (EliteGamePackageType)cmd);
            GSPacketIn pkg = null;
            switch (cmd)
            {
                case (int)EliteGamePackageType.ELITE_MATCH_TYPE:
                    {
                        pkg = new GSPacketIn((int)ePackageType.ELITEGAME);
                        pkg.WriteByte((byte)EliteGamePackageType.ELITE_MATCH_TYPE);
                        if (EliteGameMgr.IsEligibleGrade(client.Player))
                        {
                            int mode = EliteGameMgr.EliteGameMode;
                            // Envia o modo real configurado para o evento; a criação da sala fechada é validada posteriormente.
                            Console.WriteLine("EliteGameMode = {0}", mode);
                            pkg.WriteInt(mode);// 0: close | 5: score | 10: champion
                        }
                        else
                        {
                            pkg.WriteInt(0);
                        }
                        client.Out.SendTCP(pkg);
                    }
                    break;

                case (int)EliteGamePackageType.ELITE_MATCH_PLAYER_RANK:
                    {
                        pkg = new GSPacketIn((int)ePackageType.ELITEGAME);
                        pkg.WriteByte((byte)EliteGamePackageType.ELITE_MATCH_PLAYER_RANK);
                        pkg.WriteInt(client.Player.PlayerCharacter.EliteRank);
                        pkg.WriteInt(client.Player.PlayerCharacter.EliteScore);
                        client.Out.SendTCP(pkg);
                    }
                    break;

                case (int)EliteGamePackageType.ELITE_MATCH_RANK_DETAIL:
                    {
                        int groupType = packet.ReadInt();
                        List<PlayerEliteGameInfo> champs = new List<PlayerEliteGameInfo>();
                        if (groupType != 1 && groupType != 2)
                        {
                            client.Player.SendMessage("[ELITE] Grupo inválido.");
                            break;
                        }
                        try
                        {
                            Dictionary<int, PlayerEliteGameInfo> source = EliteGameMgr.EliteGameChampionPlayersList(groupType);
                            if (source != null)
                            {
                                champs = source.Values.
                                    Where(a => a != null && a.GroupType == groupType &&
                                        a.UserID > 0 && a.Rank > 0 && a.Rank < 17 &&
                                        ((groupType == 1 && a.Grade >= EliteGameMgr.MinEliteGrade && a.Grade <= 40) ||
                                         (groupType == 2 && a.Grade >= 41 && a.Grade <= EliteGameMgr.MaxEliteGrade))).
                                    OrderBy(a => a.Rank).
                                    ToList();
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Elite rank detail error: " + ex.Message);
                        }

                        pkg = new GSPacketIn((int)ePackageType.ELITEGAME);
                        pkg.WriteByte((byte)EliteGamePackageType.ELITE_MATCH_RANK_DETAIL);
                        pkg.WriteInt(groupType);
                        pkg.WriteInt(champs.Count);

                        foreach (PlayerEliteGameInfo pinfo in champs)
                        {
                            pkg.WriteInt(pinfo.UserID);
                            pkg.WriteString(pinfo.NickName);
                            pkg.WriteInt(pinfo.Rank);
                            pkg.WriteInt(pinfo.Status);
                            pkg.WriteInt(pinfo.Winer);
                        }

                        client.Out.SendTCP(pkg);

                    }
                    break;

                case (int)EliteGamePackageType.ELITE_MATCH_RANK_START:
                    {
                        if (EliteGameMgr.IsEligibleGrade(client.Player))
                        {
                            if (EnsureEliteOpenAndCreateRoom(client))
                            {
                                client.Out.SendEliteGameStartRoom();
                            }
                        }
                        else
                        {
                            client.Player.SendMessage("[ELITE] Nível permitido: 20 a 100.");
                        }
                    }
                    break;
            }

            return 0;
        }

        private static bool EnsureEliteOpenAndCreateRoom(GameClient client)
        {
            try
            {
                if (client == null || client.Player == null)
                {
                    return false;
                }

                eRoomType roomType;
                string roomName;
                if (EliteGameMgr.EliteGameMode == (int)EliteGameModeType.CHAMPION_TIME)
                {
                    roomType = eRoomType.EliteGameChampion;
                    roomName = "Elite Champion";
                }
                else
                {
                    roomType = eRoomType.EliteGameScore;
                    roomName = "Elite Score";
                }

                if (!EliteGameMgr.CanCreateEliteRoom(client.Player, roomType))
                {
                    client.Player.SendMessage("[ELITE] Sala indisponível: aguarde a janela/rodada correta do torneio.");
                    return false;
                }

                if (client.Player.CurrentRoom != null && client.Player.CurrentRoom.RoomType == roomType)
                {
                    client.Player.SendMessage("[ELITE] Você já está em uma sala " + roomName + ".");
                    return false;
                }

                client.Player.SendMessage("[ELITE] Criando sala " + roomName + " pelo botão do torneio.");
                RoomMgr.CreateRoom(client.Player, roomName, string.Empty, roomType, 2);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ELITE] EnsureEliteOpenAndCreateRoom error: " + ex);
                client.Player?.SendMessage("[ELITE] Erro ao criar sala: " + ex.Message);
                return false;
            }
        }
    }
}

