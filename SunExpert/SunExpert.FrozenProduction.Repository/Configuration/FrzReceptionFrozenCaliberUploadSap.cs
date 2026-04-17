using SunExpert.FrozenProduction.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzReceptionFrozenCaliberUploadSapConfiguration : EntityTypeConfiguration<FrzReceptionFrozenCaliberUploadSap>
    {
        public FrzReceptionFrozenCaliberUploadSapConfiguration() : this("dbo") { }

        public FrzReceptionFrozenCaliberUploadSapConfiguration(string schem)
        {
            ToTable("FrzReceptionFrozenCaliberSap");
            HasKey(x => x.RfcID);
            Property(x => x.RfcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.FrzReceptionFrozenUploadSap).WithMany(a => a.itemsCaliber).HasForeignKey(b => b.RfsID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzReceptionFrozenCaliberSap_I")
                )
            .Update(u =>
                u.HasName("FrzReceptionFrozenCaliberSap_U")
               )
            );
        }
    }
}
