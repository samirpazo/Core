using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenPersonAddressConfiguration : EntityTypeConfiguration<GenPersonAddress>
    {
        public GenPersonAddressConfiguration() : this("dbo") { }
        public GenPersonAddressConfiguration(string schema)
        {
            ToTable("GenPersonAddresses", schema);
            HasKey(x => x.PadID);
            Property(x => x.PadID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(b => b.GenPerson).WithMany(a => a.Addresses).HasForeignKey<int>(b => b.PrsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenPersonAddresses_I")
                .Parameter(p => p.PrsID, "PrsID")
                .Parameter(p => p.PadCodeUbigeo, "PadCodeUbigeo")
                .Parameter(p => p.PadAddress, "PadAddress")
                .Parameter(p => p.PadAddressReference, "PadAddressReference")
                .Parameter(p => p.PadStreet, "PadStreet")
                   .Parameter(p => p.PadDepartment, "PadDepartment")
                 .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                  .Parameter(p => p.PadIsDefault, "PadIsDefault")
                     .Parameter(p => p.ZonID, "ZonID")
                )
            .Update(u =>
                u.HasName("dbo.GenPersonAddresses_U")
                .Parameter(p => p.PadID, "PadID")
                  .Parameter(p => p.PrsID, "PrsID")
                .Parameter(p => p.PadCodeUbigeo, "PadCodeUbigeo")
                .Parameter(p => p.PadAddress, "PadAddress")
                .Parameter(p => p.PadAddressReference, "PadAddressReference")
                .Parameter(p => p.PadStreet, "PadStreet")
                   .Parameter(p => p.PadDepartment, "PadDepartment")
                 .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                  .Parameter(p => p.PadIsDefault, "PadIsDefault")
                     .Parameter(p => p.ZonID, "ZonID")
                )
                );
        }
    }
}
