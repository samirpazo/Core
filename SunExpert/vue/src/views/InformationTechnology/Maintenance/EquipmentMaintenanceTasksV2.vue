<template>
  <div class="maintenance-tasks-v2">
    <v-container fluid class="pa-0">
      <v-row no-gutters>
        <v-col cols="12">
          <!-- CRUD Principal -->
          <div class="px-6 py-4">
            <s-crud
              title="Gestión de Tareas de Mantenimiento"
              ref="scrud"
              :config="config"
              :filter="filter"
              searchInput
              @loaded="onDataLoaded"
              :rowDefault="false"
            >
              <!-- Slot para Acciones de Proceso -->
              <template v-slot:actions="{ row }">
                <div class="d-flex align-center" v-if="row">
                  <!-- Botón Iniciar -->
                  <v-tooltip bottom v-if="row.StatusMaintenance == 1">
                    <template v-slot:activator="{ on }">
                      <v-btn
                        v-on="on"
                        icon
                        small
                        color="success"
                        @click="handleProcessAction(row, 2, 'iniciar')"
                      >
                        <v-icon small>mdi-play</v-icon>
                      </v-btn>
                    </template>
                    <span>Iniciar</span>
                  </v-tooltip>

                  <!-- Botón Pausar (Verde -> Naranja) -->
                  <v-tooltip bottom v-if="row.StatusMaintenance == 2">
                    <template v-slot:activator="{ on }">
                      <v-btn
                        v-on="on"
                        icon
                        small
                        color="orange"
                        @click="handleProcessAction(row, 8, 'pausar')"
                      >
                        <v-icon small>mdi-pause-circle-outline</v-icon>
                      </v-btn>
                    </template>
                    <span>Pausar</span>
                  </v-tooltip>

                  <!-- Botón Reanudar (Naranja -> Verde) -->
                  <v-tooltip bottom v-if="row.StatusMaintenance == 8">
                    <template v-slot:activator="{ on }">
                      <v-btn
                        v-on="on"
                        icon
                        small
                        color="teal"
                        @click="handleProcessAction(row, 2, 'reanudar')"
                      >
                        <v-icon small>mdi-play-circle-outline</v-icon>
                      </v-btn>
                    </template>
                    <span>Reanudar</span>
                  </v-tooltip>

                  <!-- Botón Terminar -->
                  <v-tooltip
                    bottom
                    v-if="
                      row &&
                      (row.StatusMaintenance == 2 || row.StatusMaintenance == 8)
                    "
                  >
                    <template v-slot:activator="{ on }">
                      <v-btn
                        v-on="on"
                        icon
                        small
                        color="error"
                        @click="handleProcessAction(row, 3, 'finalizar')"
                      >
                        <v-icon small>mdi-stop</v-icon>
                      </v-btn>
                    </template>
                    <span>Finalizar</span>
                  </v-tooltip>
                </div>
              </template>

              <!-- Slot para Gestión (Llenar Datos / Reprogramación) -->
              <template v-slot:managementActions="{ row }">
                <div class="d-flex align-center justify-center" v-if="row">
                  <!-- BOTÓN: LLENAR / VER DATOS -->
                  <v-tooltip
                    bottom
                    v-if="[2, 3].includes(row.StatusMaintenance)"
                  >
                    <template v-slot:activator="{ on }">
                      <v-btn
                        v-on="on"
                        icon
                        small
                        :color="
                          row.StatusMaintenance == 3 ? 'primary' : 'success'
                        "
                        @click="openReportEditor(row)"
                      >
                        <v-icon small>
                          {{
                            row.StatusMaintenance == 3
                              ? "mdi-file-document-outline"
                              : "mdi-notebook-edit-outline"
                          }}
                        </v-icon>
                      </v-btn>
                    </template>
                    <span>{{
                      row.StatusMaintenance == 3
                        ? "Ver reporte"
                        : "Llenar informe técnico"
                    }}</span>
                  </v-tooltip>

                  <!-- BOTÓN: SOLICITAR / EDITAR REPROGRAMACIÓN -->
                  <v-tooltip
                    bottom
                    v-if="canShowReprogramButton(row)"
                  >
                    <template v-slot:activator="{ on }">
                      <v-btn
                        v-on="on"
                        icon
                        small
                        :color="
                          getRowStatus(row) == 5 ? 'primary' : 'warning'
                        "
                        @click="openReprogramModal(row)"
                      >
                        <v-icon small>
                          {{
                            getRowStatus(row) == 5
                              ? "mdi-pencil"
                              : "mdi-calendar-clock"
                          }}
                        </v-icon>
                      </v-btn>
                    </template>
                    <span>{{
                      row.StatusMaintenance == 5
                        ? "Actualizar reprogramación"
                        : "Solicitar reprogramación"
                    }}</span>
                  </v-tooltip>
                </div>
              </template>

              <!-- Filtros -->
              <template v-slot:filter>
                <v-row dense align="center" class="pa-2">
                  <v-col cols="12" md="4">
                    <s-date
                      label="Fecha Inicio"
                      v-model="filter.DateStart"
                      clearable
                    />
                  </v-col>
                  <v-col cols="12" md="4">
                    <s-date
                      label="Fecha Fin"
                      v-model="filter.DateEnd"
                      clearable
                    />
                  </v-col>
                  <v-col cols="12" md="4">
                    <s-select-definition
                      label="Estado Mantenimiento"
                      :def="1629"
                      v-model="filter.StatusMaintenance"
                      clearable
                    />
                  </v-col>
                </v-row>
              </template>

              <!-- Slot para Estado de Mantenimiento -->
              <template v-slot:StatusMaintenanceName="{ row }">
                <v-chip
                  v-if="row"
                  small
                  :color="getStatusColor(row.StatusMaintenance).color"
                  :text-color="getStatusColor(row.StatusMaintenance).textColor"
                >
                  {{
                    row.StatusMaintenanceName ||
                    (row.StatusMaintenance === 0 ? "VENCIDO" : "—")
                  }}
                </v-chip>
              </template>
            </s-crud>
          </div>
        </v-col>
      </v-row>
    </v-container>

    <maintenance-report-modal
      v-model="modalReport"
      :equipment-data="equipmentSelected"
      :is-read-only="reportMode === 'view'"
      @save-draft="onSaveDraft"
      @finalize="onFinalizeReport"
    />

    <!-- Modal de Reprogramación Premium -->
    <maintenance-reprogram-modal
      v-model="modalReprogram"
      :equipment-data="equipmentSelected"
      @saved="onReprogramSaved"
    />
  </div>
</template>

<script>
import _sAssignedEquipments from "@/services/InformationTechnology/EquipmentMaintenanceTasksService";
import MaintenanceReportModal from "./MaintenanceReportModal.vue";
import MaintenanceReprogramModal from "./MaintenanceReprogramModal.vue";

export default {
  name: "EquipmentMaintenanceTasksV2",
  components: {
    MaintenanceReportModal,
    MaintenanceReprogramModal,
  },
  data() {
    return {
      filter: {
        DateStart: null,
        DateEnd: null,
        StatusMaintenance: null,
        UsrID: this.$fun.getUserID(),
      },
      loadingReport: false,
      modalReport: false,
      modalReprogram: false,
      equipmentSelected: null,
      reportMode: "edit", // 'edit' | 'view'
      config: {
        model: {
          EmdID: "ID",
          CgeID: "number",
          MaintenanceDate: "date",
          StatusMaintenance: "number",
          StatusMaintenanceName: "string",
          CgeTypeEquipmentName: "string",
          CgeSerie: "string",
          HasReportCreated: "boolean",
          DateStart: "date",
          ReleasedByManager: "boolean",
          ReleaseDate: "date",
          DateEnd: "date",
          SecStatus: "number",
          MaintenanceDateStart: "date",
          MaintenanceDateEnd: "date",
        },
        service: _sAssignedEquipments,
        headers: [
          { text: "ID", value: "EmdID", width: 80 },
          { text: "Serie", value: "CgeSerie", width: 140 },
          { text: "Tipo de Equipo", value: "CgeTypeEquipmentName", width: 150 },
          { text: "Fecha Prog.", value: "MaintenanceDate", width: 100 },
          {
            text: "Estado Mantenimiento",
            align: "center",
            value: "StatusMaintenanceName",
            width: 180,
          },
          { text: "Fecha Inicio", value: "DateStart", width: 100 },
          { text: "Fecha Fin", value: "DateEnd", width: 100 },
          {
            text: "Gestión",
            value: "managementActions",
            width: 100,
            align: "center",
          },
          {
            text: "Acciones",
            value: "actions",
            width: 80,
            align: "center",
          },
        ],
      },
    };
  },
  methods: {
    getStatusColor(status) {
      const s = Number(status);
      switch (s) {
        case 0:
        case 4:
          return { color: "#ff8a80", textColor: "black" }; // Rojo fuerte suave (Vencido)
        case 1:
          return { color: "#ffd54f", textColor: "black" }; // Ámbar vibrante (Pendiente)
        case 2:
          return { color: "#81d4fa", textColor: "black" }; // Celeste fuerte (En Proceso)
        case 3:
          return { color: "#a5d6a7", textColor: "black" }; // Verde fuerte (Finalizado)
        case 5:
          return { color: "#ffb74d", textColor: "black" }; // Naranja fuerte (Reprogramación pendiente)
        case 6:
          return { color: "#cfd8dc", textColor: "black" }; // Gris azulado (Reprogramación rechazada)
        case 7:
          return { color: "#80cbc4", textColor: "black" }; // Teal fuerte (Reprogramada aprobada)
        case 8:
          return { color: "#ffa726", textColor: "black" }; // Naranja fuerte (Pausado)
        default:
          return { color: "#b0bec5", textColor: "black" };
      }
    },
    handleProcessAction(item, nextStatus, actionName) {
      const message = `¿Seguro de ${actionName} el mantenimiento?`;

      this.$fun.alert(message, "question").then((r) => {
        if (r.value) {
          _sAssignedEquipments
            .updateStatus(
              {
                EmdID: item.EmdID,
                NewStatus: nextStatus,
                UsrID: this.$fun.getUserID(),
              },
              this.$fun.getUserID(),
            )
            .then((resp) => {
              if (resp.data) {
                this.$fun.alert("Operación exitosa", "success");
                this.$refs.scrud.refresh();
              }
            });
        }
      });
    },
    onDataLoaded(data) {
      console.log("Mantenimientos cargados:", data.length);
    },

    /**
     * Abre el editor del informe técnico (o visor si ya terminó)
     */
    async openReportEditor(row) {
      if (!row || (!row.EmdID && !row.ID)) return;

      const emdId = row.EmdID || row.ID;
      this.loadingReport = true;
      try {
        const resp = await _sAssignedEquipments.DetailReport(
          emdId,
          this.$fun.getUserID()
        );

        // Manejar que apiData sea un objeto o el primer elemento de un array
        let apiData = resp?.data || {};
        if (Array.isArray(apiData)) {
          apiData = apiData[0] || {};
        }

        // Combinar con cuidado: El ID de la fila manda si la API no lo trae
        this.equipmentSelected = {
          ...row,
          ...apiData,
          EmdID: emdId, // Forzar el ID original
          SavedReportData: apiData, 
        };

        this.reportMode = row.StatusMaintenance === 3 ? "view" : "edit";
        this.modalReport = true;
      } catch (error) {
        console.error("Error al abrir reporte:", error);
        this.$fun.alert("No se pudo obtener el detalle del informe técnico.", "error");
      } finally {
        this.loadingReport = false;
      }
    },

    /**
     * Manejador de guardado de borrador (emitido por el modal)
     */
    async onSaveDraft(reportData) {
      await this.saveReportToServer(reportData, false);
    },

    /**
     * Manejador de finalización de reporte (emitido por el modal)
     */
    async onFinalizeReport(reportData) {
      const confirm = await this.$fun.alert(
        "¿Estás seguro de generar el reporte y finalizar este mantenimiento?",
        "question"
      );

      if (confirm.value) {
        await this.saveReportToServer(reportData, true);
      }
    },

    /**
     * Lógica común para enviar el reporte al servidor
     */
    async saveReportToServer(payload, isFinalizing) {
      try {
        // Aseguramos que si ya existe la cabecera (RptID > 0), obligatoriamente vaya en los detalles
        if (payload.RptID > 0) {
          if (Array.isArray(payload.TicEquipmentMaintenanceReportRAMs)) {
            payload.TicEquipmentMaintenanceReportRAMs.forEach(ram => ram.RptID = payload.RptID);
          }
          if (Array.isArray(payload.TicEquipmentMaintenanceReportStorages)) {
            payload.TicEquipmentMaintenanceReportStorages.forEach(st => st.RptID = payload.RptID);
          }
        }

        const result = await _sAssignedEquipments.saveReportMaintenance(
          payload,
          this.$fun.getUserID()
        );

        if (result?.status === 200 || result?.data) {
          this.$fun.alert(
            isFinalizing
              ? "Reporte registrado y mantenimiento finalizado."
              : "Avance del reporte guardado correctamente.",
            "success"
          );

          if (isFinalizing) {
            this.modalReport = false;
          }
          
          this.$refs.scrud.refresh();
        }
      } catch (error) {
        this.$fun.alert(
          error?.response?.data?.Message ||
            error?.response?.data?.message ||
            error?.response?.data ||
            "Ocurrió un error al guardar el reporte.",
          "error"
        );
      }
    },

    /**
     * Devuelve el estado real/visual del mantenimiento.
     */
    getRowStatus(row) {
      return Number(row?.StatusMaintenanceView ?? row?.StatusMaintenance ?? 0);
    },

    /**
     * Lógica original para mostrar el botón de reprogramación
     */
    canShowReprogramButton(row) {
      const status = this.getRowStatus(row);
      // Validamos visualmente o lógicamente si el estado es 0 (que también es vencido) o 4
      const isOverdue = status === 4 || status === 0; 
      const hasReprogramRecord = Number(row?.CurrentMdrID ?? 0) > 0;
      const wasReleasedByManager =
        row?.ReleasedByManager === 1 ||
        row?.ReleasedByManager === true ||
        row?.ReleasedByManager === "1";

      if (wasReleasedByManager) return false;

      if (status === 5) return true; // Solicitud pendiente
      if (isOverdue && !hasReprogramRecord) return true; // Vencido y no re-p

      return false;
    },

    /**
     * Abre el modal para gestionar la reprogramación
     */
    openReprogramModal(row) {
      if (!row || (!row.EmdID && !row.ID)) return;
      
      this.equipmentSelected = { ...row };
      // Override status for the modal just in case it came as 0
      this.equipmentSelected.StatusMaintenance = this.getRowStatus(row);
      this.modalReprogram = true;
    },

    /**
     * Refresca la tabla tras una reprogramación exitosa
     */
    onReprogramSaved() {
      this.$refs.scrud.refresh();
    },
  },
};
</script>

<style scoped>
.maintenance-tasks-v2 {
}

/* Header Gradient */

/* Serie Box Style */
.serie-box {
  background-color: #f1f5f9;
  color: #0f172a;
  font-family: "Fira Code", monospace;
  font-size: 0.85rem;
  border: 1px solid #e2e8f0;
}
</style>
