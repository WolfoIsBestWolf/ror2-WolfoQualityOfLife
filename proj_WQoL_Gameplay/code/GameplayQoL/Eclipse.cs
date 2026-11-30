using MonoMod.Cil;
using RoR2;
using System;
using UnityEngine;
using UnityEngine.Networking;

namespace WQoL_Gameplay
{
    public class Eclipse
    {

        public static void Start()
        {
            On.RoR2.EclipseRun.OverrideRuleChoices += AllowCertainEclipseArtifacts;
            IL.RoR2.EclipseRun.OverrideRuleChoices += EclipseRun_DontRemoveArtifacts;

            On.RoR2.EclipseRun.Start += EclipseAllowAltEndings;
            IL.EntityStates.ShrineRebirth.RevealRebirthShriine.OnEnter += AllowDLC2End;
            IL.RoR2.ChampRushSacrificeEndingListener.FixedUpdate += AllowDLC4End;
        }

        public static void EclipseAllowAltEndings(On.RoR2.EclipseRun.orig_Start orig, EclipseRun self)
        {
            orig(self);
            if (NetworkServer.active)
            {
                if (WConfig.EclipseAllowArtifactWorld.Value)
                {
                    self.ResetEventFlag("NoArtifactWorld");
                }
                if (WConfig.EclipseAllowMS.Value)
                {
                    self.ResetEventFlag("NoMysterySpace");
                }
                if (WConfig.EclipseAllowEndDLC1.Value)
                {
                    self.ResetEventFlag("NoVoidStage");
                }
                if (WConfig.EclipseAllowEndDLC3.Value)
                {
                    self.ResetEventFlag("NoSolusHeartOffer");
                }

            }
        }

        private static void AllowDLC2End(ILContext il)
        {
            ILCursor c = new ILCursor(il);
            if (c.TryGotoNext(MoveType.Before,
            x => x.MatchStfld("EntityStates.ShrineRebirth.RevealRebirthShriine", "isEclipse")
            ))
            {
                c.EmitDelegate<Func<bool, bool>>((self) =>
                {
                    if (WConfig.EclipseAllowEndDLC2.Value)
                    {
                        return false;
                    }
                    return self;
                });
            }
            else
            {
                Debug.LogWarning("IL FAILED : Eclipse.AllowDLC2End");
            }
        }

        private static void AllowDLC4End(ILContext il)
        {
            ILCursor c = new ILCursor(il);
            if (c.TryGotoNext(MoveType.After,
            x => x.MatchLdfld("RoR2.ChampRushSacrificeEndingListener", "currentDifficulty")
            ))
            {
                c.EmitDelegate<Func<DifficultyIndex, DifficultyIndex>>((self) =>
                {
                    if (WConfig.EclipseAllowEndDLC4.Value)
                    {
                        return DifficultyIndex.Normal;
                    }
                    return self;
                });
            }
            else
            {
                Debug.LogWarning("IL FAILED : Eclipse.AllowDLC4End");
            }
        }


        public static void EclipseRun_DontRemoveArtifacts(ILContext il)
        {
            ILCursor c = new ILCursor(il);
            if (c.TryGotoNext(MoveType.After,
            x => x.MatchCall("RoR2.ArtifactCatalog", "get_artifactCount")))
            {
                c.EmitDelegate<Func<int, int>>((damageCoeff) =>
                {
                    if (WConfig.EclipseAllowArtifacts.Value >= WConfig.EclipseArtifact.NoCommand)
                    {
                        return 0;
                    }
                    return damageCoeff;
                });
            }
            else
            {
                Debug.LogWarning("IL FAILED : EclipseRun_DontRemoveArtifacts");
            }
        }


        private static void AllowCertainEclipseArtifacts(On.RoR2.EclipseRun.orig_OverrideRuleChoices orig, EclipseRun self, RuleChoiceMask mustInclude, RuleChoiceMask mustExclude, ulong runSeed)
        {
            WGQoLMain.Log.LogMessage("EclipseRuleoverride");
            orig(self, mustInclude, mustExclude, runSeed);
            if (WConfig.EclipseAllowArtifacts.Value == WConfig.EclipseArtifact.NoCommand)
            {
                ForceChoiceOff(RoR2Content.Artifacts.Command, mustInclude, mustExclude);
                ForceChoiceOff(ArtifactCatalog.FindArtifactDef("CLASSICITEMSRETURNS_ARTIFACT_CLOVER"), mustInclude, mustExclude);
                ForceChoiceOff(ArtifactCatalog.FindArtifactDef("ARTIFACT_SPOILS"), mustInclude, mustExclude);
                ForceChoiceOff(ArtifactCatalog.FindArtifactDef("ZZT_CommandTrueCommand"), mustInclude, mustExclude);

            }
            if (WConfig.EclipseAllowBeads.Value)
            {
                self.ForceChoice(mustInclude, mustExclude, "Items." + RoR2Content.Items.LunarTrinket.name + ".On");
            }
    
        }


        public static void ReverseForceChoice(ArtifactDef artifact, RuleChoiceMask mustInclude, RuleChoiceMask mustExclude)
        {
            if (artifact)
            {
                RuleDef ruleDef = RuleCatalog.FindRuleDef("Artifacts." + artifact.cachedName);
                if (ruleDef != null)
                {
                    foreach (RuleChoiceDef ruleChoiceDef in ruleDef.choices)
                    {
                        mustInclude[ruleChoiceDef.globalIndex] = false;
                        mustExclude[ruleChoiceDef.globalIndex] = false;
                    }
                }
            }
        }
        public static void ForceChoiceOff(ArtifactDef artifact, RuleChoiceMask mustInclude, RuleChoiceMask mustExclude)
        {
            if (artifact)
            {
                RuleDef ruleDef = RuleCatalog.FindRuleDef("Artifacts." + artifact.cachedName);
                RuleChoiceDef choiceDef = ruleDef.FindChoice("Off");
                if (choiceDef != null)
                {
                    foreach (RuleChoiceDef ruleChoiceDef in choiceDef.ruleDef.choices)
                    {
                        mustInclude[ruleChoiceDef.globalIndex] = false;
                        mustExclude[ruleChoiceDef.globalIndex] = true;
                    }
                    mustInclude[choiceDef.globalIndex] = true;
                    mustExclude[choiceDef.globalIndex] = false;
                }
            }
        }


    }

}
