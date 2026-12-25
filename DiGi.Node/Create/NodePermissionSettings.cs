using DiGi.Node.Classes;
using DiGi.Node.Enums;

namespace DiGi.Node
{
    public static partial class Create
    {
        /// <summary>
        /// Gives the permissions of a subject that has none saved: every run waits for the user's answer (19 §3).
        /// </summary>
        /// <returns>The mode Ask me, with no rule and the default limits.</returns>
        public static Classes.NodePermissionSettings NodePermissionSettings()
        {
            return new Classes.NodePermissionSettings(NodePermissionMode.AskMe, null, null, null);
        }
    }
}
