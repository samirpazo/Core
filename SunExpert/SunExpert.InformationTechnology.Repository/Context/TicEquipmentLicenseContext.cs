using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {

        #region Paginacion
        public DataTableAdapter TicEquipmentLicense_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<TicEquipmentLicenseFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicEquipmentLicense_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", filter.Search)
                , SqlHelper.SqlParameter("TelEdition", filter.TelEdition)
                , SqlHelper.SqlParameter("TelAcquisition", filter.TelAcquisition)
                , SqlHelper.SqlParameter("TelCycle", filter.TelCycle)
                , SqlHelper.SqlParameter("BeginDate", filter.BeginDate)
                , SqlHelper.SqlParameter("EndDate", filter.EndDate)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicEquipmentLicenseCE> list = ObjContext.Translate<TicEquipmentLicenseCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        public List<TicLicenseHistoryCE> TicLicenseHistoryCE_L(TicEquipmentLicenseFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicLicenseHistoryCE_L"
                , SqlHelper.SqlParameter("TelID", flt.TelID)
                , SqlHelper.SqlParameter("CgeID", flt.CgeID)
                );

            List<TicLicenseHistoryCE> list = ObjContext.Translate<TicLicenseHistoryCE>(reader).ToList();
            return list;
        }

        public List<TicLicenceAvailableCE> TicLicenceAvailableCE(TicEquipmentLicenseFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicEquipmentLicense_L"
                , SqlHelper.SqlParameter("Search", flt.Search)
                );

            List<TicLicenceAvailableCE> list = ObjContext.Translate<TicLicenceAvailableCE>(reader).ToList();
            return list;
        }

    }
}
