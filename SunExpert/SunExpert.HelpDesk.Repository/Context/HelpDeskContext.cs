using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;

namespace SunExpert.HelpDesk.Repository
{
    public partial class HelpDeskContext : ContextDbContext
    {

        #region Constructor
        static HelpDeskContext()
        {
            Database.SetInitializer<HelpDeskContext>(null);
        }

        internal HelpDeskContext() : base() { }
        internal HelpDeskContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion


        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Conventions.Add(new FunctionsConvention<HelpDeskContext>("dbo"));

            modelBuilder.Configurations.Add(new HdkHelpSubjectConfiguration());
            modelBuilder.Configurations.Add(new HdkAgentConfiguration());
            modelBuilder.Configurations.Add(new HdkTicketConfiguration());

        }
        #endregion

    }
}
