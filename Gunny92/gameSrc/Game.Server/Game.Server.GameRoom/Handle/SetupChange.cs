using Game.Base.Packets;
using Game.Logic;
using Game.Server.GameObjects;
using Game.Server.Managers.EliteGame;
using Game.Server.Packets;
using Game.Server.Rooms;
using SqlDataProvider.Data;
using System;

namespace Game.Server.GameRoom.Handle
{
    [GameRoomHandleAttbute((byte)eRoomPackageType.GAME_ROOM_SETUP_CHANGE)]
    public class SetupChange : IGameRoomCommandHadler
    {
        public bool CommandHandler(GamePlayer Player, GSPacketIn packet)
        {
            if (Player.CurrentRoom != null && Player == Player.CurrentRoom.Host && !Player.CurrentRoom.IsPlaying)
            {
                int mapId = packet.ReadInt();
                eRoomType roomType = (eRoomType)packet.ReadByte();
                bool isOpenBoss = packet.ReadBoolean(); //_loc12_.writeBoolean(param3);
                string pic = "";
                string roomPass = packet.ReadString();
                string roomName = packet.ReadString();
                byte timeType = packet.ReadByte();
                eHardLevel hardLevel = (eHardLevel)packet.ReadByte();
                int levelLimits = packet.ReadInt();
                bool isCrossZone = packet.ReadBoolean();
                int mapId2 = packet.ReadInt();//_loc12_.writeInt(param10);
                bool isElite = roomType == eRoomType.EliteGameScore || roomType == eRoomType.EliteGameChampion;
                if (isElite && Player.CurrentRoom.RoomType != eRoomType.EliteGameScore &&
                    Player.CurrentRoom.RoomType != eRoomType.EliteGameChampion &&
                    Player.CurrentRoom.PlayerCount > 0)
                {
                    Player.SendMessage("[ELITE] Não é possível converter uma sala comum ocupada em sala Elite.");
                    return false;
                }
                if (isElite && !EliteGameMgr.IsEligibleGrade(Player))
                {
                    Player.SendMessage("[ELITE] Nível permitido: 20 a 100.");
                    return false;
                }
                if (isElite && !EliteGameMgr.CanCreateEliteRoom(Player, roomType))
                {
                    Player.SendMessage("[ELITE] Sala indisponível: aguarde a janela/rodada correta do torneio.");
                    return false;
                }
                if (isElite && (levelLimits < EliteGameMgr.MinEliteGrade || levelLimits > EliteGameMgr.MaxEliteGrade))
                {
                    Player.SendMessage("[ELITE] Limite de nível inválido. Use um valor entre 20 e 100.");
                    return false;
                }
                int currentFloor = isOpenBoss ? PVEGame.OpenLastStageFloor : 1;
                if (mapId == 0 && roomType == eRoomType.Labyrinth)
                {
                    mapId = 401;
                    currentFloor = Player.Labyrinth.currentFloor;
                }
                if (mapId == 10000 && roomType == eRoomType.Dungeon)
                {
                    mapId = mapId2;
                }
                if (roomType == eRoomType.Dungeon && mapId != 10000)
                {
                    PveInfo pve = PveInfoMgr.GetPveInfoById(mapId);
                    if (pve != null && isOpenBoss)
                    {
                        int price = pve.getPrice((int)hardLevel);
                        if (Player.MoneyDirect(price, IsAntiMult: false) && Player.CheckOpenBoss())
                        {
                            var list = Player.CurrentRoom.GetPlayers();
                            Player.SendMessage("Estágio aberto com sucesso.");
                            foreach (GamePlayer gamePlayer in list)
                            {
                                gamePlayer.IsMoAiCuoi = true;
                            }
                        }
                        else
                        {
                            Player.SendMessage("Moedas insuficientes!");
                            return false;
                        }
                    }
                }
                if (isOpenBoss && roomType == eRoomType.Dungeon)
                {
                    currentFloor = PVEGame.OpenLastStageFloor;
                }
                RoomMgr.UpdateRoomGameType(Player.CurrentRoom, roomType, timeType, (eHardLevel)hardLevel, levelLimits, mapId, roomPass, roomName, isCrossZone, isOpenBoss, pic, currentFloor);
            }
            return true;
        }
    }
}
