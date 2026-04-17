using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzExportPalletDetailConfigutation : EntityTypeConfiguration<FrzExportPalletDetail>
    {
        public FrzExportPalletDetailConfigutation() : this("dbo") { }

        public FrzExportPalletDetailConfigutation(string schema)
        {
            ToTable("FrzExportPalletDetail", schema);
            HasKey(x => x.EpdID);
            HasRequired(b => b.FrzExportPallet).WithMany(a => a.FrzExportPalletDetails).HasForeignKey(b => b.ExpID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.EpdQuantityTotalWeighBox);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzExportPalletDetail_I")
                )
                .Update(u =>
                    u.HasName("FrzExportPalletDetail_U")
                )
            );
        }


    }
}
