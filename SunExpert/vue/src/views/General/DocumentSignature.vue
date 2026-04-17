<template>
  <v-container fluid class="pa-4">
    <!-- --- HEADER & FILTERS --- -->
    <v-card elevation="2" class="mb-6 rounded-lg">
      <v-card-title class="headline primary white--text py-4">
        <v-icon left color="white">mdi-file-sign</v-icon>
        Confirmación de Documentos
      </v-card-title>
      <v-divider></v-divider>
      <v-card-text>
        <v-row align="center">
          <!-- Filtro de Fechas -->
          <v-col cols="12" md="3">
            <s-date
              v-model="filter.BeginDate"
              label="Fecha Inicio"
              outlined
              dense
              hide-details
              @input="loadDocuments"
            ></s-date>
          </v-col>
          <v-col cols="12" md="3">
            <s-date
              v-model="filter.EndDate"
              label="Fecha Fin"
              outlined
              dense
              hide-details
              @input="loadDocuments"
            ></s-date>
          </v-col>

          <!-- Filtro de Estado -->
          <v-col cols="12" md="4">
            <v-btn-toggle
              v-model="filter.SignatureStatus"
              mandatory
              color="primary"
              dense
              class="rounded-lg"
              @change="loadDocuments"
            >
              <v-btn :value="null" text>Todos</v-btn>
              <v-btn :value="0" text>Pendientes</v-btn>
              <v-btn :value="1" text>Firmados</v-btn>
            </v-btn-toggle>
          </v-col>

          <v-spacer></v-spacer>

          <v-col cols="auto">
            <v-btn
              color="primary"
              @click="loadDocuments"
              :loading="loading"
              fab
              small
            >
              <v-icon>mdi-refresh</v-icon>
            </v-btn>
          </v-col>
        </v-row>
      </v-card-text>
    </v-card>

    <!-- --- DATA TABLE --- -->
    <v-card elevation="2" class="rounded-lg">
      <div style="overflow-x: auto">
        <v-data-table
          :headers="headers"
          :items="documents"
          :loading="loading"
          class="elevation-1"
          :no-data-text="'No se encontraron documentos'"
          :items-per-page="10"
          style="min-width: 800px"
        >
          <template v-slot:item.FileName="{ item }">
            <div class="d-flex align-center">
              <v-icon color="red" class="mr-2">mdi-file-pdf-box</v-icon>
              <span
                class="text-truncate"
                style="max-width: 250px"
                :title="item.FileName"
              >
                {{ item.FileName }}
              </span>
            </div>
          </template>

          <template v-slot:[`item.SignatureStatus`]="{ item }">
            <v-chip
              small
              :color="
                item.SignatureStatus == 1 || item.SecStatus == 1
                  ? 'success'
                  : 'warning'
              "
              dark
              class="font-weight-bold"
            >
              {{
                item.SignatureStatus == 1 || item.SecStatus == 1
                  ? "Firmado"
                  : "Pendiente"
              }}
            </v-chip>
          </template>

          <template v-slot:[`item.ElectronicSignature`]="{ item }">
            <v-chip
              small
              :color="item.ElectronicSignature == 1 ? 'info' : 'warning'"
              dark
              class="font-weight-bold"
            >
              {{ item.ElectronicSignature == 1 ? "Firmado" : "Pendiente" }}
            </v-chip>
          </template>

          <template v-slot:item.IssueDate="{ item }">
            {{ formatDate(item.IssueDate) }}
          </template>

          <template v-slot:item.actions="{ item }">
            <div class="d-flex justify-center" style="min-width: 120px">
              <v-btn
                v-if="item.ElectronicSignature != 1"
                color="primary"
                small
                depressed
                class="rounded-pill px-4"
                @click.stop="openSignatureModal(item)"
              >
                <v-icon left small>mdi-draw</v-icon>
                Firmar
              </v-btn>
              <v-btn
                color="grey darken-1"
                small
                dark
                depressed
                class="rounded-pill px-4 ml-2"
                @click.stop="abrirVisorDocumento(item)"
              >
                <v-icon left small>mdi-eye</v-icon>
                Ver
              </v-btn>
            </div>
          </template>
        </v-data-table>
      </div>
    </v-card>

    <!-- --- MODAL DE VISOR Y FIRMA --- -->
    <v-dialog
      v-model="modalVisible"
      fullscreen
      persistent
      hide-overlay
      transition="dialog-bottom-transition"
    >
      <v-card v-if="selectedDocument" class="grey lighten-4 d-flex flex-column">
        <v-toolbar dark color="primary" class="flex-grow-0">
          <v-toolbar-title class="text-truncate" style="max-width: 400px">
            {{ isReadOnly ? "Visualizando" : "Firmando" }}:
            {{ selectedDocument.FileName }}
          </v-toolbar-title>
          <v-spacer></v-spacer>
          <v-btn
            v-if="!isReadOnly"
            color="success"
            :disabled="!canSign"
            :loading="saving"
            @click="confirmPlacement"
            class="mr-2"
          >
            <v-icon left>mdi-check-bold</v-icon>
            Procesar Documento
          </v-btn>
          <v-btn icon dark @click="closeModal">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </v-toolbar>

        <v-card-text class="pa-0 flex-grow-1 overflow-hidden" style="display: flex;">
          <v-row class="ma-0 fill-height" style="flex: 1; height: 100%;">
            <!-- Panel izquierdo: Controles de Firma -->
            <v-col cols="12" md="4" v-if="!isReadOnly" class="overflow-y-auto pa-4" style="height: 100%;">
              <v-card outlined class="pa-4 mb-4 elevation-2 rounded-lg">
                <div class="text-h6 mb-4 d-flex align-center">
                  <v-icon left color="primary">mdi-draw-pen</v-icon>Opciones de Firma
                </div>

                <v-text-field
                  v-model="dni"
                  :label="digitalSignature !== null ? 'DNI (Obligatorio para Firma Digital)' : 'DNI (Opcional)'"
                  outlined
                  dense
                  maxlength="12"
                  prepend-icon="mdi-card-account-details"
                  :disabled="saving"
                ></v-text-field>

                <v-divider class="my-4"></v-divider>

                <!-- Panel de Firma Electrónica -->
                <div>
                  <v-tabs v-model="signatureTab" class="mb-4" grow>
                    <v-tab>Perfil Base64</v-tab>
                    <v-tab>Dibujar</v-tab>
                  </v-tabs>

                  <v-tabs-items v-model="signatureTab" class="bg-transparent">
                    <v-tab-item class="py-2 text-center">
                      <div v-if="profileSignatureImageUrl" class="mb-3">
                        <img
                          :src="profileSignatureImageUrl"
                          style="max-width: 100%; max-height: 120px; border: 1px dashed #ccc; border-radius: 4px; padding: 4px;"
                        />
                      </div>
                      <v-btn
                        color="primary"
                        block
                        @click="addElectronicSignature(profileSignatureImageUrl)"
                        :disabled="!profileSignatureImageUrl || !pdfRendered || saving"
                      >
                        <v-icon left>mdi-plus</v-icon> Agregar Firma al PDF
                      </v-btn>
                    </v-tab-item>

                    <v-tab-item class="py-2">
                      <v-btn
                        color="secondary"
                        block
                        outlined
                        @click="modalSignaturePad = true"
                        :disabled="!pdfRendered || saving"
                      >
                        <v-icon left>mdi-draw</v-icon> Dibujar y Agregar Firma
                      </v-btn>
                    </v-tab-item>
                  </v-tabs-items>
                </div>

                <!-- Panel de Firma Digital -->
                <div class="mt-4">
                  <v-btn
                    color="red darken-2"
                    dark
                    block
                    @click="addDigitalSignatureSeal"
                    :disabled="!pdfRendered || digitalSignature !== null || saving"
                    class="mb-2"
                  >
                    <v-icon left>mdi-certificate</v-icon>
                    {{ digitalSignature ? "Sello Digital Agregado" : "Agregar Sello Visual" }}
                  </v-btn>
                  <div class="text-caption mt-2 text-center text-grey">
                    Requiere el componente local corriendo.
                  </div>
                </div>

                <!-- Zona de Listado de Sellos y Firmas -->
                <div v-if="digitalSignature" class="mt-4">
                  <v-card outlined class="pa-3 bg-red-lighten-5" style="border-color: #d32f2f !important;">
                    <div class="text-subtitle-2 mb-2 d-flex align-center">
                      <v-icon color="red darken-2" left>mdi-certificate</v-icon>Sello Digital (Pág. {{digitalSignature.page}})
                    </div>
                    <v-switch
                      v-model="digitalSignature.visible"
                      label="Mostrar cuadro en el PDF"
                      dense
                      hide-details
                      class="mb-2"
                    ></v-switch>
                    <v-btn color="error" small block outlined @click="removeDigitalSignature">
                      <v-icon left small>mdi-delete</v-icon> Eliminar Sello
                    </v-btn>
                  </v-card>
                </div>

                <div v-if="signatures.length > 0" class="mt-4">
                  <div class="text-subtitle-2 mb-2 font-weight-bold">Firmas Electrónicas ({{signatures.length}}):</div>
                  <v-list dense class="rounded border">
                    <v-list-item
                      v-for="(sig, index) in signatures"
                      :key="index"
                      :class="{ 'blue lighten-5': selectedSignatureIndex === index }"
                      @click="selectSignature(index)"
                    >
                      <v-list-item-content>
                        <v-list-item-title>Firma {{ index + 1 }} - (Pág. {{ sig.page }})</v-list-item-title>
                      </v-list-item-content>
                      <v-list-item-action>
                        <div class="d-flex">
                          <v-btn icon small @click.stop="duplicateSignature(index)">
                            <v-icon small>mdi-content-copy</v-icon>
                          </v-btn>
                          <v-btn icon small @click.stop="removeSignature(index)">
                            <v-icon small color="error">mdi-delete</v-icon>
                          </v-btn>
                        </div>
                      </v-list-item-action>
                    </v-list-item>
                  </v-list>
                </div>

                <!-- Controles dimensionales de firma seleccionada -->
                <div v-if="selectedSignatureIndex !== null" class="mt-4">
                  <v-divider class="mb-4"></v-divider>
                  <div class="text-subtitle-2 mb-2 font-weight-bold">Ajustar firma seleccionada:</div>
                  <v-slider
                    v-model="selectedSignature.width"
                    label="Ancho"
                    min="50"
                    max="400"
                    thumb-label
                    dense
                  ></v-slider>

                  <v-slider
                    v-model="selectedSignature.height"
                    label="Alto"
                    min="30"
                    max="300"
                    thumb-label
                    dense
                  ></v-slider>
                </div>
              </v-card>
            </v-col>

            <!-- Panel derecho: Visor PDF -->
            <v-col cols="12" :md="isReadOnly ? 12 : 8" class="d-flex flex-column pa-4" style="height: 100%;">
              <v-card outlined class="flex-grow-1 d-flex flex-column elevation-2 rounded-lg bg-grey-lighten-4" style="overflow: hidden;">
                <div class="d-flex align-center pa-3 bg-white">
                  <v-icon color="red">mdi-file-pdf-box</v-icon>
                  <span class="text-subtitle-1 ml-2 font-weight-bold">Vista Previa PDF</span>
                  <v-spacer></v-spacer>
                  <div v-if="totalPages > 0" class="d-flex align-center">
                    <v-btn icon small @click="changePage(-1)" :disabled="currentPage <= 1">
                      <v-icon>mdi-chevron-left</v-icon>
                    </v-btn>
                    <span class="mx-2 font-weight-medium">{{ currentPage }} / {{ totalPages }}</span>
                    <v-btn icon small @click="changePage(1)" :disabled="currentPage >= totalPages">
                      <v-icon>mdi-chevron-right</v-icon>
                    </v-btn>
                  </div>
                </div>
                <v-divider></v-divider>
                
                <div class="flex-grow-1 overflow-auto pa-4 d-flex justify-center align-start" style="position: relative;">
                  <v-overlay :value="loadingPdf" absolute color="white" opacity="0.7">
                    <div class="text-center">
                      <v-progress-circular indeterminate color="primary" size="48"></v-progress-circular>
                      <div class="mt-2 primary--text font-weight-bold">Cargando PDF...</div>
                    </div>
                  </v-overlay>

                  <div
                    id="pdfContainer"
                    ref="pdfContainer"
                    class="pdf-container bg-white elevation-3"
                    v-show="pdfDoc"
                    @mousemove="onMouseMove"
                    @mouseup="onMouseUp"
                    @mouseleave="onMouseUp"
                  >
                    <canvas ref="pdfCanvas"></canvas>

                    <!-- Firmas Draggables -->
                    <template v-if="!isReadOnly && pdfRendered">
                      <div
                        v-for="(sig, index) in currentPageSignatures"
                        :key="'sig-' + index"
                        class="signature-overlay"
                        :class="{ 'signature-selected': selectedSignatureIndex === signatures.indexOf(sig) }"
                        :style="getSignatureStyle(sig)"
                        @mousedown="onSignatureMouseDown($event, signatures.indexOf(sig), false)"
                      >
                        <img
                          :src="sig.imageUrl"
                          draggable="false"
                          style="width: 100%; height: 100%; pointer-events: none; object-fit: fill;"
                        />
                        <div class="signature-handle" v-if="selectedSignatureIndex === signatures.indexOf(sig)">
                          <v-icon small color="white">mdi-cursor-move</v-icon>
                        </div>
                        <div class="signature-number">{{ signatures.indexOf(sig) + 1 }}</div>
                      </div>

                      <div
                        v-if="currentPageDigitalSignature && digitalSignature.visible"
                        class="signature-overlay digital-signature-overlay"
                        :class="{ 'signature-selected': selectedSignatureIndex === null && isDragging }"
                        :style="getSignatureStyle(digitalSignature)"
                        @mousedown="onSignatureMouseDown($event, null, true)"
                      >
                        <img
                          :src="digitalSignature.imageUrl"
                          draggable="false"
                          style="width: 100%; height: 100%; pointer-events: none; object-fit: fill;"
                        />
                        <div class="signature-handle" style="background: rgba(211,47,47,0.8)">
                          <v-icon small color="white">mdi-cursor-move</v-icon>
                        </div>
                        <div class="digital-badge"><v-icon small color="white">mdi-certificate</v-icon></div>
                      </div>
                    </template>
                  </div>
                </div>
              </v-card>
            </v-col>
          </v-row>
        </v-card-text>
      </v-card>
    </v-dialog>

    <!-- Modal para Dibujar Firma (Signature Pad) -->
    <v-dialog v-model="modalSignaturePad" max-width="500" persistent>
      <v-card class="rounded-lg">
        <v-card-title class="primary white--text">Dibuja tu firma</v-card-title>
        <v-card-text class="pa-4 bg-grey-lighten-4">
          <s-signature-pad @save-signature="handleManualSignature" />
        </v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn text @click="modalSignaturePad = false">Cancelar</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Overlay de Guardado -->
    <v-overlay :value="saving" opacity="0.8">
      <div class="text-center">
        <v-progress-circular
          indeterminate
          size="64"
          color="white"
        ></v-progress-circular>
        <p class="mt-4 white--text headline font-weight-light">
          Guardando documento...
        </p>
        <v-btn v-if="savingController" outlined color="white" class="mt-2" @click="cancelSaving">
          Cancelar Proceso
        </v-btn>
      </div>
    </v-overlay>

    <!-- Modal Visor PDF Mejorado (Solo Lectura) -->
    <v-dialog v-model="visorDocumentoVisible" max-width="95%" persistent>
      <v-card class="rounded-lg">
        <v-card-title class="headline grey lighten-2">
          <span
            style="color: #333; font-weight: 600; font-size: 1.1rem"
            class="text-truncate"
          >
            Visor de Documento: {{ documentoActual ? documentoActual.FileName : "" }}
          </span>
          <v-spacer></v-spacer>
          <v-btn icon @click="visorDocumentoVisible = false">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </v-card-title>
        <v-card-text style="height: 85vh; padding: 0">
          <iframe
            v-if="pdfLocalPath"
            :src="pdfLocalPath"
            width="100%"
            height="100%"
            style="border: none; background-color: #f8fafc"
          ></iframe>
          <v-container v-if="descargandoDocumento" fill-height>
            <v-row align="center" justify="center">
              <v-col class="text-center">
                <v-progress-circular
                  indeterminate
                  color="primary"
                  size="64"
                ></v-progress-circular>
                <p class="mt-4 text--secondary">Cargando documento...</p>
              </v-col>
            </v-row>
          </v-container>
        </v-card-text>
      </v-card>
    </v-dialog>
  </v-container>
</template>

<script>
// pdfjs-dist import logic (adjust based on project version)
import * as pdfjsLib from "pdfjs-dist/legacy/build/pdf";
import { PDFDocument } from "pdf-lib";

pdfjsLib.GlobalWorkerOptions.workerSrc = `https://cdnjs.cloudflare.com/ajax/libs/pdf.js/${pdfjsLib.version}/pdf.worker.min.js`;

import _DocumentSignatureService from "@/services/General/DocumentSignature.js";
import _HelperService from "@/services/HelperService.js";

export default {
  name: "DocumentSignature",
  data() {
    return {
      loading: false,
      loadingPdf: false,
      saving: false,
      savingController: null,
      modalVisible: false,
      modalSignaturePad: false,
      isReadOnly: false,

      // Firma Digital / DNIe
      dni: "",
      signatureTab: 0,
      msiDownloadUrl: "/static/downloads/SunExpert.DniSigner.Setup.msi",

      filter: {
        BeginDate: this.$moment().startOf("month").format("YYYY-MM-DD"),
        EndDate: this.$moment().endOf("month").format("YYYY-MM-DD"),
        SignatureStatus: null, // Todos por defecto
        UsrCreateID: this.$fun.getUserID(),
        PrsID: this.$fun.getUserInfo().PrsID,
      },

      headers: [
        {
          text: "Acciones",
          value: "actions",
          sortable: false,
          align: "center",
        },
        { text: "Nombre del Documento", value: "FileName", sortable: true },
        {
          text: "F. Digital",
          value: "SignatureStatus",
          align: "center",
          width: "130px",
        },
        {
          text: "F. Electrónica",
          value: "ElectronicSignature",
          align: "center",
          width: "150px",
        },
        { text: "Proceso", value: "TypeFileProcessName", sortable: true },
        { text: "Fecha Emisión", value: "IssueDate", sortable: true },
        { text: "Emitido por", value: "UsrName", sortable: true },
      ],

      documents: [],
      selectedDocument: null,

      // PDF State
      pdfDoc: null,
      pdfJsDoc: null,
      pdfRendered: false,
      currentPage: 1,
      totalPages: 0,
      renderTask: null,

      // Múltiples firmas electrónicas
      signatures: [],
      selectedSignatureIndex: null,
      isDragging: false,
      dragStartX: 0,
      dragStartY: 0,
      
      profileSignatureImageUrl: null,

      // Firma Digital Visual Object (única)
      digitalSignature: null,
      digitalSignatureImageUrl: null,

      // Nuevo Visor PDF (Basado en DocumentSignatureSender.vue)
      visorDocumentoVisible: false,
      pdfLocalPath: null,
      documentoActual: null,
      descargandoDocumento: false,
    };
  },

  computed: {
    canSign() {
      const hasElectronicSignatures = this.signatures.length > 0;
      const hasDigitalSignature = this.digitalSignature !== null;

      if (!this.selectedDocument || !this.pdfRendered || this.saving)
        return false;

      if (!hasElectronicSignatures && !hasDigitalSignature) return false;

      if (hasDigitalSignature) {
        if (!this.dni || !this.dni.trim()) return false;
      }

      return true;
    },
    selectedSignature() {
      return this.selectedSignatureIndex !== null
        ? this.signatures[this.selectedSignatureIndex]
        : null;
    },
    currentPageSignatures() {
      return this.signatures.filter((sig) => sig.page === this.currentPage);
    },
    currentPageDigitalSignature() {
      return this.digitalSignature && this.digitalSignature.page === this.currentPage
        ? this.digitalSignature
        : null;
    },
  },

  mounted() {
    this.loadDocuments();
  },

  methods: {
    async loadDocuments() {
      this.loading = true;
      try {
        const parameters = {
          filter: {
            PrsID: this.$fun.getUserInfo()?.PrsID,
            BeginDate: this.filter.BeginDate,
            EndDate: this.filter.EndDate,
            SecStatus: this.filter.SignatureStatus,
          },
        };

        const response = await _DocumentSignatureService.listDocument(
          parameters,
          this.$fun.getUserID(),
        );
        this.documents = response.data || [];
      } catch (error) {
        console.error("Error loading documents:", error);
        this.$fun.alert("Error al cargar la lista de documentos", "error");
      } finally {
        this.loading = false;
      }
    },

    formatDate(date) {
      return date ? date.split("T")[0] : "-";
    },

    async abrirVisorDocumento(item) {
      if (this.descargandoDocumento) return;

      // Cleanup de URL anterior
      if (this.pdfLocalPath) {
        URL.revokeObjectURL(this.pdfLocalPath);
        this.pdfLocalPath = null;
      }

      this.descargandoDocumento = true;
      this.documentoActual = item;
      this.visorDocumentoVisible = true;

      try {
        const response = await _HelperService.download(
          item.FileName,
          this.$fun.getUserID(),
        );
        const blob = new Blob([response.data], { type: "application/pdf" });
        this.pdfLocalPath = URL.createObjectURL(blob);
      } catch (error) {
        console.error("Error al abrir visor:", error);
        this.$fun.alert(
          "El documento no está disponible en este momento.",
          "warning",
        );
        this.visorDocumentoVisible = false;
      } finally {
        this.descargandoDocumento = false;
      }
    },

    compartirDocumento() {
      if (!this.pdfLocalPath || !this.documentoActual) return;
      const link = document.createElement("a");
      link.href = this.pdfLocalPath;
      link.download = this.documentoActual.FileName || "documento.pdf";
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
    },

    async openSignatureModal(item, readOnly = false) {
      this.selectedDocument = item;
      this.isReadOnly = readOnly;
      this.modalVisible = true;
      this.currentPage = 1;
      this.signatures = [];
      this.selectedSignatureIndex = null;
      this.digitalSignature = null;
      this.pdfRendered = false;

      // Intentar cargar la firma del profile
      const storedSig = localStorage.getItem("SignatureBase64");
      if (storedSig) {
        this.profileSignatureImageUrl = storedSig.includes("data:image") ? storedSig : `data:image/png;base64,${storedSig}`;
      } else {
        const funSig = this.$fun.getSignatureBase64 && this.$fun.getSignatureBase64();
        if (funSig) {
           this.profileSignatureImageUrl = funSig.includes("data:image") ? funSig : `data:image/png;base64,${funSig}`;
        } else {
           this.profileSignatureImageUrl = null;
        }
      }

      this.$nextTick(() => {
        this.renderPdf();
      });
    },

    closeModal() {
      if (this.pdfDoc) {
        this.pdfDoc = null;
        this.pdfJsDoc = null;
      }
      this.modalVisible = false;
      this.selectedDocument = null;
    },

    async renderPdf() {
      if (!this.selectedDocument) return;
      this.loadingPdf = true;

      try {
        const response = await _HelperService.download(
          this.selectedDocument.FileName,
          this.$fun.getUserID(),
        );

        const arrayBuffer = await response.data.arrayBuffer();
        
        // Cargar con pdf-lib para edición
        this.pdfDoc = await PDFDocument.load(arrayBuffer);
        this.totalPages = this.pdfDoc.getPageCount();

        // Cargar con pdf.js para renderizado visual
        const loadingTask = pdfjsLib.getDocument({
          data: new Uint8Array(arrayBuffer),
        });
        this.pdfJsDoc = await loadingTask.promise;

        await this.renderCurrentPage();
      } catch (error) {
        console.error("Error rendering PDF:", error);
        this.$fun.alert("No se pudo cargar el archivo PDF", "warning");
        this.closeModal();
      } finally {
        this.loadingPdf = false;
      }
    },

    async renderCurrentPage() {
      if (!this.pdfJsDoc) return;

      const canvas = this.$refs.pdfCanvas;
      if (!canvas) return;

      if (this.renderTask && typeof this.renderTask.cancel === "function") {
        try {
          this.renderTask.cancel();
        } catch (e) {
          // ignore
        }
      }

      try {
        const page = await this.pdfJsDoc.getPage(this.currentPage);
        const viewport = page.getViewport({ scale: 1 });

        const containerEl = this.$refs.pdfContainer?.parentElement;
        const containerWidth = containerEl?.clientWidth || 800;
        const containerHeight = containerEl?.clientHeight || 600;
        
        let scaleWidth = (containerWidth * 0.95) / viewport.width;
        let cssScale = Math.min(Math.max(scaleWidth, 0.8), 1.3);

        // Determinar la resolución interna (Density Pixel Ratio)
        const pixelRatio = window.devicePixelRatio || 2;
        const renderScale = cssScale * pixelRatio;

        const cssViewport = page.getViewport({ scale: cssScale });
        const renderViewport = page.getViewport({ scale: renderScale });

        const ctx = canvas.getContext("2d");
        
        // Tamaño de los pixeles internos
        canvas.width = renderViewport.width;
        canvas.height = renderViewport.height;

        // Tamaño visual responsivo
        canvas.style.width = `${cssViewport.width}px`;
        canvas.style.height = `${cssViewport.height}px`;

        const renderContext = {
          canvasContext: ctx,
          viewport: renderViewport,
        };

        const task = page.render(renderContext);
        this.renderTask = task;

        await task.promise;
        this.pdfRendered = true;
      } catch (error) {
        if (!error || error.name !== "RenderingCancelledException") {
          console.error("Error page render:", error);
        }
      } finally {
        this.renderTask = null;
      }
    },

    async changePage(delta) {
      const newPage = this.currentPage + delta;
      if (newPage >= 1 && newPage <= this.totalPages) {
        this.currentPage = newPage;
        await this.renderCurrentPage();
      }
    },

    async useDigitalSignature() {
      if (!this.dni || this.dni.length < 8) return;

      const sealBlob = await this.generateDigitalSignatureSeal();
      if (!sealBlob) return;

      const reader = new FileReader();
      reader.onloadend = () => {
        this.signatureBase64 = reader.result;
        this.signatureMode = "digital";
        this.signatureTypeID = 3; // Tipo de firma digital
        this.modalSignatureOptions = false;
        this.startStickerMode();
      };
      reader.readAsDataURL(sealBlob);
    },

    async generateDigitalSignatureSeal() {
      return new Promise((resolve) => {
        const canvas = document.createElement("canvas");
        const ctx = canvas.getContext("2d", { willReadFrequently: true });

        canvas.width = 550;
        canvas.height = 100;

        ctx.fillStyle = "#FFFFFF";
        ctx.fillRect(0, 0, canvas.width, canvas.height);
        ctx.strokeStyle = "#000000";
        ctx.lineWidth = 2;
        ctx.strokeRect(0, 0, canvas.width, canvas.height);

        // Cargar escudo (Placeholder o datos base64 si es necesario)
        const escudoImg = new Image();
        escudoImg.crossOrigin = "anonymous";
        escudoImg.onload = () => {
          ctx.drawImage(escudoImg, 15, 10, 80, 80);
          this.drawSealText(ctx);
          canvas.toBlob((blob) => resolve(blob), "image/png");
        };

        escudoImg.onerror = () => {
          this.drawSealText(ctx);
          canvas.toBlob((blob) => resolve(blob), "image/png");
        };

        // Escudo de ejemplo (base64 simple)
        escudoImg.src =
          "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMTAwIiBoZWlnaHQ9IjEwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMTAwIiBoZWlnaHQ9IjEwMCIgZmlsbD0iI0RERCIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjEyIiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBkeT0iLjNlbSI+RVNDVURPPC90ZXh0Pjwvc3ZnPic7";
      });
    },

    drawSealText(ctx) {
      ctx.fillStyle = "#000000";
      ctx.font = "bold 10px Arial";
      ctx.fillText("REPUBLICA", 105, 25);
      ctx.fillText("DEL PERU", 105, 38);

      ctx.fillStyle = "#D32F2F";
      ctx.font = "bold 12px Arial";
      ctx.fillText("Firma Digital", 105, 55);

      ctx.strokeStyle = "#000000";
      ctx.lineWidth = 1;
      ctx.beginPath();
      ctx.moveTo(200, 10);
      ctx.lineTo(200, 90);
      ctx.stroke();

      ctx.fillStyle = "#000000";
      ctx.font = "11px Arial";
      ctx.fillText("Firmado digitalmente por:", 215, 20);

      ctx.font = "bold 12px Arial";
      const userInfo = this.$fun.getUserInfo();
      const nombre = userInfo ? userInfo.NtpFullName : `USUARIO ${this.dni}`;
      ctx.fillText(nombre.toUpperCase(), 215, 38);

      ctx.font = "10px Arial";
      ctx.fillText(`FIR ${this.dni} hard`, 215, 54);
      ctx.fillText("Motivo: En señal de conformidad", 215, 68);

      const now = new Date();
      ctx.fillText(
        `Fecha: ${this.$moment(now).format("DD/MM/YYYY HH:mm:ss")}-0500`,
        215,
        84,
      );
    },

    downloadDniSigner() {
      window.open(this.msiDownloadUrl, "_blank");
    },

    async ensureDniHostRunning() {
      const controller = new AbortController();
      const timeout = setTimeout(() => controller.abort(), 1500);
      try {
        const res = await fetch("http://127.0.0.1:8733/ping", {
          method: "GET",
          signal: controller.signal,
        });
        clearTimeout(timeout);
        return res && res.ok;
      } catch (e) {
        clearTimeout(timeout);
        return false;
      }
    },

    handleManualSignature(base64) {
      this.modalSignaturePad = false;
      this.addElectronicSignature(base64);
    },

    async addElectronicSignature(imageUrl) {
      if (!imageUrl) return;

      const canvas = this.$refs.pdfCanvas;
      const centerX = canvas.clientWidth / 2 - 100;
      const centerY = canvas.clientHeight / 2 - 50;

      this.signatures.push({
        imageUrl: imageUrl,
        x: centerX,
        y: centerY,
        width: 200,
        height: 100,
        page: this.currentPage,
        rotation: 0,
        type: "electronic",
      });

      this.selectedSignatureIndex = this.signatures.length - 1;
    },

    async addDigitalSignatureSeal() {
      if (this.digitalSignature) {
        return;
      }

      const digitalBlob = await this.generateDigitalSignatureSeal();
      if (!digitalBlob) return;

      const digitalUrl = window.URL.createObjectURL(digitalBlob);

      const canvas = this.$refs.pdfCanvas;
      const centerX = canvas.clientWidth / 2 - 150;
      const centerY = canvas.clientHeight / 2 - 50;

      this.digitalSignature = {
        imageUrl: digitalUrl,
        x: centerX,
        y: centerY,
        width: 275,
        height: 50,
        page: this.currentPage,
        rotation: 0,
        type: "digital",
        visible: true,
      };

      this.digitalSignatureImageUrl = digitalUrl;
      this.selectedSignatureIndex = null;
    },

    removeDigitalSignature() {
      if (this.digitalSignatureImageUrl) {
        window.URL.revokeObjectURL(this.digitalSignatureImageUrl);
      }
      this.digitalSignature = null;
      this.digitalSignatureImageUrl = null;
    },

    duplicateSignature(index) {
      const original = this.signatures[index];
      this.signatures.push({
        ...original,
        x: original.x + 20,
        y: original.y + 20,
        rotation: original.rotation || 0,
      });
      this.selectedSignatureIndex = this.signatures.length - 1;
    },

    removeSignature(index) {
      this.signatures.splice(index, 1);
      if (this.selectedSignatureIndex === index) {
        this.selectedSignatureIndex = null;
      } else if (this.selectedSignatureIndex > index) {
        this.selectedSignatureIndex--;
      }
    },

    async selectSignature(index) {
      this.selectedSignatureIndex = index;
      const sig = this.signatures[index];
      if (sig.page !== this.currentPage) {
        this.currentPage = sig.page;
        await this.renderCurrentPage();
      }
    },

    getSignatureStyle(sig) {
      return {
        left: `${sig.x}px`,
        top: `${sig.y}px`,
        width: `${sig.width}px`,
        height: `${sig.height}px`,
        cursor: this.isDragging ? "grabbing" : "grab",
        transform: `rotate(${sig.rotation || 0}deg)`,
        position: 'absolute',
      };
    },

    onSignatureMouseDown(event, index, isDigital = false) {
      this.isDragging = true;

      const container = this.$refs.pdfContainer;
      const rect = container.getBoundingClientRect();

      if (isDigital) {
        this.selectedSignatureIndex = null;
        const sig = this.digitalSignature;
        this.dragStartX = event.clientX - rect.left - sig.x;
        this.dragStartY = event.clientY - rect.top - sig.y;
      } else {
        this.selectedSignatureIndex = index;
        const sig = this.signatures[index];
        this.dragStartX = event.clientX - rect.left - sig.x;
        this.dragStartY = event.clientY - rect.top - sig.y;
      }

      event.preventDefault();
      event.stopPropagation();
    },

    onMouseMove(event) {
      if (!this.isDragging) return;

      const container = this.$refs.pdfContainer;
      const rect = container.getBoundingClientRect();
      const canvas = this.$refs.pdfCanvas;

      let newX = event.clientX - rect.left - this.dragStartX;
      let newY = event.clientY - rect.top - this.dragStartY;

      if (this.selectedSignatureIndex !== null) {
        const sig = this.signatures[this.selectedSignatureIndex];
        newX = Math.max(0, Math.min(newX, canvas.clientWidth - sig.width));
        newY = Math.max(0, Math.min(newY, canvas.clientHeight - sig.height));
        sig.x = newX;
        sig.y = newY;
      } else if (this.digitalSignature && this.isDragging) {
        const sig = this.digitalSignature;
        newX = Math.max(0, Math.min(newX, canvas.clientWidth - sig.width));
        newY = Math.max(0, Math.min(newY, canvas.clientHeight - sig.height));
        sig.x = newX;
        sig.y = newY;
      }
    },

    onMouseUp() {
      this.isDragging = false;
    },

    // --- LÓGICA DE GUARDADO ---
    async confirmPlacement() {
      if ((this.signatures.length === 0 && !this.digitalSignature) || !this.selectedDocument) return;

      const result = await this.$fun.alertFull(
        "¿Confirmas el procesamiento y guardado del documento?",
        "question",
      );

      if (result.isConfirmed || result.value) {
        await this.signWithAgent();
      }
    },


    cancelSaving() {
      if (this.savingController) {
        this.savingController.abort();
        this.savingController = null;
      }
      this.saving = false;
      this.$fun.alert("El proceso de firma fue cancelado manualmente.", "warning");
    },

    async signWithAgent() {
      this.saving = true;
      try {
        const ok = await this.ensureDniHostRunning();
        if (!ok) {
          this.$fun.alert(
            "No se encontró el componente local de firma SunExpert.DniSigner. Por favor instálelo.",
            "error",
          );
          this.downloadDniSigner();
          this.saving = false;
          return;
        }

        const cleanDni = this.dni ? this.dni.trim() : "";

        // 1. Obtener PDF original
        console.log("Descargando PDF original...");
        const responseHelper = await _HelperService.download(
          this.selectedDocument.FileName,
          this.$fun.getUserID(),
        );
        const pdfBytes = await responseHelper.data.arrayBuffer();

        console.log("Cargando PDF en pdf-lib...");
        const pdfDoc = await PDFDocument.load(pdfBytes);
        const canvas = this.$refs.pdfCanvas;

        const electronicSignaturesData = [];
        let digitalSignatureData = null;

        for (const sig of this.signatures) {
          const page = pdfDoc.getPage(sig.page - 1);
          const { width: pageWidth, height: pageHeight } = page.getSize();
          const scaleX = pageWidth / canvas.clientWidth;
          const scaleY = pageHeight / canvas.clientHeight;

          const pdfX = sig.x * scaleX;
          const pdfY = pageHeight - sig.y * scaleY - sig.height * scaleY;
          const pdfWidth = sig.width * scaleX;
          const pdfHeight = sig.height * scaleY;
          const rotation = sig.rotation || 0;

          const imageResponse = await fetch(sig.imageUrl);
          const signatureBytes = await imageResponse.arrayBuffer();
          const mime = imageResponse.headers.get("content-type");
          let signatureImageEmbed = (mime === "image/png" || sig.imageUrl.includes("image/png")) 
                                     ? await pdfDoc.embedPng(signatureBytes) 
                                     : await pdfDoc.embedJpg(signatureBytes);

          page.drawImage(signatureImageEmbed, {
            x: pdfX,
            y: pdfY,
            width: pdfWidth,
            height: pdfHeight,
            rotate: { angle: rotation, type: "degrees" },
          });

          electronicSignaturesData.push({
            page: sig.page,
            x: pdfX,
            y: pdfY,
            width: pdfWidth,
            height: pdfHeight,
            rotation: rotation,
          });
        }

        if (this.digitalSignature) {
          const sig = this.digitalSignature;
          const page = pdfDoc.getPage(sig.page - 1);
          const { width: pageWidth, height: pageHeight } = page.getSize();
          const scaleX = pageWidth / canvas.clientWidth;
          const scaleY = pageHeight / canvas.clientHeight;

          const pdfX = sig.x * scaleX;
          const pdfY = pageHeight - sig.y * scaleY - sig.height * scaleY;
          const pdfWidth = sig.width * scaleX;
          const pdfHeight = sig.height * scaleY;

          digitalSignatureData = {
            page: sig.page,
            x: pdfX,
            y: pdfY,
            width: pdfWidth,
            height: pdfHeight,
            rotation: sig.rotation || 0,
            visible: !!sig.visible,
          };
        }

        const modifiedPdfBytes = await pdfDoc.save();

        let endpoint = this.digitalSignature ? "sign-digital" : "sign-electronic";
        const headers = { "Content-Type": "application/pdf" };

        if (electronicSignaturesData.length > 0) {
          headers["X-Electronic-Signatures"] = JSON.stringify(electronicSignaturesData);
        }
        if (digitalSignatureData) {
          headers["X-Digital-Signature"] = JSON.stringify(digitalSignatureData);
        }

        const queryParams = new URLSearchParams();
        if (cleanDni) queryParams.append("dni", cleanDni);

        const url = `http://127.0.0.1:8733/${endpoint}${
          queryParams.toString() ? "?" + queryParams.toString() : ""
        }`;

        console.log("Enviando a agente", url);

        this.savingController = new AbortController();
        // 90 segundos de timeout automático
        const timeout = setTimeout(() => {
          if (this.savingController) this.savingController.abort();
        }, 90000);

        const resLocal = await fetch(url, {
          method: "POST",
          headers,
          body: modifiedPdfBytes,
          signal: this.savingController.signal
        });
        
        clearTimeout(timeout);
        this.savingController = null;

        if (!resLocal.ok) {
          const errorText = await resLocal.text();
          throw new Error(errorText || "Error en componente local de firma");
        }

        let signedFileName = this.selectedDocument.FileName;
        const xFilename = resLocal.headers.get("X-Filename");
        const contentDisp = resLocal.headers.get("Content-Disposition");

        if (xFilename) {
          signedFileName = xFilename;
        } else if (contentDisp && contentDisp.includes("filename=")) {
          signedFileName = contentDisp.split("filename=")[1].replace(/"/g, "");
        } else {
          signedFileName = signedFileName.replace(".pdf", "_Dnie.pdf");
        }

        const signedBytes = await resLocal.arrayBuffer();

        const formData = new FormData();
        const signedBlob = new Blob([signedBytes], { type: "application/pdf" });
        formData.append("files", signedBlob, signedFileName);

        await _HelperService.uploadfile(
          this.dni || "AdvanceProducer",
          this.$fun.getUserID(),
          formData,
          3,
        );

        const updatePayload = {
          DtsID: this.selectedDocument.DtsID,
          FileNameOld: this.selectedDocument.FileName,
          FileNameNew: signedFileName,
        };

        const resUpload =
          await _DocumentSignatureService.saveElectronicSignature(
            updatePayload,
            this.$fun.getUserID(),
          );

        if (resUpload.data && resUpload.data.Success) {
          this.$fun.alert(
            "Documento firmado y actualizado correctamente",
            "success",
          );
          this.closeModal();
          this.loadDocuments();
        } else {
          throw new Error(
            resUpload.data?.Message ||
              "Error al actualizar la ruta del documento",
          );
        }

      } catch (error) {
        if (error.name === 'AbortError') {
           console.log("Petición al agente local cancelada.");
           return;
        }
        console.error("Agent signature error:", error);
        this.$fun.alert(
          "Error: " + (error.message || "Error desconocido en el proceso"),
          "error",
        );
      } finally {
        this.saving = false;
      }
    },
  },
};
</script>

<style scoped>
.pdf-wrapper {
  position: relative;
  background-color: white;
  border: 1px solid #ccc;
  min-height: 500px;
  max-width: 95%;
}

.pdf-container {
  position: relative;
  overflow: visible;
  line-height: 0;
}

.pdf-container canvas {
  display: block;
  box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
}

.signature-overlay {
  position: absolute;
  border: 2px dashed #1976d2;
  background: rgba(25, 118, 210, 0.1);
  padding: 10px;
  user-select: none;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 200px; /* Tamaño base coincidente con MARKER_W */
  height: 100px; /* Tamaño base coincidente con MARKER_H */
  transform-origin: top left;
}

.signature-overlay img {
  max-width: 100%;
  max-height: 100%;
  pointer-events: none;
}

.signature-controls {
  position: absolute;
  top: -40px;
  left: 50%;
  transform: translateX(-50%);
  background: rgba(0, 0, 0, 0.7);
  border-radius: 20px;
  padding: 2px 8px;
  display: flex;
  align-items: center;
  gap: 4px;
}

.pdf-wrapper:hover .signature-overlay:not(.is-dragging) {
  border-color: #ff9800;
}
</style>
