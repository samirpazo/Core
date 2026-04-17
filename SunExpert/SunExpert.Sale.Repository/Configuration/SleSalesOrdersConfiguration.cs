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
    internal sealed class SleSalesOrdersConfiguration : EntityTypeConfiguration<SleSalesOrders>
    {
        public SleSalesOrdersConfiguration(): this("")  { }
        public SleSalesOrdersConfiguration(string schema)
        {
            ToTable("SleSalesOrders", schema);
            HasKey(x => x.SosID);
            Property(x => x.SosID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //Property(x => x.BilRealAdvanceAmount).HasPrecision(14, 3); 

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(I => I.HasName("SleSalesOrders_I"))
                .Update(u => u.HasName("SleSalesOrders_U")
                    )
            );
        }
    }
}
