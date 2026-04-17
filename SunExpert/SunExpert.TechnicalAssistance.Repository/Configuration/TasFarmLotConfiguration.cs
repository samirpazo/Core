using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{



    internal sealed class TasFarmLotConfiguration : EntityTypeConfiguration<TasFarmLot>
    {
        public TasFarmLotConfiguration() : this("dbo") { }

        public TasFarmLotConfiguration(string schema)
        {

            //Guardar Lote
            ToTable("TasFarmLot", schema);
            HasKey(x => x.FltID);
            Property(x => x.FltID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //H/*asRequired(b => b.TasCertificationsC).WithMany(a => a.TasFarmLot).HasForeignKey(b => b.FltID);*/
            Ignore(x => x.FltGeom);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("TasFarmLot_I")

            )
            .Update(u =>
                u.HasName("TasFarmLot_U")

            ));

        }
    }
}
