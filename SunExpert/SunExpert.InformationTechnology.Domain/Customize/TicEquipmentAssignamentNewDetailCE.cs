using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentAssignamentNewDetailCE
    {
        public int EadID { get; set; }
        public int? EanID { get; set; }
        public int? CgeID { get; set; }
        public byte? EadStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        //

        public int CgeBrand { get; set; }
        public byte? CgeTypeAssigns { get; set; }
        public int CgeModel { get; set; }
        public byte? CgeTypeEquipment { get; set; }
        public DateTime? CgeDate { get; set; }
        public string CgeSerie { get; set; }
        public string CgeHostname { get; set; } // Leyner
        public string CgeAnydesk { get; set; } // Leyner
        public string CgeModelName { get; set; }
        public string CgeTypeEquipmentName { get; set; }
        public string DedHelper2 { get; set; }
        public string CgeTypeAssignsName { get; set; }
        public string CgeBrandName { get; set; }
        public virtual TicEquipmentAssignamentNewCE TicEquipmentAssignamentNewCE { get; set; }
        public List<TicEquipmentCharacteristicCE> ItemsCharacteristics { get; set; }
        public List<TicEquipmentAccessoryCE> ItemsAccessory { get; set; }
    }
}
