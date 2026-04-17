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
    internal sealed class TicTaskUsersConfiguration : EntityTypeConfiguration<TicTaskUsers>
    {
        public TicTaskUsersConfiguration() : this("dbo") { }

        public TicTaskUsersConfiguration(string schema)
        {
            //ToTable("TicTaskUsers", schema);
            //HasKey(x => x.TtuID);
            //Property(x => x.TtuID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //HasRequired(b => b.TicTask).WithMany(a => a.itemsDetail).HasForeignKey(b => b.TskID);

            ToTable("TicTaskUsers", schema);
            HasKey(x => x.TtuID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicTaskUsers_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicTaskUsers_U")
                )
            );
        }
    }
}
