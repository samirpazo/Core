using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasProjectionsConfiguration : EntityTypeConfiguration<TasProjections>
    {
        public TasProjectionsConfiguration() : this("dbo") { }
        public TasProjectionsConfiguration(string schema)
        {
            ToTable("TasProjections", schema);
            HasKey(x => x.PjtID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasProjections_I"))

            .Update(u =>
                u.HasName("dbo.TasProjections_U"))
            );
        }
    }
}
