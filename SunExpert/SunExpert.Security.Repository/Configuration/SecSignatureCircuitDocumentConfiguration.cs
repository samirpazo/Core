using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Security.Repository.Configuration
{
    public class SecSignatureCircuitDocumentConfiguration : EntityTypeConfiguration<SecSignatureCircuitDocument>
    {

        public SecSignatureCircuitDocumentConfiguration() : this("dbo") { }
        public SecSignatureCircuitDocumentConfiguration(string schema)
        {
            ToTable("SecSignatureCircuitDocument", schema);
            HasKey(x => x.ScdID);
            Property(x => x.ScdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("SecSignatureCircuitDocument_Insert")

            )
            .Update(u =>
                u.HasName("SecSignatureCircuitSigner_Insert")

            )
        );
        }


    }
}
