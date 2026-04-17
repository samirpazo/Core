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
    public class SecSignatureCircuitConfiguration : EntityTypeConfiguration<SecSignatureCircuit>
    {
        public SecSignatureCircuitConfiguration() : this("dbo") { }
        public SecSignatureCircuitConfiguration(string schema)
        {
            ToTable("SecSignatureCircuits", schema);
            HasKey(x => x.SciID);
            Property(x => x.SciID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("SecSignatureCircuit_Insert")

            )
            .Update(u =>
                u.HasName("SecSignatureCircuit_UpdateStep")

            )
        );
        }


    }
}
