using System.Collections.Generic;
using System.Linq;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region Transport ZonKm



        #region Transport ZonKm - Paginated

        public DataTableAdapter TasTransportZonKm_P(DataTableRequest dt)
        {
            return _DbContext.TasTransportZonKm_P(dt);
        }

        #endregion

        #endregion

        #region Transport Price

        #region Transport Price - Cargar Zonas
        public List<TasTransportPriceZonCE> TasTransportPriceZon_S()
        {
            return _DbContext.TasTransportPriceZon_S();
        }
        #endregion

        #region Transport Price - Cargar Vehicles
        public List<TasTransportPriceVehicleCE> TasTransportPriceVehicle_S()
        {
            return _DbContext.TasTransportPriceVehicle_S();
        }
        #endregion

        #region Transport Price - Cargar Parameters
        public List<TasTransportPriceParametersCE> TasTransportPriceParameters_S(TasTransportPriceFilter obj)
        {
            return _DbContext.TasTransportPriceParameters_S(obj);
        }
        #endregion

        #region Transport Price - Validar
        public int TasTransportPriceValidated(string cZonID, int cCultiveID)
        {

            return _DbContext.Database.SqlQuery<int>("SELECT 1 FROM TasTransportPrice WHERE cZonID = '" + cZonID + "' AND cCultiveID = '" + cCultiveID + "'").FirstOrDefault();
        }

        #endregion

        #region Transport Price - Paginated

        public DataTableAdapter TasTransportPrice_P(DataTableRequest dt)
        {
            return _DbContext.TasTransportPrice_P(dt);
        }

        #endregion

        #endregion

        #region Transport Payment

        #region Transport Payment - Paginated

        public DataTableAdapter TasTransportPayment_P(DataTableRequest dt)
        {
            return _DbContext.TasTransportPayment_P(dt);
        }

        #endregion

        #region Transport Payment - Cargar Area
        public List<TasTransportAreCE> TasTransportPaymentAre_S()
        {
            return _DbContext.TasTransportPaymentAre_S();
        }
        #endregion

        #region TransportPayment - Obtener Precio y Precio Adicional

        public List<TasTransportPaymentGetPriceCE> TasTransportPaymentGetPrice(string cZonID, string cCultiveID, int cCapacity)
        {
            return _DbContext.TasTransportPaymentGetPrice(cZonID, cCultiveID, cCapacity);
        }
        #endregion

        #region Transport Payment - Obtener Linea de Negocio

        public TasTransportPaymentBusinessLineCE TasTransportBusinessLine_S(int cCosteID)
        {
            return _DbContext.TasTransportBusinessLine_S(cCosteID);
        }
        #endregion

        #region Transport Payment - Update

        public void TasTransportPayment_Up(TasTransportPaymentUp obj)
        {
            _DbContext.TasTransportPayment_Up(obj);
        }
        #endregion

        #endregion

        #region Transport Payment Calculate

        #region Transport Payment Calculate - Paginated

        public DataTableAdapter TasTransportPaymentCalculate_P(DataTableRequest dt)
        {
            return _DbContext.TasTransportPaymentCalculate_P(dt);
        }
        #endregion

        #region Payment Calculate - Obtener Registro
        public List<TasTransportPaymentCalculateDetailCE> TasTransportPaymentCalculate_S(int PymID)
        {
            return _DbContext.TasTransportPaymentCalculate_S(PymID);
        }
        #endregion

        #endregion

        #region Transport Parameters
        #region Transport Parameters - Paginated

        public DataTableAdapter TasTransportParameters_P(DataTableRequest dt)
        {
            return _DbContext.TasTransportParameters_P(dt);
        }

        #endregion
        #endregion



    }
}
