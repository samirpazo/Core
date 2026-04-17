using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfTurnReasonStopConfiguration : EntityTypeConfiguration<PrfTurnReasonStop>
    {

        public PrfTurnReasonStopConfiguration() : this("dbo") { }

        public PrfTurnReasonStopConfiguration(string schema)
        {
            ToTable("PrfTurnReasonStop", schema);
            HasKey(x => x.RstID);
            Property(x => x.RstID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);




        }

    }
}
