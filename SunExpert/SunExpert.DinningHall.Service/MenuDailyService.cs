using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR.Client;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.RepositoryInterface.UoW;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Service
{
    public partial class DinningHallService
    {
        public DataTableAdapter DghMenuDailyPagination(DataTableRequest dtr, MenuDailyCE obj)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.DghMenuDailyPagination(dtr, obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public DataTable DghMenuDailyReport(MenuDailyCE obj)
        {
            DataTable dta = new DataTable();
            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.DghMenuDailyReport(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public List<MenuDailyCE> MenuDailyListHigherNow()
        {
            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MenuDailyListHigherNow();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public MenuDailyCE MenuDailyByID(int MndID)
        {
            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MenuDailyByID(MndID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public List<MenuDailyCE> MenuDailyApproval(MenuDailyCE obj)
        {
            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MenuDailyApproval(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTableAdapter DghMenuNoDailyByDate(DataTableRequest dtr, MenuDailyCE obj)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.DghMenuNoDailyByDate(dtr, obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

        public void InitializeSqlDependency()
        {
            try { SqlDependency.Start(SunExpertConnection.GetConnectionApp()); }
            catch { }

        }

        public async Task MenuDailyDependency()
        {
            using (SqlConnection cn = new SqlConnection(SunExpertConnection.GetConnectionApp()))
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand("select MndReserve,MndExtra,MndUnplanned,MndReserveConfirmate,MndExtraConfirmate,MndUnplannedConfirmate from dbo.DghMenuDaily where SecStatus=1", cn))
                {
                    //   cmd.CommandType = CommandType.StoredProcedure;
                    //  cmd.Notification = null;
                    SqlDependency sqlDependency = new SqlDependency(cmd);
                    sqlDependency.OnChange += new OnChangeEventHandler(OnDependencyChanger);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        System.Diagnostics.Debug.WriteLine("READER");
                    }
                }
                cn.Close();
            }
        }
        public void OnDependencyChanger(object sender, SqlNotificationEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("CHANGE");
            UpdateReserve();
            MenuDailyDependency();
        }
        public void UpdateReserve()
        {
            var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
            var hub = connection.CreateHubProxy("notification");
            connection.Start().Wait();
            using (IDinningHallUoW uow = GetUoWInstance())
            {
                hub.Invoke("Send", "sds", uow.DinningHallRepository.MenuDailyListHigherNow());
            }


        }
        public int DghMenuDailySave(MenuDaily obj, int usr)
        {


            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.MndID == 0)
                    {
                        obj.UsrCreateID = usr;
                        uow.Add<MenuDaily>(obj);
                        uow.SaveChangesTransaction();
                    }
                    else
                    {
                        obj.UsrUpdateID = usr;
                        uow.Attach<MenuDaily>(obj);
                        uow.SaveChangesTransaction();
                    }
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return obj.MndID;
        }
    }
}
