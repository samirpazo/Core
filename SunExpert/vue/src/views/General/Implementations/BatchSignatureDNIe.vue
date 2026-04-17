<template>
  <v-card elevation="2" class="mx-auto">
    <v-card-title class="text-h5 font-weight-light">
      <v-icon left color="primary">mdi-folder-multiple</v-icon>
      Firma Masiva Digital con DNIe (Posicionamiento Visual)
    </v-card-title>

    <v-divider></v-divider>

    <v-card-text class="pt-6">
      <v-alert type="info" text dense class="mb-4">
        1. Seleccione una carpeta local para cargar los PDFs.<br>
        2. Haga clic en "Editar Posición" para abrir el editor visual y arrastrar la firma.<br>
        3. Inicie el proceso de firma masiva.
      </v-alert>

      <v-row>
        <v-col cols="12" md="8">
          <v-text-field
            v-model="folderPath"
            label="Ruta de la carpeta local (ej. C:\Documentos\Firmar)"
            prepend-icon="mdi-folder"
            outlined
            dense
            :disabled="isProcessing || files.length > 0"
          >
            <template v-slot:append-outer>
              <v-btn color="primary" @click="loadFiles" :disabled="!folderPath || isProcessing || files.length > 0" small>
                <v-icon left>mdi-magnify</v-icon> Cargar Archivos
              </v-btn>
              <v-btn v-if="files.length > 0" icon color="error" @click="resetFiles" class="ml-2" small>
                <v-icon>mdi-close</v-icon>
              </v-btn>
            </template>
          </v-text-field>
        </v-col>

        <v-col cols="12" md="4">
          <v-text-field
            v-model="dni"
            label="DNI del Firmante"
            prepend-icon="mdi-card-account-details"
            outlined
            dense
            maxlength="8"
            :disabled="isProcessing"
          ></v-text-field>
        </v-col>
      </v-row>

      <!-- Lista de Archivos -->
      <div v-if="files.length > 0" class="mt-4">
        <div class="d-flex align-center mb-2">
          <div class="text-h6">Archivos encontrados ({{ files.length }})</div>
          <v-spacer></v-spacer>
          <v-btn small text color="primary" @click="applyDefaultConfigToAll">
            Restablecer posiciones
          </v-btn>
        </div>

        <v-data-table
          :headers="headers"
          :items="files"
          :items-per-page="5"
          class="elevation-1"
          dense
        >
          <template v-slot:item.config="{ item }">
            <v-btn small color="primary" outlined @click="openVisualEditor(item)">
              <v-icon left small>mdi-pencil</v-icon>
              Editar Posición
            </v-btn>
            <span class="ml-2 text-caption grey--text">
              Pág: {{ item.page }} ({{ Math.round(item.x) }}, {{ Math.round(item.y) }})
            </span>
          </template>
          
          <template v-slot:item.status="{ item }">
             <v-icon v-if="item.status === 'pending'" color="grey">mdi-clock-outline</v-icon>
             <v-icon v-else-if="item.status === 'signed'" color="success">mdi-check-circle</v-icon>
             <v-icon v-else-if="item.status === 'error'" color="error">mdi-alert-circle</v-icon>
          </template>
        </v-data-table>
      </div>

      <!-- Progreso y Resultados -->
      <div v-if="result" class="mt-4">
        <v-alert
          :type="result.errorCount > 0 ? 'warning' : 'success'"
          border="left"
          colored-border
          elevation="2"
        >
          <div class="text-h6">Proceso Finalizado</div>
          <div>Total archivos: <strong>{{ result.totalFiles }}</strong></div>
          <div>Firmados correctamente: <strong>{{ result.signedCount }}</strong></div>
          <div>Errores: <strong>{{ result.errorCount }}</strong></div>
        </v-alert>
        
        <v-expansion-panels v-if="result.errors && result.errors.length > 0" class="mt-2">
          <v-expansion-panel>
            <v-expansion-panel-header color="error lighten-5">
              Ver detalles de errores
            </v-expansion-panel-header>
            <v-expansion-panel-content>
              <v-list dense>
                <v-list-item v-for="(err, i) in result.errors" :key="i">
                  <v-list-item-icon>
                    <v-icon color="error">mdi-alert-circle</v-icon>
                  </v-list-item-icon>
                  <v-list-item-content>
                    <v-list-item-title>{{ err }}</v-list-item-title>
                  </v-list-item-content>
                </v-list-item>
              </v-list>
            </v-expansion-panel-content>
          </v-expansion-panel>
        </v-expansion-panels>
      </div>

      <v-alert v-if="errorMessage" type="error" text class="mt-4">
        {{ errorMessage }}
      </v-alert>

    </v-card-text>

    <v-card-actions class="px-6 pb-6">
      <v-spacer></v-spacer>
      <v-btn
        color="primary"
        large
        :loading="isProcessing"
        :disabled="!canSign"
        @click="startBatchSigning"
      >
        <v-icon left>mdi-play</v-icon>
        Iniciar Firma Masiva
      </v-btn>
    </v-card-actions>

    <!-- Diálogo Editor Visual -->
    <v-dialog v-model="editorDialog" fullscreen hide-overlay transition="dialog-bottom-transition">
      <v-card v-if="currentEditingFile">
        <v-toolbar dark color="primary">
          <v-btn icon dark @click="closeVisualEditor">
            <v-icon>mdi-close</v-icon>
          </v-btn>
          <v-toolbar-title>Posicionar Firma: {{ currentEditingFile.name }}</v-toolbar-title>
          <v-spacer></v-spacer>
          <v-toolbar-items>
            <v-btn dark text @click="saveVisualPosition">
              Guardar Posición
            </v-btn>
          </v-toolbar-items>
        </v-toolbar>
        
        <v-card-text class="pa-0" style="height: calc(100vh - 64px); overflow: auto; background: #f5f5f5;">
           <div class="d-flex justify-center py-4">
              <!-- Controles de página -->
              <v-card outlined class="d-flex align-center pa-2 mr-4" style="position: sticky; top: 10px; z-index: 5;">
                 <v-btn icon small @click="prevPage" :disabled="currentPage <= 1">
                   <v-icon>mdi-chevron-left</v-icon>
                 </v-btn>
                 <span class="mx-2">Página {{ currentPage }} de {{ totalPages }}</span>
                 <v-btn icon small @click="nextPage" :disabled="currentPage >= totalPages">
                   <v-icon>mdi-chevron-right</v-icon>
                 </v-btn>
              </v-card>
           </div>

           <div class="d-flex justify-center pb-10">
             <div 
               ref="pdfContainer" 
               class="pdf-container elevation-4" 
               style="position: relative; display: inline-block;"
               @mousemove="onMouseMove"
               @mouseup="onMouseUp"
               @mouseleave="onMouseUp"
             >
                <canvas ref="pdfCanvas"></canvas>
                
                <!-- Recuadro de firma draggable -->
                <div
                  v-if="signatureBox.page === currentPage"
                  class="signature-box"
                  :style="signatureBoxStyle"
                  @mousedown="onMouseDown"
                >
                   <div class="signature-label">Firma Digital</div>
                   <div class="signature-handle">
                     <v-icon small color="white">mdi-cursor-move</v-icon>
                   </div>
                </div>
             </div>
           </div>
        </v-card-text>
      </v-card>
    </v-dialog>

  </v-card>
</template>

<script>
import * as pdfjsLib from 'pdfjs-dist/legacy/build/pdf';
// Configurar worker de PDF.js
pdfjsLib.GlobalWorkerOptions.workerSrc = `//cdnjs.cloudflare.com/ajax/libs/pdf.js/2.16.105/pdf.worker.min.js`;

export default {
  name: 'BatchSignatureDNIe',
  data() {
    return {
      folderPath: '',
      dni: '',
      isProcessing: false,
      errorMessage: '',
      result: null,
      files: [],
      headers: [
        { text: 'Archivo', value: 'name' },
        { text: 'Configuración', value: 'config', sortable: false },
        { text: 'Estado', value: 'status', width: '100px' },
      ],
      
      // Editor Visual
      editorDialog: false,
      currentEditingFile: null,
      pdfDoc: null,
      currentPage: 1,
      totalPages: 0,
      renderTask: null,
      
      // Firma draggable
      signatureBox: {
        x: 50,
        y: 50,
        width: 200,
        height: 70,
        page: 1
      },
      isDragging: false,
      dragStartX: 0,
      dragStartY: 0,
      
      // Configuración por defecto global
      defaultConfig: {
        page: 1,
        x: 50,
        y: 50,
        width: 200,
        height: 70,
        visible: true
      }
    };
  },
  computed: {
    canSign() {
      return this.files.length > 0 && this.dni && this.dni.trim().length >= 8;
    },
    signatureBoxStyle() {
      return {
        left: `${this.signatureBox.x}px`,
        top: `${this.signatureBox.y}px`,
        width: `${this.signatureBox.width}px`,
        height: `${this.signatureBox.height}px`,
        position: 'absolute',
        border: '2px dashed #D32F2F',
        backgroundColor: 'rgba(211, 47, 47, 0.1)',
        cursor: this.isDragging ? 'grabbing' : 'grab',
        zIndex: 10
      };
    }
  },
  methods: {
    async ensureDniHostRunning() {
      const controller = new AbortController();
      const timeout = setTimeout(() => controller.abort(), 1500);

      try {
        const res = await fetch('http://127.0.0.1:8733/ping', {
          method: 'GET',
          signal: controller.signal,
        });
        clearTimeout(timeout);
        return res && res.ok;
      } catch (e) {
        clearTimeout(timeout);
        return false;
      }
    },

    async loadFiles() {
      this.errorMessage = '';
      this.isProcessing = true;
      try {
        const hostOk = await this.ensureDniHostRunning();
        if (!hostOk) throw new Error("No se detectó el componente de firma local.");

        const response = await fetch('http://127.0.0.1:8733/list-files', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ folderPath: this.folderPath })
        });

        if (!response.ok) throw new Error("Error al listar archivos.");

        const fileList = await response.json();
        if (fileList.error) throw new Error(fileList.error);

        this.files = fileList.map(f => ({
          name: f.name,
          path: f.path,
          status: 'pending',
          // Configuración individual inicializada con valores por defecto
          page: this.defaultConfig.page,
          x: this.defaultConfig.x,
          y: this.defaultConfig.y,
          width: this.defaultConfig.width,
          height: this.defaultConfig.height,
          visible: this.defaultConfig.visible
        }));

        if (this.files.length === 0) {
          this.errorMessage = "No se encontraron archivos PDF en la carpeta (o ya están firmados).";
        }

      } catch (err) {
        this.errorMessage = err.message;
      } finally {
        this.isProcessing = false;
      }
    },

    resetFiles() {
      this.files = [];
      this.result = null;
      this.errorMessage = '';
    },
    
    applyDefaultConfigToAll() {
       this.files.forEach(f => {
          f.page = this.defaultConfig.page;
          f.x = this.defaultConfig.x;
          f.y = this.defaultConfig.y;
          f.width = this.defaultConfig.width;
          f.height = this.defaultConfig.height;
          f.visible = this.defaultConfig.visible;
       });
    },

    // --- EDITOR VISUAL ---
    async openVisualEditor(item) {
      this.currentEditingFile = item;
      this.signatureBox = {
        x: item.x, // Estas coordenadas son visuales (canvas), luego se convertirán a PDF
        y: item.y,
        width: item.width,
        height: item.height,
        page: item.page
      };
      
      this.editorDialog = true;
      
      // Cargar PDF desde el host local
      try {
        const response = await fetch('http://127.0.0.1:8733/get-file', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ path: item.path })
        });
        
        if (!response.ok) throw new Error("No se pudo cargar el archivo PDF.");
        
        const blob = await response.blob();
        const arrayBuffer = await blob.arrayBuffer();
        
        const loadingTask = pdfjsLib.getDocument({ data: arrayBuffer });
        this.pdfDoc = await loadingTask.promise;
        this.totalPages = this.pdfDoc.numPages;
        
        // Si la página guardada es mayor al total, ajustar
        if (this.signatureBox.page > this.totalPages) this.signatureBox.page = 1;
        this.currentPage = this.signatureBox.page;
        
        await this.renderCurrentPage();
        
        // Ajustar coordenadas visuales si es necesario (aquí asumimos que x,y guardados son visuales para simplificar, 
        // pero idealmente deberíamos convertir de PDF points a Canvas pixels. 
        // Para este ejemplo, asumiremos que el usuario ajusta visualmente y guardamos esas coordenadas relativas o absolutas).
        // NOTA: En el backend se espera coordenadas PDF (bottom-left origin). 
        // Aquí trabajaremos en coordenadas visuales (top-left) y convertiremos al guardar.
        
      } catch (err) {
        console.error(err);
        this.errorMessage = "Error cargando PDF para visualización: " + err.message;
        this.editorDialog = false;
      }
    },
    
    closeVisualEditor() {
      this.editorDialog = false;
      this.currentEditingFile = null;
      this.pdfDoc = null;
    },
    
    async renderCurrentPage() {
      if (!this.pdfDoc) return;
      
      const canvas = this.$refs.pdfCanvas;
      const ctx = canvas.getContext('2d');
      
      // Cancelar render anterior si existe
      if (this.renderTask) {
        try { this.renderTask.cancel(); } catch(e) {}
      }
      
      const page = await this.pdfDoc.getPage(this.currentPage);
      const viewport = page.getViewport({ scale: 1.5 }); // Escala fija para mejor calidad
      
      canvas.width = viewport.width;
      canvas.height = viewport.height;
      
      const renderContext = {
        canvasContext: ctx,
        viewport: viewport
      };
      
      this.renderTask = page.render(renderContext);
      await this.renderTask.promise;
      
      // Si es la primera vez que abrimos y las coordenadas vienen del backend (PDF points),
      // deberíamos convertirlas a visuales. 
      // Pero como estamos en un flujo de edición, asumiremos que el usuario posiciona visualmente.
      // Al guardar, convertiremos de Visual (Top-Left) a PDF (Bottom-Left).
    },
    
    async prevPage() {
      if (this.currentPage > 1) {
        this.currentPage--;
        await this.renderCurrentPage();
      }
    },
    
    async nextPage() {
      if (this.currentPage < this.totalPages) {
        this.currentPage++;
        await this.renderCurrentPage();
      }
    },
    
    onMouseDown(event) {
      this.isDragging = true;
      const container = this.$refs.pdfContainer;
      const rect = container.getBoundingClientRect();
      
      this.dragStartX = event.clientX - rect.left - this.signatureBox.x;
      this.dragStartY = event.clientY - rect.top - this.signatureBox.y;
      
      event.preventDefault();
    },
    
    onMouseMove(event) {
      if (!this.isDragging) return;
      
      const container = this.$refs.pdfContainer;
      const rect = container.getBoundingClientRect();
      const canvas = this.$refs.pdfCanvas;
      
      let newX = event.clientX - rect.left - this.dragStartX;
      let newY = event.clientY - rect.top - this.dragStartY;
      
      // Límites
      newX = Math.max(0, Math.min(newX, canvas.width - this.signatureBox.width));
      newY = Math.max(0, Math.min(newY, canvas.height - this.signatureBox.height));
      
      this.signatureBox.x = newX;
      this.signatureBox.y = newY;
    },
    
    onMouseUp() {
      this.isDragging = false;
    },
    
    async saveVisualPosition() {
      if (!this.currentEditingFile || !this.pdfDoc) return;
      
      // Convertir coordenadas visuales (Top-Left) a PDF (Bottom-Left)
      // Necesitamos la altura de la página actual
      const page = await this.pdfDoc.getPage(this.currentPage);
      const viewport = page.getViewport({ scale: 1.5 }); // Misma escala usada en render
      
      // Factor de escala para volver a puntos PDF (72 DPI)
      // viewport.width es en pixels escalados. page.view es [x, y, w, h] en puntos.
      // scale = viewport.width / page.view[2]
      const pdfHeight = page.view[3]; // Altura original en puntos
      const scaleFactor = viewport.height / pdfHeight;
      
      // Coordenadas visuales
      const visualX = this.signatureBox.x;
      const visualY = this.signatureBox.y;
      const visualH = this.signatureBox.height;
      const visualW = this.signatureBox.width;
      
      // Convertir a puntos PDF
      // X es directo (escalado)
      const pdfX = visualX / scaleFactor;
      const pdfW = visualW / scaleFactor;
      const pdfH = visualH / scaleFactor;
      
      // Y en PDF es desde abajo. Visual Y es desde arriba.
      // PDF_Y = PDF_Height - (Visual_Y / Scale) - PDF_H
      const pdfY = pdfHeight - (visualY / scaleFactor) - pdfH;
      
      // Guardar en el objeto archivo
      this.currentEditingFile.page = this.currentPage;
      this.currentEditingFile.x = pdfX;
      this.currentEditingFile.y = pdfY;
      this.currentEditingFile.width = pdfW;
      this.currentEditingFile.height = pdfH;
      
      this.closeVisualEditor();
    },

    async startBatchSigning() {
      this.errorMessage = '';
      this.result = null;
      this.isProcessing = true;

      try {
        const hostOk = await this.ensureDniHostRunning();
        if (!hostOk) throw new Error("No se detectó el componente de firma local.");

        // Preparar payload
        const payload = {
          Dni: this.dni,
          Files: this.files.map(f => ({
            FilePath: f.path,
            Visible: f.visible,
            SignatureConfig: {
              Page: f.page,
              X: f.x,
              Y: f.y,
              Width: f.width,
              Height: f.height
            }
          }))
        };

        const response = await fetch('http://127.0.0.1:8733/sign-batch', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify(payload)
        });

        if (!response.ok) {
          const errorText = await response.text();
          let errorMsg = errorText;
          try {
             const jsonErr = JSON.parse(errorText);
             if (jsonErr.error) errorMsg = jsonErr.error;
          } catch(e) { /* ignore */ }
          throw new Error(errorMsg || "Error en el proceso de firma masiva.");
        }

        this.result = await response.json();
        
        this.files.forEach(f => f.status = 'signed'); // Optimista
        
        if (this.result.errors && this.result.errors.length > 0) {
           this.result.errors.forEach(errStr => {
              const found = this.files.find(f => errStr.includes(f.name));
              if (found) found.status = 'error';
           });
        }

      } catch (err) {
        this.errorMessage = err.message;
      } finally {
        this.isProcessing = false;
      }
    }
  }
};
</script>

<style scoped>
.pdf-container {
  border: 1px solid #ccc;
  background-color: #525659;
}
.signature-box {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  user-select: none;
}
.signature-label {
  font-size: 10px;
  color: #D32F2F;
  font-weight: bold;
  text-align: center;
  pointer-events: none;
}
.signature-handle {
  background: #D32F2F;
  border-radius: 50%;
  padding: 2px;
  margin-top: 2px;
  pointer-events: none;
}
</style>
