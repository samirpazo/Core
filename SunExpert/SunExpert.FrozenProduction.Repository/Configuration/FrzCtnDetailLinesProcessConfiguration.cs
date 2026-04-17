using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal class FrzCtnDetailLinesProcessConfiguration : EntityTypeConfiguration<FrzCtnDetailLinesProcess>
    {
        public FrzCtnDetailLinesProcessConfiguration() : this("dbo") { }

        public FrzCtnDetailLinesProcessConfiguration(string schema)
        {
            ToTable("FrzCtnDetailLinesProcess", schema);
            HasKey(x => x.DlpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzCtnDetailLinesProcess_I")
                )
                .Update(u =>
                    u.HasName("FrzCtnDetailLinesProcess_U")
                )
            );
        }
    }
}
