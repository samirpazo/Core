using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;
﻿using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
//using SunExpert.Security.Domain;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        //Inicia codigo edgar
        #region MarginPrice
        DataTableAdapter TasMarginPrice_P(DataTableRequest dr);
        TasMarginPrice TasMarginPrice_Save(TasMarginPrice obj);
        #endregion
        #region plaguecultive
        DataTableAdapter TasPlagueCultive_P(DataTableRequest dr);
        TasPlagueCultive TasPlagueCultive_Save(TasPlagueCultive obj);
        #endregion

        #region plague
        DataTableAdapter TasPlague_P(DataTableRequest dr);
        TasPlague TasPlague_Save(TasPlague obj);
        #endregion

        #region ListSupplies
        List<TasPlagueCultiveCE> TasPlagueCultive_List(int PlId, string Search);
        List<TasOriginSupplies> TasOriginSupplies_List(int DedId, string Search);
        DataTableAdapter TasListSupplies_P(DataTableRequest dr);
        TasListSupplies TasListSupplies_Save(TasListSupplies obj);
        #endregion
        #region PaymentCategoryDetail
        DataTableAdapter TasPaymentDetailCategory_P(DataTableRequest dr);
        TasPaymentCategoryDetail TasPaymentCategoryDetail_Save(TasPaymentCategoryDetail obj);

        #region Assignacion Masiva - Leyner
        TasPaymentCategoryDetail TasPaymentCategoryDetail_SaveMassive(List<TasPaymentCategoryDetail> objList);
        #endregion

        List<TasPaymentCategoryDetailCE> TasPaymentCategoryDetail_List(int CtgID);
        #endregion

        #region PaymentCategory|
        DataTableAdapter TasPaymentCategory_P(DataTableRequest dr);

        TasPaymentCategory TasPaymentCategory_Save(TasPaymentCategory obj);

        TasPaymentCategory TasPaymentCategoryByID(int CtgID);
        #endregion





        #region TasVariety
        DataTableAdapter TasVariety_P(DataTableRequest dr);
        TasVariety TasVariety_Save(TasVariety obj);
        #endregion

        #region TasSubZon
        TasSubZon TasSubZon_Save(TasSubZon obj);
        DataTableAdapter TasSubZon_P(DataTableRequest dr);
        List<TasSubZon> SubZon_List(int ZonID, string Search);
        #endregion
        #region zona
        TasZon TasZon_Save(TasZon obj);
        DataTableAdapter TasZon_P(DataTableRequest dr);
        List<TasZon> Zon_List(string Search);
        #endregion
        #region GenUbigee
        List<TasGenUbigeeCE> GenUbigee_List(string Search);

        #endregion
        #region tasArticleVisita
        List<TasArticleTypeVisitaCE> TasArticleTypeVisita_List(string Search);
        DataTableAdapter TasArticleTypeVisita_P(DataTableRequest dr);
        TasArticleTypeVisita TasArticleTypeVisita_Save(TasArticleTypeVisita obj);
        #endregion
        #region technicalvisit
        void TasTechnicalVisit_Save(TasTechnicalVisit obj);
        void TasTechnicalVisit_SaveCascade(TasTechnicalVisit obj);
        DataTableAdapter TasTechnicalVisit_P(DataTableRequest dr);
        List<TasTechnicalVisitListEventCE> TasTechnicalVisit_LE(DataTableRequest dr);
        DataTableAdapter TasVisitSuppliesNotAllowed_P(DataTableRequest dr);
        List<TasQueryLoteCE> TasQueryLoteV(int FarmLot);
        List<TasGenPersonAdressQueryCE> TasGenPersonAdressQuery(int NtpID);
        List<TasListSuppliesNAllowXVisitCE> TasListSuppliesNAllowXVisit_List(int tvID);
        #endregion
        #region TasVisitArticle
        List<TasVisitArticleCE> TasMaterialV(int TvID);
        #endregion

        //fin codigo edgar

        #region TasAgriculturalFarm
        DataTableAdapter TasAgriculturalFarm_P(DataTableRequest dr);
        List<TasAgriculturalFarmCE> AgriculturalFarmLot(TasCodSenasaFilter Senasa);

        #region Leyner
        List<TasAgriculturalFarmCE> TasFarmLots_byFltIDs(TasCodSenasaFilter Senasa);
        #endregion

        TasAgriculturalFarm TasAgriculturalFarmInsert(TasAgriculturalFarm taf, int usrCreate);
        TasAgriculturalFarm TasAgriculturalFarmUpdate(TasAgriculturalFarm taf, int usrUpdate);
        // Geometry updates
        void TasAgriculturalFarm_UpdateGeometryWkt(int fagId, string wkt);
        void TasAgriculturalFarm_UpdatePoint(int fagId, double lat, double lon);
        // Geo WKT
        List<SimpleGeoWktCE> AgriculturalFarm_Geo(double? minLon, double? minLat, double? maxLon, double? maxLat);
        List<SimpleGeoWktCE> AgriculturalFarm_GeoById(int fagId);
        List<SimpleGeoWktCE> AgriculturalFarm_GeoNearby(double lat, double lon, int radius);
        #endregion

        #region TasFarmLot
        DataTableAdapter TasFarmLot_P(DataTableRequest dr);
        DataTableAdapter TasFarmLotPhone_P(DataTableRequest dr);
        DataTableAdapter TasFarmLotPlants_P(DataTableRequest dr);
        TasFarmLot TasFarmLot_Save(TasFarmLot obj);
        TasFarmLotPhone TasFarmLotPhone_Save(TasFarmLotPhone obj);
        TasFarmLotPlants TasFarmLotPlants_Save(TasFarmLotPlants obj);
        // Geometry updates
        void TasFarmLot_UpdateGeometryWkt(int fltId, string wkt);
        void TasFarmLot_UpdatePoint(int fltId, double lat, double lon);
        // Geo WKT
        List<SimpleGeoWktCE> TasFarmLot_GeoByFag(int fagId);
        List<SimpleGeoWktCE> TasFarmSublot_GeoByParent(int parentFltId);
        List<SimpleGeoWktCE> TasFarmLot_GeoById(int fltId);

        DataTableAdapter TasWeeklyProjection_P(DataTableRequest obj);
        TasWeeklyProjection TasWeeklyProjection_Save(TasWeeklyProjection obj);
        List<TasWeeklyProjectionCE> TasWeeklyProjection_RealVsExpected(int? CmaID = null, int? FltID = null, int? Year = null);
        TasWeeklyProjectionLoteCampaignCE TasWeeklyProjection_LoteCampaign(int FltID, int CmaID);
        #endregion

        #region TasProducter
        DataTableAdapter TasProducer_P(DataTableRequest dr);
        TasProducer TasProducer_Save(TasProducer obj);
        TasProducerCE TasProducerS(string dni);

        void ProducerLoadSAP(TasProducer tasprd, SecUserSAPCE obj);

        string ConsultApi(string document, int TypeSupplier);

        TasProducerBankCE TasProducerBank_S(int PrdID);
        TasProducerBank TasProducerBank_Save(TasProducerBank obj);
        #endregion

        #region TasCertifications
        DataTableAdapter TasCertifications_P(DataTableRequest dr);
        TasCertifications TasCertifications_Save(TasCertifications obj);
        List<TasTypeCertification> TasTypeCertification_List(string Search);
        List<TasTypeCertificationDetail> TasTypeCertificationDetail_List(int TcID, string Search);

        // inicia codigo edgar
        //DataTableAdapter TasCertifications_l(DataTableRequest dr);

        // fin codigo edgar
        #endregion
        #region TasCertifications
        DataTableAdapter TasProducerContract_P(DataTableRequest dr);
        TasProducerContract TasProducerContract_Save(TasProducerContract obj);
        List<TasProducerFarmLotCE> ProducerFarmLot_List(int PrdID, string search);

        #endregion

        #region TasHarvestSchedule
        //Para la progrmación de campaña
        DataTableAdapter TasHarvestSchedule_P(DataTableRequest obj);
        void TasHarvestSchedule_Save(TasHarvestSchedule obj);
        // List<TasMaterialMCE> TasMaterial_List(int TypeMaterial, string Search);

        #region HarvestShedule - Listar Vehiculos segun configuracion
        List<TasTransportCE> Transport_List();
        #endregion

        List<TasTransportCE> TasTransportS(int HvsID);

        List<TasMaterialCE> TasMaterialS(int GfrID);
        //codigo edgar
        List<TasMaterialCE> TasMaterialCultive(int Cukltive);
        //fin codigo edgar
        List<TasGenForemanCE> TasGenForemanS(int HvsID);

        List<TasProducerCE> Producer_List(int FagID, string search);
        List<TasAgriculturalFarmCE> AgriculturalFarm_List(int PrdID, string Search);
        List<TasFarmLotCE> FarmLot_List(int FagID, int PrdID, int indicador, string search, int FkFltID);
        List<TasFarmLotCE> FarmLot_ListByZone(int? zonId, bool includeSublots, string search);
        List<TasVarietyCE> Variety_List(int? TypeCultive, string Search);

        void UploadFileName(int? HvsID, string HvsAttach, int requestID);

        DataTable TasHarvestScheduleReportExcel(DataTableRequest dt);

        //TasMaterial tasMaterial_Save(TasMaterial obj);
        #endregion

        #region AssistementDriverVehicle
        TasAssistementDriverVehicle AssistementDriverVehicle_Save(TasAssistementDriverVehicle obj);
        DataTableAdapter TasAssistementDriverVehicle_P(DataTableRequest dr);

        TasAssistementDriverVehicleCE TasAssistementDriverVehicleByCarrier_S(string dni);
        List<TasAssistementDriverVehicleCE> listVehicle(TasVehicleFilter obj);

        //   DataTableAdapter TasAsignmentSuperviceForeman_P(DataTableRequest dr);
        // List<TasAsignmentSuperviceForemanDetailCE> Workers_List(int AsfID, string Search);
        #endregion

        #region TasAsignmentSuperviceForema
        DataTableAdapter TasAsignmentSuperviceForeman_P(DataTableRequest dr);

        void TasAsignmentSuperviceForema_Save(List<TasAsignmentSuperviceForeman> obj);
        List<TasAsignmentSuperviceForemanCE> Workers_List(int AsfID, string Search);

        List<TasAsignmentSuperviceForemanCE> Supervice_List(int SpvID, string Search);
        List<TasAsignmentSuperviceForemanDetailCE> Foreman_list(int FrmId, string Search);
        #endregion

        #region TasAsignmentCultiveMaterial
        DataTableAdapter TasAsigCultiveMaterial_P(DataTableRequest dr);
        TasAsignmentCultiveMaterial TasAsigCultiveMaterial_S(TasAsignmentCultiveMaterial obj);
        #endregion
        TasConfigurationVehicle ConfigurationVehicle_Save(TasConfigurationVehicle obj);
        DataTableAdapter ConfigurationVehicle_P(DataTableRequest dr);

        TasAsignmentSuperviceForemanCE FilterSupervice_List(string DocumentNumber);
        List<TasWeeklyProjection> TasWeeklyProjection_SaveList(List<TasWeeklyProjection> list);
        DataTable TasWeeklyProjectionReportExcel(DataTableRequest dt);


        #region Configurar Precios
        void ConfigurationPrice_Save(TasConfigurationPrise obj);
        //DataTableAdapter ConfigurationVehicle_P(DataTableRequest dr);
        DataTableAdapter ConfigurationPrice_P(DataTableRequest dtr);
        List<TasPaymentCategoryCE> Payment_list(string search, int typeCultive, int TypeDestiny);
        #endregion

        #region Leyner Guardar Masivo Precios
        void ConfigurationPrice_SaveMasive(List<TasConfigurationPrise> obj);
        #endregion

        #region TasHarvestMaterial
        #endregion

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
