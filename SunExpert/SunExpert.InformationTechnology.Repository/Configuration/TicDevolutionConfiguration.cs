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
    internal sealed class TicDevolutionConfiguration : EntityTypeConfiguration<TicDevolution>
    {
        public TicDevolutionConfiguration() : this("dbo") { }

        public TicDevolutionConfiguration(string schema)
        {
            ToTable("TicDevolution", schema);
            HasKey(x => x.TdtID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicDevolution_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicDevolution_U")
                )
            );
        }
    }
}
