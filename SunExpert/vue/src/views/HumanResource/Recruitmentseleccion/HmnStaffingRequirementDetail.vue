<template>
  <v-card class="rounded-xl elevation-2">
    <!-- Header Premium -->
    <div class="modern-header-detail">
      <div class="header-content-detail">
        <div class="header-left-detail">
          <v-icon class="header-icon-detail" size="32" color="white">mdi-briefcase-check</v-icon>
          <div class="header-text">
            <h2 class="header-title-detail">
              Requerimiento de Personal #{{ requirement.ReqID }}
            </h2>
            <p class="header-subtitle">{{ requirement.CmpName }}</p>
          </div>
        </div>
        <div class="header-actions-detail">
          <v-chip
            :color="getStatusColor(requirement.ReqStatus)"
            text-color="white"
            class="mr-2"
          >
            {{ requirement.ReqStatusName || 'En Creación' }}
          </v-chip>
          <v-btn icon large class="close-btn" @click="$emit('close')">
            <v-icon color="white">mdi-close</v-icon>
          </v-btn>
        </div>
      </div>
    </div>

    <v-container fluid class="px-6 pt-6 pb-4">
      <!-- Loading state -->
      <div v-if="loading" class="text-center py-8">
        <v-progress-circular indeterminate color="primary" size="50" />
        <p class="mt-3 grey--text text-caption">Cargando información...</p>
      </div>

      <!-- Main content -->
      <template v-if="!loading && requirement.ReqID">
        <v-row>
          <!-- Left column: Basic info -->
          <v-col cols="12" md="8">
            <!-- Sección: Información Básica -->
            <v-card outlined class="mb-4 section-card">
              <v-card-title class="section-title">
                <v-icon small class="mr-2">mdi-information</v-icon>
                Información Básica
              </v-card-title>
              <v-divider></v-divider>
              <v-card-text class="section-content">
                <v-row>
                  <v-col cols="12" sm="6">
                    <div class="info-field">
                      <span class="label">Área</span>
                      <span class="value">{{ requirement.AreName }}</span>
                    </div>
                  </v-col>
                  <v-col cols="12" sm="6">
                    <div class="info-field">
                      <span class="label">Cargo Solicitado</span>
                      <span class="value">{{ requirement.PstName }}</span>
                    </div>
                  </v-col>
                </v-row>
                <v-row>
                  <v-col cols="12" sm="6">
                    <div class="info-field">
                      <span class="label">Campaña</span>
                      <span class="value">{{ requirement.CmpName }}</span>
                    </div>
                  </v-col>
                  <v-col cols="12" sm="6">
                    <div class="info-field">
                      <span class="label">Tipo de Requerimiento</span>
                      <span class="value">{{ requirement.TypeRequirementName }}</span>
                    </div>
                  </v-col>
                </v-row>
                <v-row>
                  <v-col cols="12" sm="6">
                    <div class="info-field">
                      <span class="label">Cantidad Requerida</span>
                      <span class="value text-h5 primary--text">{{ requirement.ReqQuantity }}</span>
                    </div>
                  </v-col>
                  <v-col cols="12" sm="6" v-if="isAdmin">
                    <div class="info-field">
                      <span class="label">Sueldo Base</span>
                      <span class="value">{{ formatCurrency(getBudgetDisplayValue(requirement.ReqEstBudget)) }}</span>
                    </div>
                  </v-col>
                </v-row>
              </v-card-text>
            </v-card>

            <!-- Sección: Circuito de Aprobación -->
            <v-card outlined class="mb-4 section-card">
              <v-card-title class="section-title">
                <v-icon small class="mr-2">mdi-check-decagram</v-icon>
                Circuito de Aprobación
              </v-card-title>
              <v-divider></v-divider>
              <v-card-text class="section-content">
                <div v-if="approvalList.length === 0" class="grey--text text-center py-4">
                  <v-icon>mdi-information-outline</v-icon>
                  <p class="mt-2">Sin circuito configurado aún</p>
                </div>
                <v-timeline v-else :dense="true" class="approval-timeline">
                  <v-timeline-item
                    v-for="approval in approvalList"
                    :key="approval.RapID"
                    :color="getApprovalColor(approval.RapStatus)"
                    small
                  >
                    <template v-slot:opposite>
                      <span class="timeline-order">Nivel {{ approval.RapApprovalOrd }}</span>
                    </template>

                    <v-card
                      :outlined="approval.RapStatus === 2"
                      :color="approval.RapStatus === 2 ? 'blue lighten-5' : approval.RapStatus === 4 ? 'green lighten-5' : approval.RapStatus === 3 ? 'red lighten-5' : 'grey lighten-5'"
                      class="approval-card"
                    >
                      <v-card-text>
                        <div class="d-flex justify-space-between align-center mb-2">
                          <strong>{{ approval.PstName }}</strong>
                          <v-chip
                            :color="getStatusColor(approval.RapStatus)"
                            text-color="white"
                            x-small
                          >
                            {{ getStatusText(approval.RapStatus) }}
                          </v-chip>
                        </div>
                        <p class="text-caption grey--text">{{ approval.PrsName || 'Pendiente' }}</p>
                        <p v-if="approval.RapApprovalDT" class="text-caption grey--text">
                          {{ $fun.formatDateTimeView(approval.RapApprovalDT) }}
                        </p>
                        <p v-if="approval.RapObservation" class="text-caption mt-2 orange--text">
                          📝 {{ approval.RapObservation }}
                        </p>
                      </v-card-text>
                    </v-card>
                  </v-timeline-item>
                </v-timeline>
              </v-card-text>
            </v-card>
          </v-col>

          <!-- Right column: Summary -->
          <v-col cols="12" md="4">
            <!-- Summary Card -->
            <v-card outlined class="section-card sticky-summary">
              <v-card-title class="section-title">
                <v-icon small class="mr-2">mdi-file-document</v-icon>
                Resumen
              </v-card-title>
              <v-divider></v-divider>
              <v-card-text class="section-content">
                <div class="summary-item">
                  <span class="label">ID Requerimiento</span>
                  <span class="value font-weight-bold">{{ requirement.ReqID }}</span>
                </div>
                <v-divider class="my-2"></v-divider>

                <div class="summary-item">
                  <span class="label">Estado Actual</span>
                  <v-chip
                    :color="getStatusColor(requirement.ReqStatus)"
                    text-color="white"
                    small
                    class="mt-1"
                  >
                    {{ requirement.ReqStatusName }}
                  </v-chip>
                </div>
                <v-divider class="my-2"></v-divider>

                <div class="summary-item">
                  <span class="label">Solicitado por</span>
                  <span class="value text-caption">{{ requirement.UsrCreateName }}</span>
                </div>
                <v-divider class="my-2"></v-divider>

                <div class="summary-item">
                  <span class="label">Fecha de Creación</span>
                  <span class="value text-caption">
                    {{ $fun.formatDateTimeView(requirement.SecCreate) }}
                  </span>
                </div>
                <v-divider class="my-2"></v-divider>

                <div class="summary-item">
                  <span class="label">Aprobaciones Pendientes</span>
                  <v-chip
                    color="primary"
                    text-color="white"
                    small
                    class="mt-1"
                  >
                    {{ countPending() }}
                  </v-chip>
                </div>

                <v-divider class="mt-4 mb-3"></v-divider>

                <!-- Action buttons -->
                <template v-if="canApproveOrReject">
                  <!-- Campo Presupuesto/Sueldo Base (solo admins y encargado de presupuesto) -->
                  <v-text-field
                    v-if="canViewBudgetField"
                    v-model="reqEstBudget"
                    label="Sueldo Base"
                    type="number"
                    step="0.01"
                    min="0"
                    outlined
                    dense
                    :readonly="isBudgetReadOnly"
                    :required="isValBudgetPerson"
                    :rules="isValBudgetPerson ? [(v) => v > 0 || 'Campo requerido'] : []"
                    prefix="S/"
                    class="mb-3"
                    hide-details
                  />

                  <v-textarea
                    v-model="observation"
                    label="Observación"
                    outlined
                    dense
                    rows="3"
                    hint="Requerido para rechazar"
                    class="mb-3"
                    hide-details
                  ></v-textarea>

                  <v-btn
                    block
                    small
                    color="success"
                    @click="approve"
                    :loading="processing"
                    class="mb-2"
                  >
                    <v-icon left small>mdi-check-circle</v-icon>
                    Aprobar
                  </v-btn>

                  <v-btn
                    block
                    small
                    color="error"
                    @click="reject"
                    :loading="processing"
                  >
                    <v-icon left small>mdi-close-circle</v-icon>
                    Rechazar
                  </v-btn>
                </template>
                <template v-else>
                  <v-alert type="info" dense outlined class="text-caption">
                    <v-icon x-small>mdi-information</v-icon>
                    No tienes un nivel pendiente en este circuito
                  </v-alert>
                </template>
              </v-card-text>
            </v-card>
          </v-col>
        </v-row>
      </template>

      <!-- Empty state -->
      <template v-if="!loading && !requirement.ReqID">
        <v-alert type="warning" dense outlined>
          No se encontró la información del requerimiento
        </v-alert>
      </template>
    </v-container>
  </v-card>
</template>

<script>
import _sStaffingRequirement from "@/services/HumanResource/RecruitmentSelection/HmnStaffingRequirement.js";
import _sApproval from "@/services/HumanResource/RecruitmentSelection/HmnRequirementApprovalService.js";
import _sGenParam from "@/services/General/ParameterService";
import _sAuth from "@/services/AuthService";

export default {
  name: "HmnStaffingRequirementDetail",
  props: {
    reqID: {
      type: Number,
      required: true,
    },
  },
  data() {
    return {
      loading: true,
      processing: false,
      routeSecurity: null,
      requirement: {
        ReqID: 0,
      },
      approvalList: [],
      observation: "",
      valBudgetPstID: 0,
      reqEstBudget: 0,
    };
  },
  computed: {
    isAdmin() {
      if (this.routeSecurity && this.routeSecurity.IsLevelAdmin !== undefined) {
        console.log("Route security admin level:", this.routeSecurity);
        
        return !!this.routeSecurity.IsLevelAdmin;
      }
      return this.$fun.isAdmin();
    },
    userPstID() {
      const info = this.$fun.getUserInfo();
      return info && info.CtrContract ? info.CtrContract.PstID : 0;
    },
    isValBudgetPerson() {
      return this.valBudgetPstID > 0 && this.userPstID === this.valBudgetPstID;
    },
    canViewBudgetField() {
      return this.isValBudgetPerson;
    },
    isBudgetReadOnly() {
      return this.isAdmin && !this.isValBudgetPerson;
    },
    currentPendingLevel() {
      return this.approvalList.find((a) => a.RapStatus === 2) || null;
    },
    canApproveOrReject() {
      if (!this.currentPendingLevel) return false;
      return this.currentPendingLevel.ApprovalPstID === this.userPstID;
    },
  },
  methods: {
    loadRouteSecurity() {
      const routeSecurity = this.$route?.params?.security;
      if (routeSecurity && routeSecurity.UsoID != null) {
        this.routeSecurity = routeSecurity;
        return;
      }

      _sAuth
        .userOption(this.$fun.getUserID(), "HMN_STAFFING_REQUIREMENT")
        .then((r) => {
          if (r && r.data) {
            this.routeSecurity = r.data;
          }
        })
        .catch(() => {
          this.routeSecurity = null;
        });
    },
    loadRequirement() {
      this.loading = true;
      _sStaffingRequirement
        .byID(this.reqID, this.$fun.getUserID())
        .then((r) => {
          if (r.data) {
            this.requirement = r.data;
            console.log("Requirement loaded:", r.data,this.getBudgetDisplayValue(this.requirement.ReqEstBudget));
            
            this.reqEstBudget = this.getBudgetDisplayValue(this.requirement.ReqEstBudget);
          }
        })
        .catch(() => {
          this.$fun.alert("Error al cargar el requerimiento", "error");
        })
        .finally(() => {
          this.loading = false;
        });
    },
    loadApprovals() {
      Promise.all([
        _sApproval.byReqID(this.reqID, this.$fun.getUserID()),
        _sGenParam.search({ PrmName: "ValBudgetPstID_RRHH" }, this.$fun.getUserID()),
      ])
      .then((results) => {
        this.approvalList = results[0].data || [];
        const budgetParam = results[1].data || {};
        this.valBudgetPstID = budgetParam.PrmValue ? parseInt(budgetParam.PrmValue) : 0;
      })
      .catch(() => {
        this.approvalList = [];
      });
    },
    countPending() {
      return this.approvalList.filter((a) => a.RapStatus === 2).length;
    },
    getStatusColor(status) {
      switch (status) {
        case 1:
          return "grey";
        case 2:
          return "primary";
        case 3:
          return "error";
        case 4:
          return "success";
        case 5:
          return "success";
        case 7:
          return "error";
        default:
          return "grey";
      }
    },
    getStatusText(status) {
      switch (status) {
        case 1:
          return "No asignado";
        case 2:
          return "Pendiente";
        case 3:
          return "Rechazado";
        case 4:
          return "Aprobado";
        default:
          return "Desconocido";
      }
    },
    getApprovalColor(status) {
      switch (status) {
        case 2:
          return "info";
        case 3:
          return "error";
        case 4:
          return "success";
        default:
          return "grey";
      }
    },
    formatCurrency(value) {
      if (!value) return "PEN 0.00";
      return new Intl.NumberFormat("es-SV", {
        style: "currency",
        currency: "PEN",
      }).format(value);
    },
    getBudgetDisplayValue(value) {
      if (value === null || value === undefined || value === "") return 0;

      const numericValue = Number(value);
      if (!Number.isNaN(numericValue) && String(value).trim() !== "") {
        return numericValue;
      }

      try {
        const decryptedValue = this.$fun.decrypt(value);
        const parsedValue = Number(decryptedValue);
        return Number.isNaN(parsedValue) ? 0 : parsedValue;
      } catch (error) {
        return 0;
      }
    },
    getBudgetEncryptedValue(value) {
      const numericValue = Number(value);
      if (Number.isNaN(numericValue) || numericValue <= 0) return null;
      return this.$fun.encrypt(numericValue.toString());
    },
    approve() {
      // Si es el encargado de presupuesto, validar que lo haya llenado
      if (this.isValBudgetPerson && (!this.reqEstBudget || this.reqEstBudget <= 0)) {
        this.$fun.alert("Debe ingresar el presupuesto/sueldo base antes de aprobar", "warning");
        return;
      }
      
      this.$fun.alert("¿Aprobar este nivel?", "question").then((result) => {
        if (!result?.isConfirmed) return;
        this.processing = true;
        _sApproval
          .approve(
            {
              RapID: this.currentPendingLevel.RapID,
              RapStatus: 4,
              RapObservation: this.observation,
              ReqEstBudget: this.isValBudgetPerson ? this.getBudgetEncryptedValue(this.reqEstBudget) : null,
              ReqID: this.reqID,
            },
            this.$fun.getUserID()
          )
          .then(() => {
            this.$fun.alert("Aprobado correctamente", "success");
            this.observation = "";
            this.reqEstBudget = 0;
            this.$emit("saved");
            this.loadApprovals();
          })
          .catch((e) => {
            this.$fun.alert(e.response?.data?.Message || "Error al aprobar", "error");
          })
          .finally(() => {
            this.processing = false;
          });
      });
    },
    reject() {
      if (!this.observation || this.observation.trim() === "") {
        this.$fun.alert(
          "Debe ingresar una observación para rechazar",
          "warning"
        );
        return;
      }
      this.$fun.alert("¿Rechazar este requerimiento?", "question").then((result) => {
        if (!result?.isConfirmed) return;
        this.processing = true;
        _sApproval
          .approve(
            {
              RapID: this.currentPendingLevel.RapID,
              RapStatus: 3,
              RapObservation: this.observation,
            },
            this.$fun.getUserID()
          )
          .then(() => {
            this.$fun.alert("Requerimiento rechazado", "success");
            this.observation = "";
            this.$emit("saved");
            this.$emit("close");
          })
          .catch((e) => {
            this.$fun.alert(e.response?.data?.Message || "Error al rechazar", "error");
          })
          .finally(() => {
            this.processing = false;
          });
      });
    },
  },
  created() {
    this.loadRouteSecurity();
    this.loadRequirement();
    this.loadApprovals();
  },
};
</script>

<style scoped>
/* Header premium */
.modern-header-detail {
  background: linear-gradient(135deg, #04abc5 0%, #00a3ba 100%);
  padding: 12px;
  color: white;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
  border-radius: 12px 12px 0 0;
}

.header-content-detail {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.header-left-detail {
  display: flex;
  gap: 12px;
  align-items: center;
  flex: 1;
}

.header-icon-detail {
  background: rgba(255, 255, 255, 0.2);
  padding: 12px;
  border-radius: 12px;
  backdrop-filter: blur(10px);
}

.header-text {
  flex: 1;
}

.header-title-detail {
  font-size: 1.2rem;
  margin: 0;
  font-weight: 600;
}

.header-subtitle {
  font-size: 0.85rem;
  margin: 4px 0 0 0;
  opacity: 0.85;
}

.header-actions-detail {
  display: flex;
  gap: 8px;
  align-items: center;
}

.close-btn {
  background: rgba(255, 255, 255, 0.1) !important;
}

.close-btn:hover {
  background: rgba(255, 255, 255, 0.2) !important;
}

/* Section styling */
.section-card {
  border: 1px solid #e8eef5 !important;
  border-radius: 8px;
  transition: all 0.2s ease;
}

.section-card:hover {
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.06);
}

.section-title {
  display: flex;
  align-items: center;
  font-weight: 600;
  color: #04abc5;
  font-size: 0.95rem;
  padding: 12px 16px !important;
}

.section-content {
  padding: 12px 16px !important;
}

.info-field {
  display: flex;
  flex-direction: column;
  gap: 4px;
  margin-bottom: 8px;
}

.info-field .label {
  font-size: 0.75rem;
  font-weight: 600;
  color: #666;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.info-field .value {
  font-size: 0.95rem;
  color: #222;
  font-weight: 500;
}

.summary-item {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.summary-item .label {
  font-size: 0.75rem;
  font-weight: 600;
  color: #999;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.summary-item .value {
  font-size: 0.9rem;
  color: #333;
  font-weight: 500;
}

.sticky-summary {
  position: sticky;
  top: 60px;
}

/* Timeline */
.approval-timeline {
  padding: 8px 0;
}

.timeline-order {
  font-size: 0.8rem;
  font-weight: 600;
  color: #999;
  text-align: right;
  padding-right: 12px;
}

.approval-card {
  border-radius: 6px !important;
  transition: all 0.2s ease;
}

.approval-card:hover {
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
}
</style>
