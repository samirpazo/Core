using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        DataTableAdapter PrfChamber_P(DataTableRequest dt);

        List<PrfChamberCE> PrfChamber_L(PrfChamberCE filter);

        #region Camaras Posiciones Pallet
        DataTableAdapter PrfChamberPosition_P(DataTableRequest dt);
        #endregion

        #region Obtencion posiciones
        List<PrfChamberPositionCE> PrfChamberPosition_L(PrfChamberPositionCE obj);
        #endregion

    }
}
