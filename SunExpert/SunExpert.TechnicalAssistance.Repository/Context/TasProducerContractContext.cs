using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasProducerContract_P(DataTableRequest dt)
        {
            TasProducerContractFilter usr = dt.GetFilter<TasProducerContractFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasProducerContract_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("PrdID", usr.PrdID)
                , SqlHelper.SqlParameter("BeginDateContract", usr.BeginDateContract)
                , SqlHelper.SqlParameter("EndDateContract", usr.EndDateContract)
                , SqlHelper.SqlParameter("StatusContract", usr.StatusContract)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasProducerContractCE> list = ObjContext.Translate<TasProducerContractCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<TasProducerFarmLotCE> ProducerFarmLot_List(int PrdID, string search)
        {
            // Ejecutamos el SP usando tu DataReader
            using (var reader = SqlHelper.ExecuteDataReader(
                this,
                "TasProducerFarmLot_List",
                SqlHelper.SqlParameter("PrdID", PrdID),
                SqlHelper.SqlParameter("Search", search)))
            {
                // Leemos el JSON que devuelve el SP
                string jsonResult = string.Empty;
                if (reader.Read())
                {
                    // Suponiendo que el JSON viene en la primera columna
                    jsonResult = reader[0]?.ToString();
                }

                if (string.IsNullOrEmpty(jsonResult))
                    return new List<TasProducerFarmLotCE>();

                // Deserializamos el JSON a nuestra lista de objetos
                List<TasProducerFarmLotCE> list = JsonConvert.DeserializeObject<List<TasProducerFarmLotCE>>(jsonResult);
                return list ?? new List<TasProducerFarmLotCE>();

            }
        }


    }
}
