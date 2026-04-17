using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfCreateLayetteConfiguration : EntityTypeConfiguration<PrfCreateLayette>
    {

        public PrfCreateLayetteConfiguration() : this("dbo") { }

        public PrfCreateLayetteConfiguration(string schema)
        {
            ToTable("PrfCreateLayette");
            HasKey(x => x.LayID);
            Property(x => x.LayObservation).HasMaxLength(500);
            Property(x => x.LayID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //HasMany(e => e.CreateLayetteDetail).WithRequired(e => e.CreateLayette);
            //Ignore(x => x.SecUpdate);
            //Ignore(x => x.LayRow);
            //Ignore(x => x.LayColumn);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfCreateLayette_I")
                    //.Parameter(p => p.LayID, "LayID")
                    .Parameter(p => p.LayNumberProcess, "LayNumberProcess")
                    .Parameter(p => p.LayNumberLayette, "LayNumberLayette")
                    .Parameter(p => p.LpcID, "LpcID")

                    .Parameter(p => p.LayObservation, "LayObservation")
                    //.Parameter(p => p.LayRow, "LayRow")
                    //.Parameter(p => p.LayColumn, "LayColumn")
                    .Parameter(p => p.LayStatus, "LayStatus")
                    .Parameter(p => p.TypeCoolingStatus, "TypeCoolingStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    //.Parameter(p => p.SecCreate, "SecCreate")
                    //.Parameter(p => p.SecUpdate, "SecUpdate")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
                .Update(u => u.HasName("dbo.PrfCreateLayette_U")
                    .Parameter(p => p.LayID, "LayID")
                    .Parameter(p => p.LayNumberProcess, "LayNumberProcess")
                    .Parameter(p => p.LayNumberLayette, "LayNumberLayette")
                    .Parameter(p => p.LpcID, "LpcID")
                    .Parameter(p => p.LayObservation, "LayObservation")
                    //.Parameter(p => p.LayRow, "LayRow")
                    //.Parameter(p => p.LayColumn, "LayColumn")
                    .Parameter(p => p.LayStatus, "LayStatus")
                    .Parameter(p => p.TypeCoolingStatus, "TypeCoolingStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    //.Parameter(p => p.SecCreate, "SecCreate")
                    //.Parameter(p => p.SecUpdate, "SecUpdate")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );

        }


    }
}
