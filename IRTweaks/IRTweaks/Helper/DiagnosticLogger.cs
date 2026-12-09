using System;
using System.Linq;
using System.Reflection;

namespace IRTweaks.Helper
{

    [Obsolete("No longer used, will be removed in a future release")]
    public static class DiagnosticLogger
    {
        public static void PatchAllMethods()
        {
            Mod.Log.Debug?.Log("=== Initializing Diagnostics Logger ====");
            var assembly = Assembly.GetAssembly(typeof(AIUtil));
            var names = (from type in assembly.GetTypes()
                         from method in type.GetMethods(
                           BindingFlags.Public | BindingFlags.NonPublic |
                           BindingFlags.Instance | BindingFlags.Static)
                         select type.FullName + ":" + method.Name).Distinct().ToList();

            foreach (string fqn in names)
            {
                Mod.Log.Debug?.Log($"Found fqn:{fqn}");
            }

            Mod.Log.Debug?.Log("=== End Diagnostics Logger ====");
        }
    }
}
