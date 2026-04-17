using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize.PrfLayette;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region Layette - Cargar Parihuelas de USA
        public List<PrfLayettePalletCE> PrfLayettePallet_L(PrfLayetteFilterCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfCreateLayette_L"
                    , SqlHelper.SqlParameter("TypeProcessingPlant", obj.TypeProcessingPlant)
                    , SqlHelper.SqlParameter("CmaID", obj.CmaID)
                    , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                );

            List<PrfLayettePalletCE> list = ObjContext.Translate<PrfLayettePalletCE>(reader).ToList();

            if (list != null)
            {
                foreach (var item in list) { item.details = PrfLayetteParihuelaDetail_S(item.LlpID); }
            }

            return list;
        }

        #endregion

        #region Layette - Listar todas las canastillas
        public List<PrfLayetteCE> PrfLayette_S()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfLayette_S"
                );

            List<PrfLayetteCE> list = ObjContext.Translate<PrfLayetteCE>(reader).ToList();

            return list;
        }

        #endregion

        #region Layette - Listar Parihuela asignada a una Canastilla
        public List<PrfLayetteDetailCE> PrfLayetteDetail_S(PrfLayetteFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfLayetteDetail_S"
                    , SqlHelper.SqlParameter("LytID", obj.LytID)
                );

            List<PrfLayetteDetailCE> list = ObjContext.Translate<PrfLayetteDetailCE>(reader).ToList();

            return list;
        }

        #endregion

        #region - Ver detalle de Parihuela
        public List<PrfLayetteParihuelaDetailCE> PrfLayetteParihuelaDetail_S(int LlpID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfLayetteParihuelaDetail_S"
                    , SqlHelper.SqlParameter("LlpID", LlpID)
                );

            List<PrfLayetteParihuelaDetailCE> list = ObjContext.Translate<PrfLayetteParihuelaDetailCE>(reader).ToList();

            return list;
        }
        #endregion

        #region Layette - Listar Canastillas formada, ya pasada por el proceso de hidro
        public List<PrfLayetteFormedCE> PrfLayetteFormed_L(PrfLayetteFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfLayetteFormed_L"
                    , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                    , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                );

            List<PrfLayetteFormedCE> list = ObjContext.Translate<PrfLayetteFormedCE>(reader).ToList();

            return list;
        }

        #endregion


        #region CARGAR PALLET CON POSCIONES ASIGNADA EN una canastilla
        public List<PrfLayetteDetailCE> PrfLayetteDetailPosition_L(int LypID, int? LytID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfLayetteDetailPosition_L"
                    , SqlHelper.SqlParameter("LypID", LypID)
                    , SqlHelper.SqlParameter("LytID", LytID)
                );

            List<PrfLayetteDetailCE> list = ObjContext.Translate<PrfLayetteDetailCE>(reader).ToList();

            return list;
        }

        #endregion

        #region Obtencion posiciones de canastillas
        public List<PrfLayettePositionCE> PrfLayettePosition_L(PrfLayettePositionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfLayettePosition_L"
                    , SqlHelper.SqlParameter("TypeLayetteID", obj.TypeLayetteID)
                );

            List<PrfLayettePositionCE> list = ObjContext.Translate<PrfLayettePositionCE>(reader).ToList();
            if (list != null)
            {
                foreach (var item in list)
                {
                    //CHANGE DAVID
                    //item.children = PrfLayetteDetailPosition_L(item.LypID, item.LytID);
                }
            }


            return list;
        }

        #endregion


        #region crud -- posiciones en canastilla
        public DataTableAdapter PrfLayettePosition_P(DataTableRequest dtr)
        {

            PrfLayettePositionCE cha = dtr.GetFilter<PrfLayettePositionCE>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfLayettePosition_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("TypeLayetteID", cha.TypeLayetteID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfLayettePositionCE> list = ObjContext.Translate<PrfLayettePositionCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }
        #endregion

        #region Canastillas en Piso
        public List<PrfLayetteDetailOnFloorCE> PrfLayetteDetailOnFloor_L(int lytID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "PrfLayetteDetailOnFloor_L"
                   , SqlHelper.SqlParameter("LytID", lytID)
               );

            var list = ObjContext.Translate<PrfLayetteDetailOnFloorCE>(reader).ToList();

            return list;
        }

        public List<PrfLayetteDetailOnFloorCE> PrfLayetteDetailTableOnFloor_L(PrfLayetteDetailTableOnFloorCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "PrfLayetteDetailTableOnFloor_L"
                   , SqlHelper.SqlParameter("TypeCaliber", obj.TypeCaliber)
                   , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
                   , SqlHelper.SqlParameter("TcrID", obj.TcrID)
                   , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
               );

            var list = ObjContext.Translate<PrfLayetteDetailOnFloorCE>(reader).ToList();

            return list;
        }

        public List<PrfLayetteCoolingCE> PrfLayetteOnFloor_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "PrfLayetteOnFloor_L"

               );

            var list = ObjContext.Translate<PrfLayetteCoolingCE>(reader).ToList();

            return list;
        }
        public PrfLayetteCoolingCE PrfLayetteOnFloorPickUp(PrfLayetteDetailOnFloorCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "PrfLayetteOnFloorPickUp"
                   , SqlHelper.SqlParameter("LytID", obj.LytID)
                   , SqlHelper.SqlParameter("LlpID", obj.LlpID)
               );

            var list = ObjContext.Translate<PrfLayetteCoolingCE>(reader).FirstOrDefault();

            return list;
        }


        #endregion
    }
}
