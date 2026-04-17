using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicRequirementsRequestConfiguration : EntityTypeConfiguration<TicRequirementsRequest>
    {

        public TicRequirementsRequestConfiguration() : this("dbo") { }

        public TicRequirementsRequestConfiguration(string schema)
        {
            ToTable("TicRequirementsRequest", schema);
            HasKey(x => x.RrID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicRequirementsRequest_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicRequirementsRequest_U")
                )
            );
        }


    }
}
