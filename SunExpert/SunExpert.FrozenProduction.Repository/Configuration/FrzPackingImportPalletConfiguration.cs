using SunExpert.FrozenProduction.Domain.Customize;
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
    public sealed class FrzPackingImportPalletConfiguration : EntityTypeConfiguration<FrzPackingImportPallet>
    {
        public FrzPackingImportPalletConfiguration() : this("dbo") { }
        public FrzPackingImportPalletConfiguration(string schema)
        {
            ToTable("FrzPackingImportPallet", schema);
            HasKey(x => x.PalID);
            Property(x => x.PalID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingImportPallet_I")
                 )

                .Update(u =>
                    u.HasName("FrzPackingImportPallet_U")
                )

            );
        }
    }
}
