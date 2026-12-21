using DiGi.Node.PostgreSQL.Classes;
using DiGi.PostgreSQL.Classes;
using System.IO;
using System.Reflection;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the converter manager from the connection file beside this assembly.
        /// </summary>
        /// <returns>The manager, holding no converter without the file; null when the folder of the assembly is not known.</returns>
        public static NodePostgreSQLConverterManager? NodePostgreSQLConverterManager()
        {
            string? directory_ExecutingAssembly = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (string.IsNullOrWhiteSpace(directory_ExecutingAssembly) || !Directory.Exists(directory_ExecutingAssembly))
            {
                return null;
            }

            NodePostgreSQLConverterManager result = new();

            string path = Path.Combine(directory_ExecutingAssembly, Constants.FileName.PostgreSQL_Main);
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
