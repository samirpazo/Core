<template>
  <div class="boss-approval-scrud">
    <!-- Header Hero -->
    <div class="approval-hero">
      <div class="hero-content">
        <v-icon size="40" color="white" class="mr-4">mdi-clipboard-check-multiple</v-icon>
        <div>
          <h1 class="hero-title">Aprobación de Candidatos</h1>
          <p class="hero-subtitle">Gestiona candidatos en entrevista con jefe de área</p>
        </div>
      </div>
      <v-chip color="white" text-color="primary" large>
        <v-icon left small>mdi-account</v-icon>
        {{ totalCandidates }} candidatos
      </v-chip>
    </div>

    <!-- Main Container -->
    <v-container fluid class="pa-6">
      <!-- Toolbar -->
      <v-card class="mb-6" outlined>
        <v-card-text class="toolbar-section">
          <v-row align="center" class="gutter-0">
            <!-- <v-col cols="12" md="6">
              <s-text
                v-model="searchText"
                placeholder="Buscar por DNI, nombre, cargo..."
                prepend-icon="mdi-magnify"
                clearable
                class="search-input"
              />
            </v-col> -->
            <v-col cols="12" md="6" class="text-right">
              <v-btn
                color="primary"
                outlined
                small
                class="mr-3"
                :loading="loadingCandidates"
                @click="loadCandidates"
              >
                <v-icon left small>mdi-refresh</v-icon>
                Recargar
              </v-btn>
              <v-btn
                color="success"
                small
                :loading="exporting"
                @click="exportToExcel"
              >
                <v-icon left small>mdi-file-excel</v-icon>
                Exportar Excel
              </v-btn>
            </v-col>
          </v-row>
        </v-card-text>
      </v-card>

      <!-- Loading State -->
      <div v-if="loadingCandidates" class="text-center py-12">
        <v-progress-circular indeterminate color="primary" size="60" />
        <p class="mt-4 grey--text text-body2">Cargando candidatos en aprobación...</p>
      </div>

      <!-- Data Table -->
      <v-card v-if="!loadingCandidates" outlined>
        <v-data-table
          :headers="headers"
          :items="candidates"
          class="elevation-0"
          dense
          @pagination="onPaginationChanged"
        >

          <template v-slot:[`item.cv`]="{ item }">
            <v-btn
              x-small
              text
              color="primary"
              :disabled="!item.FileKeyCV"
              @click="openCVPreview(item)"
            >
              <v-icon small>mdi-file-eye-outline</v-icon>
            </v-btn>
          </template>


          <!-- Actions Column -->
          <template v-slot:[`item.actions`]="{ item }">
            <div v-show="item.PstResponsibleID === $fun.getUserInfo().CtrContract?.PstID" class="action-buttons">
              <v-tooltip bottom>
                <template v-slot:activator="{ on, attrs }">
                  <v-btn
                    x-small
                    color="success"
                    text
                    :loading="approvingCprID === item.CprID"
                    v-bind="attrs"
                    v-on="on"
                    @click="acceptCandidate(item)"
                  >
                    <v-icon small>mdi-check-circle</v-icon>
                  </v-btn>
                </template>
                <span>Aceptar y avanzar a siguiente etapa</span>
              </v-tooltip>

              <v-tooltip bottom>
                <template v-slot:activator="{ on, attrs }">
                  <v-btn
                    x-small
                    color="error"
                    text
                    :loading="rejectingCprID === item.CprID"
                    v-bind="attrs"
                    v-on="on"
                    @click="openRejectDialog(item)"
                  >
                    <v-icon small>mdi-close-circle</v-icon>
                  </v-btn>
                </template>
                <span>Rechazar candidato</span>
              </v-tooltip>
            </div>
          </template>

          <!-- Empty State -->
          <template v-slot:no-data>
            <div class="pa-6 text-center">
              <v-icon size="48" color="grey" class="mb-3">mdi-inbox-multiple</v-icon>
              <p class="grey--text text-body2">No hay candidatos en aprobación</p>
            </div>
          </template>
        </v-data-table>
      </v-card>
    </v-container>

    <!-- Rejection Dialog -->
    <v-dialog v-model="rejectDialog" max-width="500" persistent>
      <v-card>
        <v-card-title class="bg-red-100">
          <v-icon color="error" large left>mdi-close-circle</v-icon>
          Rechazar Candidato
        </v-card-title>

        <v-card-text class="pt-5">
          <p v-if="selectedCandidate" class="mb-4">
            ¿Rechazar a <strong>{{ selectedCandidate.CandidateName }}</strong>?
          </p>
          <v-textarea
            v-model="rejectObservation"
            label="Observación *"
            outlined
            rows="4"
            counter="500"
            maxlength="500"
            placeholder="Ingresa el motivo del rechazo..."
            :rules="[(v) => !!v || 'Campo obligatorio']"
          />
        </v-card-text>

        <v-card-actions>
          <v-spacer />
          <v-btn text @click="rejectDialog = false">Cancelar</v-btn>
          <v-btn
            color="error"
            :loading="rejectingCprID === selectedCandidate?.CprID"
            :disabled="!rejectObservation.trim()"
            @click="confirmReject"
          >
            Rechazar
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Preview CV -->
    <v-dialog v-model="previewDialog" max-width="900px">
      <v-card>
        <v-card-title>
          Vista previa CV
          <v-spacer />
          <v-btn icon @click="closePreview">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </v-card-title>
        <v-card-text style="min-height: 450px">
          <iframe
            v-if="previewType === 'pdf' && previewUrl"
            :src="previewUrl"
            width="100%"
            height="500"
            style="border: 0"
          />
          <img
            v-else-if="previewType === 'image' && previewUrl"
            :src="previewUrl"
            alt="preview"
            style="max-width: 100%; max-height: 500px"
          />
          <div v-else class="text-center py-10">
            No se puede previsualizar este archivo.
          </div>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn text @click="downloadCurrentCV">Descargar</v-btn>
          <v-btn color="primary" text @click="closePreview">Cerrar</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Confirmation Snackbar -->
    <v-snackbar v-model="snackbar" :color="snackbarColor" top right>
      <v-icon left small>{{ snackbarIcon }}</v-icon>
      {{ snackbarMessage }}
    </v-snackbar>
  </div>
</template>

<script>
import HmnCandidateProcessService from "@/services/HumanResource/RecruitmentProcess/HmnCandidateProcessService";
import GenUploadFiles from "@/services/General/GenUploadFiles";
import { exportVuetifyToExcel } from "@/utils/excelExport";

export default {
  name: "HmnBossApprovalSCRUD",
  data() {
    return {
      // Main Data
      candidates: [],
      searchText: "",
      loadingCandidates: false,
      exporting: false,

      // Pagination
      currentPage: 1,
      itemsPerPage: 10,
      totalCandidates: 0,

      // States
      approvingCprID: null,
      rejectingCprID: null,
      rejectDialog: false,
      selectedCandidate: null,
      rejectObservation: "",

      // CV Preview
      previewDialog: false,
      previewUrl: null,
      previewType: null,
      currentPreviewFile: null,

      // Feedback
      snackbar: false,
      snackbarMessage: "",
      snackbarColor: "success",
      snackbarIcon: "mdi-check-circle",

      // Headers for data table
      headers: this.$fun.isAdmin()
      ?[
        // { text: "N°", value: "RowNum", width: "50px", sortable: false },
        { text: "DNI", value: "PrsDocumentNumber", width: "100px" },
        { text: "Candidato", value: "CandidateName", width: "200px" },
        { text: "Puesto", value: "AppliedPosition", width: "180px" },
        { text: "Área", value: "AreaName", width: "140px" },
        { text: "Responsable Área", value: "ResponsiblePosition", width: "180px" },
        { text: "Edad", value: "Age", width: "80px" },
        { text: "Residencia Actual", value: "CurrentResidence" },
        { text: "Cambio Residencia", value: "ChangeResidence" },
        { text: "Disponibilidad", value: "Availability" },
        { text: "Trabaja Actualmente", value: "Working" },
        { text: "Empresas Resaltantes", value: "ProminentCompanies" },
        { text: "Experiencia", value: "Experience" },
        { text: "Contacto Referencias", value: "ReferenceContact" },
        { text: "Perfil Profesional", value: "ProfessionalProfile" },
        { text: "Criterios Indispensables", value: "EssentialCriterion" },
        { text: "Descripción Experiencia", value: "ExperienceDescription" },
        { text: "Salario Actual", value: "CurrentSalary", align: "right" },
        { text: "Pretensión Salarial", value: "SalaryExpectation", align: "right" },
        { text: "CV", value: "cv", width: "90px", sortable: false, align: "center" },
        //{ text: "Conformidad Condiciones", value: "ConformidadCondiciones" },
        { text: "Acciones", value: "actions", width: "120px", sortable: false, align: "center" },
      ] :
      [
        // { text: "N°", value: "RowNum", width: "50px", sortable: false },
        { text: "DNI", value: "PrsDocumentNumber", width: "100px" },
        { text: "Candidato", value: "CandidateName", width: "200px" },
        { text: "Puesto", value: "AppliedPosition", width: "180px" },
        { text: "Área", value: "AreaName", width: "140px" },
        { text: "Responsable Área", value: "ResponsiblePosition", width: "180px" },
        { text: "Edad", value: "Age", width: "80px" },
        { text: "Residencia Actual", value: "CurrentResidence" },
        { text: "Cambio Residencia", value: "ChangeResidence" },
        { text: "Disponibilidad", value: "Availability" },
        { text: "Trabaja Actualmente", value: "Working" },
        { text: "Empresas Resaltantes", value: "ProminentCompanies" },
        { text: "Experiencia", value: "Experience" },
        { text: "Contacto Referencias", value: "ReferenceContact" },
        { text: "Perfil Profesional", value: "ProfessionalProfile" },
        { text: "Criterios Indispensables", value: "EssentialCriterion" },
        { text: "Descripción Experiencia", value: "ExperienceDescription" },
        { text: "CV", value: "cv", width: "90px", sortable: false, align: "center" },
        //{ text: "Conformidad Condiciones", value: "ConformidadCondiciones" },
        { text: "Acciones", value: "actions", width: "120px", sortable: false, align: "center" },
      ],
    };
  },

  computed: {
    filteredCandidates() {
      if (!this.searchText.trim()) {
        return this.candidates;
      }

      const searchLower = this.searchText.toLowerCase();
      return this.candidates.filter(
        (c) =>
          c.PrsDocumentNumber?.toLowerCase().includes(searchLower) ||
          c.CandidateName?.toLowerCase().includes(searchLower)
      );
    },
  },

  mounted() {
    this.loadCandidates();
  },

  methods: {
    async loadCandidates() {
      this.loadingCandidates = true;
      try {
        const PstResponsibleID = this.$fun.getUserInfo().CtrContract?.PstID || 0;
        const IsAdmin = this.$fun.isAdmin();
        const requestID = this.$fun.getUserID();

        if (!IsAdmin && !PstResponsibleID) {
          this.candidates = [];
          this.totalCandidates = 0;
          this.showSnackbar("No se encontró PstID del contrato", "warning", "mdi-alert");
          return;
        }

        const response = await HmnCandidateProcessService.bossApprovalList(
          PstResponsibleID,
          IsAdmin,
          requestID
        );
        console.log("Candidates loaded:", response.data);
        
        if (response.data && Array.isArray(response.data)) {
          this.candidates = response.data;
          this.totalCandidates = response.data.length;
        }
      } catch (error) {
        console.error("Error loading candidates:", error);
        this.showSnackbar("Error al cargar candidatos", "error", "mdi-alert-circle");
      } finally {
        this.loadingCandidates = false;
        console.log("Loading candidates finished",this.candidates);
        
      }
    },

    async acceptCandidate(candidate) {
      const confirm = await this.$fun.alert(
        `¿Aceptar a ${candidate.CandidateName}? <br> El candidato avanzará a la siguiente etapa`,
        "question"
      );

      console.log("Accepting candidate:", candidate,confirm.isConfirmed);
      if (!confirm.isConfirmed) return;
      
      this.approvingCprID = candidate.CprID;
      try {
        const response = await HmnCandidateProcessService.advanceStage(
          candidate.CprID,
          6, // Next stage
          "Aprobado por jefe de área",
          this.$fun.getUserID()
        );

        if (response) {
          // Remove from list
          this.candidates = this.candidates.filter((c) => c.CprID !== candidate.CprID);
          this.totalCandidates--;

          this.showSnackbar(
            `${candidate.CandidateName} aprobado correctamente`,
            "success",
            "mdi-check-circle"
          );
        }
      } catch (error) {
        console.error("Error approving candidate:", error);
        this.showSnackbar("Error al aprobar candidato", "error", "mdi-alert-circle");
      } finally {
        this.approvingCprID = null;
      }
    },

    openRejectDialog(candidate) {
      const response = this.$fun.alert(
        `¿Rechazar a ${candidate.CandidateName}? <br> El candidato no avanzará en el proceso`,
        "question",
      );
      if (response.isConfirmed) {
        this.selectedCandidate = candidate;      
        this.rejectObservation = "";
        this.rejectDialog = true;
      }
    },

    async confirmReject() {
      if (!this.rejectObservation.trim()) {
        this.$fun.alert("Debes ingresar una observación", "warning");
        return;
      }

      this.rejectingCprID = this.selectedCandidate.CprID;
      try {
        const response = await HmnCandidateProcessService.updateStatus(
          this.selectedCandidate.CprID,
          0, // Rejected status
          this.rejectObservation,
          this.$fun.getUserID()
        );

        if (response) {
          // Remove from list
          this.candidates = this.candidates.filter(
            (c) => c.CprID !== this.selectedCandidate.CprID
          );
          this.totalCandidates--;

          this.rejectDialog = false;
          this.showSnackbar(
            `${this.selectedCandidate.CandidateName} rechazado`,
            "warning",
            "mdi-close-circle"
          );
        }
      } catch (error) {
        console.error("Error rejecting candidate:", error);
        this.showSnackbar("Error al rechazar candidato", "error", "mdi-alert-circle");
      } finally {
        this.rejectingCprID = null;
      }
    },

    async exportToExcel() {
      this.exporting = true;
      try {
        await exportVuetifyToExcel(this.headers, this.candidates, {
          title: "Aprobación de Candidatos",
          subtitle: `Candidatos en entrevista con jefe de área - Generado: ${new Date().toLocaleDateString(
            "es-ES"
          )}`,
          filename: `candidatos-aprobacion-${Date.now()}`,
          color: "2E7D32",
          minWidth: 12,
          maxWidth: 50,
        });

        this.showSnackbar(
          "Candidatos exportados a Excel",
          "success",
          "mdi-file-excel"
        );
      } catch (error) {
        console.error("Error exporting to Excel:", error);
        this.showSnackbar(
          "Error al exportar a Excel",
          "error",
          "mdi-alert-circle"
        );
      } finally {
        this.exporting = false;
      }
    },

    onPaginationChanged(pagination) {
      this.currentPage = pagination.page;
      this.itemsPerPage = pagination.itemsPerPage;
    },

    detectPreviewType(contentType, fallbackName) {
      const ct = (contentType || "").toLowerCase();
      if (ct.startsWith("image/")) return "image";
      if (ct.indexOf("pdf") !== -1) return "pdf";
      if (fallbackName) {
        const lower = fallbackName.toLowerCase();
        if (lower.endsWith(".pdf")) return "pdf";
        if (lower.match(/\.(jpg|jpeg|png|gif|webp|bmp)$/)) return "image";
      }
      return "other";
    },

    async openCVPreview(item) {
      if (!item || !item.FileKeyCV) return;
      try {
        this.currentPreviewFile = item.FileKeyCV;
        const file = await GenUploadFiles.getFileForPreview("routeCVRecruitment_RRHH", item.FileKeyCV);
        if (!file || !file.url) {
          this.showSnackbar("No se pudo cargar el CV", "error", "mdi-alert-circle");
          return;
        }
        this.previewUrl = file.url;
        this.previewType = this.detectPreviewType(file.contentType, item.FileKeyCV);
        this.previewDialog = true;
      } catch (error) {
        this.showSnackbar("No se pudo previsualizar el CV", "error", "mdi-alert-circle");
      }
    },

    downloadCurrentCV() {
      if (!this.currentPreviewFile) return;
      GenUploadFiles.getFile("routeCVRecruitment_RRHH", this.currentPreviewFile);
    },

    closePreview() {
      if (this.previewUrl) {
        URL.revokeObjectURL(this.previewUrl);
      }
      this.previewDialog = false;
      this.previewUrl = null;
      this.previewType = null;
      this.currentPreviewFile = null;
    },

    formatCurrency(value) {
      if (!value) return "S/ 0.00";
      return new Intl.NumberFormat("es-PE", {
        style: "currency",
        currency: "PEN",
      }).format(value);
    },

    getAgeColor(age) {
      if (age < 25) return "blue";
      if (age < 35) return "green";
      if (age < 50) return "orange";
      return "red";
    },

    showSnackbar(message, color = "success", icon = "mdi-check-circle") {
      this.snackbarMessage = message;
      this.snackbarColor = color;
      this.snackbarIcon = icon;
      this.snackbar = true;
    },
  },
};
</script>

<style scoped lang="scss">
.boss-approval-scrud {
  background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
  min-height: 100vh;
  padding-bottom: 40px;

  .approval-hero {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    color: white;
    padding: 40px 0;
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;

    .hero-content {
      display: flex;
      align-items: center;
      max-width: 600px;

      .hero-title {
        font-size: 32px;
        font-weight: 600;
        margin: 0;
      }

      .hero-subtitle {
        font-size: 14px;
        opacity: 0.9;
        margin: 5px 0 0 0;
      }
    }
  }

  .toolbar-section {
    display: flex;
    align-items: center;
    gap: 10px;

    .search-input {
      width: 100%;
    }
  }

  .candidate-name {
    display: flex;
    align-items: center;
  }

  .salary-cell {
    font-weight: 600;
    color: #1976d2;
  }

  .action-buttons {
    display: flex;
    gap: 5px;
    justify-content: center;
  }
}

/* Responsive Adjustments */
@media (max-width: 768px) {
  .approval-hero {
    flex-direction: column;
    text-align: center;
    gap: 20px;

    .hero-content {
      justify-content: center;
    }
  }
}
</style>
