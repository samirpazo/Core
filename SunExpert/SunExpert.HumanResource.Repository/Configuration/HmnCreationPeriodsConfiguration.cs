using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnCreationPeriodsConfiguration : EntityTypeConfiguration<HmnCreationPeriods>
    {
        public HmnCreationPeriodsConfiguration() : this("dbo") { }

        public HmnCreationPeriodsConfiguration(string schema)
        {
            ToTable("HmnPeriods", schema);
            HasKey(x => x.PdsID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("HmnCreationPeriods_I")
                )

                .Update(u =>
                    u.HasName("HmnCreationPeriods_U")
                )
            );
        }
    }
}
