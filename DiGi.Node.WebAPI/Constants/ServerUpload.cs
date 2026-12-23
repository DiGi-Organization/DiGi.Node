namespace DiGi.Node.WebAPI.Constants
{
    /// <summary>
    /// What a user may upload (<c>server.upload</c>, 18 §7). Everything else is refused.
    /// </summary>
    public static class ServerUpload
    {
        /// <summary>
        /// The full names of the types an uploaded object may have.
        /// </summary>
        public static readonly string[] TypeNames = ["DiGi.Analytical.Building.Classes.BuildingModel", "DiGi.EPW.Classes.EPWFile"];

        /// <summary>
        /// The media types an uploaded file may have.
        /// </summary>
        public static readonly string[] MediaTypes = ["text/csv", "text/plain", "application/json"];
    }
}
