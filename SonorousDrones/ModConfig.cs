using BepInEx;
using BepInEx.Configuration;
using RiskOfOptions;
using System.IO;

namespace DroneOnKillPlugin
{
    public static class ModConfig
    {
        internal static ConfigFile sonorousDronesConfig;
        //Header names
        public const string CharAllies = "Character Allies";
        public const string ItemAllies = "Item Allies";
        public const string EquipAllies = "Equipment Allies";
        public const string Drones = "Drones";
        public const string Special = "Special settings";
        
        //Character related allies
        public static ConfigEntry<bool> engiWalkTurretActive;
        public static ConfigEntry<bool> engiStayTurretActive;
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
        public static ConfigEntry<bool> aurelioniteActive;

        //Equipment spawned allies
        public static ConfigEntry<bool> gooboJRActive;
        public static ConfigEntry<bool> strikeDroneActive;
        public static ConfigEntry<bool> equipmentDroneActive;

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

        //Special
        public static ConfigEntry<bool> engiTurretDoubleDrop;
        public static ConfigEntry<bool> engiTurretZoeaActive;
        public static ConfigEntry<bool> onlyWhenSpareParts;

        public static void Init()
        {
            if (DroneOnKillPlugin.RoOInstalled)
                InitRoO();

            sonorousDronesConfig = new ConfigFile(Paths.ConfigPath + "\\com.RubyInkay.SonorousDrones.cfg", true);
        // Character Allies
            // Engineer
            engiWalkTurretActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(CharAllies, "TR58 Carbonizer Turret"), false, new ConfigDescription("Execute the item roll for the TR58 Carbonizer Turret (walking turret)"));
            engiStayTurretActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(CharAllies, "TR12 Gauss Auto-Turret"), false, new ConfigDescription("Execute the item roll for the TR12 Gauss Auto-Turret (stationary turret)"));
            // Operator
            operatorCROSSHAIRSActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(CharAllies, "CROSSHAIRS"), true, new ConfigDescription("Execute the item roll for operators CROSSHAIRS drone (gunner drone)"));
            operatorDOCActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(CharAllies, "DOC"), true, new ConfigDescription("Execute the item roll for the operators DOC drone (healing drone)"));
            operatorCHIRPActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(CharAllies, "CHIRP"), true, new ConfigDescription("Execute the item roll for the operators CHIRP drone (transport drone)"));

        // Item Allies
            // Green Items
            droneBoyActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Lt. Droneboy"), true, new ConfigDescription("Execute the item roll for Lt. Droneboy (box of dynamite)"));
            squidTurretActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Squid Turret"), true, new ConfigDescription("Execute the item roll for the Squid Turret (squid polyp)"));
            // Red Items
            bestBuddyActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Best Buddy"), true, new ConfigDescription("Execute the item roll for Best Buddy (Orphaned Core)"));
            droneManActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Col. Droneman"), true, new ConfigDescription("Execute the item roll for Col. Droneman (Spare Drone Part)"));
            maskMinionsActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Happiest Mask Ghosts"), true, new ConfigDescription("Execute the item roll for ghosts spawned from Happiest Mask (Happiest Mask)"));
            // Boss/Yellow Items
            beetleGuardActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Beetle Guard"), true, new ConfigDescription("Execute the item roll for the friendly Beetle Guard (Queen's Gland)"));
            aurelioniteActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Aurelionite"), true, new ConfigDescription("Execute the item roll for Aurelionite (Halcyon Seed)"));
            delightedProbeActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Delighted Probe"), true, new ConfigDescription("Execute the item roll for the Delighted Probe (Empathy Cores)"));
            quietProbeActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Quiet Probe"), true, new ConfigDescription("Execute the item roll for the Quiet Probe (Empathy Cores)"));
            alphaConstructActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Alpha Construct"), true, new ConfigDescription("Execute the item roll for the Alpha Constructs (Defense Nucleus)"));
            // Void Items
            zoeaReaverActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Void Reaver"), true, new ConfigDescription("Execute the item roll for a friendly Void Reaver (Newly Hatched Zoea)"));
            zoeaJailerActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Void Jailer"), true, new ConfigDescription("Execute the item roll for a friendly Void Jailer (Newly Hatched Zoea)"));
            zoeaDevastatorActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(ItemAllies, "Void Devastator"), true, new ConfigDescription("Execute the item roll for a friendly Void Devastator (Newly Hatched Zoea)"));

        // Equipment Allies
            // Goobo Jr.
            gooboJRActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(EquipAllies, "Goobo Jr."), true, new ConfigDescription("Execute the item roll for Gummy Survivors (Goobo Jr.)"));
            // The Back-up
            strikeDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(EquipAllies, "The Back-up"), true, new ConfigDescription("Execute the item roll for Strike Drones (The Back-up)"));
            // Equipment Drone
            equipmentDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(EquipAllies, "Equipment Drone"), true, new ConfigDescription("Execute the item roll for Equipment Drones"));

        // Drones
            // Common Drones
            gunnerTurretActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Gunner Turret"), true, new ConfigDescription("Execute the item roll for Gunner Turrets"));
            gunnerDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Gunner Drone"), true, new ConfigDescription("Execute the item roll for Gunner Drones"));
            healingDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Healing Drone"), true, new ConfigDescription("Execute the item roll for Healing Drones"));
            transportDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Transport Drone"), true, new ConfigDescription("Execute the item roll for Transport Drones"));
            junkDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Junk Drone"), true, new ConfigDescription("Execute the item roll for Junk Drones"));
            // Uncommon Drones
            barrierDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Barrier Drone"), true, new ConfigDescription("Execute the item roll for Barrier Drones"));
            cleanupDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Cleanup Drone"), true, new ConfigDescription("Execute the item roll for Cleanup Drones"));
            emergencyDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Emergency Drone"), true, new ConfigDescription("Execute the item roll for Emergency Drones"));
            incineratorDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Incinerator Drone"), true, new ConfigDescription("Execute the item roll for Incinerator Drones"));
            jailerDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Jailer Drone"), true, new ConfigDescription("Execute the item roll for Jailer Drones"));
            missileDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Missile Drone"), true, new ConfigDescription("Execute the item roll for Missile Drones"));
            // Legendary Drones
            bombardmentDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Bombardment Drone"), true, new ConfigDescription("Execute the item roll for Bombardment Drones"));
            freezeDroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "Freeze Drone"), true, new ConfigDescription("Execute the item roll for Freeze Drones"));
            tc280DroneActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Drones, "TC-280 Prototype"), true, new ConfigDescription("Execute the item roll for TC-280 Prototypes"));

        // Special
            engiTurretDoubleDrop = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Special, "Ignore ally inventory"), false, new ConfigDescription("Execute the item roll even if ally already has a Sonorous Whispers"));
            engiTurretZoeaActive = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Special, "Void Allies of Engineer Turret"), true, new ConfigDescription("Execute the item roll for friendly Void Allies of engineer turrets (Newly Hatched Zoea)"));
            onlyWhenSpareParts = sonorousDronesConfig.BindRoOBool(new ConfigDefinition(Special, "Only when Spare Drone Parts"), false, new ConfigDescription("Execute the item roll only when you have Spare Drone Parts"));
        }

        public static void InitRoO()
        {
            ModSettingsManager.SetModDescription("SonorousDrones");
            try
            {
                string pathString = Path.GetDirectoryName(DroneOnKillPlugin.Instance.Info.Location);
                string iconPath = pathString.Substring(0, pathString.Length - 15);
                var iconStream = File.ReadAllBytes(Path.Combine(iconPath, "icon.png"));
                var tex = new UnityEngine.Texture2D(256, 256);
                UnityEngine.ImageConversion.LoadImage(tex, iconStream);
                var icon = UnityEngine.Sprite.Create(tex, new UnityEngine.Rect(0, 0, 256, 256), new UnityEngine.Vector2(0.5f, 0.5f));
                ModSettingsManager.SetModIcon(icon);
            }
            catch
            {
#if DEBUG
                Log.Debug("Could not find icon image.");
#endif
            }
            return;
        }

        public static ConfigEntry<bool> BindRoOBool(this ConfigFile configFile, ConfigDefinition configDef, bool defaultValue, ConfigDescription configDesc)
        {
            ConfigEntry<bool> entry = configFile.Bind(configDef, defaultValue, configDesc);
            if(DroneOnKillPlugin.RoOInstalled)
                ModSettingsManager.AddOption(new RiskOfOptions.Options.CheckBoxOption(entry), DroneOnKillPlugin.PluginGUID, DroneOnKillPlugin.PluginName);
            return entry;
        }
    }
}