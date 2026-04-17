<template>
  <div>
    <!-- trabajadores -->
    <v-row>
      <v-col>
        <s-crud
          :single-row="false"
          :add="false"
          @add="addWorker($event)"
          noEdit
          saveList
          addNoFunction
          searchInput
          :rowDefault="false"
          :save="conectadoBiometric"
          @save="AsignarReloj()"
          @rowSelected="selectedWorker($event)"
          ref="gridWorker"
          title="Trabajadores"
          :config="configWorker"
          :filter="filterWorker"
          @doubleClick="assignWorker($event)"
        >
          <template v-slot:options>
            <v-tooltip bottom="">
              <template v-slot:activator="{ on }">
                <v-btn
                  v-on="on"
                  v-show="!useConection && !conectadoBiometric"
                  text
                  black
                  @click="openAsingToMuchBiometrics()"
                  small
                >
                  <v-icon style="font-size: 14px">mdi mdi-multicast</v-icon>
                </v-btn>
              </template>
              <span>Asignar a varios dispositivos</span>
            </v-tooltip>
          </template>
          <template v-slot:filter>
            <v-container>
              <v-row justify="center">
                <v-col lg="6">
                  <s-select-area v-model="filterWorker.AreID" label="Área" />
                </v-col>
                <v-col lg="6">
                  <v-checkbox
                    v-model="filterWorker.NoAssigned"
                    label="Sin asignar a dispositivos"
                    @change="WorkerNoAssigned()"
                    color="green"
                  ></v-checkbox>
                </v-col>
              </v-row>
            </v-container>
          </template>
          <template v-slot:WkrBiometricDevices="{ row }">
            <div>
              <v-chip
                v-for="(device, index) in row.BiometricEquipments"
                :key="index"
                color="green"
                style="margin: 1px; text-transform: uppercase; color: white"
                small
              >
                <span>{{ device.BieTxtDisplay }}</span>
              </v-chip>
              <v-chip
                v-if="row.BiometricEquipments.length === 0"
                color="#E2BA17"
                style="margin: 1px; text-transform: uppercase; color: white"
                small
              >
                <span>Sin asignar</span>
              </v-chip>
            </div>
          </template>
          <template v-slot:WkrActions="{ row }">
            <v-tooltip bottom="">
              <template v-slot:activator="{ on }">
                <v-btn
                  v-on="on"
                  v-show="row.BiometricEquipments.length > 0"
                  :disabled="conectadoBiometric && !useConection"
                  x-small
                  style="margin-right: 10px"
                  color="primary"
                  @click="AsgFingerPrint(row)"
                >
                  <v-icon style="font-size: 14px">fas fa-sync-alt</v-icon>
                </v-btn>
              </template>
              <span>Sincronizar a dispositivos</span>
            </v-tooltip>
            <v-tooltip bottom="">
              <template v-slot:activator="{ on }">
                <v-btn
                  v-on="on"
                  v-show="row.BiometricEquipments.length > 0"
                  :disabled="conectadoBiometric && !useConection"
                  x-small
                  style="margin-right: 10px"
                  color="red"
                  @click="openDialogOutOfBiometric(row)"
                >
                  <v-icon color="white" style="font-size: 14px"
                    >mdi mdi-delete-clock-outline</v-icon
                  >
                </v-btn>
              </template>
              <span>Retirar de dispositivos</span>
            </v-tooltip>
          </template>
        </s-crud>
      </v-col>
      <!-- ------------------------- -->
      <v-col>
        <s-crud
          :single-row="false"
          :add="false"
          @add="addBiometricWorker()"
          :rowDefault="false"
          @rowSelected="selectedBiometricWorker($event)"
          searchInput
          title="Trabajadores asignados al equipo biométrico"
          :config="configBiometricWorker"
          :filter="filterBiometricWorker"
          ref="gridBiometricWorker"
          :deleteNoFunction="true"
          :remove="conectadoBiometric && !useConection"
          @delete="deleteExecuted(itemsBiometricWorker)"
        >
          <template v-slot:options>
            <v-tooltip bottom="">
              <template v-slot:activator="{ on }">
                <v-btn v-on="on" text black @click="downloadExcelWorkers()" small>
                  <v-icon style="font-size: 14px">mdi-file-excel</v-icon>
                </v-btn>
              </template>
              <span>Exportar a Excel</span>
            </v-tooltip>
          </template>
          <template v-slot:filter>
            <v-container>
              <v-row>
                <v-col
                  ><s-select-generic
                    itemtext="BieTxtDisplay"
                    itemvalue="BieID"
                    id="BieID"
                    v-model="filterBiometricWorker.BieID"
                    :config="configSelectBiometric"
                    @change="selectedBiometric($event, filterBiometricWorker.BieID)"
                    :disabled="conectadoBiometric || useConection"
                  ></s-select-generic
                ></v-col>
                <v-col style="width: 100%">
                  <s-select-generic
                    itemtext="BieIP"
                    itemvalue="BieID"
                    id="BieIP"
                    v-model="filterBiometricWorker.BieID"
                    :config="configSelectBiometric"
                    disabled="disabled"
                  ></s-select-generic>
                </v-col>
                <v-col>
                  <v-btn
                    v-show="!conectadoBiometric && !useConection"
                    :disabled="useConection"
                    style="
                      height: 25px;
                      background-color: #1fbc07 !important;
                      color: #fff !important;
                    "
                    @click="fn_connectFingerPrint"
                    >Conectar</v-btn
                  >

                  <v-btn
                    v-show="conectadoBiometric && !useConection"
                    :disabled="useConection"
                    style="
                      height: 25px;
                      background-color: #ff0000 !important;
                      color: #fff !important;
                    "
                    @click="fn_disconnectFingerPrint"
                    >Desconectar</v-btn
                  >

                  <v-btn v-show="useConection" style="height: 25px">Conectando...</v-btn>
                </v-col>
              </v-row>
            </v-container>
          </template>
          <template v-slot:AsgAction="{ row }">
            <v-btn
              :disabled="!conectadoBiometric || useConection"
              x-small
              style="margin-right: 10px"
              :style="{
                color: 'white',
              }"
              color="green"
              @click="ShowFingers(row)"
            >
              <v-icon> mdi-fingerprint </v-icon>
            </v-btn>
          </template>
        </s-crud>
      </v-col>
    </v-row>

    <!-- Diálogos y componentes modales -->
    <v-dialog v-model="fingerPrint" max-width="800">
      <v-card :loading="!loadingFingerPrint">
        <s-toolbar
          :label="'HUELLAS EN RELOJ DE ' + WorkerSelected.BiwPersonName"
          color="#BAB6B5"
          :close="loadingFingerPrint"
          @close="closefingerPrint()"
          style="color: white"
        />
        <v-card-text>
          <v-row>
            <v-col>
              <fingerprint-display
                :fingers="fingers"
                :enabled="loadingFingerPrint"
                @finger-selected="selectFinger"
              />
            </v-col>
          </v-row>
        </v-card-text>
      </v-card>
    </v-dialog>

    <!-- Dialog de conexion a varios biométricos -->
    <v-dialog v-model="OpenMultipleBiometric" max-width="400px" persistent>
      <v-card>
        <s-toolbar
          :label="'ASIGNAR A VARIOS BIOMETRICOS'"
          color="#BAB6B5"
          :close="OpenMultipleBiometric"
          @close="OpenMultipleBiometric = false"
          style="color: white"
        />
        <v-card-text>
          <v-row>
            <!-- recorrer en un foreach los dispositivos biometricos para seleccionar mediante un checkbox -->
            <v-col
              v-for="(biometric, index) in itemsBiometric"
              :key="index"
              class="d-flex justify-center"
            >
              <v-checkbox
                v-model="biometric.checked"
                :label="biometric.BieTxtDisplay"
                color="blue"
                style="min-width: 150px"
                @change="updateBiometricsSelected(biometric)"
              ></v-checkbox>
            </v-col>
          </v-row>
        </v-card-text>
        <v-card-actions class="d-flex justify-center">
          <v-btn color="" @click="AsingToMuchBiometrics()">Asignar</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Dialog de quitar de varios biométricos -->
    <v-dialog v-model="openOutOfBiometric" max-width="400px">
      <v-card>
        <s-toolbar
          :label="'RETIRAR DE VARIOS BIOMETRICOS'"
          color="#BAB6B5"
          :close="openOutOfBiometric"
          @close="closeDialogOutOfBiometric()"
          style="color: white"
        />
        <v-card-text>
          <v-row>
            <v-col
              v-for="(biometric, index) in biometricOfWorker"
              :key="index"
              class="d-flex justify-center"
            >
              <v-checkbox
                v-model="biometric.checked"
                :label="biometric.BieTxtDisplay"
                color="blue"
                style="min-width: 150px"
                @change="updateBiometricsSelected(biometric)"
              ></v-checkbox>
            </v-col>
          </v-row>
        </v-card-text>
        <v-card-actions class="d-flex justify-center">
          <v-btn color="red" style="color: white" @click="RemoveToMuchBiometrics()"
            >Remover</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Diálogo de escaneo de huella -->
    <v-dialog v-model="fingerprintScan" max-width="300px" persistent>
      <v-card>
        <v-card-title class="d-flex justify-center" style="background-color: #fadf9b">
          <span class="headline">{{
            fingerprintScan ? "Captura Huella" : "Esperando...."
          }}</span>
        </v-card-title>
        <v-card-text style="margin-top: 5px">
          <div class="d-flex justify-center">
            <!-- Icono de huella con animación de escaneo -->
            <div class="fingerprint-icon-container">
              <v-img
                src="@/assets/FingrPrint.png"
                alt="Fingerprint Icon"
                class="fingerprint-icon"
                max-height="150"
                max-width="150"
                v-if="scanning"
                :style="{
                  backgroundColor: fingerprintScan
                    ? '#ffcec7'
                    : captured
                    ? '#d5fb9f'
                    : 'transparent',
                }"
              >
                <v-progress-linear
                  v-if="scanning"
                  indeterminate
                  color="red"
                  class="scanning-line"
                  :style="{ height: '10px' }"
                />
              </v-img>
              <v-progress-linear
                v-if="scanning"
                indeterminate
                color="red"
                class="scanning-line"
                :style="{ height: '10px' }"
              />
              <!-- Check verde cuando la huella se haya capturado correctamente -->
              <v-icon
                v-if="captured"
                color="green"
                class="capture-success"
                style="font-size: 50px"
              >
                mdi-check-circle
              </v-icon>
            </div>
          </div>
        </v-card-text>
        <v-card-actions class="d-flex justify-center">
          <v-btn color="" @click="CloseFootprint" :disabled="captured"> Cerrar </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Diálogo de error -->
    <error-dialog
      v-model="showError"
      :message="showErrorMessage"
      :items="errorUsers"
      :headers="errorHeaders"
    />

    <!-- Loader -->
    <Loader
      v-if="isLoading"
      :counter="true"
      :item="progressCounter"
      :total="progressTotal"
    />
  </div>
</template>

<script>
import WorkerService from "../../../services/HumanResource/WorkerService";
import _sBiometricEquipmentService from "../../../services/HumanResource/BiometricEquipmentService";
import _sBiometricWorkerService from "../../../services/HumanResource/BiometricWorkerService";
import ErrorHandlingService from "@/services/ErrorHandlingService";
import Loader from "@/components/Layout/Loader.vue";
import FingerprintDisplay from "@/components/HumanResource/FingerprintDisplay.vue";
import ErrorDialog from "@/components/HumanResource/ErrorDialog.vue";
import biometricConnectionMixin from "@/utils/biometricConnectionMixin";
import { FINGER_POSITIONS, ERROR_HEADERS } from "@/constants/biometricConstants";

export default {
  name: "BiometricWorker",
  components: {
    Loader,
    FingerprintDisplay,
    ErrorDialog,
  },
  mixins: [biometricConnectionMixin],
  data() {
    return {
      showError: false,
      showErrorMessage: "",
      errorHeaders: ERROR_HEADERS,
      OpenMultipleBiometric: false,
      openOutOfBiometric: false,
      progressCounter: 0,
      progressTotal: 0,
      isLoading: false,
      errorUsers: [],
      loadingFingerPrint: false,
      fingerprintScan: false,
      fingerPrint: false,
      captured: false,
      scanning: false,
      fingers: FINGER_POSITIONS.map((fp) => ({
        id: fp.id,
        position: fp.position,
        style: {},
        isActive: false,
        isInBiometric: false,
        isInDB: false,
      })),
      selectedFinger: null,
      Name: "",
      Password: "",
      Privilege: 0,
      Enabled: true,
      data: {
        MachineNumber: 1,
        EnrollNumber: "0",
        FingerIndex: null,
        Flag: 0,
        TemplateData: "",
      },
      idfingersDB: [],
      BiometricsSelected: [],
      WorkersSelected: [],
      WorkerSelected: 0,
      WorkerBioSelected: 0,
      itemsWorker: [],
      itemsBiometric: [],
      itemsBiometricWorker: [],
      selectionBefore: [],
      biometricOfWorker: [],
      filterBiometric: {},
      biometricId: 0,
      filterWorker: {
        AreID: 0,
        NoAssigned: false,
        BieID: 0,
      },
      filterBiometricWorker: {
        BieID: 0,
      },
      configWorker: {
        service: WorkerService,
        model: {
          WkrID: "ID",
          WkrBiometricDevices: "",
        },
        headers: [
          { text: "Dni", value: "PrsDocumentNumber", sortable: true },
          { text: "Trabajador", value: "WkrName", sortable: false },
          { text: "Area", value: "AreName", sortable: true },
          {
            text: "Dispositivos asignados",
            value: "WkrBiometricDevices",
            sortable: false,
            width: "200px",
            align: "center",
          },
          {
            text: "Acciones",
            value: "WkrActions",
            sortable: false,
            align: "center",
          },
        ],
        listWorkersHeaders: [
          { text: "Trabajador", value: "WkrName", sortable: true },
          { text: "Area", value: "AreName", sortable: true },
        ],
      },
      configBiometricWorker: {
        service: _sBiometricWorkerService,
        model: {
          BiwID: "ID",
          AreID: "int",
          AsgAction: "",
        },
        headers: [
          { text: "Dni", value: "PrsDocumentNumber", sortable: true },
          { text: "Trabajador", value: "BiwPersonName" },
          {
            text: "Txt de la Pantalla",
            value: "BiwBiometricDisplay",
          },
          {
            text: "Acciones",
            value: "AsgAction",
            sortable: false,
            align: "center",
          },
        ],
      },
      configSelectBiometric: {
        url: _sBiometricEquipmentService.list(),
        params: {},
        title: "Biométrico",
      },
    };
  },
  computed: {
    getBiometricDevices() {
      return (row) => {
        return row.BiometricDevices ? row.BiometricDevices.split(",") : [];
      };
    },
  },
  methods: {
    handleError(error, message = "Ha ocurrido un error") {
      return ErrorHandlingService.handleError(error, this.$fun.alert, message);
    },

    async executeWithErrorHandling(operation, message, finallyCallback = null) {
      this.useConection = true;
      try {
        return await ErrorHandlingService.executeWithErrorHandling(
          operation,
          this.$fun.alert,
          finallyCallback ||
            (() => {
              this.useConection = false;
            }),
          message
        );
      } catch (error) {
        return { success: false };
      }
    },

    openErrorDialog(message) {
      this.showErrorMessage = message;
      this.showError = true;
    },
    // Gestión de trabajadores y biométricos
    async deleteExecuted(itemsBiometricWorker) {
      if (itemsBiometricWorker.length === 0) {
        this.$fun.alert("No hay trabajadores seleccionados para eliminar", "warning");
        return;
      }

      this.isLoading = true;
      this.useConection = true;
      this.errorUsers = [];
      this.progressCounter = 0;
      this.progressTotal = itemsBiometricWorker.length;

      try {
        for (const event of itemsBiometricWorker) {
          event.SecStatus = 0;
          try {
            await WorkerService.deleteUserFingerPrint(
              event.type,
              1,
              event.WkrID,
              this.$fun.getUserID()
            );

            await _sBiometricWorkerService.save(event, this.$fun.getUserID());
            this.progressCounter++;
          } catch (error) {
            event.SecStatus = 1;
            this.errorUsers.push({
              DNI: event.PrsDocumentNumber,
              Nombres: event.BiwPersonName || event.WkrName,
              Dispositivo: localStorage.getItem("currentBiometricName") || "",
              Error: error.message || "Error al eliminar huellas",
            });
          }
        }

        if (this.errorUsers.length > 0) {
          this.openErrorDialog("Los siguientes trabajadores no pudieron ser eliminados:");
        } else {
          this.$fun.alert("Proceso completado correctamente", "success");
        }
      } catch (error) {
        this.handleError(error, "Error al eliminar huellas");
      } finally {
        this.$refs.gridBiometricWorker.refresh();
        this.$refs.gridWorker.refresh();
        this.useConection = false;
        this.isLoading = false;
      }
    },

    // Funciones de selección y mantenimiento de listas
    addWorker() {
      this.selectionBefore.forEach((element) => {
        if (!this.itemsWorker.includes(element)) this.itemsWorker.push(element);
      });
    },

    addBiometricWorker() {
      this.selectionBefore.forEach((element) => {
        if (!this.itemsBiometricWorker.includes(element))
          this.itemsBiometricWorker.push(element);
      });
    },

    selectedWorker(items) {
      this.itemsWorker = items;
    },

    selectedBiometricWorker(items) {
      this.itemsBiometricWorker = items;
    },

    selectedBiometric(items, newBieID) {
      this.itemsBiometric = items;

      const selectedBiometric = this.itemsBiometric.find(
        (item) => item.BieID === newBieID
      );

      if (selectedBiometric && selectedBiometric.BieIP) {
        this.dataIP = selectedBiometric.BieIP;
        this.dataPort = parseInt(selectedBiometric.BiePortIP);
        this.dataType = selectedBiometric.BieModel;
      } else if (this.itemsBiometric.length > 0) {
        this.dataIP = this.itemsBiometric[0].BieIP;
        this.dataPort = parseInt(this.itemsBiometric[0].BiePortIP);
        this.dataType = this.itemsBiometric[0].BieModel;
      }
    },

    // Funciones de gestión de huellas
    async AsgFingerPrint(row) {
      if (!row.BiometricEquipments || row.BiometricEquipments.length === 0) {
        this.$fun.alert("El trabajador no tiene dispositivos asignados", "warning");
        return;
      }

      this.isLoading = true;
      this.errorUsers = [];
      this.progressCounter = 0;
      this.progressTotal = row.BiometricEquipments.length;

      try {
        for (const element of row.BiometricEquipments) {
          this.progressCounter++;

          try {
            // Conectar al dispositivo
            await WorkerService.connectFingerPrint(
              element.BieIP,
              element.BiePortIP,
              element.BieModel,
              this.$fun.getUserID()
            );

            // Cargar huellas del trabajador
            const r = await _sBiometricWorkerService.listFingerPrintUser(
              row.NtpID,
              this.$fun.getUserID()
            );

            if (r.status !== 200 || !r.data || r.data.length === 0) {
              throw new Error("No se encontraron huellas para sincronizar");
            }
            // Registrar huellas una por una
            for (const fingerprint of r.data) {
              try {
                this.data = {
                  EnrollNumber: String(row.WkrID),
                  FingerIndex: fingerprint.WfpTypeFinger,
                  TemplateData: fingerprint.NtpValue,
                  type: element.BieModel,
                };

                await WorkerService.addFingerPrint(this.data, this.$fun.getUserID());
              } catch (fpError) {
                throw new Error(
                  `Error al registrar huella tipo ${fingerprint.WfpTypeFinger}: ${fpError.message}`
                );
              }
            }
          } catch (error) {
            this.errorUsers.push({
              DNI: row.PrsDocumentNumber,
              Nombres: row.WkrName,
              Dispositivo: element.BieTxtDisplay || element.BieIP,
              Error: error.message || "Error desconocido",
            });
          } finally {
            try {
              await WorkerService.disconnectFingerPrint(
                element.BieIP,
                element.BiePortIP,
                element.BieModel,
                this.$fun.getUserID()
              );
            } catch (disconnectError) {
              console.error("Error al desconectar dispositivo:", disconnectError);
            }
          }
        }

        // Mostrar resumen de errores
        if (this.errorUsers.length > 0) {
          this.openErrorDialog(
            "Algunos dispositivos presentaron problemas durante la sincronización"
          );
        } else {
          this.$fun.alert("Sincronización completada correctamente", "success");
        }
      } catch (error) {
        this.$fun.alert(`Error general: ${error.message}`, "error");
      } finally {
        this.useConection = false;
        this.isLoading = false;
      }
    },

    async AsignarReloj() {
      if (this.itemsWorker.length === 0) {
        this.$fun.alert("No hay trabajadores seleccionados para asignar", "warning");
        return;
      }

      this.isLoading = true;
      this.useConection = true;
      this.progressCounter = 0;
      this.progressTotal = this.itemsWorker.length;
      const usersRegister = [...this.itemsWorker];
      const biometric_Id = this.filterBiometricWorker.BieID;
      this.errorUsers = [];

      try {
        for (const user of usersRegister) {
          try {
            const r = await _sBiometricWorkerService.listFingerPrintUser(
              user.NtpID,
              this.$fun.getUserID()
            );

            if (r.data.length > 0) {
              this.data.EnrollNumber = String(user.WkrID);
              this.Name = user.WkrName;

              const response = await WorkerService.addUserFingerPrint(
                this.dataType,
                this.data.MachineNumber || 1,
                this.data.EnrollNumber,
                this.Name,
                this.Password,
                this.Privilege,
                this.Enabled,
                this.$fun.getUserID()
              );

              if (response.data.success) {
                if (biometric_Id !== 0) {
                  await _sBiometricWorkerService.addBiometricWorker(
                    user.WkrID,
                    biometric_Id,
                    this.$fun.getUserID()
                  );
                }

                if (r.status === 200) {
                  for (const fingerprint of r.data) {
                    this.data.type = this.dataType;
                    this.data.FingerIndex = fingerprint.WfpTypeFinger;
                    this.data.TemplateData = fingerprint.NtpValue;

                    await WorkerService.addFingerPrint(this.data, this.$fun.getUserID());
                  }
                }
              } else {
                throw new Error(`Error al procesar el usuario ${this.Name}`);
              }
            } else {
              this.errorUsers.push({
                DNI: user.PrsDocumentNumber,
                Nombres: user.BiwPersonName || user.WkrName,
                Dispositivo: localStorage.getItem("currentBiometricName") || "",
                Error: "No se encontraron huellas para sincronizar",
              });
            }
          } catch (error) {
            this.errorUsers.push({
              DNI: user.PrsDocumentNumber,
              Nombres: user.BiwPersonName || user.WkrName,
              Dispositivo: localStorage.getItem("currentBiometricName") || "",
              Error: error.message || "Error desconocido",
            });
          }

          this.progressCounter++;
        }

        if (this.errorUsers.length > 0) {
          this.openErrorDialog("Los siguientes trabajadores no pudieron ser asignados");
        } else {
          this.$fun.alert("Proceso completado correctamente", "success");
        }
      } catch (error) {
        this.handleError(error, "Error en la asignación de trabajadores");
      } finally {
        this.isLoading = false;
        this.useConection = false;
        this.$refs.gridBiometricWorker.refresh();
        this.$refs.gridWorker.refresh();
      }
    },

    assignWorker(worker) {
      if (!this.itemsWorker.includes(worker)) this.itemsWorker.push(worker);
    },

    // Gestión de huellas digitales
    selectFinger(index) {
      if (this.fingers[index].isInBiometric) {
        this.handleDeleteFinger(index);
      } else {
        this.handleRegisterFinger(index);
      }
    },

    async handleDeleteFinger(index) {
      const result = await this.$fun.alert("¿Eliminar huella?", "question");
      if (!result.isConfirmed) return;
      this.loadingFingerPrint = false;
      await this.executeWithErrorHandling(
        async () => {
          const response = await WorkerService.deleteFingerPrint(
            this.dataType,
            this.data.MachineNumber || 1,
            this.WorkerSelected.WkrID,
            index,
            this.$fun.getUserID()
          );

          if (response.data.success) {
            this.$fun.alert("Huella eliminada correctamente", "success");
            this.fingers[index].isInBiometric = false;
            this.fingers[index].isActive = false;
          } else {
            throw new Error("Error al eliminar la huella");
          }

          return response;
        },
        "Error al eliminar huella",
        () => {
          this.loadingFingerPrint = true;
        }
      ).finally(() => {
        this.useConection = false;
      });
    },

    async handleRegisterFinger(index) {
      const result = await this.$fun.alert("¿Registrar nueva huella?", "question");
      if (!result.isConfirmed) return;

      this.fingerprintScan = true;
      this.scanning = true;
      this.captured = false;

      await this.executeWithErrorHandling(
        async () => {
          const response = await WorkerService.readFingerPrint(
            this.dataType,
            this.data.MachineNumber || 1,
            this.WorkerSelected.WkrID,
            index,
            this.$fun.getUserID()
          );

          if (response.data.success) {
            this.captured = true;
            this.$fun.alert("Huella registrada correctamente", "success");
            this.fingers[index].isActive = true;
            this.fingers[index].isInBiometric = true;

            const fpResponse = await WorkerService.getFingerPrint(
              this.dataType,
              this.data.MachineNumber || 1,
              this.WorkerSelected.WkrID,
              index,
              this.$fun.getUserID()
            );

            this.WorkerSelected.WfpTypeFinger = index;

            await WorkerService.saveFingerPrint(
              this.WorkerSelected,
              fpResponse.data.fingerPrint,
              this.$fun.getUserID()
            );

            this.fingers[index].isInDB = true;
            this.$fun.alert("Huella guardada en base de datos", "success");
          } else {
            throw new Error("Error al registrar la huella");
          }

          return response;
        },
        "Error al registrar huella",
        () => {
          this.fingerprintScan = false;
        }
      )
        .catch((error) => {
          this.$fun.alert(error.message, "error");
        })
        .finally(() => {
          this.scanning = false;
          this.fingerprintScan = false;
          this.useConection = false;
        });
    },

    CloseFootprint() {
      this.fingerprintScan = false;
      this.captured = false;
      this.scanning = false;
    },

    async ShowFingers(row) {
      this.fingerPrint = true;
      this.WorkerSelected = row;
      this.loadingFingerPrint = false;

      // Resetear estado de las huellas
      this.fingers.forEach((element) => {
        element.isActive = false;
        element.isInBiometric = false;
        element.isInDB = false;
      });

      try {
        const dbResponse = await _sBiometricWorkerService.listFingerPrintUser(
          this.WorkerSelected.NtpID,
          this.$fun.getUserID()
        );

        if (dbResponse.status === 200) {
          this.idfingersDB = dbResponse.data.map((x) => x.WfpTypeFinger);

          this.fingers.forEach((finger) => {
            finger.isInDB = this.idfingersDB.includes(finger.id);
          });
        }

        const response = await WorkerService.listFingerPrintUserInBiometric(
          this.WorkerSelected.WkrID,
          this.dataType,
          this.$fun.getUserID()
        );

        if (response.data.success) {
          response.data.idfingers.forEach((id) => {
            if (id >= 0 && id < this.fingers.length) {
              this.fingers[id].isInBiometric = true;
              if (this.fingers[id].isInDB) {
                this.fingers[id].isActive = true;
              }
            }
          });
        }
      } catch (error) {
        this.handleError(
          error,
          `Error al cargar huellas de ${this.WorkerSelected.BiwPersonName}`
        );
      } finally {
        this.loadingFingerPrint = true;
      }
    },

    closefingerPrint() {
      this.fingerPrint = false;
      this.loadingFingerPrint = false;
      this.fingers.forEach((element) => {
        element.isActive = false;
      });
    },

    // Descarga de datos y filtros
    async downloadExcelWorkers() {
      const result = await this.$fun.alert("¿Seguro de descargar?", "question");
      if (!result.value) return;

      try {
        const response = await _sBiometricWorkerService.listWorkersByBiometric(
          this.filterBiometricWorker.BieID,
          this.$fun.getUserID()
        );

        if (response.status === 200) {
          if (response.data.length === 0) {
            this.$fun.alert(
              "No hay trabajadores asignados al equipo biométrico",
              "warning"
            );
            return;
          }

          const excelData = response.data.map((resp) => ({
            DNI: resp.PrsDocumentNumber,
            TRABAJADOR: resp.BiwPersonName,
            BIOMETRICO: resp.BiwBiometricDisplay,
          }));

          const excelResponse = await _sBiometricWorkerService.WorkersConvertExcel(
            excelData,
            this.$fun.getUserID()
          );

          this.$fun.downloadFile(
            excelResponse.data,
            this.$const.TypeFile.EXCEL,
            this.$fun.getUserID()
          );
        }
      } catch (error) {
        this.handleError(error, "Error al descargar Excel");
      }
    },

    WorkerNoAssigned() {
      if (this.conectadoBiometric) {
        this.filterWorker.BieID = this.filterBiometricWorker.BieID;
      } else {
        this.filterWorker.BieID = 0;
      }
    },

    openAsingToMuchBiometrics() {
      if (this.itemsWorker.length === 0) {
        this.$fun.alert("No hay trabajadores seleccionados para asignar", "warning");
        return;
      }
      // Resetear la selección previa
      this.BiometricsSelected = [];

      // Inicializar todas las propiedades 'checked' a false
      this.itemsBiometric.forEach((biometric) => {
        biometric.checked = false;
      });

      this.OpenMultipleBiometric = true;
    },
    async AsingToMuchBiometrics() {
      if (this.BiometricsSelected.length === 0) {
        this.$fun.alert("No hay biométricos seleccionados para asignar", "warning");
        return;
      }
      await this.$fun
        .alert("¿Asignar a los biométricos seleccionados?", "question")
        .then(async (result) => {
          if (result.isConfirmed) {
            try {
              this.isLoading = true;
              this.errorUsers = [];
              this.progressCounter = 0;
              this.progressTotal = this.BiometricsSelected.length;

              // Conectar a los dispositivos biométricos seleccionados
              for (const biometric of this.BiometricsSelected) {
                try {
                  const conectToBiometric = await WorkerService.connectFingerPrint(
                    biometric.BieIP,
                    biometric.BiePortIP,
                    biometric.BieModel,
                    this.$fun.getUserID()
                  );
                  if (!conectToBiometric.data.success) {
                    this.errorUsers.push({
                      Dispositivo: biometric.BieTxtDisplay || biometric.BieIP,
                      Error: "Error al conectar al dispositivo",
                    });
                    continue;
                  } else {
                    for (const worker of this.itemsWorker) {
                      try {
                        //listar las huellas del trabajador
                        const r = await _sBiometricWorkerService.listFingerPrintUser(
                          worker.NtpID,
                          this.$fun.getUserID()
                        );
                        if (r.status !== 200 || !r.data || r.data.length === 0) {
                          this.errorUsers.push({
                            DNI: worker.PrsDocumentNumber,
                            Nombres: worker.WkrName || worker.BiwPersonName,
                            Dispositivo: biometric.BieTxtDisplay || biometric.BieIP,
                            Error: "No se encontraron huellas para sincronizar",
                          });
                          continue;
                        } else {
                          const response = await WorkerService.addUserFingerPrint(
                            biometric.BieModel,
                            biometric.MachineNumber || 1,
                            worker.WkrID,
                            worker.WkrName,
                            this.Password,
                            this.Privilege,
                            this.Enabled,
                            this.$fun.getUserID()
                          );

                          if (response.data.success) {
                            const response = await _sBiometricWorkerService.addBiometricWorker(
                              worker.WkrID,
                              biometric.BieID,
                              this.$fun.getUserID()
                            );
                            if (response.status === 200) {
                              for (const fingerprint of r.data) {
                                this.data = {
                                  EnrollNumber: String(worker.WkrID),
                                  FingerIndex: fingerprint.WfpTypeFinger,
                                  TemplateData: fingerprint.NtpValue,
                                  type: biometric.BieModel,
                                };

                                await WorkerService.addFingerPrint(
                                  this.data,
                                  this.$fun.getUserID()
                                );
                              }
                            } else {
                              throw new Error("Error al asignar trabajador a biométrico");
                            }
                          } else {
                            throw new Error("Error al asignar trabajador");
                          }
                        }
                      } catch (error) {
                        this.errorUsers.push({
                          DNI: worker.PrsDocumentNumber,
                          Nombres: worker.WkrName || worker.BiwPersonName,
                          Dispositivo: biometric.BieTxtDisplay || biometric.BieIP,
                          Error: error.message || "Error al asignar trabajador",
                        });
                      }
                    }
                  }
                } catch (error) {
                  this.errorUsers.push({
                    Dispositivo: biometric.BieTxtDisplay || biometric.BieIP,
                    Error: "Error al conectar al dispositivo",
                  });
                }
                this.progressCounter++;
              }
            } catch (error) {
              this.handleError(error, "Error general en la asignación y sincronización");
            } finally {
              //esperan 2 segundos para que se refleje el cambio
              this.$refs.gridBiometricWorker.refresh();
              this.$refs.gridWorker.refresh();
              setTimeout(() => {
                if (this.errorUsers.length > 0) {
                  this.openErrorDialog(
                    "Algunos trabajadores no pudieron ser asignados o sincronizados. Verifique los errores."
                  );
                } else {
                  this.$fun.alert("Proceso completado correctamente", "success");
                }
                this.isLoading = false;
                this.OpenMultipleBiometric = false;
              }, 1000);
            }
          }
        });
    },
    updateBiometricsSelected(item) {
      const index = this.BiometricsSelected.findIndex(
        (biometric) => biometric.BieID === item.BieID
      );

      // Si el checkbox está marcado pero no está en el array, lo agregamos
      if (item.checked && index === -1) {
        this.BiometricsSelected.push(item);
      }
      // Si el checkbox está desmarcado pero está en el array, lo quitamos
      else if (!item.checked && index !== -1) {
        this.BiometricsSelected.splice(index, 1);
      }
    },
    openDialogOutOfBiometric(item) {
      this.WorkerSelected = item;
      this.biometricOfWorker = item.BiometricEquipments;

      // Resetear la selección previa
      this.BiometricsSelected = [];

      // Inicializar todas las propiedades 'checked' a false
      this.biometricOfWorker.forEach((biometric) => {
        biometric.checked = false;
      });

      this.openOutOfBiometric = true;
    },
    closeDialogOutOfBiometric() {
      this.openOutOfBiometric = false;
    },
    RemoveToMuchBiometrics() {
      if (this.BiometricsSelected.length === 0) {
        this.$fun.alert("No hay biométricos seleccionados para eliminar", "warning");
        return;
      }
      this.$fun
        .alert("¿Eliminar los trabajadores de biometricos seleccionados?", "question")
        .then(async (result) => {
          if (result.isConfirmed) {
            try {
              this.isLoading = true;
              this.errorUsers = [];
              this.progressCounter = 0;
              this.progressTotal = this.BiometricsSelected.length;
              //conectar a los dispositivos biométricos seleccionados
              for (const biometric of this.BiometricsSelected) {
                try {
                  const conectToBiometric = await WorkerService.connectFingerPrint(
                    biometric.BieIP,
                    biometric.BiePortIP,
                    biometric.BieModel,
                    this.$fun.getUserID()
                  );
                  if (!conectToBiometric.data.success) {
                    this.errorUsers.push({
                      Dispositivo: biometric.BieTxtDisplay || biometric.BieIP,
                      Error: "Error al conectar al dispositivo",
                    });
                    continue;
                  } else {
                    try {
                      const response = await WorkerService.deleteUserFingerPrint(
                        biometric.BieModel,
                        1,
                        this.WorkerSelected.WkrID,
                        this.$fun.getUserID()
                      );
                      if (response.status === 200) {
                        this.WorkerSelected.SecStatus = 0;
                        let event = {
                          BiwID: 0,
                          WkrID: this.WorkerSelected.WkrID,
                          BieID: biometric.BieID,
                          SecStatus: 0,
                          UsrCreateID: 0,
                        };
                        try {
                          await _sBiometricWorkerService.ChangeStatusBiometricWorker(
                            event,
                            this.$fun.getUserID()
                          );
                        } catch (error) {
                          this.errorUsers.push({
                            DNI: this.WorkerSelected.PrsDocumentNumber,
                            Nombres:
                              this.WorkerSelected.WkrName ||
                              this.WorkerSelected.BiwPersonName,
                            Dispositivo: biometric.BieTxtDisplay || biometric.BieIP,
                            Error:
                              error.message || "Error al eliminar trabajador de Sistema",
                          });
                        }
                      } else {
                        throw new Error("Error al eliminar trabajador de biométrico");
                      }
                    } catch (error) {
                      this.errorUsers.push({
                        DNI: this.WorkerSelected.PrsDocumentNumber,
                        Nombres:
                          this.WorkerSelected.WkrName ||
                          this.WorkerSelected.BiwPersonName,
                        Dispositivo: biometric.BieTxtDisplay || biometric.BieIP,
                        Error:
                          error.message || "Error al eliminar trabajador de biométrico",
                      });
                    }
                    try {
                      await WorkerService.disconnectFingerPrint(
                        biometric.BieIP,
                        biometric.BiePortIP,
                        biometric.BieModel,
                        this.$fun.getUserID()
                      );
                    } catch (disconnectError) {
                      console.error("Error al desconectar dispositivo:", disconnectError);
                    }
                  }
                } catch (error) {
                  this.errorUsers.push({
                    Dispositivo: biometric.BieTxtDisplay || biometric.BieIP,
                    Error: "Error al conectar al dispositivo",
                  });
                }
                this.progressCounter++;
              }
            } catch (error) {
              this.handleError(error, "Error al eliminar biométricos");
            } finally {
              //esperan 2 segundos para que se refleje el cambio
              this.$refs.gridBiometricWorker.refresh();
              this.$refs.gridWorker.refresh();
              setTimeout(() => {
                if (this.errorUsers.length > 0) {
                  this.openErrorDialog(
                    "Algunos trabajadores no pudieron ser eliminados. Verifique los errores."
                  );
                } else {
                  this.$fun.alert("Proceso completado correctamente", "success");
                }
                this.isLoading = false;
                this.openOutOfBiometric = false;
              }, 1000);
            }
          }
        });
    },
  },
  async mounted() {
    try {
      // Verificar si hay una conexión previa almacenada
      const biometricConnected = localStorage.getItem("biometricConnected") === "true";
      const biometricId = localStorage.getItem("currentBiometricId");

      if (biometricConnected && biometricId) {
        this.filterBiometricWorker.BieID = parseInt(biometricId);

        // Obtener los datos del biométrico
        const response = await _sBiometricEquipmentService.isConnected(
          this.$fun.getUserID()
        );

        if (response.data) {
          this.selectedBiometric([response.data], response.data.BieID);

          // Reconectar con el dispositivo
          const reconnectResponse = await WorkerService.reconectFingerPrint(
            response.data.BieIP,
            response.data.BiePortIP,
            response.data.BieModel,
            this.$fun.getUserID()
          );

          this.conectadoBiometric = reconnectResponse.data.success;
          this.$refs.gridBiometricWorker.refresh();
        }
      }
    } catch (error) {
      this.handleError(error, "Error al verificar estado de conexión del dispositivo");
      localStorage.removeItem("biometricConnected");
      localStorage.removeItem("currentBiometricId");
      localStorage.removeItem("currentBiometricName");
    }
  },
};
</script>

<style scoped>
.fingerprint-icon-container {
  position: relative;
  display: flex;
  justify-content: center;
  align-items: center;
  width: 150px;
  height: 150px;
}

.fingerprint-icon {
  transition: background-color 0.3s ease;
  border-radius: 50%;
  padding: 5px;
}

.scanning-line {
  position: absolute;
  width: 100%;
  top: 50%;
  transform: translateY(-50%);
}

.capture-success {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  z-index: 10;
}
</style>
