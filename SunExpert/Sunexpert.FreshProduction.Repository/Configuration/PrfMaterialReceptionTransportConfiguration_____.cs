using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfMaterialReceptionTransportConfiguration : EntityTypeConfiguration<PrfMaterialReceptionTransport>
    {
        public PrfMaterialReceptionTransportConfiguration() : this("dbo") { }

        public PrfMaterialReceptionTransportConfiguration(string schema)
        {
            ToTable("prfMaterialReceptionTransport", schema);
            HasKey(x => x.MrtID);
            Property(x => x.MrtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.PrfMaterialReception).WithMany(a => a.DataReceptionTransport).HasForeignKey(b => b.MarID);

            //Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.prfMaterialReceptionTransport_I")

                        //.Parameter(p => p.MrtID, "MrtID")
                        .Parameter(p => p.MarID, "MarID")
                        .Parameter(p => p.MrtDate, "MrtDate")
                        .Parameter(p => p.Secstatus, "Secstatus")
                        .Parameter(p => p.TptId, "TptId")
                        .Parameter(p => p.HvsID, "HvsID")
                        .Parameter(p => p.RcsID, "RcsID")
                        .Parameter(p => p.MrtEnrollment, "MrtEnrollment")
                        .Parameter(p => p.MrtVehicle, "MrtVehicle")
                        .Parameter(p => p.MrtDriver, "MrtDriver")
                        .Parameter(p => p.MrtQuantityHarvester, "MrtQuantityHarvester")
                        .Parameter(p => p.MrtTon, "MrtTon")
                        .Parameter(p => p.TypeLoad, "TypeLoad")

                    )

                .Update(u =>
                    u.HasName("dbo.prfMaterialReceptionTransport_U")
                        .Parameter(p => p.MrtID, "MrtID")
                        .Parameter(p => p.MarID, "MarID")
                        .Parameter(p => p.MrtDate, "MrtDate")
                        .Parameter(p => p.Secstatus, "Secstatus")
                        .Parameter(p => p.TptId, "TptId")
                        .Parameter(p => p.HvsID, "HvsID")
                        .Parameter(p => p.RcsID, "RcsID")
                        .Parameter(p => p.MrtEnrollment, "MrtEnrollment")
                        .Parameter(p => p.MrtVehicle, "MrtVehicle")
                        .Parameter(p => p.MrtDriver, "MrtDriver")
                        .Parameter(p => p.MrtQuantityHarvester, "MrtQuantityHarvester")
                        .Parameter(p => p.MrtTon, "MrtTon")
                        .Parameter(p => p.TypeLoad, "TypeLoad")
                )

            );
        }
    }
}
