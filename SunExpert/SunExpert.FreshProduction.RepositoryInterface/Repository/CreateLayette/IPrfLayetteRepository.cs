using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize.PrfLayette;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        #region Layette - Cargar Parihuelas de USA
        List<PrfLayettePalletCE> PrfLayettePallet_L(PrfLayetteFilterCE obj);
        #endregion

        #region Layette - Listar todas las canastillas
        List<PrfLayetteCE> PrfLayette_S();
        #endregion

        #region Layette - Listar Parihuela asignada a una Canastilla
        List<PrfLayetteDetailCE> PrfLayetteDetail_S(PrfLayetteFilter obj);
        #endregion

        #region Layette - Listar Canastillas formada, ya pasada por el proceso de hidro
        List<PrfLayetteFormedCE> PrfLayetteFormed_L(PrfLayetteFilter obj);
        #endregion

        #region Obtencion posiciones de canastillas
        List<PrfLayettePositionCE> PrfLayettePosition_L(PrfLayettePositionCE obj);
        #endregion


        #region crud posiciones canastillas
        DataTableAdapter PrfLayettePosition_P(DataTableRequest dt);
        #endregion


        #region Canastillas en Piso
        List<PrfLayetteDetailOnFloorCE> PrfLayetteDetailOnFloor_L(int lytID);
        List<PrfLayetteDetailOnFloorCE> PrfLayetteDetailTableOnFloor_L(PrfLayetteDetailTableOnFloorCE obj);

        List<PrfLayetteCoolingCE> PrfLayetteOnFloor_L();
        PrfLayetteCoolingCE PrfLayetteOnFloorPickUp(PrfLayetteDetailOnFloorCE obj);
        #endregion
    }
}
