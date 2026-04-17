using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnAgreementMovemtsConfiguration : EntityTypeConfiguration<HmnAgreementMovemts>
    {
        public HmnAgreementMovemtsConfiguration() : this("dbo") { }
        public HmnAgreementMovemtsConfiguration(string schema)
        {
            ToTable("HmnAgreementMovemts", schema);
            HasKey(x => x.AmsID);
            Property(x => x.AmsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            // Relación muchos-a-uno entre HmnAgreementMovemts y HmnWorkert
            //HasRequired(am => am.HmnWorkert)
            //    .WithMany() // Sin propiedad de navegación inversa en HmnWorkert
            //    .HasForeignKey(am => am.WkrID); // Clave foránea en HmnAgreementMovemts

            HasRequired(b => b.HmnWorkert).WithMany().HasForeignKey(b => b.WkrID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnAgreementMovemts_I"))
             .Update(u =>
                u.HasName("dbo.HmnAgreementMovemts_U"))
            );
        }
    }
}





