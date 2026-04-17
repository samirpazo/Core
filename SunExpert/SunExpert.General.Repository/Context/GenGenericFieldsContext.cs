using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region Search Natural / Juridic Person
        public List<GenGenericFieldsCE> GenGenericSearchNaturalPerson(GenGenericFieldsCE obj)
        {
            List<GenGenericFieldsCE> list = new List<GenGenericFieldsCE>();
            SqlParameter[] parameters = new SqlParameter[] {
                SqlHelper.SqlParameter("GenDescription",obj.GefDescription)
            };

            return list = SqlHelper.ExecuteSqlQuery<GenGenericFieldsCE>(this, "GenGenericType_SearchNaturalPerson", parameters).ToList();
        }
        public List<GenGenericFieldsCE> GenGenericSearchJuridicPerson(GenGenericFieldsCE obj)
        {
            List<GenGenericFieldsCE> list = new List<GenGenericFieldsCE>();
            SqlParameter[] parameters = new SqlParameter[] {
                SqlHelper.SqlParameter("GenDescription",obj.GefDescription)
            };

            return list = SqlHelper.ExecuteSqlQuery<GenGenericFieldsCE>(this, "GenGenericType_SearchJuridicPerson", parameters).ToList();
        }
        #endregion
        #region Type Payroll for user and option
        public List<GenGenericFieldsCE> GenGenericTypeUserPayroll(GenGenericFieldsCE obj)
        {
            List<GenGenericFieldsCE> list = new List<GenGenericFieldsCE>();
            SqlParameter[] parameters = new SqlParameter[] {
                SqlHelper.SqlParameter("UsrID",obj.UsrID)
                ,SqlHelper.SqlParameter("OptID",obj.OptID)
            };

            return list = SqlHelper.ExecuteSqlQuery<GenGenericFieldsCE>(this, "GenGenericType_UserPayrollByOption", parameters).ToList();
        }
        #endregion
        #region Worker
        public List<GenGenericFieldsCE> GenGenericSearchWorkers(GenGenericFieldsCE obj)
        {
            List<GenGenericFieldsCE> list = new List<GenGenericFieldsCE>();
            SqlParameter[] parameters = new SqlParameter[] {
                SqlHelper.SqlParameter("GenDescription",obj.GefDescription)
                ,SqlHelper.SqlParameter("GenlevelID",obj.TypeLevel)
            };

            return list = SqlHelper.ExecuteSqlQuery<GenGenericFieldsCE>(this, "GenGenericType_SearchWorkers", parameters).ToList();
        }
        #endregion
        #region Postulation
        public List<GenGenericFieldsCE> GenGenericTypeSearchPositionPostulation(GenGenericFieldsCE obj)
        {
            List<GenGenericFieldsCE> list = new List<GenGenericFieldsCE>();
            SqlParameter[] parameters = new SqlParameter[] {
                SqlHelper.SqlParameter("GenDescription",obj.GefDescription)
                ,SqlHelper.SqlParameter("CmpID",obj.CmpID)
            };

            return list = SqlHelper.ExecuteSqlQuery<GenGenericFieldsCE>(this, "GenGenericType_SearchPositionPostulation", parameters).ToList();
        }
        #endregion
        #region AccessToPayroll
        public List<GenGenericFieldsCE> GenGenericAllowedToPayroll(GenGenericFieldsCE obj)
        {
            List<GenGenericFieldsCE> list = new List<GenGenericFieldsCE>();
            SqlParameter[] parameters = new SqlParameter[] {
                SqlHelper.SqlParameter("UsrID",obj.UsrID)
                ,SqlHelper.SqlParameter("TypeLevel",obj.TypeLevel)
                ,SqlHelper.SqlParameter("OptID",obj.OptID)

            };
            return list = SqlHelper.ExecuteSqlQuery<GenGenericFieldsCE>(this, "SecUserCE_AllowedToPayroll", parameters).ToList();
        }
        public List<GenGenericFieldsCE> GenGenericSearchWorkersbyPayroll(GenGenericFieldsCE obj)
        {
            List<GenGenericFieldsCE> list = new List<GenGenericFieldsCE>();
            SqlParameter[] parameters = new SqlParameter[] {
                SqlHelper.SqlParameter("GenDescription",obj.GefDescription)
                ,SqlHelper.SqlParameter("GenPayrollID",obj.TypePayroll)
            };

            return list = SqlHelper.ExecuteSqlQuery<GenGenericFieldsCE>(this, "GenGenericType_SearchWorkersbyPayroll", parameters).ToList();
        }
        #endregion
        #region Subject
        public List<GenGenericFieldsCE> GenGenericTypeSearchSubject(GenGenericFieldsCE obj)
        {
            List<GenGenericFieldsCE> list = new List<GenGenericFieldsCE>();
            SqlParameter[] parameters = new SqlParameter[] {
                SqlHelper.SqlParameter("GenDescription",obj.GefDescription),
                 SqlHelper.SqlParameter("GenlevelID",obj.TypeLevel)
            };

            return list = SqlHelper.ExecuteSqlQuery<GenGenericFieldsCE>(this, "GenGenericType_SearchSubject", parameters).ToList();
        }
        #endregion
        #region Area Permission
        public List<GenGenericFieldsCE> GenGenericTypeSearchAreaPermission(GenGenericFieldsCE obj)
        {
            List<GenGenericFieldsCE> list = new List<GenGenericFieldsCE>();
            SqlParameter[] parameters = new SqlParameter[] {
                SqlHelper.SqlParameter("GenDescription",obj.GefDescription)
                ,SqlHelper.SqlParameter("UsrID",obj.TypeLevel)
                ,SqlHelper.SqlParameter("OptID",obj.OptID)
                ,SqlHelper.SqlParameter("AreID",obj.AreID)
            };

            return list = SqlHelper.ExecuteSqlQuery<GenGenericFieldsCE>(this, "GenGenericType_SearchAreaPermission", parameters).ToList();
        }
        #endregion

    }
}
