using BepInEx;
using BepInEx.Configuration;
using RiskOfOptions;

namespace DroneOnKillPlugin
{
    public static class ModConfig
    {
        internal static ConfigFile sonorousDronesConfig;
        //Header names
        const string CharAllies = "Character Allies";
        const string ItemAllies = "Item Allies";
        const string EquipAllies = "Equipment Allies";
        const string Drones = "Drones";
        
        //Character related allies
        public static ConfigEntry<bool> engiWalkTurretActive;
        public static ConfigEntry<bool> engiStayTurretActive;
        public static ConfigEntry<bool> engiTurretDoubleDrop;
        public static ConfigEntry<bool> operatorCROSSHAIRSActive;
        public static ConfigEntry<bool> operatorDOCActive;
        public static ConfigEntry<bool> operatorCHIRPActive;

        //Item spawned allies
        public static ConfigEntry<bool> beetleGuardActive;
        public static ConfigEntry<bool> bestBuddyActive;
        public static ConfigEntry<bool> quietProbeActive;
        public static ConfigEntry<bool> delightedProbeActive;
        public static ConfigEntry<bool> droneManActive;
        public static ConfigEntry<bool> droneBoyActive;
        public static ConfigEntry<bool> maskMinionsActive;
        public static ConfigEntry<bool> squidTurretActive;
        public static ConfigEntry<bool> alphaConstructActive;
        public static ConfigEntry<bool> zoeaReaverActive;
        public static ConfigEntry<bool> zoeaJailerActive;
        public static ConfigEntry<bool> zoeaDevastatorActive;
        public static ConfigEntry<bool> engiTurretZoeaActive;
        public static ConfigEntry<bool> aurelioniteActive;

        //Equipment spawned allies
        public static ConfigEntry<bool> gooboJRActive;
        public static ConfigEntry<bool> strikeDroneActive;

        //Drones
        public static ConfigEntry<bool> gunnerDroneActive;
        public static ConfigEntry<bool> healingDroneActive;
        public static ConfigEntry<bool> transportDroneActive;
        public static ConfigEntry<bool> gunnerTurretActive;
        public static ConfigEntry<bool> cleanupDroneActive;
        public static ConfigEntry<bool> incineratorDroneActive;
        public static ConfigEntry<bool> missileDroneActive;
        public static ConfigEntry<bool> junkDroneActive;
        public static ConfigEntry<bool> barrierDroneActive;
        public static ConfigEntry<bool> jailerDroneActive;
        public static ConfigEntry<bool> emergencyDroneActive;
        public static ConfigEntry<bool> tc280DroneActive;
        public static ConfigEntry<bool> freezeDroneActive;
        public static ConfigEntry<bool> bombardmentDroneActive;

        public static void Init()
        {

            sonorousDronesConfig = new ConfigFile(Paths.ConfigPath + "\\com.RubyInkay.SonorousDrones.cfg", true);
        //Character Allies
            //Engineer
            engiWalkTurretActive = sonorousDronesConfig.Bind(new ConfigDefinition(CharAllies, "TR58 Carbonizer Turret"), false, new ConfigDescription("Execute the item roll for the TR58 Carbonizer Turret (walking turret)"));
            engiStayTurretActive = sonorousDronesConfig.Bind(new ConfigDefinition(CharAllies, "TR12 Gauss Auto-Turret"), false, new ConfigDescription("Execute the item roll for the TR12 Gauss Auto-Turret (stationary turret)"));
            //Operator
            operatorCROSSHAIRSActive = sonorousDronesConfig.Bind(new ConfigDefinition(CharAllies, "CROSSHAIRS"), true, new ConfigDescription("Execute the item roll for operators CROSSHAIRS drone (gunner drone)"));
            operatorDOCActive = sonorousDronesConfig.Bind(new ConfigDefinition(CharAllies, "DOC"), true, new ConfigDescription("Execute the item roll for the operators DOC drone (healing drone)"));
            operatorCHIRPActive = sonorousDronesConfig.Bind(new ConfigDefinition(CharAllies, "CHIRP"), true, new ConfigDescription("Execute the item roll for the operators CHIRP drone (transport drone)"));

        //Item Allies
            //Green Items
            droneBoyActive = sonorousDronesConfig.Bind(new ConfigDefinition(ItemAllies, "Lt. Droneboy"), true, new ConfigDescription("Execute the item roll for Lt. Droneboy (box of dynamite)"));
            squidTurretActive = sonorousDronesConfig.Bind(new ConfigDefinition(ItemAllies, "Squid Turret"), true, new ConfigDescription("Execute the item roll for the Squid Turret (squid polyp)"));
            //Red Items
            bestBuddyActive = sonorousDronesConfig.Bind(new ConfigDefinition(ItemAllies, "Best Buddy"), true, new ConfigDescription("Execute the item roll for Best Buddy (Orphaned Core)"));
            droneManActive = sonorousDronesConfig.Bind(new ConfigDefinition(ItemAllies, "Col. Droneman"), true, new ConfigDescription("Execute the item roll for the Col. Droneman (Spare Drone Part)"));


        }
    }
}