using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfSupplyingConfiguration : EntityTypeConfiguration<PrfSupplying>
    {
        public PrfSupplyingConfiguration() : this("dbo") { }

        public PrfSupplyingConfiguration(string schema)
        {
            ToTable("PrfSupplying", schema);
            HasKey(x => x.SppID);
            Property(x => x.SppID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //Property(x => x.WpbWeightGross).HasPrecision(4, 4);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                 x.Insert(i =>
                     i.HasName("dbo.PrfSupplying_I")

                 ).Update(u =>
                     u.HasName("dbo.PrfSupplying_U")
                 )

             );
        }
    }
}
