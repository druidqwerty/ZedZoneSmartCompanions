using System;
using UnityEngine;

namespace ZedZone.SmartCompanions.UiSmoke
{
    internal static class PetOwnershipChecks
    {
        public static void Run()
        {
            string key = "sc_pet_check_" + Guid.NewGuid().ToString("N");
            var go = new GameObject("PetOwnershipFixture");
            try
            {
                go.SetActive(false);
                var agent = go.AddComponent<GOAPAgent>();
                var data = new GOAPNPCData
                {
                    npcGUID = key, leaderCharacterGUID = "fixture_owner", agentCache = agent,
                    characterData = new CharacterData { characterName = "Fixture" }, petData = new PetData()
                };
                agent.npcData = data;
                var states = CompanionConfigStore.CompanionStates;
                // A base agent with pet data must be excluded even before the subclass is available.
                MultiplayerSyncSystem.SyncCompanionOwnerAndLeader(agent);
                if (states.ContainsKey(key) || data.leaderCharacterGUID != "fixture_owner")
                    throw new InvalidOperationException("Pet registered as a human companion or owner changed");

                var stale = CompanionConfigStore.GetOrCreateCompanion(key);
                stale.OwnerCharacterId = "fixture_owner";
                data.leaderCharacterGUID = null;
                if (PetOwnership.CanManageAsCompanion(data, agent))
                    throw new InvalidOperationException("Released pet misclassified as a human");
                for (int i = 0; i < 3; i++) MultiplayerSyncSystem.SyncCompanionOwnerAndLeader(agent);
                if (!string.IsNullOrEmpty(data.leaderCharacterGUID) || stale.IsDismissedOrNotInTeam || stale.OwnerCharacterId != "fixture_owner")
                    throw new InvalidOperationException("Released pet entered the human leader recovery path");

                data.leaderCharacterGUID = "fixture_other_owner";
                MultiplayerSyncSystem.SyncCompanionOwnerAndLeader(agent);
                if (data.leaderCharacterGUID != "fixture_other_owner" || stale.OwnerCharacterId != "fixture_owner")
                    throw new InvalidOperationException("Native adoption was overridden");

                states.Remove(key);
                data.petData = null;
                MultiplayerSyncSystem.SyncCompanionOwnerAndLeader(agent);
                if (!states.TryGetValue(key, out var human) || human.OwnerCharacterId != "fixture_other_owner")
                    throw new InvalidOperationException("Human companion owner binding regressed");
            }
            finally
            {
                CompanionConfigStore.CompanionStates.Remove(key);
                UnityEngine.Object.Destroy(go);
            }
        }
    }
}
