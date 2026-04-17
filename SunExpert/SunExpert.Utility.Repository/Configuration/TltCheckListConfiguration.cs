using SunExpert.Utility.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository.Configuration
{
    internal sealed class TltCheckListConfiguration : EntityTypeConfiguration<TltCheckList>
    {
        public TltCheckListConfiguration() : this("dbo") { }

        public TltCheckListConfiguration(string schema)
        {
            ToTable("TltCheckList", schema);
            HasKey(x => x.CktID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TltCheckList_I")
                )

                .Update(u =>
                    u.HasName("dbo.TltCheckList_U")
                )
            );
        }
    }
}
