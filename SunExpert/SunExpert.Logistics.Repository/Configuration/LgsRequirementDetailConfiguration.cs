using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository
{
    public class LgsRequirementDetailConfiguration : EntityTypeConfiguration<LgsRequirementDetail>
    {

        public LgsRequirementDetailConfiguration() : this("dbo") { }
        public LgsRequirementDetailConfiguration(string schema)
        {
            ToTable("LgsRequirementDetail", schema);
            HasKey(x => x.DerID);
            Property(x => x.DerID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.DerQuantity).HasPrecision(18,4);
            Property(x => x.DerQuantity).HasPrecision(18,4);


            HasRequired(b => b.Requirement).WithMany(a => a.Details).HasForeignKey<int>(b => (int)b.ReqID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.LgsRequirementDetail_I")
                .Parameter(p => p.ReqID, "ReqID")
                .Parameter(p => p.ReqIDPurchase, "ReqIDPurchase")
                .Parameter(p => p.DerIDPurchase, "DerIDPurchase")
                .Parameter(p => p.DerNumLine, "DerNumLine")
                .Parameter(p => p.ArtCode, "ArtCode")
                .Parameter(p => p.DerDescription, "DerDescription")
                .Parameter(p => p.DerQuantity, "DerQuantity")
                .Parameter(p => p.UnitMeasurement, "UnitMeasurement")
                .Parameter(p => p.TypeCurrency, "TypeCurrency")
                .Parameter(p => p.DerAmount, "DerAmount")
                .Parameter(p => p.WhsID, "WhsID")
                .Parameter(p => p.CceID, "CceID")
                .Parameter(p => p.TypeCost, "TypeCost")
                .Parameter(p => p.BslID, "BslID")
                .Parameter(p => p.ReqAccount, "ReqAccount")
                .Parameter(p => p.ReqDate, "ReqDate")
                .Parameter(p => p.ReqAttentionDate, "ReqAttentionDate")
                .Parameter(p => p.DerQuantityServed, "DerQuantityServed")
                .Parameter(p => p.DerObservation, "DerObservation")
                .Parameter(p => p.PrjCode, "PrjCode")
                .Parameter(p => p.SisID, "SisID")
                .Parameter(p => p.SitID, "SitID")
                .Parameter(p => p.ComID, "ComID")
                .Parameter(p => p.TypeMaintenance, "TypeMaintenance")
                .Parameter(p => p.DerStatus, "DerStatus")

                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.PstID, "PstID")

                )
            .Update(u =>
                u.HasName("dbo.LgsRequirementDetail_U")
                .Parameter(p => p.ReqID, "ReqID")
                .Parameter(p => p.DerID, "DerID")
                .Parameter(p => p.ReqIDPurchase, "ReqIDPurchase")
                .Parameter(p => p.DerIDPurchase, "DerIDPurchase")
                .Parameter(p => p.DerNumLine, "DerNumLine")
                .Parameter(p => p.ArtCode, "ArtCode")
                .Parameter(p => p.DerDescription, "DerDescription")
                .Parameter(p => p.DerQuantity, "DerQuantity")
                .Parameter(p => p.UnitMeasurement, "UnitMeasurement")
                .Parameter(p => p.TypeCurrency, "TypeCurrency")
                .Parameter(p => p.DerAmount, "DerAmount")
                .Parameter(p => p.WhsID, "WhsID")
                .Parameter(p => p.CceID, "CceID")
                .Parameter(p => p.TypeCost, "TypeCost")
                .Parameter(p => p.BslID, "BslID")
                .Parameter(p => p.ReqAccount, "ReqAccount")
                .Parameter(p => p.ReqDate, "ReqDate")
                .Parameter(p => p.ReqAttentionDate, "ReqAttentionDate")
                .Parameter(p => p.DerQuantityServed, "DerQuantityServed")
                .Parameter(p => p.DerObservation, "DerObservation")
                .Parameter(p => p.PrjCode, "PrjCode")
                .Parameter(p => p.SisID, "SisID")
                .Parameter(p => p.SitID, "SitID")
                .Parameter(p => p.ComID, "ComID")
                .Parameter(p => p.TypeMaintenance, "TypeMaintenance")
                .Parameter(p => p.DerStatus, "DerStatus")

                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.PstID, "PstID")
                ));
        }

    }
}
