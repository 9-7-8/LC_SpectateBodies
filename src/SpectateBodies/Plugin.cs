using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace SpectateBodiesMod
{
    /// <summary>The plugin: binds the setting and applies the patches (Patches.cs). Client-side: each player's own setting,
    /// nothing goes over the network (the game already keeps every body's position in step on all screens).</summary>
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency("ainavt.lc.lethalconfig", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(SpectateEnemiesBridge.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "nine78.spectatebodies", Name = "Spectate Bodies", Version = "0.1.2";
        internal const string Description = "Dead players can spectate bodies: your own first, then the crew's, in the same cycle as the living players. Client-side.";
        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> Enabled;

        void Awake()
        {
            Log = Logger;
            Enabled = Config.Bind("General", "Enabled", true,
                "On: while you're dead and spectating, the next-player button also goes to bodies: your own body first, then the crew's, " +
                "after the living players. The camera orbits the body and follows it when it's carried or in the ship. Only your own game is affected.");
            LethalConfigSupport.TryRegister(Config, Description, Logger, "General/Enabled");
            new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
#if DEBUG
            SelfTest.Start();
#endif
            Log.LogInfo($"{Name} {Version} loaded{(Enabled.Value ? "" : "; it's turned off in the settings")}" +
                        (SpectateEnemiesBridge.Loaded ? "; Spectate Enemies found: its enemy mode takes over while it's on" : ""));
        }
    }
}
