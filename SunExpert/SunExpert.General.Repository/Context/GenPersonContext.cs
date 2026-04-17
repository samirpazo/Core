using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region GenPerson
        public DataTableAdapter GenPersonByPagination(DataTableRequest dt, int Parameter, int Status)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPersonCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("Parameter", Parameter)
                , SqlHelper.SqlParameter("PrsStatus", Status)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenPersonCE> list = ObjContext.Translate<GenPersonCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public GenPersonCE GenPersonCE(GenPersonCE person)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPersonCE_Document"
                , SqlHelper.SqlParameter("TypePerson", person.TypePerson)
                , SqlHelper.SqlParameter("PrsDocumentNumber", person.PrsDocumentNumber)
                , SqlHelper.SqlParameter("IsValidation", person.IsValidation)
                , SqlHelper.SqlParameter("UsrID", person.UsrID)
            );

            return ObjContext.Translate<GenPersonCE>(reader).FirstOrDefault();

        }
        public GenPersonCE GenPersonNaturaCE(GenPersonCE person)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPersonCE_DetailByDocument"
                , SqlHelper.SqlParameter("TypePerson", person.TypePerson)
                , SqlHelper.SqlParameter("PrsDocumentNumber", person.PrsDocumentNumber)
                , SqlHelper.SqlParameter("IsValidation", person.IsValidation)
                , SqlHelper.SqlParameter("UsrID", person.UsrID)
            );
            GenPersonCE r = ObjContext.Translate<GenPersonCE>(reader).FirstOrDefault();
            reader.NextResult();
            if (r != null)
            {
                r.Addresses = ObjContext.Translate<GenPersonAddressCE>(reader).ToList();
                //TRAE TELEFONOS
                reader.NextResult();
                r.Telephones = ObjContext.Translate<GenPersonTelephoneCE>(reader).ToList();
                //TRAE EMAILS
                reader.NextResult();
                r.Emails = ObjContext.Translate<GenPersonEmailCE>(reader).ToList();
                reader.NextResult();
                r.GenNatutalPerson = ObjContext.Translate<GenNaturalPersonCE>(reader).FirstOrDefault();
                if (r.GenNatutalPerson != null)
                {
                    reader.NextResult();
                    r.GenNatutalPerson.GenNaturalPersonDriver = ObjContext.Translate<GenNaturalPersonDriverCE>(reader).ToList();
                }

            }
            return r;

        }
        public GenNaturalPersonCE GenNaturalPersonCEDocument(string document)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenNaturalPersonCE_Document"
                , SqlHelper.SqlParameter("PrsDocumentNumber", document)
            );
            GenNaturalPersonCE r = ObjContext.Translate<GenNaturalPersonCE>(reader).FirstOrDefault();

            //TRAE PERSONA 
            reader.NextResult();
            if (r != null)
            {
                r.GenPerson = ObjContext.Translate<GenPersonCE>(reader).FirstOrDefault();
                if (r.GenPerson != null)
                {
                    //TRAE DIRECCIONES
                    reader.NextResult();
                    r.GenPerson.Addresses = ObjContext.Translate<GenPersonAddressCE>(reader).ToList();
                    //TRAE TELEFONOS
                    reader.NextResult();
                    r.GenPerson.Telephones = ObjContext.Translate<GenPersonTelephoneCE>(reader).ToList();
                    //TRAE EMAILS
                    reader.NextResult();
                    r.GenPerson.Emails = ObjContext.Translate<GenPersonEmailCE>(reader).ToList();
                    //TRAE BREVETE
                    reader.NextResult();
                    r.GenNaturalPersonDriver = ObjContext.Translate<GenNaturalPersonDriverCE>(reader).ToList();
                }
            }



            return r;
        }


        public GenPersonCE GenPersonCEByID(int ID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPersonCEByIDNaturalOrJuridic"
                , SqlHelper.SqlParameter("PrsID", ID)
            );
            GenPersonCE r = ObjContext.Translate<GenPersonCE>(reader).FirstOrDefault();
            reader.NextResult();

            if (r != null)
            {
                r.TypePersonObject = ObjContext.Translate<GenDefinitionDetailCE>(reader).FirstOrDefault();
                reader.NextResult();
                r.TypeDocumentObject = ObjContext.Translate<GenDefinitionDetailCE>(reader).FirstOrDefault();
                reader.NextResult();

                if (r.TypePerson == 1)
                    r.GenNatutalPerson = ObjContext.Translate<GenNaturalPersonCE>(reader).FirstOrDefault();
                else
                    r.GenJuridicPerson = ObjContext.Translate<GenJuridicPersonCE>(reader).FirstOrDefault();
            }

            return r;
        }

        public GenNaturalPersonCE GenNaturalPersonCEByID(GenPersonCE person)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPersonCEByID"
                , SqlHelper.SqlParameter("PrsID", person.PrsID)
            );
            GenNaturalPersonCE r = ObjContext.Translate<GenNaturalPersonCE>(reader).FirstOrDefault();

            //TRAE PERSONA 
            reader.NextResult();
            if (r != null)
            {
                r.GenPerson = ObjContext.Translate<GenPersonCE>(reader).FirstOrDefault();
                if (r.GenPerson != null)
                {
                    //TRAE DIRECCIONES
                    reader.NextResult();
                    r.GenPerson.Addresses = ObjContext.Translate<GenPersonAddressCE>(reader).ToList();
                    //TRAE TELEFONOS
                    reader.NextResult();
                    r.GenPerson.Telephones = ObjContext.Translate<GenPersonTelephoneCE>(reader).ToList();
                    //TRAE EMAILS
                    reader.NextResult();
                    r.GenPerson.Emails = ObjContext.Translate<GenPersonEmailCE>(reader).ToList();
                    //TRAE BREVETE
                    reader.NextResult();
                    r.GenNaturalPersonDriver = ObjContext.Translate<GenNaturalPersonDriverCE>(reader).ToList();
                }
            }

            return r;
        }
        public GenJuridicPersonCE GenJuridicPersonCEByID(GenPersonCE person)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPersonCEByID"
                , SqlHelper.SqlParameter("TypeDocument", person.PrsID)
            );
            GenJuridicPersonCE r = ObjContext.Translate<GenJuridicPersonCE>(reader).FirstOrDefault();
            reader.NextResult();
            if (r != null)
            {
                r.GenPerson = ObjContext.Translate<GenPersonCE>(reader).FirstOrDefault();
            }

            return r;
        }
        public GenPersonCE GenPersonCEByWorker(GenPersonCE person)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPersonCE_Worker"
                , SqlHelper.SqlParameter("WkrID", person.WkrID)
            );
            return ObjContext.Translate<GenPersonCE>(reader).FirstOrDefault();
        }

        #endregion

        #region GenNaturalPersonDriver
        public GenNaturalPersonDriverCE GenNaturalPersonDriverCEByNaturalPerson(GenNaturalPersonDriverCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenNaturalPersonDriverCE_NaturalPerson"
                , SqlHelper.SqlParameter("NtpID", obj.NtpID)
            );
            return ObjContext.Translate<GenNaturalPersonDriverCE>(reader).FirstOrDefault();
        }

        public List<GenPersonListCE> Person_List(int PrsID, string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "GenPerson_List",
                SqlHelper.SqlParameter("@PrsID", PrsID),
                SqlHelper.SqlParameter("@Search", Search));
            List<GenPersonListCE> list = ObjContext.Translate<GenPersonListCE>(reader).ToList();
            return list;
        }



        #endregion
    }
}
