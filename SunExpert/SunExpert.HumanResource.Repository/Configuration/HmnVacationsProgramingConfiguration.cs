using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnVacationsProgramingConfiguration : EntityTypeConfiguration<HmnVacationsPrograming>
    {
        public HmnVacationsProgramingConfiguration() : this("dbo")
        {

        }

        public HmnVacationsProgramingConfiguration(string schema)
        {
            ToTable("HmnVacationsPrograming", schema);
            HasKey(x => x.VcpID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnVacationsPrograming_I"))
                .Update(u => u.HasName("dbo.HmnVacationsPrograming_U"))
            );
        }
    }
}
