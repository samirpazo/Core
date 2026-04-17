using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public sealed class TasWarehouseEntranceConfiguration : EntityTypeConfiguration<TasWarehouseEntrance>
    {

        public TasWarehouseEntranceConfiguration() : this("dbo") { }

        public TasWarehouseEntranceConfiguration(string schema)
        {
            ToTable("TasWarehouseEntrance");
            HasKey(x => x.WreID);
            Property(x => x.WreID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasWarehouseEntrance_I")
                        .Parameter(p => p.WreNumberRequirement, "WreNumberRequirement")
                        .Parameter(p => p.WreReason, "WreReason")
                        .Parameter(p => p.WreDate, "WreDate")
                        .Parameter(p => p.SecStatus, "SecStatus")
                        .Parameter(p => p.UsrCreateID, "UsrCreateID")
                        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )

            .Update(u =>
                u.HasName("dbo.TasWarehouseEntrance_U")
                    .Parameter(p => p.WreID, "WreID")
                    .Parameter(p => p.WreNumberRequirement, "WreNumberRequirement")
                    .Parameter(p => p.WreReason, "WreReason")
                    .Parameter(p => p.WreDate, "WreDate")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            );
        }


    }
}
