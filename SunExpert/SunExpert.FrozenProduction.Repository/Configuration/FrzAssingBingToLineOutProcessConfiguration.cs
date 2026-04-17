using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public class FrzAssingBingToLineOutProcessConfiguration : EntityTypeConfiguration<FrzAssingBingToLineOutProcess>
    {
        public FrzAssingBingToLineOutProcessConfiguration() : this("dbo") { }

        public FrzAssingBingToLineOutProcessConfiguration(string schema)
        {
            ToTable("FrzAssingBingToLineOutProcess", schema);
            HasKey(x => x.AbpID);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzAssingBingToLineOutProcess_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzAssingBingToLineOutProcess_U")
                )

            );
        }

    }
}
