<template>
  <v-dialog
    v-model="internalValue"
    fullscreen
    hide-overlay
    transition="dialog-bottom-transition"
    persistent
  >
    <v-card class="maintenance-modal">
      <!-- HEADER PREMIUM -->
      <v-toolbar flat dark class="maintenance-header">
        <v-btn icon @click="close">
          <v-icon>mdi-close</v-icon>
        </v-btn>
        <v-toolbar-title class="font-weight-bold">
          INFORME TÉCNICO DE MANTENIMIENTO
          <span class="text-caption ml-2 grey--text text--lighten-1"
            >v2.0 Premium</span
          >
        </v-toolbar-title>
        <v-spacer></v-spacer>

        <div class="d-flex align-center mr-4">
          <div class="text-right mr-3 hidden-sm-and-down">
            <div class="text-overline white--text" style="line-height: 1">
              Progreso General
            </div>
            <div class="text-h6 font-weight-black success--text">
              {{ barProgress }}%
            </div>
          </div>
          <v-progress-circular
            :value="barProgress"
            size="44"
            width="4"
            color="success"
            rotate="-90"
          >
            <v-icon x-small color="success">mdi-check</v-icon>
          </v-progress-circular>
        </div>

        <v-chip
          :color="getStatusInfo(equipmentData?.StatusMaintenance).color"
          dark
          class="font-weight-bold px-4"
          elevation="4"
        >
          {{ getStatusInfo(equipmentData?.StatusMaintenance).text }}
        </v-chip>
      </v-toolbar>

      <v-card-text class="pa-0 maintenance-content">
        <!-- BARRA DE PROGRESO LINEAL STICKY -->
        <v-progress-linear
          :value="barProgress"
          height="4"
          color="success"
          striped
          class="sticky-progress"
        ></v-progress-linear>

        <v-container fluid class="px-6 py-8">
          <v-row>
            <!-- COLUMNA IZQUIERDA: DATOS Y HARDWARE -->
            <v-col cols="12" lg="8">
              <!-- SECCIÓN 1: INFORMACIÓN GENERAL -->
              <section class="mb-8">
                <div class="d-flex align-center justify-space-between mb-4">
                  <div class="section-title mb-0">
                    <v-icon color="primary" class="mr-2"
                      >mdi-information-outline</v-icon
                    >
                    DATOS DEL SERVICIO Y EQUIPO
                  </div>
                  <v-btn
                    v-if="!isReadOnly && equipmentData && equipmentData.CgeID"
                    small
                    color="primary"
                    elevation="2"
                    class="rounded-pill px-4"
                    @click="openEquipmentModal"
                  >
                    Actualizar Equipo
                  </v-btn>
                </div>

                <v-card outlined class="premium-card">
                  <v-card-text>
                    <v-row dense>
                      <v-col cols="12" md="3">
                        <s-text
                          disabled
                          label="Soporte Técnico"
                          v-model="report.ReportadoPor"
                        />
                      </v-col>
                      <v-col cols="12" md="3">
                        <s-text
                          disabled
                          label="Usuario Asignado"
                          v-model="report.Usuario"
                        />
                      </v-col>
                      <v-col cols="12" md="2">
                        <s-text disabled label="DNI" v-model="report.DNI" />
                      </v-col>
                      <v-col cols="12" md="2">
                        <s-text
                          disabled
                          label="Gerencia/Área"
                          v-model="report.Gerencia"
                        />
                      </v-col>
                      <v-col cols="12" md="2">
                        <s-date
                          disabled
                          label="Fecha Atención"
                          v-model="report.FechaAtencion"
                        />
                      </v-col>
                    </v-row>

                    <v-divider class="my-4"></v-divider>

                    <v-row dense>
                      <v-col cols="12" md="4">
                        <s-text
                          disabled
                          label="Equipo / Clase"
                          v-model="report.Clase"
                        />
                      </v-col>
                      <v-col cols="12" md="4">
                        <s-text
                          disabled
                          label="Marca / Modelo"
                          :value="`${report.Marca} - ${report.Modelo}`"
                        />
                      </v-col>
                      <v-col cols="12" md="4">
                        <s-text
                          disabled
                          label="Número de Serie"
                          v-model="report.Serie"
                        />
                      </v-col>
                    </v-row>
                  </v-card-text>
                </v-card>
              </section>

              <!-- SECCIÓN 2: CARACTERÍSTICAS TÉCNICAS (CPU) -->
              <section class="mb-8">
                <div class="section-title mb-4">
                  <v-icon color="primary" class="mr-2">mdi-cpu-64-bit</v-icon>
                  PROCESADOR Y RENDIMIENTO
                </div>
                <v-card outlined class="premium-card">
                  <v-card-text>
                    <v-row dense>
                      <v-col cols="12" md="3">
                        <s-text
                          label="Fabricante"
                          v-model="report.Procesador.Fabricante"
                          :disabled="isReadOnly"
                        />
                      </v-col>
                      <v-col cols="12" md="3">
                        <s-text
                          label="Tipo / Modelo"
                          v-model="report.Procesador.Tipo"
                          :disabled="isReadOnly"
                        />
                      </v-col>
                      <v-col cols="12" md="3">
                        <s-text
                          label="Generación"
                          v-model="report.Procesador.Generacion"
                          :disabled="isReadOnly"
                        />
                      </v-col>
                      <v-col cols="12" md="3">
                        <s-text
                          label="Velocidad (GHz)"
                          v-model="report.Procesador.Velocidad"
                          :disabled="isReadOnly"
                        />
                      </v-col>
                      <v-col cols="12">
                        <s-textarea
                          label="Observaciones del Procesador"
                          v-model="report.Procesador.Observacion"
                          :rows="2"
                          :disabled="isReadOnly"
                        />
                      </v-col>
                    </v-row>
                  </v-card-text>
                </v-card>
              </section>

              <!-- SECCIÓN 5: DIAGNÓSTICO -->
              <section class="mb-8">
                <div class="section-title mb-4">
                  <v-icon color="secondary" class="mr-2"
                    >mdi-chart-bell-curve-cumulative</v-icon
                  >
                  REPORTE Y DIAGNÓSTICO
                </div>
                <v-card outlined class="premium-card highlight-card">
                  <v-card-text>
                    <v-row dense>
                      <v-col cols="12">
                        <s-textarea
                          label="Falla Reportada"
                          v-model="report.FallaReportada"
                          :rows="2"
                          :disabled="isReadOnly"
                        />
                      </v-col>

                      <v-col cols="12" md="6">
                        <s-select-definition
                          :def="1632"
                          label="Tipo de Falla"
                          v-model="report.TipoFalla"
                          :disabled="isReadOnly"
                        ></s-select-definition>
                      </v-col>
                      <v-col cols="12" md="6">
                        <s-select-definition
                          :def="1633"
                          label="Categoría del Problema"
                          v-model="report.CategoriaProblema"
                          :disabled="isReadOnly"
                        ></s-select-definition>
                      </v-col>

                      <v-col cols="12" md="6">
                        <s-textarea
                          label="Problema Encontrado"
                          v-model="report.ProblemaEncontrado"
                          :rows="3"
                          :disabled="isReadOnly"
                        />
                      </v-col>
                      <v-col cols="12" md="6">
                        <s-textarea
                          label="Acciones Tomadas"
                          v-model="report.AccionesTomadas"
                          :rows="3"
                          :disabled="isReadOnly"
                        />
                      </v-col>

                      <v-col cols="12">
                        <s-textarea
                          label="Recomendaciones"
                          v-model="report.Recomendaciones"
                          :rows="2"
                          :disabled="isReadOnly"
                        />
                      </v-col>
                    </v-row>
                  </v-card-text>
                </v-card>
              </section>

              <!-- SECCIÓN 3: MEMORIA RAM -->
              <section class="mb-8">
                <div class="d-flex align-center justify-space-between mb-4">
                  <div class="section-title">
                    <v-icon color="primary" class="mr-2">mdi-memory</v-icon>
                    MEMORIA RAM Y COMPATIBILIDAD
                  </div>
                  <v-btn
                    v-if="!isReadOnly"
                    small
                    fab
                    color="primary"
                    elevation="2"
                    @click="addRamItem"
                  >
                    <v-icon>mdi-plus</v-icon>
                  </v-btn>
                </div>

                <v-card outlined class="premium-card overflow-hidden">
                  <v-data-table
                    :headers="headersRAM"
                    :items="report.RAM"
                    hide-default-footer
                    class="modern-table"
                  >
                    <template v-slot:item.Software="{ item }">
                      <s-text
                        dense
                        v-model="item.Software"
                        placeholder="Ej: Windows 11"
                        :disabled="isReadOnly"
                      />
                    </template>
                    <template v-slot:item.Minimo="{ item }">
                      <s-text
                        dense
                        v-model="item.Minimo"
                        placeholder="4 GB"
                        :disabled="isReadOnly"
                      />
                    </template>
                    <template v-slot:item.Recomendado="{ item }">
                      <s-text
                        dense
                        v-model="item.Recomendado"
                        placeholder="8 GB"
                        @blur="updateRamGap(item)"
                        :disabled="isReadOnly"
                      />
                    </template>
                    <template v-slot:item.Instalado="{ item }">
                      <s-text
                        dense
                        v-model="item.Instalado"
                        placeholder="16 GB"
                        @blur="updateRamGap(item)"
                        :disabled="isReadOnly"
                      />
                    </template>
                    <template v-slot:item.Brecha="{ item }">
                      <v-chip
                        small
                        :color="getRamGapColor(item.Brecha)"
                        dark
                        label
                        class="font-weight-bold"
                      >
                        {{ item.Brecha || "SIN VALIDAR" }}
                      </v-chip>
                    </template>
                    <template v-slot:item.actions="{ item }">
                      <v-btn
                        icon
                        color="error"
                        small
                        @click="removeRamItem(item)"
                        :disabled="isReadOnly"
                      >
                        <v-icon small>mdi-delete-outline</v-icon>
                      </v-btn>
                    </template>
                  </v-data-table>
                  <v-card-text class="pt-2">
                    <s-textarea
                      label="Nota General de RAM"
                      v-model="report.RAMNota"
                      :rows="2"
                      :disabled="isReadOnly"
                    />
                  </v-card-text>
                </v-card>
              </section>

              <!-- SECCIÓN 4: ALMACENAMIENTO -->
              <section class="mb-8">
                <div class="d-flex align-center justify-space-between mb-4">
                  <div class="section-title">
                    <v-icon color="primary" class="mr-2">mdi-harddisk</v-icon>
                    UNIDADES DE ALMACENAMIENTO
                  </div>
                  <v-btn
                    v-if="!isReadOnly"
                    small
                    fab
                    color="primary"
                    elevation="2"
                    @click="addStorageItem"
                  >
                    <v-icon>mdi-plus</v-icon>
                  </v-btn>
                </div>

                <v-card outlined class="premium-card overflow-hidden">
                  <v-data-table
                    :headers="headersAlmacenamiento"
                    :items="report.Almacenamiento"
                    hide-default-footer
                    class="modern-table"
                  >
                    <template v-slot:item.Tipo="{ item }">
                      <s-text
                        dense
                        v-model="item.Tipo"
                        placeholder="SSD / HDD"
                        :disabled="isReadOnly"
                      />
                    </template>
                    <template v-slot:item.Instalado="{ item }">
                      <s-text
                        dense
                        v-model="item.Instalado"
                        placeholder="512"
                        @blur="updateStoragePercentage(item)"
                        :disabled="isReadOnly"
                      />
                    </template>
                    <template v-slot:item.Usado="{ item }">
                      <s-text
                        dense
                        v-model="item.Usado"
                        placeholder="120"
                        @blur="updateStoragePercentage(item)"
                        :disabled="isReadOnly"
                      />
                    </template>
                    <template v-slot:item.Porcentaje="{ item }">
                      <div class="d-flex align-center">
                        <v-progress-linear
                          :value="item.Porcentaje"
                          :color="getStoragePercentageColor(item.Porcentaje)"
                          height="10"
                          rounded
                          class="mr-2"
                        ></v-progress-linear>
                        <span
                          class="text-caption font-weight-bold"
                          :class="`${getStoragePercentageColor(
                            item.Porcentaje,
                          )}--text`"
                        >
                          {{ item.Porcentaje ? item.Porcentaje + "%" : "--" }}
                        </span>
                      </div>
                    </template>
                    <template v-slot:item.actions="{ item }">
                      <v-btn
                        icon
                        color="error"
                        small
                        @click="removeStorageItem(item)"
                        :disabled="isReadOnly"
                      >
                        <v-icon small>mdi-delete-outline</v-icon>
                      </v-btn>
                    </template>
                  </v-data-table>
                  <v-card-text class="pt-2">
                    <s-textarea
                      label="Nota General de Almacenamiento"
                      v-model="report.AlmacenamientoNota"
                      :rows="2"
                      :disabled="isReadOnly"
                    />
                  </v-card-text>
                </v-card>
              </section>
            </v-col>

            <!-- COLUMNA DERECHA: FIRMAS -->
            <v-col cols="12" lg="4">
              <!-- SECCIÓN 6: FIRMAS -->
              <section class="mb-4">
                <div class="section-title mb-4">
                  <v-icon color="secondary" class="mr-2">mdi-draw</v-icon>
                  CONFORMIDAD Y FIRMAS
                </div>

                <v-row dense>
                  <v-col
                    v-for="signer in signaturePeople"
                    :key="signer.imageField"
                    cols="12"
                  >
                    <v-card
                      outlined
                      class="signature-card mb-3"
                      @click="openSignatureModal(signer)"
                    >
                      <div class="signature-display">
                        <img
                          v-if="report[signer.imageField]"
                          :src="report[signer.imageField]"
                          class="signature-img"
                        />
                        <div v-else class="signature-placeholder">
                          <v-icon large color="grey lighten-1"
                            >mdi-fountain-pen-tip</v-icon
                          >
                          <span>{{
                            isReadOnly ? "Sin firma" : "Presione para firmar"
                          }}</span>
                        </div>
                      </div>
                      <div class="signature-footer py-2 px-3">
                        <div class="font-weight-bold text-truncate">
                          {{ report[signer.nameField] || "---" }}
                        </div>
                        <div class="text-caption grey--text">
                          {{ signer.role }}
                        </div>
                      </div>
                    </v-card>
                  </v-col>
                </v-row>
              </section>
            </v-col>
          </v-row>
        </v-container>
      </v-card-text>

      <!-- ACCIONES TRANSACCIONALES -->
      <v-divider></v-divider>
      <v-card-actions class="pa-4 bg-light">
        <v-btn text @click="close" large>Cancelar</v-btn>
        <v-spacer></v-spacer>
        <v-btn
          v-if="!isReadOnly"
          color="secondary"
          dark
          large
          outlined
          class="mr-2"
          @click="saveDraft"
        >
          <v-icon left>mdi-content-save-outline</v-icon>
          Guardar Borrador
        </v-btn>
        <v-btn
          v-if="!isReadOnly"
          color="success"
          dark
          large
          elevation="4"
          @click="finalizeReport"
          :loading="loadingSave"
        >
          <v-icon left>mdi-check-decagram</v-icon>
          Finalizar y Generar Reporte
        </v-btn>
      </v-card-actions>
    </v-card>

    <!-- MODAL DE FIRMA -->
    <v-dialog v-model="modalSignature" max-width="600" persistent>
      <v-card class="rounded-xl overflow-hidden">
        <v-toolbar flat color="secondary" dark dense>
          <v-toolbar-title>{{ activeSignatureLabel }}</v-toolbar-title>
          <v-spacer></v-spacer>
          <v-btn icon @click="modalSignature = false">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </v-toolbar>
        <v-card-text class="pa-4">
          <div class="signature-canvas-container">
            <s-signature-pad
              ref="signaturePad"
              @save-signature="handleSignatureSave"
              style="
                height: 300px;
                background: #f9f9f9;
                border: 2px dashed #ccc;
                border-radius: 12px;
              "
            />
          </div>
          <div class="mt-4 text-center grey--text text-caption">
            Use el mouse o panel táctil para realizar la firma de forma clara.
          </div>
        </v-card-text>
      </v-card>
    </v-dialog>

    <v-dialog v-model="modalEquipment" max-width="1400" persistent>
      <v-card
        class="rounded-xl overflow-hidden bg-gray-50"
        height="92vh"
        style="display: flex; flex-direction: column"
      >
        <v-toolbar flat color="primary" dark dense style="flex: 0 0 auto">
          <v-toolbar-title class="text-subtitle-1 font-weight-bold"
            >Actualizar Equipo y Componentes</v-toolbar-title
          >
          <v-spacer></v-spacer>
          <v-btn icon @click="modalEquipment = false">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </v-toolbar>
        <v-card-text
          class="pa-4 custom-scrollbar"
          style="flex: 1 1 auto; overflow-y: auto"
        >
          <EquipmentView ref="equipmentView" v-if="modalEquipment" />
        </v-card-text>
      </v-card>
    </v-dialog>
  </v-dialog>
</template>

<script>
import EquipmentView from "../Equipment/Equipment.vue";

export default {
  name: "MaintenanceReportModal",
  components: {
    EquipmentView,
  },
  props: {
    value: { type: Boolean, default: false },
    equipmentData: { type: Object, default: () => ({}) },
    isReadOnly: { type: Boolean, default: false },
  },
  data() {
    return {
      internalValue: this.value,
      modalEquipment: false,
      loadingSave: false,
      modalSignature: false,
      activeSignatureField: null,
      activeSignatureLabel: "",
      report: this.getDefaultReportStructure(),
      debounceTimer: null,
      headersRAM: [
        { text: "Software/SO", value: "Software", sortable: false },
        {
          text: "Req. Mínimo",
          value: "Minimo",
          sortable: false,
          width: "120px",
        },
        {
          text: "Recomendado",
          value: "Recomendado",
          sortable: false,
          width: "120px",
        },
        {
          text: "Instalado",
          value: "Instalado",
          sortable: false,
          width: "120px",
        },
        {
          text: "Estado/Brecha",
          value: "Brecha",
          sortable: false,
          width: "140px",
        },
        { text: "", value: "actions", sortable: false, width: "50px" },
      ],
      headersAlmacenamiento: [
        { text: "Tipo de Unidad", value: "Tipo", sortable: false },
        {
          text: "Instalado (GB)",
          value: "Instalado",
          sortable: false,
          width: "150px",
        },
        { text: "Usado (GB)", value: "Usado", sortable: false, width: "150px" },
        { text: "Uso (%)", value: "Porcentaje", sortable: false },
        { text: "", value: "actions", sortable: false, width: "50px" },
      ],
    };
  },
  watch: {
    value(val) {
      this.internalValue = val;
      if (val) this.initReport();
    },
    internalValue(val) {
      this.$emit("input", val);
    },
  },
  computed: {
    barProgress() {
      // Cálculo de progreso basado en campos llenos
      let total = 20;
      let filled = 0;

      const check = (val) => val !== null && val !== undefined && val !== "";

      if (check(this.report.FallaReportada)) filled++;
      if (check(this.report.TipoFalla)) filled++;
      if (check(this.report.ProblemaEncontrado)) filled++;
      if (check(this.report.CategoriaProblema)) filled++;
      if (check(this.report.AccionesTomadas)) filled++;
      if (check(this.report.Recomendaciones)) filled++;

      // Hardware
      if (check(this.report.Procesador.Fabricante)) filled++;
      if (check(this.report.Procesador.Tipo)) filled++;

      // Firmas
      if (this.report.ReportedBySignature) filled++;

      return Math.min(100, Math.round((filled / 10) * 100));
    },
    signaturePeople() {
      return [
        {
          nameField: "ReportadoPor",
          imageField: "ReportedBySignature",
          role: "SOPORTE DE TI",
          label: "Firma Soporte",
        },
        {
          nameField: "InfrastructureAnalystName",
          imageField: "InfrastructureAnalystSignature",
          role: "ANALISTA INFRA.",
          label: "Firma Analista",
        },
        {
          nameField: "ITCoordinatorName",
          imageField: "ITCoordinatorSignature",
          role: "COORDINADOR TI",
          label: "Firma Coordinador",
        },
      ];
    },
  },
  methods: {
    openEquipmentModal() {
      const emdId = this.equipmentData.CgeID || this.equipmentData.EmdID || 0;
      if (!emdId) {
        this.$fun.alert(
          "No se pudo obtener el ID del equipo asociado.",
          "warning",
        );
        return;
      }
      this.modalEquipment = true;
      this.$nextTick(() => {
        if (this.$refs.equipmentView) {
          // Asignar CgeID al filtro de EquipmentView para buscar el equipo en el scrud y cargar los componentes
          this.$refs.equipmentView.filter.CgeID = emdId.toString();

          if (this.$refs.equipmentView.$refs.scrudEquipment) {
            this.$refs.equipmentView.$refs.scrudEquipment.search();
          }
        }
      });
    },
    initReport() {
      // Paso 1: Obtener ID base de forma segura (buscando en varios posibles nombres de propiedad)
      const emdId =
        this.equipmentData.EmdID ||
        this.equipmentData.emdID ||
        this.equipmentData.ID ||
        0;

      // Reset structure and fill with task info
      this.report = Object.assign(this.getDefaultReportStructure(), {
        EmdID: emdId,
        ReportadoPor:
          this.equipmentData.FullNameSupport ||
          this.equipmentData.ReportedBy ||
          "",
        Usuario:
          this.equipmentData.NtpFullName ||
          this.equipmentData.AssignedUserName ||
          this.equipmentData.UserName ||
          "",
        DNI:
          this.equipmentData.PrsDocumentNumber ||
          this.equipmentData.AssignedDNI ||
          "",
        Gerencia:
          this.equipmentData.AreName ||
          this.equipmentData.AssignedManagement ||
          this.equipmentData.Management ||
          "",
        FechaAtencion:
          this.equipmentData.EanDateFrom ||
          this.equipmentData.ServiceDate ||
          this.equipmentData.MaintenanceDate ||
          new Date().toISOString().substr(0, 10),
        Clase:
          this.equipmentData.CgeTypeEquipmentName ||
          this.equipmentData.EquipmentClass ||
          "",
        Marca:
          this.equipmentData.CgeBrandName || this.equipmentData.Brand || "",
        Modelo:
          this.equipmentData.CgeModelName ||
          this.equipmentData.ModelEquipment ||
          "",
        Serie:
          this.equipmentData.CgeSerie || this.equipmentData.SerialNumber || "",
        InfrastructureAnalystName:
          this.equipmentData.InfrastructureAnalystName || "",
        ITCoordinatorName: this.equipmentData.ITCoordinatorName || "",
      });

      // PRIORIDAD 1: Datos que ya vienen de la Base de Datos
      if (this.equipmentData.SavedReportData) {
        // Manejar tanto objetos como arrays (por si acaso viene envuelto)
        const d = Array.isArray(this.equipmentData.SavedReportData)
          ? this.equipmentData.SavedReportData[0]
          : this.equipmentData.SavedReportData;

        if (d) {
          console.log("Cargando datos desde Base de Datos:", d);

          this.report = {
            ...this.report,
            RptID: d.RptID || 0,
            EmdID: d.EmdID || emdId, // Asegurar EmdID

            ReportadoPor: d.ReportedBy || this.report.ReportadoPor,
            InfrastructureAnalystName:
              d.InfrastructureAnalystName ||
              this.report.InfrastructureAnalystName,
            ITCoordinatorName:
              d.ITCoordinatorName || this.report.ITCoordinatorName,

            FallaReportada: d.ReportedFailure || "",
            TipoFalla: d.FailureType || "",
            ProblemaEncontrado: d.ProblemFound || "",
            CategoriaProblema: d.ProblemCategory || "",
            AccionesTomadas: d.ActionsTaken || "",
            Recomendaciones: d.Recommendations || "",
            ObservacionesFinales: d.FinalObservations || "",

            RAMNota: d.RAMNote || "",
            AlmacenamientoNota: d.StorageNote || "",

            Procesador: {
              Fabricante: d.ProcessorManufacturer || "",
              Tipo: d.ProcessorType || "",
              Generacion: d.ProcessorGeneration || "",
              Velocidad: d.ProcessorSpeed || "",
              Observacion: d.ProcessorObservation || "",
            },

            ReportedBySignature: d.ReportedBySignature || null,
            InfrastructureAnalystSignature:
              d.InfrastructureAnalystSignature || null,
            ITCoordinatorSignature: d.ITCoordinatorSignature || null,
          };

          // Mapeo de RAM
          if (Array.isArray(d.ReporteRAM)) {
            this.report.RAM = d.ReporteRAM.map((x) => ({
              id: x.RamID,
              Software: x.SoftwareName,
              Minimo: x.MinimumRequirement,
              Recomendado: x.RecommendedRequirement,
              Instalado: x.InstalledCapacity,
              Brecha: x.Gap,
            }));
          }

          // Mapeo de Almacenamiento
          if (Array.isArray(d.ReporteStorage)) {
            this.report.Almacenamiento = d.ReporteStorage.map((x) => ({
              id: x.RstID,
              Tipo: x.StorageType,
              Instalado: x.InstalledCapacity,
              Usado: x.UsedCapacity,
              Porcentaje: x.UsagePercentage,
            }));
          }
        }
      }
    },
    buildPayload() {
      const now = new Date();
      const userId = this.$fun.getUserID();
      const r = this.report;

      // Asegurar fecha y hora si no existen
      if (!r.FechaReporte) r.FechaReporte = now.toISOString().slice(0, 10);
      if (!r.HoraReporte) r.HoraReporte = now.toTimeString().slice(0, 5);

      return {
        // Identificadores (CRÍTICO)
        RptID: r.RptID || 0,
        EmdID: r.EmdID,

        // Datos generales
        Management: r.Gerencia || null,
        AreaName: r.Area || null,
        UserName: r.Usuario || null,
        JobTitle: r.Cargo || null,
        ServiceDate: r.FechaAtencion || null,

        EquipmentClass: r.Clase || null,
        Modality: r.Modalidad || null,
        Brand: r.Marca || null,
        ModelEquipment: r.Modelo || null,
        SerialNumber: r.Serie || null,
        AcquisitionDate: r.FechaAdquisicion || null,

        // Hardware
        ProcessorManufacturer: r.Procesador.Fabricante || null,
        ProcessorType: r.Procesador.Tipo || null,
        ProcessorGeneration: r.Procesador.Generacion || null,
        ProcessorSpeed: r.Procesador.Velocidad || null,
        ProcessorObservation: r.Procesador.Observacion || null,

        RAMNote: r.RAMNota || null,
        StorageNote: r.AlmacenamientoNota || null,

        // Diagnóstico
        ReportedFailure: r.FallaReportada || null,
        FailureType: r.TipoFalla || null,
        ReportDate: r.FechaReporte || null,
        ReportTime: r.HoraReporte || null,
        ReportedBy: r.ReportadoPor || null,

        ProblemFound: r.ProblemaEncontrado || null,
        ProblemCategory: r.CategoriaProblema || null,
        ActionsTaken: r.AccionesTomadas || null,
        Recommendations: r.Recomendaciones || null,
        FinalObservations: r.ObservacionesFinales || null,

        // Firmas
        ReportedBySignature: r.ReportedBySignature || null,
        InfrastructureAnalystSignature:
          r.InfrastructureAnalystSignature || null,
        ITCoordinatorSignature: r.ITCoordinatorSignature || null,
        InfrastructureAnalystName: r.InfrastructureAnalystName || "",
        ITCoordinatorName: r.ITCoordinatorName || "",

        // Auditoría
        SecStatus: 1,
        UsrCreateID: userId,
        SecCreate: now,
        UsrUpdateID: userId,
        SecUpdate: now,

        // Detalles RAM
        TicEquipmentMaintenanceReportRAMs: (r.RAM || []).map((x) => ({
          RamID: Number(x.id) > 1000000000 ? 0 : x.id || 0,
          SoftwareName: x.Software || null,
          MinimumRequirement: x.Minimo || null,
          RecommendedRequirement: x.Recomendado || null,
          InstalledCapacity: x.Instalado || null,
          Gap: x.Brecha || null,
          SecStatus: 1,
          UsrCreateID: userId,
          SecCreate: now,
        })),

        // Detalles Almacenamiento
        TicEquipmentMaintenanceReportStorages: (r.Almacenamiento || []).map(
          (x) => ({
            RstID: Number(x.id) > 1000000000 ? 0 : x.id || 0,
            StorageType: x.Tipo || null,
            InstalledCapacity: x.Instalado || null,
            UsedCapacity: x.Usado || null,
            UsagePercentage: x.Porcentaje || null,
            SecStatus: 1,
            UsrCreateID: userId,
            SecCreate: now,
          }),
        ),
      };
    },
    getDefaultReportStructure() {
      return {
        RptID: 0,
        EmdID: 0,
        DNI: "",
        Procesador: {
          Fabricante: "",
          Tipo: "",
          Generacion: "",
          Velocidad: "",
          Observacion: "",
        },
        RAM: [],
        RAMNota: "",
        Almacenamiento: [],
        AlmacenamientoNota: "",
        FallaReportada: "",
        TipoFalla: "",
        CategoriaProblema: "",
        ProblemaEncontrado: "",
        AccionesTomadas: "",
        Recomendaciones: "",
        ReportedBySignature: null,
        InfrastructureAnalystSignature: null,
        ITCoordinatorSignature: null,
      };
    },

    // LÓGICA DE RAM
    addRamItem() {
      this.report.RAM.push({
        id: Date.now(),
        Software: "",
        Minimo: "",
        Recomendado: "",
        Instalado: "",
        Brecha: "",
      });
    },
    removeRamItem(item) {
      this.report.RAM = this.report.RAM.filter((x) => x.id !== item.id);
    },
    updateRamGap(item) {
      const parse = (v) => {
        if (!v) return null;
        const m = v.toUpperCase().match(/^(\d+(?:\.\d+)?)\s*(MB|GB|TB)$/);
        if (!m) return null;
        let amt = parseFloat(m[1]);
        if (m[2] === "GB") amt *= 1024;
        if (m[2] === "TB") amt *= 1024 * 1024;
        return amt;
      };
      const rec = parse(item.Recomendado);
      const ins = parse(item.Instalado);
      item.Brecha = rec && ins ? (ins < rec ? "EXTENDER RAM" : "OK") : "";
    },
    getRamGapColor(v) {
      return v === "OK" ? "success" : v === "EXTENDER RAM" ? "warning" : "grey";
    },

    // LÓGICA DE ALMACENAMIENTO
    addStorageItem() {
      this.report.Almacenamiento.push({
        id: Date.now(),
        Tipo: "",
        Instalado: "",
        Usado: "",
        Porcentaje: "",
      });
    },
    removeStorageItem(item) {
      this.report.Almacenamiento = this.report.Almacenamiento.filter(
        (x) => x.id !== item.id,
      );
    },
    updateStoragePercentage(item) {
      const ins = parseFloat(item.Instalado);
      const usd = parseFloat(item.Usado);
      item.Porcentaje =
        ins > 0 && usd >= 0 ? Math.min(100, Math.round((usd / ins) * 100)) : "";
    },
    getStoragePercentageColor(v) {
      const p = parseFloat(v);
      if (isNaN(p)) return "grey";
      return p < 70 ? "success" : p < 90 ? "warning" : "error";
    },

    // FIRMAS
    openSignatureModal(signer) {
      if (this.isReadOnly) return;
      this.activeSignatureField = signer.imageField;
      this.activeSignatureLabel = signer.label;
      this.modalSignature = true;
    },
    handleSignatureSave(img) {
      this.$set(this.report, this.activeSignatureField, img);
      this.modalSignature = false;
    },

    // ACCIONES
    close() {
      this.internalValue = false;
    },
    getStatusInfo(status) {
      const map = {
        1: { text: "PENDIENTE", color: "orange" },
        2: { text: "EN PROCESO", color: "blue" },
        3: { text: "FINALIZADO", color: "success" },
      };
      return map[status] || { text: "ESTADO DESCONOCIDO", color: "grey" };
    },
    saveDraft() {
      this.$emit("save-draft", this.buildPayload());
    },
    finalizeReport() {
      this.loadingSave = true;
      if (this.barProgress < 30) {
        this.$fun.alert(
          "Por favor complete los campos técnicos básicos.",
          "warning",
        );
        this.loadingSave = false;
        return;
      }
      this.$emit("finalize", this.buildPayload());
      setTimeout(() => {
        this.loadingSave = false;
      }, 1000);
    },
  },
};
</script>

<style scoped>
.maintenance-modal {
  background: #f4f7fa;
}
.maintenance-header {
  background: linear-gradient(135deg, #1e293b 0%, #334155 100%) !important;
  border-bottom: 2px solid #3b82f6 !important;
}

.sticky-progress {
  position: sticky;
  top: 0;
  z-index: 10;
}

.maintenance-content {
  background-image: radial-gradient(#cbd5e1 0.5px, transparent 0.5px);
  background-size: 20px 20px;
}

.section-title {
  font-size: 1.1rem;
  font-weight: 800;
  letter-spacing: 0.5px;
  color: #1e293b;
  display: flex;
  align-items: center;
}

.premium-card {
  border-radius: 16px !important;
  border: 1px solid #e2e8f0 !important;
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1),
    0 2px 4px -1px rgba(0, 0, 0, 0.06) !important;
  background: white !important;
  transition: all 0.3s ease;
}

.premium-card:hover {
  box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1) !important;
  transform: translateY(-2px);
}

.highlight-card {
  border-left: 4px solid #3b82f6 !important;
}

.modern-table :deep(th) {
  background-color: #f8fafc !important;
  color: #64748b !important;
  font-weight: 800 !important;
  text-transform: uppercase !important;
  font-size: 0.75rem !important;
}

.signature-card {
  cursor: pointer;
  border-radius: 12px !important;
  overflow: hidden;
  transition: all 0.2s ease;
}

.signature-card:hover {
  border-color: #3b82f6 !important;
  background: #f0f7ff;
}

.signature-display {
  height: 120px;
  background: #fdfdfd;
  display: flex;
  align-items: center;
  justify-content: center;
  border-bottom: 1px solid #f1f5f9;
}

.signature-img {
  max-height: 100%;
  max-width: 100%;
  object-fit: contain;
}

.signature-placeholder {
  display: flex;
  flex-direction: column;
  align-items: center;
  color: #94a3b8;
  font-size: 0.8rem;
}

.bg-light {
  background: #f8fafc !important;
}

/* Micro-animaciones para radio groups y switches */
:deep(.v-input--selection-controls) {
  margin-top: 0;
  padding-top: 0;
}
</style>
