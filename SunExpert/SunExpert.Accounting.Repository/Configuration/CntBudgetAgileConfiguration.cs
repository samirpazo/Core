using SunExpert.Accounting.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Accounting.Repository.Configuration
{
    public class CntBudgetAgileConfiguration : EntityTypeConfiguration<CntBudgetAgile>
    {
        public CntBudgetAgileConfiguration() : this("dbo") { }

        public CntBudgetAgileConfiguration(string schema)
        {
            ToTable("CntBudgetAgile", schema);
            HasKey(x => x.BgtID);
            Property(x => x.BgtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //Ignore(x => x.UsrUpdateID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.CntBudgetAgile_I")
                )
                .Update(u => u.HasName("dbo.CntBudgetAgile_U")
                )
            );
        }
    }
}
