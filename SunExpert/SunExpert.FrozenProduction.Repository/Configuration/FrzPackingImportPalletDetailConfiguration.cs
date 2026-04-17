using SunExpert.FrozenProduction.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzPackingImportPalletDetailConfiguration : EntityTypeConfiguration<FrzPackingImportPalletDetail>
    {
        public FrzPackingImportPalletDetailConfiguration() : this("dbo") { }

        public FrzPackingImportPalletDetailConfiguration(string schema)
        {
            ToTable("FrzPackingImportPalletDetail", schema);
            HasKey(x => x.DerID);
            Property(x => x.DerID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.Pallet).WithMany(b => b.Detail).HasForeignKey(b => b.PalID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                        i.HasName("dbo.FrzPackingImportPalletDetail_I")
                    )
                .Update(u =>
                        u.HasName("dbo.FrzPackingImportPalletDetail_U")
                    )
            );
        }
    }
}
