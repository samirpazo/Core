using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        DataTableAdapter TasDocumentSignature_P(DataTableRequest dtr);

        List<TasDocumentSignatureListMobileCE> TasDocumentSignatureListMobile(DataTableRequest dt);
        void TasDocumentSignature_SaveMobile(TasDocumentSignatureSaveMobile usr);
        void TasDocumentSignature_SaveElectronicSignature(TasDocumentSIgnatureSaveElectronicSignature usr);

    }
}
