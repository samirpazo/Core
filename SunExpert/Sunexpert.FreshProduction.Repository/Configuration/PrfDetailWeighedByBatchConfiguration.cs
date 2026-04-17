using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfDetailWeighedByBatchConfiguration : EntityTypeConfiguration<PrfDetailWeighedByBatch>
    {
        public PrfDetailWeighedByBatchConfiguration() : this("dbo") { }

        public PrfDetailWeighedByBatchConfiguration(string schema)
        {
            //ToTable("PrfDetailWeighedByBatch", schema);
            //HasKey(x => x.DwbID);
            //Property(x => x.DwbID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //HasRequired(b => b.PrfWeighedByBatch).WithMany(a => a.DataDetailWeighedByBatch).HasForeignKey(b => b.WbbID);


            //Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            //MapToStoredProcedures(x =>
            //    x.Insert(i =>
            //        i.HasName("dbo.PrfDetailWeighedByBatch_I")

            //            //.Parameter(p => p.MarID, "MarID")
            //            .Parameter(p => p.WbbID, "WbbID")
            //            .Parameter(p => p.DwbDateHour, "DwbDateHour")
            //            .Parameter(p => p.DwbPalletNumber, "DwbPalletNumber")
            //            .Parameter(p => p.DwbAmountJabasWeigh, "DwbAmountJabasWeigh")
            //            .Parameter(p => p.DwbJabaWeight, "DwbJabaWeight")
            //            .Parameter(p => p.DwbstretcherWeight, "DwbstretcherWeight")
            //            .Parameter(p => p.DwbGrossWeight, "DwbGrossWeight")
            //            .Parameter(p => p.DwbNetWeight, "DwbNetWeight")
            //            .Parameter(p => p.UsrCreateID, "UsrCreateID")
            //            .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            //            .Parameter(p => p.SecStatus, "SecStatus")
            //            .Parameter(p => p.DwbStatus, "DwbStatus")
            //            .Parameter(p => p.DwbDoorNumber, "DwbDoorNumber")

            //        )

            //    .Update(u =>
            //        u.HasName("dbo.PrfDetailWeighedByBatch_U")
            //            .Parameter(p => p.DwbID, "DwbID")
            //            .Parameter(p => p.WbbID, "WbbID")
            //            .Parameter(p => p.DwbDateHour, "DwbDateHour")
            //            .Parameter(p => p.DwbPalletNumber, "DwbPalletNumber")
            //            .Parameter(p => p.DwbAmountJabasWeigh, "DwbAmountJabasWeigh")
            //            .Parameter(p => p.DwbJabaWeight, "DwbJabaWeight")
            //            .Parameter(p => p.DwbstretcherWeight, "DwbstretcherWeight")
            //            .Parameter(p => p.DwbGrossWeight, "DwbGrossWeight")
            //            .Parameter(p => p.DwbNetWeight, "DwbNetWeight")
            //            .Parameter(p => p.UsrCreateID, "UsrCreateID")
            //            .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            //            .Parameter(p => p.SecStatus, "SecStatus")
            //            .Parameter(p => p.DwbStatus, "DwbStatus")
            //            .Parameter(p => p.DwbDoorNumber, "DwbDoorNumber")
            //    )
            //);
        }
    }
}
