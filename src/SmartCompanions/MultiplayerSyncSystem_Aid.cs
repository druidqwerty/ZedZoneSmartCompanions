using System;
using System.Collections.Generic;
using ZedZone.Net;

namespace ZedZone.SmartCompanions
{
    public static partial class MultiplayerSyncSystem
    {
        // A host owns a GOAP NPC GUID. A client may only have a character ID until
        // the replicated human is bound. Never rewrite the game's IDs to bridge them.
        private sealed class RemoteAid
        {
            internal string CharacterId;
            internal HumanCharacterController DisplayedOn;
        }

        private static readonly Dictionary<string, RemoteAid> PendingAid = new(StringComparer.OrdinalIgnoreCase);

        private static string DownedPacket(CompanionRuntimeState state, bool expired = false)
        {
            string guid = state.NpcGuid;
            string characterId = state.DownedCharacterId;
            int status = expired ? 2 : state.IsDownedInMp ? 1 : 0;
            string body = $"NPC_DOWNED|{guid.Replace('|', '/')}|{status}";
            return string.IsNullOrEmpty(characterId) || characterId == guid ? body : body + "|" + characterId.Replace('|', '/');
        }

        internal static string DownedGuid(string guid, string characterId)
        {
            if (PendingAid.Count == 0) return null;
            if (!string.IsNullOrEmpty(guid) && PendingAid.ContainsKey(guid)) return guid;
            if (string.IsNullOrEmpty(characterId)) return null;
            foreach (var pair in PendingAid)
                if (string.Equals(pair.Value.CharacterId, characterId, StringComparison.OrdinalIgnoreCase)) return pair.Key;
            return null;
        }

        private static void ReceiveAid(string guid, string characterId, string status)
        {
            if (status == "1")
            {
                var state = CompanionConfigStore.GetOrCreateCompanion(guid);
                state.IsDownedInMp = true;
                if (!PendingAid.TryGetValue(guid, out var pending)) PendingAid[guid] = pending = new RemoteAid();
                if (!string.IsNullOrEmpty(characterId)) pending.CharacterId = characterId;
                // The standard client puppet scan applies this even if the model spawns later.
                _nextClientPuppetScanTime = 0f;
                return;
            }
            guid = DownedGuid(guid, string.IsNullOrEmpty(characterId) ? guid : characterId) ?? guid;
            if (CompanionConfigStore.CompanionStates.TryGetValue(guid, out var st)) st.IsDownedInMp = false;
            // Expiry can precede the death update on the client. It is never a revive.
            if (!PendingAid.Remove(guid, out var cleared) || status == "2") return;
            var human = cleared.DisplayedOn;
            if (!IsSafeAidPuppet(human)) return;
            var agent = human.GetCachedGOAPAgent();
            string current = Il2CppSafe.IsAliveUnity(agent) && Il2CppSafe.IsAlive(agent.npcData) ? agent.npcData.npcGUID : null;
            if (string.Equals(current, guid, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrEmpty(cleared.CharacterId) && string.Equals(human.characterData.characterId, cleared.CharacterId, StringComparison.OrdinalIgnoreCase)))
                human.NetExitDowned(0.35f);
        }

        private static bool IsSafeAidPuppet(HumanCharacterController human) =>
            IsMultiplayerClient && Il2CppSafe.IsAliveUnity(human) && human.isNetPuppet && !human.deadFlag &&
            !human.isPlayer && !NetSessionConfig.IsNetworkPlayer(human) && Il2CppSafe.IsAlive(human.characterData) &&
            human.characterData.camp == 1;

        private static void BindPendingAid(HumanCharacterController human, GOAPAgent agent)
        {
            if (PendingAid.Count == 0 || !IsSafeAidPuppet(human)) return;
            string guid = DownedGuid(Il2CppSafe.IsAliveUnity(agent) && Il2CppSafe.IsAlive(agent.npcData)
                ? agent.npcData.npcGUID : null, human.characterData.characterId);
            if (guid == null) return;
            var pending = PendingAid[guid];
            if (Il2CppSafe.IsAliveUnity(pending.DisplayedOn) && pending.DisplayedOn.Pointer == human.Pointer) return;
            // Being downed does not imply weaponHolsteredByDowned (e.g. an unarmed NPC).
            if (!human.weaponHolsteredByDowned) human.NetEnterDowned();
            pending.DisplayedOn = human;
        }

        internal static void ClearRemoteAid()
        {
            if (PendingAid.Count == 0) return;
            foreach (string guid in PendingAid.Keys)
                if (CompanionConfigStore.CompanionStates.TryGetValue(guid, out var st)) st.IsDownedInMp = false;
            PendingAid.Clear();
        }
    }
}
