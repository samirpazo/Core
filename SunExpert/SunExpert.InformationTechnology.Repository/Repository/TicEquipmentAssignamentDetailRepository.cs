using System.Collections.Generic;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        #region Listar y buscar detalles
        public List<TicEquipmentAssignamentDetailCE> TicEquipmentAssignamentDetail_L(TicEquipmentAssignamentDetailFilter fil)
        {
            return _DbContext.TicEquipmentAssignamentDetail_L(fil);
        }
        #endregion

    }
}
