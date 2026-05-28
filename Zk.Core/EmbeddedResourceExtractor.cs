using System.Diagnostics;

namespace Zk.Core
{
    public static class EmbeddedResourceExtractor
    {
        public static bool ExtractFile(string resourceName, string targetFile)
        {
            if (File.Exists(targetFile)) return true;
            try
            {
                var startAssembly = System.Reflection.Assembly.GetEntryAssembly();
                using (var s = startAssembly.GetManifestResourceStream(resourceName))
                    if (s != null)
                    {
                        using (var fs = new FileStream(targetFile, FileMode.Create))
                        {
                            s.CopyTo(fs);
                            return true;
                        }
                    }
                return false;
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error extracting resource {0} : {1}",resourceName,ex.Message);
                return false;
            }
        }

    }
}
