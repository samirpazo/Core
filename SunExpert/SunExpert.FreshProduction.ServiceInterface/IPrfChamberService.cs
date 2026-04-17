using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        PrfChamber PrfChamber_S(PrfChamber obj);

        DataTableAdapter PrfChamber_P(DataTableRequest dt);


        List<PrfChamberCE> PrfChamber_L(PrfChamberCE filter);


        #region Camaras Posiciones Pallet
        PrfChamberPosition PrfChamberPosition_S(PrfChamberPosition obj);

        DataTableAdapter PrfChamberPosition_P(DataTableRequest dt);
        #endregion

        #region Obtencion posiciones
        List<PrfChamberPositionCE> PrfChamberPosition_L(PrfChamberPositionCE obj);
        #endregion

    }
}
