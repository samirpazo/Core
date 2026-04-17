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
    public class SecSignatureCircuitSignerConfiguration : EntityTypeConfiguration<SecSignatureCircuitSigner>
    {

        public SecSignatureCircuitSignerConfiguration() : this("dbo") { }
        public SecSignatureCircuitSignerConfiguration(string schema)
        {
            ToTable("SecSignatureCircuitSigner", schema);
            HasKey(x => x.ScsID);
            Property(x => x.ScsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("SecSignatureCircuitSigner_Insert")

            )
            .Update(u =>
                u.HasName("SecSignatureCircuitSigner_Insert")

            )
        );
        }



    }
}
