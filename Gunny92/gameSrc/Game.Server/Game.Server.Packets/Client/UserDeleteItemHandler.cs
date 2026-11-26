using Bussiness;
using Game.Base.Packets;
using Game.Server.GameUtils;
using SqlDataProvider.Data;
using System;

namespace Game.Server.Packets.Client
{
	[PacketHandler((byte)ePackageType.DELETE_GOODS, "删除物品")]
	public class UserDeleteItemHandler : IPacketHandler
	{
		public int HandlePacket(GameClient client, GSPacketIn packet)
		{
			// Protocolo: (bagType, place). Mantém leitura para não desalinhamento de stream.
			eBageType bagType = (eBageType)packet.ReadByte();
			int place = packet.ReadInt();

			if (client?.Player == null)
			{
				return 0;
			}

			if (client.Player.PlayerCharacter.HasBagPassword && client.Player.PlayerCharacter.IsLocked)
			{
				client.Out.SendMessage(eMessageType.GM_NOTICE, LanguageMgr.GetTranslation("Bag.Locked"));
				return 0;
			}

			PlayerInventory bag = client.Player.GetInventory(bagType);
			if (bag == null)
			{
				return 0;
			}

			ItemInfo item = bag.GetItemAt(place);
			if (item == null)
			{
				return 0;
			}

			if (item.UserID != 0 && item.UserID != client.Player.PlayerCharacter.ID)
			{
				client.Out.SendMessage(eMessageType.GM_NOTICE, LanguageMgr.GetTranslation("UserDeleteItemHandler.NotOwner", item.Template?.Name ?? ""));
				return 0;
			}

			bag.BeginChanges();
			try
			{
				if (!bag.RemoveItem(item))
				{
					client.Out.SendMessage(eMessageType.GM_NOTICE, LanguageMgr.GetTranslation("UserDeleteItemHandler.Fail", item.Template?.Name ?? ""));
					return 0;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("UserDeleteItemHandler error: " + ex);
				client.Out.SendMessage(eMessageType.GM_NOTICE, LanguageMgr.GetTranslation("UserDeleteItemHandler.Fail", item.Template?.Name ?? ""));
				return 0;
			}
			finally
			{
				bag.CommitChanges();
			}

			try
			{
				bag.SaveToDatabase();
			}
			catch (Exception ex)
			{
				Console.WriteLine("UserDeleteItemHandler save error: " + ex);
			}

			client.Player.AddLog("DeleteGood", "TemplateID: " + item.TemplateID + "|ItemID: " + item.ItemID + "|Count: " + item.Count + "|Bag: " + bagType + "|Place: " + place);
			return 0;
		}
	}
}
