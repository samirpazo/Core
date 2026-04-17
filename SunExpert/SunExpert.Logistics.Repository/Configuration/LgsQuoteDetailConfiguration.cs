using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Configuration
{//
    public class LgsQuoteDetailConfiguration : EntityTypeConfiguration<LgsQuoteDetail>
    {
        public LgsQuoteDetailConfiguration() : this("dbo") { }
        public LgsQuoteDetailConfiguration(string schema)
        {
            ToTable("LgsQuoteDetail", schema);
            HasKey(x => x.QudID);
            Property(x => x.QudID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            HasRequired(b => b.Quote).WithMany(a => a.details).HasForeignKey<int>(b => b.QuoID);

            MapToStoredProcedures(x =>
          x.Insert(i =>
              i.HasName("dbo.LgsQuoteDetail_I")
              .Parameter(p => p.QuoID, "QuoID")
               .Parameter(p => p.DerID, "DerID")
              .Parameter(p => p.DerDescription, "DerDescription")
              .Parameter(p => p.DerQuantity, "DerQuantity")
              .Parameter(p => p.ArtCode, "ArtCode")
              .Parameter(p => p.UnitMeasurement, "UnitMeasurement")
              .Parameter(p => p.QudStatus, "QudStatus")
              .Parameter(p => p.SecStatus, "SecStatus")
              .Parameter(p => p.UsrCreateID, "UsrCreateID")
              .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
              ));
        }

    }
}