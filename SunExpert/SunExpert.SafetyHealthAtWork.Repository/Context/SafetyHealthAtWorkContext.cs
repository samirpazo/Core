using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;

namespace SunExpert.SafetyHealthAtWork.Repository
{
    public partial class SafetyHealthAtWorkContext : ContextDbContext
    {
        #region Constructor
        static SafetyHealthAtWorkContext()
        {
            Database.SetInitializer<SafetyHealthAtWorkContext>(null);
        }
        internal SafetyHealthAtWorkContext() : base() { }
        #endregion
        public SafetyHealthAtWorkContext(string connectionString) : base(connectionString)
        {
        }
        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.Add(new MedicalEvaluationConfiguration());
            modelBuilder.Configurations.Add(new MedicalEvaluationHistoryConfiguration());

            modelBuilder.Conventions.Add(new FunctionsConvention<SafetyHealthAtWorkContext>("dbo"));

        }
        #endregion
    }
}
