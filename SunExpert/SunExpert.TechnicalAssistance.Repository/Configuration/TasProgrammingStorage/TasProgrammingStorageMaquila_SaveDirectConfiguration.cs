using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasProgrammingStorageMaquila_SaveDirectConfiguration : EntityTypeConfiguration<TasProgrammingStorageMaquila_SaveDirect>
    {

        public TasProgrammingStorageMaquila_SaveDirectConfiguration() : this("dbo") { }

        public TasProgrammingStorageMaquila_SaveDirectConfiguration(string schema)
        {
            ToTable("PrfReceptionFresh", schema);
            HasKey(x => x.RcfID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasProgrammingStorageMaquila_SaveDirect_I")
               ).Update(u =>
                   u.HasName("dbo.TasProgrammingStorageMaquila_SaveDirect_U")
               ));

        }
    }
}
