using BepInEx;
using BepInEx.Bootstrap;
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
        // The Awake() method is run at the very start when the game is initialized.
        public void Awake()
        {
            Instance = this;
            // Init our logging class so that we can properly log for debugging
#if DEBUG
            Log.Init(Logger);
#endif
            ModConfig.Init();

            // When something is killed, check for team, owner and items + roll for sonorous
            GlobalEventManager.onCharacterDeathGlobal += GlobalEventManager_droneOwnerKillEffect;
        }

        private void GlobalEventManager_droneOwnerKillEffect(DamageReport report)
        {
            // If a character was killed by the world or someone without an owner, we shouldn't do anything.
            if (!report.attacker || !report.attackerBody || !report.attackerOwnerMaster)
            {
                return;
            }
            CharacterBody attackerCharacterBody = report.attackerBody; //killer
            CharacterBody attackerCharacterOwner = report.attackerOwnerMaster.GetBody(); //killers owner
            if (!attackerCharacterOwner || !attackerCharacterOwner.isPlayerControlled) //not a player minion
                return;
            if (attackerCharacterBody.bodyIndex == RoR2Content.BodyPrefabs.EngiTurretBody.bodyIndex || attackerCharacterBody.bodyIndex == RoR2Content.BodyPrefabs.EngiWalkerTurretBody.bodyIndex)
                return; //engi turrets have their own sonorous, clover, ultimate meal, purity and eulogy zero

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
                    RoR2.GenericPickupController.CreatePickup(droppedItem);
                } //spawn item without momentum (sonorous item)
                // vanilla sonorous also rolls seperately for elite and champion
                if (report.victimIsChampion) // if champion, guaranteed item
                {
                    droppedPickupIndex = RollItem(cloverCount + (2*ultMealCount) - purityCount, isChampion:true, isElite:false, sonorousCount, eulogyCount);
                    droppedItem._pickupState = new UniquePickup(droppedPickupIndex);
                    droppedItem.pickup = new UniquePickup(droppedPickupIndex);
                    droppedItem.position = report.victim.body.corePosition;
                    RoR2.GenericPickupController.CreatePickup(droppedItem);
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
    }
}
