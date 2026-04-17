using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    internal sealed class MngFuelVoucherConfiguration : EntityTypeConfiguration<MngFuelVoucher>
    {
        public MngFuelVoucherConfiguration() : this("dbo") { }
        public MngFuelVoucherConfiguration(string schema)
        {
            ToTable("MngFuelVoucher", schema);
            HasKey(x => x.FlvID);
            Property(x => x.FlvID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.MngFuelVoucher_I")
                )
            .Update(u =>
                u.HasName("dbo.MngFuelVoucher_U")
                ));
        }
    }
}
