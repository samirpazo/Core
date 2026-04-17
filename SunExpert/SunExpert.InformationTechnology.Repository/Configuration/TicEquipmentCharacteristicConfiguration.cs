using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentCharacteristicConfiguration : EntityTypeConfiguration<TicEquipmentCharacteristic>
    {
        public TicEquipmentCharacteristicConfiguration() : this("dbo") { }

        public TicEquipmentCharacteristicConfiguration(string schema)
        {
            ToTable("TICEquipmentCharacteristics", schema);
            HasKey(x => x.EctID);

            MapToStoredProcedures(x =>
                x.Insert(i => 
                    i.HasName("TicEquipmentCharacteristic_I")
                )

                .Update(u =>
                    u.HasName("TicEquipmentCharacteristic_U")
                )
            );
        }
    }
}
