using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenNumerationConfiguration : EntityTypeConfiguration<GenNumeration>
    {
        public GenNumerationConfiguration() : this("dbo") { }
        public GenNumerationConfiguration(string schema)
        {
            ToTable("GenNumeration", schema);
            HasKey(x => x.NumID);
            Property(x => x.NumID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenNumeration_I")
                .Parameter(p => p.NumTable, "NumTable")
                .Parameter(p => p.NumCorrelative, "NumCorrelative")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenNumeration_U")
                .Parameter(p => p.NumID, "NumID")
                .Parameter(p => p.NumTable, "NumTable")
                .Parameter(p => p.NumCorrelative, "NumCorrelative")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
            );
        }
    }
}
