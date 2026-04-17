using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository
{
    internal sealed class GenProfessionConfiguration : EntityTypeConfiguration<GenProfession>
    {
        public GenProfessionConfiguration() : this("dbo") { }
        public GenProfessionConfiguration(string schema)
        {
            ToTable("GenProfession", schema);
            HasKey(x => x.PrnID);
            Property(x => x.PrnID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.PrnStatus);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenProfession_I")
                .Parameter(p => p.PrnDescription, "PrnDescription")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.SecStatus, "SecStatus")
                )
            .Update(u =>
                u.HasName("dbo.GenProfesSion_U")
                .Parameter(p => p.PrnID, "PrnID")
                .Parameter(p => p.PrnDescription, "PrnDescription")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.SecStatus, "SecStatus")));
        }
    }
}
