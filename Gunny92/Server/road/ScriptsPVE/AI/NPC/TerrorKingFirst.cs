using System;
using System.Collections.Generic;
using System.Text;
using Game.Logic.AI;
using Game.Logic.Phy.Object;

namespace GameServerScript.AI.NPC
{
    public class TerrorKingFirst : ABrain
    {
        private int m_attackTurn = 0;

        #region NPC 说话内容
        private static string[] AllAttackChat = new string[] { 
            "Vamos ver quanto tempo você aguenta!",
       
            "Abaixem as armas!",
       
            "Vamos ver se você aguenta, seus fracotes!"
        };

        private static string[] ShootChat = new string[]{
             "Acerto em cem por cento!",
                               
             "Presenteio com uma bola - seja grato",

             "Esta turma não sabe o que é medo!!"
        };

        private static string[] ShootedChat = new string[]{
           "Ah~~ Por que você atacou? <br/> o que eu fiz?",
                   
            "Oh~~ Que dor! Por que eu tenho que lutar? <br/> Devo lutar..."

        };

        private static string[] AddBooldChat = new string[]{
            "Rebola ~ <br/>rebola ~~~",
               
            "~ Aleluia <br/>Aleluia ~~~",
                
            "Yeah Yeah Yeah, <br/> que delícia!"
         
        };

        private static string[] KillAttackChat = new string[]{
            "O majestoso chegou!!"
        };

        #endregion

        public override void OnBeginSelfTurn()
        {
            base.OnBeginSelfTurn();
        }

        public override void OnBeginNewTurn()
        {
            base.OnBeginNewTurn();
            m_body.CurrentDamagePlus = 1;
            m_body.CurrentShootMinus = 1;
        }

        public override void OnCreated()
        {
            base.OnCreated();
        }

        public override void OnStartAttacking()
        {
            base.OnStartAttacking();
            Body.Direction = Game.FindlivingbyDir(Body);
            bool result = false;
            int maxdis = 0;
            foreach (Player player in Game.GetAllFightPlayers())
            {
                if (player.IsLiving && player.X > 620 && player.X < 1160)
                {
                    int dis = (int)Body.Distance(player.X, player.Y);
                    if (dis > maxdis)
                    {
                        maxdis = dis;
                    }
                    result = true;
                }
            }

            if (result)
            {
                KillAttack(620, 1160);
                return;
            }

            if (m_attackTurn == 0)
            {
                AllAttack();
                m_attackTurn++;
            }
            else if (m_attackTurn == 1)
            {
                PersonalAttack();
                m_attackTurn++;
            }
            else
            {
                Healing();
                m_attackTurn = 0;
            }
        }

        private void KillAttack(int fx, int tx)
        {
            Body.CurrentDamagePlus = 100f;
            int index = Game.Random.Next(0, KillAttackChat.Length);
            Body.Say(KillAttackChat[index], 1, 1000);
            Body.PlayMovie("beat", 3000, 0);
            Body.RangeAttacking(fx, tx, "cry", 4000, null);
        }

        private void AllAttack()
        {
            Body.CurrentDamagePlus = 1.5f;

            int index = Game.Random.Next(0, AllAttackChat.Length);
            Body.Say(AllAttackChat[index], 1, 0);

            Body.PlayMovie("beat", 1000, 0);
            Body.RangeAttacking(Body.X - 1000, Body.X + 1000, "cry", 3000, null);
        }

        private void PersonalAttack()
        {
            int dis = Game.Random.Next(798, 980);
            Body.MoveTo(dis, Body.Y, "walk", 1000, "", 4, new LivingCallBack(NextAttack));
        }

        private void Healing()
        {
            int index = Game.Random.Next(0, AddBooldChat.Length);
            Body.Say(AddBooldChat[index], 1, 0);
            Body.SyncAtTime = true;
            Body.AddBlood(5000);
            Body.PlayMovie("", 1000, 4500);
        }


        private void NextAttack()
        {
            Player target = Game.FindRandomPlayer();

            if (target.X > Body.Y)
            {
                Body.ChangeDirection(1, 800);
            }
            else
            {
                Body.ChangeDirection(-1, 800);
            }

            Body.CurrentDamagePlus = 1.8f;

            int index = Game.Random.Next(0, ShootChat.Length);
            Body.Say(ShootChat[index], 1, 0);

            if (target != null)
            {
                //int mtX = Game.Random.Next(target.X - 50, target.X + 50);

                if (Body.ShootPoint(target.X, target.Y, 61, 1000, 10000, 1, 2f, 2300))
                {
                    Body.PlayMovie("beat2", 1500, 0);
                }

                if (Body.ShootPoint(target.X, target.Y, 61, 1000, 10000, 1, 2f, 4100))
                {
                    Body.PlayMovie("beat2", 3300, 0);
                }
				
				if (Body.ShootPoint(target.X, target.Y, 61, 1000, 10000, 1, 2f, 5900))
                {
                    Body.PlayMovie("beat2", 5100, 0);
                }
            }
        }

        public override void OnStopAttacking()
        {
            base.OnStopAttacking();
        }
    }
}
