using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenPositionConfiguration : EntityTypeConfiguration<GenPosition>
    {
        public GenPositionConfiguration() : this("dbo") { }
        public GenPositionConfiguration(string schema)
        {
            ToTable("GenPosition", schema);
            HasKey(x => x.PstID);
            Property(x => x.PstID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenPosition_I")
                .Parameter(p => p.PstName, "PstName")
                .Parameter(p => p.PstMedical, "PstMedical")
                .Parameter(p => p.LbrID, "LbrID")
                .Parameter(p => p.PstAbbreviation, "PstAbbreviation")
                .Parameter(p => p.TypePosition, "TypePosition")
                .Parameter(p => p.PstCodeSunat, "PstCodeSunat")
                .Parameter(p => p.PstScireID, "PstScireID")
                .Parameter(p => p.PstObjective, "PstObjective")
                .Parameter(p => p.PstIsBascCritic, "PstIsBascCritic")
                .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.PstDeparment, "PstDeparment")
                .Parameter(p => p.PstIsPermanent, "PstIsPermanent")
                .Parameter(p => p.PstStatus, "PstStatus")
                .Parameter(p => p.HlvID, "HlvID")
                .Parameter(p => p.OgrID, "OgrID")
                .Parameter(p => p.PstStatus, "PstStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
             .Update(u =>
                u.HasName("dbo.GenPosition_U")
                .Parameter(p => p.PstID, "PstID")
                    .Parameter(p => p.LbrID, "LbrID")
                    .Parameter(p => p.PstName, "PstName")
                    .Parameter(p => p.PstMedical, "PstMedical")

                .Parameter(p => p.PstAbbreviation, "PstAbbreviation")

                .Parameter(p => p.TypePosition, "TypePosition")
                .Parameter(p => p.PstCodeSunat, "PstCodeSunat")
                .Parameter(p => p.PstScireID, "PstScireID")

                .Parameter(p => p.PstObjective, "PstObjective")
                .Parameter(p => p.PstIsBascCritic, "PstIsBascCritic")
                .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.HlvID, "HlvID")
                .Parameter(p => p.OgrID, "OgrID")
                .Parameter(p => p.PstDeparment, "PstDeparment")
                .Parameter(p => p.PstIsPermanent, "PstIsPermanent")
                .Parameter(p => p.PstStatus, "PstStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.PstParentID, "PstParentID")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}