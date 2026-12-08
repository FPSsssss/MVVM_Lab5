using Model;
using System;
using System.Linq;
using System.Reflection;

namespace DataAccessLayer.Dapper
{
    /// <summary>
    /// Строит SQL-запросы для сущности <typeparamref name="T"/>.
    /// Имена колонок и таблицы формируются по имени типа и его свойств.
    /// </summary>
    /// <typeparam name="T">
    /// Тип сущности, реализующий <see cref="IDomainObject"/>.
    /// </typeparam>
    internal static class DapperSqlBuilder<T> where T : class, IDomainObject
    {
        /// <summary>Имя колонки первичного ключа.</summary>
        public const string IdColumn = nameof(IDomainObject.ID);

        /// <summary>Имя таблицы: имя типа сущности + "s".</summary>
        public static readonly string TableName = typeof(T).Name + "s";

        /// <summary>Публичные свойства сущности - колонки таблицы.</summary>
        private static readonly PropertyInfo[] Properties =
            typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        /// <summary>Список колонок для SELECT и INSERT.</summary>
        private static readonly string ColumnList =
            string.Join(", ", Properties.Select(property => property.Name));

        /// <summary>Список значений для INSERT.</summary>
        private static readonly string InsertValues =
            string.Join(", ", Properties.Select(property => "@" + property.Name));

        /// <summary>
        /// Список выражений <c>Колонка = @Колонка</c> для UPDATE
        /// (без колонки первичного ключа).
        /// </summary>
        private static readonly string UpdateList =
            string.Join(", ", Properties
                .Where(property => property.Name != IdColumn)
                .Select(property => property.Name + " = @" + property.Name));

        /// <summary>Запрос выборки всех сущностей.</summary>
        public static string SelectAll
        {
            get { return $"SELECT {ColumnList} FROM dbo.{TableName};"; }
        }

        /// <summary>Запрос выборки сущности по идентификатору.</summary>
        public static string SelectById
        {
            get
            {
                return $@"
                SELECT {ColumnList}
                FROM dbo.{TableName}
                WHERE {IdColumn} = @Id;";
            }
        }

        /// <summary>Запрос добавления сущности.</summary>
        public static string Insert
        {
            get
            {
                return $@"
                INSERT INTO dbo.{TableName} ({ColumnList})
                VALUES ({InsertValues});";
            }
        }

        /// <summary>Запрос обновления сущности по идентификатору.</summary>
        public static string Update
        {
            get
            {
                return $@"
                UPDATE dbo.{TableName}
                SET {UpdateList}
                WHERE {IdColumn} = @{IdColumn};";
            }
        }

        /// <summary>Запрос удаления сущности по идентификатору.</summary>
        public static string Delete
        {
            get { return $"DELETE FROM dbo.{TableName} WHERE {IdColumn} = @Id;"; }
        }

        /// <summary>
        /// Запрос создания таблицы сущности, если она ещё не существует.
        /// </summary>
        public static string CreateTable
        {
            get
            {
                string columns = string.Join("," + Environment.NewLine + "                    ",
                    Properties.Select(GetColumnDefinition));

                return $@"
                IF OBJECT_ID('dbo.{TableName}', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.{TableName}
                    (
                        {columns}
                    );
                END";
            }
        }

        /// <summary>
        /// Сформировать описание одной колонки для CREATE TABLE.
        /// </summary>
        private static string GetColumnDefinition(PropertyInfo property)
        {
            string sqlType = GetSqlType(property.PropertyType);

            if (property.Name == IdColumn)
                return $"{property.Name} {sqlType} NOT NULL PRIMARY KEY";

            return $"{property.Name} {sqlType} {GetNullability(property.PropertyType)}";
        }

        /// <summary>
        /// Сопоставить тип CLR с типом SQL Server.
        /// </summary>
        private static string GetSqlType(Type type)
        {
            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;

            if (underlyingType == typeof(int)) return "INT";
            if (underlyingType == typeof(long)) return "BIGINT";
            if (underlyingType == typeof(short)) return "SMALLINT";
            if (underlyingType == typeof(decimal)) return "DECIMAL(18, 2)";
            if (underlyingType == typeof(double)) return "FLOAT";
            if (underlyingType == typeof(float)) return "REAL";
            if (underlyingType == typeof(bool)) return "BIT";
            if (underlyingType == typeof(DateTime)) return "DATETIME2";
            if (underlyingType == typeof(Guid)) return "UNIQUEIDENTIFIER";
            if (underlyingType == typeof(string)) return "NVARCHAR(MAX)";

            throw new NotSupportedException(
                $"Тип {type.Name} не поддерживается при создании таблицы БД.");
        }

        /// <summary>
        /// Определить допустимость NULL для колонки.
        /// </summary>
        private static string GetNullability(Type type)
        {
            return Nullable.GetUnderlyingType(type) != null ? "NULL" : "NOT NULL";
        }
    }
}
