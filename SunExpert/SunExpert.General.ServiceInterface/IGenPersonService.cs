using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        #region GenPerson
        GenNaturalPersonCE GenNaturalPersonCEDocument(string document);
        DataTableAdapter GenPersonByPagination(DataTableRequest dt, int Parameter, int Status);
        int GenPersonInsert(GenPerson prs, int usrCreate);
        int GenPersonUpdate(GenPerson prs, int usrUpdate);
        GenPersonCE GenPersonCE(GenPersonCE obj);
        GenPersonCE GenPersonNaturaCE(GenPersonCE obj);
        GenPersonCE GenPersonCEByWorker(GenPersonCE obj);
        GenPersonCE GenPersonCEByID(int ID);
        #endregion

        #region GenNaturalPerson
        int GenNaturalPersonInsert(GenNaturalPerson ntp, int usrCreate);
        int GenNaturalPersonUpdate(GenNaturalPerson ntp, int usrUpdate);
        #endregion

        #region GenNaturalPersonDriver
        GenNaturalPersonDriverCE GenNaturalPersonDriverCEByNaturalPerson(GenNaturalPersonDriverCE obj);
        List<GenPersonListCE> Person_List(int PrsID, string Search);

        #endregion

        #region GenJuridicPerson
        int GenJuridicPersonInsert(GenJuridicPerson jrp, int usrCreate);
        int GenJuridicPersonUpdate(GenJuridicPerson jrp, int usrUpdate);
        #endregion

        GenJuridicPersonCE GenJuridicPersonCEByID(GenPersonCE person);
        GenNaturalPersonCE GenNaturalPersonCEByID(GenPersonCE person);

        #region email-telefono-direccion
        int GenPersonTelephoneInsert(GenPersonTelephone obj, int usrCreate);
        int GenPersonEmailInsert(GenPersonEmail obj, int usrCreate);
        #endregion
    }
}
