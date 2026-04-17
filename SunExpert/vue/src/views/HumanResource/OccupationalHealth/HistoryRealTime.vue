<template>
  <div class="aptitude-dashboard">
    <v-container fluid>
      <v-card class="mb-4">
        <v-card-title> Aptitud Médica </v-card-title>
        <v-card-text>
          <v-row dense>
            <v-col cols="12" sm="4">
              <s-select-area
                label="Area"
                v-model="filterAreId"
                full
                clearable
                noDefault
                @change="loadQueue"
              />
            </v-col>
            <v-col cols="12" sm="4">
              <s-select-definition
                label="Estado (Aptitud)"
                :def="1044"
                v-model="filterMevStatus"
                clearable
                outlined
                dense
                @change="loadQueue"
              />
            </v-col>
            <v-col cols="12" sm="4">
              <s-date
                label="Fecha"
                v-model="filterDate"
                outlined
                dense
                @change="loadQueue"
                clearable
              />
            </v-col>
            <!-- search -->
            <v-col cols="12" sm="12" md="12">
              <v-text-field
                v-model="filterSearch"
                label="Buscar"
                append-icon="mdi-magnify"
                outlined
                dense
                clearable
              />
            </v-col>
          </v-row>
        </v-card-text>
      </v-card>

      <v-row v-if="queueItems.length">
        <v-col
          v-for="item in pagedItems"
          :key="item.MevID"
          cols="12"
          sm="6"
          md="4"
        >
          <aptitude-card :item="item" />
          <v-btn
            small
            color="primary"
            class="mt-2"
            @click="openPdfDialog(item)"
          >
            <v-icon left>mdi-printer</v-icon> Imprimir PDF
          </v-btn>
        </v-col>
      </v-row>

      <v-card
        v-if="queueItems.length"
        class="mt-4 pa-3 d-flex align-center justify-space-between"
        outlined
      >
        <div class="grey--text text--darken-1 text-body-2">
          Mostrando {{ paginationFrom }} - {{ paginationTo }} de
          {{ queueItems.length }}
        </div>
        <div class="d-flex align-center">
          <v-select
            v-model="itemsPerPage"
            :items="itemsPerPageOptions"
            label="Por página"
            dense
            outlined
            hide-details
            style="max-width: 130px"
            class="mr-3"
          />
          <v-pagination
            v-model="currentPage"
            :length="totalPages"
            total-visible="7"
          />
        </div>
      </v-card>

      <v-card v-else class="pa-8 text-center">
        No hay historias pendientes en la cola.
      </v-card>

      <!-- Diálogo para PDF de Aptitud Médica -->
      <v-dialog v-model="pdfDialog" max-width="450px">
        <v-card>
          <aptitude-card-pdf
            v-if="selectedItemForPdf"
            :item="selectedItemForPdf"
            ref="pdfComponent"
          />
          <v-card-actions>
            <v-spacer />
            <v-btn color="primary" @click="printPdf"
              >Descargar/Imprimir PDF</v-btn
            >
            <v-btn text @click="pdfDialog = false">Cerrar</v-btn>
          </v-card-actions>
        </v-card>
      </v-dialog>
    </v-container>
  </div>
</template>

<script>
import HistoryRecordService from "@/services/HumanResource/HmnMedicalAptitudeService";
import AptitudeCard from "@/components/HumanResource/OccupationalHealth/AptitudeCard.vue";
import AptitudeCardPdf from "@/components/HumanResource/OccupationalHealth/AptitudeCardPdf.vue";
import medicalQueueSignalrMixin from "@/mixins/medicalQueueSignalrMixin";

export default {
  mixins: [
    medicalQueueSignalrMixin({
      groupName: "updateMedicalQueue",
      onMessage() {
        this.loadQueue();
      },
    }),
  ],
  components: {
    AptitudeCard,
    AptitudeCardPdf,
  },
  data() {
    return {
      queueItems: [],
      filterDate: this.$fun.getDate(),
      filterAreId: null,
      filterMevStatus: null,
      filterSearch: "",
      currentPage: 1,
      itemsPerPage: 9,
      itemsPerPageOptions: [6, 9, 12, 18],
      pdfDialog: false,
      selectedItemForPdf: null,
    };
  },
  computed: {
    totalPages() {
      if (!this.queueItems.length) return 1;
      return Math.max(1, Math.ceil(this.queueItems.length / this.itemsPerPage));
    },
    pagedItems() {
      const start = (this.currentPage - 1) * this.itemsPerPage;
      const end = start + this.itemsPerPage;
      return this.queueItems.slice(start, end);
    },
    paginationFrom() {
      if (!this.queueItems.length) return 0;
      return (this.currentPage - 1) * this.itemsPerPage + 1;
    },
    paginationTo() {
      if (!this.queueItems.length) return 0;
      return Math.min(
        this.currentPage * this.itemsPerPage,
        this.queueItems.length
      );
    },
  },
  watch: {
    filterDate() {
      this.loadQueue();
    },
    filterAreId() {
      this.loadQueue();
    },
    filterMevStatus() {
      this.loadQueue();
    },
    filterSearch() {
      this.loadQueue();
    },
    itemsPerPage() {
      this.currentPage = 1;
    },
    totalPages(value) {
      if (this.currentPage > value) {
        this.currentPage = value;
      }
    },
  },
  methods: {
    async loadQueue() {
      const params = {
        mevDate: this.filterDate,
        areId: this.filterAreId,
        mevStatus: this.filterMevStatus,
        search: this.filterSearch,
      };
      const resp = await HistoryRecordService.getRealtimeQueue(params);
      this.queueItems = resp.data || [];
      this.currentPage = 1;
    },

    openPdfDialog(item) {
      this.selectedItemForPdf = item;
      this.pdfDialog = true;
    },

    printPdf() {
      if (this.$refs.pdfComponent && this.$refs.pdfComponent.printPdf) {
        this.$refs.pdfComponent.printPdf();
      }
    },
  },
  created() {
    this.loadQueue();
  },
};
</script>

<style scoped>
.aptitud-medica {
  font-family: Arial, Helvetica, sans-serif;
  color: #000;
}

.title-doc {
  font-weight: bold;
  font-size: 22px;
}

.label {
  font-weight: bold;
  margin-bottom: 4px;
}

.line {
  border-bottom: 1px solid #000;
  height: 18px;
}

.small-text {
  font-size: 12px;
}

.v-input--checkbox {
  margin-top: 0;
}
</style>