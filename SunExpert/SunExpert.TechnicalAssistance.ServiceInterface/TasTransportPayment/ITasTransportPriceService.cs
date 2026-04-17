using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region Transport KM


        #region Transport KmZon - Paginated
        DataTableAdapter TasTransportZonKm_P(DataTableRequest dt);
        #endregion

        #region Transport KmZon - Grabar
        TasTransportZonKm TasTransportZonKm_Save(TasTransportZonKm obj);
        #endregion

        #endregion

        #region Transport Price

        #region Transport Price - Cargar Zonas
        List<TasTransportPriceZonCE> TasTransportPriceZon_S();

        #endregion

        #region Transport Price - Cargar Vehicle
        List<TasTransportPriceVehicleCE> TasTransportPriceVehicle_S();

        #endregion

        #region Transport Price - Cargar Parameters
        List<TasTransportPriceParametersCE> TasTransportPriceParameters_S(TasTransportPriceFilter obj);

        #endregion

        #region Transport Price - Obtener Capacidad de vehiclo
        int TranportPriceGetCapacity(int? cVehiID);
        #endregion

        #region Transport Price - Validar
        int TasTransportPriceValidated(string cZonID, int cCultiveID);

        #endregion

        #region Transport Price - Paginated
        DataTableAdapter TasTransportPrice_P(DataTableRequest dt);
        #endregion

        #region Transport Price - Grabar
        TasTransportPrice TasTransportPrice_Save(TasTransportPrice obj);
        #endregion

        #endregion

        #region Transport Payment

        #region Transport Payment - Paginated
        DataTableAdapter TasTransportPayment_P(DataTableRequest dt);
        #endregion

        #region Transport Payment - Cargar Area
        List<TasTransportAreCE> TasTransportPaymentAre_S();

        #endregion

        #region TransportPayment - Obtener Precio y Precio Adicional

        List<TasTransportPaymentGetPriceCE> TasTransportPaymentGetPrice(string cZonID, string cCultiveID, int cCapacity);
        #endregion

        #region Transport Payment - Obtener Linea de Negocio
        TasTransportPaymentBusinessLineCE TasTransportBusinessLine_S(int cCosteID);
        #endregion

        #region Transport Payment - Grabar
        TasTransportPayment TasTransportPayment_Save(TasTransportPayment obj);
        #endregion

        #region Transport Payment - Grabar Adicionales
        TasTransportPaymentAditional TasTransportPaymentAdtional_Save(TasTransportPaymentAditional obj);
        #endregion

        #region Transport Payment - Update
        void TasTransportPayment_Up(TasTransportPaymentUp obj);
        #endregion

        #endregion

        #region Transport Payment Calculate

        #region Transport Payment - Paginated
        DataTableAdapter TasTransportPaymentCalculate_P(DataTableRequest dt);
        #endregion


        //Get Record
        List<TasTransportPaymentCalculateDetailCE> TasTransportPaymentCalculate_S(int PymID);

        #endregion

        #region Transport Parameters
        #region Transport Parameters - Paginated
        DataTableAdapter TasTransportParameters_P(DataTableRequest dt);
        #endregion

        #region Transport Parameters - Grabar
        TasTransportParameters TasTransportParameters_Save(TasTransportParameters obj);
        #endregion
        #endregion




    }
}
