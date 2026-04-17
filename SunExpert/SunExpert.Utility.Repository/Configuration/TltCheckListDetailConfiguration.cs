using SunExpert.Utility.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository.Configuration
{
    internal sealed class TltCheckListDetailConfiguration : EntityTypeConfiguration<TltCheckListDetail>
    {
        public TltCheckListDetailConfiguration() : this("dbo") { }

        public TltCheckListDetailConfiguration(string schema)
        {
            ToTable("TltCheckListDetail", schema);
            HasKey(x => x.CldID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TltCheckListDetail_I")
                )

                .Update(u =>
                    u.HasName("dbo.TltCheckListDetail_U")
                )
            );
        }
    }
}
