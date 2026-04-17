using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public class FrzPackingLinesProcessResponsibleConfiguration : EntityTypeConfiguration<FrzPackingLinesProcessResponsible>
    {
        public FrzPackingLinesProcessResponsibleConfiguration() : this("dbo") { }

        public FrzPackingLinesProcessResponsibleConfiguration(string schema)
        {
            ToTable("FrzPackingLinesProcessResponsible", schema);
            HasKey(x => x.PprID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingLinesProcessResponsible_I")
                )
                .Update(u =>
                    u.HasName("FrzPackingLinesProcessResponsible_U")
                )
            );
        }
    }
}
