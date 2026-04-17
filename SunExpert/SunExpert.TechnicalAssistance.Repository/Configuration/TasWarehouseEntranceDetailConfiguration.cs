using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public sealed class TasWarehouseEntranceDetailConfiguration : EntityTypeConfiguration<TasWarehouseEntranceDetail>
    {

        public TasWarehouseEntranceDetailConfiguration() : this("dbo") { }

        public TasWarehouseEntranceDetailConfiguration(string schema)
        {
            ToTable("TasWarehouseEntranceDetail");
            HasKey(x => x.WedID);
            Property(x => x.WedID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasWarehouseEntranceDetail_I")
                        .Parameter(p => p.WreID, "WreID")
                        .Parameter(p => p.ArtID, "ArtID")
                        .Parameter(p => p.WedCount, "WedCount")
                        .Parameter(p => p.WedObservation, "WedObservation")
                        .Parameter(p => p.SecStatus, "SecStatus")
                        .Parameter(p => p.UsrCreateID, "UsrCreateID")
                        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )

                .Update(u =>
                    u.HasName("dbo.TasWarehouseEntranceDetail_U")
                            .Parameter(p => p.WedID, "WedID")
                            .Parameter(p => p.WreID, "WreID")
                            .Parameter(p => p.ArtID, "ArtID")
                            .Parameter(p => p.WedCount, "WedCount")
                            .Parameter(p => p.WedObservation, "WedObservation")
                            .Parameter(p => p.SecStatus, "SecStatus")
                            .Parameter(p => p.UsrCreateID, "UsrCreateID")
                )
            );
        }


    }
}
