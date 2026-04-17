using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentConfiguration : EntityTypeConfiguration<TicEquipment>
    {
        public TicEquipmentConfiguration() : this("dbo") { }

        public TicEquipmentConfiguration(string schema)
        {
            ToTable("TICCategoryEquipment", schema);
            HasKey(x => x.CgeID);

            MapToStoredProcedures(x =>
                x.Insert(i => 
                    i.HasName("TicEquipment_I")
                )

                .Update(u =>
                    u.HasName("TicEquipment_U")
                )
            );
        }
    }
}
