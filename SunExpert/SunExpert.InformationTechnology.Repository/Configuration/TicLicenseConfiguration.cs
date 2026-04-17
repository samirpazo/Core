using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicLicenseConfiguration : EntityTypeConfiguration<TicLicense>
    {

        public TicLicenseConfiguration() : this("dbo") { }

        public TicLicenseConfiguration(string schema)
        {
            ToTable("TicEquipmentLicense", schema);
            //ToTable("TicLicense", schema);
            HasKey(x => x.LcsID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicEquipmentLicense_I")
                    //i.HasName("dbo.TicLicense_I")
                )

                .Update(u =>
                    u.HasName("dbo.TTicEquipmentLicense_U")
                    //u.HasName("dbo.TicLicense_U")
                )
            );
        }

    }
}
