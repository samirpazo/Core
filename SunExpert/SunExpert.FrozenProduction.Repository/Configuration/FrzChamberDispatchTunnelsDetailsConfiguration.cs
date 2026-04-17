using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzChamberDispatchTunnelsDetailsConfiguration : EntityTypeConfiguration<FrzChamberDispatchTunnelsDetails>
    {
        public FrzChamberDispatchTunnelsDetailsConfiguration() : this("dbo") { }

        public FrzChamberDispatchTunnelsDetailsConfiguration(string shema)
        {
            ToTable("FrzChamberDispatchTunnelsDetails", shema);
            HasKey(x => x.CddID);
            Property(x => x.CddID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.chamber).WithMany(a => a.tunnelsDetails).HasForeignKey(b => b.CdtID);

            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("FrzChamberDispatchTunnelsDetails_I")
               ).Update(u => u.HasName("FrzChamberDispatchTunnelsDetails_U")));
        }
    }
}
