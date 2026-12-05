using ShiftSentinel.modules;

namespace ShiftSentinel.ui.sections
{
	internal class VisualSection : Section
	{
		public VisualSection() : base("Visual") { }

		public override void Render()
		{
			Controls.FeatureToggle(ModuleManager.skipShhhAnimation, "Skip Shhh Animation");
			Controls.FeatureToggle(ModuleManager.noSeekerAnimation, "Skip Seeker Animation");
			Controls.FeatureToggle(ModuleManager.accurateDisconnectReason, "Use more accurate disconnection reasons");
			Controls.FeatureToggle(ModuleManager.alwaysVisibleChat, "Always Visible Chat");
		}
	}
}