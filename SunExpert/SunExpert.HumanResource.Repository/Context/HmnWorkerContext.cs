using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Filter;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public List<HmnWorkerCE> HmnWorkerCEByList(string workername, byte typepayroll)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnWorkerCE_S"
               , SqlHelper.SqlParameter("WorkerValue", workername)
               , SqlHelper.SqlParameter("TypePayroll", typepayroll)
           );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnWorkerCE> list = ObjContext.Translate<HmnWorkerCE>(reader).ToList();

            return list;
        }
        public List<HmnWorkerCE> HmnWorkerCEBirthdayTodayMail(HmnWorkerCE obj)
        {
            List<HmnWorkerCE> list = new List<HmnWorkerCE>();

            var reader = SqlHelper.ExecuteDataReader(this
              , "HmnWorkerCE_BirthdayTodayMail"//New
              , SqlHelper.SqlParameter("Date", obj.NtpBirthDate)
          );

            list = ObjContext.Translate<HmnWorkerCE>(reader).ToList();

            return list;
        }

        public List<string> HmnWorkerCE_BirthdayEmailsToPstID(int PstID,int WkrID)
        {
            List<string> list = new List<string>();

            try
            {
                var reader = SqlHelper.ExecuteDataReader(this
              , "HmnWorkerCE_BirthdayEmailsToPstID"
              , SqlHelper.SqlParameter("PstID", PstID)
              , SqlHelper.SqlParameter("WkrID", WkrID)
          );

                list = ObjContext.Translate<string>(reader).ToList();
            }catch(Exception ex)
            {
                Console.WriteLine("xd");
                LogHelper.Log(LogTarget.File, ex);
            }

            return list;
        }

        public DataTable HmnWorkerCEEmployeeBirthday(HmnWorkerCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnWorkerCE_EmployeeBirthday"
                , SqlHelper.SqlParameter("Date", obj.NtpBirthDate)
           );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTableAdapter HmnWorkerByPagination(DataTableRequest dt)
        {
            HmnWorkerFilter obj = dt.GetFilter<HmnWorkerFilter>();
            //transformar obj.NoAssigned en tinyint
            var NoAssigned = obj.NoAssigned ? 1 : 0;
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnWorkerCE_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("CtrStatus", obj.CtrStatus)
               , SqlHelper.SqlParameter("AreID", obj.AreID)
               , SqlHelper.SqlParameter("NoAssigned", NoAssigned)
               , SqlHelper.SqlParameter("BieID", obj.BieID)
               , SqlHelper.SqlParameter("CmpID", obj.CmpID)
               , SqlHelper.SqlParameter("TypePayroll", obj.TypePayroll)
               , SqlHelper.SqlParameter("GngID", obj.GngID)
               , SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnAdmonitionCE> list = ObjContext.Translate<HmnAdmonitionCE>(reader).ToList();

            // leer los BiometricEquipments 
            foreach (var item in list)
            {
                var reader2 = SqlHelper.ExecuteDataReader(this
                    , "HmnBiometricEquipment_BiometricForWkr"
                    , SqlHelper.SqlParameter("WkrID", item.WkrID)
                );
                item.BiometricEquipments = ObjContext.Translate<HmnBiometricEquipment>(reader2).ToList();
            }

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public HmnWorkertCE HmnWorkertByNtpID(int NtpID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnWorkertByNtpID"
                , SqlHelper.SqlParameter("NtpID", NtpID)
            );

            HmnWorkertCE r = ObjContext.Translate<HmnWorkertCE>(reader).FirstOrDefault();

            return r;
        }

        public string BankAccountCorrelative()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnBankAccount_Correlative");
            if (reader.Read())
            {
                return reader[0]?.ToString();
            }

            return null;
        }

        public bool HmnBiometricEquipment_HmnBiometricEquipmentByIP(string ip, int UsrConnect, bool isConnect)
        {
            var outputParam = SqlHelper.SqlParameter("Result", SqlDbType.Bit);
            outputParam.Direction = ParameterDirection.Output;
            int? userConect = isConnect ? UsrConnect : (int?)null;
            // Ejecutar el procedimiento almacenado
            SqlHelper.ExecuteDataReader(this,
                "HmnBiometricEquipment_HmnBiometricEquipmentByIP",
                SqlHelper.SqlParameter("BieIp", ip),
                SqlHelper.SqlParameter("UsrConnect", userConect),
                outputParam // Pasar el parámetro de salida
            );

            // Leer el valor de la variable de salida
            bool result = Convert.ToBoolean(outputParam.Value);
            return result;
        }

        #region HmnWorkerCE_DetailByWkrID
        public HmnAdmonitionCE HmnWorkerCE_DetailByWkrID(int WkrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnWorkerCE_DetailByWkrID"
                , SqlHelper.SqlParameter("WkrID", WkrID)
            );
            HmnAdmonitionCE r = ObjContext.Translate<HmnAdmonitionCE>(reader).FirstOrDefault();
            return r;
        }
        #endregion

        #region HmnWorkerCE_DetailByNtpID
        public HmnAdmonitionCE HmnWorkerCE_DetailByNtpID(int NtpID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnWorkerCE_DetailByNtpID"
                , SqlHelper.SqlParameter("NtpID", NtpID)
            );
            HmnAdmonitionCE r = ObjContext.Translate<HmnAdmonitionCE>(reader).FirstOrDefault();
            return r;
        }
        #endregion

        #region HmnWorkerCE_ScheduleByWkrID
        public HmnScheduleWorkerDetailCE HmnWorkerCE_ScheduleByWkrID(int WkrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnWorkerCE_ScheduleByWkrID"
                , SqlHelper.SqlParameter("WkrID", WkrID)
            );
            HmnScheduleWorkerDetailCE r = ObjContext.Translate<HmnScheduleWorkerDetailCE>(reader).FirstOrDefault();
            return r;
        }
        #endregion
    }
}
