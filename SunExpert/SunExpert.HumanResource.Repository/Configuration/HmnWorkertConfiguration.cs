using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnWorkertConfiguration : EntityTypeConfiguration<HmnWorkert>
    {
        public HmnWorkertConfiguration() : this("dbo") { }
        public HmnWorkertConfiguration(string schema)
        {
            ToTable("HmnWorkert", schema);
            HasKey(x => x.WkrID);
            Property(x => x.WkrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasMany(q => q.Agreement).WithRequired(x => x.HmnWorkert).HasForeignKey(x => x.WkrID);
            // HasMany(q => q.Agreement)   .WithMany(p => p.AgreementMovemts).Map   .HasForeignKey(x => x.WkrID);
            HasMany(q => q.Health).WithRequired(x => x.HmnWorkert).HasForeignKey(x => x.WkrID);
            HasMany(q => q.Pension).WithRequired(x => x.HmnWorkert).HasForeignKey(x => x.WkrID);
            HasMany(q => q.BankAccount).WithRequired(x => x.HmnWorkert).HasForeignKey(x => x.WkrID);
            //HasOptional(q => q.Health).WithRequired(x => x.HmnWorkert).WillCascadeOnDelete(false);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnWorkert_I"))
             .Update(u =>
                u.HasName("dbo.HmnWorkert_U"))
            );

        }
    }
}



