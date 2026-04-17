using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicUnsubscribeConfiguration : EntityTypeConfiguration<TicUnsubscribe>
    {
        public TicUnsubscribeConfiguration() : this("dbo") { }

        public TicUnsubscribeConfiguration(string schema)
        {
            ToTable("TicUnsubscribes", schema);
            HasKey(x => x.UsbID);

            Ignore(x => x.TypeUnsubscribe);

            MapToStoredProcedures(x =>
                x.Insert(i => 
                    i.HasName("TicUnsubscribe_I")
                )

                .Update(u =>
                    u.HasName("TicUnsubscribe_U")
                )
            );
        }
    }
}
