
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR.Client;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Repository
{
    public partial class DinningHallContext
    {

        public async Task MenuDailyDependency()
        {

            //using (SqlConnection cn = (SqlConnection)(this.Database.Connection))
            //{
            SqlDependency.Start(this.Database.Connection.ConnectionString);
            SqlConnection cn = new SqlConnection(this.Database.Connection.ConnectionString);
            cn.Open();
            using (SqlCommand cmd = new SqlCommand("select MndReserve,MndExtra,MndUnplanned from DghMenuDaily where SecStatus=1", cn))
            {
                //     cmd.Notification = null;
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDependency sqlDependency = new SqlDependency(cmd);
                sqlDependency.OnChange += new OnChangeEventHandler(OnDependencyChanger);
                DataTable dt = new DataTable("");
                dt.Load(cmd.ExecuteReader());
            }
            int i = 0;
            //}


        }
        void OnDependencyChanger(object sender, SqlNotificationEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("CHANGE");
            UpdateReserve();
            MenuDailyDependency();
        }
        public void UpdateReserve()
        {
            DateTime now = DateTime.Now.Date;
            var connection = new HubConnection("http://localhost:63130");
            var hub = connection.CreateHubProxy("notification");
            connection.Start().Wait();
            hub.Invoke("Send", "sds", "server");

        }
        public List<MenuDailyCE> MenuDailyApproval(MenuDailyCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMenuDaily_approval"
               , SqlHelper.SqlParameter("MndStatus", obj.MndStatus)
                , SqlHelper.SqlParameter("MndObservation", obj.MndObservation)
                  , SqlHelper.SqlParameter("MndDate", obj.MndDate)
           );
            return null;
        }

        public MenuDailyCE MenuDailyByID(int MndID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMenuDaily_ByID"
               , SqlHelper.SqlParameter("MndID", MndID)
           );
            MenuDailyCE dailyCE = ObjContext.Translate<MenuDailyCE>(reader).FirstOrDefault();
            reader.NextResult();
            if (dailyCE != null)
            {
                dailyCE.details = ObjContext.Translate<MenuDailyDetailCE>(reader).ToList();

            }
            return dailyCE;
        }
        public List<MenuDailyCE> MenuDailyListHigherNow()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMenuDaily_ListHigherNow"

           );
            List<MenuDailyCE> list = ObjContext.Translate<MenuDailyCE>(reader).ToList();
            return list;
        }
        public DataTableAdapter DghMenuDailyPagination(DataTableRequest dtr, MenuDailyCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMenuDaily_P"
               , SqlHelper.SqlParameter("Length", dtr.length)
               , SqlHelper.SqlParameter("Start", dtr.start)
               , SqlHelper.SqlParameter("Column", dtr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dtr.orderDir)
               , SqlHelper.SqlParameter("Search", dtr.searchText)
               , SqlHelper.SqlParameter("MntID", obj.MntID)
               , SqlHelper.SqlParameter("MltID", obj.MltID)
               , SqlHelper.SqlParameter("MndDateBegin", obj.MndDateBegin)
               , SqlHelper.SqlParameter("MndDateEnd", obj.MndDateEnd)
               , SqlHelper.SqlParameter("UsrID", obj.UsrID)
           );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<MenuDailyCE> list = ObjContext.Translate<MenuDailyCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
        public DataTable DghMenuDailyReport(MenuDailyCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMenuDaily_Report"
               , SqlHelper.SqlParameter("MndDateBegin", obj.MndDateBegin)
               , SqlHelper.SqlParameter("MndDateEnd", obj.MndDateEnd)
           );
            DataTable dta = new DataTable();
            dta.Load(reader);
            return dta;
        }
        public DataTableAdapter DghMenuNoDailyByDate(DataTableRequest dtr, MenuDailyCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMenuDailyCE_NoDailyByDate"
               , SqlHelper.SqlParameter("MndDate", obj.MndDate)
           );
            List<MenuDailyCE> list = ObjContext.Translate<MenuDailyCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, 1);
            return dta;
        }

    }
}
