using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;
namespace SunExpert.Logistics.Repository.Configuration
{
    public class LgsQuoteConfiguration : EntityTypeConfiguration<LgsQuote>
    {
        public LgsQuoteConfiguration() : this("dbo") { }
        public LgsQuoteConfiguration(string schema)
        {
            ToTable("LgsQuote", schema);
            HasKey(x => x.QuoID);
            Property(x => x.QuoID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            //this.HasRequired(x => x.Supplier).WithMany(x=>x.Quotes).HasForeignKey(x=>x.SupCode);
            this.HasRequired(x => x.QuoteGroup).WithMany(x => x.Quotes).HasForeignKey(x => x.GrqID);
            MapToStoredProcedures(x =>
           x.Insert(i =>
               i.HasName("dbo.LgsQuote_I")
               .Parameter(p => p.GrqID, "GrqID")
                .Parameter(p => p.QuoDocumentNumber, "QuoDocumentNumber")
               .Parameter(p => p.SupCode, "SupCode")
               .Parameter(p => p.QuoContactName, "QuoContactName")
               .Parameter(p => p.QuoContactTelephone, "QuoContactTelephone")
               .Parameter(p => p.QuoContactEmail, "QuoContactEmail")
               .Parameter(p => p.QuoStatus, "QuoStatus")
               .Parameter(p => p.SecStatus, "SecStatus")
               .Parameter(p => p.UsrCreateID, "UsrCreateID")
               .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
               ));

        }
    }
}
