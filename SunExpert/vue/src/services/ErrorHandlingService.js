/**
 * Servicio para manejo centralizado de errores
 */
export default {
  /**
   * Procesa errores y proporciona mensajes consistentes
   * @param {Error|Object} error - Error capturado
   * @param {Function} alertFunction - Función para mostrar alertas (ej. this.$fun.alert)
   * @param {String} defaultMessage - Mensaje por defecto si no se puede determinar el error
   * @returns {String} Mensaje de error formateado
   */
  handleError(error, alertFunction = null, defaultMessage = "Ha ocurrido un error") {
    let errorMessage = defaultMessage;

    // Determinar el mensaje de error basado en el tipo de error
    if (error) {
      if (typeof error === 'string') {
        errorMessage = error;
      } else if (error.message) {
        errorMessage = error.message;
      } else if (error.response && error.response.data) {
        if (typeof error.response.data === 'string') {
          errorMessage = error.response.data;
        } else if (error.response.data.message) {
          errorMessage = error.response.data.message;
        } else if (error.response.data.error) {
          errorMessage = error.response.data.error;
        }
      }
    }

    // Si se proporcionó una función de alerta, mostrar el mensaje
    if (alertFunction && typeof alertFunction === 'function') {
      alertFunction(errorMessage, "warning");
    }

    return errorMessage;
  },

  /**
   * Ejecuta una operación con manejo de errores integrado
   * @param {Function} operation - Función asincrónica a ejecutar
   * @param {Function} alertFunction - Función para mostrar alertas
   * @param {Function} finallyCallback - Función a ejecutar al finalizar (opcional)
   * @param {String} errorMessage - Mensaje de error personalizado (opcional)
   * @param {Boolean} silentError - Si es true, no muestra alerta de error
   * @returns {Promise} Resultado de la operación
   */
  async executeWithErrorHandling(
    operation, 
    alertFunction, 
    finallyCallback = null,
    errorMessage = "Ha ocurrido un error",
    silentError = false
  ) {
    try {
      return await operation();
    } catch (error) {
      if (!silentError) {
        this.handleError(error, alertFunction, errorMessage);
      }
      throw error;
    } finally {
      if (finallyCallback && typeof finallyCallback === 'function') {
        finallyCallback();
      }
    }
  }
};