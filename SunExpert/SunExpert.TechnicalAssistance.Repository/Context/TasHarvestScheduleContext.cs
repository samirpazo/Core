using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {


        #region Validation Assignement Driver  - Vehicle 
        public string TasAssistementDriverVehicle_V(TasAssistementDriverVehicleFilter obj, int xFlag)
        {
            string resul;
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasAssistementDriverVehicle_V",
                    SqlHelper.SqlParameter("xFlag", xFlag),
                    SqlHelper.SqlParameter("AdvDriverDNI", obj.AdvDriverDNI),
                    SqlHelper.SqlParameter("AdvPlaqueVehicle", obj.AdvPlaqueVehicle)
                );

            resul = ObjContext.Translate<string>(reader).FirstOrDefault();
            return resul;
        }

        #endregion
        public DataTableAdapter TasHarvestSchedule_P(DataTableRequest dt)
        {
            TasHarvestScheduleCE usr = dt.GetFilter<TasHarvestScheduleCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasHarvestScheduleCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                 , SqlHelper.SqlParameter("HvsBeginDate", usr.HvsBeginDate)
                 , SqlHelper.SqlParameter("HvsEndDate", usr.HvsEndDate)
                 , SqlHelper.SqlParameter("TypeCrop", usr.TypeCrop)
                , SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
                , SqlHelper.SqlParameter("TypeDestination", usr.TypeDestination)
                , SqlHelper.SqlParameter("TypeProcessingPlant", usr.TypeProcessingPlant)
                , SqlHelper.SqlParameter("TcrID", usr.TcrID)
                , SqlHelper.SqlParameter("Earning", usr.Earning)
                , SqlHelper.SqlParameter("NtpSuperviceID", usr.NtpSuperviceID)
                , SqlHelper.SqlParameter("NtpSuperviceID2", usr.NtpSuperviceID2)
                , SqlHelper.SqlParameter("FrmID", usr.FrmID)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<TasHarvestScheduleCE> list = ObjContext.Translate<TasHarvestScheduleCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public void TasHarvestSchedule_D(int HvsID)
        {
            SqlHelper.ExecuteSqlCommand(this
                , "TasHarvestSchedule_D"
                , SqlHelper.SqlParameter("@HvsID", HvsID)
               );
        }

        public List<TasMaterialCE> TasMaterial_List(int typeMaterial, string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "LgsArticle_List",
                SqlHelper.SqlParameter("@TypeMateria", typeMaterial),
                SqlHelper.SqlParameter("@Search", Search)
                );
            List<TasMaterialCE> list = ObjContext.Translate<TasMaterialCE>(reader).ToList();
            return list;
        }

        #region HarvestShedule - Listar Vehiculos segun configuracion
        public List<TasTransportCE> Transport_List()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "TasAssistementDriverVehicle_List"
                );
            List<TasTransportCE> list = ObjContext.Translate<TasTransportCE>(reader).ToList();
            return list;
        }
        #endregion

        public List<TasTransportCE> TasTransportS(int HvsID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransport_List"
                , SqlHelper.SqlParameter("HvsID", HvsID)
                );

            List<TasTransportCE> list = ObjContext.Translate<TasTransportCE>(reader).ToList();
            return list;
        }

        public List<TasMaterialCE> TasMaterialS(int GfrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasMaterial_List"
                , SqlHelper.SqlParameter("@GfrID", GfrID)
                );

            List<TasMaterialCE> list = ObjContext.Translate<TasMaterialCE>(reader).ToList();
            return list;
        }

        public List<TasMaterialCE> TasMaterialCultive(int Cultive)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasHarvestMaterial_List"
                , SqlHelper.SqlParameter("@Cultive", Cultive)
                );

            List<TasMaterialCE> list = ObjContext.Translate<TasMaterialCE>(reader).ToList();
            return list;
        }

        public List<TasGenForemanCE> TasGenForemanS(int HvsID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasGenForeman_List"
                , SqlHelper.SqlParameter("@HvsID", HvsID)
                );

            List<TasGenForemanCE> tgf = ObjContext.Translate<TasGenForemanCE>(reader).ToList();
            return tgf;
        }

        public List<TasProducerCE> Producer_List(int FagID, string search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasProducer_List",
                SqlHelper.SqlParameter("@FagID", FagID),
                SqlHelper.SqlParameter("@Search", search));
            List<TasProducerCE> list = ObjContext.Translate<TasProducerCE>(reader).ToList();
            return list;
        }
        public List<TasAgriculturalFarmCE> AgriculturalFarm_List(int PrdID, string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasAgriculturalFarm_List",
                SqlHelper.SqlParameter("@PrdID", PrdID),
                SqlHelper.SqlParameter("@FagName", Search));
            List<TasAgriculturalFarmCE> list = ObjContext.Translate<TasAgriculturalFarmCE>(reader).ToList();
            return list;
        }
        public List<TasFarmLotCE> FarmLot_List(int PrdID, int FagID, int indicador, string Search, int FkFltID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "TasFarmLot_List",
                   SqlHelper.SqlParameter("@PrdID", PrdID),
                   SqlHelper.SqlParameter("@FagID", FagID),
                   SqlHelper.SqlParameter("@indicador", indicador),
                     SqlHelper.SqlParameter("@FkFltID", FkFltID),
                   SqlHelper.SqlParameter("@Search", Search));
            List<TasFarmLotCE> list = ObjContext.Translate<TasFarmLotCE>(reader).ToList();
            return list;
        }

        public List<TasFarmLotCE> FarmLot_ListByZone(int? ZonID, bool includeSublots, string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "TasFarmLot_ListByZone",
                   SqlHelper.SqlParameter("@ZonID", ZonID),
                   SqlHelper.SqlParameter("@IncludeSublots", includeSublots),
                   SqlHelper.SqlParameter("@Search", Search));
            List<TasFarmLotCE> list = ObjContext.Translate<TasFarmLotCE>(reader).ToList();
            return list;
        }
        public List<TasVarietyCE> Variety_List(int? TypeCultive, string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasVariety_List",
                SqlHelper.SqlParameter("TypeCultive", TypeCultive),
                SqlHelper.SqlParameter("VrtDescription", Search));
            List<TasVarietyCE> list = ObjContext.Translate<TasVarietyCE>(reader).ToList();
            return list;
        }

        public void UploadFileName(int? HvsID, string HvsAttach, int requestID)
        {
            SqlHelper.ExecuteDataReader(this,
                 "TasHarvestSchedule_UploadFileName",
                 SqlHelper.SqlParameter("HvsAttach", HvsAttach),
                 SqlHelper.SqlParameter("HvsID", HvsID),
                 SqlHelper.SqlParameter("UsrUpdateID", requestID));

        }

        public List<TasAsignmentSuperviceForemanCE> Supervice_List(int SpvID, string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasAsignmentSuperviceForeman_List",
                SqlHelper.SqlParameter("@ID", SpvID),
                SqlHelper.SqlParameter("@Search", Search));
            List<TasAsignmentSuperviceForemanCE> list = ObjContext.Translate<TasAsignmentSuperviceForemanCE>(reader).ToList();
            return list;
        }
        public List<TasAsignmentSuperviceForemanDetailCE> Foreman_list(int FrmId, string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasAsignmentSuperviceForemanDetail_List",
                SqlHelper.SqlParameter("@ID", FrmId),
                SqlHelper.SqlParameter("@Search", Search));
            List<TasAsignmentSuperviceForemanDetailCE> list = ObjContext.Translate<TasAsignmentSuperviceForemanDetailCE>(reader).ToList();
            return list;
        }
        public DataTableAdapter TasAsignmentSuperviceForeman_P(DataTableRequest dt)
        {
            TasAsignmentSuperviceForemanCE tasf = dt.GetFilter<TasAsignmentSuperviceForemanCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAsignmentSuperviceForeman_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasAsignmentSuperviceForemanCE> list = ObjContext.Translate<TasAsignmentSuperviceForemanCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        public List<TasAsignmentSuperviceForemanCE> Workers_List(int AsfID, string Search)
        {
            //var resultador="";
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAsignmentSuperviceForemanDetail_List"
                , SqlHelper.SqlParameter("@ID", AsfID)
                , SqlHelper.SqlParameter("@Search", Search)
            //, SqlHelper.SqlParameter("@Result", resultador)
            );

            List<TasAsignmentSuperviceForemanCE> list = ObjContext.Translate<TasAsignmentSuperviceForemanCE>(reader).ToList();

            return list;
        }

        public DataTable TasHarvestScheduleReportExcel(DataTableRequest dt)
        {
            TasHarvestScheduleCE filter = dt.GetFilter<TasHarvestScheduleCE>();

            var reader = SqlHelper.ExecuteDataReader(this
               , "TasHarvestSchedule_ReportExcel"
               , SqlHelper.SqlParameter("HvsBeginDate", filter.HvsBeginDate)
               , SqlHelper.SqlParameter("HvsEndDate", filter.HvsEndDate)
               , SqlHelper.SqlParameter("TypeCultive", filter.TypeCultive)
               , SqlHelper.SqlParameter("TypeProcessingPlant", filter.TypeProcessingPlant)
               );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        #region Actualizar de estado borrador a creado en grupo para programaciones de cultivo
        public void TasHarvestSchedule_GroupCreate(int HvsID)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "TasHarvestSchedule_GroupCreate",
                    SqlHelper.SqlParameter("HvsID", HvsID)
                );
        }
        #endregion

    }
}