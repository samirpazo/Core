using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;//
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public List<HmnContractList> HmnContractList_List(string PrsDocumentNumber)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnContractList_List",
                     SqlHelper.SqlParameter("PrsDocumentNumber", PrsDocumentNumber)
                );
            List<HmnContractList> list = ObjContext.Translate<HmnContractList>(reader).ToList();

            return list;
        }

        public List<HmnContractListCE> HmnContractList_ListData(HmnContractListCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnContractList_ListData"
                    , SqlHelper.SqlParameter("Search", filter.Search)
                     ,SqlHelper.SqlParameter("PrsDocumentNumber", filter.PrsDocumentNumber)
                );
            List<HmnContractListCE> list = ObjContext.Translate<HmnContractListCE>(reader).ToList();

            return list;
        }

        public List<HmnContractListCE> HmnContractList_ListConstant(HmnContractListCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnContractList_ListConstant"
                    , SqlHelper.SqlParameter("Search", filter.Search)
                     , SqlHelper.SqlParameter("PrsDocumentNumber", filter.PrsDocumentNumber)
                );
            List<HmnContractListCE> list = ObjContext.Translate<HmnContractListCE>(reader).ToList();

            return list;
        }

        public List<HmnContractListCertificated> HmnContractList_ListCertificated(int AgcID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnContractList_ListCertificated",
                     SqlHelper.SqlParameter("AgcID", AgcID)
                );
            List<HmnContractListCertificated> list = ObjContext.Translate<HmnContractListCertificated>(reader).ToList();

            return list;
        }

        public List<HmnContractListDataCE> HmnContractList_validateGroup(string contractIds, byte TypeLaborDocument)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnContractList_validateGroup",
                     SqlHelper.SqlParameter("contractIds", contractIds)
                     ,SqlHelper.SqlParameter("TypeLaborDocument", TypeLaborDocument)
                );

            List<HmnContractListDataCE> list = ObjContext.Translate<HmnContractListDataCE>(reader).ToList();

            return list;
        }
    }
}
