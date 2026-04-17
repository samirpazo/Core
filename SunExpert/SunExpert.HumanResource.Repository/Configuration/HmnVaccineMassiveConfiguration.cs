using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnVaccineMassiveConfiguration : EntityTypeConfiguration<HmnVaccineMassive>
    {

        public HmnVaccineMassiveConfiguration() : this("dbo") { }
        public HmnVaccineMassiveConfiguration(string schema)
        {
            ToTable("HmnVaccineMassiveConfiguration");
            HasKey(x => x.VacID);
            Property(x => x.VacID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnVaccineMassive_I"))
            );
        }
    }
}
