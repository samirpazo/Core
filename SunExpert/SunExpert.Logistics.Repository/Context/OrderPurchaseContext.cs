using System.Data;
using System.Linq;
using System.Threading.Tasks;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Security.Domain;
using System.Collections.Generic;
using System;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {
        #region Obtener la lista de 
        public int LgsOrderPurchase_VerifyUserLogistic(int UsrCreateID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsOrderPurchase_VerifyUserLogistic"
                     , SqlHelper.SqlParameter("UsrCreateID", UsrCreateID)
           );

            return ObjContext.Translate<int>(reader).FirstOrDefault();

        }
        #endregion


        public DataTable LgsOrderPurchaseReport(LgsOrderPurchaseCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsOrderPurchase_R"
                     , SqlHelper.SqlParameter("OrdID", obj.OrdID)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable LgsOrderPurchasePDF(LgsOrderPurchaseCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "SUN_ORDEN_COMPRA"
               , SqlHelper.SqlParameter("DocEntry", obj.DocNumOutput)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable LgsOrderPurchasePDFF(LgsOrderPurchaseCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "SUN_ORDEN_COMPRA_TWO"
               , SqlHelper.SqlParameter("OrdID", obj.OrdID)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public async Task<DataTableAdapter> LgsOrderPurchase_P(DataTableRequest dr)
        {
            LgsOrderPurchaseCE obj = dr.GetFilter<LgsOrderPurchaseCE>();
            var reader = await Task.Run(() =>
                SqlHelper.ExecuteDataReader(this
                , "LgsOrderPurchase_P"
                , SqlHelper.SqlParameter("Length", dr.length)
                , SqlHelper.SqlParameter("Start", dr.start)
                , SqlHelper.SqlParameter("Column", dr.orderColumn)
                , SqlHelper.SqlParameter("Dir", dr.orderDir)
                , SqlHelper.SqlParameter("Search", dr.searchText)
                , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                , SqlHelper.SqlParameter("TypeOrder", obj.TypeOrder)
                , SqlHelper.SqlParameter("OrdStatus", obj.OrdStatus)
                , SqlHelper.SqlParameter("SupID", obj.SupCode)
                //, SqlHelper.SqlParameter("UsrID", obj.UsrCreateID)
                , SqlHelper.SqlParameter("UsrID", obj.UsrID)
           ));

            try
            {
                using (reader)
                {
                    int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
                    reader.NextResult();
                    DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsOrderPurchaseCE>(reader).ToList(), rt);
                    return da;
                }
            }
            finally
            {
                // Asegurarse de cerrar el reader en caso de excepción
                if (reader != null && !reader.IsClosed)
                {
                    reader.Close();
                }
            }

        }
        public DataTableAdapter LgsOrderPurchase_Pending_P(DataTableRequest dr)
        {
            LgsOrderPurchaseCE obj = dr.GetFilter<LgsOrderPurchaseCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsOrderPurchase_Pending_P"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
               , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
               , SqlHelper.SqlParameter("EndDate", obj.EndDate)
               , SqlHelper.SqlParameter("AreID", obj.AreID)
                  , SqlHelper.SqlParameter("TypeOrder", obj.TypeOrder)
                  , SqlHelper.SqlParameter("OrdStatus", obj.OrdStatus)
                  , SqlHelper.SqlParameter("SupID", obj.SupCode)
                   , SqlHelper.SqlParameter("PstID", obj.PstID)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsOrderPurchaseCE>(reader).ToList(), rt);
            return da;
        }

        public List<LgsOrderPurchase_LW> LgsOrderPurchase_LW(int UsrID, int requestID)
        {
            var reader = SqlHelper.ExecuteDataReader(this, 
                "LgsOrderPurchase_LW", 
                SqlHelper.SqlParameter("UsrID", UsrID), 
                SqlHelper.SqlParameter("requestID", requestID));
            List<LgsOrderPurchase_LW> list = ObjContext.Translate<LgsOrderPurchase_LW>(reader).ToList();
            return list;
        }

        public DataTableAdapter LgsOrderPurchase_ApprovalList(DataTableRequest dr)
        {
            LgsOrderPurchaseCE obj = dr.GetFilter<LgsOrderPurchaseCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsOrderPurchase_ApprovalList"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
               , SqlHelper.SqlParameter("UsrID", obj.UsrID)
               , SqlHelper.SqlParameter("SupCode", obj.SupCode)
               , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
               , SqlHelper.SqlParameter("EndDate", obj.EndDate)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsOrderPurchaseCE>(reader).ToList(), rt);
            return da;
        }

        public void Lgs_OrderPurchase_SetStatus(LgsOrderPurchaseCE ord)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsOrderPurchase_SetStatus"
               , SqlHelper.SqlParameter("OrdID", ord.OrdID)
                , SqlHelper.SqlParameter("OrdStatus", ord.OrdStatus)
                , SqlHelper.SqlParameter("UsrUpdateID", ord.UsrUpdateID)
           );


        }
        public LgsOrderPurchaseCE Lgs_OrderPurchase_ByID(LgsOrderPurchaseCE dr)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(this
                   , "LgsOrderPurchase_S"
                   , SqlHelper.SqlParameter("OrdID", dr.OrdID)
                );
                //Orden
                LgsOrderPurchaseCE r;
                r = ObjContext.Translate<LgsOrderPurchaseCE>(reader).FirstOrDefault();
                if (r != null) // Validar que el objeto no sea nulo
                {
                    // Detalle
                    if (reader.NextResult() && reader.HasRows)
                    {
                        r.Detail = ObjContext.Translate<LgsOrderPurchaseDetailCE>(reader).ToList();
                    }

                    // Aprobación pendiente
                    if (reader.NextResult() && reader.HasRows)
                    {
                        r.Transaction = ObjContext.Translate<SecApprovalTransactionCE>(reader).FirstOrDefault();
                    }

                    if (r.Transaction != null)
                    {
                        //USUARIOS DE APROBACION
                        reader.NextResult();
                        r.Transaction.UsersApproved = ObjContext.Translate<SecUserCE>(reader).ToList();
                    }

                    return r;
                }
                else
                {
                    throw new ApplicationException("Error al obtener la orden de compra. PUEDE SER PROBLEMA CON SAP");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al obtener la orden de compra.", ex);
            }
        }

        public LgsOrderPurchaseCE LgsOrderPurchase_ByOrdID(LgsOrderPurchase dr)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(this
                   , "LgsOrderPurchase_ByOrdID"
                   , SqlHelper.SqlParameter("OrdID", dr.OrdID)
                );
                LgsOrderPurchaseCE r;
                r = ObjContext.Translate<LgsOrderPurchaseCE>(reader).FirstOrDefault();
                if (r != null)
                {
                    // Detalle
                    if (reader.NextResult() && reader.HasRows)
                    {
                        r.Detail = ObjContext.Translate<LgsOrderPurchaseDetailCE>(reader).ToList();
                    }

                    return r;
                }
                else
                {
                    throw new ApplicationException("Error al obtener la orden de compra. PUEDE SER PROBLEMA CON SAP");
                }

            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al obtener la orden de compra.", ex);
            }
        }

        public LgsRequirementDetail LgsRequirementDetail_GetById (int derID)
        {
            try
            {
                LgsRequirementDetail r = null;
                using (var reader = SqlHelper.ExecuteDataReader(this
                   , "LgsRequirementDetail_GetById"
                   , SqlHelper.SqlParameter("DerID", derID)
                ))
                {
                    r = ObjContext.Translate<LgsRequirementDetail>(reader).FirstOrDefault();
                }
                
                if (r != null)
                {
                    return r;
                }
                else
                {
                    throw new ApplicationException("Error al obtener el detalle del requerimiento.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al obtener el detalle del requerimiento.", ex);
            }
        }

        public void LgsOrderPurchase_UpdateDetailsAndMovements(int ordID, byte? typeOrder, int requestID)
        {
            try
            {
                SqlHelper.ExecuteDataReader(this
                    , "sp_LgsOrderPurchase_UpdateDetailsAndMovements"
                    , SqlHelper.SqlParameter("OrdID", ordID)
                    , SqlHelper.SqlParameter("TypeOrder", typeOrder)
                    , SqlHelper.SqlParameter("RequestID", requestID)
                );
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al actualizar detalles y movimientos de la orden de compra.", ex);
            }
        }

        public int Lgs_OrderPurchase_VerifyApproved(LgsOrderPurchase obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "Lgs_OrderPurchase_VerifyApproved"
                    , SqlHelper.SqlParameter("OrdID", obj.OrdID)
                    , SqlHelper.SqlParameter("OrdDocumentNumber", obj.OrdDocumentNumber)
                );

            int r = ObjContext.Translate<int>(reader).FirstOrDefault();

            return r;
        }

        public void LgsOrderPurchaseDetail_UpdateAccount(LgsOrderPurchaseDetailCE obj)
        {
            SqlHelper.ExecuteDataReader(this
               , "LgsOrderPurchaseDetail_UpdateAccount"
               , SqlHelper.SqlParameter("OddID", obj.OddID)
               , SqlHelper.SqlParameter("OddAccount", obj.OddAccount)
           );
        }
    }
}
