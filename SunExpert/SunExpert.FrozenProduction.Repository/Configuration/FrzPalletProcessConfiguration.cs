using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzPalletProcessConfiguration : EntityTypeConfiguration<FrzPalletProcess>
    {
        public FrzPalletProcessConfiguration() : this("dbo") { }

        public FrzPalletProcessConfiguration(string schema)
        {
            ToTable("FrzPalletProcess");
            HasKey(x => x.PprID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i => i.HasName("FrzPalletProcess_I")
            ).Update(i => i.HasName("FrzPalletProcess_U"))
            );


        }


    }
}
