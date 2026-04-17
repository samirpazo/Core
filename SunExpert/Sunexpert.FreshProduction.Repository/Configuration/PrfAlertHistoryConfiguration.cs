using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfAlertHistoryConfiguration : EntityTypeConfiguration<PrfAlertHistory>
    {

        public PrfAlertHistoryConfiguration() : this("dbo") { }

        public PrfAlertHistoryConfiguration(string schema)
        {
            ToTable("PrfAlertHistory", schema);
            HasKey(x => x.AlhID);
            Property(x => x.AlhID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.AlhMessage).HasMaxLength(500);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfAlertHistory_I")
                    .Parameter(p => p.AlhMessage, "AlhMessage")
                    .Parameter(p => p.FltID, "FltID")
                    //.Parameter(p => p.SprID, "SprID")
                    .Parameter(p => p.AlhDateCreate, "AlhDateCreate")
                    .Parameter(p => p.AlhStatus, "AlhStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );
        }

    }
}
