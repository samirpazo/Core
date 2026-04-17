using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public class FrzCtnAddDefectsProcessConfiguration : EntityTypeConfiguration<FrzCtnAddDefectsProcess>
    {
        public FrzCtnAddDefectsProcessConfiguration() : this("dbo") { }

        public FrzCtnAddDefectsProcessConfiguration(string schema)
        {
            ToTable("FrzCtnAddDefectsProcess", schema);
            HasKey(x => x.ClpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzCtnAddDefectsProcess_I")
                )
                .Update(u =>
                    u.HasName("FrzCtnAddDefectsProcess_U")
                )
            );
        }
    }
}
