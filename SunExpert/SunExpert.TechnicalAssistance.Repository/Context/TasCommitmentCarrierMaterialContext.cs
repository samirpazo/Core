using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasCommitmentCarrierMaterial_P(DataTableRequest dt)
        {
            TasCommitmentCarrierMaterialCE tccm = dt.GetFilter<TasCommitmentCarrierMaterialCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                    "TasCommitmentCarrierMaterial_P",
                    SqlHelper.SqlParameter("Length", dt.length),
                    SqlHelper.SqlParameter("Start", dt.start),
                    SqlHelper.SqlParameter("Column", dt.orderColumn),
                    SqlHelper.SqlParameter("Dir", dt.orderDir),
                    SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasCommitmentCarrierMaterialCE> list = ObjContext.Translate<TasCommitmentCarrierMaterialCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }

        public void TasCommitmentCarrierMaterial_Save(TasCommitmentCarrierMaterial tccm)
        {
            //TasCommitmentCarrierMaterialCE tccm = dt.GetFilter<TasCommitmentCarrierMaterialCE>();

            SqlHelper.ExecuteSqlCommand(this,
                "TasCommitmentCarrierMaterial_I",
                SqlHelper.SqlParameter("DrvID", tccm.DrvID),
                SqlHelper.SqlParameter("ArtID", tccm.ArtID),
                SqlHelper.SqlParameter("CcmCount", tccm.CcmCount),
                SqlHelper.SqlParameter("CcmCampaignNumber", tccm.CcmCampaignNumber),
                SqlHelper.SqlParameter("UsrCreateID", tccm.UsrCreateID)
                );
        }

        public DataTable TasCommitmentLetterPDF(TasCommitmentCarrierMaterialCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "TasCommitmentCarrierMaterialLetter"
               , SqlHelper.SqlParameter("CcmID", obj.CcmID)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        //public TasCommitmentCarrierMaterialCE TasCommitmentCarrierMaterial_

    }
}
