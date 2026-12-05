namespace ShiftSentinel.features
{
	internal interface IPlayerSpecificToggle
	{
		public PlayerControl GetTarget();
		public void SetTarget(PlayerControl target);
	}
}