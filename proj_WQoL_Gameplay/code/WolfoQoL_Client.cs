using BepInEx;
using BepInEx.Logging;
using R2API.Utils;
using RoR2;
using System.Security;
using System.Security.Permissions;


#pragma warning disable CS0618 // Type or member is obsolete
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618 // Type or member is obsolete
[module: UnverifiableCode]

namespace WQoL_Gameplay
{
    [BepInPlugin("Wolfo.WolfoQoL_Gameplay", "WolfoQoL_Gameplay", "1.2.0")]
    [NetworkCompatibility(CompatibilityLevel.NoNeedForSync, VersionStrictness.DifferentModVersionsAreOk)]
    public class WGQoLMain : BaseUnityPlugin
    {
        public static ManualLogSource Log;


        public void Awake()
        {
            Log = Logger;

            WConfig.Start();


            GameplayQualityOfLife.Start();

            PrismaticTrial.AllowPrismaticTrials();
            Eclipse.Start();

            GameModeCatalog.availability.CallWhenAvailable(WConfig.RiskConfig);

            ClassicStageInfo.contentSourceMixLimitDefault = int.MaxValue;

        }



    }


}