using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {
        public DataTableAdapter LgsSupplier_P(DataTableRequest dr)
        {

            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsSupplier_P"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
           );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<SupplierCE>(reader).ToList(), rt);
            return da;
        }

        public List<SupplierContactCE> LgsSupplierContact_L(String SupID)
        {

            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsSupplierContact_L"
               , SqlHelper.SqlParameter("SupID", SupID)
           );
            List<SupplierContactCE> list = ObjContext.Translate<SupplierContactCE>(reader).ToList();
            return list;
        }
        public List<SupplierCE> LgsSupplier_search(String search)
        {

            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsSupplier_Search"
               , SqlHelper.SqlParameter("search", search)
           );
            List<SupplierCE> list = ObjContext.Translate<SupplierCE>(reader).ToList();
            return list;
        }

        #region Filtro Dinamico de Supplier - Leyner
        public List<SupplierCE> LgsSupplier_ByRuc(LgsSupplierFilter flt)
        {

            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsSupplier_ByRuc"
               , SqlHelper.SqlParameter("search", flt.Search)
               , SqlHelper.SqlParameter("Code", flt.Code)
               , SqlHelper.SqlParameter("TypeFilter", flt.TypeFilter)
           );
            List<SupplierCE> list = ObjContext.Translate<SupplierCE>(reader).ToList();
            return list;
        }
        #endregion
    }
}
