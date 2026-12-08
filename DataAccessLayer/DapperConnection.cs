using System.Configuration;
using System.Data.SqlClient;

namespace DataAccessLayer.Dapper
{
    /// <summary>
    /// Вспомогательный класс для создания подключения к базе данных
    /// для Dapper-репозитория.
    /// </summary>
    internal static class DapperConnection
    {
        /// <summary>Имя строки подключения в файле конфигурации.</summary>
        private const string ConnectionStringName = "DBContext";

        /// <summary>
        /// Создать новое подключение к базе данных.
        /// </summary>
        /// <returns>Открываемое подключение <see cref="SqlConnection"/>.</returns>
        /// <exception cref="ConfigurationErrorsException">
        /// В конфигурации приложения отсутствует строка подключения <c>DBContext</c>.
        /// </exception>
        public static SqlConnection Create()
        {
            ConnectionStringSettings settings =
                ConfigurationManager.ConnectionStrings[ConnectionStringName];

            if (settings == null)
            {
                throw new ConfigurationErrorsException(
                    $"В конфигурации приложения отсутствует строка подключения \"{ConnectionStringName}\".");
            }

            return new SqlConnection(settings.ConnectionString);
        }
    }
}
