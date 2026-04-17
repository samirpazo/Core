using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasTransferTruckConfiguration : EntityTypeConfiguration<TasTransferTruck>
    {
        public TasTransferTruckConfiguration() : this("dbo") { }

        public TasTransferTruckConfiguration(string schema)
        {
            ToTable("TasTransferTruck");
            HasKey(x => x.TftID);
            Ignore(x => x.VehRucTransfer);
            Ignore(x => x.VehBusinessNameTransfer);
            Ignore(x => x.VehRucToTransfer);
            Ignore(x => x.VehBusinessNameToTransfer);
            Ignore(x => x.TypeCrop);
            Ignore(x => x.TypeCultive);
            Ignore(x => x.VrtID);
            Ignore(x => x.TftDate);
            Ignore(x => x.TftDate);
            //Ignore(x => x.VehPlateTransfer);
            //Ignore(x => x.VehPlateToTransfer);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                       i.HasName("TasTransferTruck_I")
                   )
                .Update(u =>
                    u.HasName("TasTransferTruck_U")
                )
            );
        }
    }
}
