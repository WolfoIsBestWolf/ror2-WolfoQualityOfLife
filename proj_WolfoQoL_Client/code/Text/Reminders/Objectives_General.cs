using HG;
using RoR2;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace WolfoQoL_Client.Reminders
{
    public static class Objectives_General
    {

        public static void Start()
        {
            Stage.onStageStartGlobal += Stage_onStageStartGlobal;
        }
        
        private static void Stage_onStageStartGlobal(Stage self)
        {
            //Goolake Secret Objective
            //Artifact Trial Objective
            if (!self.sceneDef)
            {
                return;
            }
            switch (self.sceneDef.baseSceneName)
            {
                case "goolake":
                    if (WConfig.cfgRemindersOther.Value)
                    {
                        GameObject DoorIsOpenedEffect = GameObject.Find("/HOLDER: Secret Ring Area Content/Entrance/GLRuinGate/DoorIsOpenedEffect/");
                        GameObject RingEventController = GameObject.Find("/HOLDER: Secret Ring Area Content/ApproxCenter/RingEventController/");
                        GenericObjectiveProvider objective = DoorIsOpenedEffect.AddComponent<GenericObjectiveProvider>();
                        objective.objectiveToken = "OBJECTIVE_DESERT_ELDERS";
                        var Event = RingEventController.GetComponent<OnPlayerEnterEvent>();
                        UnityEngine.Events.PersistentCall newCall = new UnityEngine.Events.PersistentCall
                        {
                            m_Target = objective,
                            m_MethodName = "Destroy",
                            m_Mode = UnityEngine.Events.PersistentListenerMode.Object,
                            m_Arguments = new UnityEngine.Events.ArgumentCache
                            {
                                m_ObjectArgument = objective
                            }
                        };
                        Event.onPlayerEntered.m_PersistentCalls.AddListener(newCall);

                    }

                    break;
                case "artifactworld":
                case "artifactworld01":
                case "artifactworld02":
                case "artifactworld03":
                    if (WConfig.cfgRemindersOther.Value)
                    {
                        GameObject ArtifactDisplay = GameObject.Find("/ArtifactDisplay/SetpiecePickup");
                        if (ArtifactDisplay == null)
                        {
                            ArtifactDisplay = GameObject.Find("/HOLDER: Design/ArtifactDisplay/SetpiecePickup");
                        }
                        GenericPickupController pickup = ArtifactDisplay.GetComponent<GenericPickupController>();
                        string artifactname = "ArtifactIndex.None";
                        if (pickup.pickup.pickupIndex == PickupIndex.none)
                        {
                            pickup.pickup = new UniquePickup
                            {
                                pickupIndex = PickupCatalog.FindPickupIndex(RoR2Content.Items.BoostHp.itemIndex)
                            };
                        }
                        else if (pickup.pickup.pickupIndex != PickupIndex.none)
                        {
                            ArtifactDef tempartifactdef = ArtifactCatalog.GetArtifactDef(pickup.pickup.pickupIndex.pickupDef.artifactIndex);
                            if (tempartifactdef)
                            {
                                artifactname = Language.GetString(tempartifactdef.nameToken);
                                String[] spltis = artifactname.Split(" ");
                                if (spltis.Length > 0)
                                {
                                    artifactname = spltis[spltis.Length - 1];
                                    Log.LogMessage(artifactname);
                                }
                            }
                        }
                        pickup.gameObject.AddComponent<GenericObjectiveProvider>().objectiveToken = string.Format(Language.GetString("OBJECTIVE_ARTIFACT_TRIAL"), artifactname);
                    }
                    break;
                case "mysteryspace":
                    if (WConfig.cfgRemindersOther.Value)
                    {
                        GameObject MSObelisk = GameObject.Find("/MS_Obelisk");
                        MSObelisk.AddComponent<PingInfoProvider>().pingIconOverride = PingIcons.QuestionMarkIcon;
                        GameObject MSObjective = new GameObject("MSObjective");
                        MSObjective.transform.SetParent(MSObelisk.transform);
                        MSObjective.AddComponent<GenericObjectiveProvider>().objectiveToken = "OBJECTIVE_GLASS_YOURSELF";
                        //MSObjective.SetActive(false);
                        /*MSObelisk.gameObject.GetComponentInChildren<OnPlayerEnterEvent>().action.m_PersistentCalls.AddListener(
                        new PersistentCall
                        {
                            m_Target = MSObjective,
                            m_MethodName = "SetActive",
                            m_Mode = PersistentListenerMode.Bool,
                            m_Arguments = new ArgumentCache
                            {
                                boolArgument = true,
                            }
                        });*/
                    }
                    break;
                case "conduitcanyon":
                    //Show key amount in objectives
                    GameObject CC_StageEvents = GameObject.Find("/HOLDER: Stage Events");
                    CC_StageEvents.transform.GetChild(3).gameObject.AddComponent<ConduitCanyonKeysInstalledTracker>().pedestals = CC_StageEvents.transform.GetChild(1).GetChild(3).GetComponent<PowerPedestalObserver>();
                    CC_StageEvents.transform.GetChild(4).gameObject.AddComponent<ConduitCanyonKeysInstalledTracker>().pedestals = CC_StageEvents.transform.GetChild(2).GetChild(0).GetComponent<PowerPedestalObserver>();

                    //GameObject TripleShopEquipment = GameObject.Find("/HOLDER: Stage Events/GROUP: Secrets/UESLootContainer1 (1)/GROUP: Loot/TripleShopEquipment (1)");
                    break;
                case "computationalexchange":
                    GameObject GreenPrinter = GameObject.Find("/HOLDER: Interactables/GROUP: Printer Zone + Toggle Group/DuplicatorLarge");
                    if (GreenPrinter)
                    {
                        if (GreenPrinter.activeInHierarchy)
                        {
                            if (TreasureReminder.instance)
                            {
                                TreasureReminder.instance.greenPrinterSpawned = true;
                            }
                            TreasureReminder.SetupRemindersStatic(true);
                            DuplicatorModel.MakeOld(GreenPrinter);
                        }
                    }     
                    break;
            }
            Log.LogMessage("CurrentStage: " + SceneInfo.instance.sceneDef.baseSceneName);
        }

    }


    public class ConduitCanyonKeysInstalledTracker : MonoBehaviour
    {
        public string baseToken;
        public PowerPedestalObserver pedestals;
        public GenericObjectiveProvider objective;

        public void Start()
        {
            objective = this.GetComponent<GenericObjectiveProvider>();
            baseToken = objective.objectiveToken;

            pedestals.perPedestalObserverActions[0].ActionsOnCompletion.m_PersistentCalls.AddListener(new PersistentCall
            {
                m_Target = this,
                m_MethodName = "UpdateAmount",
                m_Mode = UnityEngine.Events.PersistentListenerMode.Void,
            });
            pedestals.perPedestalObserverActions[0].ActionsOnCompletion.m_CallsDirty = true;
            UpdateAmount();
        }

        public void UpdateAmount()
        {
            objective.objectiveToken = Language.GetString(baseToken) + $" ({pedestals.completedPowerPedestals.Count}/{pedestals.observedPedestals.Length})";
        }
    }


}
