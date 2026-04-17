using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        #region Paginacion
        public DataTableAdapter TicEquipmentAssignamentNew_P(DataTableRequest dt)
        {
            return _DbContext.TicEquipmentAssignamentNew_P(dt);
        }
        #endregion

        #region Listar y buscar
        public TicEquipmentAssignamentNewCE TicEquipmentAssignamentNew_L(int EanID, int Devolution)
        {
            return _DbContext.TicEquipmentAssignamentNew_L(EanID, Devolution);
        }

        public List<TicEquipmentDetailDevolutionCE> TicEquipmentAssignamentNew_LD(int EanID)
        {
            return _DbContext.TicEquipmentAssignamentNew_LD(EanID);
        }
        #endregion


        #region Excel
        public DataTable TicEquipmentAssignamentNew_Excel(DataTableRequest obj)
        {
            return _DbContext.TicEquipmentAssignamentNew_Excel(obj);
        }
        #endregion

        public List<TicEquipmentAssignamentNewCE> TicAssignamentWithUsersExpired_L(TicEquipmentAssignamentNewFilter flt)
        {
            return _DbContext.TicAssignamentWithUsersExpired_L(flt);
        }
    }
}
