using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfReasonableExpectationsConfiguration : EntityTypeConfiguration<PrfReasonableExpectations>
    {
        public PrfReasonableExpectationsConfiguration() : this("dbo") { }
        public PrfReasonableExpectationsConfiguration(string schema)
        {
            ToTable("PrfReasonableExpectations", schema);
            HasKey(x => x.RexID);
            Property(x => x.RexID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("PrfReasonableExpectations_I")
                    .Parameter(p => p.RexDescription, "RexDescription")
                    .Parameter(p => p.TypeProductivityMeasurement, "TypeProductivityMeasurement")
                    .Parameter(p => p.RexMeasurement, "RexMeasurement")
                    .Parameter(p => p.TypeUnitOfMeasurement, "TypeUnitOfMeasurement")
                    .Parameter(p => p.RexStatus, "RexStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                ).Update(u =>
                    u.HasName("PrfReasonableExpectations_U")
                    .Parameter(p => p.RexID, "RexID")
                    .Parameter(p => p.RexDescription, "RexDescription")
                    .Parameter(p => p.TypeProductivityMeasurement, "TypeProductivityMeasurement")
                    .Parameter(p => p.RexMeasurement, "RexMeasurement")
                    .Parameter(p => p.TypeUnitOfMeasurement, "TypeUnitOfMeasurement")
                    .Parameter(p => p.RexStatus, "RexStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                    )
                );
        }

    }
}
