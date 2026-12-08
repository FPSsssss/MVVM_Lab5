using Dapper;
using Model;

namespace DataAccessLayer.Dapper
{
    /// <summary>
    /// Обеспечивает создание схемы БД для Dapper-репозитория:
    /// создаёт таблицу сущности, если она ещё не была создана.
    /// </summary>
    internal static class DapperSchema
    {
        /// <summary>
        /// Создать таблицу для сущности <typeparamref name="T"/>, если её ещё нет.
        /// </summary>
        /// <typeparam name="T">
        /// Тип сущности, реализующий <see cref="IDomainObject"/>.
        /// </typeparam>
        public static void EnsureCreated<T>() where T : class, IDomainObject
        {
            using (var connection = DapperConnection.Create())
            {
                connection.Execute(DapperSqlBuilder<T>.CreateTable);
            }
        }
    }
}
