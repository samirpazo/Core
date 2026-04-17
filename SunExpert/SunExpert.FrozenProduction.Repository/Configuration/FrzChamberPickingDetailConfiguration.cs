using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzChamberPickingDetailConfiguration : EntityTypeConfiguration<FrzChamberPickingDetail>
    {
        public FrzChamberPickingDetailConfiguration() : this("dbo") { }

        public FrzChamberPickingDetailConfiguration(string shema)
        {
            ToTable("FrzChamberPickingDetail", shema);
            HasKey(x => x.ChdID);
            Property(x => x.ChdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.picking).WithMany(a => a.pickingDetails).HasForeignKey(b => b.ChpID);

            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("FrzChamberPickingDetail_I")
               ).Update(u => u.HasName("FrzChamberPickingDetail_U")));
        }
    }
}
