using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The level a setting value is stored at. <c>Organization = 4</c> arrives with the organizations track. Values are added, never renumbered.
    /// </summary>
    [Description("Node Setting Source")]
    public enum NodeSettingSource
    {
        /// <summary>
        /// No stored value counts; the default applies.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The value for everybody, set by the operator.
        /// </summary>
        [Description("Platform")] Platform = 1,

        /// <summary>
        /// The value of the operator for one account; it stands in place of the value for everybody.
        /// </summary>
        [Description("Account")] Account = 2,

        /// <summary>
        /// The own value of the account.
        /// </summary>
        [Description("User")] User = 3,
    }
}
