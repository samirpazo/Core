using Microsoft.Extensions.Options;
using SAPbobsCOM;
using SunExpert.SAPService.Models;

namespace SunExpert.SAPService.Services
{
    public class SAPServices
    {
        private readonly SAPConfig _config;
        private Company _company;

        public SAPServices(IOptions<SAPConfig> config)
        {
            _config = config.Value;
            _company = new Company();
        }

        public Company ConnectToSAP(string username, string password)
        {
            try
            {
                if (_company.Connected)
                {
                    return _company; // Ya está conectado, devolver la misma instancia
                }

                // Validación de parámetros
                if (!Enum.TryParse(_config.DbServerType, out BoDataServerTypes dbServerType))
                {
                    throw new Exception($"Tipo de servidor de base de datos no válido: {_config.DbServerType}");
                }

                _company.Server = _config.CONNECTION_SERVER;
                _company.DbServerType = dbServerType;
                _company.DbUserName = _config.CONNECTION_USER;
                _company.DbPassword = _config.CONNECTION_PASSWORD;
                _company.UserName = username ?? _config.SAP_USER;
                _company.Password = password ?? _config.SAP_PASSWORD;
                _company.CompanyDB = _config.SAP_COMPANY;
                _company.LicenseServer = $"{_config.CONNECTION_SERVER}:30000";
                _company.UseTrusted = false;
                _company.language = BoSuppLangs.ln_Spanish;

                int connectionResult = _company.Connect();
                if (connectionResult != 0)
                {
                    _company.GetLastError(out int errorCode, out string errorMessage);
                    throw new Exception($"Error de conexión a SAP ({errorCode}): {errorMessage}");
                }

                return _company;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en ConnectToSAP: {ex.ToString()}");
            }
        }

        public void Disconnect()
        {
            if (_company != null && _company.Connected)
            {
                _company.Disconnect();
            }
        }
    }
}

