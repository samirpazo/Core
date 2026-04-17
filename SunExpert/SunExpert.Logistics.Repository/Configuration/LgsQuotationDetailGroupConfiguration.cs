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
    public class LgsQuotationDetailGroupConfiguration : EntityTypeConfiguration<LgsQuotationDetailGroup>
    {
        public LgsQuotationDetailGroupConfiguration() : this("dbo") { }
        public LgsQuotationDetailGroupConfiguration(string schema)
        {
            ToTable("LgsQuotationDetailGroup", schema);
            HasKey(x => x.QdgID);
            Property(x => x.QdgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(x => x.QuotationGroupSupplier)
                .WithMany(i => i.DetailGroup)
                .HasForeignKey(x => x.QtsID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("LgsQuotationDetailGroup_I"))
                .Update(u => u.HasName("LgsQuotationDetailGroup_U"))
            );
        }
    }
}
