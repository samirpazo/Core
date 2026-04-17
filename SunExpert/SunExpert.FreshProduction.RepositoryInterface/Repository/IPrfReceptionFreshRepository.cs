using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Data;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        #region Reception Fresh

        #region ValidatedReceptionFresh
        int PrfReceptionValidatedDocuments(int xFlag, string xNumberHarvestGuide);
        int PrfReceptionValidatedHarvestedCots(int xFlag, string xHarvestNumberProgramming);
        #endregion

        #region PrfReception Fresh - Paginated
        DataTableAdapter PrfReceptionFresh_P(DataTableRequest dt);
        #endregion

        #endregion

        #region Reception Fresh - Gang
        List<PrfReceptionFreshGangCE> PrfReceptionFreshGang_S(PrfReceptionFreshGangCE obj);

        #endregion

        #region Reception Fresh Transport
        List<PrfReceptionFreshTransportCE> PrfReceptionFreshTransport_S(PrfReceptionFreshTransportCE obj);
        #endregion

        #region Reception Fresh - Driver
        List<PrfReceptionFreshDriverCE> PrfReceptionFreshDriver_S(PrfReceptionFreshDriverCE obj);
        #endregion

        #region Reporte de Pesado
        List<PrfReceptionFreshHeavyCE> PrfReceptionFreshHeavy_R(PrfReceptionFreshFilter obj);
        #endregion

        #region Reception Fresh - Derive Frozen
        PrfReceptionFreshDeriveFrozen PrfReceptionFresh_DeriveFrozen(PrfReceptionFreshDeriveFrozen obj);
        #endregion

        #region Reception Fresh - List Cantidad de Kilos 
        List<PrfReceptionFreshKGCE> PrfReceptionFreshKG_L(PrfReceptionFreshFilter obj);
        #endregion

        #region Reception Fresh - Otener guias que se han modificado
        List<PrfReceptionFreshAnalysisGuideCE> TasReceptionFreshAnalysisGuide_L(PrfReceptionFreshFilter obj);
        #endregion

        #region Habilitar o deshabilitar  RcfID
        List<PrfReceptionFreshCE> HabilitarLoteReceptionFresh(PrfReceptionFreshFilter obj);
        #endregion

        #region Reception Fresh - Transfer
        PrfReceptionFreshTransferCE TasReceptionFresh_Transfer(PrfReceptionFreshTransferCE obj);
        #endregion

        /***********************************CONGELADO***************************************************/
        #region Reception Fresh - List Cantidad de Kilos 
        List<PrfReceptionFreshKGCE> FrzReceptionKG_L(PrfReceptionFreshFilter obj);
        #endregion

        PrfReceptionFreshCE PrfReceptionFresh_syncLot(PrfReceptionFreshCE obj);
        void GenerateCorrelative_S(PrfReceptionFreshCorrelative obj);

        DataTable PrfReportPagination(PrfReceptionFreshCE obj);

        #region Recepcion Frescos Leyner
        List<PrfReceptionFreshCE> PrfReceptionFresh_L(PrfReceptionFreshFilter flt);
        #endregion
    }
}
