using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
        public bool HmnAgreementMovemt_Edit(HmnAgreementMovemts ams)
        {

            var dr = SqlHelper.ExecuteDataReader(this
               , "HmnAgreementMovemts_Edit",
                SqlHelper.SqlParameter("@AmsID", ams.AmsID),
                SqlHelper.SqlParameter("@AmsChildrenQuantity", (object)ams.AmsChildrenQuantity ?? DBNull.Value),
                SqlHelper.SqlParameter("@AgtID", (object)ams.AgtID ?? DBNull.Value),
                SqlHelper.SqlParameter("@TypeAms", (object)ams.TypeAms ?? DBNull.Value),
                SqlHelper.SqlParameter("@AmsBeginDate", (object)ams.AmsBeginDate ?? DBNull.Value),
                SqlHelper.SqlParameter("@AmsEndDate", (object)ams.AmsEndDate ?? DBNull.Value),
                SqlHelper.SqlParameter("@AmsTerminationDate", (object)ams.AmsTerminationDate ?? DBNull.Value),
                SqlHelper.SqlParameter("@AmsMaximunDay", (object)ams.AmsMaximunDay ?? DBNull.Value),
                SqlHelper.SqlParameter("@AmsSalary", (object)ams.AmsSalary ?? DBNull.Value),
                SqlHelper.SqlParameter("@AmsAdmissionDate", (object)ams.AmsAdmissionDate ?? DBNull.Value),
                SqlHelper.SqlParameter("@AmsStatus", (object)ams.AmsStatus ?? DBNull.Value),
                SqlHelper.SqlParameter("@WkrID", (object)ams.WkrID ?? DBNull.Value),
                SqlHelper.SqlParameter("@TypePayroll", (object)ams.TypePayroll ?? DBNull.Value),
                SqlHelper.SqlParameter("@AreID", (object)ams.AreID ?? DBNull.Value),
                SqlHelper.SqlParameter("@CceID", (object)ams.CceID ?? DBNull.Value),
                SqlHelper.SqlParameter("@TypeCategory", (object)ams.TypeCategory ?? DBNull.Value),
                SqlHelper.SqlParameter("@CmpID", (object)ams.CmpID ?? DBNull.Value),
                SqlHelper.SqlParameter("@GngID", (object)ams.GngID ?? DBNull.Value),
                SqlHelper.SqlParameter("@BslID", (object)ams.BslID ?? DBNull.Value),
                SqlHelper.SqlParameter("@TypeSituation", (object)ams.TypeSituation ?? DBNull.Value),
                SqlHelper.SqlParameter("@TypeSpecialSituation", (object)ams.TypeSpecialSituation ?? DBNull.Value),
                SqlHelper.SqlParameter("@TypeCivilStatus", (object)ams.TypeCivilStatus ?? DBNull.Value),
                SqlHelper.SqlParameter("@TypeWorker", (object)ams.TypeWorker ?? DBNull.Value),
                SqlHelper.SqlParameter("@TypeLaborRegime", (object)ams.TypeLaborRegime ?? DBNull.Value),
                SqlHelper.SqlParameter("@TypeOccupationalCategory", (object)ams.TypeOccupationalCategory ?? DBNull.Value),
                SqlHelper.SqlParameter("@LveID", (object)ams.LveID ?? DBNull.Value),
                SqlHelper.SqlParameter("@PstID", (object)ams.PstID ?? DBNull.Value),
                SqlHelper.SqlParameter("@PrnID", (object)ams.PrnID ?? DBNull.Value),
                SqlHelper.SqlParameter("@TypeContract", (object)ams.TypeContract ?? DBNull.Value),
                SqlHelper.SqlParameter("@TypeTermination", (object)ams.TypeTermination ?? DBNull.Value),
                SqlHelper.SqlParameter("@AmsRenovation", (object)ams.AmsRenovation ?? DBNull.Value),
                SqlHelper.SqlParameter("@RqpID", (object)ams.RqpID ?? DBNull.Value),
                SqlHelper.SqlParameter("@AmsMonthsProbation", (object)ams.AmsMonthsProbation ?? DBNull.Value),
                SqlHelper.SqlParameter("@AmsServiceDescription", (object)ams.AmsServiceDescription ?? DBNull.Value),
                SqlHelper.SqlParameter("@TypeTurno", (object)ams.TypeTurno ?? DBNull.Value),
                SqlHelper.SqlParameter("@SecStatus", (object)ams.SecStatus ?? DBNull.Value),
                SqlHelper.SqlParameter("@AmsStartDateMovement", (object)ams.AmsStartDateMovement ?? DBNull.Value),
                SqlHelper.SqlParameter("@AmsEndDateMovement", (object)ams.AmsEndDateMovement ?? DBNull.Value),
                SqlHelper.SqlParameter("@UsrCreateID", (object)ams.UsrCreateID ?? DBNull.Value),
                SqlHelper.SqlParameter("@UsrUpdateID", (object)ams.UsrUpdateID ?? DBNull.Value)
            );

            bool rt = true;
            //transformar a booleano el resultado
            //bool rt = ObjContext.Translate<bool>(reader).FirstOrDefault();

            return rt;

        }

    }
}



