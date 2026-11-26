using Game.Logic.AI;
using Game.Logic.Phy.Object;
using System.Collections.Generic;
using System.Drawing;

namespace GameServerScript.AI.NPC
{
	public class SimpleCaptainAi : ABrain
	{
		private int int_0;

		public int currentCount;

		public int Dander;

		private int int_1;

		public List<SimpleNpc> Children;

		private static string[] string_0;

		private static string[] string_1;

		private static string[] string_2;

		private static string[] string_3;

		private static string[] string_4;

		private static string[] string_5;

		private static string[] string_6;

		public override void OnBeginSelfTurn()
		{
			base.OnBeginSelfTurn();
		}

		public override void OnBeginNewTurn()
		{
			base.OnBeginNewTurn();
			base.Body.CurrentDamagePlus = 1f;
			base.Body.CurrentShootMinus = 1f;
			base.Body.SetRect(((SimpleBoss)base.Body).NpcInfo.X, ((SimpleBoss)base.Body).NpcInfo.Y, ((SimpleBoss)base.Body).NpcInfo.Width, ((SimpleBoss)base.Body).NpcInfo.Height);
			if (base.Body.Direction == -1)
			{
				base.Body.SetRect(((SimpleBoss)base.Body).NpcInfo.X, ((SimpleBoss)base.Body).NpcInfo.Y, ((SimpleBoss)base.Body).NpcInfo.Width, ((SimpleBoss)base.Body).NpcInfo.Height);
			}
			else
			{
				base.Body.SetRect(-((SimpleBoss)base.Body).NpcInfo.X - ((SimpleBoss)base.Body).NpcInfo.Width, ((SimpleBoss)base.Body).NpcInfo.Y, ((SimpleBoss)base.Body).NpcInfo.Width, ((SimpleBoss)base.Body).NpcInfo.Height);
			}
		}

		public override void OnCreated()
		{
			base.OnCreated();
		}

		public override void OnStartAttacking()
		{
			base.Body.Direction = base.Game.FindlivingbyDir(base.Body);
			bool flag = false;
			int num = 0;
			foreach (Player allFightPlayer in base.Game.GetAllFightPlayers())
			{
				if (allFightPlayer.IsLiving && allFightPlayer.X > 500 && allFightPlayer.X < 1050)
				{
					int num2 = (int)base.Body.Distance(allFightPlayer.X, allFightPlayer.Y);
					if (num2 > num)
					{
						num = num2;
					}
					flag = true;
				}
			}
			if (flag)
			{
				method_0(500, 1050);
			}
			else if (int_0 == 0)
			{
				method_1();
				int_0++;
			}
			else if (int_0 == 1)
			{
				method_2();
				int_0++;
			}
			else
			{
				method_3();
				int_0 = 0;
			}
		}

		public override void OnStopAttacking()
		{
			base.OnStopAttacking();
		}

		private void method_0(int int_2, int int_3)
		{
			method_5(3);
			int num = base.Game.Random.Next(0, string_6.Length);
			base.Body.Say(string_6[num], 1, 1000);
			base.Body.CurrentDamagePlus = 100f;
			base.Body.PlayMovie("beat2", 3000, 0);
			base.Body.RangeAttacking(int_2, int_3, "cry", 5000, null);
		}

		private void method_1()
		{
			method_5(3);
			base.Body.CurrentDamagePlus = 2f;
			int num = base.Game.Random.Next(0, string_0.Length);
			base.Body.Say(string_0[num], 1, 0);
			base.Body.FallFrom(base.Body.X, 509, null, 1000, 1, 12);
			base.Body.PlayMovie("beat2", 1000, 0);
			base.Body.RangeAttacking(base.Body.X - 1000, base.Body.X + 1000, "cry", 4000, null);
		}

		private void method_2()
		{
			method_5(3);
			int num = base.Game.Random.Next(0, string_1.Length);
			base.Body.Say(string_1[num], 1, 0);
			int x = base.Game.Random.Next(670, 880);
			int direction = base.Body.Direction;
			base.Body.MoveTo(x, base.Body.Y, "walk", 1000, "", 4, method_4);
			base.Body.ChangeDirection(base.Game.FindlivingbyDir(base.Body), 9000);
		}

		private void method_3()
		{
			method_5(3);
			base.Body.JumpTo(base.Body.X, base.Body.Y - 300, "Jump", 1000, 1);
			int num = base.Game.Random.Next(0, string_3.Length);
			base.Body.Say(string_3[num], 1, 3300);
			base.Body.PlayMovie("call", 3500, 0);
			base.Body.CallFuction(CreateChild, 4000);
		}

		private void method_4()
		{
			Player player = base.Game.FindRandomPlayer();
			base.Body.SetRect(0, 0, 0, 0);
			if (player.X > base.Body.Y)
			{
				base.Body.ChangeDirection(1, 500);
			}
			else
			{
				base.Body.ChangeDirection(-1, 500);
			}
			base.Body.CurrentDamagePlus = 1f;
			if (player != null)
			{
				int x = base.Game.Random.Next(player.X - 50, player.X + 50);
				if (base.Body.ShootPoint(x, player.Y, 61, 1000, 10000, 1, 1f, 2200))
				{
					base.Body.PlayMovie("beat", 1700, 0);
				}
				if (base.Body.ShootPoint(x, player.Y, 61, 1000, 10000, 1, 1f, 3200))
				{
					base.Body.PlayMovie("beat", 2700, 0);
				}
			}
		}

		private void method_5(int int_2)
		{
			int direction = base.Body.Direction;
			for (int i = 0; i < int_2; i++)
			{
				base.Body.ChangeDirection(-direction, i * 200 + 100);
				base.Body.ChangeDirection(direction, (i + 1) * 100 + i * 200);
			}
		}

		private Point[] brithPoint = { new Point(600, 539), new Point(950, 539) };

		public void CreateChild()
		{
			((SimpleBoss)Body).CreateChild(int_1, brithPoint, 8, 2, 1);
		}

		public SimpleCaptainAi()
		{
			
			int_1 = 1009;
			Children = new List<SimpleNpc>();
			
		}

		static SimpleCaptainAi()
		{
			
			string_0 = new string[3]
			{
				"Terra <br/> tremendo.... <br/> tremendo......",
				"Vocês estão chamando a morte!",
				"Super terremoto imbatível <br/> ... GRR... GRR..."
			};
			string_1 = new string[2]
			{
				"Veja eu atirar.",
				"Toma esta na cara!"
			};
			string_2 = new string[3]
			{
				"Vai para o inferno, querido!",
				"Acha mesmo que pode me derrotar?",
				"Treine mais antes de querer me vencer"
			};
			string_3 = new string[2]
			{
				"Guarda! <br/> proteja!! ",
				"Ei, Galinhas! <br/> Ajudem-me!"
			};
			string_4 = new string[3]
			{
				"Caramba...",
				"Teve coragem de me acertar? GRRR...",
				"Que dor! Não vou perdoar!!!"
			};
			string_5 = new string[3]
			{
				"Quer me acertar? Tente, <br/> atire em mim!",
				"Vamos subir! Vamos pular bem alto!",
				"Alto! <br/> Vamos mais alto!"
			};
			string_6 = new string[4]
			{
				"Acha mesmo que vai sobreviver perto de mim?",
				"Um idiota correu para a morte",
				"O que está fazendo perto de mim?",
				"Seu pirralho nem pode tocar minha bunda!!!"
			};
		}
	}
}
