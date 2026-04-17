using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain.Entity;

namespace SunExpert.Management.Repository.Configuration
{

    internal sealed class MngDetractionConfiguration : EntityTypeConfiguration<MngOperation>
    {
        public MngDetractionConfiguration() : this("dbo") { }
        public MngDetractionConfiguration(string schema)
        {
            ToTable("MngOperation", schema);
            HasKey(x => x.OptID);
            Property(x => x.OptID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.IsOperation);
            //HasRequired(b => b.SuperviceForemen).WithMany(a => a.DetailSuperviceForeman).HasForeignKey(b => b.AsfID);

            MapToStoredProcedures(x =>
            x.Insert(i => i.HasName("MngOperation_I")
            .Parameter(p => p.OptFile, "OptFile")
            .Parameter(p => p.DocNum, "DocNum")
            .Parameter(p => p.OptParameter, "OptParameter")
            .Parameter(p => p.OptMessage, "OptMessage")
            .Parameter(p => p.TypeOperation, "TypeOperation")
            .Parameter(p => p.UsrCreateID, "UsrCreateID")
            )
            );
        }
    }
}
