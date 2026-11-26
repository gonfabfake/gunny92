using System;

namespace Game.Server.Consortia
{
	/// <summary>
	/// Adapter contract for honor activation. The implementation must debit Gold and
	/// persist honor in one database transaction, and return only after commit.
	/// No packet handler is registered until the client contract is verified.
	/// </summary>
	public interface IGuildHonorActivationRepository
	{
		bool TryActivateAtomically(int actorId, int guildId, int tier, int goldCost, DateTime endUtc);
	}

	/// <summary>Publishes committed guild state to local and remote member sessions.</summary>
	public interface IGuildHonorMemberPublisher
	{
		void PublishGuildHonor(int guildId, int tier, DateTime endUtc);
	}

	public sealed class GuildHonorActivationService
	{
		private readonly IGuildHonorActivationRepository repository;
		private readonly IGuildHonorMemberPublisher publisher;

		public GuildHonorActivationService(
			IGuildHonorActivationRepository repository,
			IGuildHonorMemberPublisher publisher)
		{
			if (repository == null) throw new ArgumentNullException("repository");
			if (publisher == null) throw new ArgumentNullException("publisher");
			this.repository = repository;
			this.publisher = publisher;
		}

		/// <summary>
		/// Persists/debits atomically, then notifies members. Caller is responsible for
		/// validating role, guild level, cost configuration, and expiration first.
		/// </summary>
		public bool TryActivate(int actorId, int guildId, int tier, int goldCost, DateTime endUtc)
		{
			if (actorId <= 0 || guildId <= 0 || tier < 1 || tier > 9 || goldCost <= 0)
				return false;

			if (!repository.TryActivateAtomically(actorId, guildId, tier, goldCost, endUtc))
				return false;

			// Publication is intentionally after durable commit; it must support
			// login-time refresh so disconnected members receive the committed state.
			publisher.PublishGuildHonor(guildId, tier, endUtc);
			return true;
		}
	}
}
