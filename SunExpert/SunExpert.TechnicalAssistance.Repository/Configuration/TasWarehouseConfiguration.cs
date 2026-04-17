using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public sealed class TasWarehouseConfiguration : EntityTypeConfiguration<TasWarehouse>
    {

        public TasWarehouseConfiguration() : this("dbo") { }

        public TasWarehouseConfiguration(string schema)
        {
            ToTable("TasWarehouse");
            HasKey(x => x.WrhID);
            Property(x => x.WrhID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasWarehouse_I")
                        .Parameter(p => p.ArtID, "ArtID")
                        .Parameter(p => p.WrhStock, "WrhStock")
                        .Parameter(p => p.WrhNumberRequirement, "WrhNumberRequirement")
                        .Parameter(p => p.SecStatus, "SecStatus")
                        .Parameter(p => p.UsrCreateID, "UsrCreateID")
                        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )

            //.Update(u =>
            //    u.HasName("dbo.TasCertificationSchedule_U")
            //        .Parameter(p => p.CsID, "CsID")
            //        .Parameter(p => p.TcID, "TcID")
            //        .Parameter(p => p.TcdID, "TcdID")
            //        .Parameter(p => p.CsDate, "CsDate")
            //        .Parameter(p => p.CsStatus, "CsStatus")
            //        .Parameter(p => p.SecStatus, "SecStatus")
            //        .Parameter(p => p.UsrCreateID, "UsrCreateID")
            //        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            //)
            );
        }


    }
}
