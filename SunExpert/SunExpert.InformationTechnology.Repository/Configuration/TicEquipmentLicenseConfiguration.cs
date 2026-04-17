using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentLicenseConfiguration : EntityTypeConfiguration<TicEquipmentLicense>
    {
        public TicEquipmentLicenseConfiguration() : this("dbo") { }

        public TicEquipmentLicenseConfiguration(string schema)
        {
            ToTable("TICEquipmentLicense", schema);
            HasKey(x => x.TelID);

            MapToStoredProcedures(x =>
                x.Insert(i => 
                    i.HasName("TicEquipmentLicense_I")
                )

                .Update(u =>
                    u.HasName("TicEquipmentLicense_U")
                )
            );
        }
    }
}
