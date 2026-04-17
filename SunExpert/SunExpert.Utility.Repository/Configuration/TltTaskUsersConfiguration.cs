using SunExpert.Utility.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository.Configuration
{
    internal sealed class TltTaskUsersConfiguration : EntityTypeConfiguration<TltTaskUsers>
    {
        public TltTaskUsersConfiguration() : this("dbo") { }

        public TltTaskUsersConfiguration(string schema)
        {

            ToTable("TltTaskUsers", schema);
            HasKey(x => x.TtuID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TltTaskUsers_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TltTaskUsers_U")
                )
            );
        }
    }
}
