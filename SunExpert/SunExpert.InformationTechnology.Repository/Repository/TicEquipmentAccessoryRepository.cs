using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        #region Paginacion
        public DataTableAdapter TicEquipmentAccessory_P(DataTableRequest dt)
        {
            return _DbContext.TicEquipmentAccessory_P(dt);
        }
        #endregion


        #region Historial
        public List<TicAccessoryAssignmentHistoryCE> TicEquipmentAccessory_H(TicEquipmentAccessoryFilter flt)
        {
            return _DbContext.TicEquipmentAccessory_H(flt);
        }
        #endregion

        public List<TicEquipmentAccessoryCE> TicEquipmentAccessory_L(TicEquipmentAccessoryFilter flt)
        {
            return _DbContext.TicEquipmentAccessory_L(flt);
        }
    }
}
