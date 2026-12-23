using System;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether Windows reads a file name as a device, such as <c>nul</c> or <c>com1</c>, also with an extension or with spaces before it.
        /// </summary>
        /// <param name="fileName">The file name, without a folder.</param>
        /// <returns>True when the name is a device; otherwise, false.</returns>
        public static bool IsWindowsDeviceName(string? fileName)
        {
            if (fileName is null)
            {
                return false;
            }

            // Windows ignores an extension behind a device name, and spaces before it: "nul .txt" is still the device.
            string name = fileName.Split('.')[0].TrimEnd(' ');
            string[] deviceNames = ["con", "prn", "aux", "nul", "conin$", "conout$"];
            if (deviceNames.Contains(name, StringComparer.OrdinalIgnoreCase))
            {
                return true;
            }

            // com0-com9 and lpt0-lpt9, and the superscript digits Windows treats the same way.
            return name.Length == 4 && (name.StartsWith("com", StringComparison.OrdinalIgnoreCase) || name.StartsWith("lpt", StringComparison.OrdinalIgnoreCase)) && name[3] is (>= '0' and <= '9') or '\u00B9' or '\u00B2' or '\u00B3';
        }
    }
}
