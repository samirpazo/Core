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
    public class LgsExitSealsConfiguration : EntityTypeConfiguration<LgsExitSeals>
    {
        public LgsExitSealsConfiguration() : this("dbo") { }
        public LgsExitSealsConfiguration(string schema)
        {
            ToTable("LgsExitSeals", schema);
            HasKey(x => x.SlsID);
            Property(x => x.SlsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("LgsExitSeals_I"))
                .Update(u => u.HasName("LgsExitSeals_U"))
            );
        }
    }
}
