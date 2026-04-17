using SunExpert.TechnicalAssistance.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasReceptionTransferConfiguration : EntityTypeConfiguration<TasReceptionTransfer>
    {
        public TasReceptionTransferConfiguration() : this("dbo") { }

        public TasReceptionTransferConfiguration (string schema)
        {
            ToTable("TasReceptionTransfer", schema);
            HasKey(x => x.TrtID);

            MapToStoredProcedures(x =>
             x.Insert(i =>
             i.HasName("TasReceptionTransfer_I") )
             .Update(u =>
             u.HasName("TasReceptionTransfer_U"))
            );
        }
    }
}
