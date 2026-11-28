using System;
using System.IO;

namespace Nexyl.Pure.Tests
{
    internal static class RepoPaths
    {
        /// <summary>Finds the repository root by walking up to the folder that contains global.json.</summary>
        public static string Root()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "global.json")) && Directory.Exists(Path.Combine(dir.FullName, "Packages")))
                {
                    return dir.FullName;
                }

                dir = dir.Parent;
            }

            throw new InvalidOperationException("Repository root (global.json) not found above " + AppContext.BaseDirectory);
        }
    }
}
