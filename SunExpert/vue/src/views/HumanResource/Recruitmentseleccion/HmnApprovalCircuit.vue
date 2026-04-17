<template>
  <v-card class="rounded-xl">
    <!-- Header -->
    <div class="modern-header">
      <div class="header-content">
        <div class="header-left">
          <v-icon class="header-icon" size="28" color="white">mdi-check-decagram</v-icon>
          <h2 class="header-title" style="text-transform: uppercase; font-size: 1.1rem">
            {{ isConfigMode ? 'Configurar Circuito de Aprobación' : 'Circuito de Aprobación' }}
          </h2>
        </div>
        <div class="header-actions">
          <v-btn icon large class="close-btn" @click="$emit('close')">
            <v-icon color="white">mdi-close</v-icon>
          </v-btn>
        </div>
      </div>
    </div>

    <v-container fluid class="px-4 pt-4 pb-4">
      <!-- Loading -->
      <div v-if="loading" class="text-center py-4">
        <v-progress-circular indeterminate color="primary" />
        <div class="mt-2 grey--text">Cargando circuito...</div>
      </div>

      <!-- MODO CONFIGURACION: Agregar aprobadores con drag & drop -->
      <template v-if="isConfigMode && !loading">
        <div class="text-caption grey--text mb-2">
          <v-icon x-small>mdi-drag</v-icon> Arrastre para reordenar los niveles
        </div>
        <v-list dense class="elevation-1 mb-2 pa-0">
          <draggable
            v-model="approvalLevels"
            @end="updateOrder"
            :move="onMove"
            handle=".drag-handle"
          >
            <v-list-item
              v-for="(row, index) in approvalLevels"
              :key="row._id"
              class="drag-item"
              style="border-bottom: 1px solid #eee;"
            >
                <v-list-item-avatar
                  size="36"
                  color="primary"
                  :class="isLastLevel(index) ? 'drag-disabled' : 'drag-handle'"
                  :style="isLastLevel(index) ? 'cursor: not-allowed; display: flex; align-items: center; justify-content: center;' : 'cursor: grab; display: flex; align-items: center; justify-content: center;'"
                >
                <span class="white--text font-weight-bold">{{ index + 1 }}</span>
                </v-list-item-avatar>
              <v-list-item-content class="py-1">
                <s-select-position
                  v-model="row.ApprovalPstID"
                  :text="row.PstName"
                  clearable
                  :disabled="isLastLevel(index)"
                  @change="onPositionChange($event, row)"
                />
              </v-list-item-content>
              <v-list-item-action>
                <v-btn
                  v-if="!isLastLevel(index)"
                  icon
                  small
                  color="error"
                  @click="removeLevel(index)"
                >
                  <v-icon small>mdi-delete</v-icon>
                </v-btn>
              </v-list-item-action>
            </v-list-item>
          </draggable>
          <v-list-item v-if="approvalLevels.length === 0">
            <v-list-item-content class="text-center grey--text py-3">
              Agregue al menos un nivel de aprobación
            </v-list-item-content>
          </v-list-item>
        </v-list>

        <div class="d-flex justify-space-between mt-4">
          <v-btn small color="info" @click="addLevel">
            <v-icon left small>mdi-plus</v-icon>
            Agregar nivel
          </v-btn>
          <v-btn
            small
            color="primary"
            @click="saveAndSend"
            :disabled="approvalLevels.length === 0"
            :loading="saving"
          >
            <v-icon left small>mdi-send</v-icon>
            Guardar y Enviar
          </v-btn>
        </div>
      </template>

      <!-- MODO APROBACION: Ver estado y aprobar/rechazar -->
      <template v-if="!isConfigMode && !loading">
        <v-data-table
          dense
          :items="approvalList"
          :headers="headersApproval"
          hide-default-footer
          item-key="RapID"
        >
          <template v-slot:[`item.RapStatusName`]="{ item }">
            <v-chip
              x-small
              :color="getStatusColor(item.RapStatus)"
            >
              {{ item.RapStatusName || getStatusText(item.RapStatus) }}
            </v-chip>
          </template>
          <template v-slot:[`item.RapApprovalDT`]="{ item }">
            {{ item.RapApprovalDT ? $fun.formatDateTimeView(item.RapApprovalDT) : '' }}
          </template>
        </v-data-table>

        <!-- Panel de aprobacion para el usuario actual -->
        <template v-if="canApprove">
          <v-divider class="my-3"></v-divider>
          <v-card outlined class="pa-3">
            <div class="text-subtitle-2 mb-2">
              Nivel {{ currentPendingLevel.RapApprovalOrd }} - Su turno de aprobar
            </div>

            <!-- Campo Presupuesto/Sueldo Base (solo admins y encargado de presupuesto) -->
            <v-row v-if="canViewBudgetField" class="mb-3">
              <v-col cols="12" md="6">
                <v-text-field
                  v-model="reqEstBudget"
                  label="Presupuesto/Sueldo Base"
                  type="number"
                  step="0.01"
                  min="0"
                  outlined
                  dense
                  :readonly="isBudgetReadOnly"
                  :required="isValBudgetPerson"
                  :rules="isValBudgetPerson ? [(v) => v > 0 || 'Campo requerido'] : []"
                  prefix="S/"
                  hide-details
                />
              </v-col>
            </v-row>

            <v-textarea
              v-model="observation"
              label="Observación (opcional)"
              outlined
              dense
              rows="2"
              hide-details
              class="mb-3"
            ></v-textarea>
            <div class="d-flex justify-end">
              <v-btn
                small
                color="error"
                class="mr-2"
                @click="reject"
                :loading="processing"
              >
                <v-icon left small>mdi-close-circle</v-icon>
                Rechazar
              </v-btn>
              <v-btn
                small
                color="success"
                @click="approve"
                :loading="processing"
              >
                <v-icon left small>mdi-check-circle</v-icon>
                Aprobar
              </v-btn>
            </div>
          </v-card>
        </template>
      </template>
    </v-container>
  </v-card>
</template>

<script>
import draggable from "vuedraggable";
import SSelectPosition from "@/components/Utils/sSelectPosition.vue";
import _sApproval from "@/services/HumanResource/RecruitmentSelection/HmnRequirementApprovalService.js";
import _sGenParam from "@/services/General/ParameterService";
import _sAuth from "@/services/AuthService";

let _uid = 0;

export default {
  name: "HmnApprovalCircuit",
  components: { draggable, SSelectPosition },
  props: {
    reqID: { type: Number, required: true },
    reqPstID: { type: Number, default: 0 },
    reqStatus: { type: Number, default: 1 },
    reqEstBudget: { type: String, default: '' },
  },
  data() {
    return {
      loading: false,
      routeSecurity: null,
      // Modo configuracion
      approvalLevels: [],
      saving: false,
      // Modo aprobacion
      approvalList: [],
      observation: "",
      processing: false,
      // Presupuesto/Sueldo
      valBudgetPstID: 0,
      // Headers para tabla de aprobacion
      headersApproval: [
        { text: "Orden", value: "RapApprovalOrd", width: 80, align: "center" },
        { text: "Cargo", value: "PstName" },
        { text: "Estado", value: "RapStatusName", width: 120, align: "center" },
        { text: "Aprobador", value: "PrsName", width: 150 },
        { text: "Fecha", value: "RapApprovalDT", width: 150 },
        { text: "Observación", value: "RapObservation" },
      ],
    };
  },
  computed: {
    isConfigMode() {
      return this.reqStatus === 1;
    },
    isAdmin() {
      if (this.routeSecurity && this.routeSecurity.IsLevelAdmin !== undefined) {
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
      return this.approvalList.find(a => a.RapStatus === 2) || null;
    },
    canApprove() {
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
    // --- MODO CONFIGURACION ---
    loadCircuit() {
      this.loading = true;
      _sApproval
        .getCircuit(this.reqID, this.reqPstID, this.$fun.getUserID())
        .then((r) => {
          const data = r.data || [];
          console.log("circuit data", data);
          
          this.approvalLevels = data.map((item) => ({
            _id: ++_uid,
            ApprovalPstID: item.ApprovalPstID,
            PstName: item.PstName || "",
          }));
        })
        .catch(() => {
          // Si falla, dejar vacio para que el usuario agregue manualmente
          this.approvalLevels = [];
        })
        .finally(() => {
          this.loading = false;
        });
    },
    addLevel() {
      const newLevel = {
        _id: ++_uid,
        ApprovalPstID: null,
        PstName: "",
      };

      // Mantener fijos los 2 últimos niveles al agregar nuevos.
      const lockedCount = Math.min(2, this.approvalLevels.length);
      const insertIndex = this.approvalLevels.length - lockedCount;
      this.approvalLevels.splice(insertIndex, 0, newLevel);
    },
    removeLevel(index) {
      this.approvalLevels.splice(index, 1);
    },
    isLastLevel(index) {
      return index === this.approvalLevels.length - 1 || index === this.approvalLevels.length - 2;
    },
    onMove(evt) {
      const lastIndex = this.approvalLevels.length - 1;
      const secondLastIndex = this.approvalLevels.length - 2;
      const draggedIndex = evt.draggedContext?.index;
      const relatedIndex = evt.relatedContext?.index;

      // Bloquear mover últimos 2 niveles ni colocar elementos después de ellos
      if (draggedIndex === lastIndex || draggedIndex === secondLastIndex) return false;
      if ((relatedIndex === lastIndex || relatedIndex === secondLastIndex) && evt.willInsertAfter) return false;
      return true;
    },
    updateOrder() {
      // vuedraggable ya actualiza el array, solo forzamos re-render
      this.approvalLevels = [...this.approvalLevels];
    },
    onPositionChange(item, row) {
      if (item) {
        row.PstName = item.GenDescription || "";
      }
    },
    saveAndSend() {
      const invalid = this.approvalLevels.find(l => !l.ApprovalPstID);
      if (invalid) {
        this.$fun.alert("Seleccione un cargo en todos los niveles", "warning");
        return;
      }

      const pstIds = this.approvalLevels.map(l => l.ApprovalPstID);
      const hasDuplicates = pstIds.length !== new Set(pstIds).size;
      if (hasDuplicates) {
        this.$fun.alert("No puede repetir cargos en el circuito", "warning");
        return;
      }

      this.$fun
        .alert("¿Enviar este requerimiento a aprobación?", "question")
        .then((result) => {
          if (!result?.isConfirmed) return;
          this.saving = true;

          // Preparar batch con orden actualizado
          const batch = this.approvalLevels.map((level, index) => ({
            ApprovalPstID: level.ApprovalPstID,
            RapApprovalOrd: index + 1,
            RapStatus: 2,
            SecStatus: 1,
            UsrCreateID: this.$fun.getUserID(),
          }));

          _sApproval
            .saveBatch(batch, this.reqID, this.$fun.getUserID())
            .then(() => {
              this.$fun.alert("Circuito de aprobación guardado y enviado", "success");
              this.$emit("saved");
              this.$emit("close");
            })
            .catch((e) => {
              this.$fun.alert(
                e.response?.data?.Message || "Error al guardar el circuito",
                "error"
              );
            })
            .finally(() => {
              this.saving = false;
            });
        });
    },

    // --- MODO APROBACION ---
    loadApprovals() {
      this.loading = true;
      Promise.all([
        _sApproval.byReqID(this.reqID, this.$fun.getUserID()),
        _sGenParam
        .search({ PrmName: 'ValBudgetPstID_RRHH'}, this.$fun.getUserID())
      ])
      .then((results) => {
        this.approvalList = results[0].data || [];
        const budgetParam = results[1].data || {};
        
        console.log("Approval list", this.approvalList, "Budget Param", budgetParam);
        this.valBudgetPstID = budgetParam.PrmValue ? parseInt(budgetParam.PrmValue) : 0;

        const budgetRaw = this.reqEstBudget;
        if (budgetRaw !== undefined && budgetRaw !== null && budgetRaw !== "") {
          this.reqEstBudget = this.getBudgetDisplayValue(budgetRaw);
        }
      })
      .finally(() => {
        this.loading = false;
      });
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
        this.$fun.alert("Debe ingresar una observación para rechazar", "warning");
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
    getStatusColor(status) {
      switch (status) {
        case 1: return "grey";
        case 2: return "";
        case 3: return "error";
        case 4: return "success";
        default: return "";
      }
    },
    getStatusText(status) {
      switch (status) {
        case 1: return "No asignado";
        case 2: return "Pendiente";
        case 3: return "Rechazado";
        case 4: return "Aprobado";
        default: return "";
      }
    },
  },
  created() {
    this.loadRouteSecurity();
    if (this.isConfigMode) {
      this.loadCircuit();
    } else {
      this.loadApprovals();
    }
  },
};
</script>

<style scoped>
.modern-header {
  background: linear-gradient(135deg, #04abc5 0%, #04abc5 100%);
  padding: 8px;
  color: white;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
}

.header-icon {
  background: rgba(255, 255, 255, 0.2);
  padding: 8px;
  border-radius: 12px;
  backdrop-filter: blur(10px);
}

.header-title {
  flex: 1;
}

.header-content {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.header-left {
  width: 100%;
  display: flex;
  gap: 8px;
  align-items: center;
  flex: 1 1 0%;
}

.drag-item:hover {
  background-color: #f5f5f5;
}

.drag-handle:active {
  cursor: grabbing;
}

.sortable-ghost {
  opacity: 0.4;
  background-color: #e3f2fd;
}
</style>
