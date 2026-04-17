using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenPositionFunctionConfiguration : EntityTypeConfiguration<GenPositionFunction>
    {
        public GenPositionFunctionConfiguration() : this("dbo") { }
        public GenPositionFunctionConfiguration(string schema)
        {
            ToTable("GenPositionFunction", schema);
            HasKey(x => x.PfnID);
            Property(x => x.PfnID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenPositionFunction_I")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.PfnDescription, "PfnDescription")
                .Parameter(p => p.PfnIsPrimary, "PfnIsPrimary")
                .Parameter(p => p.SecStatus, "SecStatus")
                  .Parameter(p => p.PfnStatus, "PfnStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenPositionFunction_U")
                .Parameter(p => p.PfnID, "PfnID")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.PfnDescription, "PfnDescription")
                .Parameter(p => p.PfnIsPrimary, "PfnIsPrimary")
                .Parameter(p => p.SecStatus, "SecStatus")
                      .Parameter(p => p.PfnStatus, "PfnStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
