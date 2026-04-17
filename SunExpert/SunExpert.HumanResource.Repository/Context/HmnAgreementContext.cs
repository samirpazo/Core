using System;
using System.Collections.Generic;
using System.Linq;
using iTextSharp.text;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnAgreement_P(DataTableRequest dt)
        {
            var stopwatchTotal = System.Diagnostics.Stopwatch.StartNew();
            System.Diagnostics.Debug.WriteLine($"🕒 [{DateTime.Now:HH:mm:ss:fff}] INICIO TOTAL");

            HmnAgreementFilter obj = dt.GetFilter<HmnAgreementFilter>();

            // Medición: SP
            var stopwatchSP = System.Diagnostics.Stopwatch.StartNew();
            System.Diagnostics.Debug.WriteLine($"🕐 [{DateTime.Now:HH:mm:ss:fff}] INICIO SP");

            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnAgreement_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("AgtBeginDate", obj.AgtBeginDate)   
               , SqlHelper.SqlParameter("AgtEndDate", obj.AgtEndDate)
               , SqlHelper.SqlParameter("TypeOccupationalCategory", obj.TypeOccupationalCategory)
               , SqlHelper.SqlParameter("AreID", obj.AreID)
               , SqlHelper.SqlParameter("AgtStatus", obj.AgtStatus)
               , SqlHelper.SqlParameter("AgtAll", obj.AgtAll)
            );

            stopwatchSP.Stop();
            System.Diagnostics.Debug.WriteLine($"✅ [{DateTime.Now:HH:mm:ss:fff}] FIN SP: {stopwatchSP.ElapsedMilliseconds} ms");

            // Medición: Translate resultados
            var stopwatchTranslate = System.Diagnostics.Stopwatch.StartNew();
            System.Diagnostics.Debug.WriteLine($"🔄 [{DateTime.Now:HH:mm:ss:fff}] INICIO Translate");

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnAgreementPagCE> list = ObjContext.Translate<HmnAgreementPagCE>(reader).ToList();
            //int rt = list.FirstOrDefault()?.RecordTotal ?? 0;

            stopwatchTranslate.Stop();
            System.Diagnostics.Debug.WriteLine($"✅ [{DateTime.Now:HH:mm:ss:fff}] FIN Translate: {stopwatchTranslate.ElapsedMilliseconds} ms");

            // Medición: Construcción de DataTableAdapter
            var stopwatchAdapter = System.Diagnostics.Stopwatch.StartNew();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            stopwatchAdapter.Stop();
            System.Diagnostics.Debug.WriteLine($"📦 [{DateTime.Now:HH:mm:ss:fff}] Tiempo construir DataTableAdapter: {stopwatchAdapter.ElapsedMilliseconds} ms");

            stopwatchTotal.Stop();
            System.Diagnostics.Debug.WriteLine($"⏱️ [{DateTime.Now:HH:mm:ss:fff}] TIEMPO TOTAL: {stopwatchTotal.ElapsedMilliseconds} ms");

            return dta;

        }

        public HmnWorkertCE HmnworkerPersonCE_ByWkrID(int WkrID, int AgtID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnworkerPersonCE_ByWkrID"
                , SqlHelper.SqlParameter("WkrID", WkrID)
                , SqlHelper.SqlParameter("AgtID", AgtID)
            );

            HmnWorkertCE r = ObjContext.Translate<HmnWorkertCE>(reader).FirstOrDefault();

            //TRAE SEGURO 
            reader.NextResult();
            if (r != null)
            {
                r.HealthCE = ObjContext.Translate<HmnHealthCE>(reader).ToList();

                //TRAE PENSIONES
                reader.NextResult();
                r.PensionCE = ObjContext.Translate<HmnPensionCE>(reader).ToList();
                //TRAE CUENTAS BANCARIAS
                reader.NextResult();
                r.BankAccountsCE = ObjContext.Translate<HmnBankAccountCE>(reader).ToList();
                //TRAE CONTRATO
                reader.NextResult();
                r.AgreementCE = ObjContext.Translate<HmnAgreementCE>(reader).FirstOrDefault();
                //TRAE MOVIMIENTO DE CONTRATO
                reader.NextResult();
                r.AgreementCE.AgreementMovemtsCE = ObjContext.Translate<HmnAgreementMovemtsCE>(reader).ToList();

            }

            return r;
        }
        public List<HmnPositionCE> HmnPosition_List(HmnPositionFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
            this,
            "GenPositionDefListByAre",
            SqlHelper.SqlParameter("AreID", obj.AreID),
            SqlHelper.SqlParameter("TypePosition", obj.TypePosition)
            );

            List<HmnPositionCE> list = ObjContext.Translate<HmnPositionCE>(reader).ToList();

            return list;
        }
        public HmnAgreementCE HmnContractByWkrID(int WkrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAgreementByWkrID"
                , SqlHelper.SqlParameter("WkrID", WkrID)
            );

            HmnAgreementCE r = ObjContext.Translate<HmnAgreementCE>(reader).FirstOrDefault();

            return r;
        }
        public List<HmnWorkerFingerprintTemp> HmnWorkerFingerprintTemp_L(string document)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnWorkerFingerprintTemp_L"
                , SqlHelper.SqlParameter("DNI", document)
            );

            List<HmnWorkerFingerprintTemp> r = ObjContext.Translate<HmnWorkerFingerprintTemp>(reader).ToList();
            return r;
        }
        public List<HmnWorkerFingerprint> HmnWorkerFingerprint_List(int NtpID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnWorkerFingerprint_L"
                , SqlHelper.SqlParameter("NtpID", NtpID)
            );

            List<HmnWorkerFingerprint> r = ObjContext.Translate<HmnWorkerFingerprint>(reader).ToList();
            return r;
        }
        public List<HmnAgreementCE> HmnAgreement_PI(int AgtID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAgreement_PI"
                , SqlHelper.SqlParameter("AgtID", AgtID)
            );

            List<HmnAgreementCE> r = ObjContext.Translate<HmnAgreementCE>(reader).ToList();
            return r;
        }
        public HmnUserIPConfig HmnUserIPConfig_L(int UsrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnUserIPConfig_L"
                , SqlHelper.SqlParameter("UsrID", UsrID)
            );

            HmnUserIPConfig r = ObjContext.Translate<HmnUserIPConfig>(reader).FirstOrDefault();
            return r;
        }
    }
}



