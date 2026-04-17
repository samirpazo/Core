using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentAssignamentNewConfiguration : EntityTypeConfiguration<TicEquipmentAssignamentNew>
    {
        public TicEquipmentAssignamentNewConfiguration() : this("dbo") { }

        public TicEquipmentAssignamentNewConfiguration(string schema)
        {
            ToTable("TICEquipmentAssignamentNew", schema);
            HasKey(x => x.EanID);

            MapToStoredProcedures(x =>
                x.Insert(i => 
                    i.HasName("TicEquipmentAssignamentNew_I")
                )

                .Update(u =>
                    u.HasName("TicEquipmentAssignamentNew_U")
                )
            );
        }
    }
}
