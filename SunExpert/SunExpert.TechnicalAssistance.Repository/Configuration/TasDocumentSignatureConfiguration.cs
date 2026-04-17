using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasDocumentSignatureConfiguration : EntityTypeConfiguration<TasDocumentSignature>
    {
        public TasDocumentSignatureConfiguration() : this("dbo") { }

        public TasDocumentSignatureConfiguration(string schema)
        {

            ToTable("TasDocumentSignature", schema);
            HasKey(x => x.DtsID);

            MapToStoredProcedures(x =>
                  x.Insert(i => i.HasName("dbo.TasDocumentSignature_I"))
                  .Update(u => u.HasName("dbo.TasDocumentSignature_U"))
              );
        }



    }
}
