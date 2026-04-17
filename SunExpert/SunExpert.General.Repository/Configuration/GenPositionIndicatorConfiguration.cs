using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository
{
    public class GenPositionIndicatorConfiguration : EntityTypeConfiguration<GenPositionIndicator>
    {
        public GenPositionIndicatorConfiguration() : this("dbo") { }
        public GenPositionIndicatorConfiguration(string schema)
        {
            string tableName = "GenPositionIndicator";
            ToTable(tableName, schema);
            HasKey(x => x.IndID);
            Property(x => x.IndID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName(tableName + "_I")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.IndDescription, "IndDescription")
                .Parameter(p => p.IndOrientation, "IndOrientation")
                .Parameter(p => p.IndPeriodicity, "IndPeriodicity")
                .Parameter(p => p.IndUnitMeasurement, "IndUnitMeasurement")
                .Parameter(p => p.IndStatus, "IndStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                  .Parameter(p => p.SecStatus, "SecStatus")
                )


            .Update(u =>
             u.HasName(tableName + "_U")
             .Parameter(p => p.IndID, "IndID")
               .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.IndDescription, "IndDescription")
                .Parameter(p => p.IndOrientation, "IndOrientation")
                .Parameter(p => p.IndPeriodicity, "IndPeriodicity")
                .Parameter(p => p.IndUnitMeasurement, "IndUnitMeasurement")
                .Parameter(p => p.IndStatus, "IndStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                  .Parameter(p => p.SecStatus, "SecStatus")
                ));
        }
    }
}

