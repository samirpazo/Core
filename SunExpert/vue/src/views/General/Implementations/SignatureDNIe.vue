<template>
    <v-card elevation="2" class="mx-auto">
      <v-card-title class="text-h5 font-weight-light">
        <v-icon left color="primary">mdi-file-sign</v-icon>
        Firma Digital con DNIe
      </v-card-title>

      <v-divider></v-divider>

      <v-card-text class="pt-6">
        <!-- Upload file -->
        <v-file-input
          v-model="selectedFile"
          label="Seleccione un PDF a firmar"
          accept="application/pdf"
          prepend-icon="mdi-file-pdf-box"
          outlined
          dense
          show-size
          @change="onFileChange"
          :disabled="isSigning"
        ></v-file-input>

        <!-- DNI input -->
        <v-text-field
          v-model="dni"
          label="DNI (opcional)"
          hint="Para seleccionar automáticamente el certificado"
          persistent-hint
          outlined
          dense
          maxlength="12"
          prepend-icon="mdi-card-account-details"
          :disabled="isSigning"
          class="mt-4"
        ></v-text-field>

        <!-- Página a firmar -->
        <v-text-field
          v-model.number="page"
          type="number"
          min="1"
          label="Página a firmar"
          hint="Número de página donde se colocará la firma"
          persistent-hint
          outlined
          dense
          prepend-icon="mdi-file-document-outline"
          :disabled="isSigning"
          class="mt-4"
        ></v-text-field>

        <!-- Vista previa simple del PDF -->
        <div v-if="pdfUrl" class="mt-4">
          <div class="text-subtitle-2 mb-2">Vista previa (primera página):</div>
          <iframe :src="pdfUrl" class="signature-dnie__iframe"></iframe>
        </div>

        <!-- Status message -->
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

      <v-card-actions class="px-6 pb-6">
        <v-spacer></v-spacer>
        <v-btn
          color="primary"
          :disabled="!selectedFile || isSigning"
          :loading="isSigning"
          @click="signDocument"
          large
        >
          <v-icon left>mdi-draw-pen</v-icon>
          {{ isSigning ? 'Firmando…' : 'Firmar con DNIe' }}
        </v-btn>
      </v-card-actions>
    </v-card>
</template>

<script>
export default {
  name: 'SignatureDNIe',
  data() {
    return {
      selectedFile: null,
      isSigning: false,
      message: '',
      dni: '',
      page: 1,
      pdfUrl: null,
      alertType: 'info'
    };
  },
  methods: {
    onFileChange() {
      this.message = '';

      if (this.pdfUrl) {
        window.URL.revokeObjectURL(this.pdfUrl);
        this.pdfUrl = null;
      }
      if (this.selectedFile) {
        this.pdfUrl = window.URL.createObjectURL(this.selectedFile);
      }
    },

    async signDocument() {
      if (!this.selectedFile) {
        this.message = 'Seleccione un archivo PDF primero.';
        this.alertType = 'warning';
        return;
      }

      try {
        this.isSigning = true;
        this.message = 'Enviando PDF al componente local de firma…';
        this.alertType = 'info';

        const arrayBuffer = await this.selectedFile.arrayBuffer();

        const params = new URLSearchParams();
        if (this.dni && this.dni.trim() !== '') {
          params.append('dni', this.dni.trim());
        }
        if (this.page && this.page > 0) {
          params.append('page', this.page.toString());
        }
        const query = params.toString();
        const url = 'http://127.0.0.1:8733/sign-pdf' + (query ? '?' + query : '');

        const response = await fetch(url, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/pdf'
          },
          body: arrayBuffer
        });

        if (!response.ok) {
          const errorText = await response.text();
          throw new Error(errorText || 'Error al firmar con el componente local');
        }

        const signedBuffer = await response.arrayBuffer();
        const signedBlob = new Blob([signedBuffer], { type: 'application/pdf' });

        const urlresponse = window.URL.createObjectURL(signedBlob);
        const a = document.createElement('a');
        const baseName = this.selectedFile.name.replace(/\.pdf$/i, '');
        a.href = urlresponse;
        a.download = baseName + '_signed.pdf';
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        window.URL.revokeObjectURL(urlresponse);

        this.message = 'Firma generada correctamente. Se descargó el archivo firmado.';
        this.alertType = 'success';
      } catch (err) {
        console.error(err);
        this.message = 'Error al firmar: ' + (err && err.message ? err.message : err);
        this.alertType = 'error';
      } finally {
        this.isSigning = false;
      }
    }
  }
};
</script>

<style scoped>
.signature-dnie {
  padding: 24px;
  /* min-height: 100vh; */
  display: flex;
  align-items: center;
}

.signature-dnie__iframe {
  width: 100%;
  height: 400px;
  border: 1px solid #ddd;
}
</style>