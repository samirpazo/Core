using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Configuration
{
    public class LgsInventoryExitDetailConfiguration : EntityTypeConfiguration<LgsInventoryExitDetail>
    {
        public LgsInventoryExitDetailConfiguration() : this("dbo") { }
        public LgsInventoryExitDetailConfiguration(string schema)
        {
            ToTable("LgsInventoryExitDetail", schema);
            HasKey(x => x.IedID);
            Property(x => x.IedID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            HasRequired(b => b.InventoryExit).WithMany(a => a.Details).HasForeignKey<int>(b => (int)b.IexID);

            MapToStoredProcedures(x =>
            x.Insert(i =>

                i.HasName("dbo.LgsInventoryExitDetail_I")
            .Parameter(p => p.IedDescription, "IedDescription")
              .Parameter(p => p.ArtCode, "ArtCode")
               .Parameter(p => p.WhsID, "WhsID")
                .Parameter(p => p.IedQuantity, "IedQuantity")
                 .Parameter(p => p.TypeCost, "TypeCost")
                  .Parameter(p => p.CceID, "CceID")
                 .Parameter(p => p.BslID, "BslID")
                .Parameter(p => p.PrjCode, "PrjCode")
                .Parameter(p => p.DerDocumentNumber, "DerDocumentNumber")
                .Parameter(p => p.DerNumLine, "DerNumLine")
               .Parameter(p => p.SitID, "SitID")
               .Parameter(p => p.ComID, "ComID")
                .Parameter(p => p.SisID, "SisID")
                .Parameter(p => p.TypeMaintenance, "TypeMaintenance")
                 .Parameter(p => p.IedStatus, "IedStatus")
               .Parameter(p => p.SecStatus, "SecStatus")
              .Parameter(p => p.UsrCreateID, "UsrCreateID")
              .Parameter(p => p.UsrUpdateID, "UsrUpdateID")

                ));

        }

    }
}