import WorkerService from "@/services/HumanResource/WorkerService";

export default {
  data() {
    return {
      conectadoBiometric: false,
      useConection: false,
      dataIP: "",
      dataPort: 4370,
      dataType: 1,
    };
  },
  methods: {
    async fn_connectFingerPrint() {
      await this.executeWithErrorHandling(async () => {
        const response = await WorkerService.connectFingerPrint(
          this.dataIP,
          this.dataPort,
          this.dataType,
          this.$fun.getUserID()
        );

        if (response.data.success) {
          this.conectadoBiometric = true;
          localStorage.setItem("biometricConnected", "true");
          localStorage.setItem("currentBiometricId", this.filterBiometricWorker.BieID);

          const selectedBiometric = this.itemsBiometric.find(
            (item) => item.BieID === this.filterBiometricWorker.BieID
          );
          if (selectedBiometric) {
            localStorage.setItem(
              "currentBiometricName",
              selectedBiometric.BieName || selectedBiometric.BieTxtDisplay
            );
          }

          this.$fun.alert("Conectado correctamente", "success");
          this.filterWorker.BieID = this.filterBiometricWorker.BieID;
        } else {
          this.conectadoBiometric = false;
          localStorage.setItem("biometricConnected", "false");
          localStorage.removeItem("currentBiometricId");
          localStorage.removeItem("currentBiometricName");
          this.$fun.alert("Ocurrió un error al conectar", "warning");
        }

        return response;
      }, "Error al conectar dispositivo biométrico");
    },

    async fn_disconnectFingerPrint() {
      await this.executeWithErrorHandling(async () => {
        const response = await WorkerService.disconnectFingerPrint(
          this.dataIP,
          this.dataPort,
          this.dataType,
          this.$fun.getUserID()
        );

        if (response.data.success) {
          this.conectadoBiometric = false;
          localStorage.setItem("biometricConnected", "false");
          localStorage.removeItem("currentBiometricId");
          localStorage.removeItem("currentBiometricName");
          this.$fun.alert("Desconectado correctamente", "success");
          this.filterWorker.BieID = 0;
        } else {
          this.$fun.alert("Ocurrió un error al desconectar", "warning");
        }

        this.conectadoBiometric = false;
        return response;
      }, "Error al desconectar dispositivo biométrico");
    },
  }
};