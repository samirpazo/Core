using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasDocumentSignature_P(DataTableRequest dtr)
        {
            return _DbContext.TasDocumentSignature_P(dtr);
        }
        public List<TasDocumentSignatureListMobileCE> TasDocumentSignatureListMobile(DataTableRequest dt)
        {
            return _DbContext.TasDocumentSignatureListMobile(dt);
        }

        public void TasDocumentSignature_SaveMobile(TasDocumentSignatureSaveMobile usr)
        {
            _DbContext.TasDocumentSignature_SaveMobile(usr);
        }

        public void TasDocumentSignature_SaveElectronicSignature(TasDocumentSIgnatureSaveElectronicSignature usr)
        {
            _DbContext.TasDocumentSignature_SaveElectronicSignature(usr);
        }

        

    }
}
