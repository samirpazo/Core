using SunExpert.Utility.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository.Configuration
{
    internal sealed class TltCheckListUserConfiguration : EntityTypeConfiguration<TltCheckListUser>
    {
        public TltCheckListUserConfiguration() : this("dbo") { }

        public TltCheckListUserConfiguration(string schema)
        {
            ToTable("TltCheckListUser", schema);
            HasKey(x => x.ClsID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TltCheckListUser_I")
                )

                .Update(u =>
                    u.HasName("dbo.TltCheckListUser_U")
                )
            );
        }
    }
}
