using DataAccessLayer.EntityFramework;
using Model;
using Ninject.Modules;

namespace BusinessLogical
{
    /// <summary>
    /// Упрощённая конфигурация IoC-контейнера Ninject.
    /// Связывает <see cref="IRepository{T}"/> с реализацией
    /// <see cref="EntityRepository{T}"/> для сущности <see cref="WaterBottle"/>.
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Настроить привязки зависимостей.
        /// </summary>
        public override void Load()
        {
            Bind<IRepository<WaterBottle>>()
                .To<EntityRepository<WaterBottle>>()
                .InSingletonScope();

            Bind<IModel>().To<Logic>();

            Bind<ReportService>().ToSelf();
        }
    }
}
