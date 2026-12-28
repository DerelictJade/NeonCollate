using MelonLoader;

namespace NeonCollate
{
    public class NeonCollate : MelonMod
    {
        internal static new HarmonyLib.Harmony Harmony { get; private set; }

        public override void OnLateInitializeMelon()
        {
            base.OnLateInitializeMelon();
            Harmony = new HarmonyLib.Harmony("nz.DerelictJade.NeonCollate");
            Sidequests.Patch();
        }
        public override void OnSceneWasLoaded(int buildindex, string sceneName)
        {
            if (sceneName.Equals("Heaven_Environment") || sceneName.Equals("HUB_HEAVEN"))
            {
                Sidequests.Initialize();
                Returns.Initialize();
            }
        }
    }
}