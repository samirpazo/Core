using System.Data.Entity.ModelConfiguration;
using SunExpert.HelpDesk.Domain.Entity;

namespace SunExpert.HelpDesk.Repository
{
    internal sealed class HdkHelpSubjectConfiguration : EntityTypeConfiguration<HdkHelpSubject>
    {
        public HdkHelpSubjectConfiguration() : this("dbo") { }

        public HdkHelpSubjectConfiguration(string schema)
        {
            ToTable("HdkHelpSubject", schema);
            HasKey(x => x.HpcID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("HdkHelpSubject_I"))
                .Update(u => u.HasName("HdkHelpSubject_U"))
            );
        }
    }
}
