using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzTypeStateFinalConfiguration : EntityTypeConfiguration<FrzTypeStateFinal>
    {
        public FrzTypeStateFinalConfiguration() : this("dbo")
        {

        }

        public FrzTypeStateFinalConfiguration(string schema)
        {
            ToTable("FrzTypeStateFinal", schema);
            HasKey(x => x.TsfID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            //Ignore(x => x.TsfHelper);
            //Ignore(x => x.TsfTimeCold);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzTypeStateFinal_I")
                )
            .Update(u => u.HasName("FrzTypeStateFinal_U"))
            );
        }
    }
}
