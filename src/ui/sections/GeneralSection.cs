using ShiftSentinel.modules;
using UnityEngine;

namespace ShiftSentinel.ui.sections
{
	internal class GeneralSection : Section
	{
		public GeneralSection() : base("General") { }

		public override void Render()
		{
			GUILayout.Label("Welcome to ShiftSentinel! ShiftSentinel is a fork of MrDiamond64's Hydra by The Shapeshift Society that focuses on anti-cheat functionality. We have also added some of our own anti-cheat functions or functions from other menu's the original Hydra doesn't include.");

			Controls.FeatureToggle(ModuleManager.autoRejoinGame, "Automatically rejoin lobby after game end");
			Controls.FeatureToggle(ModuleManager.chatLogger, "Log chat messages to console");

			if(GUILayout.Button("Clear Notifications"))
			{
				Shift.notifications.ClearNotifications();
				Shift.notifications.Send("Notifications", "All notifications have been cleared.", 5);
			}
		}
	}
}