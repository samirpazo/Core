<template>
  <v-card class="boss-approval-card">
    <!-- Header -->
    <div class="approval-header">
      <div class="header-content">
        <v-icon size="32" color="white" class="mr-3">mdi-account-check</v-icon>
        <div>
          <h2 class="header-title">Aprobación de Candidatos</h2>
          <p class="header-subtitle">Etapa: Entrevista con Jefe de Área</p>
        </div>
      </div>
      <v-btn icon large @click="$emit('close')" class="close-btn">
        <v-icon color="white">mdi-close</v-icon>
      </v-btn>
    </div>

    <!-- Content -->
    <v-container fluid class="pa-6">
      <!-- Loading state -->
      <div v-if="loading" class="text-center py-8">
        <v-progress-circular indeterminate color="primary" size="50" />
        <p class="mt-3 grey--text text-caption">Cargando candidatos...</p>
      </div>

      <!-- Table with candidates -->
      <template v-if="!loading && candidates.length > 0">
        <div class="table-wrapper">
          <table class="candidates-table">
            <thead>
              <tr>
                <th>N°</th>
                <th>DNI</th>
                <th>Candidato</th>
                <th>Edad</th>
                <th>Residencia Actual</th>
                <th>Cambio Residencia</th>
                <th>Celular</th>
                <th>Disponibilidad</th>
                <th>Trabaja Actualmente</th>
                <th>Empresas Resaltantes</th>
                <th>Experiencia</th>
                <th>Contacto Referencias</th>
                <th>Perfil Profesional</th>
                <th>Criterios Indispensables</th>
                <th>Descripción Experiencia</th>
                <th>Salario Actual</th>
                <th>Pretensión Salarial</th>
                <th>Conformidad Condiciones</th>
                <th>Acciones</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="candidate in candidates" :key="candidate.CprID" class="candidate-row">
                <td class="row-num">{{ candidate.RowNum }}</td>
                <td class="text-bold">{{ candidate.PrsDocumentNumber }}</td>
                <td class="text-bold">{{ candidate.CandidateName }}</td>
                <td class="text-center">{{ candidate.Age }}</td>
                <td>{{ candidate.ResidenciaActual || '-' }}</td>
                <td>{{ candidate.DisponibilidadCambioResidencia || '-' }}</td>
                <td>{{ candidate.Phone || '-' }}</td>
                <td>{{ candidate.Disponibilidad || '-' }}</td>
                <td>{{ candidate.TrabajaActualmente || '-' }}</td>
                <td>{{ candidate.EmpresasResaltantes || '-' }}</td>
                <td>{{ candidate.Experiencia || '-' }}</td>
                <td>{{ candidate.ContactoReferencias || '-' }}</td>
                <td>{{ candidate.PerfilProfesional || '-' }}</td>
                <td>{{ candidate.CriteriosIndispensables || '-' }}</td>
                <td>{{ candidate.DescripcionExperiencia || '-' }}</td>
                <td class="text-right">{{ formatCurrency(candidate.SalarioActual) }}</td>
                <td class="text-right">{{ formatCurrency(candidate.PretensionSalarial) }}</td>
                <td>{{ candidate.ConformidadCondiciones || '-' }}</td>
                <td class="actions-cell">
                  <v-btn
                    small
                    color="success"
                    @click="acceptCandidate(candidate)"
                    :loading="approving === candidate.CprID"
                    class="mr-2"
                  >
                    <v-icon small class="mr-1">mdi-check</v-icon>
                    Aceptar
                  </v-btn>
                  <v-btn
                    small
                    color="error"
                    @click="rejectCandidate(candidate)"
                    :loading="rejecting === candidate.CprID"
                  >
                    <v-icon small class="mr-1">mdi-close</v-icon>
                    Rechazar
                  </v-btn>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- Summary -->
        <v-row class="mt-6">
          <v-col cols="12">
            <v-card outlined>
              <v-card-text>
                <p class="mb-0">
                  <v-icon small color="primary" class="mr-2">mdi-information-outline</v-icon>
                  Total de candidatos en entrevista: <strong>{{ candidates.length }}</strong>
                </p>
              </v-card-text>
            </v-card>
          </v-col>
        </v-row>
      </template>

      <!-- Empty state -->
      <template v-if="!loading && candidates.length === 0">
        <v-alert type="info" dense outlined>
          No hay candidatos en etapa de entrevista con jefe de área
        </v-alert>
      </template>
    </v-container>

    <!-- Rejection Dialog -->
    <v-dialog v-model="rejectDialog" max-width="500">
      <v-card>
        <v-card-title class="bg-red-100">Rechazar Candidato</v-card-title>
        <v-card-text class="pt-4">
          <p v-if="rejectingCandidate" class="mb-4">
            ¿Rechazar a <strong>{{ rejectingCandidate.CandidateName }}</strong>?
          </p>
          <v-textarea
            v-model="rejectObservation"
            label="Observación *"
            outlined
            rows="4"
            placeholder="Ingresa el motivo del rechazo..."
            :rules="[(v) => !!v || 'Campo obligatorio']"
          />
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn text @click="rejectDialog = false">Cancelar</v-btn>
          <v-btn 
            color="error" 
            :loading="rejecting"
            @click="confirmReject"
          >
            Rechazar
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-card>
</template>

<script>
import HmnCandidateProcessService from "@/services/HumanResource/RecruitmentProcess/HmnCandidateProcessService";

export default {
  name: "HmnBossInterviewApproval",
  props: {
    rprID: {
      type: Number,
      required: true,
    },
  },
  data() {
    return {
      loading: true,
      approving: null,
      rejecting: null,
      candidates: [],
      rejectDialog: false,
      rejectingCandidate: null,
      rejectObservation: "",
    };
  },
  methods: {
    loadCandidates() {
      this.loading = true;
      HmnCandidateProcessService.bossApprovalList(
        this.$fun.getUserInfo().CtrContract?.PstID || 0,
        this.$fun.isAdmin(),
        this.$fun.getUserID()
      )
        .then((response) => {
          this.candidates = response.data || [];
        })
        .catch((error) => {
          this.$fun.alert(
            error?.response?.data?.Message || "Error al cargar candidatos",
            "error"
          );
          this.candidates = [];
        })
        .finally(() => {
          this.loading = false;
        });
    },
    acceptCandidate(candidate) {
      this.$fun
        .alert(
          `¿Aceptar a ${candidate.CandidateName} para siguiente etapa?`,
          "question"
        )
        .then((result) => {
          if (!result?.isConfirmed) return;

          this.approving = candidate.CprID;
          HmnCandidateProcessService.advanceStage(
            candidate.CprID,
            6, // NextStageID (PsychoEval)
            null,
            this.$fun.getUserID()
          )
            .then(() => {
              this.$fun.alert("Candidato aceptado", "success");
              this.loadCandidates();
            })
            .catch((error) => {
              this.$fun.alert(
                error?.response?.data?.Message || "Error al aceptar",
                "error"
              );
            })
            .finally(() => {
              this.approving = null;
            });
        });
    },
    rejectCandidate(candidate) {
      this.rejectingCandidate = candidate;
      this.rejectObservation = "";
      this.rejectDialog = true;
    },
    confirmReject() {
      if (!this.rejectObservation || this.rejectObservation.trim() === "") {
        this.$fun.alert("Debes ingresar una observación", "warning");
        return;
      }

      this.rejecting = this.rejectingCandidate.CprID;
      HmnCandidateProcessService.updateStatus(
        this.rejectingCandidate.CprID,
        2, // CprStatus = Rechazado
        this.rejectObservation,
        this.$fun.getUserID()
      )
        .then(() => {
          this.$fun.alert("Candidato rechazado", "success");
          this.rejectDialog = false;
          this.rejectObservation = "";
          this.rejectingCandidate = null;
          this.loadCandidates();
        })
        .catch((error) => {
          this.$fun.alert(
            error?.response?.data?.Message || "Error al rechazar",
            "error"
          );
        })
        .finally(() => {
          this.rejecting = null;
        });
    },
    formatCurrency(value) {
      if (!value) return "-";
      return new Intl.NumberFormat("es-SV", {
        style: "currency",
        currency: "PEN",
      }).format(value);
    },
  },
  created() {
    this.loadCandidates();
  },
};
</script>

<style scoped>
.boss-approval-card {
  border-radius: 12px;
  overflow: hidden;
}

.approval-header {
  background: linear-gradient(135deg, #1976d2 0%, #1565c0 100%);
  color: white;
  padding: 20px 24px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
}

.header-content {
  display: flex;
  align-items: center;
  flex: 1;
}

.header-title {
  margin: 0;
  font-size: 1.4rem;
  font-weight: 600;
}

.header-subtitle {
  margin: 4px 0 0 0;
  opacity: 0.9;
  font-size: 0.9rem;
}

.close-btn {
  background: rgba(255, 255, 255, 0.1) !important;
}

.close-btn:hover {
  background: rgba(255, 255, 255, 0.2) !important;
}

.table-wrapper {
  overflow-x: auto;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  margin-bottom: 24px;
}

.candidates-table {
  width: 100%;
  border-collapse: collapse;
  background: white;
}

.candidates-table thead {
  background: #f5f5f5;
  border-bottom: 2px solid #e0e0e0;
}

.candidates-table th {
  padding: 12px 8px;
  text-align: left;
  font-weight: 600;
  font-size: 0.85rem;
  color: #333;
  white-space: nowrap;
  border-right: 1px solid #e0e0e0;
}

.candidates-table th:last-child {
  border-right: none;
}

.candidates-table tbody tr {
  border-bottom: 1px solid #f0f0f0;
  transition: background-color 0.2s ease;
}

.candidates-table tbody tr:hover {
  background-color: #fafafa;
}

.candidates-table td {
  padding: 12px 8px;
  font-size: 0.9rem;
  border-right: 1px solid #f0f0f0;
}

.candidates-table td:last-child {
  border-right: none;
}

.row-num {
  text-align: center;
  font-weight: 600;
  color: #666;
  width: 50px;
}

.text-bold {
  font-weight: 500;
  color: #333;
}

.text-center {
  text-align: center;
}

.text-right {
  text-align: right;
}

.actions-cell {
  white-space: nowrap;
  padding: 8px !important;
}

.actions-cell .v-btn {
  margin: 0 2px;
}
</style>
