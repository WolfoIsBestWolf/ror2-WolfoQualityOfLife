using RoR2;
using UnityEngine;


namespace WolfoQoL_Client.Text
{

    public static class OptionsInChat
    {
        public static void Start()
        {
            On.RoR2.PickupPickerController.SetOptionsInternal += ChoicesInName;
            On.RoR2.PickupPickerController.RpcHandlePickupSelected += PickupPickerController_RpcHandlePickupSelected;
        }

        private static void ChoicesInName(On.RoR2.PickupPickerController.orig_SetOptionsInternal orig, PickupPickerController self, PickupPickerController.Option[] newOptions)
        {
            orig(self, newOptions);
            OptionsInPing(self);
        }

        private static void PickupPickerController_RpcHandlePickupSelected(On.RoR2.PickupPickerController.orig_RpcHandlePickupSelected orig, PickupPickerController self, int choiceIndex)
        {
            orig(self, choiceIndex);
            OptionsInPing(self);
        }

        public static void OptionsInPing(PickupPickerController self)
        {
            if (WConfig.cfgVoidPotential_ItemsInPing.Value == false)
            {
                return;
            }
            string baseToken = string.Empty;
            if (self.name.StartsWith("Option"))
            {
                baseToken = "OPTION_PICKUP_UNKNOWN_NAME";
            }
            else if (self.name.StartsWith("Fragment"))
            {
                baseToken = "AURELIONITE_FRAGMENT_PICKUP_NAME";
            }
            else if (self.name.StartsWith("UltimaPotential"))
            {
                baseToken = "ULTIMA_POTENTIAL_PICKUP_NAME";
            }
            else
            {
                return;
            }

            string NameWithOptions = Language.GetString(baseToken);
            NameWithOptions += "\n(";
            for (int i = 0; i < self.options.Length; i++)
            {
                string ItemName = "";
                string Hex = "636363";
                PickupDef defTemp = self.options[i].pickup.pickupIndex.pickupDef;
                if (defTemp.itemIndex != ItemIndex.None)
                {
                    ItemName = Language.GetString(ItemCatalog.GetItemDef(defTemp.itemIndex).nameToken);
                }
                else if (defTemp.equipmentIndex != EquipmentIndex.None)
                {
                    ItemName = Language.GetString(EquipmentCatalog.GetEquipmentDef(defTemp.equipmentIndex).nameToken);
                }
                if (self.options[i].available)
                {
                    Hex = ColorUtility.ToHtmlStringRGB(defTemp.baseColor);
                }
                else
                {
                    ItemName = "<s>" + ItemName + "</s>";
                }

                if (i != 0)
                {
                    NameWithOptions += " | <color=#" + Hex + ">" + ItemName + "</color>";

                }
                else
                {
                    NameWithOptions += "<color=#" + Hex + ">" + ItemName + "</color>";
                }
            }
            NameWithOptions += ")";
            self.GetComponent<GenericDisplayNameProvider>().SetDisplayToken(NameWithOptions);
        }

       


    }
}