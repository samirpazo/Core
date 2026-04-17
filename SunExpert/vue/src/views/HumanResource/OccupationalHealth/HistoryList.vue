<template>
  <div>
    <v-card>
      <v-card-title>
        Historias de {{ WorkerName }}
        <v-spacer></v-spacer>
        <v-btn color="primary" small @click="addHistory">
          <v-icon left>mdi-plus</v-icon> Agregar
        </v-btn>
      </v-card-title>
      <v-data-table
        :headers="headers"
        :items="items"
        :loading="loading"
        @dblclick:row="handleRowDblClick"
        class="elevation-1"
        style="text-transform: uppercase"
      >
        <template v-slot:item.actions="{ item }">
          <v-btn
            icon
            small
            @click="editHistory(item)"
            :title="'Editar historia'"
            v-if="canEdit(item)"
          >
            <v-icon color="orange" x-small>mdi-pencil</v-icon>
          </v-btn>
          <v-btn icon small @click="viewPdf(item)" :title="'Ver ficha clínica'">
            <v-icon color="cyan">mdi-file-eye</v-icon>
          </v-btn>
          <v-btn
            icon
            small
            @click="printHistory(item)"
            :title="'Imprimir historia clínica'"
          >
            <v-icon color="purple">mdi-printer</v-icon>
          </v-btn>
          <v-btn
            icon
            small
            @click="viewAptitudePdf(item)"
            :title="'Ver PDF de Aptitud'"
            v-if="isDoctor"
          >
            <v-icon color="green">mdi-file-certificate</v-icon>
          </v-btn>
          <v-btn
            icon
            small
            @click="openHistoryChanges(item)"
            :title="'Ver historial de cambios'"
          >
            <v-icon color="blue darken-4" x-small>mdi-history</v-icon>
          </v-btn>
          <!-- Diálogo de PDF de Aptitud -->
          <v-dialog v-model="aptitudePdfDialog" max-width="500px">
            <v-card style="overflow: hidden !important; position: relative">
              <v-btn
                icon
                small
                style="position: absolute; top: 8px; right: 8px; z-index: 10"
                @click="aptitudePdfDialog = false"
              >
                <v-icon>mdi-close</v-icon>
              </v-btn>
              <aptitude-card-pdf
                v-if="selectedHistoryForAptitudePdf"
                :item="selectedHistoryForAptitudePdf"
              />
            </v-card>
          </v-dialog>
          <v-btn
            v-show="item.StatusInd == 0"
            icon
            small
            elevation="0"
            @click="validateHistory(item)"
            :title="'Validar historia médica'"
          >
            <v-icon color="green darken-4" x-small
              >mdi mdi-check-decagram</v-icon
            >
          </v-btn>
          <v-btn
            v-show="item.StatusInd == 1"
            icon
            small
            elevation="0"
            @click="validateHistory(item)"
            :title="'Re-Validar historia médica'"
          >
            <v-icon color="green darken-4" x-small
              >mdi mdi-checkbox-multiple-marked-circle</v-icon
            >
          </v-btn>
        </template>
        <template v-slot:item.MevDate="{ item }">
          <v-chip x-small>
            {{ $fun.formatDateView(item.MevDate) }}
          </v-chip>
        </template>
        <template v-slot:item.MevStatus="{ item }">
          <v-chip :dark="true" x-small :color="item.MevStatusColor">
            {{ item.MevStatusName }}
          </v-chip>
        </template>
        <template v-slot:item.TypeDiagnosisDescription="{ item }">
          <ol v-if="item.TypeDiagnosisDescription" style="padding-left: 18px">
            <li
              v-for="(diag, idx) in item.TypeDiagnosisDescription.split(
                '||'
              ).filter((d) => d.trim())"
              :key="idx"
            >
              {{ diag.trim() }}
            </li>
          </ol>
          <span v-else>--</span>
        </template>
      </v-data-table>
    </v-card>

    <!-- Diálogo de edición/creación -->
    <v-dialog
      v-model="dialog"
      persistent
      fullscreen
      transition="dialog-bottom-transition"
      :retain-focus="false"
    >
      <v-card style="overflow: hidden !important">
        <history-edit-new
          v-if="dialog"
          :key="historyKey"
          @close="closeDialog"
          :pHistory="historyToEdit"
          :person="personData"
          :last-history="lastHistoryForTemplate"
        />
      </v-card>
    </v-dialog>

    <!-- Modal de indicaciones para validar historia -->
    <v-dialog v-model="indicationsDialog" max-width="500px" persistent>
      <v-card>
        <v-card-title>Indicaciones para la historia</v-card-title>
        <v-card-text>
          <v-textarea
            v-model="indicationsText"
            label="Indicaciones"
            rows="4"
            auto-grow
            outlined
          />
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn color="error" @click="cancelIndications">Cancelar</v-btn>
          <v-btn color="success" @click="saveIndications">Guardar</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Diálogo de PDF -->
    <v-dialog
      v-model="pdfDialog"
      fullscreen
      transition="dialog-bottom-transition"
    >
      <v-card style="overflow: hidden !important">
        <pdf-clinical-history
          v-if="selectedHistoryForPdf"
          ref="pdfComponent"
          :history="selectedHistoryForPdf"
          @close="pdfDialog = false"
        />
      </v-card>
    </v-dialog>

    <!-- Diálogo de historial de cambios -->
    <v-dialog v-model="historyChangesDialog" max-width="900px">
      <v-card>
        <v-toolbar dense flat>
          <v-toolbar-title>
            Historial de cambios
            <span v-if="selectedHistoryForChanges">
              - Ficha {{ selectedHistoryForChanges.MevDocumentNumber }}
            </span>
          </v-toolbar-title>
          <v-spacer></v-spacer>
          <v-btn icon @click="historyChangesDialog = false">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </v-toolbar>
        <v-card-text>
          <history-changes-view
            v-if="selectedHistoryForChanges"
            :key="selectedHistoryForChanges.MevID"
            :mev-id="selectedHistoryForChanges.MevID"
            :current="selectedHistoryForChanges"
            @close="historyChangesDialog = false"
          />
        </v-card-text>
      </v-card>
    </v-dialog>
  </div>
</template>

<script>
import HistoryRecordService from "../../../services/HumanResource/HistoryRecordService";
import HistoryEditNew from "./HistoryEditNew.vue";
import HistoryChangesView from "./HistoryChangesView.vue";
import PdfClinicalHistory from "./PdfClinicalHistory.vue";
import AptitudeCardPdf from "@/components/HumanResource/OccupationalHealth/AptitudeCardPdf.vue";
import medicalQueueSignalrMixin from "@/mixins/medicalQueueSignalrMixin";

export default {
  props: {
    WorkerName: String,
    PrsDocumentNumber: String,
    person: Object,
  },
  components: {
    HistoryEditNew,
    HistoryChangesView,
    PdfClinicalHistory,
    AptitudeCardPdf,
  },
  mixins: [
    medicalQueueSignalrMixin({
      onMessage() {
        this.loadItems();
      },
      groupName: "updateMedicalQueue",
    }),
  ],
  data() {
    return {
      dialog: false,
      historyToEdit: null,
      personData: null,
      historyKey: 0, // Para forzar re-render del componente hijo
      loading: false,
      items: [],
      historyChangesDialog: false,
      selectedHistoryForChanges: null,
      pdfDialog: false,
      selectedHistoryForPdf: null,
      selectedHistoryToValidate: null,
      indicationsDialog: false,
      indicationsText: "",
      aptitudePdfDialog: false,
      selectedHistoryForAptitudePdf: null,
      headers: [
        { text: "ID", value: "MevID" },
        { text: "Fecha", value: "MevDate" },
        { text: "Estado", value: "MevStatus" },
        { text: "Diagnóstico", value: "TypeDiagnosisDescription" },
        { text: "Acciones", value: "actions", sortable: false },
      ],
    };
  },
  computed: {
    // Última historia (más reciente) para usarla como plantilla al crear una nueva
    lastHistoryForTemplate() {
      if (!this.items || this.items.length === 0) return null;
      const sorted = [...this.items].sort((a, b) => {
        return b.MevID - a.MevID;
      });
      return sorted[0];
    },
    isDoctor() {
      try {
        return (
          this.$fun.hasSpecialPermission &&
          this.$fun.hasSpecialPermission("DOCTOR")
        );
      } catch (e) {
        return false;
      }
    },
    isNurse() {
      try {
        return (
          this.$fun.hasSpecialPermission &&
          this.$fun.hasSpecialPermission("ENFERMERA")
        );
      } catch (e) {
        return false;
      }
    },
  },
  mounted() {
    this.loadItems();
  },
  watch: {
    PrsDocumentNumber(newVal, oldVal) {
      if (newVal !== oldVal) {
        this.loadItems();
      }
    },
  },
  methods: {
    viewAptitudePdf(item) {
      this.selectedHistoryForAptitudePdf = item;
      this.aptitudePdfDialog = true;
    },
    async loadItems() {
      if (!this.PrsDocumentNumber) return;
      this.loading = true;
      try {
        const response = await HistoryRecordService.listByWorker(
          this.PrsDocumentNumber
        );
        this.items = response.data;
      } catch (error) {
        console.error("Error loading histories", error);
        this.$fun &&
          this.$fun.alert &&
          this.$fun.alert("Error al cargar historias", "error");
      } finally {
        this.loading = false;
      }
    },

    canEdit(item) {
      if (item.StatusInd == 1) {
        return this.isDoctor;
      }
      if (item.StatusInd == 0) {
        return this.isDoctor || this.isNurse;
      }
      return false;
    },

    addHistory() {
      this.historyToEdit = null;
      this.personData = this.person ? { ...this.person } : null;
      this.historyKey++; // Forzar re-render
      this.dialog = true;
    },

    viewPdf(item) {
      this.selectedHistoryForPdf = item;
      this.pdfDialog = true;
    },

    printHistory(item) {
      this.selectedHistoryForPdf = item;
      this.pdfDialog = true;
      // Esperar a que el diálogo se abra y el componente se monte
      this.$nextTick(() => {
        setTimeout(() => {
          if (this.$refs.pdfComponent) {
            this.$refs.pdfComponent.printDirectly();
          }
        }, 800);
      });
    },

    handleRowDblClick(event, { item }) {
      this.editHistory(item);
    },

    editHistory(row) {
      // Validar permisos
      if (!this.canEdit(row)) {
        let message = "No tiene permisos para editar esta historia.";
        if (row.StatusInd == 1) {
          message = "Solo el doctor puede editar una historia validada.";
        }
        this.$fun && this.$fun.alert && this.$fun.alert(message, "warning");
        return;
      }
      //validar que la fecha de la historia no sea mayor por ejemplo a 30 dias, para evitar editar historias muy antiguas
      const historyDate = new Date(row.MevDate);
      const today = new Date();
      const diffTime = Math.abs(today - historyDate);
      const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
      if (diffDays > 30) {
        this.$fun &&
          this.$fun.alert &&
          this.$fun.alert(
            "No se pueden editar historias con fecha mayor a 30 días.",
            "warning"
          );
        return;
      }

      

      // Clonar profundamente el objeto para evitar mutaciones
      this.historyToEdit = JSON.parse(JSON.stringify(row));
      this.personData = this.person ? { ...this.person } : null;
      this.historyKey++; // Forzar re-render del componente hijo
      this.dialog = true;
    },

    openHistoryChanges(row) {
      this.selectedHistoryForChanges = row;
      this.historyChangesDialog = true;
    },

    closeDialog() {
      this.dialog = false;
      this.historyToEdit = null;
      this.personData = null;
      // Recargar la lista después de cerrar
      this.loadItems();
    },

    validateHistory(item) {
      if (!this.isDoctor) {
        this.$fun &&
          this.$fun.alert &&
          this.$fun.alert(
            "Solo el doctor puede validar una historia.",
            "warning"
          );
        return;
      }
      this.selectedHistoryToValidate = item;
      this.indicationsDialog = true;
      this.indicationsText = item.MevIndications || "";
    },

    async saveIndications() {
      if (!this.selectedHistoryToValidate) return;

      try {
        const confirmation = await this.$fun.alert(
          "¿Desea validar con las siguientes indicaciones?",
          "question"
        );

        if (!confirmation.value) return;

        const obj = {
          MevID: this.selectedHistoryToValidate.MevID,
          MevIndications: this.indicationsText,
          DocValidateID: this.$fun.getUserID(),
        };

        await HistoryRecordService.validateHistory(obj, this.$fun.getUserID());

        this.indicationsDialog = false;
        this.selectedHistoryToValidate = null;
        this.indicationsText = "";

        await this.loadItems();

        this.$fun.alert(
          "Indicaciones guardadas y historia validada correctamente",
          "success"
        );
      } catch (error) {
        console.error("Error al validar historia:", error);
        this.$fun.alert("Error al guardar indicaciones", "error");
      }
    },

    cancelIndications() {
      this.indicationsDialog = false;
      this.selectedHistoryToValidate = null;
      this.indicationsText = "";
    },
  },
};
</script>