using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzCtnResponsibleStopConfiguration : EntityTypeConfiguration<FrzCtnResponsibleStop>
    {
        public FrzCtnResponsibleStopConfiguration() : this("dbo") { }

        public FrzCtnResponsibleStopConfiguration(string schema)
        {
            ToTable("FrzCtnResponsibleStop", schema);
            HasKey(x => x.CrpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzCtnResponsibleStop_I")
                )
                .Update(u =>
                    u.HasName("FrzCtnResponsibleStop_U")
                )
            );
        }
    }
}
