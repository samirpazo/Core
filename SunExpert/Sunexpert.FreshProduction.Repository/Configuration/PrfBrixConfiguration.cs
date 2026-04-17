using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfBrixConfiguration : EntityTypeConfiguration<PrfBrix>
    {
        public PrfBrixConfiguration() : this("dbo") { }

        public PrfBrixConfiguration(string schema)
        {
            ToTable("PrfBrix", schema);
            HasKey(x => x.BrxID);
            Property(x => x.BrxID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfBrix_I")

                        //.Parameter(p => p.BrxID, "BrxID")
                        .Parameter(p => p.RcfID, "RcfID")
                        .Parameter(p => p.BrxBrixMin, "BrxBrixMin")
                        .Parameter(p => p.BrxBrixMax, "BrxBrixMax")
                        .Parameter(p => p.BrxNumberJabas, "BrxNumberJabas")
                        .Parameter(p => p.SecStatus, "SecStatus")
                        //.Parameter(p => p.SecCreate, "SecCreate")
                        //.Parameter(p => p.SecUpdate, "SecUpdate")
                        .Parameter(p => p.UsrCreateID, "UsrCreateID")
                        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")

                    )

                .Update(u =>
                    u.HasName("dbo.PrfBrix_U")
                        .Parameter(p => p.BrxID, "BrxID")
                        .Parameter(p => p.RcfID, "RcfID")
                        .Parameter(p => p.BrxBrixMin, "BrxBrixMin")
                        .Parameter(p => p.BrxBrixMax, "BrxBrixMax")
                        .Parameter(p => p.BrxNumberJabas, "BrxNumberJabas")
                        .Parameter(p => p.SecStatus, "SecStatus")
                        //.Parameter(p => p.SecCreate, "SecCreate")
                        //.Parameter(p => p.SecUpdate, "SecUpdate")
                        .Parameter(p => p.UsrCreateID, "UsrCreateID")
                        .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );
        }
    }
}
