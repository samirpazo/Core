using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {

        //inicia codigo edgar
        #region marinprice
        DataTableAdapter TasMarginPrice_P(DataTableRequest dr);
        #endregion
        #region palguecultive
        DataTableAdapter TasPlagueCultive_P(DataTableRequest dr);
        #endregion
        #region plague
        DataTableAdapter TasPlague_P(DataTableRequest dr);
        #endregion

        #region TasListSupplies
        List<TasPlagueCultiveCE> TasPlagueCultive_List(int PlId, string Search);
        List<TasOriginSupplies> TasOriginSupplies_List(int DedId, string Search);
        DataTableAdapter TasListSupplies_P(DataTableRequest dr);
        #endregion
        #region PaymentCategoryDetail
        DataTableAdapter TasPaymentCategoryDetail_P(DataTableRequest dr);

        List<TasPaymentCategoryDetailCE> TasPaymentCategoryDetail_List(int CtgID);
        #endregion
        #region TasPaymentCategory
        DataTableAdapter TasPaymentCategory_P(DataTableRequest dr);
        TasPaymentCategory TasPaymentCategoryByID(int CtgID);

        #endregion
        #region TasVariety
        DataTableAdapter TasVariety_P(DataTableRequest dr);
        #endregion
        #region TasSubZon
        DataTableAdapter TasSubZon_P(DataTableRequest dr);
        List<TasSubZon> SubZon_List(int DefID, string Search);
        #endregion
        // fin codigo edgar

        #region TasCertification
        DataTableAdapter TasCertifications_l(DataTableRequest dr);

        List<TasTypeCertification> TasTypeCertification_List(string Search);

        List<TasTypeCertificationDetail> TasTypeCertificationDetail_List(int TcID, string Search);
        #endregion
        #region zona
        DataTableAdapter TasZon_P(DataTableRequest dr);
        List<TasZon> Zon_List(string Search);


        #endregion
        #region GenUbigee
        List<TasGenUbigeeCE> GenUbigee_List(string Search);
        #endregion

        #region TasArticleTypeVisita
        List<TasArticleTypeVisitaCE> TasArticleTypeVisita_List(string Search);
        DataTableAdapter TasArticleTypeVisita_P(DataTableRequest dr);
        #endregion

        #region TechnicalVisit
        List<TasVisit> AlertSuppliesNotAllow(int Visit, int user);
        DataTableAdapter TasTechnicalVisit_P(DataTableRequest dr);
        List<TasTechnicalVisitListEventCE> TasTechnicalVisit_LE(DataTableRequest dr);
        DataTableAdapter TasVisitSuppliesNotAllowed_P(DataTableRequest dr);

        List<TasVisitArticleCE> TasMaterialV(int TvID);
        List<TasQueryLoteCE> TasQueryLoteV(int FarmLot);
        List<TasGenPersonAdressQueryCE> TasGenPersonAdressQuery(int tvID);
        List<TasListSuppliesNAllowXVisitCE> TasListSuppliesNAllowXVisit_List(int tvID);
        #endregion
        // fin codigo edgar

        #region TasAgriculturalFarm
        DataTableAdapter TasAgriculturalFarm_P(DataTableRequest dr);
        List<TasAgriculturalFarmCE> AgriculturalFarmLot(TasCodSenasaFilter Senasa);

        #region Leyner
        List<TasAgriculturalFarmCE> TasFarmLots_byFltIDs(TasCodSenasaFilter Senasa);
        #endregion

        TasAgriculturalFarmCE TasAgriculturalFarmsS(string codsenaza);
        // Geometry updates
        void TasAgriculturalFarm_UpdateGeometryWkt(int fagId, string wkt);
        void TasAgriculturalFarm_UpdatePoint(int fagId, double lat, double lon);
        List<SimpleGeoWktCE> AgriculturalFarm_GeoNearby(double lat, double lon, int radius);
        #endregion

        #region TasFarmLot
        DataTableAdapter TasFarmLot_P(DataTableRequest dr);
        DataTableAdapter TasFarmLotPhone_P(DataTableRequest dr);
        DataTableAdapter TasFarmLotPlants_P(DataTableRequest dr);
        // Geometry updates
        void TasFarmLot_UpdateGeometryWkt(int fltId, string wkt);
        void TasFarmLot_UpdatePoint(int fltId, double lat, double lon);

        #endregion

        #region TasAsignmentCultiveMaterial
        //DataTableAdapter TasAsignmentCultiveMaterial_P(DataTableRequest dr);
        #endregion

        #region TasProducer
        DataTableAdapter TasProducer_P(DataTableRequest dr);
        TasProducerCE TasProducerS(string dni);
        TasProducerBankCE TasProducerBank_S(int PrdID);
        void CreateProducerSAP(TasProducer tasprd);
        #endregion

        #region Geo WKT
        List<SimpleGeoWktCE> AgriculturalFarm_Geo(double? minLon, double? minLat, double? maxLon, double? maxLat);
        List<SimpleGeoWktCE> AgriculturalFarm_GeoById(int fagId);
        List<SimpleGeoWktCE> TasFarmLot_GeoByFag(int fagId);
        List<SimpleGeoWktCE> TasFarmSublot_GeoByParent(int parentFltId);
        List<SimpleGeoWktCE> TasFarmLot_GeoById(int fltId);
        #endregion

        #region TasProducer
        DataTableAdapter TasCertifications_P(DataTableRequest dr);
        #endregion

        #region TasProducerContract
        DataTableAdapter TasProducerContract_P(DataTableRequest dr);
        List<TasProducerFarmLotCE> ProducerFarmLot_List(int PrdID, string search);

        #endregion

        #region HarvestSchedule
        //DataTableAdapter TasHarvestSchedule_P(DataTableRequest dr);

        #region Validacion Vehicle
        string TasAssistementDriverVehicle_V(TasAssistementDriverVehicleFilter obj, int xFlag);
        #endregion

        DataTableAdapter TasHarvestSchedule_P(DataTableRequest dt);

        DataTableAdapter TasAssistementDriverVehicle_P(DataTableRequest dt);

        TasAssistementDriverVehicleCE TasAssistementDriverVehicleByCarrier_S(string dni);
        List<TasAssistementDriverVehicleCE> listVehicle(TasVehicleFilter obj);

        DataTableAdapter TasAsignmentSuperviceForeman_P(DataTableRequest dt);

        List<TasAsignmentSuperviceForemanCE> Workers_List(int AsfID, string Search);


        void TasHarvestSchedule_D(int HvsID);


        #region HarvestShedule - Listar Vehiculos segun configuracion
        List<TasTransportCE> Transport_List();

        #endregion

        List<TasTransportCE> TasTransportS(int HvsID);

        List<TasMaterialCE> TasMaterialS(int GfrID);
        //codigo edgar
        List<TasMaterialCE> TasMaterialCultive(int Cultive);
        //fin codigo edgar

        List<TasGenForemanCE> TasGenForemanS(int HvsID);

        List<TasProducerCE> Producer_List(int FagID, string search);

        List<TasAgriculturalFarmCE> AgriculturalFarm_List(int PrdID, string Search);

        //List<TasFarmLotCE> FarmLot_List(int PrdID, int FagID, int indicador, string Search, int FkFltID);
        List<TasFarmLotCE> FarmLot_List(int PrdID, int FagID, int indicador, string Search, int FkFltID);
        List<TasFarmLotCE> FarmLot_ListByZone(int? ZonID, bool includeSublots, string Search);

        List<TasVarietyCE> Variety_List(int? TypeCultive, string Search);

        void UploadFileName(int? HvsID, string HvsAttac, int requestID);

        List<TasAsignmentSuperviceForemanCE> Supervice_List(int SpvID, string Search);

        List<TasAsignmentSuperviceForemanDetailCE> Foreman_list(int FrmId, string Search);
        #endregion

        #region TasAsignmentCultiveMaterial
        DataTableAdapter TasAsignmentCultiveMaterial_P(DataTableRequest dr);
        #endregion

        DataTableAdapter ConfigurationVehicle_P(DataTableRequest dt);

        #region TasCommitmentCarrierMaterial
        DataTableAdapter TasCommitmentCarrierMaterial_P(DataTableRequest dt);
        void TasCommitmentCarrierMaterial_Save(TasCommitmentCarrierMaterial tccm);

        #endregion
        DataTableAdapter ConfigurationPrice_P(DataTableRequest dtr);
        List<TasPaymentCategoryCE> Payment_list(string search, int typeCultive, int TypeDestiny);
        DataTable TasCommitmentLetterPDF(TasCommitmentCarrierMaterialCE obj);

        DataTable TasHarvestScheduleReportExcel(DataTableRequest dtr);



        #region Configuration Price -  Verificar si existen precios espciales
        TasConfigurationPriceExistsCE TasConfigurationPrice_Exsists();
        #endregion

        #region Configuration Price -  Grabar Alerta de precio no existe
        void TasConfigurationPriceAlert_Save(int UsrCreateID);
        #endregion



        #region Actualizar de estado borrador a creado en grupo para programaciones de cultivo
        void TasHarvestSchedule_GroupCreate(int HvsID);
        #endregion


        #region obtener los lotes de los cuales se hacen la transferencia de frescos a congelado
        TasFarmLotCE TasFarmLot_SearchLotTransfer(TasFarmLotFilter obj);
        #endregion
    }
}
