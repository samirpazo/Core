using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnWorkerAllowanceConfiguration : EntityTypeConfiguration<HmnWorkerAllowance>
    {
        public HmnWorkerAllowanceConfiguration() : this("dbo") { }
        public HmnWorkerAllowanceConfiguration(string schema)
        {
            ToTable("HmnWorkerAllowance", schema);
            HasKey(x => x.WacID);
            Property(x => x.WacID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);



            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnWorkerAllowance_I")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.CtrID, "CtrID")
                .Parameter(p => p.WacBullotNumber, "WacBullotNumber")
                .Parameter(p => p.TypeWorkerAllowance, "TypeWorkerAllowance")
                .Parameter(p => p.WacBeginDate, "WacBeginDate")
                .Parameter(p => p.WacEndDate, "WacEndDate")
                .Parameter(p => p.WacTotalDays, "WacTotalDays")
                .Parameter(p => p.WacTotalHours, "WacTotalHours")
                .Parameter(p => p.TypeGroup, "TypeGroup")
                .Parameter(p => p.TypeIncident, "TypeIncident")
                .Parameter(p => p.WacOtherExpense, "WacOtherExpense")
                .Parameter(p => p.WacFileNumber, "WacFileNumber")
                .Parameter(p => p.WacObservation, "WacObservation")
                .Parameter(p => p.WacStatus, "WacStatus")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.WacStartTime, "WacStartTime")
                .Parameter(p => p.WacFinalTime, "WacFinalTime")
                .Parameter(p => p.TypeDeduct, "TypeDeduct")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.WacPersonResponsability, "WacPersonResponsability"))
            .Update(u =>
                u.HasName("dbo.HmnWorkerAllowance_U")
                .Parameter(p => p.WacID, "WacID")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.CtrID, "CtrID")
                .Parameter(p => p.WacBullotNumber, "WacBullotNumber")
                .Parameter(p => p.TypeWorkerAllowance, "TypeWorkerAllowance")
                .Parameter(p => p.WacBeginDate, "WacBeginDate")
                .Parameter(p => p.WacEndDate, "WacEndDate")
                .Parameter(p => p.WacTotalDays, "WacTotalDays")
                .Parameter(p => p.WacTotalHours, "WacTotalHours")
                .Parameter(p => p.TypeGroup, "TypeGroup")
                .Parameter(p => p.TypeIncident, "TypeIncident")
                .Parameter(p => p.WacOtherExpense, "WacOtherExpense")
                .Parameter(p => p.WacFileNumber, "WacFileNumber")
                .Parameter(p => p.WacObservation, "WacObservation")
                .Parameter(p => p.WacStatus, "WacStatus")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.WacStartTime, "WacStartTime")
                .Parameter(p => p.WacFinalTime, "WacFinalTime")
                .Parameter(p => p.TypeDeduct, "TypeDeduct")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.WacPersonResponsability, "WacPersonResponsability")));
        }

    }
}
