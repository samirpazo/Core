using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzSelectionGreenPallet_P(DataTableRequest dt)
        {
            FrzSelectionGreenPalletCE usr = dt.GetFilter<FrzSelectionGreenPalletCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzSelectionGreenPallet_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzSelectionGreenPalletCE> list = ObjContext.Translate<FrzSelectionGreenPalletCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzSelectionGreenPalletCE> FrzSelectionGreenPallet_List(FrzSelectionGreenPalletCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzSelectionGreenPallet_List"
                 , SqlHelper.SqlParameter("FspStatus", obj.FspStatus)
                 , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                 , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)

                );
            List<FrzSelectionGreenPalletCE> list = ObjContext.Translate<FrzSelectionGreenPalletCE>(reader).ToList();


            return list;
        }

        public FrzSelectionGreenPalletCE FrzSelectionGreenPallet_SendPallet(FrzSelectionGreenPallet obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzSelectionGreenPallet_SendPallet"
                , SqlHelper.SqlParameter("FspID", obj.FspID)
                , SqlHelper.SqlParameter("TypePallet", obj.TypePallet)
                , SqlHelper.SqlParameter("QuantitysJaba", obj.QuantitysJaba)
                , SqlHelper.SqlParameter("WeightsJaba", obj.WeightsJaba)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("TypeFrozenCategory", obj.TypeFrozenCategory)
                , SqlHelper.SqlParameter("TypeSelectionFrozen", obj.TypeSelectionFrozen)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                , SqlHelper.SqlParameter("VrtID", obj.VrtID)
                , SqlHelper.SqlParameter("TrnID", obj.TrnID)
                , SqlHelper.SqlParameter("WeightPalletGross", obj.WeightPalletGross)
                , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)

                );
            FrzSelectionGreenPalletCE list = ObjContext.Translate<FrzSelectionGreenPalletCE>(reader).FirstOrDefault();


            return list;
        }

        public List<FrzLotProductionSelectionPalletSendDetailPrintQRCE> GetDetailQR(int LlpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "FrzSelectionPalletSendPrintQR_S",
                   SqlHelper.SqlParameter("LlpID", LlpID)
               );

            List<FrzLotProductionSelectionPalletSendDetailPrintQRCE> list = ObjContext.Translate<FrzLotProductionSelectionPalletSendDetailPrintQRCE>(reader).ToList();

            return list;
        }

        public FrzSelectionGreenPalletSendCE updateQuantitysJaba(FrzSelectionGreenPalletSendCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "FrzSelectionGreenPalletSend_I",
                   SqlHelper.SqlParameter("FsgID", obj.FsgID),
                   SqlHelper.SqlParameter("QuantityJaba", obj.QuantityJaba),
                   SqlHelper.SqlParameter("WeightJaba", obj.WeightJaba),
                   SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID),
                   SqlHelper.SqlParameter("FssStatus", obj.FssStatus),
                   SqlHelper.SqlParameter("SecStatus", obj.SecStatus),
                   SqlHelper.SqlParameter("SecCreate", DateTime.Now)
               );

            FrzSelectionGreenPalletSendCE SG = ObjContext.Translate<FrzSelectionGreenPalletSendCE>(reader).FirstOrDefault();

            return SG;
        }
    }
}
