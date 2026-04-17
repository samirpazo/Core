using System.Collections.Generic;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicDashboardStatistics
    {
        public int TotalEquipment { get; set; }
        public int TotalAccessories { get; set; }

        public List<TicDashboardTableStatisticsCE> GroupTenencyEquipments { get; set; }
        public List<TicDashboardTableStatisticsCE> GroupCategoryEquipments { get; set; }
        public List<TicDashboardTableStatisticsCE> GroupStatusLicences { get; set; }
        public List<TicDashboardTableStatisticsCE> GroupStatusEquipments { get; set; }
        public List<TicDashboardTableStatisticsCE> GroupAssignsAreaEquipments { get; set; }
        public List<TicDashboardTableStatisticsCE> GroupMonthEquipments { get; set; }
    }
}
