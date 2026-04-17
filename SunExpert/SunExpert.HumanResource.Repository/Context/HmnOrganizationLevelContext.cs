using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public List<HmnOrganizationLevelCE> HmnOrganizationLevel(HmnOrganizationLevelCE parent)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "HmnOrganizationLevel_List",
                SqlHelper.SqlParameter("AreID", parent.AreID),
                SqlHelper.SqlParameter("PstIsPermanent", parent.PstIsPermanent),
                SqlHelper.SqlParameter("TypeArea", parent.TypeArea));
            List<HmnOrganizationLevelCE> obj = ObjContext.Translate<HmnOrganizationLevelCE>(reader).ToList();
            if (obj.Count >= 1)
            {
                List<HmnOrganizationLevelCE> result = HmnOrganizationLevelRecursive(obj, parent.PstParentID == null ? null : parent);
                return result;
            }
            else { return obj; }
        }
        public List<GenPositionCE> HmnOrganizationOrgWorker(GenPositionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnOrganizationLevel_OrgWorker",
                SqlHelper.SqlParameter("isReportProfile", (bool)obj.IsReportProfile ? 1 : 0),
                     SqlHelper.SqlParameter("PstIsPermanet", obj.PstIsPermanent)
                );
            List<GenPositionCE> list = ObjContext.Translate<GenPositionCE>(reader).ToList();

            return list;
        }
        //private List<GenPositionCE> PositionParents(GenPositionCE p, List<GenPositionCE> all)
        //{
        //    List<GenPositionCE> list = new List<GenPositionCE>();
        //    GenPositionCE parent = p;
        //    int idP = p.PstParentID ?? 0;
        //    while (idP != 0 && parent != null)
        //    {
        //        list.Add(parent);
        //        idP = parent.PstParentID ?? 0;
        //        parent = all.Find(y => y.PstID == idP);
        //    }
        //    return list;
        //}
        private List<GenPositionCE> PositionChildrenRecursive(GenPositionCE obj, int? PstParentID, List<GenPositionCE> all, int nivel)
        {
            if (obj == null)
                obj = new GenPositionCE();

            if (obj.children == null)
                obj.children = new List<GenPositionCE>();

            obj.children.AddRange(all.Where(x => x.PstParentID == PstParentID).ToList());
            if (nivel > 1)
                obj.children.All(x =>
                {
                    PositionChildrenRecursive(x, x.PstID, all, nivel - 1);
                    return true;
                });
            else
                for (int i = 0; i < obj.children.Count; i++)
                    obj.children[i].children = new List<GenPositionCE>();
            return obj.children;
        }
        public HmnOrganizationLevelCE PositionsOrganizationGraphic(HmnOrganizationLevelCE obj)
        {
            return obj;
        }
        public DataTableAdapter HmnOrganizationNoLevel(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnOrganizationLevel_PositionNoLevel_P"
                    , SqlHelper.SqlParameter("Length", dtr.length)
               , SqlHelper.SqlParameter("Start", dtr.start)
               , SqlHelper.SqlParameter("Column", dtr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dtr.orderDir)
               , SqlHelper.SqlParameter("Search", dtr.searchText)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<HmnOrganizationLevelCE> obj = ObjContext.Translate<HmnOrganizationLevelCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, obj, rt);
            return dta;
        }

        private List<HmnOrganizationLevelCE> HmnOrganizationLevelRecursive(List<HmnOrganizationLevelCE> data, HmnOrganizationLevelCE obj)
        {
            List<HmnOrganizationLevelCE> result = new List<HmnOrganizationLevelCE>();

            if (obj == null)
            {
                // Buscar root: si PstParentID es null o si no está en la lista de PstID del área
                var areaPstIds = data.Select(x => x.PstID).ToList();
                result.AddRange(data.Where(x =>
                    (x.PstParentID == null || !areaPstIds.Contains((int)x.PstParentID)))
                );
            }
            else
            {
                // Buscar hijos del nodo actual
                result.AddRange(data.Where(x => x.PstParentID == obj.PstID));
            }

            if (result.Count > 0)
            {
                result.All(x =>
                {
                    x.GenPositionChild = new List<HmnOrganizationLevelCE>(HmnOrganizationLevelRecursive(data, x));
                    return true;
                });
            }

            return result;
        }

    }
}
