using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository.Configuration
{
    internal class ExtProvisionalNotesConfiguration : EntityTypeConfiguration<ExtProvisionalNotes>
    {
        public ExtProvisionalNotesConfiguration() : this("dbo") { }

        public ExtProvisionalNotesConfiguration(string schema)
        {

            ToTable("ExtProvisionalNotes", schema);
            HasKey(x => x.Code);
            Property(x => x.Code).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Computed);

            //Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(
                    i => i.HasName("ExtProvisionalNotes_I")
                    )
                    .Update(u => u.HasName("ExtProvisionalNotes_U"))
            );

        }
    }
}
