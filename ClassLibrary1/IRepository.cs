using System.Collections.Generic;

namespace Model
{
    /// <summary>
    /// Интерфейс репозитория, описывающий базовые CRUD-операции
    /// для сущностей, реализующих <see cref="IDomainObject"/>.
    /// </summary>
    /// <typeparam name="T">Тип сущности (должен реализовывать IDomainObject).</typeparam>
    public interface IRepository<T> where T : class, IDomainObject
    {
        /// <summary>
        /// Добавить новую сущность в хранилище.
        /// </summary>
        /// <param name="entity">Сущность для добавления.</param>
        void Add(T entity);

        /// <summary>
        /// Удалить сущность по её идентификатору.
        /// Если сущности с таким <paramref name="id"/> нет - ничего не происходит.
        /// </summary>
        /// <param name="id">Идентификатор удаляемой сущности.</param>
        void Delete(int id);

        /// <summary>
        /// Получить все сущности из хранилища.
        /// </summary>
        /// <returns>
        /// Список сущностей <typeparamref name="T"/>.
        /// Если хранилище пусто - пустой список.
        /// </returns>
        IEnumerable<T> ReadAll();

        /// <summary>
        /// Получить сущность по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор сущности.</param>
        /// <returns>
        /// Объект <typeparamref name="T"/> с указанным <paramref name="id"/>
        /// или null, если сущность не найдена.
        /// </returns>
        T ReadById(int id);

        /// <summary>
        /// Обновить данные существующей сущности.
        /// Если сущности с таким ID нет - ничего не происходит.
        /// </summary>
        /// <param name="entity">Сущность с новыми данными.</param>
        void Update(T entity);
    }
}
