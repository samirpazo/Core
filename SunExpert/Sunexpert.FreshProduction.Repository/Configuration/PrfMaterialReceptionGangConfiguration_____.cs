using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfMaterialReceptionGangConfiguration : EntityTypeConfiguration<PrfMaterialReceptionGang>
    {
        public PrfMaterialReceptionGangConfiguration() : this("dbo") { }

        public PrfMaterialReceptionGangConfiguration(string schema)
        {
            ToTable("prfMaterialReceptionGang", schema);
            HasKey(x => x.MrgID);
            Property(x => x.MrgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.PrfMaterialReception).WithMany(a => a.DataReceptionGang).HasForeignKey(b => b.MarID);

            //Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.prfMaterialReceptionGang_I")

                        //.Parameter(p => p.MrgID, "MrgID")
                        .Parameter(p => p.MarID, "MarID")
                        .Parameter(p => p.MrgDate, "MrgDate")
                        .Parameter(p => p.Secstatus, "Secstatus")
                        .Parameter(p => p.GngID, "GngID")
                        .Parameter(p => p.HvsID, "HvsID")
                        .Parameter(p => p.RcsID, "RcsID")
                        .Parameter(p => p.FrmID, "FrmID")
                        .Parameter(p => p.SpvID, "SpvID")
                        .Parameter(p => p.MrgQuantityHarvester, "MrgQuantityHarvester")
                        .Parameter(p => p.MrgQuantityEstimate, "MrgQuantityEstimate")
                        .Parameter(p => p.MrgQuantityReal, "MrgQuantityReal")

                    )

                .Update(u =>
                    u.HasName("dbo.PrfMaterialReceptionGang_U")
                        .Parameter(p => p.MrgID, "MrgID")
                        .Parameter(p => p.MarID, "MarID")
                        .Parameter(p => p.MrgDate, "MrgDate")
                        .Parameter(p => p.Secstatus, "Secstatus")
                        .Parameter(p => p.GngID, "GngID")
                        .Parameter(p => p.HvsID, "HvsID")
                        .Parameter(p => p.RcsID, "RcsID")
                        .Parameter(p => p.FrmID, "FrmID")
                        .Parameter(p => p.SpvID, "SpvID")
                        .Parameter(p => p.MrgQuantityHarvester, "MrgQuantityHarvester")
                        .Parameter(p => p.MrgQuantityEstimate, "MrgQuantityEstimate")
                        .Parameter(p => p.MrgQuantityReal, "MrgQuantityReal")
                )

            );
        }
    }
}
