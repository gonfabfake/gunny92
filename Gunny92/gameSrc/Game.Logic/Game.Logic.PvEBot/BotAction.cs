namespace Game.Logic.PvEBot
{
    /// <summary>Decisão/ação que o bot deve executar</summary>
    public class BotAction
    {
        public enum ActionType
        {
            None,
            Shoot,
            Heal,
            Ice,
            Shield,
            Strength,
            Resurrection,
            Buff,
            Move,
            Skip,
            Wait
        }

        public ActionType Type { get; set; } = ActionType.None;
        public int TargetId { get; set; }
        public int SkillId { get; set; }
        public int Angle { get; set; }
        public int Force { get; set; }
        public int Direction { get; set; }
        public string Description { get; set; } = "";

        public static BotAction CreateShoot(int direction, int angle, int force, int targetId)
        {
            return new BotAction
            {
                Type = ActionType.Shoot,
                Direction = direction,
                Angle = angle,
                Force = force,
                TargetId = targetId,
                Description = $"Shoot dir={direction} angle={angle} force={force}"
            };
        }

        public static BotAction CreateHeal(int targetId, int skillId = 0)
        {
            return new BotAction
            {
                Type = ActionType.Heal,
                TargetId = targetId,
                SkillId = skillId,
                Description = $"Heal target={targetId}"
            };
        }

        public static BotAction CreateIce(int targetId, int skillId = 0)
        {
            return new BotAction
            {
                Type = ActionType.Ice,
                TargetId = targetId,
                SkillId = skillId,
                Description = $"Ice target={targetId}"
            };
        }

        public static BotAction CreateShield(int targetId = 0)
        {
            return new BotAction
            {
                Type = ActionType.Shield,
                TargetId = targetId,
                Description = "Shield"
            };
        }

        public static BotAction CreateStrength(int targetId = 0)
        {
            return new BotAction
            {
                Type = ActionType.Strength,
                TargetId = targetId,
                Description = $"Strength target={targetId}"
            };
        }

        public static BotAction CreateResurrection(int targetId)
        {
            return new BotAction
            {
                Type = ActionType.Resurrection,
                TargetId = targetId,
                Description = $"Resurrection target={targetId}"
            };
        }

        public static BotAction CreateSkip()
        {
            return new BotAction
            {
                Type = ActionType.Skip,
                Description = "Skip turn"
            };
        }
    }
}
