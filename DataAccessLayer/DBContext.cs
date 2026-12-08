using Model;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace DataAccessLayer.EntityFramework
{
    /// <summary>
    /// Контекст Entity Framework для работы с базой данных бутылок воды.
    /// </summary>
    public class DBContext : DbContext
    {
        public DBContext() : base("name=DBContext")
        {
        }

        /// <summary>Набор бутылок воды.</summary>
        public DbSet<WaterBottle> WaterBottles { get; set; }

        /// <summary>
        /// Настроить отображение сущности <see cref="WaterBottle"/> на таблицу БД.
        /// </summary>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WaterBottle>()
                .HasKey(bottle => bottle.ID);

            modelBuilder.Entity<WaterBottle>()
                .Property(bottle => bottle.ID)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            modelBuilder.Entity<WaterBottle>()
                .ToTable("WaterBottles");

            base.OnModelCreating(modelBuilder);
        }
    }
}
