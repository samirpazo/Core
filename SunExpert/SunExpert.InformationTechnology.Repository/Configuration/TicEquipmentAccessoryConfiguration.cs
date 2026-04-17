using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentAccessoryConfiguration : EntityTypeConfiguration<TicEquipmentAccessory>
    {
        public TicEquipmentAccessoryConfiguration() : this("dbo") { }

        public TicEquipmentAccessoryConfiguration(string schema)
        {
            ToTable("TICEquipmentAccessory", schema);
            HasKey(x => x.EayID);

            MapToStoredProcedures(x =>
                x.Insert(i => 
                    i.HasName("TicEquipmentAccessory_I")
                )

                .Update(u =>
                    u.HasName("TicEquipmentAccessory_U")
                )
            );
        }
    }
}
