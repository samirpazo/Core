using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize.PrfLayette;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        #region Layette - Cargar Parihuelas de USA
        public List<PrfLayettePalletCE> PrfLayettePallet_L(PrfLayetteFilterCE obj)
        {
            return _DbContext.PrfLayettePallet_L(obj);
        }

        #endregion

        #region Layette - Listar todas las canastillas
        public List<PrfLayetteCE> PrfLayette_S()
        {
            return _DbContext.PrfLayette_S();
        }

        #endregion

        #region Layette - Listar Parihuela asignada a una Canastilla
        public List<PrfLayetteDetailCE> PrfLayetteDetail_S(PrfLayetteFilter obj)
        {
            return _DbContext.PrfLayetteDetail_S(obj);
        }

        #endregion

        #region Layette - Listar Canastillas formada, ya pasada por el proceso de hidro
        public List<PrfLayetteFormedCE> PrfLayetteFormed_L(PrfLayetteFilter obj)
        {
            return _DbContext.PrfLayetteFormed_L(obj);
        }

        #endregion

        #region Obtencion posiciones de canastillas
        public List<PrfLayettePositionCE> PrfLayettePosition_L(PrfLayettePositionCE obj)
        {
            return _DbContext.PrfLayettePosition_L(obj);
        }

        #endregion

        public DataTableAdapter PrfLayettePosition_P(DataTableRequest dt)
        {
            return _DbContext.PrfLayettePosition_P(dt);
        }

        #region Canastillas en Piso
        public List<PrfLayetteDetailOnFloorCE> PrfLayetteDetailOnFloor_L(int lytID)
        {
            return _DbContext.PrfLayetteDetailOnFloor_L(lytID);
        }
        public List<PrfLayetteDetailOnFloorCE> PrfLayetteDetailTableOnFloor_L(PrfLayetteDetailTableOnFloorCE obj)
        {
            return _DbContext.PrfLayetteDetailTableOnFloor_L(obj);
        }
        public List<PrfLayetteCoolingCE> PrfLayetteOnFloor_L()
        {
            return _DbContext.PrfLayetteOnFloor_L();
        }

        public PrfLayetteCoolingCE PrfLayetteOnFloorPickUp(PrfLayetteDetailOnFloorCE obj)
        {
            return _DbContext.PrfLayetteOnFloorPickUp(obj);
        }
        #endregion
    }
}
