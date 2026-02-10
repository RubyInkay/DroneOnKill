using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using R2API;
using RoR2;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DroneOnKillPlugin
{
    [BepInDependency(LanguageAPI.PluginGUID)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency(RiskOfOptions.PluginInfo.PLUGIN_GUID, BepInDependency.DependencyFlags.SoftDependency)]

    public class DroneOnKillPlugin : BaseUnityPlugin
    {
        public const string PluginGUID = PluginAuthor + "." + PluginName;
        public const string PluginAuthor = "RubyInkay";
        public const string PluginName = "DroneOnKillItems";
        public const string PluginVersion = "1.1.0";

        internal static DroneOnKillPlugin Instance { get; private set; }

        public static bool RoOInstalled => Chainloader.PluginInfos.ContainsKey("com.rune580.riskofoptions");

        private static bool?[] activeAllies = new bool?[227]; //highest ally bodyindex is 226 (friendly void devastator) for now
        private static bool[] specialSettings = new bool[5]; //special settings

        private enum specialSetting
        {
            allyDouble = 0,
            onlySDP = 1,
            goobo = 2,
            happyMask = 3
        }

        // The Awake() method is run at the very start when the game is initialized.
        public void Awake()
        {
            Instance = this;
            for(int i = 0; i < activeAllies.Length; i++)
            {
                activeAllies[i] = null; //create empty settings list
            }
            // Init our logging class so that we can properly log for debugging
#if DEBUG
            Log.Init(Logger);
#endif
            ModConfig.Init();

            // When something is killed, check for team, owner and items + roll for sonorous
            GlobalEventManager.onCharacterDeathGlobal += GlobalEventManager_droneOwnerKillEffect;
            Run.onRunStartGlobal += Run_OnRunStartGlobal_storeSettings;
        }

        private void GlobalEventManager_droneOwnerKillEffect(DamageReport report)
        {
            // If a character was killed by the world or someone without an owner, we shouldn't do anything.
            if (!report.attacker || !report.attackerBody || !report.attackerOwnerMaster)
            {
                return;
            }
            CharacterBody attackerCharacterBody = report.attackerBody; //killer
            if(activeAllies[(int)attackerCharacterBody.bodyIndex]==false || activeAllies[(int)attackerCharacterBody.bodyIndex] == null)
            {
                if (!specialSettings[(int)specialSetting.happyMask])
                { // Happiest mask ghost
                    if (attackerCharacterBody.inventory.GetItemCountEffective(RoR2Content.Items.Ghost) >= 1)
                        return;
                }
                if(!specialSettings[(int)specialSetting.goobo])
                { // Goobo Jr. clone
                    if (attackerCharacterBody.inventory.GetItemCountEffective(DLC1Content.Items.GummyCloneIdentifier) >= 1)
                        return;
                }
                return;
            }
            if(specialSettings[(int)specialSetting.onlySDP])
            {
                if (attackerCharacterBody.inventory.GetItemCountEffective(DLC1Content.Items.DroneWeaponsBoost) == 0)
                    return;
            }
            CharacterBody attackerCharacterOwner = report.attackerOwnerMaster.GetBody(); //killers owner

            if (!attackerCharacterOwner || 
                (!attackerCharacterOwner.isPlayerControlled && 
                (!specialSettings[(int)specialSetting.allyDouble] && 
                !(attackerCharacterBody == RoR2Content.BodyPrefabs.EngiWalkerTurretBody || 
                attackerCharacterBody == RoR2Content.BodyPrefabs.EngiTurretBody)))) //not a player minion
                return;
            if (!specialSettings[(int)specialSetting.allyDouble] && (attackerCharacterBody.bodyIndex == RoR2Content.BodyPrefabs.EngiTurretBody.bodyIndex || attackerCharacterBody.bodyIndex == RoR2Content.BodyPrefabs.EngiWalkerTurretBody.bodyIndex))
                return; //engi turrets have their own sonorous, clover, ultimate meal, purity and eulogy zero
#if DEBUG
            Log.Debug($"Owner of {attackerCharacterBody} is {attackerCharacterOwner}");
#endif
            int sonorousCount = attackerCharacterOwner.inventory.GetItemCountEffective(DLC2Content.Items.ItemDropChanceOnKill); // count the amount of Sonorous Whispers
            if (sonorousCount > 0)
            {
                int cloverCount = attackerCharacterOwner.inventory.GetItemCountEffective(RoR2Content.Items.Clover); // count the 57-leaf clovers
                int purityCount = attackerCharacterOwner.inventory.GetItemCountEffective(RoR2Content.Items.LunarBadLuck); // count the purities
                int ultMealCount = 0;
                if (attackerCharacterOwner.GetBuffCount(DLC3Content.Buffs.UltimateMealBoost) > 0)
                    ultMealCount = attackerCharacterOwner.inventory.GetItemCountEffective(DLC3Content.Items.UltimateMeal); // count active ultimate meals
                int eulogyCount = attackerCharacterOwner.inventory.GetItemCountEffective(DLC1Content.Items.RandomlyLunar); // count the eulogy zeros
                PickupIndex droppedPickupIndex;
                GenericPickupController.CreatePickupInfo droppedItem = new GenericPickupController.CreatePickupInfo();
                if (report.victimIsElite) // if elite, roll for item
                {
                    droppedPickupIndex = RollItem(cloverCount + (2*ultMealCount) - purityCount, isChampion:false, isElite:true, sonorousCount, eulogyCount);
                    droppedItem._pickupState = new UniquePickup(droppedPickupIndex);
                    droppedItem.pickup = new UniquePickup(droppedPickupIndex);
                    droppedItem.position = report.victim.body.corePosition;
                    GenericPickupController.CreatePickup(droppedItem);
                } //spawn item without momentum (sonorous item)
                // vanilla sonorous also rolls seperately for elite and champion
                if (report.victimIsChampion) // if champion, guaranteed item
                {
                    droppedPickupIndex = RollItem(cloverCount + (2*ultMealCount) - purityCount, isChampion:true, isElite:false, sonorousCount, eulogyCount);
                    droppedItem._pickupState = new UniquePickup(droppedPickupIndex);
                    droppedItem.pickup = new UniquePickup(droppedPickupIndex);
                    droppedItem.position = report.victim.body.corePosition;
                    GenericPickupController.CreatePickup(droppedItem);
                } //spawn item without momentum (sonorous item)
            }
            return;
        }

        private PickupIndex RollItem(int luck, bool isChampion, bool isElite, int sonorousCount, int eulogyCount)
        {
            if (isElite || isChampion)
            {
                int rollCount = luck + 1;
                bool succesFullRoll = true;
                if (luck >= 0 && !isChampion)
                {
                    succesFullRoll = false;
                    while (succesFullRoll == false && rollCount > 0)
                    {
                        bool rollResult = (UnityEngine.Random.Range(1, 101) <= sonorousCount + 4); // 5% + 1% per stack
                        succesFullRoll = rollResult;
                        rollCount--;
                    }
                }
                else if(!isChampion)
                {
                    while (rollCount-1 <= 0)
                    {
                        bool rollResult = (UnityEngine.Random.Range(1, 101) <= sonorousCount + 4); // 5% + 1% per stack
                        if (succesFullRoll) // if all rolls returned true, succesFullRoll should still be true
                            succesFullRoll = rollResult;
                        rollCount++;
                    }
                }

                if (isChampion || succesFullRoll == true)
                {
                    bool giveLunarInstead = UnityEngine.Random.Range(0, 100) < (5 * eulogyCount);
                    if (giveLunarInstead) // chance for item to turn into lunar with eulogy (5% + 5% per stack)
                    {
                        return RandomLunarItem();
                    }
                    int rolledItemRarity = UnityEngine.Random.Range(0, 1001); // roll between 1001 possibilities
                    if (rolledItemRarity == 1000) // ~0.1% chance for red item item
                    {
                        return RandomRedItem();
                    }
                    if (rolledItemRarity <= 199) // ~19.9 % chance for green item
                    {
                        return RandomGreenItem();
                    }
                    else // ~80% chance for white item
                    {
                        return RandomWhiteItem();
                    }
                }
            }
            return PickupIndex.none;
        }

        private PickupIndex RandomRedItem()
        { //only take from the list of available red items, (base game + additional dlc enabled)
            List<PickupIndex> availableReds = Run.instance?.availableTier3DropList;
            int redIndex = UnityEngine.Random.Range(0, availableReds.Count());
#if DEBUG
            Log.Info($"Rolled legendary item: {availableReds[redIndex]}");
#endif
            return availableReds[redIndex];
        }

        private PickupIndex RandomGreenItem()
        { //only take from the list of available green items, (base game + additional dlc enabled)
            List<PickupIndex> availableGreens = Run.instance?.availableTier2DropList;
            int greenIndex = UnityEngine.Random.Range(0, availableGreens.Count());
#if DEBUG
            Log.Info($"Rolled uncommon item: {availableGreens[greenIndex]}");
#endif
            return availableGreens[greenIndex];
        }

        private PickupIndex RandomWhiteItem()
        { //only take from the list of available white items, (base game + additional dlc enabled)
            List<PickupIndex> availableWhites = Run.instance?.availableTier1DropList;
            int whiteIndex = UnityEngine.Random.Range(0, availableWhites.Count());
#if DEBUG
            Log.Info($"Rolled common item: {availableWhites[whiteIndex]}");
#endif
            return availableWhites[whiteIndex];
        }

        private PickupIndex RandomLunarItem() // eulogy zero
        { //only take from the list of available lunar items, (base game + additional dlc enabled)
            List<PickupIndex> availableLunars = Run.instance?.availableLunarItemDropList;
            int lunarIndex = UnityEngine.Random.Range(0, availableLunars.Count());
#if DEBUG
            Log.Info($"Rolled lunar item: {availableLunars[lunarIndex]}");
#endif
            return availableLunars[lunarIndex];
        }

        private void Run_OnRunStartGlobal_storeSettings(Run runObject)
        {
            //bodies with bodyindex of allies get checked for droptable
            activeAllies[(int)RoR2Content.BodyPrefabs.EngiTurretBody.bodyIndex] = ModConfig.engiStayTurretActive.Value; //77
            activeAllies[(int)RoR2Content.BodyPrefabs.EngiWalkerTurretBody.bodyIndex] = ModConfig.engiWalkTurretActive.Value; //78
            activeAllies[(int)DLC3Content.BodyPrefabs.DTGunnerDroneBody.bodyIndex] = ModConfig.operatorCROSSHAIRSActive.Value; //48
            activeAllies[(int)DLC3Content.BodyPrefabs.DTHealingDroneBody.bodyIndex] = ModConfig.operatorDOCActive.Value; //52
            activeAllies[(int)DLC3Content.BodyPrefabs.DTHaulerDroneBody.bodyIndex] = ModConfig.operatorCHIRPActive.Value; //50
            activeAllies[(int)LegacyResourcesAPI.Load<GameObject>("Prefabs/CharacterBodies/BeetleGuardAllyBody").GetComponent<CharacterBody>().bodyIndex] = ModConfig.beetleGuardActive.Value; //18
            activeAllies[(int)DLC3Content.BodyPrefabs.FriendUnitBody.bodyIndex] = ModConfig.bestBuddyActive.Value; //93
            activeAllies[(int)LegacyResourcesAPI.Load<GameObject>("Prefabs/CharacterBodies/RoboBallRedBuddyBody").GetComponent<CharacterBody>().bodyIndex] = ModConfig.quietProbeActive.Value; //169
            activeAllies[(int)LegacyResourcesAPI.Load<GameObject>("Prefabs/CharacterBodies/RoboBallGreenBuddyBody").GetComponent<CharacterBody>().bodyIndex] = ModConfig.delightedProbeActive.Value; //167
            activeAllies[(int)DLC1Content.BodyPrefabs.DroneCommanderBody.bodyIndex] = ModConfig.droneManActive.Value; //68
            activeAllies[(int)DLC3Content.BodyPrefabs.DroneBomberBody.bodyIndex] = ModConfig.droneBoyActive.Value; //67
            activeAllies[(int)LegacyResourcesAPI.Load<GameObject>("Prefabs/CharacterBodies/SquidTurretBody").GetComponent<CharacterBody>().bodyIndex] = ModConfig.squidTurretActive.Value; //203
            activeAllies[(int)DLC1Content.BodyPrefabs.MinorConstructOnKillBody.bodyIndex] = ModConfig.alphaConstructActive.Value; //151
            activeAllies[(int)RoR2Content.BodyPrefabs.NullifierAllyBody.bodyIndex] = ModConfig.zoeaReaverActive.Value; //154
            activeAllies[(int)DLC1Content.BodyPrefabs.VoidJailerAllyBody.bodyIndex] = ModConfig.zoeaJailerActive.Value; //224
            activeAllies[(int)DLC1Content.BodyPrefabs.VoidMegaCrabAllyBody.bodyIndex] = ModConfig.zoeaDevastatorActive.Value; //226
            activeAllies[(int)RoR2Content.BodyPrefabs.TitanGoldBody.bodyIndex] = ModConfig.aurelioniteActive.Value; //212
            activeAllies[(int)RoR2Content.BodyPrefabs.BackupDroneBody.bodyIndex] = ModConfig.strikeDroneActive.Value; //8
            activeAllies[(int)RoR2Content.BodyPrefabs.EquipmentDroneBody.bodyIndex] = ModConfig.equipmentDroneActive.Value; //79
            activeAllies[(int)RoR2Content.BodyPrefabs.Turret1Body.bodyIndex] = ModConfig.gunnerTurretActive.Value; //215
            activeAllies[(int)RoR2Content.BodyPrefabs.Drone1Body.bodyIndex] = ModConfig.gunnerDroneActive.Value; //62
            activeAllies[(int)RoR2Content.BodyPrefabs.Drone2Body.bodyIndex] = ModConfig.healingDroneActive.Value; //64
            activeAllies[(int)DLC3Content.BodyPrefabs.HaulerDroneBody.bodyIndex] = ModConfig.transportDroneActive.Value; //107
            activeAllies[(int)DLC3Content.BodyPrefabs.JunkDroneBody.bodyIndex] = ModConfig.junkDroneActive.Value; //123
            activeAllies[(int)DLC3Content.BodyPrefabs.CleanupDroneBody.bodyIndex] = ModConfig.cleanupDroneActive.Value; //40
            activeAllies[(int)RoR2Content.BodyPrefabs.FlameDroneBody.bodyIndex] = ModConfig.incineratorDroneActive.Value; //90
            activeAllies[(int)RoR2Content.BodyPrefabs.MissileDroneBody.bodyIndex] = ModConfig.missileDroneActive.Value; //152
            activeAllies[(int)DLC3Content.BodyPrefabs.RechargeDroneBody.bodyIndex] = ModConfig.barrierDroneActive.Value; //164
            activeAllies[(int)DLC3Content.BodyPrefabs.JailerDroneBody.bodyIndex] = ModConfig.jailerDroneActive.Value; //119
            activeAllies[(int)RoR2Content.BodyPrefabs.EmergencyDroneBody.bodyIndex] = ModConfig.emergencyDroneActive.Value; //72
            activeAllies[(int)RoR2Content.BodyPrefabs.MegaDroneBody.bodyIndex] = ModConfig.tc280DroneActive.Value; //138
            activeAllies[(int)DLC3Content.BodyPrefabs.CopycatDroneBody.bodyIndex] = ModConfig.freezeDroneActive.Value; //44
            activeAllies[(int)DLC3Content.BodyPrefabs.BombardmentDroneBody.bodyIndex] = ModConfig.bombardmentDroneActive.Value; //26

            //these need additional logic
            specialSettings[(int)specialSetting.happyMask] = ModConfig.maskMinionsActive.Value;
            specialSettings[(int)specialSetting.goobo] = ModConfig.gooboJRActive.Value;
            specialSettings[(int)specialSetting.onlySDP] = ModConfig.onlyWhenSpareParts.Value;

            //additional settings (different list)
            specialSettings[(int)specialSetting.allyDouble] = ModConfig.allyDoubleDrop.Value; //

#if DEBUG
            Log.Info($"Engi Stationary Turret: {RoR2Content.BodyPrefabs.EngiTurretBody.bodyIndex}"); //77
            Log.Info($"Engi Walking Turret: {RoR2Content.BodyPrefabs.EngiWalkerTurretBody.bodyIndex}"); //78
            Log.Info($"Operator CROSSHAIRS Drone: {DLC3Content.BodyPrefabs.DTGunnerDroneBody.bodyIndex}"); //48
            Log.Info($"Operator DOC Drone: {DLC3Content.BodyPrefabs.DTHealingDroneBody.bodyIndex}"); //52
            Log.Info($"Operator CHIRP Drone: {DLC3Content.BodyPrefabs.DTHaulerDroneBody.bodyIndex}"); //50
            Log.Info($"Beetle Guard: {LegacyResourcesAPI.Load<GameObject>("Prefabs/CharacterBodies/BeetleGuardAllyBody").GetComponent<CharacterBody>().bodyIndex}"); //18
            Log.Info($"Best Buddy: {DLC3Content.BodyPrefabs.FriendUnitBody.bodyIndex}"); //93
            Log.Info($"Quiet Probe: {LegacyResourcesAPI.Load<GameObject>("Prefabs/CharacterBodies/RoboBallRedBuddyBody").GetComponent<CharacterBody>().bodyIndex}"); //169
            Log.Info($"Delighted Probe: {LegacyResourcesAPI.Load<GameObject>("Prefabs/CharacterBodies/RoboBallGreenBuddyBody").GetComponent<CharacterBody>().bodyIndex}"); //167
            Log.Info($"Col. Droneman: {DLC1Content.BodyPrefabs.DroneCommanderBody.bodyIndex}"); //68
            Log.Info($"Lt. Droneboy: {DLC3Content.BodyPrefabs.DroneBomberBody.bodyIndex}"); //67
            Log.Info($"Squid Turret: {LegacyResourcesAPI.Load<GameObject>("Prefabs/CharacterBodies/SquidTurretBody").GetComponent<CharacterBody>().bodyIndex}"); //203
            Log.Info($"Defense Nucleus Construct: {DLC1Content.BodyPrefabs.MinorConstructOnKillBody.bodyIndex}"); //151
            Log.Info($"Newly Hatched Zoea Reaver: {RoR2Content.BodyPrefabs.NullifierAllyBody.bodyIndex}"); //154
            Log.Info($"Newly Hatched Zoea Jailer: {DLC1Content.BodyPrefabs.VoidJailerAllyBody.bodyIndex}"); //224
            Log.Info($"Newly Hatched Zoea Devastator: {DLC1Content.BodyPrefabs.VoidMegaCrabAllyBody.bodyIndex}"); //226
            Log.Info($"Aurelionite: {RoR2Content.BodyPrefabs.TitanGoldBody.bodyIndex}"); //212
            Log.Info($"Strike Drone: {RoR2Content.BodyPrefabs.BackupDroneBody.bodyIndex}"); //8
            Log.Info($"Equipment Drone: {RoR2Content.BodyPrefabs.EquipmentDroneBody.bodyIndex}"); //79
            Log.Info($"Gunner Turret: {RoR2Content.BodyPrefabs.Turret1Body.bodyIndex}"); //215
            Log.Info($"Gunner Drone: {RoR2Content.BodyPrefabs.Drone1Body.bodyIndex}"); //62
            Log.Info($"Healing Drone: {RoR2Content.BodyPrefabs.Drone2Body.bodyIndex}"); //64
            Log.Info($"Transport Drone: {DLC3Content.BodyPrefabs.HaulerDroneBody.bodyIndex}"); //107
            Log.Info($"Junk Drone: {DLC3Content.BodyPrefabs.JunkDroneBody.bodyIndex}"); //123
            Log.Info($"Cleanup Drone: {DLC3Content.BodyPrefabs.CleanupDroneBody.bodyIndex}"); //40
            Log.Info($"Incinerator Drone: {RoR2Content.BodyPrefabs.FlameDroneBody.bodyIndex}"); //90
            Log.Info($"Missile Drone: {RoR2Content.BodyPrefabs.MissileDroneBody.bodyIndex}"); //152
            Log.Info($"Barrier Drone: {DLC3Content.BodyPrefabs.RechargeDroneBody.bodyIndex}"); //164
            Log.Info($"Jailer Drone: {DLC3Content.BodyPrefabs.JailerDroneBody.bodyIndex}"); //119
            Log.Info($"Emergency Drone: {RoR2Content.BodyPrefabs.EmergencyDroneBody.bodyIndex}"); //72
            Log.Info($"TC-280 Prototype: {RoR2Content.BodyPrefabs.MegaDroneBody.bodyIndex}"); //138
            Log.Info($"Freeze Drone: {DLC3Content.BodyPrefabs.CopycatDroneBody.bodyIndex}"); //44
            Log.Info($"Bombardement Drone: {DLC3Content.BodyPrefabs.BombardmentDroneBody.bodyIndex}"); //26
#endif
        }
    }
}
