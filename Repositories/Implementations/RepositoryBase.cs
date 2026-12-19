using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace PolyclinicLab.Repositories.Implementations
{
    /// <summary>Общая реализация CRUD через DbContext с логированием каждой операции.</summary>
    public abstract class RepositoryBase<T> where T : class
    {
        protected readonly DataContext Context;
        protected readonly ILogger Logger;

        protected RepositoryBase(DataContext context, ILogger logger)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
            Logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<T> ReadAll()
        {
            Logger.LogInformation("Чтение всех записей: {Entity}", typeof(T).Name);
            try
            {
                var items = Context.Set<T>().AsNoTracking().ToList();
                Logger.LogDebug("Прочитано записей: {Count}", items.Count);
                return items;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Ошибка чтения записей: {Entity}", typeof(T).Name);
                throw;
            }
        }

        public T ReadById(int id)
        {
            Logger.LogInformation("Поиск записи {Entity} по Id={Id}", typeof(T).Name, id);
            return Context.Set<T>().AsNoTracking().FirstOrDefault(e => EF.Property<int>(e, "Id") == id);
        }

        public void Create(T entity)
        {
            Logger.LogInformation("Добавление записи: {Entity}", typeof(T).Name);
            try
            {
                Context.Set<T>().Add(entity);
                Context.SaveChanges();
                Logger.LogInformation("Запись добавлена, Id={Id}", EF.Property<int>(entity, "Id"));
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Ошибка добавления записи: {Entity}", typeof(T).Name);
                throw;
            }
        }

        public void Update(T entity)
        {
            Logger.LogInformation("Изменение записи {Entity}, Id={Id}", typeof(T).Name, EF.Property<int>(entity, "Id"));
            try
            {
                Context.Set<T>().Update(entity);
                Context.SaveChanges();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Ошибка изменения записи: {Entity}", typeof(T).Name);
                throw;
            }
        }

        public void Delete(int id)
        {
            Logger.LogInformation("Удаление записи {Entity}, Id={Id}", typeof(T).Name, id);
            try
            {
                var entity = Context.Set<T>().Find(id);
                if (entity == null)
                {
                    Logger.LogWarning("Запись {Entity} с Id={Id} не найдена", typeof(T).Name, id);
                    return;
                }

                Context.Set<T>().Remove(entity);
                Context.SaveChanges();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Ошибка удаления записи: {Entity}, Id={Id}", typeof(T).Name, id);
                throw;
            }
        }
    }
}
