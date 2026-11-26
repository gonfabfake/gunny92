using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Game.Base;

namespace GameServerScript.Commands
{
    [CmdAttribute(
        "&version",
        ePrivLevel.Player,
        "Get the version of the GameServer",
        "/version")]
    public class VersionCommandHandler : AbstractCommandHandler, ICommandHandler
    {
        public bool OnCommand(BaseClient client, string[] args)
        {
            DisplayMessage(client, "Version:{0}", Assembly.GetExecutingAssembly().GetName().Version);

            return true;
        }
    }
}
