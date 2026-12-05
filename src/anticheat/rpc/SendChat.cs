using HarmonyLib;
using Hazel;

namespace ShiftSentinel.anticheat.rpc
{
	internal class SendChat : RpcCheck
	{
		// Detecting the SendChat RPC the way you'd think you can does not work.
		public override bool Validate(PlayerControl player, MessageReader reader)
		{
			return true;
		}

		private const string FlagReason = "{0} sent the SendChat RPC while being alive and not during an ongoing meeting";

		private static bool IsEnabled
		{
			get
			{
				return Anticheat.Enabled
					&& Anticheat.RpcHandlers.TryGetValue(RpcCalls.SendChat, out RpcCheck rpcCheck)
					&& rpcCheck.Enabled;
			}
		}

		private static bool IsIllegalChat(PlayerControl player)
		{
			return player != null
				&& player.Data != null
				&& MeetingHud.Instance == null
				&& !RoleManager.IsGhostRole(player.Data.RoleType)
				&& AmongUsClient.Instance.GameState == InnerNet.InnerNetClient.GameStates.Started;
		}

		// Sending a message while being alive, a meeting is not ongoing and the game being started should not be allowed
		private static void Flag(PlayerControl player)
		{
			Anticheat.Flag(player, string.Format(FlagReason, player.Data.PlayerName));
		}

		// Flags the message
		[HarmonyPatch(typeof(ChatController), nameof(ChatController.AddChat))]
		class OnChat
		{
			static bool Prefix(PlayerControl sourcePlayer)
			{
				if(!IsEnabled || sourcePlayer == null || sourcePlayer.Data == null) return true;
				if(!IsIllegalChat(sourcePlayer)) return true;

				Flag(sourcePlayer);
				return true;
			}
		}

		public override RpcCalls GetId()
		{
			return RpcCalls.SendChat;
		}
	}
}
