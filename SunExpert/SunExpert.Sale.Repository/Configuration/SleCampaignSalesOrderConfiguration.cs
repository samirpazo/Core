using SunExpert.Sale.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Sale.Repository.Configuration
{
    internal sealed class SleCampaignSalesOrderConfiguration : EntityTypeConfiguration<SleCampaignSalesOrder>
    {
        public SleCampaignSalesOrderConfiguration(): this("")  { }
        public SleCampaignSalesOrderConfiguration(string schema)
        {
            ToTable("SleCampaignSalesOrder", schema);
            HasKey(x => x.CsoID);
            Property(x => x.CsoID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //Property(x => x.BilRealAdvanceAmount).HasPrecision(14, 3); 

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
          


            MapToStoredProcedures(x =>
                x.Insert(I => I.HasName("SleCampaignSalesOrder_I"))
                .Update(u => u.HasName("SleCampaignSalesOrder_U")
                    )
            );
        }
    }
}
