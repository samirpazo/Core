using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicTaskConfiguration : EntityTypeConfiguration<TicTask>
    {
        public TicTaskConfiguration() : this("dbo") { }

        public TicTaskConfiguration(string schema)
        {
            //ToTable("TicTask", schema);
            //HasKey(x => x.TskID);
            //Property(x => x.TskID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //HasMany(q => q.itemsDetail).WithRequired(x => x.TicTask).HasForeignKey(x => x.TskID);

            ToTable("TicTask", schema);
            HasKey(x => x.TskID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicTask_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicTask_U")
                )
            );
        }
    }
}
