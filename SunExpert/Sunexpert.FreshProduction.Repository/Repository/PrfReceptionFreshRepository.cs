using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region Reception Fresh

        #region ValidatedReceptionFresh
        public int PrfReceptionValidatedDocuments(int xFlag, string xNumberHarvestGuide)
        {
            return _DbContext.PrfReceptionValidatedDocuments(xFlag, xNumberHarvestGuide);
        }

        public int PrfReceptionValidatedHarvestedCots(int xFlag, string xHarvestNumberProgramming)
        {
            return _DbContext.PrfReceptionValidatedHarvestedCots(xFlag, xHarvestNumberProgramming);
        }
        #endregion

        #region Paginated
        public DataTableAdapter PrfReceptionFresh_P(DataTableRequest dt)
        {
            return _DbContext.PrfReceptionFresh_P(dt);
        }
        #endregion

        #endregion

        #region Reception Fresh - Gang
        public List<PrfReceptionFreshGangCE> PrfReceptionFreshGang_S(PrfReceptionFreshGangCE obj)
        {
            return _DbContext.PrfReceptionFreshGang_S(obj);
        }

        #endregion

        #region Reception Fresh - Transport
        public List<PrfReceptionFreshTransportCE> PrfReceptionFreshTransport_S(PrfReceptionFreshTransportCE obj)
        {
            return _DbContext.PrfReceptionFreshTransport_S(obj);
        }
        #endregion

        #region Reception Fresh - Driver
        public List<PrfReceptionFreshDriverCE> PrfReceptionFreshDriver_S(PrfReceptionFreshDriverCE obj)
        {
            return _DbContext.PrfReceptionFreshDriver_S(obj);
        }
        #endregion

        #region Reporte de Pesado
        public List<PrfReceptionFreshHeavyCE> PrfReceptionFreshHeavy_R(PrfReceptionFreshFilter obj)
        {
            return _DbContext.PrfReceptionFreshHeavy_R(obj);
        }
        #endregion

        #region Reception Fresh - Save Derive Frozen
        public PrfReceptionFreshDeriveFrozen PrfReceptionFresh_DeriveFrozen(PrfReceptionFreshDeriveFrozen obj)
        {
            return _DbContext.PrfReceptionFresh_DeriveFrozen(obj);
        }
        #endregion

        #region Reception Fresh - Otener guias que se han modificado
        public List<PrfReceptionFreshAnalysisGuideCE> TasReceptionFreshAnalysisGuide_L(PrfReceptionFreshFilter obj)
        {
            return _DbContext.TasReceptionFreshAnalysisGuide_L(obj);
        }

        #endregion

        #region Habilitar o deshabilitar  RcfID
        public List<PrfReceptionFreshCE> HabilitarLoteReceptionFresh(PrfReceptionFreshFilter obj)
        {
            return _DbContext.HabilitarLoteReceptionFresh(obj);
        }

        #endregion

        #region Reception Fresh - List Cantidad de Kilos 
        public List<PrfReceptionFreshKGCE> PrfReceptionFreshKG_L(PrfReceptionFreshFilter obj)
        {
            return _DbContext.PrfReceptionFreshKG_L(obj);
        }
        #endregion

        #region Reception Fresh - Transfer
        public PrfReceptionFreshTransferCE TasReceptionFresh_Transfer(PrfReceptionFreshTransferCE obj)
        {
            return _DbContext.TasReceptionFresh_Transfer(obj);
        }
        #endregion


        /***************** CONGELADO **********************/
        #region Reception - List Cantidad de Kilos 
        public List<PrfReceptionFreshKGCE> FrzReceptionKG_L(PrfReceptionFreshFilter obj)
        {
            return _DbContext.FrzReceptionKG_L(obj);
        }
        #endregion

        public PrfReceptionFreshCE PrfReceptionFresh_syncLot(PrfReceptionFreshCE obj)
        {
            return _DbContext.PrfReceptionFresh_syncLot(obj);
        }

        public void GenerateCorrelative_S(PrfReceptionFreshCorrelative obj)
        {
            _DbContext.GenerateCorrelative_S(obj);
        }

        public DataTable PrfReportPagination(PrfReceptionFreshCE obj)
        {
            return _DbContext.PrfReportPagination(obj);
        }

        #region Recepcion Frescos Leyner
        public List<PrfReceptionFreshCE> PrfReceptionFresh_L(PrfReceptionFreshFilter flt)
        {
            return _DbContext.PrfReceptionFresh_L(flt);
        }
        #endregion
    }
}
