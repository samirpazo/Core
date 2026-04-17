
using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        #region Lot Discart Damage - Pagination
        public DataTableAdapter PrfLotDiscardDamage_P(DataTableRequest dt)
        {

            PrfReceptionFreshFilter obj = dt.GetFilter<PrfReceptionFreshFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotDiscartDamage_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("xDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("xDateFinal", obj.cDateFin)
                , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("VrtID", obj.VrtID)
                , SqlHelper.SqlParameter("TypeProcessingPlant", obj.TypeProcessingPlant)
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfReceptionFreshCE> list = ObjContext.Translate<PrfReceptionFreshCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion

        #region Lot Discart Damage - Listar todos los daños
        public List<PrfLotDiscartDamageCE> PrfLotDiscartDamage_L(byte TypeCultive, int RcfID)
        {

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfLotDiscartDamage_L",
                    SqlHelper.SqlParameter("TypeCultive", TypeCultive),
                    SqlHelper.SqlParameter("RcfID", RcfID)
                );

            List<PrfLotDiscartDamageCE> list = ObjContext.Translate<PrfLotDiscartDamageCE>(reader).ToList();
            return list;


        }

        #endregion

        #region Lot Discart Damage - Cabecera
        public PrfLotDiscartDamageHeaderCE PrfLotDiscartDamageHeader_S(int RcfID)
        {

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfLotDiscartDamageHeader_S",
                    SqlHelper.SqlParameter("RcfID", RcfID)
                );

            PrfLotDiscartDamageHeaderCE list = ObjContext.Translate<PrfLotDiscartDamageHeaderCE>(reader).FirstOrDefault();
            return list;


        }

        #endregion

        #region Lot Discart Damage - Tranferir a Congelado
        public PrfReceptionFreshCE PrfLotDiscartDamageTranfer_S(PrfReceptionFreshCE obj)
        {

            SqlHelper.ExecuteSqlCommand(
                    this,
                    "PrfLotDiscartDamageTransfer_I"
                    , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                    , SqlHelper.SqlParameter("LdhNumberGuideInternal", obj.LdhNumberGuideInternal)
                    , SqlHelper.SqlParameter("LdhGrossWeight", obj.LdhGrossWeight)
                    , SqlHelper.SqlParameter("LdhQuantityJabas", obj.LdhQuantityJabas)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("Rcfids", obj.Rcfids)
                    , SqlHelper.SqlParameter("xState", obj.xState)
                    , SqlHelper.SqlParameter("TfhDateGuide", obj.TfhDateGuide)
                     , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                );

            return obj;


        }

        #endregion
    }
}
