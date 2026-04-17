<template>
  <v-container class="aptitud-medica pa-0" fluid>
    <v-card outlined class="pa-4 card-shadow">
      <div class="status-bar" :style="{ backgroundColor: statusColor }"></div>

      <!-- ENCABEZADO -->
      <!-- <v-row no-gutters>
        <v-col cols="8">
          <div class="title-doc">APTITUD MÉDICA</div>
        </v-col>
        <v-col cols="4" class="text-right small-text">
          <div>CÓDIGO: SIG-ST-SO-FR-027</div>
          <div>VERSIÓN: 02</div>
          <div>Fecha de verificación: 28/09/2020</div>
          <div>Última revisión: 14/07/2025</div>
          <div>Páginas: 1 de 1</div>
        </v-col>
      </v-row> -->

      <v-divider class="my-2"></v-divider>

      <!-- NOMBRE -->
      <v-row>
        <v-col cols="12">
          <div class="label">Nombre y Apellidos:</div>
          <div>{{ item.NtpFullName }}</div>
        </v-col>
      </v-row>

      <!-- APTITUD -->
      <v-row class="mt-4">
        <v-col cols="12" sm="6">
          <v-checkbox disabled label="APTO" dense hide-details :input-value="item.MevStatus === 1" readonly class="mt-0" />
        </v-col>
        <v-col cols="12" sm="6">
          <v-checkbox disabled label="APTO CON RESTRICCIÓN" dense hide-details :input-value="item.MevStatus === 2" readonly class="mt-0" />
        </v-col>
        <v-col cols="12" sm="6">
          <v-checkbox disabled label="OBSERVADO" dense hide-details :input-value="item.MevStatus === 4" readonly class="mt-0" />
        </v-col>
        <v-col cols="12" sm="6">
          <v-checkbox disabled label="NO APTO" dense hide-details :input-value="item.MevStatus === 3" readonly class="mt-0" />
        </v-col>
        <v-col cols="8"></v-col>
      </v-row>

      <!-- FECHA -->
      <v-row class="mt-2">
        <v-col cols="12" sm="6">
          <div class="label">FECHA:</div>
          <div class="line">{{ $fun.formatDateView(item.MevDate) }}</div>
        </v-col>
      </v-row>

      <!-- INDICACIONES -->
      <v-row class="mt-4">
        <v-col cols="12">
          <div class="label">INDICACIONES:</div>
          <div class="mb-2 text-wrap" style="height: auto; min-height: 18px;">{{ item.MevIndications || '---' }}</div>
        </v-col>
      </v-row>

      <!-- FIRMA -->
      <v-row class="mt-2">
        <v-col cols="12" class="text-center">
          <div style="display: flex; align-items: flex-end; justify-content: center;">
             <v-img v-if="signatureImage" contain :src="signatureImage" max-width="200" style="height: 150px;"></v-img>
          </div>
          <div class="line mt-1"></div>
          <div class="text-center small-text mt-1">
            FIRMA Y SELLO DEL MÉDICO OCUPACIONAL
          </div>
          <div class="text-center small-text font-weight-bold">
            {{ item.DocName }}
          </div>
        </v-col>
      </v-row>

    </v-card>
  </v-container>
</template>

<script>
import GenUploadFiles from "@/services/General/GenUploadFiles";

export default {
  name: 'AptitudeCard',
  props: {
    item: {
      type: Object,
      required: true
    }
  },
  data() {
    return {
      signatureImage: null
    }
  },
  computed: {
    statusColor() {
      switch (this.item && this.item.MevStatus) {
        case 1: return '#2e7d32'; // APTO
        case 2: return '#ff8f00'; // APTO CON RESTRICCIÓN
        case 3: return '#c62828'; // NO APTO
        case 4: return '#1565c0'; // OBSERVADO
        default: return '#9e9e9e';
      }
    }
  },
  mounted() {
    this.loadSignature();
  },
  watch: {
    item: {
      handler() {
        this.loadSignature();
      },
      deep: true
    }
  },
  methods: {
    loadSignature() {
      if (this.item && this.item.DocName) {
         GenUploadFiles.getFile("routeSignatures", this.item.DocName, true)
          .then(base64 => {
            this.signatureImage = base64;
          })
          .catch(error => {
            console.error("Error al obtener imagen de firma:", error);
            this.signatureImage = null;
          });
      } else {
        this.signatureImage = null;
      }
    }
  }
}
</script>

<style scoped>
.aptitud-medica {
    max-width: 400px;
    max-height: 800px;
  font-family: Arial, Helvetica, sans-serif;
  color: #000;
}

.status-bar {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  height: 4px;
  border-top-left-radius: 4px;
  border-top-right-radius: 4px;
}

.card-shadow {
  box-shadow: 0 4px 8px rgba(0,0,0,0.1) !important;
  transition: transform 0.2s;
}

.card-shadow:hover {
  transform: translateY(-2px);
  box-shadow: 0 6px 12px rgba(0,0,0,0.15) !important;
}

.title-doc {
  font-weight: bold;
  font-size: 18px; /* Adjusted for card size */
}

.label {
  font-weight: bold;
  font-size: 12px;
  margin-bottom: 2px;
}

.line {
  border-bottom: 1px solid #000;
  min-height: 18px;
  font-size: 14px;
  padding-left: 4px;
}

.small-text {
  font-size: 10px;
  line-height: 1.2;
}

.text-wrap {
  white-space: pre-wrap;
}

/* Adjust checkbox density */
::v-deep .v-input--checkbox {
  margin-top: 0;
  padding-top: 0;
}
::v-deep .v-input--checkbox .v-label {
  font-size: 12px;
  color: #000;
}
</style>
