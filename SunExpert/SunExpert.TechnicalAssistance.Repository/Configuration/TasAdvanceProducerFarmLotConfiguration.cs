using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasAdvanceProducerFarmLotConfiguration: EntityTypeConfiguration<TasAdvanceProducerFarmLot>
    {
    
        public TasAdvanceProducerFarmLotConfiguration() : this("dbo") { }
        public TasAdvanceProducerFarmLotConfiguration(string schema)
        {

            ToTable("TasAdvanceProducerFarmLot", schema);
            HasKey(x => x.ApfID);
            //Property(x => x.ApdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.AdvanceProducer).WithMany(x => x.AdvanceProducerFarmLot).HasForeignKey<int>(x => x.AdpID);

            MapToStoredProcedures(x =>
                  x.Insert(i => i.HasName("dbo.TasAdvanceProducerFarmLot_I"))
                  .Update(u => u.HasName("dbo.TasAdvanceProducerFarmLot_U"))
              );
        }
    }
}
