using SunExpert.Logistics.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Repository.Configuration
{
    public class LgsQuotationSupplierConfiguration : EntityTypeConfiguration<LgsQuotationSupplier>
    {
        public LgsQuotationSupplierConfiguration() : this("dbo") { }
        public LgsQuotationSupplierConfiguration(string schema)
        {
            ToTable("LgsQuotationSupplier", schema);
            HasKey(x => x.QtsID);
            Property(x => x.QtsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(x => x.QuotationSupplier)
                .WithMany(i => i.Supplier)
                .HasForeignKey(x => x.QttID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("LgsQuotationSupplier_I"))
                .Update(u => u.HasName("LgsQuotationSupplier_U"))
            );
        }
    }
}
