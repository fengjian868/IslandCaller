using ClassIsland.Shared;

namespace IslandCaller.Plugin2.Helpers
{
    internal static class CheckDependences
    {
        internal static bool CheckOmniTTS()
        {
            OmniTtsBridge.Refresh();
            return OmniTtsBridge.IsAvailable;
        }
    }
}
