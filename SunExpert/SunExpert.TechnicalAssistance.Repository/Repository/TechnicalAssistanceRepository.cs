using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.Domain.Filter;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository : RepositoryDev, ITechnicalAssistanceRepository
    {
        #region Variables
        protected TechnicalAssistanceContext _DbContext;
        #endregion


        #region Constructor
        public TechnicalAssistanceRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (TechnicalAssistanceContext)context;
        }

        #endregion

        #region TasAgriculturalFarm
        public DataTableAdapter TasAgriculturalFarm_P(DataTableRequest obj)
        {
            return _DbContext.TasAgriculturalFarmByPagination(obj);

        }
        public TasAgriculturalFarmCE TasAgriculturalFarmsS(string codsenaza)
        {
            return null; // _DbContext.TasAgriculturalFarmsS(codsenaza);
        }
        public List<TasAgriculturalFarmCE> AgriculturalFarmLot(TasCodSenasaFilter Senasa)
        {
            return _DbContext.AgriculturalFarmLot(Senasa);
        }

        public List<TasAgriculturalFarmCE> TasFarmLots_byFltIDs(TasCodSenasaFilter Senasa)
        {
            return _DbContext.TasFarmLots_byFltIDs(Senasa);
        }
        public void TasAgriculturalFarm_UpdateGeometryWkt(int fagId, string wkt)
        {
            _DbContext.TasAgriculturalFarm_UpdateGeometryWkt(fagId, wkt);
        }
        public void TasAgriculturalFarm_UpdatePoint(int fagId, double lat, double lon)
        {
            _DbContext.TasAgriculturalFarm_UpdatePoint(fagId, lat, lon);
        }
        public List<SimpleGeoWktCE> AgriculturalFarm_Geo(double? minLon, double? minLat, double? maxLon, double? maxLat)
        {
            return _DbContext.AgriculturalFarm_Geo(minLon, minLat, maxLon, maxLat);
        }
        public List<SimpleGeoWktCE> AgriculturalFarm_GeoById(int fagId)
        {
            return _DbContext.AgriculturalFarm_GeoById(fagId);
        }
        public List<SimpleGeoWktCE> AgriculturalFarm_GeoNearby(double lat, double lon, int radius)
        {
            return _DbContext.AgriculturalFarm_GeoNearby(lat, lon, radius);
        }
        #endregion

        #region TasFarmLot
        public DataTableAdapter TasFarmLot_P(DataTableRequest obj)
        {
            return _DbContext.TasFarmLotByPagination(obj);
        }
        public DataTableAdapter TasFarmLotPhone_P(DataTableRequest obj)
        {
            return _DbContext.TasFarmLotPhoneByPagination(obj);
        }

        public DataTableAdapter TasFarmLotPlants_P(DataTableRequest obj)
        {
            return _DbContext.TasFarmLotPlantsByPagination(obj);
        }
        public void TasFarmLot_UpdateGeometryWkt(int fltId, string wkt)
        {
            _DbContext.TasFarmLot_UpdateGeometryWkt(fltId, wkt);
        }
        public void TasFarmLot_UpdatePoint(int fltId, double lat, double lon)
        {
            _DbContext.TasFarmLot_UpdatePoint(fltId, lat, lon);
        }
        public List<SimpleGeoWktCE> TasFarmLot_GeoByFag(int fagId)
        {
            return _DbContext.TasFarmLot_GeoByFag(fagId);
        }
        public List<SimpleGeoWktCE> TasFarmSublot_GeoByParent(int parentFltId)
        {
            return _DbContext.TasFarmSublot_GeoByParent(parentFltId);
        }
        public List<SimpleGeoWktCE> TasFarmLot_GeoById(int fltId)
        {
            return _DbContext.TasFarmLot_GeoById(fltId);
        }
        #endregion

        #region TasProducer
        public DataTableAdapter TasProducer_P(DataTableRequest obj)
        {
            return _DbContext.TasProducerByPagination(obj);
        }

        public TasProducerCE TasProducerS(string dni)
        {
            return _DbContext.TasProducerS(dni);
        }

        public void CreateProducerSAP(TasProducer obj)
        {
            _DbContext.CreateProducerSAP(obj);
        }

        public TasProducerBankCE TasProducerBank_S(int PrdID)
        {
            return _DbContext.TasProducerBank_S(PrdID);
        }

        #endregion

        #region TasCertificate
        public DataTableAdapter TasCertifications_P(DataTableRequest obj)
        {
            return _DbContext.TasCertificationsByPagination(obj);
        }

        public List<TasTypeCertification> TasTypeCertification_List(string Search)
        {
            return _DbContext.TasTypeCertification_List(Search);
        }

        public List<TasTypeCertificationDetail> TasTypeCertificationDetail_List(int TcID, string Search)
        {
            return _DbContext.TasTypeCertificationDetail_List(TcID, Search);
        }
        #endregion

        #region TasProducerContract
        public DataTableAdapter TasProducerContract_P(DataTableRequest obj)
        {
            return _DbContext.TasProducerContract_P(obj);
        }

        public List<TasProducerFarmLotCE> ProducerFarmLot_List(int PrdID, string search)
        {
            return _DbContext.ProducerFarmLot_List(PrdID, search);
        }

        #endregion





        // inicia codigo edgar
        #region MarginPrice
        public DataTableAdapter TasMarginPrice_P(DataTableRequest obj)
        {
            return _DbContext.TaMarginPricebyPagination(obj);
        }
        #endregion
        #region TasPlagueCultive
        public DataTableAdapter TasPlagueCultive_P(DataTableRequest obj)
        {
            return _DbContext.TasPlagueCultiveByPagination(obj);
        }

        #endregion
        #region TasPlague
        public DataTableAdapter TasPlague_P(DataTableRequest obj)
        {
            return _DbContext.TasPlagueByPagination(obj);
        }

        #endregion
        #region TasListSupplies

        public List<TasPlagueCultiveCE> TasPlagueCultive_List(int PlId, string Search)
        {
            return _DbContext.TasPlagueCultive_List(PlId, Search);
        }
        public List<TasOriginSupplies> TasOriginSupplies_List(int DedId, string Search)
        {
            return _DbContext.TasOriginSupplies_List(DedId, Search);
        }
        public DataTableAdapter TasListSupplies_P(DataTableRequest obj)
        {
            return _DbContext.TasListSuppliesbyPagination(obj);
        }
        #endregion
        #region TasPaymentCategoryDetail
        public DataTableAdapter TasPaymentCategoryDetail_P(DataTableRequest obj)
        {
            return _DbContext.TasPaymentCategoryDetailbyPagination(obj);
        }

        public List<TasPaymentCategoryDetailCE> TasPaymentCategoryDetail_List(int CtgID)
        {
            return _DbContext.TasPaymentCategoryDetail_List(CtgID);
        }
        #endregion

        #region TasPaymentCategory
        public DataTableAdapter TasPaymentCategory_P(DataTableRequest obj)
        {
            return _DbContext.TasPaymentCategorybyPagination(obj);
        }
        public TasPaymentCategory TasPaymentCategoryByID(int CtgID)
        {
            return _DbContext.TasPaymentCategoryByID(CtgID);
        }
        #endregion

        public DataTableAdapter TasCertifications_l(DataTableRequest obj)
        {
            return null;//_DbContext.TasCertificationsByPagination2(obj);
        }
        //
        public DataTableAdapter TasTechnicalVisit_P(DataTableRequest obj)
        {
            return _DbContext.TasTechnicalVisitByPagination(obj);
        }
        public List<TasTechnicalVisitListEventCE> TasTechnicalVisit_LE(DataTableRequest obj)
        {
            return _DbContext.TasTechnicalVisitLE(obj);
        }
        public DataTableAdapter TasVisitSuppliesNotAllowed_P(DataTableRequest obj)
        {
            return _DbContext.TasVisitSuppliesNotAllowedByPagination(obj);
        }

        #region TasArticleTypeVisita
        public DataTableAdapter TasArticleTypeVisita_P(DataTableRequest obj)
        {
            return _DbContext.TasArticleTypeVisitabyPagination(obj);
        }
        public List<TasArticleTypeVisitaCE> TasArticleTypeVisita_List(string Search)
        {
            return _DbContext.TasArticleTypeVisita_List(Search);
        }

        #endregion


        #region TasArticleTypeVisita

        #endregion


        #region TasVariety
        public DataTableAdapter TasVariety_P(DataTableRequest obj)
        {
            return _DbContext.TasVarietybyPagination(obj);
        }

        #endregion

        #region TasSubZon
        public DataTableAdapter TasSubZon_P(DataTableRequest obj)
        {
            return _DbContext.TasSubZonByPagination(obj);
        }
        public List<TasSubZon> SubZon_List(int AdvID, string search)
        {
            return _DbContext.SubZon_List(AdvID, search);
        }
        #endregion
        #region TasZon
        public DataTableAdapter TasZon_P(DataTableRequest obj)
        {
            return _DbContext.TasZonByPagination(obj);
        }
        public List<TasZon> Zon_List(string Search)
        {
            return _DbContext.Zon_List(Search);
        }

        #endregion
        #region GenUbigee
        public List<TasGenUbigeeCE> GenUbigee_List(string Search)
        {
            return _DbContext.GenUbigee_List(Search);
        }
        #endregion

        #region TasTechnicalVisit

        public List<TasVisit> AlertSuppliesNotAllow(int Visit, int User)
        {
            return _DbContext.AlertSuppliesNotAllow(Visit, User);
        }


        public List<TasVisitArticleCE> TasMaterialV(int TvID)
        {
            return _DbContext.TasMaterialV(TvID);
        }

        public List<TasQueryLoteCE> TasQueryLoteV(int FarmLot)
        {
            return _DbContext.TasQueryLoteV(FarmLot);
        }

        public List<TasGenPersonAdressQueryCE> TasGenPersonAdressQuery(int NtpID)
        {
            return _DbContext.TasGenPersonAdressQuery(NtpID);
        }
        public List<TasListSuppliesNAllowXVisitCE> TasListSuppliesNAllowXVisit_List(int tvID)
        {
            return _DbContext.TasListSuppliesNAllowXVisit_List(tvID);
        }
        #endregion

        // fin codigo edgar

        #region HarvestSchedule

        #region Validation Assignement Driver  - Vehicle 

        public string TasAssistementDriverVehicle_V(TasAssistementDriverVehicleFilter obj, int xFlag)
        {
            return _DbContext.TasAssistementDriverVehicle_V(obj, xFlag);
        }
        #endregion
        public DataTableAdapter TasHarvestSchedule_P(DataTableRequest obj)
        {
            return _DbContext.TasHarvestSchedule_P(obj);
        }

        public DataTableAdapter TasAssistementDriverVehicle_P(DataTableRequest obj)
        {
            return _DbContext.TasAssistementDriverVehicle_P(obj);
        }

        public TasAssistementDriverVehicleCE TasAssistementDriverVehicleByCarrier_S(string dni)
        {
            return _DbContext.TasAssistementDriverVehicleByCarrier_S(dni);
        }
        public List<TasAssistementDriverVehicleCE> listVehicle(TasVehicleFilter obj)
        {
            return _DbContext.listVehicle(obj);
        }

        public DataTableAdapter TasAsignmentSuperviceForeman_P(DataTableRequest obj)
        {
            return _DbContext.TasAsignmentSuperviceForeman_P(obj);
        }

        public List<TasAsignmentSuperviceForemanCE> Workers_List(int AsfID, string Search)
        {
            return _DbContext.Workers_List(AsfID, Search);
        }


        public void TasHarvestSchedule_D(int HvsID)
        {
            _DbContext.TasHarvestSchedule_D(HvsID);
        }


        #region HarvestShedule - Listar Vehiculos segun configuracion
        public List<TasTransportCE> Transport_List()
        {
            return _DbContext.Transport_List();
        }

        #endregion

        public List<TasTransportCE> TasTransportS(int HvsID)
        {
            return _DbContext.TasTransportS(HvsID);
        }

        public List<TasMaterialCE> TasMaterialS(int GfrID)
        {
            return _DbContext.TasMaterialS(GfrID);
        }


        public List<TasMaterialCE> TasMaterialCultive(int Cultive)
        {
            return _DbContext.TasMaterialCultive(Cultive);
        }


        public List<TasGenForemanCE> TasGenForemanS(int HvsID)
        {
            return _DbContext.TasGenForemanS(HvsID);
        }

        public List<TasProducerCE> Producer_List(int FagID, string search)
        {
            return _DbContext.Producer_List(FagID, search);
        }
        public List<TasAgriculturalFarmCE> AgriculturalFarm_List(int PrdID, string Search)
        {
            return _DbContext.AgriculturalFarm_List(PrdID, Search);
        }
        public List<TasFarmLotCE> FarmLot_List(int PrdID, int FagID, int indicador, string Search, int FkFltID)
        {
            return _DbContext.FarmLot_List(PrdID, FagID, indicador, Search, FkFltID);
        }

        public List<TasFarmLotCE> FarmLot_ListByZone(int? ZonID, bool includeSublots, string Search)
        {
            return _DbContext.FarmLot_ListByZone(ZonID, includeSublots, Search);
        }
        public List<TasVarietyCE> Variety_List(int? TypeCultive, string Search)
        {
            return _DbContext.Variety_List(TypeCultive, Search);
        }

        public void UploadFileName(int? HvsID, string HvsAttach, int requestID)
        {
            _DbContext.UploadFileName(HvsID, HvsAttach, requestID);
        }

        public List<TasAsignmentSuperviceForemanCE> Supervice_List(int SpvID, string Search)
        {
            return _DbContext.Supervice_List(SpvID, Search);
        }
        public List<TasAsignmentSuperviceForemanDetailCE> Foreman_list(int FrmId, string Search)
        {
            return _DbContext.Foreman_list(FrmId, Search);
        }
        #endregion

        #region TasAsignmentCultiveMaterial
        public DataTableAdapter TasAsignmentCultiveMaterial_P(DataTableRequest obj)
        {
            return _DbContext.TasAsignmentCultiveMaterialByPagination(obj);
        }
        #endregion


        #region TasCommitmentCarrierMaterial
        public DataTableAdapter TasCommitmentCarrierMaterial_P(DataTableRequest dt)
        {
            return _DbContext.TasCommitmentCarrierMaterial_P(dt);
        }

        public void TasCommitmentCarrierMaterial_Save(TasCommitmentCarrierMaterial tccm)
        {
            throw new NotImplementedException();
        }

        public DataTable TasCommitmentLetterPDF(TasCommitmentCarrierMaterialCE dr)
        {
            return _DbContext.TasCommitmentLetterPDF(dr);
        }
        #endregion
        public DataTableAdapter ConfigurationPrice_P(DataTableRequest obj)
        {
            return _DbContext.ConfigurationPrice_P(obj);
        }
        public List<TasPaymentCategoryCE> Payment_list(string search, int typeCultive, int TypeDestiny)
        {
            return _DbContext.Payment_list(search, typeCultive, TypeDestiny);
        }
        public DataTableAdapter ConfigurationVehicle_P(DataTableRequest obj)
        {
            return _DbContext.ConfigurationVehicle_P(obj);
        }


        public DataTable TasHarvestScheduleReportExcel(DataTableRequest dtr)
        {
            return _DbContext.TasHarvestScheduleReportExcel(dtr);
        }


        #region Configuration Price -  Verificar si existen precios espciales
        public TasConfigurationPriceExistsCE TasConfigurationPrice_Exsists()
        {
            return _DbContext.TasConfigurationPrice_Exsists();
        }
        #endregion

        #region Configuration Price -  Grabar Alerta de precio no existe
        public void TasConfigurationPriceAlert_Save(int UsrCreateID)
        {
            _DbContext.TasConfigurationPriceAlert_Save(UsrCreateID);
        }
        #endregion



        #region Actualizar de estado borrador a creado en grupo para programaciones de cultivo
        public void TasHarvestSchedule_GroupCreate(int HvsID)
        {
            _DbContext.TasHarvestSchedule_GroupCreate(HvsID);
        }
        #endregion


        #region obtener los lotes de los cuales se hacen la transferencia de frescos a congelado
        public TasFarmLotCE TasFarmLot_SearchLotTransfer(TasFarmLotFilter obj)
        {
            return _DbContext.TasFarmLot_SearchLotTransfer(obj);
        }
        #endregion

    }
}