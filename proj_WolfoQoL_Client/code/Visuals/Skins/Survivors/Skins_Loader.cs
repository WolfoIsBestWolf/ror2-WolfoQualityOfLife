using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace WolfoQoL_Client.Skins
{
    public static class Skins_Loader
    {
        public static void Start()
        {
            WolfoLibrary.SkinStuff.LoaderSkinColoredGhosts(
                Addressables.LoadAssetAsync<SkinDefParams>(key: "RoR2/Base/Loader/skinLoaderAlt_params.asset").WaitForCompletion(),
                Addressables.LoadAssetAsync<Material>(key: "RoR2/Base/Common/TrimSheets/matTrimsheetConstructionLoaderAlt.mat").WaitForCompletion()
                );

            WolfoLibrary.SkinStuff.LoaderSkinColoredGhosts(
                Addressables.LoadAssetAsync<SkinDefParams>(key: "RoR2/Base/Loader/skinLoaderAltSolus_params.asset").WaitForCompletion(),
                Addressables.LoadAssetAsync<Material>(key: "RoR2/Base/Loader/matLoaderAltSolusGear.mat").WaitForCompletion()
                );

        }


    }

}