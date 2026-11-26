namespace Game.Server.Consortia.Handle
{
	// Deliberately not an IConsortiaCommandHadler and has no [Consortia(32)] attribute:
	// GuildTimedBuffHandler is the sole owner of subcode 32, which uses Dictionary.Add.
	internal static class GuildHonorActivationHandler { }
}
