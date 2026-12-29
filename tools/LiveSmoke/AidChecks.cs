using System;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using ZedZone.Net;

namespace ZedZone.SmartCompanions.LiveSmoke
{
    // This isolated role fixture never starts a network transport or opens a lobby.
    // Run it separately: it exercises the game's real downed entry and consumes a revive.
    internal static class AidChecks
    {
        internal static readonly bool Enabled = Environment.GetCommandLineArgs().Contains("--sc-aid-probe");
        private static float _started;
        internal static bool Armed;
        internal static int Down, Up;

        internal static bool Tick()
        {
            if (_started == 0f) _started = Time.realtimeSinceStartup;
            if (Time.realtimeSinceStartup - _started > 12f) throw new TimeoutException("No eligible ally in isolated aid fixture");
            if (NetworkManager.isOnline || NetPlayerSync.remotePlayerCount != 0 || string.IsNullOrEmpty(LiveSmokePlugin.Lab) ||
                LiveSmokePlugin.Lab.Equals(LiveSmokePlugin.OriginalBackslash, StringComparison.OrdinalIgnoreCase))
                throw new Exception("Requires an offline copied world");
            if (!SmartCompanionsRuntimeGate.IsGameplaySimulationActive()) return false;
            var ag = SmartChatterSystem.GetActiveTeammateAgents(true).FirstOrDefault(a =>
                Il2CppSafe.IsAliveUnity(a.humanCharacter) && !a.humanCharacter.deadFlag && a.humanCharacter.AllowDownedState &&
                a.IsPlayerTeammate() && !a.humanCharacter.isNetPuppet && !CharacterAidManager.IsDowned(a.humanCharacter));
            if (!Il2CppSafe.IsAliveUnity(ag)) return false;
            var player = GameController.instance.playerCharacter;
            var hc = ag.humanCharacter;
            var npc = ag.npcData;
            var st = CompanionConfigStore.GetOrCreateCompanion(npc.npcGUID);
            var net = NetworkManager.instance;
            if (!Il2CppSafe.IsAliveUnity(net)) net = NetworkManager.EnsureInstance();
            if (!Il2CppSafe.IsAliveUnity(net) || net.mode != NetMode.Offline) throw new Exception("Network role not offline");
            var pos = (Vector2)player.transform.position;
            player.TeleportTo((Vector2)hc.transform.position + Vector2.right * 0.65f, false);
            Physics2D.SyncTransforms();
            try
            {
                Armed = true;
                net._mode_k__BackingField = NetMode.Host;
                if (!NetworkManager.isOnline || !NetworkManager.isHost || NetworkManager.isClient) throw new Exception("Role switch not observed");
                bool eligible = MultiplayerTeammateAidPatches.IsNonPlayerNpcForAid(hc);
                bool playerEligible = MultiplayerTeammateAidPatches.IsNonPlayerNpcForAid(player);
                bool began = CharacterAidManager.TryBeginDowned(hc);
                bool actual = CharacterAidManager.IsDowned(hc);
                LiveSmokePlugin.Logger.LogInfo($"[AidProbe] host fixture: eligible={eligible} player={playerEligible} began={began} native={actual} holstered={hc.weaponHolsteredByDowned} synced={st.IsDownedInMp} count={CharacterAidManager.instance?.downedCount} packets={Down}/{Up} scopeReleased={NetworkManager.isOnline}");
                if (!eligible || playerEligible || !began || !actual || !st.IsDownedInMp || Down != 1 || !NetworkManager.isOnline)
                    throw new Exception("Host fixture: native downed entry did not reach the squad");
                LiveSmokePlugin.Logger.LogInfo($"[AidProbe] NPC and character IDs match: {npc.npcGUID == hc.characterData.characterId}");
                if (!string.IsNullOrEmpty(hc.characterData.characterId) && npc.npcGUID != hc.characterData.characterId &&
                    ObserveLocalAidBroadcast.LastPacket != $"NPC_DOWNED|{npc.npcGUID}|1|{hc.characterData.characterId}")
                    throw new Exception("Missing character ID mapping for delayed replicas");
                var msg = new MsgChat { text = MultiplayerSyncSystem.PacketPrefix + $"NPC_DOWNED|{npc.npcGUID}|0" };
                MultiplayerSyncSystem.TryHandleIncomingChatPacket(msg, null, true);
                msg.text = MultiplayerSyncSystem.PacketPrefix + $"REVIVE_NPC|{npc.npcGUID}|{player.characterData.characterId}";
                MultiplayerSyncSystem.TryHandleIncomingChatPacket(msg, null, true);
                if (!st.IsDownedInMp || !CharacterAidManager.IsDowned(hc) || Up != 0) throw new Exception("Unauthenticated state or revive accepted");
                var z = hc.characterData.zLevel;
                try
                {
                    hc.characterData.zLevel = (sbyte)(z == 0 ? 1 : 0);
                    if (MultiplayerSyncSystem.RequestReviveCompanion(ag, st)) throw new Exception("Revived through a floor");
                }
                finally { hc.characterData.zLevel = z; }
                player.TeleportTo((Vector2)hc.transform.position + Vector2.right * 7f, false);
                if (MultiplayerSyncSystem.RequestReviveCompanion(ag, st)) throw new Exception("Revived from too far");
                player.TeleportTo((Vector2)hc.transform.position + Vector2.right * 0.65f, false);
                bool revived = MultiplayerSyncSystem.RequestReviveCompanion(ag, st);
                LiveSmokePlugin.Logger.LogInfo($"[AidProbe] revive={revived} native={CharacterAidManager.IsDowned(hc)} tracked={st.IsDownedInMp} packets={Down}/{Up}");
                if (!revived || CharacterAidManager.IsDowned(hc) || st.IsDownedInMp || !NetworkManager.isOnline || Up != 1)
                    throw new Exception("Host fixture: expected one native recovery and one sync");
                if (MultiplayerSyncSystem.RequestReviveCompanion(ag, st) || Up != 1)
                    throw new Exception("A repeated request after recovery must be a no-op");
                // Exercise the ID fallback when the clear callback no longer has a GOAP agent.
                string tempNpc = Guid.NewGuid().ToString("N"), tempActor = Guid.NewGuid().ToString("N");
                try
                {
                    MultiplayerSyncSystem.UpdateCompanionAid(tempNpc, tempActor, true);
                    MultiplayerSyncSystem.UpdateCompanionAid(tempActor, tempActor, false, expired: true);
                    if (ObserveLocalAidBroadcast.LastPacket != $"NPC_DOWNED|{tempNpc}|2|{tempActor}" ||
                        CompanionConfigStore.CompanionStates[tempNpc].IsDownedInMp || Up != 1)
                        throw new Exception("Expiry was sent as a revive or under the wrong key");
                }
                finally { CompanionConfigStore.CompanionStates.Remove(tempNpc); }
            }
            finally
            {
                net._mode_k__BackingField = NetMode.Offline;
                Armed = false;
                player.TeleportTo(pos, false);
                Physics2D.SyncTransforms();
            }
            if (NetworkManager.isOnline) throw new Exception("Role not restored");
            LiveSmokePlugin.Logger.LogInfo("[AidProbe] PASS host role only, offline transport: NPC kneel, player excluded, native revive once, scope and role restored.");
            return true;
        }
    }

    [HarmonyPatch(typeof(MultiplayerSyncSystem), nameof(MultiplayerSyncSystem.BroadcastPacketFromHost))]
    internal static class ObserveLocalAidBroadcast
    {
        internal static string LastPacket;
        static bool Prepare() => AidChecks.Enabled;
        static bool Prefix(string payloadBody)
        {
            if (!AidChecks.Armed) return true;
            if (payloadBody.StartsWith("NPC_DOWNED|", StringComparison.Ordinal))
            {
                var parts = payloadBody.Split('|');
                if (parts[2] == "1") AidChecks.Down++;
                if (parts[2] == "0") AidChecks.Up++;
                LastPacket = payloadBody;
            }
            return false;
        }
    }
}
