using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnBankAccountConfiguration : EntityTypeConfiguration<HmnBankAccount>
    {
        public HmnBankAccountConfiguration() : this("dbo") { }
        public HmnBankAccountConfiguration(string schema)
        {
            ToTable("HmnBankAccount", schema);
            HasKey(x => x.BatID);
            Property(x => x.BatID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //HasRequired(b => b.HmnWorkert).WithMany().HasForeignKey(b => b.WkrID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnBankAccount_I"))
             .Update(u =>
                u.HasName("dbo.HmnBankAccount_U"))
            );
        }
    }
}


