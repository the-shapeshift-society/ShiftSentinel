using ShiftSentinel.modules.host;
using ShiftSentinel.modules.misc;
using ShiftSentinel.modules.protections;
using ShiftSentinel.modules.visuals;
using System;
using System.Collections.Generic;
using System.Text.Json;
using UnityEngine;

namespace ShiftSentinel.modules
{
	internal class ModuleManager : MonoBehaviour
	{
		// Host
		public static BanMidGame banMidGame = new BanMidGame();
		public static BlockLowLevels blockLowLevels = new BlockLowLevels();
		public static DisableGameEnd disableGameEnd = new DisableGameEnd();
		public static DisableMeetings disableMeetings = new DisableMeetings();
		public static DisableSporeTriggers disableSporeTriggers = new DisableSporeTriggers();
		public static DisableVentClean disableVentClean = new DisableVentClean();
		public static DisableZipline disableZipline = new DisableZipline();
		public static ExtendLobbyTimer extendLobbyTimer = new ExtendLobbyTimer();
		public static FlipSkeld flipSkeld = new FlipSkeld();

		// Misc
		public static AutoRejoinGame autoRejoinGame = new AutoRejoinGame();
		public static ChatLogger chatLogger = new ChatLogger();
		public static NPIShim npiShim = new NPIShim();
		public static Whisper whisper = new Whisper();

		// Protections
		public static AntiCrash antiCrash = new AntiCrash();
		public static AntiKick antiKick = new AntiKick();
		public static AntiOverload antiOverload = new AntiOverload();
		public static BlockServerTeleports blockServerTeleports = new BlockServerTeleports();
		public static BlockUnauthorizedUpdates blockUnauthorizedUpdates = new BlockUnauthorizedUpdates();
		public static BypassDisconnectPenalty bypassDisconnectPenalty = new BypassDisconnectPenalty();
		public static ForceDTLS forceDtls = new ForceDTLS();

		// Visual
		public static AccurateDisconnectReason accurateDisconnectReason = new AccurateDisconnectReason();
		public static AlwaysVisibleChat alwaysVisibleChat = new AlwaysVisibleChat();
		public static NoSeekerAnimation noSeekerAnimation = new NoSeekerAnimation();
		public static SkipShhhAnimation skipShhhAnimation = new SkipShhhAnimation();
		public static SpectatePlayer spectatePlayer = new SpectatePlayer();

		public readonly Module[] moduleList;

		public ModuleManager()
		{
			moduleList = [
				banMidGame,
				blockLowLevels,
				disableGameEnd,
				disableMeetings,
				disableSporeTriggers,
				disableVentClean,
				disableZipline,
				extendLobbyTimer,
				flipSkeld,

				autoRejoinGame,
				chatLogger,
				// npiShim,
				whisper,

				antiCrash,
				antiKick,
				antiOverload,
				blockServerTeleports,
				blockUnauthorizedUpdates,
				bypassDisconnectPenalty,
				forceDtls,

				accurateDisconnectReason,
				alwaysVisibleChat,
				noSeekerAnimation,
				skipShhhAnimation,
				spectatePlayer
			];
		}

		// Return a dictionary of each module with its name, and another dictionary with names and values of each property
		public Dictionary<string, Dictionary<string, JsonElement>> GetConfigData()
		{
			Dictionary<string, Dictionary<string, JsonElement>> moduleConfig = new Dictionary<string, Dictionary<string, JsonElement>>();

			foreach(Module module in moduleList)
			{
				moduleConfig.Add(module.name, module.GetConfigData());
			}

			return moduleConfig;
		}

		public void LoadConfigData(Dictionary<string, Dictionary<string, JsonElement>> moduleConfig)
		{
			foreach((string moduleName, Dictionary<string, JsonElement> configData) in moduleConfig)
			{
				int moduleIndex = Array.FindIndex(moduleList, r => r.name == moduleName);
				if(moduleIndex == -1)
				{
					Shift.Log.LogWarning($"Config has entry for module {moduleName} when there is no such module");
					continue;
				}

				Module module = moduleList[moduleIndex];
				module.LoadConfigData(configData);
			}
		}

		// No idea where else to put this
		public void Update()
		{
			// If PlayerControl::Data isn't null, then we know the player has fully loaded into the game
			if(PlayerControl.LocalPlayer == null || PlayerControl.LocalPlayer.Data == null) return;
		}

		public void OnDestroy()
		{
			foreach(Module module in moduleList)
			{
				module.Enabled = false;
			}
		}
	}
}