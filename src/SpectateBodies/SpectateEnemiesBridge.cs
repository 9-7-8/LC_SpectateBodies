using System;
using System.Reflection;
using BepInEx.Bootstrap;
using HarmonyLib;

namespace SpectateBodiesMod
{
    /// <summary>Reads Spectate Enemies' state (soft dependency, by reflection, nothing of it is referenced at build time):
    /// whether it is in its enemy mode and whether its settings window is open. While either is true, Spectate Bodies
    /// stays out of the way, so the two never move the camera or take the same click.</summary>
    internal static class SpectateEnemiesBridge
    {
        internal const string Guid = "SpectateEnemy";
        const string TypeName = "SpectateEnemy.SpectateEnemies";
        const string AssemblyName = "SpectateEnemy";
        static bool looked;
        static FieldInfo instance, spectatingEnemies;
        static MethodInfo isMenuOpen;

        internal static bool Loaded => Chainloader.PluginInfos.ContainsKey(Guid);

        static object Instance()
        {
            if (!looked)
            {
                looked = true;
                try
                {
                    // from Spectate Enemies' own assembly, or by its assembly's name if its plugin object is gone; not
                    // AccessTools.TypeByName, which lists every type of every loaded mod (a hitch on a dead player's first click)
                    Type t = null;
                    if (Chainloader.PluginInfos.TryGetValue(Guid, out var info))
                        t = info.Instance != null ? info.Instance.GetType().Assembly.GetType(TypeName) : Type.GetType(TypeName + ", " + AssemblyName);
                    if (t != null)
                    {
                        instance = AccessTools.Field(t, "Instance");
                        spectatingEnemies = AccessTools.Field(t, "SpectatingEnemies");
                        isMenuOpen = AccessTools.Method(t, "IsMenuOpen");
                    }
                    if (Loaded && (instance == null || spectatingEnemies == null))
                        Plugin.Log.LogWarning("Spectate Enemies is installed but its state couldn't be read; bodies may share the camera with it");
                }
                catch (Exception e) { Plugin.Log.LogWarning("Couldn't look into Spectate Enemies: " + e.Message); }
            }
            return instance?.GetValue(null);
        }

        /// <summary>True while Spectate Enemies is watching enemies (its own camera code runs then).</summary>
        internal static bool InEnemyMode
        {
            get
            {
                if (!Loaded) return false;
                try { var i = Instance(); return i != null && spectatingEnemies != null && (bool)spectatingEnemies.GetValue(i); }
                catch { return false; }   // a Spectate Enemies version with other members: treated as not there, every frame, so no log
            }
        }

        /// <summary>True while its settings window is open (it eats the click then).</summary>
        internal static bool MenuOpen
        {
            get
            {
                if (!Loaded) return false;
                try { var i = Instance(); return i != null && isMenuOpen != null && (bool)isMenuOpen.Invoke(i, null); }
                catch { return false; }   // a Spectate Enemies version with other members: treated as not there, every frame, so no log
            }
        }
    }
}
