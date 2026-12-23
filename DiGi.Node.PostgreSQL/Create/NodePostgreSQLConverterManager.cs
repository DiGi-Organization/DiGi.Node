using DiGi.Node.PostgreSQL.Classes;
using DiGi.PostgreSQL.Classes;
using System.IO;
using System.Reflection;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the converter manager from the connection file in <paramref name="directory"/>, or in the folder of this assembly when none is given.
        /// <para>A WebAPI extension passes its own folder. The service host loads every extension into one load context, so a shared assembly is loaded once, from the first extension folder that ships it - which need not be the folder that holds the configuration (DiGi-Organization/DiGi.User.WebAPI#12).</para>
        /// </summary>
        /// <param name="directory">The directory that holds the connection file; null uses the directory of this assembly.</param>
        /// <returns>The manager, holding no converter without the file; null when the directory does not exist.</returns>
        public static NodePostgreSQLConverterManager? NodePostgreSQLConverterManager(string? directory = null)
        {
            string? directory_Configuration = string.IsNullOrWhiteSpace(directory) ? Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) : directory;
            if (string.IsNullOrWhiteSpace(directory_Configuration) || !Directory.Exists(directory_Configuration))
            {
                return null;
            }

            NodePostgreSQLConverterManager result = new();

            string path = Path.Combine(directory_Configuration, Constants.FileName.PostgreSQL_Main);
            if (!string.IsNullOrWhiteSpace(path) && Path.Exists(path) && DiGi.PostgreSQL.Create.PostgreSQLConfigurationFile(path) is PostgreSQLConfigurationFile postgreSQLConfigurationFile_Main)
            {
                ConnectionData? connectionData = DiGi.PostgreSQL.Create.ConnectionData(postgreSQLConfigurationFile_Main);
                if (connectionData is not null)
                {
                    result.Add(new NodePostgreSQLConverter(connectionData), postgreSQLConfigurationFile_Main);
                }
            }

            return result;
        }
    }
}
