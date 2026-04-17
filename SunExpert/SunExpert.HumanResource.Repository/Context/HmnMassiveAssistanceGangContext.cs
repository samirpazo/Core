using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnMassiveAssistanceGang_P(DataTableRequest dt)
        {
            HmnMassiveAssistanceGangFilter obj = dt.GetFilter<HmnMassiveAssistanceGangFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMassiveAssistanceGang_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            , SqlHelper.SqlParameter("GngID", obj.GngID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnMassiveAssistanceGangCE> list = ObjContext.Translate<HmnMassiveAssistanceGangCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }

        //public List<HmnMassiveAssistanceGangCE> HmnMassiveAssistanceGang_L(HmnMassiveAssistanceGangCE obj)
        //{
        //    var reader = SqlHelper.ExecuteDataReader(this
        //        , "HmnMassiveAssistanceGang_L",
        //             SqlHelper.SqlParameter("GngID", obj.GngID)
        //             , SqlHelper.SqlParameter("Search", obj.Search)
        //        );

        //    List<HmnMassiveAssistanceGangCE> list = ObjContext.Translate<HmnMassiveAssistanceGangCE>(reader).ToList();

        //    bool showEverybody = obj.Everybody.HasValue && obj.Everybody.Value == 1;

        //    if (showEverybody)
        //    {
        //        foreach (var worker in list)
        //        {
        //            if (worker.WkrID.HasValue || worker.PrsID.HasValue)
        //            {
        //                var markingReader = SqlHelper.ExecuteDataReader(this
        //                    , "HmnMassiveAssistanceGang_GetByWorker",
        //                    SqlHelper.SqlParameter("WkrID", worker.WkrID),
        //                    SqlHelper.SqlParameter("PrsID", worker.PrsID),
        //                    SqlHelper.SqlParameter("MarkingDate", obj.BeginDate)
        //                );

        //                worker.Markings = ObjContext.Translate<HmnMarkingCE>(markingReader).ToList();
        //            }
        //        }

        //        return list;
        //    }
        //    else
        //    {
        //        List<HmnMassiveAssistanceGangCE> filteredList = new List<HmnMassiveAssistanceGangCE>();

        //        foreach (var worker in list)
        //        {
        //            if (worker.WkrID.HasValue || worker.PrsID.HasValue)
        //            {
        //                var markingReader = SqlHelper.ExecuteDataReader(this
        //                    , "HmnMassiveAssistanceGang_GetByWorker",
        //                    SqlHelper.SqlParameter("WkrID", worker.WkrID),
        //                    SqlHelper.SqlParameter("PrsID", worker.PrsID),
        //                    SqlHelper.SqlParameter("MarkingDate", obj.BeginDate)
        //                );

        //                worker.Markings = ObjContext.Translate<HmnMarkingCE>(markingReader).ToList();

        //                bool hasType1 = worker.Markings.Any(m => m.MrkTypeStatusMarking == 1);
        //                bool hasType2 = worker.Markings.Any(m => m.MrkTypeStatusMarking == 2);

        //                if (!(hasType1 && hasType2))
        //                {
        //                    filteredList.Add(worker);
        //                }
        //            }
        //            else
        //            {
        //                filteredList.Add(worker);
        //            }
        //        }

        //        return filteredList;
        //    }
        //}

        public List<HmnMassiveAssistanceGangCE> HmnMassiveAssistanceGang_L(HmnMassiveAssistanceGangCE obj)
        {
            // Una sola consulta que trae trabajadores y marcaciones
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMassiveAssistanceGang_LWithMarkings",
                     SqlHelper.SqlParameter("GngID", obj.GngID),
                     SqlHelper.SqlParameter("Search", obj.Search),
                     SqlHelper.SqlParameter("MarkingDate", obj.BeginDate),
                     SqlHelper.SqlParameter("Everybody", obj.Everybody ?? 0),
                     SqlHelper.SqlParameter("AreID", obj.AreID ?? 0)
                );

            var rawData = ObjContext.Translate<HmnMassiveAssistanceGangWithMarkingsCE>(reader).ToList();

            // Agrupar por trabajador y crear la estructura final
            var result = rawData
                .GroupBy(x => new {
                    x.AgtID,
                    x.WkrID,
                    x.PrsID,
                    x.NtpID,
                    x.AreID,
                    x.GngID,
                    x.NtpFullName,
                    x.PrsDocumentNumber,
                    x.AreName,
                    x.GngName,
                    x.AgtBeginDate,
                    x.SecStatus,
                    x.UsrCreateID
                })
                .Select(group => new HmnMassiveAssistanceGangCE
                {
                    AgtID = group.Key.AgtID,
                    AreID = group.Key.AreID,
                    NtpID = group.Key.NtpID,
                    PrsID = group.Key.PrsID,
                    WkrID = group.Key.WkrID,
                    AreName = group.Key.AreName,
                    GngName = group.Key.GngName,
                    NtpFullName = group.Key.NtpFullName,
                    PrsDocumentNumber = group.Key.PrsDocumentNumber,
                    AgtBeginDate = group.Key.AgtBeginDate,
                    SecStatus = group.Key.SecStatus,
                    UsrCreateID = group.Key.UsrCreateID,
                    GngID = group.Key.GngID,

                    // Crear la lista de marcaciones
                    Markings = group
                        .Where(x => x.MrkID.HasValue) // Solo incluir si hay marcación
                        .Select(x => new HmnMarkingCE
                        {
                            MrkID = x.MrkID,
                            MrkMarking = x.MrkMarking,
                            MrkIncidence = x.MrkIncidence,
                            MrkObservation = x.MrkObservation,
                            StatusMarkingName = x.StatusMarkingName,
                            SecStatus = x.MrkSecStatus,
                            WkrID = x.WkrID,
                            PrsID = x.PrsID,
                            NtpID = x.NtpID
                        })
                        .ToList()
                })
                .ToList();

            return result;
        }
    }
}
