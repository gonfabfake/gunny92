using Game.Base.Packets;
using Game.Logic;
using Game.Server.GameObjects;
using Game.Server.Managers;
using Game.Server.Managers.EliteGame;
using log4net;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Game.Server.Rooms
{
    public class CreateRoomAction : IAction
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly object m_championReservationLock = new object();
        private static readonly HashSet<int> m_championReservations = new HashSet<int>();

        private GamePlayer m_player;

        private string m_name;

        private string m_password;

        private eRoomType m_roomType;

        private byte m_timeType;

        private Random rand;

        public CreateRoomAction(GamePlayer player, String name, String password, eRoomType roomType, byte timeType)
        {
            m_player = player;
            m_name = name;
            m_password = password;
            m_roomType = roomType;
            m_timeType = timeType;
            rand = new Random();
        }

        public void Execute()
        {
            // Defesa em profundidade: pedidos legados de GAME_ROOM_CREATE não podem
            // contornar as validações do handler Elite (nem abrir Champion duplicado).
            if (m_roomType == eRoomType.EliteGameScore || m_roomType == eRoomType.EliteGameChampion)
            {
                if (!EliteGameMgr.CanCreateEliteRoom(m_player, m_roomType))
                {
                    m_player?.SendMessage("[ELITE] Sala indisponível: aguarde a janela/rodada correta do torneio.");
                    return;
                }

                if (m_player?.CurrentRoom != null &&
                    m_player.CurrentRoom.RoomType == m_roomType)
                {
                    m_player.SendMessage("[ELITE] Você já está em uma sala deste tipo.");
                    return;
                }
            }

            bool championReserved = false;
            int championPlayerId = 0;
            if (m_roomType == eRoomType.EliteGameChampion)
            {
                if (m_player == null || m_player.PlayerCharacter == null)
                {
                    return;
                }

                championPlayerId = m_player.PlayerCharacter.ID;
                lock (m_championReservationLock)
                {
                    if (m_championReservations.Contains(championPlayerId) ||
                        (m_player.CurrentRoom != null && m_player.CurrentRoom.RoomType == eRoomType.EliteGameChampion))
                    {
                        return;
                    }

                    m_championReservations.Add(championPlayerId);
                    championReserved = true;
                }
            }

            try
            {
            if (m_roomType == eRoomType.EliteGameScore || m_roomType == eRoomType.EliteGameChampion)
            {
                log.Info($"[ELITE ROOM] Create requested player={m_player?.PlayerCharacter?.NickName} id={m_player?.PlayerCharacter?.ID} active={m_player?.IsActive} currentRoom={(m_player?.CurrentRoom == null ? "null" : m_player.CurrentRoom.RoomId.ToString())} type={m_roomType} time={m_timeType}");
            }

            if (m_player.CurrentRoom != null)
            {
                m_player.CurrentRoom.RemovePlayerUnsafe(m_player);
            }
            if (m_player.IsActive == false)
            {
                if (m_roomType == eRoomType.EliteGameScore || m_roomType == eRoomType.EliteGameChampion)
                {
                    log.Warn($"[ELITE ROOM] Create aborted because player inactive. player={m_player?.PlayerCharacter?.NickName}");
                }
                return;
            }
            BaseRoom[] rooms = RoomMgr.Rooms;
            BaseRoom room = null;
            int roomId = rand.Next(rooms.Length);
            for (int i = 0; i < rooms.Length; i++)
            {
                if (!rooms[roomId].IsUsing)
                {
                    room = rooms[roomId];
                    break;
                }
                roomId = rand.Next(rooms.Length);
            }

            if (room != null)
            {
                RoomMgr.WaitingRoom.RemovePlayer(m_player);
                room.Start();
                if (m_roomType == eRoomType.Dungeon)
                {
                    room.HardLevel = eHardLevel.Normal;
                    room.LevelLimits = (int)room.GetLevelLimit(m_player);
                    room.isOpenBoss = false;
                    room.currentFloor = 0;
                }

                if(WorldMgr.IsLeagueOpen)
                {
                    room.isWithinLeageTime = true;
                }

                room.UpdateRoom(m_name, m_password, m_roomType, m_timeType, 0);
                if (m_roomType == eRoomType.EliteGameScore || m_roomType == eRoomType.EliteGameChampion)
                {
                    m_player.Out.SendEliteGameStartRoom();
                }
                m_player.Out.SendRoomCreate(room);
                bool added = room.AddPlayerUnsafe(m_player);
                RoomMgr.WaitingRoom.SendUpdateCurrentRoom(room);
                if (m_roomType == eRoomType.EliteGameScore || m_roomType == eRoomType.EliteGameChampion)
                {
                    log.Info($"[ELITE ROOM] Created roomId={room.RoomId} type={room.RoomType} added={added} player={m_player.PlayerCharacter.NickName} currentRoom={(m_player.CurrentRoom == null ? "null" : m_player.CurrentRoom.RoomId.ToString())}");
                    if (!added)
                    {
                        m_player.SendMessage("[ELITE] Falha ao entrar na sala criada. Tente @elite room novamente.");
                    }
                }
            }
            else if (m_roomType == eRoomType.EliteGameScore || m_roomType == eRoomType.EliteGameChampion)
            {
                log.Error($"[ELITE ROOM] No free room slot for player={m_player?.PlayerCharacter?.NickName} type={m_roomType}");
                m_player.SendMessage("[ELITE] Não há salas livres no servidor. Feche salas antigas e tente novamente.");
            }
            }
            finally
            {
                if (championReserved)
                {
                    lock (m_championReservationLock)
                    {
                        m_championReservations.Remove(championPlayerId);
                    }
                }
            }
        }
    }
}
