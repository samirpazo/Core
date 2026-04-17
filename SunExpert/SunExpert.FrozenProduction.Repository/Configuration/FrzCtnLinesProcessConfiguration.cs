using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public class FrzCtnLinesProcessConfiguration : EntityTypeConfiguration<FrzCtnLinesProcess>
    {
        public FrzCtnLinesProcessConfiguration() : this("dbo") { }

        public FrzCtnLinesProcessConfiguration(string schema)
        {
            ToTable("FrzCtnLinesProcess", schema);
            HasKey(x => x.ClpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzCtnLinesProcess_I")
                )
                .Update(u =>
                    u.HasName("FrzCtnLinesProcess_U")
                )
            );
        }



    }
}
