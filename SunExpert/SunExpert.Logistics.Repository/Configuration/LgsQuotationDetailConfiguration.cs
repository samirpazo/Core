using SunExpert.Logistics.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Repository
{
    public class LgsQuotationDetailConfiguration : EntityTypeConfiguration<LgsQuotationDetail>
    {
        public LgsQuotationDetailConfiguration() : this("dbo") { }
        public LgsQuotationDetailConfiguration(string schema)
        {
            ToTable("LgsQuotationDetail", schema);
            HasKey(x => x.QdtID);
            Property(x => x.QdtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(x => x.QuotationSupplier)
                .WithMany(i => i.Detail)
                .HasForeignKey(x => x.QtsID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("LgsQuotationDetail_I"))
                .Update(u => u.HasName("LgsQuotationDetail_U"))
            );
        }
    }
}
