using SunExpert.HumanResource.Domain;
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
    internal sealed class HmnRemoteTasksConfiguration : EntityTypeConfiguration<HmnRemoteTasks>
    {
        public HmnRemoteTasksConfiguration() : this("dbo") { }
        public HmnRemoteTasksConfiguration(string schema)
        {
            ToTable("HmnRemoteTasks", schema);
            HasKey(x => x.RtkID);
            Property(x => x.RtkID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnRemoteTasks_I"))
             .Update(u =>
                u.HasName("dbo.HmnRemoteTasks_U"))
            );
        }
    }
}
