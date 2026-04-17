using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        DataTableAdapter TasDocumentSignature_P(DataTableRequest dt);
        TasDocumentSignature TasDocumentSignature_Save(TasDocumentSignature dt);
        List<TasDocumentSignatureListMobileCE> TasDocumentSignatureListMobile(DataTableRequest dt);
        void TasDocumentSignature_SaveMobile(TasDocumentSignatureSaveMobile usr,string RutaAnexo);
        void TasDocumentSignature_SaveElectronicSignature(TasDocumentSIgnatureSaveElectronicSignature usr, string rutaAnexo);

    }
}
