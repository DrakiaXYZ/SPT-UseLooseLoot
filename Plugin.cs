using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Reflection.Patching;

namespace Gaylatea
{
    namespace UseLooseLoot
    {
        [BepInPlugin("com.gaylatea.uselooseloot", "SPT-UseLooseLoot", "1.7.0")]
        [BepInDependency("com.sptushonka.core", "~5.0.0")]
        public class Plugin : BasePlugin
        {
            internal static ManualLogSource LogSource { get; private set; }

            public override void Load()
            {
                LogSource = Log;

                new MakeFoodMedsUsablePatch().Enable();

                ModulePatch.Summarise("UseLooseLoot");
            }
        }
    }
}