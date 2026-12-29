using System;
using System.Globalization;
using LiteNetLib;
using UnityEngine;
using ZedZone.Net;

namespace ZedZone.SmartCompanions
{
    public static partial class MultiplayerSyncSystem
    {
        public const string PacketPrefix = "\u200B[SC14]|";

        public static string BuildPositionBoxKey(Vector2 worldPos, int zLayer = 0)
        {
            int rx = Mathf.RoundToInt(worldPos.x * 10f);
            int ry = Mathf.RoundToInt(worldPos.y * 10f);
            return $"pos_{rx}_{ry}_{zLayer}";
        }

        public static void WriteRuleToTerrainObject(TerrainObject tobj, ContainerRuleProfile rule)
        {
            if (!Il2CppSafe.IsAliveUnity(tobj) || !Il2CppSafe.IsAlive(tobj.objectData)) return;
            try
            {
                bool shouldClear = rule == null || !rule.IsMarkedByPlayer || (rule.Categories == StorageCategory.None && !rule.IsDropoffSource);
                if (!IsMultiplayerOnline)
                {
                    if (shouldClear)
                    {
                        string raw = tobj.objectData.GetProperty(ContainerRulePropertyIndex);
                        if (!string.IsNullOrEmpty(raw) &&
                            (raw.StartsWith("SC142:", StringComparison.Ordinal) || raw.StartsWith("SC14:", StringComparison.Ordinal)))
                        {
                            tobj.objectData.SetProperty(ContainerRulePropertyIndex, "");
                        }
                    }
                    return;
                }

                if (rule == null) return;
                if (shouldClear)
                {
                    tobj.objectData.SetProperty(ContainerRulePropertyIndex, "");
                    return;
                }
                string safeName = (rule.CustomName ?? "").Replace("|", "/").Replace(";", ",");
                string payload = $"SC142:{(int)rule.Categories}:{(rule.IsDropoffSource ? 1 : 0)}:{rule.Priority}:{safeName}:{(rule.AutoCompact ? 1 : 0)}";
                tobj.objectData.SetProperty(ContainerRulePropertyIndex, payload);
            }
            catch { }
        }

        public static bool TryReadRuleFromTerrainObject(TerrainObject tobj, ref ContainerRuleProfile rule)
        {
            if (!Il2CppSafe.IsAliveUnity(tobj) || !Il2CppSafe.IsAlive(tobj.objectData)) return false;
            try
            {
                string raw = tobj.objectData.GetProperty(ContainerRulePropertyIndex);
                if (string.IsNullOrEmpty(raw)) return false;
                if (raw.StartsWith("SC14:", StringComparison.Ordinal))
                {
                    // Clear legacy v1.4.0/v1.4.1 property so old Medicine-only auto-tags don't re-populate
                    tobj.objectData.SetProperty(ContainerRulePropertyIndex, "");
                    return false;
                }
                if (!raw.StartsWith("SC142:", StringComparison.Ordinal)) return false;
                var parts = raw.Split(':');
                if (parts.Length < 4) return false;
                if (!int.TryParse(parts[1], out int catInt)) return false;
                int.TryParse(parts[2], out int dropInt);
                int.TryParse(parts[3], out int prio);
                string name = parts.Length >= 5 ? parts[4] : "";

                if (rule == null) return false;
                rule.Categories = (StorageCategory)catInt;
                rule.IsDropoffSource = dropInt != 0;
                rule.IsMarkedByPlayer = (rule.Categories != StorageCategory.None || rule.IsDropoffSource);
                rule.Priority = Mathf.Clamp(prio, 1, 5);
                if (!string.IsNullOrEmpty(name)) rule.CustomName = name;
                if (parts.Length >= 6 && int.TryParse(parts[5], out int compactInt))
                    rule.AutoCompact = compactInt != 0;
                return true;
            }
            catch { return false; }
        }

        public static void SyncBoxRuleChange(ContainerRuleProfile rule, TerrainObject tobj = null)
        {
            if (rule == null) return;
            try
            {
                if (!Il2CppSafe.IsAliveUnity(tobj))
                    tobj = BaseSortingSystem.FindTerrainObjectForRule(rule);

                if (Il2CppSafe.IsAliveUnity(tobj))
                {
                    rule.LastKnownPos = tobj.transform.position;
                    WriteRuleToTerrainObject(tobj, rule);

                    // Also mirror under position key so Host & Client always match even if replica InventoryData.inventoryId differs
                    int z = Il2CppSafe.IsAlive(tobj.objectData) ? tobj.objectData.zLayer : 0;
                    string posKey = BuildPositionBoxKey(rule.LastKnownPos, z);
                    if (!string.Equals(posKey, rule.ContainerId, StringComparison.OrdinalIgnoreCase))
                    {
                        var mirror = CompanionConfigStore.GetOrCreateRule(posKey, rule.CustomName);
                        mirror.Categories = rule.Categories;
                        mirror.IsDropoffSource = rule.IsDropoffSource;
                        mirror.IsMarkedByPlayer = rule.IsMarkedByPlayer;
                        mirror.Priority = rule.Priority;
                        mirror.LastKnownPos = rule.LastKnownPos;
                    }
                }

                if (!IsMultiplayerOnline) return;

                string safeId = (rule.ContainerId ?? "").Replace("|", "/");
                string safeName = (rule.CustomName ?? "").Replace("|", "/").Replace("\n", " ").Replace("\r", "");
                if (safeName.Length > 28) safeName = safeName.Substring(0, 28);
                string px = rule.LastKnownPos.x.ToString("F1", CultureInfo.InvariantCulture);
                string py = rule.LastKnownPos.y.ToString("F1", CultureInfo.InvariantCulture);
                string body = $"BOX|{safeId}|{(int)rule.Categories}|{(rule.IsDropoffSource ? 1 : 0)}|{rule.Priority}|{px}|{py}|{safeName}|{(rule.AutoCompact ? 1 : 0)}";

                if (IsMultiplayerHost) BroadcastPacketFromHost(body);
                else if (IsMultiplayerClient) SendPacketToHost(body);
            }
            catch { }
        }

        public static void SyncCompanionDismissed(string npcGuid)
        {
            if (string.IsNullOrEmpty(npcGuid) || !IsMultiplayerOnline) return;
            try
            {
                string safeGuid = npcGuid.Replace("|", "/");
                string body = $"NPC_DISMISS|{safeGuid}";
                if (IsMultiplayerHost) BroadcastPacketFromHost(body);
                else if (IsMultiplayerClient) SendPacketToHost(body);
            }
            catch { }
        }

        public static void BroadcastCompanionDownedState(string npcGuid, bool isDowned) =>
            UpdateCompanionAid(npcGuid, null, isDowned);

        internal static void UpdateCompanionAid(string npcGuid, string characterId, bool isDowned, bool expired = false)
        {
            if (string.IsNullOrEmpty(npcGuid) || IsMultiplayerClient) return;
            try
            {
                // When a downed agent unloads, the recovery callback may only know
                // the character ID. Keep the original NPC key for the whole episode.
                if (!isDowned)
                {
                    string id = string.IsNullOrEmpty(characterId) ? npcGuid : characterId;
                    foreach (var known in CompanionConfigStore.CompanionStates.Values)
                        if (known.IsDownedInMp && string.Equals(known.DownedCharacterId, id, StringComparison.OrdinalIgnoreCase))
                        {
                            npcGuid = known.NpcGuid;
                            break;
                        }
                }
                var st = CompanionConfigStore.GetOrCreateCompanion(npcGuid);
                if (!string.IsNullOrEmpty(characterId)) st.DownedCharacterId = characterId;
                st.IsDownedInMp = isDowned;
                if (IsMultiplayerHost) BroadcastPacketFromHost(DownedPacket(st, expired));
                if (!isDowned) st.DownedCharacterId = null;
            }
            catch { }
        }

        internal static bool InReviveReach(HumanCharacterController rescuer, HumanCharacterController target)
        {
            if (!Il2CppSafe.IsAliveUnity(rescuer) || !Il2CppSafe.IsAliveUnity(target) || rescuer.deadFlag || target.deadFlag ||
                rescuer.Pointer == target.Pointer || !Il2CppSafe.IsAlive(rescuer.characterData) || !Il2CppSafe.IsAlive(target.characterData) ||
                rescuer.characterData.zLevel != target.characterData.zLevel || CharacterAidManager.IsDowned(rescuer)) return false;
            return Vector2.Distance(rescuer.transform.position, target.transform.position) <= 4.6f;
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private static HumanCharacterController GetRemoteRescuer(NetPeer peer)
        {
            if (!IsMultiplayerHost || !Il2CppSafe.IsAlive(peer)) return null;
            var net = NetworkManager.instance;
            var sync = NetPlayerSync.instance;
            if (!Il2CppSafe.IsAliveUnity(net) || !Il2CppSafe.IsAliveUnity(sync)) return null;
            int id = net.GetPeerPlayerId(peer);
            return id != net.localPlayerId && sync.IsRemoteInWorld(id) && sync.TryGetRemoteController(id, out var remote)
                ? remote : null;
        }

        public static bool RequestReviveCompanion(GOAPAgent ag, CompanionRuntimeState st)
        {
            if (!Il2CppSafe.IsAliveUnity(ag) || !Il2CppSafe.IsAliveUnity(ag.humanCharacter) || !Il2CppSafe.IsAlive(ag.npcData))
                return false;
            try
            {
                var localPlayer = GameController.instance?.playerCharacter;
                if (!Il2CppSafe.IsAliveUnity(localPlayer) || localPlayer.deadFlag)
                    return false;
                if (!InReviveReach(localPlayer, ag.humanCharacter) || !PetOwnership.CanManageAsCompanion(ag.npcData, ag))
                    return false;

                string guid = ag.npcData.npcGUID ?? st?.NpcGuid ?? "";
                if (IsMultiplayerClient)
                {
                    guid = DownedGuid(guid, ag.humanCharacter.characterData.characterId);
                    if (string.IsNullOrEmpty(guid)) return false;
                    string safeGuid = guid.Replace("|", "/");
                    string safeCaller = (GetLocalPlayerCharacterId() ?? "").Replace("|", "/");
                    SendPacketToHost($"REVIVE_NPC|{safeGuid}|{safeCaller}");
                    BaseSortingSystem.SetBanner(CompanionConfigStore.L(
                        $"Запрос на реанимацию {st?.LastKnownName ?? "напарника"} отправлен хосту...",
                        $"Sent revive request for {st?.LastKnownName ?? "companion"} to host...",
                        $"已向主机发送扶起 {st?.LastKnownName ?? "队友"} 的请求..."), 3.5f);
                    return true;
                }

                return PerformHostOrLocalCompanionRevive(ag.humanCharacter, st, localPlayer);
            }
            catch { return false; }
        }

        internal static bool PerformHostOrLocalCompanionRevive(HumanCharacterController hc, CompanionRuntimeState st, HumanCharacterController rescuer)
        {
            if (!Il2CppSafe.IsAliveUnity(hc) || hc.deadFlag) return false;
            try
            {
                // A delayed or repeated request must not heal a standing NPC. Only
                // the host's native aid manager owns HP and the actual downed state.
                var aidMgr = CharacterAidManager.instance;
                if (IsMultiplayerClient || !Il2CppSafe.IsAlive(aidMgr) || !InReviveReach(rescuer, hc) ||
                    !CharacterAidManager.IsDowned(hc) || !MultiplayerTeammateAidPatches.IsNonPlayerNpcForAid(hc)) return false;
                var agent = hc.GetCachedGOAPAgent();
                if (!Il2CppSafe.IsAliveUnity(agent) || !PetOwnership.CanManageAsCompanion(agent.npcData, agent) ||
                    agent.npcData.isBandit || st == null || st.IsDismissedOrNotInTeam ||
                    !string.Equals(st.NpcGuid, agent.npcData.npcGUID, StringComparison.OrdinalIgnoreCase) ||
                    (!agent.IsPlayerTeammate() && !IsNpcInAnyActivePlayerTeam(agent.npcData, st.OwnerCharacterId))) return false;
                float pct = Mathf.Max(0.35f, CharacterAidManager.revivePercent);
                aidMgr.ExitDowned(hc, pct, rescuer);
                if (CharacterAidManager.IsDowned(hc)) return false;
                // ExitDowned synchronously fires our postfix on 1.1.5. Only send a
                // fallback when the state still needs clearing (e.g. missing hook).
                if (st.IsDownedInMp) BroadcastCompanionDownedState(st.NpcGuid, false);
                return true;
            }
            catch { return false; }
        }

        public static long PacketsSent { get; private set; }
        public static long PacketsReceived { get; private set; }

        public static int CountHostReplicatedHumanNpcs()
        {
            try
            {
                var sync = ZedZone.Net.NetMonsterSync.instance;
                if (!IsMultiplayerHost || !Il2CppSafe.IsAliveUnity(sync)) return 0;
                int n = 0;
                var squad = SmartChatterSystem.GetActiveTeammateAgents();
                for (int i = 0; i < squad.Count; i++)
                {
                    var hc = squad[i]?.humanCharacter;
                    if (Il2CppSafe.IsAliveUnity(hc) && sync.HostTryGetNetId(hc, out _))
                        n++;
                }
                return n;
            }
            catch { return 0; }
        }

        public static int CountClientBoundHumanPuppets()
        {
            try
            {
                var sync = ZedZone.Net.NetMonsterSync.instance;
                if (!IsMultiplayerClient || !Il2CppSafe.IsAliveUnity(sync) || sync.m_puppets == null) return 0;
                int n = 0;
                foreach (var kv in sync.m_puppets)
                {
                    var p = kv.Value;
                    if (Il2CppSafe.IsAlive(p) && Il2CppSafe.IsAliveUnity(p.controller) &&
                        p.controller.TryCast<HumanCharacterController>() != null)
                        n++;
                }
                return n;
            }
            catch { return 0; }
        }

        public static void SyncCompanionStateChange(CompanionRuntimeState st, bool bumpRevision = true)
        {
            if (st == null || string.IsNullOrEmpty(st.NpcGuid) || !IsMultiplayerOnline) return;
            try
            {
                string ownerId = (st.OwnerCharacterId ?? "").Replace("|", "/");
                string ownerName = (st.OwnerPlayerName ?? "").Replace("|", "/");
                if (ownerName.Length > 20) ownerName = ownerName.Substring(0, 20);
                // Local changes bump the revision (host: authoritative; client: optimistic proposal).
                // Echoes, rejections and full re-syncs repeat the current revision unchanged.
                if (bumpRevision) st.StateRevision++;
                int rev = Math.Max(1, st.StateRevision);
                string sender = (GetLocalPlayerCharacterId() ?? "").Replace("|", "/");
                string ax = st.OrderAnchorPos.x.ToString("F1", CultureInfo.InvariantCulture);
                string ay = st.OrderAnchorPos.y.ToString("F1", CultureInfo.InvariantCulture);
                string dx = st.OrderDirection.x.ToString("F2", CultureInfo.InvariantCulture);
                string dy = st.OrderDirection.y.ToString("F2", CultureInfo.InvariantCulture);
                string hx = st.HomeAnchorPos.x.ToString("F1", CultureInfo.InvariantCulture);
                string hy = st.HomeAnchorPos.y.ToString("F1", CultureInfo.InvariantCulture);
                string body = $"NPC|{st.NpcGuid}|{(int)st.Doctrine}|{ownerId}|{ownerName}|{rev}|{sender}|{(int)st.WorkRole}|{(int)st.ActiveOrder}|{ax}|{ay}|{st.OrderAnchorZ}|{dx}|{dy}|{(int)st.Specialization}|{(int)st.Loadout}|{st.ReserveAmmoMin}|{st.ReserveFoodMin}|{st.ReserveMedMin}|{(int)st.RosterMode}|{hx}|{hy}|{st.HomeAnchorZ}|{(int)st.Fireteam}";
                if (IsMultiplayerHost) BroadcastPacketFromHost(body);
                else if (IsMultiplayerClient) SendPacketToHost(body);
            }
            catch { }
        }

        // Client loot orders are executed at the host's radius. Keep the client's
        // own saved setting untouched so leaving a game restores their solo choice.
        internal static float? HostLootRadius { get; private set; }

        internal static void SyncLootRadius()
        {
            if (IsMultiplayerHost)
                BroadcastPacketFromHost("LOOT_RADIUS|" + CompanionConfigStore.LootSweepRadius.ToString("F1", CultureInfo.InvariantCulture));
        }

        public static void SyncBaseWorkPause(bool paused)
        {
            if (!IsMultiplayerOnline) return;
            string body = "PAUSE|" + (paused ? "1" : "0");
            if (IsMultiplayerHost) BroadcastPacketFromHost(body);
            else if (IsMultiplayerClient) SendPacketToHost(body);
        }

        public static void SyncSquadTacticsConfig()
        {
            if (!IsMultiplayerOnline) return;
            string body = $"TACTICS|{(int)CompanionConfigStore.ActiveFormation}|{(int)CompanionConfigStore.FollowDistance}";
            if (IsMultiplayerHost) BroadcastPacketFromHost(body);
            else if (IsMultiplayerClient) SendPacketToHost(body);
        }

        public static void SendCrossPlayerHeal(HumanCharacterController targetPlayer, float healHp, bool clearWounds, string healerName)
        {
            if (!Il2CppSafe.IsAliveUnity(targetPlayer)) return;
            try
            {
                string targetCharId = targetPlayer.characterData?.characterId ?? "";
                if (string.IsNullOrEmpty(targetCharId)) return;

                string safeHealer = (healerName ?? "NPC").Replace("|", "/");
                if (safeHealer.Length > 20) safeHealer = safeHealer.Substring(0, 20);
                string hpStr = healHp.ToString("F1", CultureInfo.InvariantCulture);
                string body = $"HEAL|{targetCharId}|{hpStr}|{(clearWounds ? 1 : 0)}|{safeHealer}";

                if (IsMultiplayerHost) BroadcastPacketFromHost(body);
                else if (IsMultiplayerClient) SendPacketToHost(body);
            }
            catch { }
        }

        public static void BroadcastAllRulesAndCompanionsFromHost()
        {
            if (!IsMultiplayerHost) return;
            try
            {
                foreach (var kv in CompanionConfigStore.ContainerRules)
                {
                    var r = kv.Value;
                    if (r.Categories == StorageCategory.None && !r.IsDropoffSource) continue;
                    SyncBoxRuleChange(r, null);
                }
                BroadcastPacketFromHost("PAUSE|" + (CompanionConfigStore.BaseWorkPaused ? "1" : "0"));
                SyncLootRadius();
                BroadcastPacketFromHost($"TACTICS|{(int)CompanionConfigStore.ActiveFormation}|{(int)CompanionConfigStore.FollowDistance}");
                foreach (var kv in CompanionConfigStore.CompanionStates)
                {
                    SyncCompanionStateChange(kv.Value, bumpRevision: false);
                    if (kv.Value != null && kv.Value.IsDownedInMp && !string.IsNullOrEmpty(kv.Value.NpcGuid))
                        BroadcastPacketFromHost(DownedPacket(kv.Value));
                }
            }
            catch { }
        }

        public static void SendPacketToHost(string payloadBody)
        {
            if (string.IsNullOrEmpty(payloadBody) || !IsMultiplayerClient) return;
            try
            {
                var net = NetworkManager.instance;
                if (!Il2CppSafe.IsAliveUnity(net)) return;
                var msg = new MsgChat
                {
                    senderId = net.localPlayerId,
                    senderName = net.localPlayerName ?? "Client",
                    text = PacketPrefix + payloadBody
                };
                net.SendToHost(msg, DeliveryMethod.ReliableOrdered, 0);
                PacketsSent++;
            }
            catch { }
        }

        public static void BroadcastPacketFromHost(string payloadBody, NetPeer exceptPeer = null)
        {
            if (string.IsNullOrEmpty(payloadBody) || !IsMultiplayerHost) return;
            try
            {
                var net = NetworkManager.instance;
                if (!Il2CppSafe.IsAliveUnity(net)) return;
                var msg = new MsgChat
                {
                    senderId = net.localPlayerId,
                    senderName = net.localPlayerName ?? "Host",
                    text = PacketPrefix + payloadBody
                };
                net.BroadcastToJoined(msg, exceptPeer, DeliveryMethod.ReliableOrdered, 0);
                PacketsSent++;
            }
            catch { }
        }

        public static bool TryHandleIncomingChatPacket(MsgChat msg, NetPeer senderPeer, bool receivedOnHost)
        {
            if (!Il2CppSafe.IsAlive(msg) || string.IsNullOrEmpty(msg.text)) return false;
            if (!msg.text.StartsWith(PacketPrefix, StringComparison.Ordinal)) return false;

            try
            {
                PacketsReceived++;
                string body = msg.text.Substring(PacketPrefix.Length);
                var parts = body.Split('|');
                if (parts.Length == 0) return true;

                string cmd = parts[0];
                if (cmd == "REQ_SYNC" && receivedOnHost)
                {
                    BroadcastAllRulesAndCompanionsFromHost();
                    return true;
                }

                if (cmd == "BOX" && parts.Length >= 7)
                {
                    string id = parts[1];
                    int.TryParse(parts[2], out int catInt);
                    int.TryParse(parts[3], out int dropInt);
                    int.TryParse(parts[4], out int prio);
                    float.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out float px);
                    float.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture, out float py);
                    string name = parts.Length >= 8 ? parts[7] : "";
                    bool autoCompact = true;
                    if (parts.Length >= 9 && int.TryParse(parts[8], out int compactInt))
                        autoCompact = compactInt != 0;

                    ApplyReceivedBoxRule(id, (StorageCategory)catInt, dropInt != 0, prio, new Vector2(px, py), name, autoCompact);
                    if (receivedOnHost)
                        BroadcastPacketFromHost(body, senderPeer);
                    return true;
                }

                // Pets use native adoption/release and never inherit the human roster's owner.
                if (parts.Length >= 2 && cmd is "NPC" or "NPC_DISMISS" or "NPC_DOWNED" or "REVIVE_NPC")
                {
                    if (string.IsNullOrWhiteSpace(parts[1])) return true;
                    var active = GOAPNPCManager.instance?.activeNPCs;
                    if (active != null && active.TryGetValue(parts[1], out var known) && Il2CppSafe.IsAliveUnity(known) &&
                        !PetOwnership.CanManageAsCompanion(known.npcData, known)) return true;
                }

                if (cmd == "NPC_DISMISS" && parts.Length >= 2)
                {
                    string guid = parts[1];
                    if (!string.IsNullOrEmpty(guid))
                    {
                        var st = CompanionConfigStore.GetOrCreateCompanion(guid);
                        st.OwnerCharacterId = "";
                        st.OwnerPlayerName = "";
                        st.IsDismissedOrNotInTeam = true;
                        st.IsSortingActive = false;
                        st.SortingPhase = 0;
                        CompanionConfigStore.Save();
                    }
                    if (receivedOnHost)
                        BroadcastPacketFromHost(body, senderPeer);
                    return true;
                }

                if (cmd == "NPC" && parts.Length >= 4)
                {
                    string guid = parts[1];
                    int.TryParse(parts[2], out int docInt);
                    string ownerId = parts[3];
                    string ownerName = parts.Length >= 5 ? parts[4] : "";
                    int packetRev = 0;
                    if (parts.Length >= 6) int.TryParse(parts[5], out packetRev);
                    string senderCharId = parts.Length >= 7 ? parts[6] : "";
                    int roleInt = -1;
                    if (parts.Length >= 8 && !int.TryParse(parts[7], out roleInt)) roleInt = -1;
                    int orderInt = -1;
                    if (parts.Length >= 9 && !int.TryParse(parts[8], out orderInt)) orderInt = -1;

                    var st = CompanionConfigStore.GetOrCreateCompanion(guid);
                    if (receivedOnHost)
                    {
                        var decision = DecideCompanionChange(st.OwnerCharacterId, senderCharId, ownerId, st.StateRevision, packetRev);
                        if (decision != CompanionChangeDecision.Accept)
                        {
                            NoteRejectedChange(st, decision);
                            return true;
                        }
                        st.StateRevision = Math.Max(st.StateRevision + 1, packetRev);
                    }
                    else if (packetRev > 0)
                    {
                        // The host is authoritative; never step back below our own optimistic proposal.
                        st.StateRevision = Math.Max(st.StateRevision, packetRev);
                    }
                    st.Doctrine = (TacticalDoctrine)Mathf.Clamp(docInt, 0, 5);
                    if (roleInt >= 0) st.WorkRole = (CompanionWorkRole)Mathf.Clamp(roleInt, 0, 4);
                    if (orderInt >= 0)
                    {
                        var nextOrder = (TacticalOrderKind)Mathf.Clamp(orderInt, 0, 3);
                        if (st.ActiveOrder != nextOrder) st.FallBackArrived = false;
                        st.ActiveOrder = nextOrder;
                        st.OrderIssuedTime = Time.unscaledTime;
                        st.LastOrderMoveProgressTime = Time.unscaledTime;
                        if (parts.Length >= 11 &&
                            float.TryParse(parts[9], NumberStyles.Float, CultureInfo.InvariantCulture, out float ax) &&
                            float.TryParse(parts[10], NumberStyles.Float, CultureInfo.InvariantCulture, out float ay))
                        {
                            st.OrderAnchorPos = new Vector2(ax, ay);
                        }
                        if (parts.Length >= 12 && int.TryParse(parts[11], out int az))
                            st.OrderAnchorZ = az;
                        if (parts.Length >= 14 &&
                            float.TryParse(parts[12], NumberStyles.Float, CultureInfo.InvariantCulture, out float dx) &&
                            float.TryParse(parts[13], NumberStyles.Float, CultureInfo.InvariantCulture, out float dy))
                        {
                            Vector2 dir = new Vector2(dx, dy);
                            if (dir.sqrMagnitude > 0.001f) st.OrderDirection = dir.normalized;
                        }
                    }
                    if (parts.Length >= 15 && int.TryParse(parts[14], out int specInt))
                        st.Specialization = (CompanionSpecialization)Mathf.Clamp(specInt, 0, 4);
                    if (parts.Length >= 16 && int.TryParse(parts[15], out int loadInt))
                        st.Loadout = (PreferredLoadout)Mathf.Clamp(loadInt, 0, 2);
                    if (parts.Length >= 19 &&
                        int.TryParse(parts[16], out int rAmmo) &&
                        int.TryParse(parts[17], out int rFood) &&
                        int.TryParse(parts[18], out int rMed))
                    {
                        st.ReserveAmmoMin = Mathf.Clamp(rAmmo, 0, 200);
                        st.ReserveFoodMin = Mathf.Clamp(rFood, 0, 20);
                        st.ReserveMedMin = Mathf.Clamp(rMed, 0, 20);
                    }
                    if (parts.Length >= 20 && int.TryParse(parts[19], out int rosterInt))
                    {
                        st.RosterMode = (CompanionRosterMode)Mathf.Clamp(rosterInt, 0, 1);
                        if (parts.Length >= 23 &&
                            float.TryParse(parts[20], NumberStyles.Float, CultureInfo.InvariantCulture, out float hx) &&
                            float.TryParse(parts[21], NumberStyles.Float, CultureInfo.InvariantCulture, out float hy) &&
                            int.TryParse(parts[22], out int hz))
                        {
                            st.HomeAnchorPos = new Vector2(hx, hy);
                            st.HomeAnchorZ = hz;
                            st.HasHomeAnchor = st.RosterMode == CompanionRosterMode.CampGarrison || Mathf.Abs(hx) > 0.01f || Mathf.Abs(hy) > 0.01f;
                        }
                    }
                    if (parts.Length >= 24 && int.TryParse(parts[23], out int ftInt))
                    {
                        int clampedFt = Mathf.Clamp(ftInt, 0, 2);
                        if (Enum.IsDefined(typeof(SquadFireteam), clampedFt))
                            st.Fireteam = (SquadFireteam)clampedFt;
                    }
                    else
                    {
                        st.Fireteam = SquadFireteam.None;
                    }
                    if (!string.IsNullOrEmpty(ownerId)) st.OwnerCharacterId = ownerId;
                    if (!string.IsNullOrEmpty(ownerName)) st.OwnerPlayerName = ownerName;

                    if (receivedOnHost && GOAPNPCManager.instance?.activeNPCs != null &&
                        GOAPNPCManager.instance.activeNPCs.TryGetValue(guid, out var ag) && Il2CppSafe.IsAliveUnity(ag))
                    {
                        if (!string.IsNullOrEmpty(ownerId) && Il2CppSafe.IsAlive(ag.npcData))
                            ag.npcData.leaderCharacterGUID = ownerId;
                        CompanionProfileSystem.ApplyPreferredLoadoutAndDoctrine(ag, st);
                    }
                    CompanionConfigStore.Save();
                    if (receivedOnHost)
                        SyncCompanionStateChange(st, bumpRevision: false); // echo the host-stamped revision to everyone, including the sender
                    return true;
                }

                if (cmd == "HEAL" && parts.Length >= 5)
                {
                    string targetCharId = parts[1];
                    float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float hpGain);
                    int.TryParse(parts[3], out int clearWoundsInt);
                    string healerName = parts[4];

                    ApplyReceivedCrossPlayerHeal(targetCharId, hpGain, clearWoundsInt != 0, healerName);
                    if (receivedOnHost)
                        BroadcastPacketFromHost(body, senderPeer);
                    return true;
                }

                if (cmd == "PAUSE" && parts.Length >= 2)
                {
                    BaseWorkManager.SetPaused(parts[1] == "1", fromNetwork: true);
                    if (receivedOnHost)
                        BroadcastPacketFromHost(body, senderPeer);
                    return true;
                }

                if (cmd == "TACTICS" && parts.Length >= 3)
                {
                    if (int.TryParse(parts[1], out int formInt))
                        CompanionConfigStore.ActiveFormation = (SquadFormation)Mathf.Clamp(formInt, 0, 4);
                    if (int.TryParse(parts[2], out int distInt))
                        CompanionConfigStore.FollowDistance = (FollowDistanceMode)Mathf.Clamp(distInt, 0, 3);
                    if (receivedOnHost)
                        BroadcastPacketFromHost(body, senderPeer);
                    return true;
                }

                if (cmd == "SORT" && receivedOnHost)
                {
                    BaseSortingSystem.CommandSortBase(null, null, instant: false);
                    return true;
                }

                if (cmd == "LOOT_RADIUS")
                {
                    if (!receivedOnHost && parts.Length == 2 &&
                        float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float radius) &&
                        float.IsFinite(radius) && radius >= 10f && radius <= 60f) HostLootRadius = radius;
                    return true;
                }

                if (cmd == "LOOT" && receivedOnHost)
                {
                    AutoLootSystem.CommandSweepNearbyLoot(null, CompanionConfigStore.LootSweepRadius);
                    return true;
                }

                if (cmd == "NPC_DOWNED" && parts.Length >= 3)
                {
                    if (receivedOnHost || parts[2] is not ("0" or "1" or "2")) return true;
                    ReceiveAid(parts[1], parts.Length >= 4 ? parts[3] : "", parts[2]);
                    return true;
                }

                if (cmd == "REVIVE_NPC" && parts.Length >= 2 && receivedOnHost)
                {
                    string guid = parts[1];
                    // The sending peer identifies the rescuer. A name/ID from a chat
                    // packet must never substitute a different player or the host.
                    var rescuer = GetRemoteRescuer(senderPeer);
                    if (Il2CppSafe.IsAliveUnity(rescuer) && GOAPNPCManager.instance?.activeNPCs != null &&
                        GOAPNPCManager.instance.activeNPCs.TryGetValue(guid, out var ag) &&
                        Il2CppSafe.IsAliveUnity(ag) && Il2CppSafe.IsAliveUnity(ag.humanCharacter) &&
                        CompanionConfigStore.CompanionStates.TryGetValue(guid, out var st))
                    {
                        PerformHostOrLocalCompanionRevive(ag.humanCharacter, st, rescuer);
                    }
                    return true;
                }
            }
            catch { }
            return true;
        }

        private static void ApplyReceivedBoxRule(string id, StorageCategory cats, bool isDropoff, int prio, Vector2 pos, string name, bool autoCompact = true)
        {
            bool isMarked = isDropoff || cats != StorageCategory.None;
            var rule = CompanionConfigStore.GetOrCreateRule(id, name);
            rule.Categories = cats;
            rule.IsDropoffSource = isDropoff;
            rule.IsMarkedByPlayer = isMarked;
            rule.Priority = Mathf.Clamp(prio, 1, 5);
            rule.AutoCompact = autoCompact;
            if (pos.sqrMagnitude > 0.01f) rule.LastKnownPos = pos;
            if (!string.IsNullOrEmpty(name)) rule.CustomName = name;

            if (pos.sqrMagnitude > 0.01f)
            {
                var tobj = BaseSortingSystem.FindTerrainObjectNearPosition(pos, 1.5f);
                if (Il2CppSafe.IsAliveUnity(tobj))
                {
                    WriteRuleToTerrainObject(tobj, rule);
                    string localId = BaseSortingSystem.GetContainerStableId(tobj.objectData?.inventoryData, tobj);
                    if (!string.IsNullOrEmpty(localId) && !string.Equals(localId, id, StringComparison.OrdinalIgnoreCase))
                    {
                        var localRule = CompanionConfigStore.GetOrCreateRule(localId, name);
                        localRule.Categories = cats;
                        localRule.IsDropoffSource = isDropoff;
                        localRule.IsMarkedByPlayer = isMarked;
                        localRule.Priority = rule.Priority;
                        localRule.LastKnownPos = pos;
                        if (!string.IsNullOrEmpty(name)) localRule.CustomName = name;
                    }
                }
            }
            CompanionConfigStore.Save();
        }

        private static void ApplyReceivedCrossPlayerHeal(string targetCharId, float hpGain, bool clearWounds, string healerName)
        {
            string localId = GetLocalPlayerCharacterId();
            if (!string.Equals(localId, targetCharId, StringComparison.OrdinalIgnoreCase)) return;

            var player = GameController.instance?.playerCharacter;
            if (!Il2CppSafe.IsAliveUnity(player) || player.deadFlag) return;
            var status = player.characterData?.characterStatusData;
            if (!Il2CppSafe.IsAlive(status)) return;

            float maxHp = status.maxhp > 0f ? status.maxhp : 100f;
            status.hp = Mathf.Min(maxHp, status.hp + Mathf.Max(5f, hpGain));
            player.hp = status.hp;
            if (clearWounds)
            {
                try { player.HealAllBodyPartInjuries(); } catch { }
            }
            BaseSortingSystem.SetBanner(CompanionConfigStore.L(
                $"💉 Напарник союзника ({healerName}) перевязал вас (+{Mathf.RoundToInt(hpGain)} HP)!",
                $"💉 Allied companion ({healerName}) patched you up (+{Mathf.RoundToInt(hpGain)} HP)!",
                $"💉 盟友的队友（{healerName}）为你进行了包扎急救（+{Mathf.RoundToInt(hpGain)} HP）！"));
        }
    }
}
