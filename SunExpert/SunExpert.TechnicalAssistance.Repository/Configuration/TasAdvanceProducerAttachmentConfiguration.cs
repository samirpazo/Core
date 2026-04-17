using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasAdvanceProducerAttachmentConfiguration : EntityTypeConfiguration<TasAdvanceProducerAttachment>
    {

        public TasAdvanceProducerAttachmentConfiguration() : this("dbo") { }

        public TasAdvanceProducerAttachmentConfiguration(string schema)
        {

            ToTable("TasAdvanceProducerAttachment", schema);
            HasKey(x => x.ApaID);


            MapToStoredProcedures(x =>
                  x.Insert(i => i.HasName("dbo.TasAdvanceProducerAttachment_I"))
                  .Update(u => u.HasName("dbo.TasAdvanceProducerAttachment_U"))
              );
        }
    }
}
