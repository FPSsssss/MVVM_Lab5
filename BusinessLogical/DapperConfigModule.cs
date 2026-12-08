using DataAccessLayer.Dapper;
using Model;
using Ninject.Modules;

namespace BusinessLogical
{
    /// <summary>
    /// Конфигурация IoC-контейнера Ninject для варианта с Dapper.
    /// Связывает <see cref="IRepository{T}"/> с реализацией
    /// <see cref="DapperRepository{T}"/> для сущности <see cref="WaterBottle"/>.
    /// </summary>
    public class DapperConfigModule : NinjectModule
    {
        /// <summary>
        /// Настроить привязки зависимостей.
        /// </summary>
        public override void Load()
        {
            Bind<IRepository<WaterBottle>>()
                .To<DapperRepository<WaterBottle>>()
                .InSingletonScope();

            Bind<IModel>().To<Logic>();

            Bind<ReportService>().ToSelf();
        }
    }
}
