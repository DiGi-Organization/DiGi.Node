using System;
using System.Collections.Generic;
using System.IO;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the names of the types that may stand inside an object a user uploads (<c>server.upload</c>, 18 §7). They are a fixed list of this release, because the server does not load the libraries of the models.
        /// </summary>
        /// <returns>The full names; empty when the list is missing, so that nothing is allowed.</returns>
        public static List<string> ServerUploadTypeNames()
        {
            using Stream? stream = typeof(Query).Assembly.GetManifestResourceStream("DiGi.Node.WebAPI.Resources.ServerUploadTypeNames.txt");
            if (stream is null)
            {
                return [];
            }

            using StreamReader streamReader = new(stream);
            return [.. streamReader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
        }
    }
}
