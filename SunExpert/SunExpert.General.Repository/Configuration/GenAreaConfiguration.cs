using SunExpert.General.Domain.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.General.Repository
{
    internal sealed class GenAreaConfiguration : EntityTypeConfiguration<GenArea>
    {
        public GenAreaConfiguration() : this("dbo") { }
        public GenAreaConfiguration(string schema)
        {
            ToTable("GenArea", schema);
            HasKey(x => x.AreID);
            Property(x => x.AreID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenArea_I")
                .Parameter(p => p.AreName, "AreName")
                .Parameter(p => p.AreAbbreviation, "AreAbbreviation")
                .Parameter(p => p.AreAcronym, "AreAcronym")
                //.Parameter(p => p.TypeArea, "TypeArea")
                .Parameter(p => p.PstManagerID, "PstManagerID")
                .Parameter(p => p.PstBossID, "PstBossID")
                .Parameter(p => p.AreParentID, "AreParentID")
                .Parameter(p => p.AreStatus, "AreStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenArea_U")
                 .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.AreName, "AreName")
                .Parameter(p => p.AreAbbreviation, "AreAbbreviation")
                .Parameter(p => p.AreAcronym, "AreAcronym")
                //.Parameter(p => p.TypeArea, "TypeArea")
                .Parameter(p => p.PstManagerID, "PstManagerID")
                .Parameter(p => p.PstBossID, "PstBossID")
                .Parameter(p => p.AreParentID, "AreParentID")
                .Parameter(p => p.AreStatus, "AreStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")));
        }
    }
}
