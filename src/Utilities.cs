using AmongUs.GameOptions;
using Hazel;
using ShiftSentinel.modules;
using ShiftSentinel.network;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using InnerNet;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftSentinel
{
	internal class Utilities
	{
		private static readonly Il2CppReferenceArray<SkinData> allSkins = HatManager.Instance.allSkins;
		private static readonly Il2CppReferenceArray<HatData> allHats = HatManager.Instance.allHats;
		private static readonly Il2CppReferenceArray<VisorData> allVisors = HatManager.Instance.allVisors;
		private static readonly Il2CppReferenceArray<PetData> allPets = HatManager.Instance.allPets;
		private static readonly Il2CppReferenceArray<NamePlateData> allNameplates = HatManager.Instance.allNamePlates;

		private static readonly System.Random rnd = new System.Random();

		public static MapNames GetCurrentMap()
		{
			// If Among Us has not fully loaded in yet then default to The Skeld
			if(AmongUsClient.Instance == null) return MapNames.Skeld;

			// Fall back to current map according to game options if ShipStatus does not exist
			if(ShipStatus.Instance == null)
			{
				if(AmongUsClient.Instance.NetworkMode == NetworkModes.FreePlay)
				{
					return (MapNames)AmongUsClient.Instance.TutorialMapId;
				}
				else
				{
					return (MapNames)GameOptionsManager.Instance.CurrentGameOptions.MapId;
				}
			}

			return (SpawnType)ShipStatus.Instance.SpawnId switch
			{
				SpawnType.SkeldShipStatus => MapNames.Skeld,
				SpawnType.DleksShipStatus => MapNames.Dleks,
				SpawnType.MiraShipStatus => MapNames.MiraHQ,
				SpawnType.PolusShipStatus => MapNames.Polus,
				SpawnType.AirshipShipStatus => MapNames.Airship,
				SpawnType.FungleShipStatus => MapNames.Fungle,
				_ => MapNames.Skeld
			};
		}

		public static string GetPlayerColor(NetworkedPlayerInfo player)
		{
			int colorId = player.DefaultOutfit.ColorId;

			if(colorId < 0 || colorId >= Palette.ColorNames.Length)
			{
				return "Fortegreen";
			}

			return player.GetPlayerColorString();
		}

		public static bool IsAnticheatPresent()
		{
			if(Constants.IsVersionModded() || PlayerControl.LocalPlayer == null || PlayerControl.LocalPlayer.Data == null) return false;

			// On Freeplay, local, and modded lobbies, NetworkedPlayerInfo net objects are owned by the host (-2)
			// On vanilla lobbies, NetworkedPlayerInfo net objects are owned by the backend among us servers (-4)
			// If our NetworkedPlayerInfo net object is owned by the host, we can assume that the lobby has a lax anticheat without server authority
			// which does not require us to use any sort of bypasses
			return PlayerControl.LocalPlayer.Data.OwnerId != (int)OwnerIds.Host;
		}

		// This kick method allows a player who is not the host of the lobby to kick someone out of the lobby by making them trigger the Among Us Anticheat
		// There are various RPCs that can only be sent by the host of the lobby, such as MurderPlayer, Shapeshift, ProtectPlayer, etc
		// These RPCs are sent by the host in response to their client-authoritative equivalent, such as CheckMurder, CheckShapeshift, CheckProtect, etc
		// If we are able to make a player send a host-only RPC without being the host of the lobby, we can make the anticheat kick them out of the lobby
		// Most RPC handlers have checks to ensure that the client is the host of the lobby to avoid exactly this exploit
		// however one exception is UpdateSystem RPC for Ventilation System
		// Sending a ventilation system update with an operation of StartCleaning or BootFromVent will result in the host sending a BootFromVent RPC, which is one of these host-only RPCs
		// however nowhere in the callstack from ShipStatus::UpdateSystem to PlayerPhysics::RpcBootFromVent is there a check to ensure that the current client is the host of the lobby
		// If you were to send this system update to someone other than the host, they will send the BootFromVent RPC and get kicked by the Among Us anticheat
		// In my experience this has been incredibly useful to kick out players who are blatantly hacking, calling useless meetings, or causing other mischief even if I am not the host if the lobby
		public static void KickPlayer(PlayerControl player)
		{
			if(AmongUsClient.Instance.AmHost)
			{
				AmongUsClient.Instance.KickPlayer(player.OwnerId, true);
				Shift.notifications.Send("Kick Player", $"{player.Data.PlayerName} has been kicked from the game.", 5);
				return;
			}

			if(player.OwnerId == AmongUsClient.Instance.HostId)
			{
				Shift.notifications.Send("Kick Player", "You are not able to kick out the host of the lobby.");
				return;
			}

			if(ShipStatus.Instance == null)
			{
				Shift.notifications.Send("Kick Player", "The game must have started in order for this feature to work.");
				return;
			}

			if(!IsAnticheatPresent())
			{
				Shift.notifications.Send("Kick Player", "This feature only works in server-authoritative lobbies.");
				return;
			}

			MessageWriter enterVent = MessageWriter.Get(SendOption.None);
			enterVent.Write((ushort)0);
			enterVent.Write((byte)VentilationSystem.Operation.Enter);
			enterVent.Write((byte)0);

			MessageWriter bootFromVent = MessageWriter.Get(SendOption.None);
			bootFromVent.Write((ushort)1);
			bootFromVent.Write((byte)VentilationSystem.Operation.BootImpostors);
			bootFromVent.Write((byte)0);

			BatchedMessage batch = new BatchedMessage(player.OwnerId);
			batch.QueueUpdateSystem(PlayerControl.LocalPlayer, SystemTypes.Ventilation, enterVent);
			batch.QueueUpdateSystem(PlayerControl.LocalPlayer, SystemTypes.Ventilation, bootFromVent);
			batch.FinishBatch();

			enterVent.Recycle();
			bootFromVent.Recycle();

			Shift.notifications.Send("Kick Player", $"{player.Data.PlayerName} has been kicked from the game.", 5);
		}

		public static int GetVotekickCount(VoteBanSystem system, int clientId)
		{
			if(!system.Votes.TryGetValue(clientId, out Il2CppStructArray<int> votes)) return 0;

			int voteCount = 0;
			foreach(int voter in votes)
			{
				if(voter != 0) voteCount++;
			}

			return voteCount;
		}
	}
}