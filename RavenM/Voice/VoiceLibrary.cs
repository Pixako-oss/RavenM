using System;
using System.IO;
using System.Reflection;

namespace RavenM.Voice
{
    /// <summary>
    /// The Opus codec (Concentus) is inside of our own file, so that players still only have to install one.
    /// </summary>
    public static class VoiceLibrary
    {
        private static Assembly codec;
        private static bool isRegistered;

        /// <summary>
        /// Has to run before anything that uses the codec, as well as before anything looks at all of our types.
        /// </summary>
        public static void Register()
        {
            if (isRegistered)
                return;
            isRegistered = true;
            AppDomain.CurrentDomain.AssemblyResolve += (sender, args) => Resolve(new AssemblyName(args.Name).Name);
        }

        private static Assembly Resolve(string name)
        {
            switch (name)
            {
                case "Concentus":
                    return codec ??= Load();
                // The codec was built for .NET Standard. The game may not have the files that only point to where the
                // types really are, and all that the codec uses are in there.
                case "System.Runtime":
                case "System.Runtime.Extensions":
                case "System.Resources.ResourceManager":
                case "System.Collections":
                    return typeof(object).Assembly;
                default:
                    return null;
            }
        }

        private static Assembly Load()
        {
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("RavenM.Concentus.dll");
            using var memory = new MemoryStream();
            stream.CopyTo(memory);
            return Assembly.Load(memory.ToArray());
        }
    }
}
