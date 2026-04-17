using SunExpert.Logistics.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Repository.Configuration
{
    public class LgsRequirementMovementConfiguration : EntityTypeConfiguration<LgsRequirementMovement>
    {
        public LgsRequirementMovementConfiguration() : this("dbo") { }
        public LgsRequirementMovementConfiguration(string schema)
        {
            ToTable("LgsRequirementMovement", schema);
            HasKey(x => x.MovID);

            Property(x => x.MovID)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.LgsRequirementMovement_I"))
                 .Update(u => u.HasName("dbo.LgsRequirementMovement_U"))
            );
        }
    }
}
