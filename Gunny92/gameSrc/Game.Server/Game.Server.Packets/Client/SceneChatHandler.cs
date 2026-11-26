using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Bussiness;
using Bussiness.Managers;
using Game.Base.Packets;
using Game.Logic;
using Game.Logic.Phy.Object;
using Game.Logic.PvEBot;
using Game.Server.GameObjects;
using Game.Server.GMActives;
using Game.Server.Managers;
using Game.Server.Managers.EliteGame;
using Game.Server.Rooms;
using log4net;
using SqlDataProvider.Data;

namespace Game.Server.Packets.Client
{
	[PacketHandler((int)ePackageType.SCENE_CHAT, "用户场景聊天")]
	public class SceneChatHandler : IPacketHandler
	{
		public int HandlePacket(GameClient client, GSPacketIn packet)
		{
			packet.ClientID = client.Player.PlayerCharacter.ID;
			byte val = packet.ReadByte();
			bool flag = packet.ReadBoolean();
			packet.ReadString();
			string str = packet.ReadString();
			string[] message = str.Split('$');

			#region Comandos admin @
			string trimmedMsg = str.Trim().ToLower();
			if (trimmedMsg.StartsWith("@elite"))
			{
				return HandleEliteCommand(client, str);
			}

			if (trimmedMsg.StartsWith("@bot") || trimmedMsg.StartsWith("/bot"))
			{
				return HandleBotsCommand(client, str);
			}
			#endregion

			if (message.Length > 1 && message[1].Equals("spec", StringComparison.OrdinalIgnoreCase)
				&& CheckAdmin(client.Player.PlayerCharacter.ID, "spec"))
			{
				return HandleSpecCommand(client, message);
			}

			if (message.Length > 1 && message.Length <= 5)
			{
				if (message[1].Equals("ban") && CheckAdmin(client.Player.PlayerCharacter.ID, message[1]))
				{
					DateTime dt4 = DateTime.Now.AddYears(20);
					if (message.Length >= 4 && message[3].Length >= 8)
					{
						if (message.Length == 5)
						{
							int days = 0;
							if (!int.TryParse(message[4], out days))
							{
								client.Player.SendMessage("Failed converting to days");
								return 0;
							}
							dt4 = DateTime.Now.AddDays(days);
						}
						using (ManageBussiness manageBussiness = new ManageBussiness())
						{
							if (manageBussiness.ForbidPlayerByNickName(message[2], dt4, isExist: false, message[3]))
							{
								GamePlayer[] allPlayers = WorldMgr.GetAllPlayers();
								for (int i = 0; i < allPlayers.Length; i++)
								{
									allPlayers[i].SendMessage("O usuário " + message[2] + " foi banido do jogo.");
								}
								using (StreamWriter w2 = File.AppendText("BanLog.txt"))
								{
									Log(client.Player.PlayerCharacter.NickName + " banned the user " + message[2] + " for " + (dt4 - DateTime.Now).TotalDays + " days, reason: " + message[3], w2);
								}
							}
							else
							{
								client.Player.SendMessage("Failed to ban the user " + message[2]);
							}
						}
					}
					else
					{
						client.Player.SendMessage("Comando em formato inválido. Use $ban$nick$motivo$dias ou $ban$nick$motivo para ban permanente. Motivo não pode ser vazio ou muito curto!");
					}
				}
				if (message[1].Equals("mute") && CheckAdmin(client.Player.PlayerCharacter.ID, message[1]))
				{
					if (message.Length == 5 && message[4].Length >= 8)
					{
						DateTime dt3 = DateTime.Now.AddMinutes(Convert.ToInt32(message[3]));
						GamePlayer p = WorldMgr.GetClientByPlayerNickName(message[2]);
						if (p == null || dt3 <= DateTime.Now)
						{
							client.Player.SendMessage("Failed to mute the user" + message[2]);
							return 0;
						}
						p.PlayerCharacter.IsBanChat = true;
						p.PlayerCharacter.BanChatEndDate = dt3;
						using (StreamWriter w3 = File.AppendText("MuteLog.txt"))
						{
							Log(client.Player.PlayerCharacter.NickName + " muted the user " + message[2] + " for " + message[3] + " minutes, reason: " + message[4], w3);
						}
					}
					else
					{
						client.Player.SendMessage("Comando em formato inválido. Use $mute$nick$minutos$motivo. Motivo não pode ser vazio ou muito curto!");
					}
				}
				if (message[1].Equals("unban") && CheckAdmin(client.Player.PlayerCharacter.ID, message[1]))
				{
					if (message.Length == 4 && message[3].Length >= 8)
					{
						DateTime dt2 = DateTime.Now;
						using (ManageBussiness manageBussiness2 = new ManageBussiness())
						{
							if (manageBussiness2.ForbidPlayerByNickName(message[2], dt2, isExist: true))
							{
								using (StreamWriter w4 = File.AppendText("BanLog.txt"))
								{
									Log(client.Player.PlayerCharacter.NickName + " unban the user " + message[2] + ", reason: " + message[3], w4);
								}
							}
							else
							{
								client.Player.SendMessage("Failed to unban the user " + message[2]);
							}
						}
					}
					else
					{
						client.Player.SendMessage("Comando em formato inválido. Use $desban$nick$motivo. Motivo não pode ser vazio ou muito curto!");
					}
				}
				if (message[1].Equals("kick") && CheckAdmin(client.Player.PlayerCharacter.ID, message[1]))
				{
					if (message.Length == 4 && message[3].Length >= 8)
					{
						using (ManageBussiness managebussiness = new ManageBussiness())
						{
							if (managebussiness.KitoffUserByNickName(message[2], "Kick") == 0)
							{
								using (StreamWriter w = File.AppendText("KickLog.txt"))
								{
									Log(client.Player.PlayerCharacter.NickName + " kicked the user " + message[2] + ", reason: " + message[3], w);
								}
							}
							else
							{
								client.Player.SendMessage("Failed to kick the user " + message[2]);
							}
						}
					}
					else
					{
						client.Player.SendMessage("Comando em formato inválido. Use $kick$nick$motivo. Motivo não pode ser vazio ou muito curto!");
					}
				}
			}
			else
			{
				GSPacketIn @in = new GSPacketIn(19, client.Player.PlayerCharacter.ID);
				@in.WriteInt(client.Player.ZoneId);
				@in.WriteByte(val);
				@in.WriteBoolean(flag);
				@in.WriteString(client.Player.PlayerCharacter.NickName);
				@in.WriteString(str);
				if (client.Player.CurrentRoom != null && client.Player.CurrentRoom.RoomType == eRoomType.Match && client.Player.CurrentRoom.Game != null)
				{
					if (val != 3)
					{
						client.Player.CurrentRoom.BattleServer.Server.SendChatMessage(str, client.Player, flag);
					}
					else
					{
						if (client.Player.PlayerCharacter.ConsortiaID == 0)
						{
							return 0;
						}
						if (client.Player.PlayerCharacter.IsBanChat)
						{
							client.Out.SendMessage(eMessageType.ChatERROR, LanguageMgr.GetTranslation("ConsortiaChatHandler.IsBanChat"));
							return 1;
						}
						@in.WriteInt(client.Player.PlayerCharacter.ConsortiaID);
						GamePlayer[] allPlayers = WorldMgr.GetAllPlayers();
						foreach (GamePlayer player2 in allPlayers)
						{
							if (player2.PlayerCharacter.ConsortiaID == client.Player.PlayerCharacter.ConsortiaID && !player2.IsBlackFriend(client.Player.PlayerCharacter.ID))
							{
								player2.Out.SendTCP(@in);
							}
						}
					}
					return 1;
				}
				switch (val)
				{
					case 3:
						{
							if (client.Player.PlayerCharacter.ConsortiaID == 0)
							{
								return 0;
							}
							if (client.Player.PlayerCharacter.IsBanChat)
							{
								client.Out.SendMessage(eMessageType.ChatERROR, LanguageMgr.GetTranslation("ConsortiaChatHandler.IsBanChat"));
								return 1;
							}
							@in.WriteInt(client.Player.PlayerCharacter.ConsortiaID);
							GamePlayer[] allPlayers = WorldMgr.GetAllPlayers();
							foreach (GamePlayer player in allPlayers)
							{
								if (player.PlayerCharacter.ConsortiaID == client.Player.PlayerCharacter.ConsortiaID && !player.IsBlackFriend(client.Player.PlayerCharacter.ID))
								{
									player.Out.SendTCP(@in);
								}
							}
							break;
						}
					case 9:
						if (client.Player.CurrentMarryRoom == null)
						{
							return 1;
						}
						client.Player.CurrentMarryRoom.SendToAllForScene(@in, client.Player.MarryMap);
						break;
					case 13:
						if (client.Player.CurrentHotSpringRoom == null)
						{
							return 1;
						}
						client.Player.CurrentHotSpringRoom.SendToRoomPlayer(@in);
						break;
					default:
						{
							if (client.Player.CurrentRoom != null)
							{
								if (flag)
								{
									client.Player.CurrentRoom.SendToTeam(@in, client.Player.CurrentRoomTeam, client.Player);
								}
								else
								{
									client.Player.CurrentRoom.SendToAll(@in);
								}
								break;
							}
							#region OLD
							/*if (str == "xoatrangbi")
							{
								ItemInfo item = client.Player.EquipBag.GetItemAt(78);
								if (item == null)
                                {
									client.Out.SendMessage(eMessageType.ERROR, string.Format("não encontrou item para excluir no último slot BAG1 de equipamentos"));
                                }
								else
                                {
									client.Out.SendMessage(eMessageType.ERROR, string.Format("Item destruído com sucesso!"));
									client.Player.RemoveItem(item);
								}									
							}
							if (str == "xoadaocu")
                            {
								ItemInfo daocu = client.Player.PropBag.GetItemAt(47);
								if (daocu == null)
                                {
									client.Out.SendMessage(eMessageType.ERROR, string.Format("não encontrou item para excluir no último slot BAG1 de itens"));
								}
								else
                                {
									client.Out.SendMessage(eMessageType.ERROR, string.Format("Item destruído com sucesso!"));
									client.Player.RemoveItem(daocu);
								}								
                            }
							else if (str != "xoatrangbi" || str != "xoadaocu")
							{
								if (DateTime.Compare(client.Player.LastChatTime.AddSeconds(30.0), DateTime.Now) > 0)
								{
									client.Out.SendMessage(eMessageType.ChatERROR, LanguageMgr.GetTranslation("SceneChatHandler.Fast"));
									return 1;
								}
							}*/
							#endregion
							if (str == "reloadserver" && client.Player.PlayerCharacter.UserName == "hungchivass" || client.Player.PlayerCharacter.UserName == "kentaruu2")
							{
								DropMgr.ReLoad();
								QuestMgr.ReLoad();
								ShopMgr.ReLoad();
								ItemBoxMgr.ReLoad();
								ItemMgr.ReLoad();
								client.Player.SendMessage("reload com sucesso.");
							}
							if(str == "xoatrangbi")
                            {
								ItemInfo itemDelete = client.Player.GetItemAt(eBageType.EquipBag, 78);
								if(itemDelete != null)
                                {
									client.Player.RemoveItem(itemDelete);
									client.Player.SendMessage($"Equipamento {itemDelete.Template.Name} excluído com sucesso");
                                }
								else
                                {
									client.Player.SendMessage("sem item para excluir!");
								}									
                            }
							if(str == "xoadaocu")
                            {
								ItemInfo itemDelete = client.Player.GetItemAt(eBageType.PropBag, 47);
								if (itemDelete != null)
								{
									client.Player.RemoveItem(itemDelete);
									client.Player.SendMessage($"Item {itemDelete.Template.Name} excluído com sucesso");
								}
								else
                                {
									client.Player.SendMessage("sem item para excluir!");
                                }									
							}								
							if (str == "Úm ba la,hụt đi!" && client.Player.PlayerCharacter.UserName == "dzvcl" || client.Player.PlayerCharacter.UserName == "anhtai30" || client.Player.PlayerCharacter.UserName == "trankhaiquang")
							{
								GmActivityMgr.OnUpdateWin(client.Player, 3);
							}
							if (str == "Ready 3,2,1!" && client.Player.PlayerCharacter.UserName == "dzvcl" || client.Player.PlayerCharacter.UserName == "anhtai30" || client.Player.PlayerCharacter.UserName == "trankhaiquang")
							{
								GmActivityMgr.OnUpdateOnline(client.Player, 10);
							}
							if (str == "reloaddrop" && client.Player.PlayerCharacter.UserName == "khangbro")
							{
								DropMgr.ReLoad();
								client.Player.SendMessage("reload de drops da masmorra com sucesso.");
								return 1;
							}
							if (str == "reloadquest" && client.Player.PlayerCharacter.UserName == "khangbro")
							{
								QuestMgr.ReLoad();
								client.Player.SendMessage("reload de missões com sucesso.");
								return 1;
							}
							if (str == "reloadshop" && client.Player.PlayerCharacter.UserName == "khangbro")
							{
								ShopMgr.ReLoad();
								client.Player.SendMessage("reload da loja com sucesso.");
								return 1;
							}
							if (str == "reloaditems" && client.Player.PlayerCharacter.UserName == "khangbro")
							{
								ItemMgr.ReLoad();
								client.Player.SendMessage("reload de todos os itens com sucesso.");
								return 1;
							}
							if (str == "reloaditembox" && client.Player.PlayerCharacter.UserName == "khangbro")
							{
								ItemBoxMgr.ReLoad();
								client.Player.SendMessage("reload de todos os itens de baú com sucesso.");
								return 1;
							}
							if (str == "reloadNPC" && client.Player.PlayerCharacter.UserName == "khangbro")
							{
								NPCInfoMgr.ReLoad();
								client.Player.SendMessage("reload bossses thanh cong.");
								return 1;
							}
							if (str == "reloadavatar" && client.Player.PlayerCharacter.UserName == "khangbro")
							{
								AvatarColectionMgr.ReLoad();
								client.Player.SendMessage("reload Avatar thanh cong.");
								return 1;
							}
							if (DateTime.Compare(client.Player.LastChatTime.AddSeconds(1.0), DateTime.Now) > 0 && val == 5)
							{
								return 1;
							}
							if (flag)
							{
								return 1;
							}
							client.Player.LastChatTime = DateTime.Now;
							GamePlayer[] allPlayers = WorldMgr.GetAllPlayers();
							foreach (GamePlayer player3 in allPlayers)
							{
								if (player3.CurrentRoom == null && player3.CurrentMarryRoom == null && player3.CurrentHotSpringRoom == null && !player3.IsBlackFriend(client.Player.PlayerCharacter.ID))
								{
									player3.Out.SendTCP(@in);
								}
							}
							break;
						}
				}
			}
			return 1;
		}

		private int HandleEliteCommand(GameClient client, string fullCommand)
		{
			try
			{
				GamePlayer player = client.Player;
				if (player == null)
				{
					return 1;
				}

				if (!CheckAdmin(player.PlayerCharacter.ID, "elite"))
				{
					player.SendMessage("[ELITE] Este comando é restrito a administradores.");
					return 1;
				}

				string[] parts = fullCommand.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				if (parts.Length < 2)
				{
					ShowEliteHelp(player);
					return 1;
				}

				string option = parts[1].ToLowerInvariant();
					switch (option)
					{
					case "status":
						player.SendMessage("[ELITE] Comando manual desativado.");
						return 1;

					case "score":
						if (HasEliteArg(parts, "room") || HasEliteArg(parts, "sala"))
						{
							player.SendMessage("[ELITE] Criação manual de sala está desativada; use o botão do torneio.");
						}
						return 1;

					case "room":
					case "rooms":
					case "sala":
					case "salas":
						player.SendMessage("[ELITE] Criação manual de sala está desativada; use o botão do torneio.");
						return 1;

					case "champion":
					case "champ":
						player.SendMessage("[ELITE] Criação manual de sala está desativada; use o botão do torneio.");
						return 1;

					case "start":
					case "iniciar":
						StartCurrentEliteRoom(player);
						return 1;

					case "16":
					case "8":
					case "4":
					case "2":
						player.SendMessage("[ELITE] Comando manual desativado.");
						return 1;

					case "invite":
						player.SendMessage("[ELITE] Comando manual desativado.");
						return 1;

					case "finish":
						player.SendMessage("[ELITE] Comando manual desativado.");
						return 1;

					case "close":
						player.SendMessage("[ELITE] Comando manual desativado.");
						return 1;

					case "testsetup":
						player.SendMessage("[ELITE] Comando manual desativado.");
						return 1;
					case "testopen":
						player.SendMessage("[ELITE] Comando manual desativado.");
						return 1;
					case "testclear":
						player.SendMessage("[ELITE] Comando manual desativado.");
						return 1;
					case "testwin":
						player.SendMessage("[ELITE] Comando manual desativado.");
						return 1;
					case "testfinish":
						player.SendMessage("[ELITE] Comando manual desativado.");
						return 1;
					case "teststatus":
						player.SendMessage("[ELITE] Comando manual desativado.");
						return 1;

					case "ajuda":
					case "help":
						ShowEliteHelp(player);
						return 1;
				}

				ShowEliteHelp(player);
				return 1;
			}
			catch (Exception ex)
			{
				LogManager.GetLogger("EliteGame").Error("[ELITE ERROR] HandleEliteCommand", ex);
				client.Player?.SendMessage("[ELITE] Erro ao executar comando: " + ex.Message);
				return 1;
			}
		}

		private static bool HasEliteArg(string[] args, string expected)
		{
			for (int i = 2; i < args.Length; i++)
			{
				if (string.Equals(args[i], expected, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}

			return false;
		}

		private void OpenCurrentEliteRoom(GamePlayer player, bool autoStart)
		{
			if (!EliteGameMgr.IsEligibleGrade(player))
			{
				player.SendMessage("[ELITE] Nível permitido: 20 a 100.");
				return;
			}

			if (EliteGameMgr.EliteGameMode == (int)EliteGameModeType.CHAMPION_TIME)
			{
				CreateEliteRoom(player, eRoomType.EliteGameChampion, autoStart);
				return;
			}

			if (EliteGameMgr.EliteGameMode == (int)EliteGameModeType.CLOSE)
			{
			}

			CreateEliteRoom(player, eRoomType.EliteGameScore, autoStart);
		}

		private void CreateEliteRoom(GamePlayer player, eRoomType roomType, bool autoStart)
		{
			if (!EliteGameMgr.CanCreateEliteRoom(player, roomType))
			{
				player.SendMessage("[ELITE] Sala indisponível: aguarde a janela/rodada correta do torneio.");
				return;
			}

			string roomName = roomType == eRoomType.EliteGameChampion ? "Elite Champion" : "Elite Score";
			player.Out.SendEliteGameStartRoom();
			player.SendMessage("[ELITE] Abrindo área Elite e criando sala " + roomName + "...");
			ThreadPool.QueueUserWorkItem(delegate
			{
				try
				{
					Thread.Sleep(800);
					RoomMgr.CreateRoom(player, roomName, string.Empty, roomType, 2);
				}
				catch (Exception ex)
				{
					LogManager.GetLogger("EliteGame").Error("[ELITE ERROR] delayed CreateEliteRoom", ex);
					player.SendMessage("[ELITE] Erro ao criar sala: " + ex.Message);
				}
			});
			if (autoStart && player.CurrentRoom != null && player.CurrentRoom.RoomType == roomType)
			{
				RoomMgr.StartGame(player.CurrentRoom);
			}
		}

		private void StartCurrentEliteRoom(GamePlayer player)
		{
			BaseRoom room = player.CurrentRoom;
			if (room == null || (room.RoomType != eRoomType.EliteGameScore && room.RoomType != eRoomType.EliteGameChampion))
			{
				player.SendMessage("[ELITE] Nenhuma sala Elite elegível está aberta para iniciar. Use o botão do torneio para criar uma sala.");
				return;
			}

			if (room.RoomType == eRoomType.EliteGameChampion)
			{
			}

			RoomMgr.StartGame(room);
			player.SendMessage("[ELITE] Iniciando batalha da sala Elite.");
		}

		private void ShowEliteHelp(GamePlayer player)
		{
			player.SendMessage("=== Comandos Elite ===");
			player.SendMessage("@elite status");
			player.SendMessage("@elite score");
			player.SendMessage("@elite score reset");
			player.SendMessage("@elite score room - criação manual desativada; use o botão do torneio");
			player.SendMessage("@elite room - criação manual desativada; use o botão do torneio");
			player.SendMessage("@elite champion - criação manual desativada; use o botão do torneio");
			player.SendMessage("@elite start - inicia somente uma sala Elite já aberta");
			player.SendMessage("@elite 16|8|4|2 [room] - comando manual desativado");
			player.SendMessage("@elite invite");
			player.SendMessage("@elite finish");
			player.SendMessage("@elite close");
			player.SendMessage("--- Teste admin ---");
			player.SendMessage("@elite testopen - libera dia atual em memória (teste)");
			player.SendMessage("@elite testclear - remove override de dia");
			player.SendMessage("@elite testsetup [nick] [group] - monta bracket TOP16 com 15 bots + jogador (default Usaimbot)");
			player.SendMessage("@elite teststatus - estado/bracket atual para depuração");
			player.SendMessage("@elite testwin [nick] - marca vitória do jogador no matchup atual (default Usaimbot)");
			player.SendMessage("@elite testfinish - finaliza/distribui prêmios (alias finish)");
		}

		/// <summary>Processa comandos @bot do jogador</summary>
		private int HandleBotsCommand(GameClient client, string fullCommand)
		{
			try
			{
				GamePlayer player = client.Player;
				if (player == null) return 1;

				// Sistema de bots disponível para o líder da sala (não restrito a admin)

				string[] parts = fullCommand.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				if (parts.Length == 0) return 1;

				string cmd = parts[0].ToLower();

				if (cmd == "@bot" || cmd == "@bots")
				{
					if (parts.Length >= 2 && parts[1].ToLower() == "ajuda")
					{
						ShowBotsHelp(player);
						return 1;
					}
					if (parts.Length >= 2 && parts[1].ToLower() == "remover")
					{
						PvEBotManager.Instance.RemoveBotsFromOwner(player);
						return 1;
					}
					if (parts.Length >= 2 && parts[1].ToLower() == "status")
					{
						string status = PvEBotManager.Instance.GetBotStatusString(player);
						player.SendMessage(status);
						return 1;
					}
					if (parts.Length >= 2 && parts[1].ToLower() == "start")
					{
						// Adiciona bots e força início da partida (admin/teste)
						BaseRoom room = player.CurrentRoom;
						if (room == null)
						{
							player.SendMessage("[BOTS] Você precisa estar em uma sala.");
							return 1;
						}
						if (room.IsPlaying)
						{
							player.SendMessage("[BOTS] A batalha já está em andamento.");
							return 1;
						}
						int botCount = 1;
						if (parts.Length >= 3 && int.TryParse(parts[2], out botCount))
						{
							if (botCount < 1 || botCount > 8)
								botCount = 1;
						}
						player.SendMessage($"[BOTS] Criando {botCount} bot(s)...");
						int created = PvEBotManager.Instance.CreateBotsForRoom(player, botCount);
						if (created > 0 || room.PlayerCount > 1)
						{
							if (created > 0)
								player.SendMessage($"[BOTS] {created} bot(s) criados e prontos.");
							else
								player.SendMessage($"[BOTS] Usando bots existentes na sala.");

							// Marcar HOST como pronto (os bots já foram marcados pelo CreateBotsForRoom).
							// 1 = pronto, 2 = anfitrião (etiqueta visual) - usava 2 aqui, então isso não
							// marcava o host como pronto de verdade, só reforçava a etiqueta de anfitrião.
							Rooms.RoomMgr.UpdatePlayerState(player, 1);
							player.SendMessage($"[BOTS] Host marcado como pronto. Iniciando partida...");

							// Iniciar jogo via StartGameAction (vai na fila depois dos UpdatePlayerState)
							Rooms.RoomMgr.StartGame(room);
							player.SendMessage($"[BOTS] Partida iniciada! Boa sorte!");
						}
						else
						{
							player.SendMessage("[BOTS] Não foi possível criar bots. Verifique se há vagas disponíveis.");
						}
						return 1;
					}
					if (parts.Length >= 2 && parts[1].ToLower() == "autoplay")
					{
						BaseRoom room = player.CurrentRoom;
						if (room == null)
						{
							player.SendMessage("[BOTS] Você precisa estar em uma sala.");
							return 1;
						}
						bool isNowEnabled = PvEBotManager.Instance.ToggleAutoplay(room.RoomId);
						LogManager.GetLogger("Bots").Info($"[AUTOPLAY] Toggle na sala {room.RoomId} (jogador {player.PlayerCharacter.NickName}): agora={isNowEnabled}.");
						player.SendMessage($"[BOTS] Autoplay {(isNowEnabled ? "ATIVADO" : "DESATIVADO")}.");
						player.SendMessage(isNowEnabled
							? "[BOTS] Todos os jogadores (incluindo você) jogarão automaticamente."
							: "[BOTS] Modo manual restaurado.");
						return 1;
					}
					if (parts.Length >= 2 && (parts[1].ToLower() == "pronto" || parts[1].ToLower() == "ready"))
					{
						// Comando manual de emergência: força só os bots da sala a ficarem prontos,
						// caso o remarque automático não tenha acontecido (ex: depois de passar de
						// fase). NÃO mexe no estado do jogador que chamou - 1=pronto e 2=anfitrião
						// são o mesmo campo, então marcar o host como "pronto" (1) apagava a
						// etiqueta de anfitrião (2) dele sem necessidade (o host já conta como
						// pronto pra CanStart() só por ter estado>0, então nem precisava mudar).
						BaseRoom room = player.CurrentRoom;
						if (room == null)
						{
							player.SendMessage("[BOTS] Você precisa estar em uma sala.");
							return 1;
						}
						int readyCount = 0;
						foreach (var occupant in room.GetPlayers())
						{
							if (occupant is Game.Server.GameObjects.RobotGamePlayer)
							{
								Rooms.RoomMgr.UpdatePlayerState(occupant, 1);
								readyCount++;
							}
						}
						player.SendMessage($"[BOTS] {readyCount} bot(s) marcados como prontos manualmente.");
						return 1;
					}
					if (parts.Length >= 2 && parts[1].ToLower() == "trajeto")
					{
						// Mostra no chat a última trajetória calculada de cada bot seu (mesma
						// informação do log [BOT TRAJECTORY], só que sem precisar do console).
						var bots = PvEBotManager.Instance.GetBotsFromOwner(player.PlayerCharacter.ID);
						if (bots.Count == 0)
						{
							player.SendMessage("[BOTS] Você não tem bots ativos.");
							return 1;
						}
						foreach (var bot in bots)
						{
							if (!string.IsNullOrEmpty(bot.Brain?.LastTrajectoryInfo))
							{
								player.SendMessage($"[BOTS] {bot.BotName}: {bot.Brain.LastTrajectoryInfo}");
							}
							else
							{
								player.SendMessage($"[BOTS] {bot.BotName}: ainda não atirou nesta partida.");
							}
						}
						return 1;
					}
					if (parts.Length >= 2 && (parts[1].ToLower() == "mira" || parts[1].ToLower() == "calc"))
					{
						// "Calculadora" de tiro pro dono (conta admin): usa o mesmo sistema de
						// trajetória dos bots pra sugerir o melhor tiro contra o inimigo mais viável
						// no turno atual, SEM disparar de verdade - só mostra o resultado no chat.
						BaseRoom room = player.CurrentRoom;
						BaseGame activeGame = room?.Game as BaseGame;
						if (room == null || activeGame == null)
						{
							player.SendMessage("[BOTS] Você precisa estar numa partida em andamento.");
							return 1;
						}
						Player fightPlayer = null;
						foreach (Player p in activeGame.GetAllFightPlayers())
						{
							if (p.PlayerDetail == player)
							{
								fightPlayer = p;
								break;
							}
						}
						if (fightPlayer == null)
						{
							player.SendMessage("[BOTS] Não encontrei seu personagem na partida atual.");
							return 1;
						}
						var calcBrain = new BotBrain(-player.PlayerCharacter.ID, player.PlayerCharacter.NickName + "(calc)", eBotRole.Attacker)
						{
							OwnerPlayerId = player.PlayerCharacter.ID,
							CurrentGame = activeGame,
							LivingPlayer = fightPlayer
						};
						var shot = calcBrain.FindBestAttackShot(out Living calcTarget);
						if (shot == null || calcTarget == null)
						{
							player.SendMessage("[BOTS] Nenhum alvo vivo encontrado pra calcular o tiro.");
						}
						else
						{
							string dirTxt = shot.Direction > 0 ? "direita" : "esquerda";
							player.SendMessage($"[BOTS] Sugestão: alvo={calcTarget.Name} ângulo={shot.Angle} força={shot.Force} direção={dirTxt} nota={shot.Score:F1}");
							player.SendMessage($"[BOTS] {calcBrain.LastTrajectoryInfo}");
						}
						return 1;
					}

					// @bot (preenche todas as vagas) ou @bot N (quantidade específica)
					int count = 0;
					if (parts.Length >= 2 && int.TryParse(parts[1], out count))
					{
						// Quantidade específica
						if (count < 1 || count > BotConfig.Instance.MaximumBotsPerRoom)
						{
							player.SendMessage($"[BOTS] A quantidade deve estar entre 1 e {BotConfig.Instance.MaximumBotsPerRoom}.");
							return 1;
						}
					}
					else if (parts.Length == 1 || (parts.Length >= 2 && parts[1].ToLower() != "ajuda" && parts[1].ToLower() != "remover" && parts[1].ToLower() != "status" && parts[1].ToLower() != "start" && parts[1].ToLower() != "autoplay"))
					{
						// Sem parâmetro: preencher todas as vagas
						count = 99; // sinal para preencher todas
					}
					else
					{
						ShowBotsHelp(player);
						return 1;
					}

					PvEBotManager.Instance.CreateBotsForRoom(player, count);
					return 1;
				}

				return 1;
			}
			catch (Exception ex)
			{
				LogManager.GetLogger("Bots").Error($"[BOTS ERROR] HandleBotsCommand: {ex.Message}");
				return 1;
			}
		}

		/// <summary>Mostra ajuda dos comandos @bot</summary>
		private void ShowBotsHelp(GamePlayer player)
		{
			player.SendMessage("=== Comandos de Bots PVE ===");
			player.SendMessage("@bot - Preenche todas as vagas com bots");
			player.SendMessage("@bot N - Adiciona N bots (ex: @bot 2)");
			player.SendMessage("@bot start - Adiciona bots e inicia a partida");
			player.SendMessage("@bot start N - Adiciona N bots e inicia");
			player.SendMessage("@bot autoplay - Liga/desliga jogo automático");
			player.SendMessage("@bot pronto - Marca os bots como prontos manualmente (emergência)");
			player.SendMessage("@bot trajeto - Mostra a última trajetória calculada de cada bot");
			player.SendMessage("@bot mira - Calcula o melhor tiro pro SEU turno atual (não dispara)");
			player.SendMessage("Obs: em combate o bot espelha a última jogada do dono quando possível.");
			player.SendMessage("@bot remover - Remove todos os bots da sala");
			player.SendMessage("@bot status - Mostra status dos bots ativos");
			player.SendMessage("@bot ajuda - Mostra esta mensagem");
			player.SendMessage("Requer ser líder da sala em modo PVE/instância.");
			player.SendMessage("Limite máximo: " + BotConfig.Instance.MaximumBotsPerRoom + " bots por sala.");
		}

		public bool CheckAdmin(int UserID, string Command)
		{
			return CommandsMgr.CheckAdmin(UserID, Command);
		}

		private sealed class LiveMatchRow
		{
			public int RoomId;
			public string MapName;
			public int Players;
		}

		private static string SpecSiteBase = "http://177.11.56.131";

		private int HandleSpecCommand(GameClient client, string[] message)
		{
			try
			{
				// $spec            -> lista salas ao vivo
				// $spec <sala>    -> devolve o link de observação da sala (não entra na partida!)
				// $spec ajuda      -> ajuda
				string sub = message.Length >= 3 ? message[2].Trim().ToLowerInvariant() : "lista";
				if (sub == "ajuda" || sub == "help" || sub == "?")
				{
					client.Player.SendMessage("[GM] $spec          - lista as salas ao vivo");
					client.Player.SendMessage("[GM] $spec <sala>  - recebe o link de observacao anti-cheat da sala");
					client.Player.SendMessage("[GM] O observador NAO entra na sala; apenas assiste (angulos, forca e trajetoria).");
					return 1;
				}

				if (sub == "lista" || sub == "list")
				{
					List<LiveMatchRow> live = GetLiveMatches(10);
					if (live.Count == 0)
					{
						client.Player.SendMessage("[GM] Nenhuma partida ao vivo no momento.");
						return 1;
					}
					client.Player.SendMessage("[GM] Partidas ao vivo (sala | jogadores | mapa):");
					foreach (LiveMatchRow lm in live)
					{
						client.Player.SendMessage("[GM] #" + lm.RoomId + " | " + lm.Players + " jog(s) | " + lm.MapName);
					}
					client.Player.SendMessage("[GM] Use: $spec <sala>");
					return 1;
				}

				int roomId;
				if (!int.TryParse(sub, out roomId))
				{
					client.Player.SendMessage("[GM] Comando invalido. Use $spec ajuda");
					return 1;
				}
				if (!LiveMatchExists(roomId))
				{
					client.Player.SendMessage("[GM] Sala #" + roomId + " nao esta ao vivo agora. Use $spec para listar.");
					return 1;
				}
				client.Player.SendMessage("[GM] Observar sala #" + roomId + " (angulo, forca, trajetoria, anti-cheat):");
				client.Player.SendMessage(SpecSiteBase + "/admin/live-matches.php?room=" + roomId);
				return 1;
			}
			catch (Exception ex)
			{
				try { System.Diagnostics.Trace.WriteLine("[SPEC] HandleSpecCommand error: " + ex.Message); } catch { }
				client.Player.SendMessage("[GM] Erro ao processar $spec.");
				return 1;
			}
		}

		private List<LiveMatchRow> GetLiveMatches(int max)
		{
			List<LiveMatchRow> list = new List<LiveMatchRow>();
			try
			{
				string conString = System.Configuration.ConfigurationManager.AppSettings["conString"];
				if (string.IsNullOrWhiteSpace(conString)) return list;
				using (var con = new System.Data.SqlClient.SqlConnection(conString))
				using (var cmd = new System.Data.SqlClient.SqlCommand(
					"SELECT TOP (@max) RoomID, ISNULL(MapName, N''), StateJson FROM LiveMatches ORDER BY UpdatedAt DESC", con))
				{
					cmd.Parameters.AddWithValue("@max", max);
					con.Open();
					using (var r = cmd.ExecuteReader())
					{
						while (r.Read())
						{
							var row = new LiveMatchRow();
							row.RoomId = r.GetInt32(0);
							row.MapName = r.IsDBNull(1) ? "" : r.GetString(1);
							string json = r.IsDBNull(2) ? "" : r.GetString(2);
							row.Players = json.Split(new[] { "{\"id\":" }, StringSplitOptions.None).Length - 1;
							list.Add(row);
						}
					}
				}
			}
			catch (Exception ex)
			{
				try { System.Diagnostics.Trace.WriteLine("[SPEC] GetLiveMatches error: " + ex.Message); } catch { }
			}
			return list;
		}

		private bool LiveMatchExists(int roomId)
		{
			try
			{
				string conString = System.Configuration.ConfigurationManager.AppSettings["conString"];
				if (string.IsNullOrWhiteSpace(conString)) return false;
				using (var con = new System.Data.SqlClient.SqlConnection(conString))
				using (var cmd = new System.Data.SqlClient.SqlCommand(
					"SELECT COUNT(*) FROM LiveMatches WHERE RoomID = @roomId", con))
				{
					cmd.Parameters.AddWithValue("@roomId", roomId);
					con.Open();
					return (int)cmd.ExecuteScalar() > 0;
				}
			}
			catch (Exception ex)
			{
				try { System.Diagnostics.Trace.WriteLine("[SPEC] LiveMatchExists error: " + ex.Message); } catch { }
				return false;
			}
		}

		public static void Log(string logMessage, TextWriter w)
		{
			w.Write("\r\nLog Entry : ");
			w.WriteLine("{0} {1}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString());
			w.WriteLine("  :");
			w.WriteLine("  :{0}", logMessage);
			w.WriteLine("-------------------------------");
		}
	}
}
