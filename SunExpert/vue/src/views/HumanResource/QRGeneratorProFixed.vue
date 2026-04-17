<template>
  <div class="qr-generator">
    <!-- Header -->
    <div class="header">
      <div class="header-content">
        <v-icon size="32" color="primary">mdi-qrcode-scan</v-icon>
        <div>
          <h1 class="title">QR Generator</h1>
          <p class="subtitle">Genera códigos QR de forma sencilla</p>
        </div>
      </div>
    </div>

    <!-- Contenido principal -->
    <v-container class="main-container">
      <v-row justify="center">
        <v-col cols="12" lg="10">
          <v-card class="main-card" flat>
            <v-card-text class="pa-6">
              <v-row>
                <!-- Panel de entrada -->
                <v-col cols="12" md="6">
                  <div class="section-header">
                    <h2>Contenido</h2>
                    <p>Selecciona el tipo de contenido y completa los datos</p>
                  </div>

                  <!-- Tabs para tipos de contenido -->
                  <v-tabs v-model="activeTab" color="primary" class="mb-4">
                    <v-tab href="#text">
                      <v-icon small class="mr-1">mdi-text</v-icon>
                      Texto
                    </v-tab>
                    <v-tab href="#url">
                      <v-icon small class="mr-1">mdi-link</v-icon>
                      URL
                    </v-tab>
                    <v-tab href="#contact">
                      <v-icon small class="mr-1">mdi-account-card</v-icon>
                      Contacto
                    </v-tab>
                    <v-tab href="#wifi">
                      <v-icon small class="mr-1">mdi-wifi</v-icon>
                      WiFi
                    </v-tab>
                  </v-tabs>

                  <!-- Contenido de tabs -->
                  <v-tabs-items v-model="activeTab">
                    <!-- Texto -->
                    <v-tab-item value="text">
                      <s-textarea
                        v-model="textInput"
                        label="Texto"
                        placeholder="Escribe cualquier texto..."
                        :rows="4"
                        counter
                        class="mb-4"
                      />
                    </v-tab-item>

                    <!-- URL -->
                    <v-tab-item value="url">
                      <s-text
                        v-model="urlInput"
                        label="URL"
                        placeholder="https://ejemplo.com"
                        prepend-inner-icon="mdi-link"
                        class="mb-4"
                      />
                    </v-tab-item>

                    <!-- Contacto -->
                    <v-tab-item value="contact">
                      <v-row>
                        <v-col cols="12">
                          <s-text
                            v-model="contactFirstName"
                            label="Nombres"
                            prepend-inner-icon="mdi-account"
                          />
                        </v-col>
                        <v-col cols="12">
                          <s-text
                            v-model="contactLastName"
                            label="Apellidos"
                            prepend-inner-icon="mdi-account-outline"
                          />
                        </v-col>
                        <v-col cols="12">
                          <s-text
                            v-model="contactPhone"
                            label="Teléfono"
                            prepend-inner-icon="mdi-phone"
                          />
                        </v-col>
                        <v-col cols="12">
                          <s-text
                            v-model="contactEmail"
                            label="Email"
                            type="email"
                            prepend-inner-icon="mdi-email"
                          />
                        </v-col>
                        <v-col cols="12" sm="6">
                          <s-text
                            v-model="contactOrg"
                            label="Organización"
                            prepend-inner-icon="mdi-domain"
                          />
                        </v-col>
                        <v-col cols="12" sm="6">
                          <s-text
                            v-model="contactCargo"
                            label="Cargo"
                            prepend-inner-icon="mdi-badge-account"
                          />
                        </v-col>
                      </v-row>
                    </v-tab-item>

                    <!-- WiFi -->
                    <v-tab-item value="wifi">
                      <v-row>
                        <v-col cols="12">
                          <s-text
                            v-model="wifiSSID"
                            label="Nombre de la red (SSID)"
                            prepend-inner-icon="mdi-wifi"
                          />
                        </v-col>
                        <v-col cols="12" sm="6">
                          <s-text
                            v-model="wifiPassword"
                            label="Contraseña"
                            :type="showPassword ? 'text' : 'password'"
                            prepend-inner-icon="mdi-lock"
                            :append-icon="showPassword ? 'mdi-eye' : 'mdi-eye-off'"
                            @click:append="showPassword = !showPassword"
                          />
                        </v-col>
                        <v-col cols="12" sm="6">
                          <s-select
                            v-model="wifiSecurity"
                            label="Seguridad"
                            :items="wifiSecurityOptions"
                            outlined
                            dense
                            prepend-inner-icon="mdi-shield-check"
                          />
                        </v-col>
                      </v-row>
                    </v-tab-item>
                  </v-tabs-items>

                  <!-- Configuración QR -->
                  <v-expansion-panels flat class="mt-4">
                    <v-expansion-panel>
                      <v-expansion-panel-header class="px-0">
                        <span class="text-body-2 font-weight-medium">
                          <v-icon small class="mr-2">mdi-tune</v-icon>
                          Configuración
                        </span>
                      </v-expansion-panel-header>
                      <v-expansion-panel-content class="px-0">
                        <v-row>
                          <v-col cols="12" sm="6">
                            <div class="mb-2">
                              <span class="text-caption">Tamaño: {{ qrSize }}px</span>
                            </div>
                            <v-slider
                              v-model="qrSize"
                              :min="200"
                              :max="400"
                              :step="50"
                              color="primary"
                              hide-details
                            />
                          </v-col>
                          <v-col cols="12" sm="6">
                            <s-select
                              v-model="errorLevel"
                              label="Corrección de errores"
                              :items="errorLevels"
                              outlined
                              dense
                              hide-details
                            />
                          </v-col>
                        </v-row>
                      </v-expansion-panel-content>
                    </v-expansion-panel>
                  </v-expansion-panels>

                  <!-- Botones de acción -->
                  <div class="mt-6">
                    <v-btn
                      @click="generateQR"
                      color="primary"
                      :disabled="!canGenerate"
                      :loading="isGenerating"
                      class="mr-3"
                      depressed
                    >
                      <v-icon left small>mdi-qrcode</v-icon>
                      Generar QR
                    </v-btn>
                    <v-btn
                      @click="clearAll"
                      outlined
                      color="grey"
                      depressed
                    >
                      <v-icon left small>mdi-refresh</v-icon>
                      Limpiar
                    </v-btn>
                  </div>
                </v-col>

                <!-- Panel de resultado -->
                <v-col cols="12" md="6">
                  <div class="section-header">
                    <h2>Código QR</h2>
                    <p>Tu código QR generado</p>
                  </div>

                  <!-- Estado vacío -->
                  <div v-if="!qrData" class="empty-state">
                    <v-icon size="80" color="grey lighten-1">mdi-qrcode-scan</v-icon>
                    <p class="text-grey mt-3 mb-0">Completa los datos y genera tu QR</p>
                  </div>

                  <!-- QR generado -->
                  <div v-else class="qr-result">
                    <div class="qr-container">
                      <qrcode-vue
                        :value="qrData"
                        :size="qrSize"
                        :level="errorLevel"
                        render-as="svg"
                        class="qr-code"
                        ref="qrComponent"
                      />
                    </div>

                    <!-- Info del QR -->
                    <v-card class="info-card mt-4" outlined>
                      <v-card-text class="py-3">
                        <div class="d-flex align-center">
                          <v-icon color="success" small class="mr-2">mdi-check-circle</v-icon>
                          <span class="text-body-2">{{ contentTypeLabel }} generado</span>
                        </div>
                        <div class="text-caption text--secondary mt-1">
                          {{ qrSize }}px • {{ generationTime }}
                        </div>
                      </v-card-text>
                    </v-card>

                    <!-- Botones de descarga -->
                    <div class="download-section mt-4">
                      <v-btn
                        @click="downloadSVG"
                        color="primary"
                        outlined
                        block
                        class="mb-2"
                        depressed
                      >
                        <v-icon left small>mdi-download</v-icon>
                        Descargar SVG
                      </v-btn>
                      <v-btn
                        @click="downloadPNG"
                        color="primary"
                        outlined
                        block
                        depressed
                      >
                        <v-icon left small>mdi-download</v-icon>
                        Descargar PNG
                      </v-btn>
                    </div>
                  </div>
                </v-col>
              </v-row>
            </v-card-text>
          </v-card>
        </v-col>
      </v-row>
    </v-container>

    <!-- Snackbar para notificaciones -->
    <v-snackbar
      v-model="snackbar.show"
      :color="snackbar.color"
      :timeout="3000"
      bottom
    >
      {{ snackbar.message }}
      <template v-slot:action="{ attrs }">
        <v-btn
          text
          v-bind="attrs"
          @click="snackbar.show = false"
        >
          Cerrar
        </v-btn>
      </template>
    </v-snackbar>
  </div>
</template>

<script>
import QrcodeVue from 'qrcode.vue';

export default {
  name: 'QRGenerator',
  components: {
    QrcodeVue
  },
  data() {
    return {
      activeTab: 'text',
      isGenerating: false,
      showPassword: false,
      qrData: '',
      generationTime: '',
      contentTypeLabel: '',
      
      // Inputs
      textInput: '',
      urlInput: '',
      contactFirstName: '',
      contactLastName: '',
      contactPhone: '',
      contactEmail: '',
      contactOrg: '',
      contactCargo: '',
      wifiSSID: '',
      wifiPassword: '',
      wifiSecurity: 'WPA',
      
      // Configuración QR
      qrSize: 300,
      errorLevel: 'Q',
      
      // Opciones
      errorLevels: [
        { text: 'Bajo (L)', value: 'L' },
        { text: 'Medio (M)', value: 'M' },
        { text: 'Alto (Q)', value: 'Q' },
        { text: 'Muy Alto (H)', value: 'H' }
      ],
      
      wifiSecurityOptions: [
        { text: 'Abierta', value: 'nopass' },
        { text: 'WEP', value: 'WEP' },
        { text: 'WPA/WPA2', value: 'WPA' },
        { text: 'WPA3', value: 'WPA3' }
      ],

      // Snackbar
      snackbar: {
        show: false,
        message: '',
        color: 'success'
      }
    }
  },
  
  computed: {
    canGenerate() {
      switch (this.activeTab) {
        case 'text':
          return this.textInput?.trim().length > 0;
        case 'url':
          return this.urlInput?.trim().length > 0;
        case 'contact':
          return this.contactFirstName || this.contactLastName || this.contactPhone || this.contactEmail;
        case 'wifi':
          return this.wifiSSID?.trim().length > 0;
        default:
          return false;
      }
    }
  },
  
  methods: {
    generateQR() {
      if (!this.canGenerate) {
        this.showMessage('Por favor completa los datos requeridos', 'warning');
        return;
      }
      
      this.isGenerating = true;
      
      try {
        let content = '';
        let typeLabel = '';
        
        switch (this.activeTab) {
          case 'text':
            content = this.textInput.trim();
            typeLabel = 'Texto';
            break;
            
          case 'url':
            content = this.urlInput.trim();
            typeLabel = 'URL';
            break;
            
          case 'contact':
            content = this.generateVCard();
            typeLabel = 'Contacto';
            break;
            
          case 'wifi':
            content = this.generateWiFiQR();
            typeLabel = 'WiFi';
            break;
        }
        
        this.qrData = content;
        this.contentTypeLabel = typeLabel;
        this.generationTime = new Date().toLocaleTimeString('es-ES', {
          hour: '2-digit',
          minute: '2-digit'
        });
        
        this.showMessage('Código QR generado correctamente', 'success');
        
      } catch (error) {
        console.error('Error al generar QR:', error);
        this.showMessage('Error al generar el código QR', 'error');
      } finally {
        this.isGenerating = false;
      }
    },
    
    generateVCard() {
      // Construir nombre completo
      const fullName = `${this.contactFirstName || ''} ${this.contactLastName || ''}`.trim();

      const vcard = [
        'BEGIN:VCARD',
        'VERSION:3.0',
        `N:${this.contactLastName || ''};${this.contactFirstName || ''};;;`, // Apellido;Nombre;otros
        `FN:${fullName}`,                           // Nombre completo
        `ORG:${this.contactOrg || ''}`,             // Organización
        `TITLE:${this.contactCargo || ''}`,         // Cargo
        `TEL;TYPE=CELL:${this.contactPhone || ''}`, // Teléfono
        `EMAIL;TYPE=INTERNET:${this.contactEmail || ''}`, // Email
        'END:VCARD'
      ].join('\n');

      return vcard;
    },
    
    generateWiFiQR() {
      return `WIFI:T:${this.wifiSecurity};S:${this.wifiSSID};P:${this.wifiPassword || ''};;`;
    },
    
    downloadSVG() {
      if (!this.qrData) return;
      
      try {
        const qrElement = this.$refs.qrComponent?.$el?.querySelector('svg');
        if (!qrElement) {
          throw new Error('No se encontró el código QR');
        }
        
        const svgData = new XMLSerializer().serializeToString(qrElement);
        const svgBlob = new Blob([svgData], { type: 'image/svg+xml;charset=utf-8' });
        
        this.downloadFile(svgBlob, 'qr-code.svg');
        this.showMessage('QR descargado en formato SVG', 'success');
        
      } catch (error) {
        console.error('Error al descargar SVG:', error);
        this.showMessage('Error al descargar el archivo', 'error');
      }
    },
    
    downloadPNG() {
      if (!this.qrData) return;
      
      try {
        const qrElement = this.$refs.qrComponent?.$el?.querySelector('svg');
        if (!qrElement) {
          throw new Error('No se encontró el código QR');
        }
        
        const canvas = document.createElement('canvas');
        const ctx = canvas.getContext('2d');
        const img = new Image();
        
        const svgData = new XMLSerializer().serializeToString(qrElement);
        const svgBlob = new Blob([svgData], { type: 'image/svg+xml;charset=utf-8' });
        const svgUrl = URL.createObjectURL(svgBlob);
        
        img.onload = () => {
          const padding = 20;
          canvas.width = this.qrSize + padding * 2;
          canvas.height = this.qrSize + padding * 2;
          
          // Fondo blanco
          ctx.fillStyle = '#FFFFFF';
          ctx.fillRect(0, 0, canvas.width, canvas.height);
          
          // Dibujar QR centrado
          ctx.drawImage(img, padding, padding, this.qrSize, this.qrSize);
          
          // Convertir a PNG y descargar
          canvas.toBlob((blob) => {
            this.downloadFile(blob, 'qr-code.png');
            this.showMessage('QR descargado en formato PNG', 'success');
          }, 'image/png');
          
          URL.revokeObjectURL(svgUrl);
        };
        
        img.onerror = () => {
          URL.revokeObjectURL(svgUrl);
          this.showMessage('Error al procesar la imagen', 'error');
        };
        
        img.src = svgUrl;
        
      } catch (error) {
        console.error('Error al descargar PNG:', error);
        this.showMessage('Error al descargar el archivo', 'error');
      }
    },
    
    downloadFile(blob, filename) {
      const url = URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = filename;
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      URL.revokeObjectURL(url);
    },
    
    clearAll() {
      // Limpiar inputs
      this.textInput = '';
      this.urlInput = '';
      this.contactFirstName = '';
      this.contactLastName = '';
      this.contactPhone = '';
      this.contactEmail = '';
      this.contactOrg = '';
      this.contactCargo = '';
      this.wifiSSID = '';
      this.wifiPassword = '';
      this.wifiSecurity = 'WPA';
      
      // Limpiar resultado
      this.qrData = '';
      this.generationTime = '';
      this.contentTypeLabel = '';
      
      this.showMessage('Formulario limpiado', 'info');
    },
    
    showMessage(message, color = 'success') {
      this.snackbar = {
        show: true,
        message,
        color
      };
    }
  }
}
</script>

<style scoped>
.qr-generator {
  min-height: 100vh;
  background-color: #fafafa;
}

.header {
  background: white;
  border-bottom: 1px solid #e0e0e0;
  padding: 1.5rem 0;
}

.header-content {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 1rem;
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 1rem;
}

.title {
  font-size: 1.75rem;
  font-weight: 600;
  color: #1976d2;
  margin: 0;
}

.subtitle {
  color: #666;
  margin: 0;
  font-size: 0.9rem;
}

.main-container {
  padding: 2rem 0;
}

.main-card {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
}

.section-header {
  text-align: center;
  margin-bottom: 2rem;
}

.section-header h2 {
  font-size: 1.25rem;
  font-weight: 600;
  color: #333;
  margin: 0 0 0.5rem 0;
}

.section-header p {
  color: #666;
  margin: 0;
  font-size: 0.9rem;
}

.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 3rem 1rem;
  text-align: center;
}

.qr-container {
  display: flex;
  justify-content: center;
  padding: 2rem;
  background: #f8f9fa;
  border-radius: 12px;
  border: 2px dashed #e0e0e0;
}

.qr-code {
  background: white;
  padding: 1rem;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
}

.info-card {
  border-color: #e8f5e8 !important;
  background-color: #f9fff9;
}

.download-section .v-btn {
  text-transform: none;
  font-weight: 500;
}

/* Responsive */
@media (max-width: 960px) {
  .header-content {
    flex-direction: column;
    text-align: center;
  }
  
  .main-card .v-card-text {
    padding: 1.5rem;
  }
}

/* Tabs personalizados */
.v-tab {
  text-transform: none;
  font-weight: 500;
  min-width: auto;
}

.v-tabs >>> .v-slide-group__content {
  justify-content: center;
}

/* Expansion panels limpios */
.v-expansion-panel::before {
  box-shadow: none;
}

.v-expansion-panel-header {
  padding: 0 0 0 0;
  min-height: auto;
}

/* Botones con estilo consistente */
.v-btn {
  text-transform: none;
  font-weight: 500;
}
</style>