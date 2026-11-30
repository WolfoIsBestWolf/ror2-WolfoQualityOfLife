using RoR2;
namespace WQoL_Gameplay
{
    public class PrismaticTrial
    {
        public static void AllowPrismaticTrials()
        {
            if (!WConfig.cfgPrismatic.Value)
            {
                return;
            }
            On.RoR2.UI.WeeklyRunScreenController.OnEnable += (orig, self) =>
            {
                UnityEngine.Object.Destroy(self.leaderboard.gameObject.transform.parent.parent.gameObject);
                self.enabled = false;
            };
            On.RoR2.WeeklyRun.GetCurrentSeedCycle += (orig) =>
            {
                return (uint)(WeeklyRun.now.Ticks);
            };
            On.RoR2.WeeklyRun.ClientSubmitLeaderboardScore += (orig, self, runReport) =>
            {
                return;
            };
            On.RoR2.DisableIfGameModded.OnEnable += (orig, self) =>
            {
                return;
            };
        }

        
    }
}
