using System;
using System.Collections.Generic;
using SunExpert.Helper.Domain;
using SunExpert.Helper.Repository;
using SunExpert.Helper.ServiceInterface;

namespace SunExpert.Helper.Service
{
    public partial class GenParameterSystemService : IGenParameterSystemService
    {
        /// <summary>
        /// Instancia de la clase
        /// </summary>
        private static GenParameterSystemService _parameterSystemLoad = null;
        /// <summary>
        /// Indica si se instancio la clase
        /// </summary>
        private static bool _isLoadedDev = false;
        /// <summary>
        /// Lista de parametros de la instancia
        /// </summary>
        private ParameterSystemCE _parameters = null;

        /// <summary>
        /// Indica si se instancio la clase
        /// </summary>
        public static bool IsLoadedDev
        {
            get
            {
                return GenParameterSystemService._isLoadedDev;
            }
        }
        /// <summary>
        /// Lista de parametros de la instancia
        /// </summary>
        public ParameterSystemCE Parameters
        {
            set
            {
                _parameters = value;
            }
        }
        public ParameterSystemCE GetParameters()
        {
            return _parameters;
        }
        public GenParameterSystemService()
        {
            InitializeComponentDev();
            GenParameterSystemService._isLoadedDev = true;
        }

        /// <summary>
        /// Inicializa los componentes de la clase
        /// </summary>
        private void InitializeComponentDev()
        {
            //listado para todos los parametros
            _parameters = new ParameterSystemCE();
            _parameters.ValueChanged += new EventHandler(this.GenParameterSystem_ValueChanged);

            LoadParameters();
        }

        /// <summary>
        /// Instancia la clase
        /// </summary>
        /// <returns>Retorna un objeto de tipo UserAccessControlDev</returns>
        public static GenParameterSystemService GetInstanceDev()
        {
            _parameterSystemLoad = (_parameterSystemLoad != null ? _parameterSystemLoad : new GenParameterSystemService());
            return _parameterSystemLoad;
        }

        /// <summary>
        /// Carga por primera vez los parametros de sistema
        /// </summary>
        public void LoadParameters()
        {
            try
            {
                using (HelperUoW uow = new HelperUoW())
                {
                    try
                    {
                        List<GenParameterSystemIntCE> parametersInts = uow.HelperRepository.GenParametersSystemInt();
                        List<GenParameterSystemDateTimeCE> parametersDateTimes = uow.HelperRepository.GenParametersSystemDateTime();
                        List<GenParameterSystemDecimalCE> parametersDecimals = uow.HelperRepository.GenParametersSystemDecimal();
                        List<GenParameterSystemVarcharCE> parametersVarchar = uow.HelperRepository.GenParametersSystemVarchar();
                        List<GenParameterSystemTinyintCE> parametersTinyint = uow.HelperRepository.GenParametersSystemTinyint();

                        ////llenamos los parametros de tipo fecha y hora
                        foreach (var item in parametersDateTimes)
                        {
                            if (_parameters.GetType().GetProperty(item.PrmName) != null)
                                _parameters.GetType().GetProperty(item.PrmName).SetValue(_parameters, item.PrmValue, null);
                        }

                        //llenamos los parametros de tipo decimal
                        foreach (var item in parametersDecimals)
                        {
                            if (_parameters.GetType().GetProperty(item.PrmName) != null)
                                _parameters.GetType().GetProperty(item.PrmName).SetValue(_parameters, item.PrmValue, null);

                        }

                        //llenamos los parametros de tipo cadena
                        foreach (var item in parametersVarchar)
                        {
                            if (_parameters.GetType().GetProperty(item.PrmName) != null)
                                _parameters.GetType().GetProperty(item.PrmName).SetValue(_parameters, item.PrmValue, null);
                        }

                        //llenamos los parametros de tipo int
                        foreach (var item in parametersInts)
                        {
                            if (_parameters.GetType().GetProperty(item.PrmName) != null)
                                _parameters.GetType().GetProperty(item.PrmName).SetValue(_parameters, item.PrmValue, null);
                        }

                        //llenamos los parametros de tipo tinyint
                        foreach (var item in parametersTinyint)
                        {
                            if (_parameters.GetType().GetProperty(item.PrmName) != null)
                                _parameters.GetType().GetProperty(item.PrmName).SetValue(_parameters, item.PrmValue, null);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }   
                }
            }
            catch (Exception managedException)
            {
                throw managedException;
            }
        }

        private void GenParameterSystem_ValueChanged(object sender, EventArgs e)
        {
            GenParameterSystemCE parameter = (GenParameterSystemCE)sender;
        }
    }
}
