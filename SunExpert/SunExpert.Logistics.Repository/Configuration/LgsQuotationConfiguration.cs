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
    public class LgsQuotationConfiguration : EntityTypeConfiguration<LgsQuotation>
    {
        public LgsQuotationConfiguration() : this("dbo") { }
        public LgsQuotationConfiguration(string schema)
        {
            ToTable("LgsQuotation", schema);
            HasKey(x => x.QttID);
            Property(x => x.QttID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("LgsQuotation_I"))
                .Update(u => u.HasName("LgsQuotation_U"))
            );
        }
    }
}
