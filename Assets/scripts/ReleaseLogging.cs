using UnityEngine;

namespace RunnerGame
{
    // Release builds keep only warnings, errors and exceptions in logcat.
    public static class ReleaseLogging
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Configure()
        {
            if (!Debug.isDebugBuild) Debug.unityLogger.filterLogType = LogType.Warning;
        }
    }
}
