using BepInEx;
using BepInEx.Configuration;
using RiskOfOptions;
using RiskOfOptions.Options;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace WQoL_Gameplay
{
    public class WConfig
    {

        public static ConfigFile ConfigFile = new ConfigFile(Paths.ConfigPath + "\\Wolfo.WolfoQoL_Gameplay.cfg", true);


        //public static ConfigEntry<bool> CancelGeyserLock_Jump;
        //public static ConfigEntry<bool> CancelGeyserLock_Skill;
        public static ConfigEntry<bool> cfgTeleportItems;
        public static ConfigEntry<bool> cfgTeleportDrones;
        public static ConfigEntry<bool> cfgLava;
        //public static ConfigEntry<bool> cfgRedWhip;

        public static ConfigEntry<EclipseArtifact> EclipseAllowArtifacts;
        public static ConfigEntry<bool> cfgPrismatic;




        public static ConfigEntry<bool> EclipseAllowArtifactWorld;
        public static ConfigEntry<bool> EclipseAllowMS;
        public static ConfigEntry<bool> EclipseAllowBeads;
        public static ConfigEntry<bool> EclipseAllowEndDLC1;
        public static ConfigEntry<bool> EclipseAllowEndDLC2;
        public static ConfigEntry<bool> EclipseAllowEndDLC3;
        public static ConfigEntry<bool> EclipseAllowEndDLC4;

        public enum EclipseArtifact
        {
            Off,
            NoCommand,
            All,
        }

        public static void Start()
        {
            WGQoLMain.Log.LogMessage("WQoL InitConfig");

            InitConfig();


        }


        public static void InitConfig()
        {
            #region Eclipse
            EclipseAllowBeads = ConfigFile.Bind(
                "Eclipse",
                "Allow Beads of Fealty",
                true,
                "Allow Beads of Fealty to drop in Eclipse runs."
            );
            EclipseAllowMS = ConfigFile.Bind(
                "Eclipse",
                "Allow Moment Fractured",
                true,
                "Allow the Celestial Portal to spawn in Eclipse runs."
            );
            EclipseAllowArtifactWorld = ConfigFile.Bind(
                "Eclipse",
                "Allow Bulwarks Ambry",
                true,
                "Allows travel to Bulwark's Ambry in Eclipse runs."
            );
            EclipseAllowEndDLC1 = ConfigFile.Bind(
                "Eclipse",
                "Allow Void Locus",
                true,
                "Allow Void Locust Portals to spawn in Eclipse runs."
            );
            EclipseAllowEndDLC2 = ConfigFile.Bind(
                "Eclipse",
                "Allow Prime Meridian ending",
                true,
                "Allows you to win Eclipse runs after defeating False Son."
            );
            EclipseAllowEndDLC3 = ConfigFile.Bind(
                "Eclipse",
                "Allow Solus Heart ending",
                true,
                "Allows you to win Eclipse runs after defeating Solus Heart."
            );
            EclipseAllowEndDLC4 = ConfigFile.Bind(
                "Eclipse",
                "Allow Anima Harvester ending",
                true,
                "Allows you to win Eclipse runs after defeating Anima Harvester."
            );



            #endregion

            /* CancelGeyserLock_Jump = ConfigFile_Client.Bind(
                 "Other",
                 "Regain Air Control from Jumping",
                 true,
                 "Using midair jump unlocks air movement if locked by Geyser. Such as Hopoo Feather"
             );
             CancelGeyserLock_Skill = ConfigFile_Client.Bind(
                 "Other",
                 "Regain Air Control from Skills",
                 true,
                 "Using utility skills unlocks air movement if locked by Geyser."
             );*/
            cfgTeleportDrones = ConfigFile.Bind(
                "Main",
                "Teleport off-map Items",
                true,
                "Items will teleport if they fall of the map."
            );
            cfgTeleportDrones = ConfigFile.Bind(
                 "Main",
                 "Teleport dead Drones",
                 true,
                 "Dead drones will teleport if they fall of the map."
             );
            EclipseAllowArtifacts = ConfigFile.Bind(
                "Eclipse",
                "Eclipse Artifacts",
                EclipseArtifact.NoCommand,
                "Allows some artifacts to be voted for in Eclipse.\nJust ones that are purely challenge or variety. (And are compatible with the mode).\n\nOption to enable most artifacts if desired."
            );
            cfgPrismatic = ConfigFile.Bind(
                "Main",
                "Prismatic Trials",
                true,
                "Allow Prismatic Trials during modded."
            );
            cfgLava = ConfigFile.Bind(
                "Main",
                "Lava Damage Consistency",
                true,
                "Makes damage for minions 2% instead of 10%, which matches what enemies take.\n\nPrimarily done for Artifact of Devotion"
            );
            /*cfgRedWhip = ConfigFile.Bind(
                "Main",
                "Red Whip Consistency",
                true,
                "More non damaging moves no longer put you into combat.\n\nREX Util\nLoader Secondary\nRailgunner Zoom"
            );*/


        }



        public static void RiskConfig()
        {
            ModSettingsManager.SetModIcon(Addressables.LoadAssetAsync<Sprite>(key: "0630116480f210e489cde8f7e69e28a9").WaitForCompletion());
            ModSettingsManager.SetModDescription("Random assortment of gameplay quality of life.");

            List<ConfigEntry<bool>> noReset = new List<ConfigEntry<bool>>()
            {
                //CancelGeyserLock_Skill,

            };

            var entries = ConfigFile.GetConfigEntries();
            //WGQoLMain.log.LogMessage("Config Values Total : " + entries.Length);
            //WGQoLMain.log.LogMessage("Config Values Reset : " + (resetB.Count));
            foreach (ConfigEntryBase entry in entries)
            {
                if (entry.SettingType == typeof(bool))
                {
                    var temp = (ConfigEntry<bool>)entry;
                    ModSettingsManager.AddOption(new CheckBoxOption(temp, true));
                }
                else if (entry.SettingType == typeof(int))
                {
                    ModSettingsManager.AddOption(new IntFieldOption((ConfigEntry<int>)entry, false));
                }
                else if (entry.SettingType == typeof(float))
                {
                    ModSettingsManager.AddOption(new FloatFieldOption((ConfigEntry<float>)entry, false));
                }
                else if (entry.SettingType == typeof(EclipseArtifact))
                {
                    ModSettingsManager.AddOption(new ChoiceOption((ConfigEntry<EclipseArtifact>)entry, false));
                }
                else
                {
                    WGQoLMain.Log.LogWarning("Could not add config " + entry.Definition.Key + " of type : " + entry.SettingType);
                }
            }


        }







    }

}
