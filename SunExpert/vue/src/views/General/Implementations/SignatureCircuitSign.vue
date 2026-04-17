<template>
  <v-card elevation="2" class="mx-auto">
    <v-card-title class="text-h5 font-weight-light">
      <v-icon left color="primary">mdi-file-sign</v-icon>
      Firmar Circuitos de Documentos
    </v-card-title>
    <v-divider></v-divider>
    <v-card-text class="pt-4">
      <v-row>
        <!-- Columna izquierda: circuitos y documentos -->
        <v-col cols="12" md="4">
          <div class="text-subtitle-2 mb-2">Circuitos pendientes</div>
          <v-list dense two-line class="elevation-1 mb-4" style="max-height: 260px; overflow-y: auto;">
            <v-list-item
              v-for="c in circuits"
              :key="c.SciID"
              @click="selectCircuit(c)"
              :class="{ 'grey lighten-3': selectedCircuit && c.SciID === selectedCircuit.SciID }"
            >
              <v-list-item-content>
                <v-list-item-title>{{ c.SciName }}</v-list-item-title>
                <v-list-item-subtitle>
                  Código: {{ c.SciCode }} · Paso: {{ c.SciCurrentStep }} · Estado: {{ statusLabel(c.SciStatus) }}
                </v-list-item-subtitle>
              </v-list-item-content>
            </v-list-item>
            <v-list-item v-if="!loadingCircuits && circuits.length === 0">
              <v-list-item-content>
                <v-list-item-title class="text-caption grey--text">
                  No hay circuitos pendientes.
                </v-list-item-title>
              </v-list-item-content>
            </v-list-item>
          </v-list>

          <div v-if="selectedCircuit" class="text-subtitle-2 mb-2">
            Documentos del circuito
          </div>
          <v-list dense v-if="selectedCircuit" style="max-height: 260px; overflow-y: auto;">
            <v-list-item
              v-for="d in documents"
              :key="d.ScdID"
              @click="selectDocument(d)"
              :class="{ 'grey lighten-4': selectedDocument && d.ScdID === selectedDocument.ScdID }"
            >
              <v-list-item-content>
                <v-list-item-title>{{ d.ScdOriginalName }}</v-list-item-title>
                <v-list-item-subtitle class="text-caption">
                  Nombre actual: {{ d.ScdCurrentName }} · Orden: {{ d.ScdOrder }}
                </v-list-item-subtitle>
              </v-list-item-content>
            </v-list-item>
            <v-list-item v-if="!loadingDocuments && documents.length === 0">
              <v-list-item-content>
                <v-list-item-title class="text-caption grey--text">
                  No hay documentos asociados a este circuito.
                </v-list-item-title>
              </v-list-item-content>
            </v-list-item>
          </v-list>
        </v-col>

        <!-- Columna derecha: carga de PDF firmado -->
        <v-col cols="12" md="8">
          <div v-if="!selectedCircuit">
            <v-alert type="info" dense text>
              Seleccione un circuito pendiente de la lista para comenzar.
            </v-alert>
          </div>

          <div v-else-if="!selectedDocument">
            <v-alert type="info" dense text>
              Seleccione un documento del circuito "{{ selectedCircuit.SciName }}" para cargar el PDF firmado.
            </v-alert>
          </div>

          <div v-else>
            <div class="mb-2">
              <div class="text-subtitle-2">Documento seleccionado</div>
              <div class="text-caption">
                {{ selectedDocument.ScdOriginalName }} (actual: {{ selectedDocument.ScdCurrentName }})
              </div>
            </div>

            <v-file-input
              v-model="signedFile"
              label="PDF firmado a subir"
              accept="application/pdf"
              dense
              outlined
              show-size
              prepend-icon="mdi-file-pdf-box"
            ></v-file-input>

            <v-alert type="info" dense text class="mt-2">
              Cargue el PDF firmado por el usuario actual. El circuito avanzará solo cuando todos los documentos
              del paso actual estén firmados.
            </v-alert>

            <v-card-actions class="px-0 pt-2">
              <v-spacer></v-spacer>
              <v-btn
                color="primary"
                :disabled="!canSubmit"
                :loading="submitting"
                @click="submitSignature"
              >
                <v-icon left>mdi-upload</v-icon>
                Enviar PDF firmado
              </v-btn>
            </v-card-actions>
          </div>
        </v-col>
      </v-row>

      <v-alert
        v-if="message"
        :type="alertType"
        dense
        text
        class="mt-4"
      >
        {{ message }}
      </v-alert>
    </v-card-text>
  </v-card>
</template>

<script>
import SignatureCircuitService from "../../../services/General/SignatureCircuitService";

export default {
  name: "SignatureCircuitSign",
  data() {
    return {
      circuits: [],
      documents: [],
      selectedCircuit: null,
      selectedDocument: null,
      signedFile: null,
      loadingCircuits: false,
      loadingDocuments: false,
      submitting: false,
      message: "",
      alertType: "info",
    };
  },
  computed: {
    canSubmit() {
      return !!(this.selectedCircuit && this.selectedDocument && this.signedFile && !this.submitting);
    },
  },
  mounted() {
    this.loadCircuits();
  },
  methods: {
    statusLabel(status) {
      switch (status) {
        case 1: return "Pendiente";
        case 2: return "En proceso";
        case 3: return "Completado";
        default: return status;
      }
    },
    async loadCircuits() {
      this.loadingCircuits = true;
      this.message = "";
      try {
        const userId = this.$fun.getUserID();
        const resp = await SignatureCircuitService.listPending(userId);
        this.circuits = resp.data || [];
      } catch (e) {
        this.message = e.response?.data?.Message || e.message || "Error al cargar circuitos pendientes.";
        this.alertType = "error";
      } finally {
        this.loadingCircuits = false;
      }
    },
    async selectCircuit(circuit) {
      this.selectedCircuit = circuit;
      this.selectedDocument = null;
      this.signedFile = null;
      this.documents = [];
      await this.loadDocuments();
    },
    async loadDocuments() {
      if (!this.selectedCircuit) return;
      this.loadingDocuments = true;
      this.message = "";
      try {
        const userId = this.$fun.getUserID();
        const resp = await SignatureCircuitService.listDocuments(this.selectedCircuit.SciID, userId);
        this.documents = resp.data || [];
      } catch (e) {
        this.message = e.response?.data?.Message || e.message || "Error al cargar documentos del circuito.";
        this.alertType = "error";
      } finally {
        this.loadingDocuments = false;
      }
    },
    selectDocument(doc) {
      this.selectedDocument = doc;
      this.signedFile = null;
      this.message = "";
    },
    async submitSignature() {
      if (!this.canSubmit) return;
      this.submitting = true;
      this.message = "";
      try {
        const formData = new FormData();
        formData.append("sciID", this.selectedCircuit.SciID);
        // Backend espera campos file_{ScdID}
        formData.append(`file_${this.selectedDocument.ScdID}`, this.signedFile);

        const userId = this.$fun.getUserID();
        const resp = await SignatureCircuitService.sign(formData, userId);

        if (resp.data && resp.data.success) {
          this.message = "Documento firmado enviado correctamente. Si era el último del paso, se notificará al siguiente firmante o al creador.";
          this.alertType = "success";
          this.signedFile = null;
          // Recargar circuitos y documentos para reflejar cambios
          await this.loadCircuits();
          await this.loadDocuments();
        } else {
          throw new Error("Respuesta inesperada al firmar documento.");
        }
      } catch (e) {
        this.message = e.response?.data?.Message || e.message || "Error al registrar la firma en el circuito.";
        this.alertType = "error";
      } finally {
        this.submitting = false;
      }
    },
  },
};
</script>
