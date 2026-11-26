using System;
using System.Collections.Generic;
using System.Linq;
using Game.Logic.Phy.Object;

namespace Game.Logic.PvEBot
{
    public enum BotMirrorStepType
    {
        Prop,
        PetSkill,
        SecondWeapon,
        SpecialSkill
    }

    public class BotMirrorStep
    {
        public BotMirrorStepType Type { get; set; }
        public int Order { get; set; }
        public int Bag { get; set; }
        public int Place { get; set; }
        public int TemplateId { get; set; }
        public int SkillId { get; set; }
        public int PetType { get; set; }
        public int SecondWeaponType { get; set; }

        public BotMirrorStep Clone()
        {
            return (BotMirrorStep)MemberwiseClone();
        }
    }

    public class BotMirrorSnapshot
    {
        public int GameId { get; set; }
        public int RoomId { get; set; }
        public int OwnerPlayerId { get; set; }
        public int OwnerPhysicalId { get; set; }
        public int TurnNum { get; set; }
        public int Direction { get; set; }
        public int OwnerX { get; set; }
        public int OwnerY { get; set; }
        public int SpeedTime { get; set; }
        public bool HasShot { get; set; }
        public int ShootX { get; set; }
        public int ShootY { get; set; }
        public int Force { get; set; }
        public int Angle { get; set; }
        public int TargetId { get; set; }
        public int TargetNpcTemplateId { get; set; }
        public int TargetX { get; set; }
        public int TargetY { get; set; }
        public string TargetName { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<BotMirrorStep> Steps { get; set; } = new List<BotMirrorStep>();

        public BotMirrorSnapshot Clone()
        {
            BotMirrorSnapshot clone = (BotMirrorSnapshot)MemberwiseClone();
            clone.Steps = Steps.Select(s => s.Clone()).ToList();
            return clone;
        }
    }

    /// <summary>
    /// Guarda a última jogada real do dono da sala para que os bots PVE possam agir como espelho:
    /// repetir itens/pet/arma secundária e atacar o mesmo alvo quando o turno do bot chegar.
    /// </summary>
    public static class BotMirrorTracker
    {
        private static readonly object _lock = new object();
        private static readonly Dictionary<string, BotMirrorSnapshot> _snapshots = new Dictionary<string, BotMirrorSnapshot>();

        public static void BeginTurn(BaseGame game, Player player)
        {
            if (!CanTrack(game, player))
                return;

            BotMirrorSnapshot snapshot = CreateSnapshot(game, player);
            lock (_lock)
            {
                _snapshots[Key(game.RoomId, snapshot.OwnerPlayerId)] = snapshot;
            }
        }

        public static void RecordPrepareShoot(BaseGame game, Player player, int speedTime)
        {
            BotMirrorSnapshot snapshot = GetOrCreate(game, player);
            if (snapshot == null)
                return;

            lock (_lock)
            {
                snapshot.SpeedTime = speedTime;
                UpdateShooterState(snapshot, player);
                snapshot.UpdatedAt = DateTime.Now;
            }
        }

        public static void RecordShoot(BaseGame game, Player player, int x, int y, int force, int angle)
        {
            BotMirrorSnapshot snapshot = GetOrCreate(game, player);
            if (snapshot == null)
                return;

            lock (_lock)
            {
                snapshot.HasShot = true;
                snapshot.ShootX = x;
                snapshot.ShootY = y;
                snapshot.Force = force;
                snapshot.Angle = angle;
                UpdateShooterState(snapshot, player);
                snapshot.UpdatedAt = DateTime.Now;
            }
        }

        public static void RecordSelectedTarget(BaseGame game, Player player, int firstId, int secondId)
        {
            BotMirrorSnapshot snapshot = GetOrCreate(game, player);
            if (snapshot == null)
                return;

            Living target = FindLivingById(game, firstId) ?? FindLivingById(game, secondId);
            lock (_lock)
            {
                if (target != null)
                {
                    FillTarget(snapshot, target);
                }
                else
                {
                    snapshot.TargetId = firstId > 0 ? firstId : secondId;
                }
                UpdateShooterState(snapshot, player);
                snapshot.UpdatedAt = DateTime.Now;
            }
        }

        public static void RecordProp(BaseGame game, Player player, int bag, int place, int templateId)
        {
            BotMirrorSnapshot snapshot = GetOrCreate(game, player);
            if (snapshot == null)
                return;

            lock (_lock)
            {
                snapshot.Steps.Add(new BotMirrorStep
                {
                    Type = BotMirrorStepType.Prop,
                    Order = snapshot.Steps.Count + 1,
                    Bag = bag,
                    Place = place,
                    TemplateId = templateId
                });
                UpdateShooterState(snapshot, player);
                snapshot.UpdatedAt = DateTime.Now;
            }
        }

        public static void RecordPetSkill(BaseGame game, Player player, int skillId, int petType)
        {
            BotMirrorSnapshot snapshot = GetOrCreate(game, player);
            if (snapshot == null)
                return;

            lock (_lock)
            {
                snapshot.Steps.Add(new BotMirrorStep
                {
                    Type = BotMirrorStepType.PetSkill,
                    Order = snapshot.Steps.Count + 1,
                    SkillId = skillId,
                    PetType = petType
                });
                UpdateShooterState(snapshot, player);
                snapshot.UpdatedAt = DateTime.Now;
            }
        }

        public static void RecordSecondWeapon(BaseGame game, Player player, int secondWeaponType)
        {
            BotMirrorSnapshot snapshot = GetOrCreate(game, player);
            if (snapshot == null)
                return;

            lock (_lock)
            {
                snapshot.Steps.Add(new BotMirrorStep
                {
                    Type = BotMirrorStepType.SecondWeapon,
                    Order = snapshot.Steps.Count + 1,
                    SecondWeaponType = secondWeaponType
                });
                UpdateShooterState(snapshot, player);
                snapshot.UpdatedAt = DateTime.Now;
            }
        }

        public static void RecordSpecialSkill(BaseGame game, Player player)
        {
            BotMirrorSnapshot snapshot = GetOrCreate(game, player);
            if (snapshot == null)
                return;

            lock (_lock)
            {
                snapshot.Steps.Add(new BotMirrorStep
                {
                    Type = BotMirrorStepType.SpecialSkill,
                    Order = snapshot.Steps.Count + 1
                });
                UpdateShooterState(snapshot, player);
                snapshot.UpdatedAt = DateTime.Now;
            }
        }

        public static void RecordTargetHit(BaseGame game, Player player, Living target)
        {
            if (target == null)
                return;

            BotMirrorSnapshot snapshot = GetOrCreate(game, player);
            if (snapshot == null)
                return;

            lock (_lock)
            {
                FillTarget(snapshot, target);
                UpdateShooterState(snapshot, player);
                snapshot.UpdatedAt = DateTime.Now;
            }
        }

        public static BotMirrorSnapshot GetLastAction(BaseGame game, int ownerPlayerId)
        {
            if (game == null || ownerPlayerId <= 0)
                return null;

            lock (_lock)
            {
                if (_snapshots.TryGetValue(Key(game.RoomId, ownerPlayerId), out BotMirrorSnapshot snapshot) && snapshot.GameId == game.Id)
                {
                    return snapshot.Clone();
                }
            }
            return null;
        }

        public static BotMirrorSnapshot GetLastRoomAction(BaseGame game)
        {
            if (game == null)
                return null;

            lock (_lock)
            {
                return _snapshots.Values
                    .Where(s => s.RoomId == game.RoomId && s.GameId == game.Id && (s.HasShot || (s.Steps != null && s.Steps.Count > 0)))
                    .OrderByDescending(s => s.UpdatedAt)
                    .FirstOrDefault()
                    ?.Clone();
            }
        }

        public static void ClearRoom(int roomId)
        {
            lock (_lock)
            {
                string prefix = roomId + ":";
                foreach (string key in _snapshots.Keys.Where(k => k.StartsWith(prefix)).ToList())
                {
                    _snapshots.Remove(key);
                }
            }
        }

        private static BotMirrorSnapshot GetOrCreate(BaseGame game, Player player)
        {
            if (!CanTrack(game, player))
                return null;

            int ownerId = player.PlayerDetail.PlayerCharacter.ID;
            string key = Key(game.RoomId, ownerId);
            lock (_lock)
            {
                if (!_snapshots.TryGetValue(key, out BotMirrorSnapshot snapshot) || snapshot.GameId != game.Id)
                {
                    snapshot = CreateSnapshot(game, player);
                    _snapshots[key] = snapshot;
                }
                return snapshot;
            }
        }

        private static BotMirrorSnapshot CreateSnapshot(BaseGame game, Player player)
        {
            return new BotMirrorSnapshot
            {
                GameId = game.Id,
                RoomId = game.RoomId,
                OwnerPlayerId = player.PlayerDetail.PlayerCharacter.ID,
                OwnerPhysicalId = player.Id,
                TurnNum = player.TurnNum,
                Direction = player.Direction,
                OwnerX = player.X,
                OwnerY = player.Y,
                UpdatedAt = DateTime.Now
            };
        }

        private static void UpdateShooterState(BotMirrorSnapshot snapshot, Player player)
        {
            if (snapshot == null || player == null)
                return;

            snapshot.Direction = player.Direction;
            snapshot.OwnerX = player.X;
            snapshot.OwnerY = player.Y;
            snapshot.OwnerPhysicalId = player.Id;
            snapshot.TurnNum = player.TurnNum;
        }

        private static void FillTarget(BotMirrorSnapshot snapshot, Living target)
        {
            if (snapshot == null || target == null)
                return;

            snapshot.TargetId = target.Id;
            snapshot.TargetNpcTemplateId = GetNpcTemplateId(target);
            snapshot.TargetX = target.X;
            snapshot.TargetY = target.Y;
            snapshot.TargetName = target.Name;
        }

        private static bool CanTrack(BaseGame game, Player player)
        {
            return game != null
                && player != null
                && player.PlayerDetail != null
                && !(player.PlayerDetail is IBotPlayer)
                && player.PlayerDetail.PlayerCharacter != null
                && player.PlayerDetail.PlayerCharacter.ID > 0;
        }

        private static string Key(int roomId, int ownerId)
        {
            return roomId + ":" + ownerId;
        }

        private static int GetNpcTemplateId(Living target)
        {
            if (target is SimpleNpc npc && npc.NpcInfo != null)
                return npc.NpcInfo.ID;
            if (target is SimpleBoss boss && boss.NpcInfo != null)
                return boss.NpcInfo.ID;
            return 0;
        }

        private static Living FindLivingById(BaseGame game, int id)
        {
            if (game == null || id <= 0)
                return null;

            SimpleNpc[] npcs = game.FindAllNpcLiving();
            if (npcs != null)
            {
                foreach (SimpleNpc npc in npcs)
                {
                    if (npc != null && npc.Id == id)
                        return npc;
                }
            }

            List<SimpleBoss> bosses = game.FindAllTurnBoss();
            if (bosses != null)
            {
                foreach (SimpleBoss boss in bosses)
                {
                    if (boss != null && boss.Id == id)
                        return boss;
                }
            }

            foreach (Player p in game.GetAllFightPlayers())
            {
                if (p != null && p.Id == id)
                    return p;
            }

            foreach (TurnedLiving living in game.TurnQueue)
            {
                if (living != null && living.Id == id)
                    return living;
            }

            return null;
        }
    }
}
