namespace ZedZone.SmartCompanions
{
    public static class PetOwnership
    {
        // Pets also run GOAPAgent.UpdateLeaderState. An empty leader after ReleasePet is
        // intentional; only the native pet system may restore it (e.g. after adoption).
        public static bool CanManageAsCompanion(GOAPNPCData data, GOAPAgent agent = null)
        {
            try
            {
                if (!Il2CppSafe.IsAlive(data) || Il2CppSafe.IsAlive(data.petData)) return false;
                agent ??= data.agentCache;
                return !Il2CppSafe.IsAliveUnity(agent) || agent.TryCast<GOAPAgent_Pet>() == null;
            }
            catch { return false; }
        }

        internal static bool IsActiveLocalPet(GOAPNPCData data, PetCharacterController pet)
        {
            try
            {
                if (!Il2CppSafe.IsAlive(data) || !Il2CppSafe.IsAlive(data.petData) ||
                    !Il2CppSafe.IsAliveUnity(pet) || pet.deadFlag || !pet.IsOwnedByLocalPlayer() ||
                    PetSystem.IsStrayPet(data) || PetSystem.IsPetFrozen(data)) return false;
                var current = pet.npcData;
                return Il2CppSafe.IsAlive(current) && current.Pointer == data.Pointer;
            }
            catch { return false; }
        }
    }
}
