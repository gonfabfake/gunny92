using Game.Base.Packets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Game.Server.Packets;
using Bussiness;
using SqlDataProvider.Data;
using Game.Server.Managers;
using Bussiness.Managers;

namespace Game.Server.Packets.Client
{
    [PacketHandler(107, "FriendsInviteHandler")]
    public class FriendsInviteHandler : IPacketHandler
    {
        public int HandlePacket(GameClient client, GSPacketIn packet)
        {
            int Type = packet.ReadInt();
            switch (Type)
            {
                case 1:
                    string CheckCode = packet.ReadString();
                    if (client.Player.PlayerCharacter.MyInviteCode == CheckCode)
                    {
                        client.Player.SendMessage("Não pode usar seu próprio código: pegue o código com amigos!");
                    }
                    else
                    {
                        using (PlayerBussiness bussiness = new PlayerBussiness())
                        {
                            PlayerInfo checkPlayer = bussiness.GetUserSingleByInviteCode(CheckCode);
                            if (checkPlayer != null)
                            {
                                if (checkPlayer.MyInviteCode != client.Player.PlayerCharacter.MyInviteCode)
                                {
                                    if (checkPlayer.MyCodeStatus != true)
                                    {
                                        if(checkPlayer.State == 1)
                                        {
                                            client.Player.SendMessage("Jogadores online não podem inserir este código");
                                            return 0;
                                        }    
                                        if (checkPlayer.MyInvitedCount >= 11)
                                        {
                                            client.Player.SendMessage("Este código já foi usado mais de 10 vezes e não pode ser reusado.");
                                        }
                                        else
                                        {
                                            client.Player.PlayerCharacter.MyRewardStatus = true;
                                            Console.WriteLine($"checkPlayer Name: {checkPlayer.UserName}, Code: {checkPlayer.CheckCode}, Count:{checkPlayer.MyInvitedCount}");
                                            checkPlayer.MyCodeStatus = true;
                                            checkPlayer.MyInvitedCount += 1;
                                            var rewards = AwardMgr.FindDailyAward(200);
                                            var items = new List<ItemInfo>();
                                            if (rewards.Count == 0)
                                            {
                                                client.Player.SendMessage("Sem item!");
                                                return 0;
                                            }
                                            else
                                            {
                                                foreach (var reward in rewards)
                                                {
                                                    var item = ItemInfo.CreateFromTemplate(ItemMgr.FindItemTemplate(reward.TemplateID), 1, 102);
                                                    if (item == null)
                                                        continue;
                                                    item.IsBinds = reward.IsBinds;
                                                    item.Count = reward.Count;
                                                    item.ValidDate = reward.ValidDate;
                                                    item.StrengthenLevel = 0;
                                                    item.AttackCompose = 0;
                                                    item.DefendCompose = 0;
                                                    item.AgilityCompose = 0;
                                                    item.LuckCompose = 0;
                                                    items.Add(item);
                                                }
                                                if (!client.Player.SendItemsToMail(items, "phần thưởng từ Mời Bạn Bè", "Mời Bạn Bè", eMailType.Manage)) return 0;
                                                client.Player.Out.SendMailResponse(client.Player.PlayerCharacter.ID, eMailRespose.Receiver);
                                                client.Player.SendMessage("Recompensa recebida, verifique sua caixa de entrada.");
                                            }
                                            client.Player.Out.SendInviteFriends(client.Player.PlayerCharacter, (int)InviteFriendPackageType.INVITE_FRIEND_FLUSHFRIENDNUM);
                                            client.Player.Out.SendInviteFriends(checkPlayer, (int)InviteFriendPackageType.INVITE_FRIEND_GETREWARD);
                                            bussiness.UpdatePlayer(checkPlayer);
                                            bussiness.UpdatePlayer(client.Player.PlayerCharacter);
                                        }
                                    }
                                    else
                                    {
                                        client.Player.SendMessage("Código já utilizado");
                                    }
                                }
                            }
                            else
                            {
                                client.Player.SendMessage("Código não existe no sistema");
                            }
                        }
                    }
                    break;
                case 2:
                    packet.ReadInt();
                    client.Player.Out.SendInviteFriends(client.Player.PlayerCharacter, (int)InviteFriendPackageType.INVITE_FRIEND_OPENVIEW);
                    break;
                case 4:
                    int StatusID = packet.ReadInt();
                    switch (StatusID)
                    {
                        case 1:
                            if (client.Player.PlayerCharacter.AwardColumnOne == 0)
                            {
                                using (PlayerBussiness bussiness = new PlayerBussiness())
                                {
                                    client.Player.PlayerCharacter.AwardColumnOne = 1;
                                    var rewards = AwardMgr.FindDailyAward(201);
                                    var items = new List<ItemInfo>();
                                    if (rewards.Count == 0)
                                    {
                                        client.Player.SendMessage("Sem item!");
                                        return 0;
                                    }
                                    else
                                    {
                                        foreach (var reward in rewards)
                                        {
                                            var item = ItemInfo.CreateFromTemplate(ItemMgr.FindItemTemplate(reward.TemplateID), 1, 102);
                                            if (item == null)
                                                continue;
                                            item.IsBinds = reward.IsBinds;
                                            item.Count = reward.Count;
                                            item.ValidDate = reward.ValidDate;
                                            item.StrengthenLevel = 0;
                                            item.AttackCompose = 0;
                                            item.DefendCompose = 0;
                                            item.AgilityCompose = 0;
                                            item.LuckCompose = 0;
                                            items.Add(item);
                                        }

                                        if (!client.Player.SendItemsToMail(items, "phần thưởng từ Mời Bạn Bè", "Mời Bạn Bè", eMailType.Manage)) return 0;
                                        client.Player.Out.SendMailResponse(client.Player.PlayerCharacter.ID, eMailRespose.Receiver);
                                        client.Player.SendMessage("Recompensa recebida, verifique sua caixa de entrada.");
                                    }
                                    client.Player.Out.SendInviteFriends(client.Player.PlayerCharacter, (int)InviteFriendPackageType.INVITE_FRIEND_GETREWARD);
                                    bussiness.UpdatePlayer(client.Player.PlayerCharacter);
                                }

                            }
                            else
                            {
                                client.Player.SendMessage("Você já recebeu esta recompensa.");
                            }
                            break;
                        case 3:
                            if (client.Player.PlayerCharacter.AwardColumnTwo == 0)
                            {
                                using (PlayerBussiness bussiness = new PlayerBussiness())
                                {
                                    client.Player.PlayerCharacter.AwardColumnTwo = 1;
                                    var rewards = AwardMgr.FindDailyAward(203);
                                    var items = new List<ItemInfo>();
                                    if (rewards.Count == 0)
                                    {
                                        client.Player.SendMessage("Sem item!");
                                        return 0;
                                    }
                                    else
                                    {
                                        foreach (var reward in rewards)
                                        {
                                            var item = ItemInfo.CreateFromTemplate(ItemMgr.FindItemTemplate(reward.TemplateID), 1, 102);
                                            if (item == null)
                                                continue;
                                            item.IsBinds = reward.IsBinds;
                                            item.Count = reward.Count;
                                            item.ValidDate = reward.ValidDate;
                                            item.StrengthenLevel = 0;
                                            item.AttackCompose = 0;
                                            item.DefendCompose = 0;
                                            item.AgilityCompose = 0;
                                            item.LuckCompose = 0;
                                            items.Add(item);
                                        }

                                        if (!client.Player.SendItemsToMail(items, "phần thưởng từ Mời Bạn Bè", "Mời Bạn Bè", eMailType.Manage)) return 0;
                                        client.Player.Out.SendMailResponse(client.Player.PlayerCharacter.ID, eMailRespose.Receiver);
                                        client.Player.SendMessage("Recompensa recebida, verifique sua caixa de entrada.");
                                    }
                                    client.Player.Out.SendInviteFriends(client.Player.PlayerCharacter, (int)InviteFriendPackageType.INVITE_FRIEND_GETREWARD);
                                    bussiness.UpdatePlayer(client.Player.PlayerCharacter);
                                }

                            }
                            else
                            {
                                client.Player.SendMessage("Você já recebeu esta recompensa.");
                            }
                            break;
                        case 5:
                            if (client.Player.PlayerCharacter.AwardColumnThree == 0)
                            {
                                using (PlayerBussiness bussiness = new PlayerBussiness())
                                {
                                    client.Player.PlayerCharacter.AwardColumnThree = 1;
                                    var rewards = AwardMgr.FindDailyAward(205);
                                    var items = new List<ItemInfo>();
                                    if (rewards.Count == 0)
                                    {
                                        client.Player.SendMessage("Sem item!");
                                        return 0;
                                    }
                                    else
                                    {
                                        foreach (var reward in rewards)
                                        {
                                            var item = ItemInfo.CreateFromTemplate(ItemMgr.FindItemTemplate(reward.TemplateID), 1, 102);
                                            if (item == null)
                                                continue;
                                            item.IsBinds = reward.IsBinds;
                                            item.Count = reward.Count;
                                            item.ValidDate = reward.ValidDate;
                                            item.StrengthenLevel = 0;
                                            item.AttackCompose = 0;
                                            item.DefendCompose = 0;
                                            item.AgilityCompose = 0;
                                            item.LuckCompose = 0;
                                            items.Add(item);
                                        }

                                        if (!client.Player.SendItemsToMail(items, "phần thưởng từ Mời Bạn Bè", "Mời Bạn Bè", eMailType.Manage)) return 0;
                                        client.Player.Out.SendMailResponse(client.Player.PlayerCharacter.ID, eMailRespose.Receiver);
                                        client.Player.SendMessage("Recompensa recebida, verifique sua caixa de entrada.");
                                    }
                                    client.Player.Out.SendInviteFriends(client.Player.PlayerCharacter, (int)InviteFriendPackageType.INVITE_FRIEND_GETREWARD);
                                    bussiness.UpdatePlayer(client.Player.PlayerCharacter);
                                }

                            }
                            else
                            {
                                client.Player.SendMessage("Você já recebeu esta recompensa.");
                            }
                            break;
                        case 10:
                            if (client.Player.PlayerCharacter.AwardColumnFour == 0)
                            {
                                using (PlayerBussiness bussiness = new PlayerBussiness())
                                {
                                    client.Player.PlayerCharacter.AwardColumnFour = 1;
                                    var rewards = AwardMgr.FindDailyAward(210);
                                    var items = new List<ItemInfo>();
                                    if (rewards.Count == 0)
                                    {
                                        client.Player.SendMessage("Sem item");
                                        return 0;
                                    }
                                    else
                                    {
                                        foreach (var reward in rewards)
                                        {
                                            var item = ItemInfo.CreateFromTemplate(ItemMgr.FindItemTemplate(reward.TemplateID), 1, 102);
                                            if (item == null)
                                                continue;
                                            item.IsBinds = reward.IsBinds;
                                            item.Count = reward.Count;
                                            item.ValidDate = reward.ValidDate;
                                            item.StrengthenLevel = 0;
                                            item.AttackCompose = 0;
                                            item.DefendCompose = 0;
                                            item.AgilityCompose = 0;
                                            item.LuckCompose = 0;
                                            items.Add(item);
                                        }

                                        if (!client.Player.SendItemsToMail(items, "phần thưởng từ Mời Bạn Bè", "Mời Bạn Bè", eMailType.Manage)) return 0;
                                        client.Player.Out.SendMailResponse(client.Player.PlayerCharacter.ID, eMailRespose.Receiver);
                                        client.Player.SendMessage("Recompensa recebida, verifique sua caixa de entrada");
                                    }
                                    client.Player.Out.SendInviteFriends(client.Player.PlayerCharacter, (int)InviteFriendPackageType.INVITE_FRIEND_GETREWARD);
                                    bussiness.UpdatePlayer(client.Player.PlayerCharacter);
                                }
                            }
                            else
                            {
                                client.Player.SendMessage("Você já recebeu esta recompensa.");
                            }
                            break;
                    }
                    break;
            }
            return 0;
        }
    }
}