<template>
  <div class="staffing-wrapper">
    <!-- Alert no admin -->
    <!-- <transition name="slide-down">
      <div v-if="!isAdmin" class="admin-alert">
        <v-icon small class="mr-2" color="#b45309">mdi-shield-alert-outline</v-icon>
        Solo los administradores pueden crear requerimientos de personal.
      </div>
    </transition> -->

    <!-- Modal Circuito de Aprobacion -->
    <v-dialog
      v-model="dialogCircuit"
      v-if="dialogCircuit"
      width="60%"
      persistent
    >
      <hmn-approval-circuit
        :reqID="selectedReqID"
        :reqPstID="selectedReqPstID"
        :reqStatus="selectedReqStatus"
        :reqEstBudget="selectedReqEstBudget"
        @close="dialogCircuit = false"
        @saved="onCircuitSaved"
      />
    </v-dialog>

    <v-dialog
      v-model="dialogPdfPreview"
      v-if="dialogPdfPreview"
      width="95%"
      persistent
    >
      <pdf-hmn-staffing-requirement
        :req-id="selectedPdfReqID"
        @close="dialogPdfPreview = false"
      />
    </v-dialog>

    <v-container class="staffing-container pt-0 pb-0">
      <v-row>
        <v-col lg="12" class="pb-1">
          <s-crud
            ref="grid"
            searchInput
            :filter="filter"
            no-border
            title="Requerimientos de Personal"
            :config="config"
            @save="save($event)"
            :add="true"
            :edit="true"
            :remove="false"
            height="calc(80vh - 200px)"
          >
            <!-- FILTROS -->
            <!-- <template v-slot:filter>
              <div class="filter-bar">
                <div class="filter-group">
                  <s-select-definition
                    label="Estado"
                    :def="1033"
                    v-model="filter.ReqStatus"
                    clearable
                    class="filter-input"
                  />
                </div>
                <div class="filter-group">
                  <s-select-definition
                    label="Tipo"
                    :def="1032"
                    v-model="filter.TypeRequirement"
                    clearable
                    class="filter-input"
                  />
                </div>
                <div class="filter-group">
                  <s-select-area
                    label="Área"
                    v-model="filter.AreID"
                    clearable
                    class="filter-input"
                  />
                </div>
              </div>
            </template> -->

            <!-- FORMULARIO EDICIÓN / CREACIÓN -->
            <template v-slot="props">
              <div class="form-panel">
                <div class="form-section">
                  <span class="form-section-label">Información general</span>
                  <div class="form-grid">
                    <div class="form-field">
                      <s-select-campaign-se
                        label="Campaña"
                        v-model="props.item.CmpID"
                        @input="onCampaignSelected($event, props.item)"
                        @datesLoaded="onDatesLoaded($event, props.item)"
                      />
                    </div>
                    <div class="form-field" v-show="isAdmin">
                      <s-select-area
                        label="Área"
                        v-model="userAreID"
                        :text="props.item.AreName"
                        @change="onAreaChanged($event, props.item)"
                      />
                    </div>
                    <div class="form-field">
                      <s-select-position
                        :disabled="!(props.item.AreID || userAreID)"
                        label="Cargo"
                        v-model="props.item.ReqPstID"
                        :text="props.item.PstName"
                        :AreID="props.item.AreID || userAreID"
                      />
                    </div>
                    <div class="form-field">
                      <s-select-definition
                        label="Tipo"
                        :def="1032"
                        v-model="props.item.TypeRequirement"
                      />
                    </div>
                    <div class="form-field">
                      <s-select-definition
                        :def="1514"
                        v-model="props.item.TypeMotiveRequirement"
                      />
                    </div>
                    <div class="form-field">
                      <s-select-area
                        v-model="props.item.CceID"
                        :text="props.item.CceName"
                        centercost
                        :clearable="true"
                        label="Centro de Costo"
                      />
                    </div>
                  </div>
                </div>

                <div class="form-section">
                  <span class="form-section-label"
                    >Detalles del requerimiento</span
                  >
                  <div class="form-grid">
                    <div class="form-field">
                      <s-text
                        label="Cantidad"
                        type="number"
                        v-model="props.item.ReqQuantity"
                      />
                    </div>
                    <div class="form-field">
                      <s-select-definition
                        label="Estado"
                        :def="1033"
                        v-model="props.item.ReqStatus"
                        disabled
                      />
                    </div>
                    <div class="form-field" v-if="canViewBudget">
                      <s-text
                        :disabled="!canEditBudget"
                        label="Sueldo Base"
                        decimal
                        :value="getBudgetDisplayValue(props.item.ReqEstBudget)"
                        @input="onBudgetInput($event, props.item)"
                        hint="Se llena durante la aprobación por el encargado de presupuesto"
                      />
                    </div>
                    <div class="form-field">
                      <s-date
                        label="Fecha Fin Contrato"
                        v-model="props.item.ReqEndContract"
                      />
                    </div>
                  </div>
                </div>

                <!-- PROYECCIÓN SEMANAL -->
                <transition name="fade-expand">
                  <div
                    v-if="isCampaignType(props.item)"
                    class="form-section projection-section"
                  >
                    <div class="projection-header">
                      <div>
                        <span class="form-section-label"
                          >Proyección semanal</span
                        >
                        <span class="projection-hint"
                          >Define la distribución de personal por semana</span
                        >
                      </div>
                      <button
                        class="btn-add-projection"
                        @click="addProjection(props.item)"
                      >
                        <v-icon small class="mr-1">mdi-plus</v-icon>
                        Agregar semana
                      </button>
                    </div>

                    <div
                      v-if="
                        !props.item.Projections ||
                        props.item.Projections.filter((p) => p.SecStatus !== 0)
                          .length === 0
                      "
                      class="projection-empty"
                    >
                      <v-icon color="#94a3b8" class="mb-1"
                        >mdi-calendar-blank-outline</v-icon
                      >
                      <span>Agrega al menos una semana de proyección.</span>
                    </div>

                    <div v-else class="projection-list">
                      <div class="projection-list-header">
                        <span>Semana</span>
                        <span>Cantidad</span>
                        <span></span>
                      </div>
                      <transition-group name="row-fade" tag="div">
                        <div
                          class="projection-row"
                          v-for="(row, index) in props.item.Projections.filter(
                            (p) => p.SecStatus !== 0
                          )"
                          :key="row.WprID || index"
                        >
                          <div class="projection-cell">
                            <s-periods
                              label=""
                              v-model="row.PdsID"
                              :year="periodYear"
                              :type="1"
                              clearable
                            />
                          </div>
                          <div class="projection-cell">
                            <v-text-field
                              v-model="row.WprQuantityProject"
                              type="number"
                              min="1"
                              :max="props.item.ReqQuantity"
                              dense
                              outlined
                              hide-details
                              class="qty-field"
                              @input="
                                validateProjectionQuantity(row, props.item)
                              "
                            />
                          </div>
                          <div class="projection-cell projection-cell--action">
                            <button
                              class="btn-remove-projection"
                              @click="removeProjection(props.item, row)"
                              title="Eliminar"
                            >
                              <v-icon small>mdi-close</v-icon>
                            </button>
                          </div>
                        </div>
                      </transition-group>
                    </div>
                  </div>
                </transition>
              </div>
            </template>

            <!-- ACCIONES DE FILA -->
            <template v-slot:AsgAction="{ row }">
              <div class="row-actions">
                <button
                  v-if="isFullyApproved(row)"
                  class="action-btn action-btn--print"
                  title="Previsualizar requerimiento"
                  @click="openPdfPreview(row)"
                >
                  <v-icon x-small>mdi-eye-outline</v-icon>
                </button>
                <button
                  v-if="row.ReqStatus === 1 && row.UsrCreateID == $fun.getUserID()"
                  class="action-btn action-btn--send"
                  @click="openCircuitConfig(row)"
                >
                  Enviar
                </button>
                <button
                  v-if="row.ReqStatus >= 2 && row.ReqStatus !== 7"
                  class="action-btn action-btn--view"
                  @click="openCircuitView(row)"
                >
                  Ver circuito
                </button>
              </div>
            </template>
          </s-crud>
        </v-col>
      </v-row>
    </v-container>
  </div>
</template>

<script>
import SSelectCampaign from "@/components/Utils/SSelectCampaign.vue";
import SSelectArea from "@/components/Utils/SSelectArea.vue";
import SSelectPosition from "@/components/Utils/sSelectPosition.vue";
import SPeriods from "@/components/Utils/SPeriods.vue";
import PdfHmnStaffingRequirement from "./PdfHmnStaffingRequirement.vue";
import HmnApprovalCircuit from "./HmnApprovalCircuit.vue";
import GenUploadFiles from "@/services/General/GenUploadFiles";
import _sGenParam from "@/services/General/ParameterService";
import _sHmnStaffingRequirement from "@/services/HumanResource/RecruitmentSelection/HmnStaffingRequirement.js";
import _sApproval from "@/services/HumanResource/RecruitmentSelection/HmnRequirementApprovalService.js";
import _sGenPositionProfile from "@/services/General/GenPositionProfileService.js";

export default {
  name: "HmnStaffingRequirement",
  components: {
    SSelectCampaign,
    SSelectArea,
    SSelectPosition,
    SPeriods,
    PdfHmnStaffingRequirement,
    HmnApprovalCircuit,
  },
  data() {
    return {
      isAdmin: this.$fun.isAdmin(),
      periodYear: new Date().getFullYear(),
      userAreID: 0,
      dialogCircuit: false,
      dialogPdfPreview: false,
      selectedReqID: 0,
      selectedReqPstID: 0,
      selectedReqStatus: 1,
      selectedReqEstBudget: '',
      selectedPdfReqID: 0,
      isValidateBudget: false,
      filter: {
        isAdmin: false,
        UsrCreateID: null,
        ReqStatus: null,
        TypeRequirement: null,
        AreID: null,
        PstID: 0,
      },
      defaultHeaderData: {
        codigo: "SIG-ES-RH-FR-001",
        version: "04",
        fechaCreacion: "",
        ultimaRevision: "",
      },
      config: {
        model: {
          ReqID: "ID",
          SecCreate: "datetime",
          ReqEstBudget: "string",
          AsgAction: "",
        },
        service: _sHmnStaffingRequirement,
        headers: this.isAdmin
          ? [
              { text: "ID", value: "ReqID", width: 90 },
              { text: "Campaña", value: "CmpName" },
              { text: "Área", value: "AreName" },
              { text: "Cargo", value: "PstName" },
              { text: "Tipo", value: "TypeRequirementName" },
              { text: "Cantidad", value: "ReqQuantity" },
              { text: "Estado", value: "ReqStatusName" },
              { text: "Fecha", value: "SecCreate" },
              { text: "Sueldo Base", value: "ReqEstBudget" },
              {
                text: "Acciones",
                value: "AsgAction",
                sortable: false,
                width: 160,
              },
            ]
          : [
              { text: "ID", value: "ReqID" },
              { text: "Campaña", value: "CmpName" },
              { text: "Cargo", value: "PstName" },
              { text: "Cantidad", value: "ReqQuantity" },
              { text: "Estado", value: "ReqStatusName" },
              { text: "Tipo", value: "TypeRequirementName" },
              { text: "Fecha Creación", value: "SecCreate" },
              {
                text: "Acciones",
                value: "AsgAction",
                sortable: false,
                align: "center",
              },
            ],
      },
    };
  },
  mounted() {
    //  console.log("info",this.$fun.getUserInfo().CtrContract?.PstID);
     _sGenParam
        .search({ PrmName: 'ValBudgetPstID_RRHH'}, this.$fun.getUserID())
        .then(response =>{
          // console.log("response", response.data.PrmValue);
          this.isValidateBudget = (parseInt(response.data.PrmValue) == this.$fun.getUserInfo().CtrContract?.PstID) ? true : false;
        })
    this.isAdmin
      ? (this.filter.isAdmin = true)
      : (this.filter.UsrCreateID = this.$fun.getUserID());
    this.filter.PstID = this.$fun.getUserInfo().CtrContract?.PstID || 0;
  },
  computed: {
    canViewBudget() {
      return this.isAdmin || this.isValidateBudget;
    },
    canEditBudget() {
      return this.isValidateBudget;
    },
  },
  methods: {
    getBudgetDisplayValue(value) {
      if (value === null || value === undefined || value === "") return null;

      const numericValue = Number(value);
      if (!Number.isNaN(numericValue) && String(value).trim() !== "") {
        return numericValue;
      }

      try {
        const decryptedValue = this.$fun.decrypt(value);
        const parsedValue = Number(decryptedValue);
        return Number.isNaN(parsedValue) ? decryptedValue : parsedValue;
      } catch (error) {
        return value;
      }
    },
    onBudgetInput(value, item) {
      item.ReqEstBudget = value;
    },
    openPdfPreview(row) {
      this.selectedPdfReqID = row?.ReqID || 0;
      if (!this.selectedPdfReqID) {
        this.$fun.alert("No se encontró el ID del requerimiento", "warning");
        return;
      }
      this.dialogPdfPreview = true;
    },
    async loadHeaderConfig() {
      const fallback = { ...this.defaultHeaderData };
      try {
        const resp = await _sGenParam.listoptions(
          { Search: "PdfHmnStaffingRequirement" },
          this.$fun.getUserID()
        );

        if (!(resp.status === 200 && resp.data && resp.data.length)) {
          return fallback;
        }

        const rawValue = resp.data[0]?.PrmValue;
        if (!rawValue) {
          return fallback;
        }

        const parsed = JSON.parse(rawValue);
        return {
          ...fallback,
          codigo: parsed.codigo || fallback.codigo,
          version: parsed.version || fallback.version,
          fechaCreacion: parsed.fechaCreacion || fallback.fechaCreacion,
          ultimaRevision: parsed.ultimaRevision || fallback.ultimaRevision,
        };
      } catch (error) {
        return fallback;
      }
    },
    onCampaignSelected(cmpID, item) {
      if (!cmpID) item.ReqEndContract = null;
    },
    onDatesLoaded(dates, item) {
      if (dates && dates.CmpEndDate) item.ReqEndContract = dates.CmpEndDate;
    },
    onAreaChanged(areID, item) {
      item.AreID = areID;
      item.ReqPstID = null;
    },
    onPositionSelected(position, item) {
      if (position && typeof position === "object") {
        item.PstObjective = position.PstObjective || "";
        item.ImmediateBoss = position.ParentPstName || "";
      } else {
        item.PstObjective = "";
        item.ImmediateBoss = "";
      }
    },
    validateProjectionQuantity(row, requirement) {
      if (Number(row.WprQuantityProject) > Number(requirement.ReqQuantity)) {
        row.WprQuantityProject = requirement.ReqQuantity;
        this.$fun.alert(
          "La cantidad proyectada no puede ser mayor a la cantidad total requerida",
          "warning"
        );
      }
    },
    isCampaignType(item) {
      const campaignType = this.$const.TypeStaffRequirement["Campana"] || 2;
      return Number(item.TypeRequirement) === Number(campaignType);
    },
    addProjection(item) {
      if (!item.Projections) this.$set(item, "Projections", []);
      const newProjection = {
        PdsID: null,
        WprQuantityProject: 1,
        SecStatus: 1,
        UsrCreateID: this.$fun.getUserID(),
      };
      if (item.ReqID) newProjection.ReqID = item.ReqID;
      item.Projections.push(newProjection);
    },
    removeProjection(item, projection) {
      if (!item.Projections) return;
      if (projection.WprID) {
        projection.SecStatus = 0;
        projection.UsrUpdateID = this.$fun.getUserID();
      } else {
        const index = item.Projections.indexOf(projection);
        if (index > -1) item.Projections.splice(index, 1);
      }
    },
    save(item) {
      if (!item.CmpID) {
        this.$fun.alert("Seleccione una campaña", "warning");
        return;
      }
      // item.AreID = this.userAreID; // Asegurar que el área seleccionada se asigne al requerimiento
      if (!this.userAreID) {
        this.$fun.alert("Seleccione un área", "warning");
        return;
      }
      if (!item.ReqPstID) {
        this.$fun.alert("Seleccione un cargo", "warning");
        return;
      }
      if (!item.TypeRequirement) {
        this.$fun.alert("Seleccione el tipo de requerimiento", "warning");
        return;
      }
      //centro de costo requerido
      if (!item.CceID) {
        this.$fun.alert("Seleccione un centro de costo", "warning");
        return;
      }
      if (!item.ReqQuantity || Number(item.ReqQuantity) <= 0) {
        this.$fun.alert("La cantidad debe ser mayor a 0", "warning");
        return;
      }
      //si es el validador de presupuesto, el sueldo base es obligatorio
        if (this.isValidateBudget && (!item.ReqEstBudget || Number(item.ReqEstBudget) <= 0)) {
          this.$fun.alert("Ingrese un sueldo base válido", "warning");
          return;
        }
        

      if (this.isCampaignType(item)) {
        const projections = (item.Projections || []).filter(
          (p) => p.SecStatus !== 0
        );
        if (projections.length === 0) {
          this.$fun.alert(
            "Registre al menos una proyección semanal",
            "warning"
          );
          return;
        }
        const invalid = projections.find(
          (row) => !row.PdsID || Number(row.WprQuantityProject) <= 0
        );
        if (invalid) {
          this.$fun.alert(
            "Complete semana y cantidad en todas las proyecciones",
            "warning"
          );
          return;
        }
      } else {
        item.Projections = [];
      }

      if (!item.ReqStatus) item.ReqStatus = this.$const.SreStatus.EnCreacion;
      if (!item.SecStatus) item.SecStatus = this.$const.SecStatus.Activo;

      //encriptar el sueldo
      if (this.canEditBudget && item.ReqEstBudget !== null && item.ReqEstBudget !== undefined && item.ReqEstBudget !== "") {
        item.ReqEstBudget = this.$fun.encrypt(item.ReqEstBudget.toString());
      }

      item.AreID = this.userAreID; // Enviar el área seleccionada en el formulario
      item.UsrCreateID = this.$fun.getUserID();
      item.UsrUpdateID = this.$fun.getUserID();
      item.save();
    },
    openCircuitConfig(row) {
      this.selectedReqID = row.ReqID;
      this.selectedReqPstID = row.ReqPstID || 0;
      this.selectedReqStatus = 1;
      this.selectedReqEstBudget = row.ReqEstBudget || '';
      this.dialogCircuit = true;
    },
    openCircuitView(row) {
      this.selectedReqID = row.ReqID;
      this.selectedReqPstID = row.ReqPstID || 0;
      this.selectedReqStatus = row.ReqStatus;
      this.selectedReqEstBudget = row.ReqEstBudget;
      this.dialogCircuit = true;
    },
    isFullyApproved(row) {
      return row.ReqStatus > 1;
    },
    onCircuitSaved() {
      this.$refs?.grid?.refresh?.() || this.$forceUpdate();
    },
  },
  created() {
    this.filter.UsrCreateID = this.$fun.getUserID();
    const userInfo = this.$fun.getUserInfo();
    if (!this.$fun.isAdmin()) {
      this.userAreID = userInfo?.CtrContract?.AreID || 0;
    }
  },
};
</script>

<style scoped>
/* ── Variables ─────────────────────────────────────────────── */
:root {
  --c-bg: #f8f9fb;
  --c-surface: #ffffff;
  --c-border: #e4e7ed;
  --c-border-focus: #94a3b8;
  --c-text: #1e293b;
  --c-text-secondary: #64748b;
  --c-text-muted: #94a3b8;
  --c-accent: #3b5bdb;
  --c-accent-soft: #eef2ff;
  --c-success: #0d9488;
  --c-warning: #d97706;
  --c-danger: #e11d48;
  --radius: 8px;
  --radius-sm: 5px;
  --shadow-sm: 0 1px 3px rgba(0, 0, 0, 0.06), 0 1px 2px rgba(0, 0, 0, 0.04);
  --shadow-md: 0 4px 12px rgba(0, 0, 0, 0.08);
  --font: "DM Sans", "Segoe UI", sans-serif;
}

/* ── Base ──────────────────────────────────────────────────── */
.staffing-wrapper {
  font-family: var(--font);
  background: var(--c-bg);
  min-height: 100%;
}

.staffing-container {
  max-width: 100%;
}

/* ── Admin alert ───────────────────────────────────────────── */
.admin-alert {
  display: flex;
  align-items: center;
  margin: 12px 16px;
  padding: 10px 16px;
  background: #fffbeb;
  border: 1px solid #fde68a;
  border-radius: var(--radius);
  font-size: 13px;
  color: #92400e;
  font-weight: 500;
}

/* ── Filter bar ────────────────────────────────────────────── */
.filter-bar {
  display: flex;
  gap: 12px;
  padding: 16px 12px 8px;
  flex-wrap: wrap;
}

.filter-group {
  flex: 1;
  min-width: 160px;
}

.filter-input {
  font-size: 13px !important;
}

/* ── Form panel ────────────────────────────────────────────── */
.form-panel {
  padding: 4px 8px 16px;
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.form-section {
  background: var(--c-surface);
  border: 1px solid var(--c-border);
  border-radius: var(--radius);
  padding: 20px;
  box-shadow: var(--shadow-sm);
  transition: box-shadow 0.2s;
}

.form-section:hover {
  box-shadow: var(--shadow-md);
}

.form-section-label {
  display: inline-block;
  font-size: 11px;
  font-weight: 600;
  letter-spacing: 0.07em;
  text-transform: uppercase;
  color: var(--c-text-muted);
  margin-bottom: 16px;
}

.form-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
  gap: 14px;
}

.form-field {
  min-width: 0;
}

/* ── Projection section ────────────────────────────────────── */
.projection-section {
  padding: 20px;
}

.projection-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 16px;
}

.projection-hint {
  display: block;
  font-size: 12px;
  color: var(--c-text-muted);
  margin-top: 2px;
  font-weight: 400;
}

.btn-add-projection {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  padding: 7px 14px;
  background-color: #3b5bdb;
  color: #fff;
  border: none;
  border-radius: var(--radius-sm);
  font-size: 12px;
  font-weight: 600;
  cursor: pointer;
  letter-spacing: 0.02em;
  transition: background 0.15s, transform 0.1s;
  white-space: nowrap;
}

.btn-add-projection:hover {
  background: #2f4abf;
  transform: translateY(-1px);
}

.btn-add-projection:active {
  transform: translateY(0);
}

.projection-empty {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 4px;
  padding: 28px;
  border: 1.5px dashed var(--c-border);
  border-radius: var(--radius);
  background: #fafafa;
  color: var(--c-text-muted);
  font-size: 13px;
  text-align: center;
}

.projection-list-header {
  display: grid;
  grid-template-columns: 1fr 140px 40px;
  gap: 8px;
  padding: 0 4px 8px;
  font-size: 11px;
  font-weight: 600;
  color: var(--c-text-muted);
  letter-spacing: 0.05em;
  text-transform: uppercase;
  border-bottom: 1px solid var(--c-border);
  margin-bottom: 4px;
}

.projection-row {
  display: grid;
  grid-template-columns: 1fr 140px 40px;
  gap: 8px;
  align-items: center;
  padding: 6px 4px;
  border-radius: var(--radius-sm);
  transition: background 0.15s;
}

.projection-row:hover {
  background: #f8fafc;
}

.projection-cell {
  min-width: 0;
}

.projection-cell--action {
  display: flex;
  justify-content: center;
}

.qty-field {
  font-size: 13px !important;
}

/* Override Vuetify outlined for qty field */
.qty-field :deep(.v-input__slot) {
  border-color: var(--c-border) !important;
  border-radius: var(--radius-sm) !important;
}

.btn-remove-projection {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 28px;
  height: 28px;
  background: transparent;
  border: 1px solid var(--c-border);
  border-radius: 50%;
  color: var(--c-text-muted);
  cursor: pointer;
  transition: background 0.15s, border-color 0.15s, color 0.15s;
}

.btn-remove-projection:hover {
  background: #fff1f2;
  border-color: #fda4af;
  color: var(--c-danger);
}

/* ── Row actions ───────────────────────────────────────────── */
.row-actions {
  display: flex;
  align-items: center;
  gap: 6px;
}

.action-btn {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  padding: 4px 10px;
  border: none;
  border-radius: var(--radius-sm);
  font-size: 11.5px;
  font-weight: 600;
  cursor: pointer;
  transition: opacity 0.15s, transform 0.1s;
  letter-spacing: 0.02em;
  white-space: nowrap;
}

.action-btn:hover {
  opacity: 0.85;
  transform: translateY(-1px);
}

.action-btn:active {
  transform: translateY(0);
}

.action-btn--print {
  background: #f0fdf4;
  color: #15803d;
  border: 1px solid #86efac;
  padding: 5px 8px;
}

.action-btn--send {
  background: #3b5bdb;
  color: #fff;
}

.action-btn--view {
  background: #f0fdf4;
  color: #065f46;
  border: 1px solid #a7f3d0;
}

/* ── Transitions ───────────────────────────────────────────── */
.fade-expand-enter-active,
.fade-expand-leave-active {
  transition: opacity 0.25s ease, max-height 0.3s ease;
  overflow: hidden;
  max-height: 600px;
}

.fade-expand-enter,
.fade-expand-leave-to {
  opacity: 0;
  max-height: 0;
}

.row-fade-enter-active,
.row-fade-leave-active {
  transition: opacity 0.2s, transform 0.2s;
}

.row-fade-enter,
.row-fade-leave-to {
  opacity: 0;
  transform: translateX(-8px);
}

.slide-down-enter-active,
.slide-down-leave-active {
  transition: opacity 0.2s, transform 0.2s;
}

.slide-down-enter,
.slide-down-leave-to {
  opacity: 0;
  transform: translateY(-8px);
}
.hierarchy-box{
  border:2px solid #000;
  padding:10px;
  text-align:center;
  margin:10px auto;
  width:220px;
}

.hierarchy-container{
  border:2px solid #000;
  padding:15px;
}

@media print {

  .hierarchy-box{
    border:2px solid #000 !important;
  }

  .hierarchy-container{
    border:2px solid #000 !important;
  }

  *{
    -webkit-print-color-adjust: exact;
    print-color-adjust: exact;
  }

}
</style>