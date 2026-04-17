using System;

namespace SunExpert.Helper.Domain
{
    public class ParameterSystemCE
    {
        /// <summary>
        /// Evento que se genera cuando se consulta el parametro
        /// </summary>
        public event EventHandler ValueChanged;
        /// <summary>
        /// Bandera que indica si el parametro se recargara cuando se consulta
        /// </summary>
        private bool _reloadParameter = false;
        /// <summary>
        /// Bandera que indica si el parametro se recargara cuando se consulta
        /// </summary>
        public bool ReloadParameter
        {
            get
            {
                return _reloadParameter;
            }
            set
            {
                _reloadParameter = value;
            }
        }

        #region Parámetros de cadena
        /// <summary>
        /// Ruta de fotos del personal
        /// </summary>
        private string _RutaFotosPersonal;
        /// <summary>
        /// Ruta de fotos del personal
        /// </summary>
        private string _RutaFotosFirmas;


        /// <summary>
        /// Ruta de documentos del personal
        /// </summary>
        private string _RutaAsignacionFamiliar;
        /// <summary>
        /// Ruta de documentos de amonestaciones
        /// </summary>
        private string _RutaAmonestaciones;
        /// <summary>
        /// Ruta de carnet de vacunas
        /// </summary>
        private string _RutaVacunas;
        private string _RutaCertificacionLote;
        /// <summary>
        /// Ruta para archivos BK embarque
        /// </summary>
        private string _RutaEmbarqueBK;
        /// <summary>
        /// Ruta para archivos BK embarque
        /// </summary>
        private string _RutaEmbarqueBL;
        /// <summary>
        /// Ruta para archivos BK embarque
        /// </summary>
        private string _RutaEmbarqueDAM;
        /// Ruta para archivo de compromiso de conductor en venta
        /// </summary>
        private string _RutaCartaCompromisoConductor;

        /// <summary>
        /// Ruta para almacenar los anexos en pago de transportista
        /// </summary>
        private string _RutaAnexosPagoTransportista;

        /// <summary>
        /// Correos para aleta de conexion 
        /// </summary>
        private string _CorreoAlertaBiometricos;
        /// <summary>
        /// Contiene el mensaje de cabecera del correo de cumpleaño
        /// </summary>
        private string _CumpleañoCabecera;
        /// <summary>
        /// Contien el mensaje del correo de cumpleaño
        /// </summary>
        private string _CumpleañoMensaje;
        /// <summary>
        /// Contien el mensaje del correo de cumpleaño
        /// </summary>
        private string _CumpleañoMensajeMensual;
        /// <summary>
        /// Contiene la ruta de donde obtener la figura decorativa del correo de cumpleaño
        /// </summary>
        private string _CumpleañoRutaDecoracion;
        /// <summary>
        /// Correos para aleta de temperatura 
        /// </summary>
        private string _CorreoAlertaTemperatura;
        /// <summary>
        /// Correo masivo para envio de mail a gerencia
        /// </summary>
        private string _CorreoMasivoGerencias;
        /// <summary>
        /// Correo masivo para envio de mail a jefatura
        /// </summary>
        private string _CorreoMasivoJefaturas;
        /// <summary>
        /// Correo de soporte desde el cual se envian los correos de alertas
        /// </summary>
        private string _SmtpMail;
        /// <summary>
        /// Contraseña de Correo de soporte desde el cual se envian los correos de alertas
        /// </summary>
        private string _SmtpPassword;
        /// <summary>
        /// Configuracion de host para SMTP
        /// </summary>
        private string _SmtpHost;
        /// <summary>
        /// CODIGO SAP PROVEEDOR COMEDOR
        /// </summary>
        private string _ComedorCardCodeSAP;
        /// <summary>
        /// RAZON SOCIAL COMEDOR SAP
        /// </summary>
        private string _ComedorCardNameSAP;
        /// <summary>
        /// CUENTA CONTABLE ALIMENTACION EMPLEADOS
        /// </summary>
        private string _CTAAlimentacionEmpleados;
        /// <summary>
        /// CUENTA CONTABLE ALIMENTACION OBREROS
        /// </summary>
        private string _CTAAlimentacionObreros;
        /// <summary>
        /// CACRATER CODIGO QR
        /// </summary>
        private string _CaracterCodigoQR;

        /// Ruta de documento de salida
        /// </summary>
        private string _RutaDocumentosConsumoInterno;
        /// Ruta de ANEXOS SAP
        /// </summary>
        private string _RutaAnexosSAP;
        /// Ruta de logo
        /// </summary>
        private string _RutaLogoEmpresarial;

        private string _FormatoImpresionRequerimientos;

        // ruta archivos de embarque 
        private string _RutaArchivoBkEmbarque;

        private string _RutaArchivoFotoMuestreoCongelado;
        #endregion

        #region Parámetros de cadena
        /// <summary>
        /// Ruta de fotos del personal
        /// </summary>
        /// 
        public string RutaArchivoFotoMuestreoCongelado
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaArchivoFotoMuestreoCongelado";
                    obj.PrmValue = _RutaArchivoFotoMuestreoCongelado;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaArchivoFotoMuestreoCongelado;
            }
            set
            {
                _RutaArchivoFotoMuestreoCongelado = value;
            }
        }

        public string RutaAnexosSAP
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaAnexosSAP";
                    obj.PrmValue = _RutaAnexosSAP;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaAnexosSAP;
            }
            set
            {
                _RutaAnexosSAP = value;
            }
        }

        /// <summary>
        /// Ruta de fotos del personal
        /// </summary>
        public string RutaFotosPersonal
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaFotosPersonal";
                    obj.PrmValue = _RutaFotosPersonal;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaFotosPersonal;
            }
            set
            {
                _RutaFotosPersonal = value;
            }
        }

        /// <summary>
        /// Ruta de fotos de firmas
        /// </summary>
        public string RutaFotosFirmas
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaFotosFirmas";
                    obj.PrmValue = _RutaFotosFirmas;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaFotosFirmas;
            }
            set
            {
                _RutaFotosFirmas = value;
            }
        }

        /// <summary>
        /// Caracter codigo qr fotocheck
        /// </summary>
        public string CaracterCodigoQR
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CaracterCodigoQR";
                    obj.PrmValue = _CaracterCodigoQR;
                    ValueChanged(obj, new EventArgs());
                }

                return _CaracterCodigoQR;
            }
            set
            {
                _CaracterCodigoQR = value;
            }
        }
        /// <summary>
        /// Ruta de fotos del personal
        /// </summary>
        public string RutaAsignacionFamiliar
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaAsignacionFamiliar";
                    obj.PrmValue = _RutaAsignacionFamiliar;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaAsignacionFamiliar;
            }
            set
            {
                _RutaAsignacionFamiliar = value;
            }
        }
        /// <summary>
        /// Ruta de amonestaciones
        /// </summary>
        public string RutaAmonestaciones
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaAmonestaciones";
                    obj.PrmValue = _RutaAmonestaciones;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaAmonestaciones;
            }
            set
            {
                _RutaAmonestaciones = value;
            }
        }

        //ingrid ruta para carnet de vacunas
        public string RutaVacunas
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaVacunas";
                    obj.PrmValue = _RutaVacunas;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaVacunas;
            }
            set
            {
                _RutaVacunas = value;
            }
        }


        public string RutaCertificacionLote
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaCertificacionLote";
                    obj.PrmValue = _RutaCertificacionLote;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaCertificacionLote;
            }
            set
            {
                _RutaCertificacionLote = value;
            }
        }

        /// <summary>
        /// para almacenar los anexos en pago de transportista
        public string RutaAnexosPagoTransportista
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaAnexosPagoTransportista";
                    obj.PrmValue = _RutaAnexosPagoTransportista;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaAnexosPagoTransportista;
            }
            set
            {
                _RutaAnexosPagoTransportista = value;
            }
        }
        /// </summary>

        //ruta archivos BK Embarque
        public string RutaEmbarqueBK
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaEmbarqueBK";
                    obj.PrmValue = _RutaEmbarqueBK;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaEmbarqueBK;
            }
            set
            {
                _RutaEmbarqueBK = value;
            }
        }


        //ruta archivos BL Embarque
        public string RutaEmbarqueBL
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaEmbarqueBL";
                    obj.PrmValue = _RutaEmbarqueBL;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaEmbarqueBL;
            }
            set
            {
                _RutaEmbarqueBL = value;
            }
        }


        //ruta archivos DAM Embarque
        public string RutaEmbarqueDAM
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaEmbarqueDAM";
                    obj.PrmValue = _RutaEmbarqueDAM;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaEmbarqueDAM;
            }
            set
            {
                _RutaEmbarqueDAM = value;
            }
        }


        public string RutaArchivoBkEmbarque
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaArchivoBkEmbarque";
                    obj.PrmValue = _RutaArchivoBkEmbarque;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaArchivoBkEmbarque;
            }
            set
            {
                _RutaArchivoBkEmbarque = value;
            }
        }

        public string RutaCartaCompromisoConductor
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaCartaCompromisoConductor";
                    obj.PrmValue = _RutaCartaCompromisoConductor;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaCartaCompromisoConductor;
            }
            set
            {
                _RutaCartaCompromisoConductor = value;
            }
        }


        /// <summary>
        /// Correos para aleta de conexion 
        /// </summary>
        public string CorreoAlertaBiometricos
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CorreoAlertaBiometricos";
                    obj.PrmValue = _CorreoAlertaBiometricos;
                    ValueChanged(obj, new EventArgs());
                }

                return _CorreoAlertaBiometricos;
            }
            set
            {
                _CorreoAlertaBiometricos = value;
            }
        }
        /// <summary>
        /// Contiene la cabecera del correo de cumpleaño
        /// </summary>
        public string CumpleañoCabecera
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CumpleañoCabecera";
                    obj.PrmValue = _CumpleañoCabecera;
                    ValueChanged(obj, new EventArgs());
                }

                return _CumpleañoCabecera;
            }
            set
            {
                _CumpleañoCabecera = value;
            }
        }
        /// <summary>
        ///  Contien el mensaje del correo de cumpleaño
        /// </summary>
        public string CumpleañoMensaje
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CumpleañoMensaje";
                    obj.PrmValue = _CumpleañoMensaje;
                    ValueChanged(obj, new EventArgs());
                }

                return _CumpleañoMensaje;
            }
            set
            {
                _CumpleañoMensaje = value;
            }
        }
        /// <summary>
        ///  Contiene el mensaje del correo para lista de cumpleaños mensuales
        /// </summary>
        public string CumpleañoMensajeMensual
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CumpleañoMensajeMensual";
                    obj.PrmValue = _CumpleañoMensajeMensual;
                    ValueChanged(obj, new EventArgs());
                }

                return _CumpleañoMensajeMensual;
            }
            set
            {
                _CumpleañoMensajeMensual = value;
            }
        }
        /// <summary>
        /// Contiene la ruta de donde obtener la figura decorativa del correo de cumpleaño
        /// </summary>
        public string CumpleañoRutaDecoracion
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CumpleañoRutaDecoracion";
                    obj.PrmValue = _CumpleañoRutaDecoracion;
                    ValueChanged(obj, new EventArgs());
                }

                return _CumpleañoRutaDecoracion;
            }
            set
            {
                _CumpleañoRutaDecoracion = value;
            }
        }
        /// <summary>
        /// Correos para aleta de temperatura 
        /// </summary>
        public string CorreoAlertaTemperatura
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CorreoAlertaTemperatura";
                    obj.PrmValue = _CorreoAlertaTemperatura;
                    ValueChanged(obj, new EventArgs());
                }

                return _CorreoAlertaTemperatura;
            }
            set
            {
                _CorreoAlertaTemperatura = value;
            }
        }
        /// <summary>
        /// Correo masivo para envio de mail a gerencias
        /// </summary>
        public string CorreoMasivoGerencias
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CorreoMasivoGerencias";
                    obj.PrmValue = _CorreoMasivoGerencias;
                    ValueChanged(obj, new EventArgs());
                }

                return _CorreoMasivoGerencias;
            }
            set
            {
                _CorreoMasivoGerencias = value;
            }
        }
        /// <summary>
        /// Correo masivo para envio de mail a jefatura
        /// </summary>
        public string CorreoMasivoJefaturas
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CorreoMasivoJefaturas";
                    obj.PrmValue = _CorreoMasivoJefaturas;
                    ValueChanged(obj, new EventArgs());
                }

                return _CorreoMasivoJefaturas;
            }
            set
            {
                _CorreoMasivoJefaturas = value;
            }
        }

        /// <summary>
        /// Correo de soporte desde el cual se envian los correos de alertas
        /// </summary>
        public string SmtpMail
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "SmtpMail";
                    obj.PrmValue = _SmtpMail;
                    ValueChanged(obj, new EventArgs());
                }

                return _SmtpMail;
            }
            set
            {
                _SmtpMail = value;
            }
        }
        /// <summary>
        /// Contraseña de Correo de soporte desde el cual se envian los correos de alertas encriptada
        /// </summary>
        public string SmtpPassword
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "SmtpPassword";
                    obj.PrmValue = _SmtpPassword;
                    ValueChanged(obj, new EventArgs());
                }

                return _SmtpPassword;
            }
            set
            {
                _SmtpPassword = value;
            }
        }
        /// <summary>
        /// Configuracion de host para SMTP
        /// </summary>
        public string SmtpHost
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "SmtpHost";
                    obj.PrmValue = _SmtpHost;
                    ValueChanged(obj, new EventArgs());
                }

                return _SmtpHost;
            }
            set
            {
                _SmtpHost = value;
            }
        }
        /// <summary>
        /// Configuracion de CardCodeSAP proveedor comedor
        /// </summary>
        public string ComedorCardCodeSAP
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "ComedorCardCodeSAP";
                    obj.PrmValue = _ComedorCardCodeSAP;
                    ValueChanged(obj, new EventArgs());
                }

                return _ComedorCardCodeSAP;
            }
            set
            {
                _ComedorCardCodeSAP = value;
            }
        }
        /// <summary>
        /// Configuracion de ComedorCardNameSAP proveedor comedor
        /// </summary>
        public string ComedorCardNameSAP
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "ComedorCardNameSAP";
                    obj.PrmValue = _ComedorCardNameSAP;
                    ValueChanged(obj, new EventArgs());
                }

                return _ComedorCardNameSAP;
            }
            set
            {
                _ComedorCardNameSAP = value;
            }
        }
        /// <summary>
        /// Configuracion de ComedorCardNameSAP proveedor comedor
        /// </summary>
        public string CTAAlimentacionEmpleados
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "	CTAAlimentacionEmpleados";
                    obj.PrmValue = _CTAAlimentacionEmpleados;
                    ValueChanged(obj, new EventArgs());
                }

                return _CTAAlimentacionEmpleados;
            }
            set
            {
                _CTAAlimentacionEmpleados = value;
            }
        }
        /// <summary>
        /// Configuracion de ComedorCardNameSAP proveedor comedor
        /// </summary>
        public string CTAAlimentacionObreros
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CTAAlimentacionObreros";
                    obj.PrmValue = _CTAAlimentacionObreros;
                    ValueChanged(obj, new EventArgs());
                }

                return _CTAAlimentacionObreros;
            }
            set
            {
                _CTAAlimentacionObreros = value;
            }
        }

        public string RutaDocumentosConsumoInterno
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaDocumentosConsumoInterno";
                    obj.PrmValue = _RutaDocumentosConsumoInterno;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaDocumentosConsumoInterno;
            }
            set
            {
                _RutaDocumentosConsumoInterno = value;
            }
        }

        public string RutaLogoEmpresarial
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "RutaLogoEmpresarial";
                    obj.PrmValue = _RutaLogoEmpresarial;
                    ValueChanged(obj, new EventArgs());
                }

                return _RutaLogoEmpresarial;
            }
            set
            {
                _RutaLogoEmpresarial = value;
            }
        }

        public string FormatoImpresionRequerimientos
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "FormatoImpresionRequerimientos";
                    obj.PrmValue = _FormatoImpresionRequerimientos;
                    ValueChanged(obj, new EventArgs());
                }

                return _FormatoImpresionRequerimientos;
            }
            set
            {
                _FormatoImpresionRequerimientos = value;
            }
        }

        #endregion

        #region Parámetros Numericos
        /// <summary>
        /// TipoCambioSAPServicioActualizacion
        /// </summary>
        private byte _TipoCambioSAPServicioActualizacion;
        /// <summary>
        /// Edad Asignacion Familiar
        /// </summary>
        private byte _EdadAsignacionFamiliar;
        /// <summary>
        /// Edad Asignacion Familiar Excepcion
        /// </summary>
        private byte _EdadAsignacionFamiliarExcepcion;
        /// <summary>
        /// Configuracion de SSL para SMTP
        /// </summary>
        private byte _SmtpUseSSL;

        /// Configuracion de Puerto para SMTP
        /// </summary>
        private int _CongeladoBrixMinimo;
        /// Configuracion de Puerto para SMTP
        /// </summary>
        private int _CongeladoBrixMaximo;

        private decimal _CongeladoFirmezaMinima;
        private decimal _CongeladoFirmezaMaxima;
        private int _CongeladoSaborMinimo;
        private int _CongeladoSaborMaximo;
        private int _CongeladoPhMinimo;
        private int _CongeladoPhMaximo;
        /// <summary>
        /// Configuracion de Puerto para SMTP
        /// </summary>
        private int _SmtpPort;
        /// <summary>
        /// Configuracion de host para SMTP
        /// </summary>
        private int _ComedorContactPersonCodSAP;
        /// <summary>
        /// _CumpleañoServicioMaximo
        /// </summary>
        private byte _CumpleañoServicioMaximo;
        /// <summary>
        /// TipoCambioSAP
        /// </summary>
        private byte _TipoCambioSAP;

        /// <summary>
        /// TipoCambioSAPServicioMinimo
        /// </summary>
        private byte _TipoCambioSAPServicioMinimo;
        #endregion

        #region Parámetros Numericos
        /// <summary>
        /// Edad Asignacion Familiar
        /// </summary>
        ///   private int _CongeladoBrixMinimo;
        /// Configuracion de Puerto para SMTP
        /// </summary>
        /// 

        public int CongeladoBrixMinimo
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CongeladoBrixMinimo";
                    obj.PrmValue = _CongeladoBrixMinimo;
                    ValueChanged(obj, new EventArgs());
                }

                return _CongeladoBrixMinimo;
            }
            set
            {
                _CongeladoBrixMinimo = value;
            }
        }
        public int CongeladoBrixMaximo
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CongeladoBrixMaximo";
                    obj.PrmValue = _CongeladoBrixMaximo;
                    ValueChanged(obj, new EventArgs());
                }

                return _CongeladoBrixMaximo;
            }
            set
            {
                _CongeladoBrixMaximo = value;
            }
        }
        public decimal CongeladoFirmezaMinima
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CongeladoFirmezaMinima";
                    obj.PrmValue = _CongeladoFirmezaMinima;
                    ValueChanged(obj, new EventArgs());
                }

                return _CongeladoFirmezaMinima;
            }
            set
            {
                _CongeladoFirmezaMinima = value;
            }
        }
        public decimal CongeladoFirmezaMaxima
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CongeladoFirmezaMaxima";
                    obj.PrmValue = _CongeladoFirmezaMaxima;
                    ValueChanged(obj, new EventArgs());
                }

                return _CongeladoFirmezaMaxima;
            }
            set
            {
                _CongeladoFirmezaMaxima = value;
            }
        }
        public int CongeladoSaborMinimo
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CongeladoSaborMinimo";
                    obj.PrmValue = _CongeladoSaborMinimo;
                    ValueChanged(obj, new EventArgs());
                }

                return _CongeladoSaborMinimo;
            }
            set
            {
                _CongeladoSaborMinimo = value;
            }
        }
        public int CongeladoSaborMaximo
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CongeladoSaborMaximo";
                    obj.PrmValue = _CongeladoSaborMaximo;
                    ValueChanged(obj, new EventArgs());
                }

                return _CongeladoSaborMaximo;
            }
            set
            {
                _CongeladoSaborMaximo = value;
            }
        }
        public int CongeladoPhMinimo
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CongeladoPhMinimo";
                    obj.PrmValue = _CongeladoPhMinimo;
                    ValueChanged(obj, new EventArgs());
                }

                return _CongeladoPhMinimo;
            }
            set
            {
                _CongeladoPhMinimo = value;
            }
        }
        public int CongeladoPhMaximo
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CongeladoPhMaximo";
                    obj.PrmValue = _CongeladoPhMaximo;
                    ValueChanged(obj, new EventArgs());
                }

                return _CongeladoPhMaximo;
            }
            set
            {
                _CongeladoPhMaximo = value;
            }
        }
        public byte EdadAsignacionFamiliar
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "EdadAsignacionFamiliar";
                    obj.PrmValue = _EdadAsignacionFamiliar;
                    ValueChanged(obj, new EventArgs());
                }

                return _EdadAsignacionFamiliar;
            }
            set
            {
                _EdadAsignacionFamiliar = value;
            }
        }
        /// <summary>
        /// Edad Asignacion Familiar Excepcion
        /// </summary>
        public byte EdadAsignacionFamiliarExcepcion
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "EdadAsignacionFamiliarExcepcion";
                    obj.PrmValue = _EdadAsignacionFamiliarExcepcion;
                    ValueChanged(obj, new EventArgs());
                }

                return _EdadAsignacionFamiliarExcepcion;
            }
            set
            {
                _EdadAsignacionFamiliarExcepcion = value;
            }
        }
        /// <summary>
        /// Configuracion de SSL para SMTP
        /// </summary>
        public byte SmtpUseSSL
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "SmtpUseSSL";
                    obj.PrmValue = _SmtpUseSSL;
                    ValueChanged(obj, new EventArgs());
                }

                return _SmtpUseSSL;
            }
            set
            {
                _SmtpUseSSL = value;
            }
        }
        /// <summary>
        /// Configuracion de Puerto para SMTP
        /// </summary>
        public int SmtpPort
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "SmtpPort";
                    obj.PrmValue = _SmtpPort;
                    ValueChanged(obj, new EventArgs());
                }

                return _SmtpPort;
            }
            set
            {
                _SmtpPort = value;
            }
        }
        /// <summary>
        /// Configuracion de ComedorContactPersonCodSAP proveedor comedor
        /// </summary>
        public int ComedorContactPersonCodSAP
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "ComedorContactPersonCodSAP";
                    obj.PrmValue = _ComedorContactPersonCodSAP;
                    ValueChanged(obj, new EventArgs());
                }

                return _ComedorContactPersonCodSAP;
            }
            set
            {
                _ComedorContactPersonCodSAP = value;
            }
        }
        /// <summary>
        /// CumpleañoServicioMaximo
        /// </summary>
        public byte CumpleañoServicioMaximo
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CumpleañoServicioMaximo";
                    obj.PrmValue = _CumpleañoServicioMaximo;
                    ValueChanged(obj, new EventArgs());
                }

                return _CumpleañoServicioMaximo;
            }
            set
            {
                _CumpleañoServicioMaximo = value;
            }
        }
        /// <summary>
        /// TipoCambioSAP
        /// </summary>
        public byte TipoCambioSAP
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "TipoCambioSAP";
                    obj.PrmValue = _TipoCambioSAP;
                    ValueChanged(obj, new EventArgs());
                }

                return _TipoCambioSAP;
            }
            set
            {
                _TipoCambioSAP = value;
            }
        }
        /// <summary>
        /// TipoCambioSAPServicioMinimo
        /// </summary>
        public byte TipoCambioSAPServicioMinimo
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "TipoCambioSAPServicioMinimo";
                    obj.PrmValue = _TipoCambioSAPServicioMinimo;
                    ValueChanged(obj, new EventArgs());
                }

                return _TipoCambioSAPServicioMinimo;
            }
            set
            {
                _TipoCambioSAPServicioMinimo = value;
            }
        }
        /// <summary>
        /// TipoCambioSAPServicioMinimo
        /// </summary>
        public byte TipoCambioSAPServicioActualizacion
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "TipoCambioSAPServicioActualizacion";
                    obj.PrmValue = _TipoCambioSAPServicioActualizacion;
                    ValueChanged(obj, new EventArgs());
                }

                return _TipoCambioSAPServicioActualizacion;
            }
            set
            {
                _TipoCambioSAPServicioActualizacion = value;
            }
        }
        #endregion

        #region Parámetros Decimal
        /// BRIX MINIMO
        /// </summary>
        private decimal _MinimoBRIX;
        /// BRIX MAXIMO
        /// </summary>
        private decimal _MaximoBRIX;
        /// BRIX MAXIMO
        /// </summary>
        private int _CantidadMuestraBRIX;
        /// BRIX MAXIMO
        /// </summary>
        private decimal _PorcentajeMuestraLote;
        /// <summary>
        /// Cantidad de Segundos para sincronizar relojes
        /// </summary>
        private decimal _SegundosSincronizarBiometrico;
        /// <summary>
        /// Cantidad de Segundos para verificar conexion de relojes
        /// </summary>
        private decimal _SegundosVerificaBiometrico;
        /// <summary>
        /// Temperatura minima para considerar fiebre
        /// </summary>
        private decimal _TemperaturaVerificaFiebre;

        #endregion

        #region Parámetros de Decimal


        /// <summary>
        /// Segundos para sincronizar biometrico
        /// </summary>

        /// <summary>
        /// Segundos para sincronizar biometrico
        /// </summary>
        public decimal MaximoBRIX
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "MaximoBRIX";
                    obj.PrmValue = _MaximoBRIX;
                    ValueChanged(obj, new EventArgs());
                }

                return _MaximoBRIX;
            }
            set
            {
                _MaximoBRIX = value;
            }
        }
        /// <summary>
        /// Segundos para sincronizar biometrico
        /// </summary>
        public decimal MinimoBRIX
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "MinimoBRIX";
                    obj.PrmValue = _MinimoBRIX;
                    ValueChanged(obj, new EventArgs());
                }

                return _MinimoBRIX;
            }
            set
            {
                _MinimoBRIX = value;
            }
        }
        /// <summary>
        /// Segundos para verificar conexion de relojes
        /// </summary>
        public int CantidadMuestraBRIX
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "CantidadMuestraBRIX";
                    obj.PrmValue = _CantidadMuestraBRIX;
                    ValueChanged(obj, new EventArgs());
                }

                return _CantidadMuestraBRIX;
            }
            set
            {
                _CantidadMuestraBRIX = value;
            }
        }
        public decimal PorcentajeMuestraLote
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "PorcentajeMuestraLote";
                    obj.PrmValue = _PorcentajeMuestraLote;
                    ValueChanged(obj, new EventArgs());
                }

                return _PorcentajeMuestraLote;
            }
            set
            {
                _PorcentajeMuestraLote = value;
            }
        }
        /// <summary>
        /// Segundos para verificar conexion de relojes
        /// </summary>
        public decimal SegundosVerificaBiometrico
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "SegundosVerificaBiometrico";
                    obj.PrmValue = _SegundosVerificaBiometrico;
                    ValueChanged(obj, new EventArgs());
                }

                return _SegundosVerificaBiometrico;
            }
            set
            {
                _SegundosVerificaBiometrico = value;
            }
        }
        /// <summary>
        /// Temperatura minima para considerar fiebre
        /// </summary>
        public decimal TemperaturaVerificaFiebre
        {
            get
            {
                if (ValueChanged != null || _reloadParameter)
                {
                    GenParameterSystemCE obj = new GenParameterSystemCE();
                    obj.PrmName = "TemperaturaVerificaFiebre";
                    obj.PrmValue = TemperaturaVerificaFiebre;
                    ValueChanged(obj, new EventArgs());
                }

                return _TemperaturaVerificaFiebre;
            }
            set
            {
                _TemperaturaVerificaFiebre = value;
            }
        }
        #endregion
    }
}
