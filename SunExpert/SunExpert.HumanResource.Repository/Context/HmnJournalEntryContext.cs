using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnJournalEntryCEByPagination(DataTableRequest dt, HmnJournalEntryCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnJournalEntryCE_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("JdtStatus", obj.JdtStatus)

           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnJournalEntryCE> list = ObjContext.Translate<HmnJournalEntryCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public HmnJournalEntryCE HmnJournalEntryCERecord(HmnJournalEntryCE obj)
        {
            HmnJournalEntryCE jdt;

            var reader = SqlHelper.ExecuteDataReader(this, "HmnJournalEntryCE_S", SqlHelper.SqlParameter("JdtNum", obj.JdtNum));

            jdt = ObjContext.Translate<HmnJournalEntryCE>(reader).FirstOrDefault();
            reader.NextResult();
            if (jdt != null)
                jdt.HmnJournalEntriesDetail = ObjContext.Translate<HmnJournalEntryDetailCE>(reader).ToList();

            return jdt;
        }
        public List<HmnJournalEntryCE> HmnJournalEntryCEListLoad()
        {
            List<HmnJournalEntryCE> jdt;
            List<HmnJournalEntryDetailCE> list;

            var reader = SqlHelper.ExecuteDataReader(this, "HmnJournalEntryCE_ListLoad");

            jdt = ObjContext.Translate<HmnJournalEntryCE>(reader).ToList();
            reader.NextResult();
            if (jdt != null)
            {
                list = ObjContext.Translate<HmnJournalEntryDetailCE>(reader).ToList();
                jdt.All(j =>
                {
                    j.HmnJournalEntriesDetail = list.Where(x => x.JdtNum == j.JdtNum).ToList();
                    return true;
                });
            }

            return jdt;
        }
        public void HmnJournalEntryCEUpdate(HmnJournalEntryCE obj)
        {
            SqlHelper.ExecuteSqlCommand(this, "HmnJournalEntryCE_U",
                SqlHelper.SqlParameter("JdtNum", obj.JdtNum)
                , SqlHelper.SqlParameter("Memo", obj.Memo)
                , SqlHelper.SqlParameter("TransID", obj.TransID)
                , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
                , SqlHelper.SqlParameter("JdtStatus", obj.JdtStatus)
                );
        }

        public int HmnJournalGetSerie(string yyMM)
        {
            int serie = 0;

            using (var reader = SqlHelper.ExecuteDataReader(this, "HmnJournalGetSerie",
                SqlHelper.SqlParameter("YYMM", yyMM)))
            {
                if (reader.Read())
                {
                    serie = reader["Series"] != DBNull.Value ? Convert.ToInt32(reader["Series"]) : 0;
                }
            }

            return serie;
        }


    }
}
