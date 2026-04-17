using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnReasonForLivelihoodConfiguration : EntityTypeConfiguration<HmnReasonForLivelihood>
    {

        public HmnReasonForLivelihoodConfiguration() : this("dbo")
        {

        }

        public HmnReasonForLivelihoodConfiguration(string schema)
        {
            ToTable("HmnReasonForLivelihood", schema);
            HasKey(x => x.RflID);

            MapToStoredProcedures(x =>
               x.Insert(i => i.HasName("dbo.HmnReasonForLivelihood_I"))
               .Update(u => u.HasName("dbo.HmnReasonForLivelihood_U"))
            );

        }
    }
}
