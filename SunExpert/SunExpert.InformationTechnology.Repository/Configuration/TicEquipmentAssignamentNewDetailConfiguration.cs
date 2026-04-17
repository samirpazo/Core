using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicEquipmentAssignamentNewDetailConfiguration : EntityTypeConfiguration<TicEquipmentAssignamentNewDetail>
    {
        public TicEquipmentAssignamentNewDetailConfiguration() : this("dbo") { }

        public TicEquipmentAssignamentNewDetailConfiguration(string schema)
        {
            ToTable("TICEquipmentAssignamentDetailNew", schema);
            HasKey(x => x.EadID);
            HasRequired(b => b.TicEquipmentAssignamentNew).WithMany(a => a.ItemsDetail).HasForeignKey(b => b.EanID);

            MapToStoredProcedures(x =>
                x.Insert(i => 
                    i.HasName("TicEquipmentAssignamentNewDetail_I")
                )

                .Update(u =>
                    u.HasName("TicEquipmentAssignamentNewDetail_U")
                )
            );
        }
    }
}
