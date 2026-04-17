using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzChamberIncomePalletDetailConfiguration : EntityTypeConfiguration<FrzChamberIncomePalletDetail>
    {
        public FrzChamberIncomePalletDetailConfiguration() : this("dbo") { }

        public FrzChamberIncomePalletDetailConfiguration(string shema)
        {
            ToTable("FrzChamberIncomePalletDetail", shema);
            HasKey(x => x.CidID);
            Property(x => x.CidID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.IncomePallet).WithMany(a => a.IncomePalletDetail).HasForeignKey(b => b.CipID);

            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("FrzChamberIncomePalletDetail_I")
               ).Update(u => u.HasName("FrzChamberIncomePalletDetail_U")));
        }
    }
}
