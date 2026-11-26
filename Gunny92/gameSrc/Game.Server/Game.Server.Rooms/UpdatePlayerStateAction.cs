using Game.Server.GameObjects;
using log4net;
using System.Reflection;

namespace Game.Server.Rooms
{
    public class UpdatePlayerStateAction : IAction
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private GamePlayer m_player;

        private BaseRoom m_room;

        private byte m_state;

        public UpdatePlayerStateAction(GamePlayer player, BaseRoom room, byte state)
        {
            m_player = player;
            m_state = state;
            m_room = room;
        }

        public void Execute()
        {
            if (m_player is Game.Server.GameObjects.RobotGamePlayer)
            {
                log.Info($"[BOT PVE] UpdatePlayerStateAction.Execute para bot {m_player.PlayerCharacter?.NickName}: state={m_state}, CurrentRoom={m_player.CurrentRoom?.RoomId}, m_room={m_room?.RoomId}.");
            }

            if (m_player.CurrentRoom != null && m_room != null)
            {
                if (m_player.CurrentRoom.RoomId == m_room.RoomId)
                {
                    m_room.UpdatePlayerState(m_player, m_state, true);
                }
            }
        }
    }
}