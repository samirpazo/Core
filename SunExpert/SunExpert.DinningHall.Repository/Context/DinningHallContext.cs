using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.DinningHall.Repository.Configuration;
using SunExpert.Framework.DataContext;

namespace SunExpert.DinningHall.Repository

{
    public partial class DinningHallContext : ContextDbContext
    {
        static DinningHallContext()
        {
            Database.SetInitializer<DinningHallContext>(null);
        }
        internal DinningHallContext() : base() { }
        internal DinningHallContext(string nameOrConnectionString) : base(nameOrConnectionString)
        {
        }



        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.Add(new MenuTypeConfiguration());
            modelBuilder.Configurations.Add(new MealTypeConfiguration());
            modelBuilder.Configurations.Add(new MealRateConfiguration());
            modelBuilder.Configurations.Add(new MealTypeDetailConfiguration());
            modelBuilder.Configurations.Add(new MenuDailyConfiguration());
            modelBuilder.Configurations.Add(new MenuDailyDetailConfiguration());
            modelBuilder.Configurations.Add(new MenuTypeWorkerConfiguration());
            modelBuilder.Configurations.Add(new MealConsumptionConfiguration());
            modelBuilder.Configurations.Add(new LiquidationConfiguration());
            modelBuilder.Conventions.Add(new FunctionsConvention<DinningHallContext>("dbo"));
            modelBuilder.Configurations.Add(new DghReservationNewPersonConfiguration());
            modelBuilder.Configurations.Add(new DhgMenuReviewConfiguration());



        }
        #endregion
    }
}

