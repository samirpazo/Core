using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzCtnPermissionsPersonByGroup_P(DataTableRequest dt)
        {
            FrzCtnPermissionsPersonByGroupCE usr = dt.GetFilter<FrzCtnPermissionsPersonByGroupCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzCtnPermissionsPersonByGroup_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("PpgDate", usr.PpgDate)
                , SqlHelper.SqlParameter("PpgMotive", usr.PpgMotive)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzCtnPermissionsPersonByGroupCE> list = ObjContext.Translate<FrzCtnPermissionsPersonByGroupCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<FrzCtnPermissionsPersonByGroupCE> FrzCtnGroupsInProduction_L(FrzCtnPermissionsPersonByGroupCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnGroupsInProduction_L"
               //, SqlHelper.SqlParameter("categoriaID", obj.PdcID)
               );

            return ObjContext.Translate<FrzCtnPermissionsPersonByGroupCE>(reader).ToList();
        }


        public List<FrzCtnPermissionsPersonByGroupCE> FrzCtnPermissionsPersonByGroup_List(FrzCtnPermissionsPersonByGroup dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzCtnPermissionsPersonByGroup_List"
                , SqlHelper.SqlParameter("CttID", dt.CttID)
                , SqlHelper.SqlParameter("ClpID", dt.ClpID)

            );

            List<FrzCtnPermissionsPersonByGroupCE> list = ObjContext.Translate<FrzCtnPermissionsPersonByGroupCE>(reader).ToList();
            return list;
        }


        public void FrzCtnPermissionsPersonByGroupMobile_Save(FrzCtnPermissionsPersonByGroupSaveMobile usr)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzCtnPermissionsPersonByGroupMobile_I_U",
                    SqlHelper.SqlParameter("PrsID", usr.PrsID),
                    SqlHelper.SqlParameter("PermissionType", usr.PermissionType),
                    SqlHelper.SqlParameter("PpgHour", usr.PpgHour),
                    SqlHelper.SqlParameter("PpgMotive", usr.PpgMotive),
                    SqlHelper.SqlParameter("SecStatus", usr.SecStatus),
                    SqlHelper.SqlParameter("UsrID", usr.UsrID)
                );

                // Solo cerramos reader, no necesitamos leer datos
                reader.Close();
            }
            catch (SqlException ex)
            {
                // Captura el RAISERROR
                Console.WriteLine("Error del SP: " + ex.Message);
                throw;
            }
        }

        public List<FrzCtnPermissionsRankingCE> FrzCtnPermissionsPersonByGroup_Ranking(FrzCtnPermissionsRankingFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzCtnPermissionsPersonByGroup_Ranking",
                SqlHelper.SqlParameter("DateFrom",  filter.DateFrom),
                SqlHelper.SqlParameter("DateTo",    filter.DateTo),
                SqlHelper.SqlParameter("PpgMotive", (object)filter.PpgMotive ?? DBNull.Value)
            );

            return ObjContext.Translate<FrzCtnPermissionsRankingCE>(reader).ToList();
        }

    }
}
