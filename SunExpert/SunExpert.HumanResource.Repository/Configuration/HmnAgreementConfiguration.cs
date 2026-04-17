using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnAgreementConfiguration : EntityTypeConfiguration<HmnAgreement>
    {
        public HmnAgreementConfiguration() : this("dbo") { }
        public HmnAgreementConfiguration(string schema)
        {
            ToTable("HmnAgreement", schema);
            HasKey(x => x.AgtID);
            Property(x => x.AgtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasMany(q => q.AgreementMovemts).WithRequired(x => x.HmnAgreement).HasForeignKey(x => x.AgtID);
            //Property(x => x.AgtSalary).HasColumnName("_agtSalary");

            // Definir una shadow property para _agtSalary
            //Property<string>("_agtSalary")
            //    .HasColumnName("AgtSalary")
            //    .IsOptional(); // Ajusta según sea necesario
            //HasRequired(b => b.HmnWorkert).WithMany().HasForeignKey<int>(b => b.WkrID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnAgreement_I"))            
             .Update(u =>
                u.HasName("dbo.HmnAgreement_U"))
            );
        }
    }
}






