// Generated compile-time declarations only; not a runtime library.
[assembly: System.Reflection.AssemblyVersion("2.0.0.668")]
public static class AidTreatUtil
{
    public static extern bool IsBandageItem(int m_itemId);
    public static extern bool IsMedicalConsumable(int m_itemId);
    public static extern global::CharacterBodyPartData FindBandageTargetPart(global::CharacterData m_characterData);
}
public enum AutoSortMode : int
{
}
public class BasicBuilding : global::UnityEngine.MonoBehaviour
{
    public extern global::Il2CppSystem.Collections.Generic.List<global::BuildingFloor> buildingFloors { get; }
    public extern global::UnityEngine.Transform terrainObjectParent { get; }
    public extern global::UnityEngine.Transform terrainObjectParent_EnterBuildingDisable { get; }
    public static extern global::Il2CppSystem.Collections.Generic.List<global::BasicBuilding> ActiveObjects { get; }
}
public class BasicCharacterController : global::UnityEngine.MonoBehaviour
{
    public extern bool HideOutsideSightFlag { set; }
    public extern bool IsInPlayerInteractRange { get; }
    public extern bool StopAllBleeding();
    public extern bool deadFlag { get; }
    public extern bool isNetPuppet { get; }
    public extern bool isOnScreen { get; set; }
    public extern bool isPlayer { get; }
    public extern float FullHP { get; }
    public extern global::BasicCharacterController.MealBuffResult AddFoodBuffs(global::ItemData m_itemdata);
    public extern global::CharacterData characterData { get; }
    public extern global::GOAPAgent GetCachedGOAPAgent();
    public extern global::ItemAttr weaponAttr { get; set; }
    public extern global::ItemData weaponData { set; }
    public extern global::UnityEngine.Transform hand1Transform { get; }
    public extern global::UnityEngine.Transform hand2Transform { get; }
    public extern global::UnityEngine.Transform rangedWeaponParent { get; }
    public extern global::UnityEngine.Transform spriteParent { get; }
    public extern global::UnityEngine.Vector3 GetTorsePositionOrRoot();
    public extern int standVz { get; }
    public extern void RemoveBuff(int m_buffId);
    public extern void ShowDialogueBubble(string contentStr, float bubbleLastTime = 4f);
    public extern void TeleportTo(global::UnityEngine.Vector2 m_worldPosition, bool m_keepVelocity = false);
    public static extern float playerCharacterInteractDistance { get; }
    public virtual extern float hp { get; set; }
    public virtual extern global::UnityEngine.Vector2 movementInput { get; set; }
    public virtual extern void CharacterDead(global::UnityEngine.Vector2 hitPoint, global::UnityEngine.Vector2 force, bool ignoreDeadFlag = false);
    public virtual extern void OnEnterScreen();
    public virtual extern void OnEnterSight();
    public virtual extern void OnHitByCharacter(global::BasicCharacterController offenseCharacter, float damage, global::UnityEngine.Vector2 force);
    public virtual extern void UpdateHand_RangedWeapon();
    public class MealBuffResult : global::Il2CppSystem.Object
    {
    }
}
public class BasicCharacterController_Frame : global::BasicCharacterController
{
}
public class BasicChunk : global::UnityEngine.MonoBehaviour
{
    public extern global::ChunkData chunkData { get; }
}
public class BasicItem : global::UnityEngine.MonoBehaviour
{
    public extern global::ItemData itemData { get; }
    public extern int standVz { get; }
    public static extern global::Il2CppSystem.Collections.Generic.List<global::BasicItem> ActiveObjects { get; }
}
public class BasicItemUI : global::UnityEngine.MonoBehaviour
{
    public static extern float rangedWeaponHPPercentPerRepair { get; }
    public static extern int rangedWeaponPartsCostPerRepair { get; }
}
public class BasicMeleeWeapon : global::UnityEngine.MonoBehaviour
{
    public extern global::ItemData weaponData { get; }
}
public class BasicRangedWeapon : global::UnityEngine.MonoBehaviour
{
    public extern bool isMalfunction { get; }
    public extern bool isReloading { get; }
    public extern float fireRange { get; }
    public extern global::ItemAttr_RangedWeapon weaponAttr { get; }
    public extern global::ItemData weaponData { get; }
    public static extern int GetInventoryAmmoTotal(global::BasicCharacterController character, global::ItemData weaponData, int m_assignArrowId = -1);
    public static extern int GetLoadedAmmo(global::ItemData m_weaponData);
    public static extern void CoolDownOnMalfunctionCleared(global::ItemData m_weaponData);
}
public class BasicVehicle : global::UnityEngine.MonoBehaviour
{
    public extern bool HasFreePassengerSeat();
    public extern float speedFloat { get; }
    public extern float vehicleBodyWorkHP { get; set; }
    public extern global::HumanCharacterController driverCharacterController { get; }
    public extern global::UnityEngine.Vector2 GetClosestBodyPoint(global::UnityEngine.Vector2 worldPos);
    public extern global::VehicleData vehicleData { get; }
    public extern int passengerSeatLimit { get; }
    public static extern global::Il2CppSystem.Collections.Generic.List<global::BasicVehicle> s_liveVehicles { get; }
}
public class BuffData : global::Il2CppSystem.Object
{
}
public class BuildingFloor : global::UnityEngine.MonoBehaviour
{
    public extern global::Il2CppSystem.Collections.Generic.List<global::TerrainObject> insideTerrainObjectList { get; }
    public extern global::UnityEngine.Transform terrainObjectParent { get; }
}
public class CarrionBossController : global::CarrionCharacterController
{
}
public class CarrionCharacterController : global::BasicCharacterController
{
}
public class CharacterActionManager : global::Il2CppSystem.Object
{
    public extern void ApplyFoodNutrition(global::HumanCharacterController character, global::ItemData foodItemData);
    public extern void BarbecueAction(global::HumanCharacterController character, global::ItemData toolsItem, global::TerrainObject_FirePlace targetFirePlace);
    public extern void BreakDoorAction(global::HumanCharacterController character, global::ItemData toolsItem, global::TerrainObject targetDoor);
    public extern void ItemRepairAction(global::HumanCharacterController character, global::ItemData repairedItem, float repairedDurability, global::Il2CppSystem.Func<bool> consumeMaterials = default, global::Il2CppSystem.Action onRepairApplied = default);
    public extern void PickLockAction(global::HumanCharacterController character, global::ItemData toolsItem, global::TerrainObject targetTerrainObject);
    public extern void ReloadMagazineAction(global::HumanCharacterController character, global::ItemData magazineData, global::InventoryData externalAmmoInventory = default);
    public extern void UseFoodAction(global::HumanCharacterController character, global::ItemData foodItemData, global::Il2CppSystem.Func<bool> settleFood = default);
    public extern void VehicleRepairAction(global::HumanCharacterController character, global::ItemData toolItem, global::BasicVehicle targetVehicle, int repairPartId, global::Il2CppSystem.Func<bool> customRepairSettle = default);
    public static extern bool ConsumeOneFood(global::CharacterData characterData, global::InventoryData sourceInventory, global::ItemData m_itemData);
}
public class CharacterAidManager : global::Il2CppSystem.Object
{
    public extern bool TryClaimRescue(global::HumanCharacterController m_target, global::BasicCharacterController m_rescuer);
    public extern bool TryRegisterResponder(global::HumanCharacterController m_target, global::BasicCharacterController m_candidate);
    public extern int downedCount { get; }
    public extern void BeginDowned(global::HumanCharacterController m_character);
    public extern void ExitDowned(global::HumanCharacterController m_target, float hpPercent, global::BasicCharacterController m_rescuer);
    public extern void ExpireDowned(global::HumanCharacterController m_target);
    public extern void NotifyRevived(global::HumanCharacterController m_target, global::BasicCharacterController m_rescuer);
    public extern void ResolveAllForSaveOrTransition();
    public extern void ResolveSilently(global::HumanCharacterController m_target);
    public extern void Update();
    public static extern bool IsDowned(global::BasicCharacterController m_character);
    public static extern bool TryBeginDowned(global::HumanCharacterController m_character);
    public static extern bool TryGetAidProgress(global::BasicCharacterController m_target, out float progress01);
    public static extern float revivePercent { get; }
    public static extern global::CharacterAidManager instance { get; }
    public static extern void OnCharacterUnloaded(global::HumanCharacterController m_character);
    public static extern void OnDownedHit(global::HumanCharacterController m_victim, float m_damage, global::BasicCharacterController m_attacker, bool m_environmental = false);
}
public class CharacterBodyPartData : global::Il2CppSystem.Object
{
    public extern bool isBleeding { get; }
    public extern bool isWounded { get; }
    public extern global::ItemData bandageData { get; }
}
public class CharacterBodyPartsData : global::Il2CppSystem.Object
{
    public extern global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<global::CharacterBodyPartData> bodypartDataAry { get; }
}
public class CharacterData : global::Il2CppSystem.Object
{
    public extern bool AddTeamNPC(global::GOAPNPCData npcData);
    public extern bool RemoveTeamNPC(global::GOAPNPCData npcData);
    public extern global::BuffData GetBuffDataByBuffID(int buffID);
    public extern global::CharacterBodyPartsData bodypartsData { get; }
    public extern global::CharacterEquipmentData characterEquipmentData { get; }
    public extern global::CharacterStatusData characterStatusData { get; }
    public extern global::Il2CppSystem.Collections.Generic.HashSet<global::GOAPNPCData> teamNPCsTemp { get; }
    public extern global::Il2CppSystem.Collections.Generic.HashSet<string> teamNPCGuids { get; }
    public extern global::Il2CppSystem.Collections.Generic.List<global::InventoryData> GetCarriedInventoryList();
    public extern global::InventoryData inventoryData { get; set; }
    public extern global::UnityEngine.Vector2 characterPosition { set; }
    public extern int camp { get; set; }
    public extern int characterAttrId { get; set; }
    public extern int gender { get; }
    public extern sbyte zLevel { get; set; }
    public extern string GetDisplayName();
    public extern string characterId { get; }
    public extern string characterName { get; }
    public extern void RefreshInventorySize();
    public extern void RefreshTeamData();
    public extern void SyncTeamUI();
    public static extern bool IsHostileCamp(int m_camp);
    public static extern int maxTeamNPCNumber { get; set; }
}
public class CharacterEquipmentData : global::Il2CppSystem.Object
{
    public extern global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<global::ItemData> handheldDeviceItemDataAry { get; }
    public extern global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<global::ItemData> weaponItemDataAry { get; }
    public extern global::Il2CppSystem.Collections.Generic.List<global::ItemData> legItemList { get; }
    public extern global::Il2CppSystem.Collections.Generic.List<global::ItemData> torseItemList { get; }
    public extern global::ItemData GetWeaponData(int index);
    public extern global::ItemData backpackItemData { get; set; }
    public extern global::ItemData cloakItemData { get; set; }
    public extern global::ItemData currentWeaponItemData { get; set; }
    public extern global::ItemData exoskeletonItemData { get; }
    public extern global::ItemData faceMaskItemData { get; set; }
    public extern global::ItemData feetItemData { get; set; }
    public extern global::ItemData hatItemData { get; set; }
    public extern global::ItemData headDecorationItemData { get; }
    public extern global::ItemData legItemData { get; set; }
    public extern global::ItemData lightingToolItemData { get; }
    public extern global::ItemData shieldItemData { get; }
    public extern global::ItemData specialEquipmentItemData { get; }
    public extern global::ItemData thrusterItemData { get; }
    public extern global::ItemData torseItemData { get; set; }
    public extern int currentWeaponIndex { get; }
    public extern int headgearHiddenMode { get; }
    public extern void SetWeaponData(global::ItemData weaponData, int index);
    public static extern int HEADGEAR_HIDE_HAT_MASK { get; }
    public static extern int HEADGEAR_HIDE_HAT_MASK_HELMET { get; }
}
public class CharacterInput : global::UnityEngine.MonoBehaviour
{
    public extern bool anyBlockingPanelOpen { get; }
    public extern bool isInputingText { get; }
    public extern global::HumanCharacterController characterController { get; }
    public extern global::UnityEngine.Vector2 movementInput { set; }
    public static extern global::CharacterInput instance { get; }
}
public class CharacterStatusData : global::Il2CppSystem.Object
{
    public extern float bloodVolume { get; set; }
    public extern float bodyTemperature { get; set; }
    public extern float energy { get; set; }
    public extern float fatigue { get; set; }
    public extern float hp { get; set; }
    public extern float hunger { get; set; }
    public extern float maxEnergy { get; }
    public extern float maxFatigue { get; }
    public extern float maxHunger { get; }
    public extern float maxSanity { get; }
    public extern float maxThirst { get; }
    public extern float maxhp { get; set; }
    public extern float radiationDose { get; set; }
    public extern float sanity { get; set; }
    public extern float thirst { get; set; }
    public static extern float maxBloodVolume { get; }
    public static extern float standardBodyTemperature { get; }
}
public class ChunkData : global::Il2CppSystem.Object
{
    public extern global::Il2CppSystem.Collections.Generic.List<global::TerrainObject> terrainObjectListTemp { get; }
    public extern global::UnityEngine.Transform terrainObjectParent { get; }
}
public sealed class CorpsewheelController : global::BasicCharacterController
{
}
public class CropData : global::Il2CppSystem.Object
{
    public extern float CumulativeStageTime(int stageIndex);
    public extern global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<float> cropStageLengthAry { get; }
}
public class GOAPAction : global::Il2CppSystem.Object
{
    public extern bool actionStarted { get; }
    public extern float actionStartTimeFlag { get; }
    public virtual extern bool Execute(global::GOAPAgent agent);
    public virtual extern void OnActionStarted(global::GOAPAgent agent);
}
public class GOAPAction_ClearDebuff_Burning : global::GOAPAction
{
    public extern GOAPAction_ClearDebuff_Burning();
}
public class GOAPAction_ClearDebuff_Fever : global::GOAPAction
{
    public extern int gulpCount { get; }
    public static extern global::TerrainObject FindWarmSourceCovering(global::UnityEngine.Vector2 position);
    public static extern int maxGulps { get; }
}
public class GOAPAction_FollowLeader : global::GOAPAction
{
    public extern void TryCatchUpTeleport(global::GOAPAgent agent, global::UnityEngine.Vector2 leaderPosition, float leaderDistance, bool bodyFrozen);
}
public class GOAPAction_RangeAttack : global::GOAPAction
{
    public static extern bool EquipBestRangedWeapon(global::GOAPAgent agent);
}
public class GOAPAction_RescueAlly : global::GOAPAction
{
    public extern GOAPAction_RescueAlly();
    public extern global::HumanCharacterController m_target { set; }
}
public class GOAPAction_ReturnToBase : global::GOAPAction
{
}
public class GOAPAction_SearchForFood : global::GOAPAction
{
}
public class GOAPAction_SearchForWater : global::GOAPAction
{
}
public class GOAPAction_Sleep : global::GOAPAction
{
    public extern GOAPAction_Sleep();
}
public class GOAPAction_TakeCover : global::GOAPAction
{
    public extern GOAPAction_TakeCover();
}
public class GOAPAction_TeamOrder_MoveTo : global::GOAPAction
{
    public extern GOAPAction_TeamOrder_MoveTo(global::UnityEngine.Vector2 m_targetPosition);
    public extern global::UnityEngine.Vector2 targetPosition { set; }
}
public class GOAPAction_TeamOrder_ThrowGrenade : global::GOAPAction
{
    public extern GOAPAction_TeamOrder_ThrowGrenade(global::UnityEngine.Vector2 m_targetPosition);
    public extern global::UnityEngine.Vector2 targetPosition { set; }
}
public class GOAPAction_TeamOrder_ThrowHealingSmoke : global::GOAPAction
{
    public extern GOAPAction_TeamOrder_ThrowHealingSmoke(global::UnityEngine.Vector2 m_targetPosition);
    public extern global::UnityEngine.Vector2 targetPosition { set; }
}
public class GOAPAgent : global::UnityEngine.MonoBehaviour
{
    public extern bool CanBringWeaponIntoSlot(global::ItemData m_weaponData);
    public extern bool DrawWeaponViaSlot(global::ItemData m_weaponData);
    public extern bool HasAnyWeaponSlotLock();
    public extern bool HasClearFireLine(global::UnityEngine.Vector3 m_from, global::UnityEngine.Vector3 m_to);
    public extern bool IsInLockedWeaponSlot(global::ItemData m_weaponData);
    public extern bool IsInSight(global::UnityEngine.Vector3 m_targetposition);
    public extern bool IsInWeaponSlot(global::ItemData m_weaponData);
    public extern bool IsPathClear(global::UnityEngine.Vector2 start, global::UnityEngine.Vector2 end, float distanceOffset = 0.1f);
    public extern bool IsPlayerTeammate();
    public extern bool IsTeammateCombatSuppressed();
    public extern bool MoveTo_Direct(global::UnityEngine.Vector2 targetPosition, bool avoidDangerMoveFlag = false, bool eightDirectionFlag = true, bool allowObstacleDemolition = true);
    public extern bool cantFindPath { get; }
    public extern bool downedStateFlag { get; }
    public extern bool executeSelectPriorityGoalFlag { set; }
    public extern bool goalReselectDeferred { set; }
    public extern bool hasNavigationTarget { get; set; }
    public extern float GetThreatLevelByCharacter(global::BasicCharacterController character);
    public extern float defaultSightRange { get; set; }
    public extern float pathfindingBackoffUntil { set; }
    public extern float sightRange { get; }
    public extern global::BasicCharacterController GetMostThreatCharacter();
    public extern global::BasicCharacterController mostThreateningCharacter { get; set; }
    public extern global::GOAPAction forcedAction { get; }
    public extern global::GOAPAgentState agentState { get; }
    public extern global::GOAPGoal SelectPriorityGoalExecute();
    public extern global::GOAPGoal currentGoal { get; }
    public extern global::GOAPGoal followLeaderGoal { get; }
    public extern global::GOAPGoal forcedGoal { get; }
    public extern global::GOAPNPCData npcData { get; set; }
    public extern global::HumanCharacterController humanCharacter { get; }
    public extern global::HumanCharacterController leaderCharacter { get; set; }
    public extern global::Il2CppSystem.Collections.Generic.Dictionary<global::BasicCharacterController, global::GOAPAgent.ThreatData> threatDataDic { get; }
    public extern global::Il2CppSystem.Collections.Generic.List<global::GOAPAction> currentActions { get; }
    public extern global::Il2CppSystem.Collections.Generic.List<global::ItemData> GetAvailableFlashLights();
    public extern global::Il2CppSystem.Collections.Generic.List<global::ItemData> GetDrinkingItems();
    public extern global::Il2CppSystem.Collections.Generic.List<global::ItemData> GetHealingItems();
    public extern global::Il2CppSystem.Collections.Generic.List<global::ItemData> GetRangedWeapons(bool durabilityCheckFlag = true);
    public extern global::Il2CppSystem.ValueTuple<bool, bool> MoveTo(global::UnityEngine.Vector2 targetPosition, float reachPositionDistance = 1.25f, bool avoidDangerMoveFlag = false);
    public extern global::ItemData FindBestMeleeWeapon(out float bestValue);
    public extern global::UnityEngine.Vector2 navigationTarget { get; }
    public extern int frameOffset { get; set; }
    public extern void CheckAndReloadMagazine();
    public extern void LookAtPositionSmoothCompat(global::UnityEngine.Vector2 m_worldPosition, float lerpSpeedFloat);
    public extern void OnLeaderVehicleStateChanged();
    public extern void PullOutWeapon();
    public extern void RefreshThreatsNow();
    public extern void SelectPriorityGoal();
    public extern void SetFollowLeaderColliderSuppressed(bool m_suppressed);
    public extern void SetLeader(global::HumanCharacterController m_leaderCharacter);
    public extern void UpdateAgentSight();
    public extern void UpdateGoal();
    public extern void UpdateVitalStates();
    public static extern global::UnityEngine.LayerMask moveObstacleLayermask { get; }
    public virtual extern global::GOAPAgent.ThreatData SetThreatData(global::BasicCharacterController character);
    public virtual extern void DisableWithLeaderGoals();
    public virtual extern void UpdateAgentState();
    public class ThreatData : global::Il2CppSystem.Object
    {
        public extern float memoryExpirationTimeFlag { set; }
        public extern float threatAffectRange { get; set; }
        public extern float threatLevel { get; set; }
        public extern global::UnityEngine.Vector2 position { set; }
        public extern int zLevel { set; }
    }
}
public class GOAPAgentState : global::Il2CppSystem.Object
{
    public extern bool IsContainerSearchableByNPC(global::TerrainObject terrainObject, global::GOAPAgentState.TeammateLootPolicy lootPolicy, bool searchSpotOnly);
    public extern bool IsTeammateScavengeRestricted();
    public extern global::GOAPNPCData npcData { get; }
    public extern global::Il2CppSystem.Collections.Generic.Dictionary<string, global::Il2CppSystem.Object> states { get; }
    public extern global::UnityEngine.Vector3 agentPosition { get; }
    public extern string basicCommand { get; }
    public extern string combatCommand { get; set; }
    public extern string onetimeCommand { get; }
    public extern string weaponPreference { set; }
    public extern void SetState(string key, bool value);
    public extern void SetState(string key, global::Il2CppSystem.Object value);
    public extern void SetState(string key, global::UnityEngine.Object value);
    public enum TeammateLootPolicy : int
    {
    }
}
public class GOAPAgent_Looter : global::GOAPAgent
{
}
public class GOAPAgent_Pet : global::GOAPAgent
{
    public extern bool CanBoardOwnerVehicle();
    public extern bool NotifyFoodDropped(global::ItemData itemData, global::UnityEngine.Vector3 position);
    public extern bool TryBoardOwnerVehicle();
}
public class GOAPAgent_Survivor : global::GOAPAgent
{
}
public class GOAPGoal : global::Il2CppSystem.Object
{
    public virtual extern bool IsValid(global::GOAPAgent agent);
    public virtual extern float GetPriority(global::GOAPAgentState agentState);
}
public class GOAPGoal_ClearDebuff : global::GOAPGoal
{
    public static extern string feverSuppressedUntilKey { get; }
}
public class GOAPGoal_CollectSpecifiedItem : global::GOAPGoal
{
}
public class GOAPGoal_EliminateThreat : global::GOAPGoal
{
}
public class GOAPGoal_Explore : global::GOAPGoal
{
}
public class GOAPGoal_FollowLeader : global::GOAPGoal
{
}
public class GOAPGoal_LootResource : global::GOAPGoal
{
}
public class GOAPGoal_ReturnToBase : global::GOAPGoal
{
}
public class GOAPGoal_SatisfyNeeds : global::GOAPGoal
{
}
public class GOAPGoal_StayAlive : global::GOAPGoal
{
}
public class GOAPGoal_TerritoryPatrol : global::GOAPGoal
{
}
public class GOAPGoal_WarningHumanEnemy : global::GOAPGoal
{
}
public class GOAPNPCData : global::Il2CppSystem.Object
{
    public extern GOAPNPCData();
    public extern bool isBandit { get; set; }
    public extern bool isStayAtPositionOrder { get; }
    public extern float fatigue { get; set; }
    public extern float health { get; set; }
    public extern float hireAffinity { get; set; }
    public extern float hunger { get; set; }
    public extern float maxHealth { get; }
    public extern float thirst { get; set; }
    public extern global::CharacterData characterData { get; set; }
    public extern global::GOAPAgent agentCache { get; set; }
    public extern global::Il2CppSystem.Collections.Generic.List<global::ItemData> GetDrinkingItems();
    public extern global::Il2CppSystem.Collections.Generic.List<string> GetAllAvailableCommands();
    public extern global::InventoryData GetOrCreateSharedInventory();
    public extern global::InventoryData sharedInventoryData { get; }
    public extern global::PetData petData { get; }
    public extern global::UnityEngine.Vector2 npcPosition { get; set; }
    public extern global::UnityEngine.Vector3 npcStayPosition { get; set; }
    public extern sbyte zLevel { get; set; }
    public extern string basicCommand { get; }
    public extern string combatCommand { get; set; }
    public extern string leaderCharacterGUID { get; set; }
    public extern string npcGUID { get; set; }
    public extern string weaponPreference { get; set; }
    public extern void ExecuteNPCCommand(string commandStr);
    public static extern void AppendDrinkingContainers(global::Il2CppSystem.Collections.Generic.List<global::ItemData> containers, global::Il2CppSystem.Collections.Generic.List<global::ItemData> resultList);
}
public class GOAPNPCManager : global::Il2CppSystem.Object
{
    public extern global::Il2CppSystem.Collections.Generic.Dictionary<string, global::GOAPAgent> activeNPCs { get; }
    public extern global::Il2CppSystem.Collections.Generic.HashSet<global::GOAPNPCData> teammateNPCs { get; }
    public extern void OfflineUseItem(global::GOAPNPCData npcData, global::ItemData itemData);
    public extern void UpdateOfflineNPC(global::GOAPNPCData npcData);
    public static extern bool IsPlayerCharacterData(global::CharacterData cd);
    public static extern bool IsPlayerTeammateData(global::GOAPNPCData npc, global::CharacterData playerData);
    public static extern bool IsStayingBehindOrder(global::GOAPNPCData npcData);
    public static extern global::GOAPNPCManager instance { get; }
}
public class GOAPTeamManager : global::Il2CppSystem.Object
{
    public extern void RemoveTeamMember(global::GOAPAgent agent);
    public static extern global::GOAPTeamManager instance { get; }
}
public class GameController : global::UnityEngine.MonoBehaviour
{
    public extern bool AddItemToPlayer(global::ItemData itemData, bool dropOnFail = true);
    public extern bool RemoveItemDataFromGround(global::ItemData itemData, bool requireEntity = false);
    public extern bool isPlayerInCombat { get; }
    public extern bool isSoftPaused { get; }
    public extern global::GameData gameData { get; }
    public extern global::GameSettingsData gameSettings { get; }
    public extern global::HumanCharacterController playerCharacter { get; }
    public extern global::Il2CppSystem.Collections.Generic.List<global::BasicCharacterController> characterList { get; }
    public extern global::UnityEngine.GameObject DropItem(global::ItemData itemdata, global::UnityEngine.Vector2 dropPosition, float velocityX = 0f, float velocityY = 0f, bool destroyedItem = false, float rotateSpeed = 0f, sbyte zLevel = -128, int standVz = 0);
    public extern global::UnityEngine.Transform terrainObjectsParent { get; }
    public extern void AddCharacter(global::BasicCharacterController character);
    public static extern bool initFinishFlag { get; }
    public static extern global::GameController instance { get; }
}
public class GameData : global::Il2CppSystem.Object
{
    public extern bool initFlag { get; }
    public extern bool isBloodRaining { get; }
    public extern bool isRaining { get; }
    public extern float inGameTime { get; }
    public extern global::CharacterData playerData { get; }
}
public class GameInitPanel : global::UnityEngine.MonoBehaviour
{
    public static extern global::GameInitPanel _instance { get; }
}
public static class GameInputManager
{
    public static extern bool isUsingController { get; }
}
public class GameSettingsData : global::Il2CppSystem.Object
{
    public extern bool windowedBool { get; }
    public extern string languageCode { get; }
}
public class GamepadMouseSimulator : global::UnityEngine.MonoBehaviour
{
    public static extern int lastSyntheticEventFrame { get; }
}
public class GiantZombieController : global::BasicCharacterController
{
}
public static class HudVisibility
{
    public static extern bool mainCanvasHidden { get; }
}
public class HumanCharacterController : global::BasicCharacterController
{
    public extern bool holsterWeapon { get; }
    public extern bool isDriving { get; }
    public extern bool isFlashLightOn { get; }
    public extern bool isRangedWeaponAiming { get; }
    public extern bool isRunning { get; }
    public extern bool isSleeping { get; }
    public extern bool reloadingMagazineFlag { get; }
    public extern bool weaponHolsteredByAid { get; }
    public extern bool weaponHolsteredByBackpack { get; }
    public extern bool weaponHolsteredByDowned { get; }
    public extern global::BasicMeleeWeapon meleeWeapon { get; }
    public extern global::BasicRangedWeapon rangedWeapon { get; }
    public extern global::BasicVehicle drivingVehicle { get; }
    public extern global::UnityEngine.Transform hand1Elbow { get; }
    public extern global::UnityEngine.Transform hand2Elbow { get; }
    public extern global::UnityEngine.Vector2 GetProjectileAimOrigin();
    public extern void ClearWeaponMalfunction(global::BasicRangedWeapon m_rangedWeapon);
    public extern void DrinkLiquidFromContainer(global::ItemData containerData, float drinkVolume);
    public extern void EquipMeleeWeapon(global::ItemData m_weaponData, bool m_equipFromInventory = true);
    public extern void EquipRangedWeapon(global::ItemData m_weaponData, bool m_equipFromInventory = true);
    public extern void EquipWeaponSlot(global::ItemData m_weaponData, int slotIndex);
    public extern void EquipWeapon_WeaponSlot(int slotIndex);
    public extern void ForceWakeupNPC(string m_reason, bool m_force = false);
    public extern void HealAllBodyPartInjuries();
    public extern void LoadEquipments();
    public extern void NetEnterDowned();
    public extern void NetExitDowned(float hpPercent);
    public extern void PlayFarmAction(int action, global::UnityEngine.Vector3 targetWorld, int propItemId, bool propInMainHand);
    public extern void PullOutWeapon();
    public extern void RefreshAllEquippedItemVisuals();
    public extern void RefreshEquipmentGains();
    public extern void RefreshWornFaceMaskSprites(global::ItemData m_itemdata);
    public extern void StartSleepingNPC(float sleepingInGameTimeLength);
    public extern void TurnOffLight();
    public extern void TurnOnLight();
    public extern void UseBandage(global::CharacterBodyPartData bodyPartData, global::ItemData m_bandageData);
    public extern void Wakeup();
    public static extern float defaultDrinkVolume { get; }
}
public class InGameController : global::UnityEngine.MonoBehaviour
{
    public extern bool isPausing { get; }
    public extern bool isReturningToMainMenu { get; }
    public extern global::UnityEngine.Transform itemParent { get; }
    public static extern global::InGameController instance { get; }
}
public class InlineRenameField : global::UnityEngine.MonoBehaviour
{
    public static extern bool IsTyping { get; }
}
public class InteractData : global::Il2CppSystem.Object
{
}
public class InventoryData : global::Il2CppSystem.Object
{
    public extern InventoryData();
    public extern bool IsStackAllowed(global::ItemAttr m_itemAttr);
    public extern bool PassesFeatureLimit(global::ItemAttr attr);
    public extern bool RemoveItem(global::ItemData m_itemData, bool executeOnChangeAction = true);
    public extern bool TryAddItem(global::ItemData m_itemdata, out bool m_partiallyAddedFlag, bool executeOnChange = true, bool executeStack = true);
    public extern bool TryAddItemWithAutoSorting(global::ItemData m_itemdata);
    public extern bool TryAutoSortingWithoutOverflow(bool playerAccessibleFallback, out global::AutoSortMode recommendedMode);
    public extern bool disableStack { get; }
    public extern bool isLocked { get; }
    public extern bool isPlayerInventory { get; }
    public extern global::Il2CppSystem.Collections.Generic.List<global::ItemData> itemList { get; }
    public extern global::UnityEngine.Vector2 worldposition { get; set; }
    public extern int CountFreeCells();
    public extern int inventorySizeX { get; }
    public extern int inventorySizeY { get; }
    public extern string inventoryId { get; set; }
    public extern string inventoryTitleName { get; }
    public extern void NotifyDataChanged(bool executeOnChangeAction, global::ItemData changedItem = default, bool isAddition = true);
    public extern void NotifyItemConsumed(global::ItemData m_snapshot);
    public static extern bool CanMergeStack(global::ItemData a, global::ItemData b);
}
public class InventoryPanel : global::UnityEngine.MonoBehaviour
{
    public virtual extern void Refresh();
}
public class ItemAttr : global::UnityEngine.ScriptableObject
{
    public extern bool IsHeadDecoration { get; }
    public extern bool Repairable { get; }
    public extern bool isMissingMod { get; }
    public extern global::Il2CppSystem.Collections.Generic.Dictionary<global::ItemFeatureType, global::ItemFeature> itemFeatureDataDic { get; }
    public extern global::Il2CppSystem.Collections.Generic.List<global::ItemFeatureType> itemFeatures { get; }
    public extern global::ItemFeature GetItemFeatureByFeatureType(global::ItemFeatureType m_featureType);
    public extern global::ItemType itemType { get; }
    public extern global::RecipeData repairData { get; }
    public extern global::ToolType toolType { get; }
    public extern global::UnityEngine.Vector2Int itemSize { get; }
    public extern int itemId { get; }
    public extern int stackNumber { get; }
    public extern string ItemName { get; }
    public extern string ItemName_EN { get; }
    public extern string itemName { get; }
    public extern string modGuid { get; }
    public extern string modLocaleName { get; }
    public virtual extern float GetRepairedDurabilityPerRepair();
}
public class ItemAttr_Container : global::ItemAttr
{
}
public class ItemAttr_Food : global::ItemAttr
{
    public extern bool badStomach { get; }
    public extern bool healAllInjuries { get; }
    public extern bool isFish { get; }
    public extern bool stopBleeding { get; }
    public extern float bloodVolumeRecover { get; }
    public extern float hp { get; }
    public extern float hunger { get; }
    public extern float thirst { get; }
}
public class ItemAttr_GunPart : global::ItemAttr
{
    public extern float firingDurability { get; }
}
public class ItemAttr_MeleeWeapon : global::ItemAttr
{
}
public class ItemAttr_RangedWeapon : global::ItemAttr
{
    public extern float fireRange { get; }
    public extern float hp { get; }
    public extern global::ItemAttr_RangedWeapon.FeedingType feedingType { get; }
    public extern global::RangedWeaponType weaponType { get; }
    public extern int ammoId { get; }
    public extern int magazineSize { get; }
    public enum FeedingType : int
    {
        Battery = 2,
    }
}
public class ItemData : global::Il2CppSystem.Object
{
    public extern bool deployedFlag { get; }
    public extern float durability { get; set; }
    public extern float itemNumberFloat { get; set; }
    public extern global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<float> properties { get; }
    public extern global::InventoryData inventoryData { get; }
    public extern global::ItemData CopyItemData(global::Il2CppSystem.Collections.Generic.HashSet<global::InventoryData> visited = default);
    public extern int itemId { get; }
    public extern sbyte zLevel { get; }
    public extern string GetItemName();
    public extern string GetProperty(string key);
    public extern void SetProperty(string key, string value);
    public static extern bool IsFoodExpired(global::ItemData itemData, global::ItemAttr attr);
    public static extern bool IsHotMeal(global::ItemData itemData, global::ItemAttr attr);
}
public class ItemFeature : global::UnityEngine.ScriptableObject
{
}
public enum ItemFeatureType : int
{
    Ash = 8,
    Bandage = 7,
    Battery = 10,
    BatteryBox = 11,
    BreakDoor = 2,
    Combustible = 1,
    Crop = 26,
    Decoder = 24,
    Fertilizer = 27,
    FishBait = 23,
    HandheldDevice = 38,
    HeadDecoration = 22,
    LightingTool = 13,
    MeleeWeaponAttachment = 20,
    PetCollar = 28,
    PetFood = 31,
    PetPouch = 30,
    PetVest = 29,
    PickLock = 3,
    PortableCharger = 35,
    SlaughterTool = 18,
    SolarCharger = 36,
    SprayPaint = 21,
    Talkie = 25,
    TirePump = 37,
    VehicleBattery = 14,
    VehicleHeadLight = 15,
    VehicleTire = 16,
}
public class ItemFeature_Battery : global::ItemFeature
{
    public extern float batteryCapacityFloat { get; }
    public static extern float GetBatteryRemainingPower(global::ItemData m_itemdata);
}
public class ItemFeature_HeadDecoration : global::ItemFeature
{
    public extern bool CoverHair { get; }
}
public class ItemManager : global::Il2CppSystem.Object
{
    public extern global::ItemAttr GetItemAttrById(int itemId);
    public extern global::ItemData GetRandomDataByAttr(global::ItemAttr attr, bool randomIntegrate = true, bool fixedLoadout = false);
    public extern int GetCookStateBucket(global::ItemData itemData);
    public static extern global::ItemManager instance { get; }
}
public enum ItemType : int
{
    Ammo = 6,
    Arrow = 10,
    Backpack = 7,
    Cloak = 15,
    Clothing = 5,
    Container = 13,
    Deployable = 12,
    FaceMask = 2,
    Food = 1,
    GunPart = 11,
    Liqiud = 14,
    Magazine = 9,
    Material = 0,
    MeleeWeapon = 3,
    RangedWeapon = 4,
    Throwable = 8,
}
public class KeyMappingPanel : global::UnityEngine.MonoBehaviour
{
    public static extern bool IsCapturingOrJustEnded { get; }
}
public class LoadingInfoPanel : global::UnityEngine.MonoBehaviour
{
    public static extern global::LoadingInfoPanel _instance { get; }
}
public static class LoadingScreenState
{
    public static extern bool IsLoadingOpaque { get; }
    public static extern bool opaqueFlag { get; }
}
public class LockPickingPanel : global::UnityEngine.MonoBehaviour
{
    public static extern bool isHoldingCursor { get; }
}
public class LootInventoryPanel : global::InventoryPanel
{
    public extern string lootObjectName { get; }
    public static extern global::InventoryData CurrentOpenInventoryData { get; }
    public static extern global::LootInventoryPanel _instance { get; }
}
public class MapController : global::UnityEngine.MonoBehaviour
{
    public extern bool IsChangingFloor { get; }
    public extern bool dataInitialized { get; }
    public extern bool isMapSwitchMode { get; }
    public extern bool terrainInitialStreamingDone { get; }
    public extern global::Il2CppSystem.Collections.Generic.List<global::BasicChunk> currentChunkList { get; }
    public extern sbyte currentZLevel { get; }
    public static extern global::MapController instance { get; }
}
public static class ModHeadDecorationRegistry
{
    public static extern global::Il2CppSystem.Collections.Generic.Dictionary<int, global::ModHeadDecorationRegistry.Entry> entries { get; }
    public class Entry : global::Il2CppSystem.Object
    {
    }
}
public class MonsterAttr : global::UnityEngine.ScriptableObject
{
    public extern float monsterThreatLevel { get; set; }
    public extern float monsterThreatRange { get; set; }
}
public class MonsterManager : global::Il2CppSystem.Object
{
    public extern global::MonsterAttr GetMonsterAttrById(int monsterId);
    public static extern global::MonsterManager instance { get; }
}
public class MouseController : global::UnityEngine.MonoBehaviour
{
    public static extern void InvalidateCursorCache();
}
public class NPCCommandManager : global::Il2CppSystem.Object
{
    public static extern string GetCommandDisplayName(string commandStr);
}
public class NPCGearCenterPanel : global::UnityEngine.MonoBehaviour
{
}
public static class NPCGearOwnership
{
    public static extern bool IsLocalPlayerTeammate(global::GOAPNPCData npc);
    public static extern bool IsWeaponSlotLocked(global::GOAPNPCData npc, int slotIndex);
}
public static class NPCGearSession
{
    public static extern bool CanChangeGearNow(global::HumanCharacterController m_npc);
    public static extern bool isActive { get; }
    public static extern global::GOAPAgent npcAgent { get; }
    public static extern global::GOAPNPCData npcData { get; }
    public static extern global::HumanCharacterController npcCharacter { get; }
    public static extern void CloseIfShowing(global::GOAPNPCData npc);
    public static extern void OpenForNPC(global::GOAPNPCData npc);
}
public class PetCharacterController : global::BasicCharacterController_Frame
{
    public extern bool IsHostileToOwner(global::BasicCharacterController m_character);
    public extern bool IsOwnedByLocalPlayer();
    public extern global::GOAPAgent_Pet m_petAgent { get; }
    public extern global::GOAPNPCData npcData { get; }
}
public class PetData : global::Il2CppSystem.Object
{
}
public static class PetSystem
{
    public static extern bool IsEdibleForPet(global::ItemData itemData);
    public static extern bool IsPetFrozen(global::GOAPNPCData npcData);
    public static extern bool IsStrayPet(global::GOAPNPCData npcData);
    public static extern global::Il2CppSystem.Collections.Generic.List<global::GOAPNPCData> GetActivePlayerPetDatas();
    public static extern global::PetCharacterController GetPetInstance(global::GOAPNPCData npcData);
}
public static class PlayerAidInteract
{
    public static extern bool IsTreatFoodTarget(global::HumanCharacterController m_target);
    public static extern global::HumanCharacterController s_target { get; }
    public static extern global::InteractData BuildInteractData(global::HumanCharacterController m_target, int m_kind);
    public static extern int ComputeKind(global::HumanCharacterController m_target);
    public static extern string NameOf(global::BasicCharacterController m_character);
    public static extern void EndLocalAid(bool m_completed, bool m_closeHoldCard = true);
    public static extern void NotifyFailed();
    public static extern void OnEnterInteractRange(global::HumanCharacterController m_target);
}
public class PlayerPanel : global::UnityEngine.MonoBehaviour
{
    public extern bool isNPCGearMode { get; }
    public extern global::NPCGearCenterPanel npcGearCenterPanel { get; }
    public static extern global::PlayerPanel _instance { get; }
}
public class ProductionData : global::Il2CppSystem.Object
{
    public extern bool craftFinishFlag { get; }
    public extern bool isFurnaceBurning { get; }
    public extern float powerInputSufficientFloat { get; }
    public extern global::InventoryData inventoryData1 { get; }
    public extern global::InventoryData inventoryData2 { get; }
    public extern global::InventoryData inventoryData3 { get; }
}
public class ProductionManager : global::Il2CppSystem.Object
{
    public static extern int FindLastCombustibleIndex(global::InventoryData fuelInventory);
}
public enum RangedWeaponType : int
{
    EnergyChargeWeapon = 6,
    EnergyWeapon = 5,
    LiquidWeapon = 8,
}
public class RecipeData : global::Il2CppSystem.Object
{
    public extern global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<int> GetAcceptedItemIds(global::RecipeItemData rid);
    public extern global::Il2CppSystem.Collections.Generic.List<global::RecipeItemData> recipeItems { get; }
}
public class RecipeItemData : global::Il2CppSystem.Object
{
    public extern float itemNumber { get; }
    public extern int itemId { get; }
}
public static class RepairLiquidMaterial
{
    public static extern bool CanSupply(global::ItemData containerData, int liquidItemId, float requiredVolume);
    public static extern bool Consume(global::ItemData containerData, int liquidItemId, float volume);
    public static extern bool IsLiquidMaterial(int itemId);
}
public sealed class SecondIslandEndingDirector : global::UnityEngine.MonoBehaviour
{
    public static extern bool Busy { get; }
}
public static class SecondIslandSecurityGuard
{
    public static extern bool IsGuard(global::CharacterData data);
}
public class StoryModeManager : global::UnityEngine.MonoBehaviour
{
    public static extern bool isSwitchingArea { get; }
}
public class TeamNPCOverheadUI : global::UnityEngine.MonoBehaviour
{
    public extern void Unbind(string npcGuid);
    public static extern global::TeamNPCOverheadUI _instance_k__BackingField { get; }
    public static extern void NotifyRemove(global::GOAPNPCData npcData);
}
public class TeamNPCPanel : global::UnityEngine.MonoBehaviour
{
    public extern global::Il2CppSystem.Collections.Generic.Dictionary<string, global::TeamNPCUI> npcUIDic { get; }
    public extern void ApplyCardVisibility();
    public extern void RefreshHeaderCount();
    public extern void RemoveNPC(global::GOAPNPCData npcData);
    public static extern global::TeamNPCPanel _instance { get; }
}
public class TeamNPCUI : global::UnityEngine.MonoBehaviour
{
}
public class TerrainObject : global::UnityEngine.MonoBehaviour
{
    public extern global::TerrainObjectAttr attr { get; }
    public extern global::TerrainObjectData objectData { get; }
}
public class TerrainObjectAttr : global::UnityEngine.ScriptableObject
{
    public extern string name { get; }
}
public class TerrainObjectData : global::Il2CppSystem.Object
{
    public extern bool isPlayerBuilt { get; }
    public extern global::InventoryData inventoryData { get; }
    public extern global::ProductionData productionData { get; }
    public extern int objectAttrId { get; }
    public extern int standVz { get; }
    public extern sbyte zLayer { get; }
    public extern string GetProperty(int index);
    public extern string terrainObejctGUID { get; }
    public extern void SetProperty(int index, string propertyStr);
}
public class TerrainObject_Corpse : global::TerrainObject
{
}
public class TerrainObject_CorpsePile : global::TerrainObject
{
}
public class TerrainObject_Crop : global::TerrainObject
{
    public extern bool HarvestCore(global::Il2CppSystem.Collections.Generic.List<int> grantItemIds, global::Il2CppSystem.Collections.Generic.List<int> grantItemNumbers);
    public extern bool NetHostHarvest(global::Il2CppSystem.Collections.Generic.List<int> grantItemIds, global::Il2CppSystem.Collections.Generic.List<int> grantItemNumbers);
    public extern bool harvested { get; }
    public extern global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<float> cropStageLengthAry { get; }
    public extern int cropCurrentStage { get; }
}
public class TerrainObject_Door : global::TerrainObject
{
}
public class TerrainObject_Door_UndergroundEntrance : global::TerrainObject_Door
{
    public extern bool GetDownStairState();
    public extern bool GetUpStairState();
    public extern global::UnityEngine.Vector3 GetMigrateDestination(sbyte destLayer);
}
public class TerrainObject_DugShaft : global::TerrainObject_Door_UndergroundEntrance
{
}
public class TerrainObject_FirePlace : global::TerrainObject
{
    public extern bool isBurning { get; }
    public static extern global::Il2CppSystem.Collections.Generic.List<global::TerrainObject_FirePlace> ActiveObjects_FirePlace { get; }
    public virtual extern global::InventoryData fuelInventoryData { get; }
    public virtual extern void OnIgnite();
}
public class TerrainObject_Furniture : global::TerrainObject
{
}
public class TerrainObject_Furniture_Bed : global::TerrainObject_Furniture
{
}
public class TerrainObject_Furniture_Inventory : global::TerrainObject_Furniture
{
    public extern bool isPlayerBuiltContainer { get; }
    public extern void EnsureLootGenerated();
    public virtual extern void LootInventory(global::Il2CppSystem.Object obj);
}
public class TerrainObject_PlantingPot : global::TerrainObject
{
    public extern bool HarvestCore(global::Il2CppSystem.Collections.Generic.List<int> grantItemIds, global::Il2CppSystem.Collections.Generic.List<int> grantItemNumbers);
    public extern bool IsFertilized();
    public extern bool IsHarvested();
    public extern bool NetHostHarvest(global::Il2CppSystem.Collections.Generic.List<int> grantItemIds, global::Il2CppSystem.Collections.Generic.List<int> grantItemNumbers);
    public extern bool NetHostWater();
    public extern float ParseProp(int idx, float fallback);
    public extern global::CropData currentDef { get; }
    public extern void ApplyFertilizer(float growthMultiplier, int bonusYield, int refundItemId);
    public extern void ApplyWatering();
    public static extern int PROP_GROWTH { get; }
    public static extern int PROP_WATERED_UNTIL { get; }
}
public class TerrainObject_Production : global::TerrainObject
{
    public extern bool isPowerSwitchedOn { get; }
    public static extern global::Il2CppSystem.Collections.Generic.List<global::TerrainObject_Production> ActiveObjects_Production { get; }
}
public class TerrainObject_Production_BatteryCharger : global::TerrainObject_Production_Inventory
{
    public extern void UpdateBatteryCharging();
}
public class TerrainObject_Production_ElectricFurnace : global::TerrainObject_Production
{
    public extern global::InventoryData outputInventoryData { get; }
}
public class TerrainObject_Production_Fridge : global::TerrainObject_Production_Furniture
{
    public extern void EnsureLootGeneratedNet();
}
public class TerrainObject_Production_Furnace : global::TerrainObject_Production
{
    public extern global::InventoryData fuelInventoryData { get; }
    public extern global::InventoryData outputInventoryData { get; }
    public extern void OnIgnite();
}
public class TerrainObject_Production_Furniture : global::TerrainObject_Production
{
}
public class TerrainObject_Production_Inventory : global::TerrainObject_Production
{
}
public class TerrainObject_Production_StirlingGenerator : global::TerrainObject_Production
{
    public extern bool isRunning { get; }
    public extern global::InventoryData fuelInventoryData { get; }
    public extern void OnGeneratorStart();
}
public class TerrainObject_WaterWell : global::TerrainObject
{
}
public enum ToolType : int
{
    None = 0,
}
public class VehicleData : global::Il2CppSystem.Object
{
    public extern global::InventoryData inventoryData { get; }
    public extern sbyte zLevel { get; }
}
public class ZombieController : global::BasicCharacterController
{
    public extern global::BasicRangedWeapon rangedWeapon { get; }
}
namespace ZedZone.Net
{
    public class MsgChat : global::Il2CppSystem.Object
    {
        public extern MsgChat();
        public extern int senderId { set; }
        public extern string senderName { set; }
        public extern string text { get; set; }
    }
    public class MsgMonsterSpawn : global::Il2CppSystem.Object
    {
        public extern int netId { get; }
    }
    public class NetChatBar : global::UnityEngine.MonoBehaviour
    {
        public static extern bool isTypingChat { get; }
    }
    public class NetChatSync : global::UnityEngine.MonoBehaviour
    {
    }
    public class NetContainerSync : global::UnityEngine.MonoBehaviour
    {
        public extern global::TerrainObject m_activeLocalObject { get; }
        public static extern bool ClientHasActiveContainer { get; }
        public static extern global::InventoryData ClientActiveReplica { get; }
        public static extern global::TerrainObject ClientActiveLocalObject { get; }
        public static extern global::ZedZone.Net.NetContainerSync instance { get; }
    }
    public class NetMonsterSync : global::UnityEngine.MonoBehaviour
    {
        public extern bool HostTryGetNetId(global::BasicCharacterController controller, out int netId);
        public extern global::Il2CppSystem.Collections.Generic.Dictionary<int, global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte>> m_spawnBytesScratch { get; }
        public extern global::Il2CppSystem.Collections.Generic.Dictionary<int, global::ZedZone.Net.NetMonsterSync.MonsterPuppet> m_puppets { get; }
        public extern void HostResendSpawn(global::BasicCharacterController controller);
        public extern void HostSendEquipment(global::HumanCharacterController controller);
        public static extern global::ZedZone.Net.NetMonsterSync instance { get; }
        public class MonsterPuppet : global::Il2CppSystem.Object
        {
            public extern global::BasicCharacterController controller { get; }
        }
    }
    public class NetPlayerSync : global::UnityEngine.MonoBehaviour
    {
        public extern bool IsRemoteInWorld(int playerId);
        public extern bool TryGetRemoteController(int playerId, out global::HumanCharacterController controller);
        public extern global::Il2CppSystem.Collections.Generic.Dictionary<int, global::ZedZone.Net.NetPlayerSync.RemotePlayer> m_remotes { get; }
        public static extern global::ZedZone.Net.NetPlayerSync instance { get; }
        public static extern int remotePlayerCount { get; }
        public class RemotePlayer : global::Il2CppSystem.Object
        {
            public extern global::CharacterData characterData { get; }
            public extern global::HumanCharacterController controller { get; }
            public extern int playerId { get; }
            public extern string playerName { get; }
        }
    }
    public static class NetSessionConfig
    {
        public static extern bool IsNetworkPlayer(global::BasicCharacterController controller);
    }
    public static class NetShadowLayer
    {
        public static extern void SetShadowCharacter(global::BasicCharacterController character, bool shadow);
    }
    public class NetworkManager : global::UnityEngine.MonoBehaviour
    {
        public extern int GetPeerPlayerId(global::LiteNetLib.NetPeer peer);
        public extern int localPlayerId { get; }
        public extern string localPlayerName { get; }
        public extern void BroadcastToJoined<T>(T msg, global::LiteNetLib.NetPeer except, global::LiteNetLib.DeliveryMethod delivery = (global::LiteNetLib.DeliveryMethod)2, byte channel = 0);
        public extern void SendToHost<T>(T msg, global::LiteNetLib.DeliveryMethod delivery = (global::LiteNetLib.DeliveryMethod)2, byte channel = 0);
        public static extern bool isClient { get; }
        public static extern bool isHost { get; }
        public static extern bool isOnline { get; }
        public static extern global::ZedZone.Net.NetworkManager instance { get; }
    }
}
