using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal class FrzCtnLinesProcessConfigHourCondRoleConfiguration : EntityTypeConfiguration<FrzCtnLinesProcessConfigHourCondRole>
    {
        public FrzCtnLinesProcessConfigHourCondRoleConfiguration() : this("dbo") { }

        public FrzCtnLinesProcessConfigHourCondRoleConfiguration(string schema)
        {
            ToTable("FrzCtnLinesProcessConfigHourCondRole", schema);
            HasKey(x => x.PhrID);
            Property(x => x.PhrQuantity).HasPrecision(14, 2);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzCtnLinesProcessConfigHourCondRole_I")
                )
                .Update(u =>
                    u.HasName("FrzCtnLinesProcessConfigHourCondRole_U")
                )
            );
        }
    }
}


