using Game.Server.GameObjects;
using Game.Server.Managers;

namespace Game.Server.Rooms
{
    public class ExitRoomAction : IAction
    {
        BaseRoom m_room;
        GamePlayer m_player;

        public ExitRoomAction(BaseRoom room, GamePlayer player)
        {
            m_room = room;
            m_player = player;
        }

        public void Execute()
        {
            this.m_player.IsQuanChien = false;
            this.m_player.Place = 0;

            // Quando o dono (jogador real) sai da sala, os bots PVE que ele chamou têm que sair
            // junto. Sem isso eles ficam presos ocupando vaga pra sempre (m_playerCount nunca volta
            // a 0), então BaseRoom.IsEmpty nunca fica true, a sala nunca fecha (m_room.Stop() nunca
            // roda) e a partida/loop daquela sala fica rodando pro sempre com só bots dentro -
            // acumulando salas e bots órfãos e consumindo recursos do servidor à toa.
            if (!(m_player is RobotGamePlayer))
            {
                PvEBotManager.Instance.RemoveBotsFromOwner(m_player);
            }

            m_room.RemovePlayerUnsafe(m_player);
            RoomMgr.WaitingRoom.SendUpdateCurrentRoom(m_room);
            if (m_room.IsEmpty)
            {
                m_room.Stop();
            }
        }
    }
}