using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {
        public DataTableAdapter LgsQuotation_P(DataTableRequest dtr)
        {
            LgsQuotationFilter obj = dtr.GetFilter<LgsQuotationFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "LgsQuotation_P"
                     , SqlHelper.SqlParameter("Length", dtr.length)
                     , SqlHelper.SqlParameter("Start", dtr.start)
                     , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                     , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                     , SqlHelper.SqlParameter("Search", dtr.searchText)
                     , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                     , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                     , SqlHelper.SqlParameter("AreID", obj.AreID)
                     , SqlHelper.SqlParameter("QttStatus", obj.QttStatus)
                     , SqlHelper.SqlParameter("UsrID", obj.UsrID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<LgsQuotationCE> list = ObjContext.Translate<LgsQuotationCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
        public LgsQuotationCE LgsQuotation_ByID(LgsQuotationCE dr)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(this
                   , "LgsQuotation_ByID"
                   , SqlHelper.SqlParameter("QttID", dr.QttID)
                );

                //Cotización
                LgsQuotationCE r;
                r = ObjContext.Translate<LgsQuotationCE>(reader).FirstOrDefault();

                if (r != null)
                {
                    // Proveedores
                    if (reader.NextResult() && reader.HasRows)
                    {
                        r.Supplier = ObjContext.Translate<LgsQuotationSupplierCE>(reader).ToList();

                        // Crear diccionario para acceso rápido
                        var supplierDict = r.Supplier.ToDictionary(s => s.QtsID);

                        // Detalles (Detail)
                        if (reader.NextResult() && reader.HasRows)
                        {
                            var details = ObjContext.Translate<LgsQuotationDetailCE>(reader);

                            foreach (var detail in details)
                            {
                                if (supplierDict.TryGetValue(detail.QtsID, out var supplier))
                                {
                                    if (supplier.Detail == null)
                                        supplier.Detail = new List<LgsQuotationDetailCE>();

                                    supplier.Detail.Add(detail);
                                }
                            }
                        }

                        // Detalles agrupados (DetailGroup)
                        if (reader.NextResult() && reader.HasRows)
                        {
                            var detailGroups = ObjContext.Translate<LgsQuotationDetailGroupCE>(reader);

                            foreach (var detailGroup in detailGroups)
                            {
                                if (supplierDict.TryGetValue(detailGroup.QtsID, out var supplier))
                                {
                                    if (supplier.DetailGroup == null)
                                        supplier.DetailGroup = new List<LgsQuotationDetailGroupCE>();

                                    supplier.DetailGroup.Add(detailGroup);
                                }
                            }
                        }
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
        public string LgsQuotation_getEmailSupplier(string SupCode)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(this
                   , "LgsQuotation_getEmailSupplier"
                   , SqlHelper.SqlParameter("SupCode", SupCode)
                );

                if (reader != null && reader.Read())
                {
                    if (!reader.IsDBNull(0))
                        return reader.GetString(0);
                }

                return string.Empty;
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }
        public LgsUserSupplierCE LgsQuotation_getUser(string ruc)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "LgsQuotation_getUser"
                    , SqlHelper.SqlParameter("ruc", ruc)
                );

            return ObjContext.Translate<LgsUserSupplierCE>(reader).FirstOrDefault();
        }

        public LgsUserSupplierCE LgsQuotation_Invite(LgsUserSupplierCE usr)
        {
            try
            {
                SqlHelper.ExecuteDataReader(
                    this, "LgsQuotation_Invite",
                    SqlHelper.SqlParameter("UsrUsername", usr.UsrUsername),
                    SqlHelper.SqlParameter("UsrEmail", usr.UsrEmail),
                    SqlHelper.SqlParameter("ProviderId", usr.ProviderId),
                    SqlHelper.SqlParameter("ProviderName", usr.ProviderName),
                    SqlHelper.SqlParameter("UsrInviteToken", usr.UsrInviteToken),
                    SqlHelper.SqlParameter("UsrInviteTokenExpiration", usr.UsrInviteTokenExpiration),
                    SqlHelper.SqlParameter("CreatedBy", usr.CreatedBy)
                );

                return usr;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al invitar al proveedor.", ex);
            }
        }
    }
}
