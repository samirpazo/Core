using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Entity;
using SunExpert.Management.Repository.Configuration;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext : ContextDbContext
    {
        #region Constructor
        static ManagementContext()
        {
            Database.SetInitializer<ManagementContext>(null);
        }
        internal ManagementContext() : base() { }
        internal ManagementContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Entity
        public virtual DbSet<MngInstruction> MngInstruction { get; set; }
        public virtual DbSet<MngInstructionSubject> MngInstructionSubject { get; set; }
        public virtual DbSet<MngInstructionInstructor> MngInstructionInstructor { get; set; }
        public virtual DbSet<MngInstructionAttendance> MngInstructionAttendance { get; set; }
        public virtual DbSet<MngAttendance> MngAttendance { get; set; }
        public virtual DbSet<MngOperation> MngDetraction { get; set; }
        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.Add(new MngInstructionConfiguration());
            modelBuilder.Configurations.Add(new MngInstructionSubjectConfiguration());
            modelBuilder.Configurations.Add(new MngInstructionInstructorConfiguration());
            modelBuilder.Configurations.Add(new MngInstructionAttendanceConfiguration());
            modelBuilder.Configurations.Add(new MngAttendanceConfiguration());
            modelBuilder.Configurations.Add(new MngVehicleConfiguration());
            modelBuilder.Configurations.Add(new MngFuelVoucherConfiguration());
            modelBuilder.Configurations.Add(new MngProgrammingVehicleConfiguration());
            modelBuilder.Configurations.Add(new MngDetractionConfiguration());
            modelBuilder.Configurations.Add(new MngMonitoringBusConfiguration());
            modelBuilder.Configurations.Add(new MngParkingPermitConfiguration());
            modelBuilder.Configurations.Add(new MngParkingPermitRegisterConfiguration());
            modelBuilder.Configurations.Add(new MngParkingPermitVehiclesConfiguration());
            modelBuilder.Configurations.Add(new MngAuthExitEquipConfiguration());
            modelBuilder.Configurations.Add(new MngRoomReservationConfiguration());
            modelBuilder.Conventions.Add(new FunctionsConvention<ManagementContext>("dbo"));

        }
        #endregion
    }
}
