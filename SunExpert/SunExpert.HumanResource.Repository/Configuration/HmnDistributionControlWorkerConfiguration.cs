using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository.Configuration
{   
    internal sealed class HmnDistributionControlWorkerConfiguration : EntityTypeConfiguration<HmnDistributionControlWorker>
    {
        public HmnDistributionControlWorkerConfiguration() : this("dbo") { }
        public HmnDistributionControlWorkerConfiguration(string schema)
        {
            ToTable("HmnDistributionControlWorker", schema);
            HasKey(x => x.DcwID);
            Property(x => x.DcwID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);           

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnDistributionControlWorker_I"))
             .Update(u =>
                u.HasName("dbo.HmnDistributionControlWorker_U"))
            );
        }
    }
}
