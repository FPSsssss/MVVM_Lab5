using Dapper;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessLayer.Dapper
{
    /// <summary>
    /// Универсальная реализация <see cref="IRepository{T}"/> на базе Dapper.
    /// Отвечает только за выполнение CRUD-операций: текст запросов строит
    /// <see cref="DapperSqlBuilder{T}"/>, схему базы создаёт <see cref="DapperSchema"/>,
    /// подключение предоставляет <see cref="DapperConnection"/>.
    /// </summary>
    /// <typeparam name="T">
    /// Тип сущности, реализующий <see cref="IDomainObject"/>.
    /// </typeparam>
    public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        /// <summary>
        /// Инициализирует новый экземпляр репозитория
        /// и гарантирует наличие таблицы сущности в базе данных.
        /// </summary>
        public DapperRepository()
        {
            DapperSchema.EnsureCreated<T>();
        }

        /// <summary>
        /// Добавляет новую сущность в таблицу.
        /// </summary>
        /// <param name="entity">Сущность для добавления.</param>
        /// <exception cref="ArgumentNullException">
        /// Параметр <paramref name="entity"/> равен null.
        /// </exception>
        public void Add(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            using (var connection = DapperConnection.Create())
            {
                connection.Execute(DapperSqlBuilder<T>.Insert, entity);
            }
        }

        /// <summary>
        /// Удаляет сущность по идентификатору.
        /// Если сущность с таким <paramref name="id"/> не найдена — ничего не происходит.
        /// </summary>
        /// <param name="id">Идентификатор удаляемой сущности.</param>
        public void Delete(int id)
        {
            using (var connection = DapperConnection.Create())
            {
                connection.Execute(DapperSqlBuilder<T>.Delete, new { Id = id });
            }
        }

        /// <summary>
        /// Возвращает список всех сущностей из таблицы.
        /// </summary>
        /// <returns>
        /// Коллекция объектов <typeparamref name="T"/>.
        /// Если таблица пуста — пустая коллекция.
        /// </returns>
        public IEnumerable<T> ReadAll()
        {
            using (var connection = DapperConnection.Create())
            {
                return connection.Query<T>(DapperSqlBuilder<T>.SelectAll).ToList();
            }
        }

        /// <summary>
        /// Возвращает сущность по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор искомой сущности.</param>
        /// <returns>
        /// Объект <typeparamref name="T"/> с указанным <paramref name="id"/>
        /// или null, если сущность не найдена.
        /// </returns>
        public T ReadById(int id)
        {
            using (var connection = DapperConnection.Create())
            {
                return connection.QueryFirstOrDefault<T>(
                    DapperSqlBuilder<T>.SelectById, new { Id = id });
            }
        }

        /// <summary>
        /// Обновляет данные существующей сущности по её идентификатору.
        /// Если сущность с таким ID не найдена — ничего не происходит.
        /// </summary>
        /// <param name="entity">Сущность с обновлёнными данными.</param>
        /// <exception cref="ArgumentNullException">
        /// Параметр <paramref name="entity"/> равен null.
        /// </exception>
        public void Update(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            using (var connection = DapperConnection.Create())
            {
                connection.Execute(DapperSqlBuilder<T>.Update, entity);
            }
        }
    }
}
