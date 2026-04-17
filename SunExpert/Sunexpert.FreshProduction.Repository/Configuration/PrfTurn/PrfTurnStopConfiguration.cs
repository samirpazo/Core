using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfTurnStopConfiguration : EntityTypeConfiguration<PrfTurnStop>
    {

        public PrfTurnStopConfiguration() : this("dbo") { }

        public PrfTurnStopConfiguration(string schema)
        {
            ToTable("PrfTurnStop", schema);
            HasKey(x => x.StoID);
            Property(x => x.StoID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            //   Ignore(x => x.SecUpdate);




        }

    }
}
