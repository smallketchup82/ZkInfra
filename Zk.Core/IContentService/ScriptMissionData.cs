namespace Zk.Core.IContentService
{
    public class ScriptMissionData: ApiResponse
    {
        public List<string> ManualDependencies;
        public string MapName;
        public string ModName;
        public string Name;
        public string StartScript;
    }
}