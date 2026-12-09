namespace DataAccessLayer.Dapper
{
    /// <summary>
    /// SQL-запросы для таблицы <c>dbo.WaterBottles</c>.
    /// Запросы описаны явно, без рефлексии и без анализа свойств типа.
    /// </summary>
    internal static class DapperSqlBuilder
    {
        /// <summary>Имя колонки первичного ключа.</summary>
        public const string IdColumn = "ID";

        /// <summary>Имя таблицы сущности WaterBottle.</summary>
        public const string TableName = "WaterBottles";

        /// <summary>Список колонок для SELECT и INSERT.</summary>
        private const string ColumnList = "ID, Name, Brand, Volume, Price";

        /// <summary>Запрос выборки всех бутылок.</summary>
        public static string SelectAll
        {
            get { return "SELECT " + ColumnList + " FROM dbo." + TableName + ";"; }
        }

        /// <summary>Запрос выборки бутылки по идентификатору.</summary>
        public static string SelectById
        {
            get
            {
                return "SELECT " + ColumnList +
                       " FROM dbo." + TableName +
                       " WHERE " + IdColumn + " = @Id;";
            }
        }

        /// <summary>Запрос добавления бутылки.</summary>
        public static string Insert
        {
            get
            {
                return "INSERT INTO dbo." + TableName +
                       " (" + ColumnList + ") " +
                       "VALUES (@ID, @Name, @Brand, @Volume, @Price);";
            }
        }

        /// <summary>Запрос обновления бутылки по идентификатору.</summary>
        public static string Update
        {
            get
            {
                return "UPDATE dbo." + TableName + " SET " +
                       "Name = @Name, Brand = @Brand, Volume = @Volume, Price = @Price " +
                       "WHERE " + IdColumn + " = @ID;";
            }
        }

        /// <summary>Запрос удаления бутылки по идентификатору.</summary>
        public static string Delete
        {
            get
            {
                return "DELETE FROM dbo." + TableName +
                       " WHERE " + IdColumn + " = @Id;";
            }
        }

        /// <summary>
        /// Запрос создания таблицы бутылок, если она ещё не существует.
        /// </summary>
        public static string CreateTable
        {
            get
            {
                return
                    "IF OBJECT_ID('dbo." + TableName + "', 'U') IS NULL " +
                    "BEGIN " +
                    "CREATE TABLE dbo." + TableName + " (" +
                    "ID INT NOT NULL PRIMARY KEY, " +
                    "Name NVARCHAR(MAX) NOT NULL, " +
                    "Brand NVARCHAR(MAX) NOT NULL, " +
                    "Volume DECIMAL(18, 2) NOT NULL, " +
                    "Price DECIMAL(18, 2) NOT NULL" +
                    "); " +
                    "END";
            }
        }
    }
}
