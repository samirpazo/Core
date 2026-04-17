<template>
  <div class="consent-container">
    <!-- Header Section -->
    <div class="page-header">
      <div class="header-content">
        <div class="header-left">
          <v-icon color="white" size="32">mdi-file-document-edit-outline</v-icon>
          <div class="header-text">
            <h1 class="header-title">Consentimientos Digitales</h1>
            <p class="header-subtitle">Gestión y generación de documentos</p>
          </div>
        </div>
        <v-text-field
          v-model="searchText"
          @input="searchInput($event)"
          placeholder="Buscar..."
          prepend-inner-icon="mdi-magnify"
          @keyup.enter="search()"
          outlined
          dense
          hide-details
          class="search-field"
          clearable
        ></v-text-field>
      </div>
    </div>

    <!-- Main Content -->
    <div class="content-wrapper">
      <!-- Filters Section -->
      <v-card class="filter-section" elevation="1">
        <!-- <div class="section-header">
          <v-icon small color="primary" class="mr-2">mdi-filter-outline</v-icon>
          <span class="section-title">Filtros</span>
        </div>
        
        <v-divider class="my-3"></v-divider> -->
        
        <v-container fluid class="pa-4">
          <v-row dense>
            <v-col cols="12" sm="6" md="3">
              <div class="filter-label">Área</div>
              <s-select-area 
                v-model="filter.AreID"
                outlined
                dense
                hide-details
                placeholder="Seleccionar área"
                full
                noDefault
              />
            </v-col>
            
            <v-col cols="12" sm="6" md="3">
              <div class="filter-label">Fecha Inicio</div>
              <s-date 
                v-model="filter.BeginDate"
                outlined
                dense
                hide-details
                label=""
                clearable
                placeholder="dd/mm/aaaa"
              />
            </v-col>
            
            <v-col cols="12" sm="6" md="3">
              <div class="filter-label">Fecha Fin</div>
              <s-date 
                v-model="filter.EndDate"
                outlined
                dense
                hide-details
                label=""
                clearable
                placeholder="dd/mm/aaaa"
              />
            </v-col>
            
            <v-col cols="12" sm="6" md="3" class="d-flex align-end">
              <v-btn 
                color="primary" 
                @click="search"
                :loading="loading"
                block
                depressed
                height="40"
              >
                <v-icon left small>mdi-magnify</v-icon>
                Buscar
              </v-btn>
            </v-col>
          </v-row>
        </v-container>
      </v-card>

      <!-- Results Section -->
      <v-card class="results-section mt-4" elevation="1">
        <div class="section-header">
          <div class="d-flex align-center">
            <v-icon small color="primary" class="mr-2">mdi-file-document-multiple-outline</v-icon>
            <span class="section-title">Registros</span>
            <v-chip 
              v-if="items.length > 0" 
              small 
              color="primary" 
              outlined
              class="ml-3"
            >
              {{ items.length }} {{ items.length !== 1 ? 'registros' : 'registro' }}
            </v-chip>
          </div>
          <div v-if="selected.length > 0" class="d-flex align-center">
            <v-chip 
              small 
              color="success" 
              class="mr-3"
            >
              {{ selected.length }} seleccionado{{ selected.length !== 1 ? 's' : '' }}
            </v-chip>
            <v-btn
              color="success"
              @click="openDialog()"
              small
              depressed
            >
              <v-icon left small>mdi-printer</v-icon>
              Imprimir
            </v-btn>
          </div>
        </div>
        
        <v-divider class="my-3"></v-divider>

        <v-data-table
          :headers="headers"
          :loading="loading"
          :items="items"
          show-select
          item-key="PrsDocumentNumber"
          v-model="selected"
          @click:row="selectedCheckSlot($event)"
          :items-per-page="25"
          class="consent-table"
          :footer-props="{
            showCurrentPage: true,
            showFirstLastPage: true,
            itemsPerPageOptions: [25, 50, 100, -1],
          }"
          no-data-text="No se encontraron registros"
          loading-text="Cargando datos..."
        >
          <template v-slot:item.ActionPrint="{ item }">
            <v-tooltip bottom>
              <template v-slot:activator="{ on }">
                <v-btn
                  v-on="on"
                  color="primary"
                  icon
                  small
                  @click="openDialog()"
                >
                  <v-icon small>mdi-printer-outline</v-icon>
                </v-btn>
              </template>
              <span>Imprimir consentimiento</span>
            </v-tooltip>
          </template>

          <template v-slot:item.AreName="{ item }">
            <div class="cell-content">
              <v-icon small color="grey" class="mr-2">mdi-office-building-outline</v-icon>
              {{ item.AreName }}
            </div>
          </template>

          <template v-slot:item.PstName="{ item }">
            <div class="cell-content">
              <v-icon small color="grey" class="mr-2">mdi-briefcase-outline</v-icon>
              {{ item.PstName }}
            </div>
          </template>

          <template v-slot:item.TypePayrollName="{ item }">
            <v-chip 
              small 
              :color="getPayrollColor(item.TypePayrollName)"
              outlined
              label
            >
              {{ item.TypePayrollName }}
            </v-chip>
          </template>

          <template v-slot:item.NtpFullName="{ item }">
            <div class="name-cell">
              <v-icon small color="primary" class="mr-2">mdi-account-circle-outline</v-icon>
              <span class="font-weight-medium">{{ item.NtpFullName }}</span>
            </div>
          </template>

          <template v-slot:item.PrsDocumentNumber="{ item }">
            <v-chip 
              small
              outlined
              label
            >
              <v-icon x-small left>mdi-card-account-details-outline</v-icon>
              {{ item.PrsDocumentNumber }}
            </v-chip>
          </template>
        </v-data-table>
      </v-card>
    </div>

    <!-- PDF Dialog -->
    <v-dialog
      v-if="dialogPdf"
      v-model="dialogPdf"
      fullscreen
      persistent
      transition="dialog-bottom-transition"
    >
      <PdfDigitalConsent
        :items="selected"
        @close="closeDialog()"
      ></PdfDigitalConsent>
    </v-dialog>
  </div>
</template>

<script>
import HmnDigitalConsentAriService from '@/services/HumanResource/AriSunshine/HmnDigitalConsentAriService';
import PdfDigitalConsent from './PdfDigitalConsent.vue';

export default {
  components: {
    PdfDigitalConsent
  },
  data() {
    return {
      headers: [
        { 
          text: 'Área', 
          value: 'AreName',
          width: 180
        },
        { 
          text: 'Cargo', 
          value: 'PstName',
          width: 180
        },
        { 
          text: 'Planilla', 
          value: 'TypePayrollName',
          align: 'center',
          width: 140
        },
        { 
          text: 'Nombre y Apellido', 
          value: 'NtpFullName',
        },
        { 
          text: 'DNI', 
          value: 'PrsDocumentNumber',
          align: 'center',
          width: 140
        },
        { 
          text: 'Acciones', 
          value: 'ActionPrint',
          align: 'center',
          sortable: false,
          width: 100
        },
      ],
      items: [],
      selected: [],
      searchText: '',
      filter: {
        BeginDate: null,
        EndDate: null,
        Status: 2,
        Search: '',
        AreID: null
      },
      loading: false,
      dialogPdf: false
    }
  },
  created() {
    this.search();
  },
  methods: {
    async search() {
      this.loading = true;
      try {
        const response = await HmnDigitalConsentAriService.list(this.filter, this.$fun.getUserID());
        this.items = response.data;
      } catch (error) {
        console.error('Error al cargar datos:', error);
        this.$toast.error('Error al cargar los datos');
      } finally {
        this.loading = false;
      }
    },
    searchInput(value) {
      this.filter.Search = value;
    },
    selectedCheckSlot(value) {
      this.selected = [value];
    },
    openDialog() {
      this.dialogPdf = true;
    },
    getPayrollColor(type) {
      const colors = {
        'Mensual': 'blue',
        'Quincenal': 'green',
        'Semanal': 'orange',
      };
      return colors[type] || 'grey';
    },
    closeDialog() {
      this.dialogPdf = false;
      this.selected = [];
    }
  }
}
</script>

<style scoped>
.consent-container {
  background: #f5f7fa;
  min-height: 100vh;
  border-radius: 10px;
}

/* Header Styles */
.page-header {
  /* background: white; */
  background: linear-gradient(135deg, #1976d2 0%, #42a5f5 100%);
  border-bottom: 1px solid #e1e8ed;
  border-radius: 10px;
  padding: 24px 32px;
  position: sticky;
  top: 0;
  z-index: 10;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);
}

.header-content {
  max-width: 1400px;
  margin: 0 auto;
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 24px;
}

.header-left {
  display: flex;
  align-items: center;
  gap: 16px;
}

.header-text {
  display: flex;
  flex-direction: column;
}

.header-title {
  font-size: 24px;
  font-weight: 600;
  color: white;
  margin: 0;
  line-height: 1.2;
}

.header-subtitle {
  font-size: 14px;
  color: #c1d1e9;
  margin: 4px 0 0 0;
}

.search-field {
  max-width: 300px;
}

.search-field >>> .v-input__control {
  background: rgba(255, 255, 255, 0.15);
  border-radius: 25px;
}

.search-field >>> .v-input__control .v-input__slot {
  background: transparent !important;
  color: white;
}

.search-field >>> input {
  color: white !important;
}

.search-field >>> input::placeholder {
  color: rgba(255, 255, 255, 0.7) !important;
}

.search-field >>> .v-icon {
  color: rgba(255, 255, 255, 0.8) !important;
}

/* Content Wrapper */
.content-wrapper {
  max-width: 1400px;
  margin: 0 auto;
  padding: 24px;
}

/* Card Sections */
.filter-section,
.results-section {
  background: white;
  border-radius: 12px;
  border: 1px solid #e1e8ed;
  overflow: hidden;
}

.section-header {
  padding: 20px 24px;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.section-title {
  font-size: 16px;
  font-weight: 600;
  color: #2d3748;
}

.filter-label {
  font-size: 12px;
  font-weight: 500;
  color: #4a5568;
  margin-bottom: 6px;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

/* Table Styles */
.consent-table {
  border-radius: 0;
}

.consent-table >>> .v-data-table__wrapper {
  border-radius: 0;
}

.consent-table >>> thead th {
  background: #f7fafc !important;
  color: #4a5568 !important;
  font-weight: 600 !important;
  font-size: 13px !important;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  border-bottom: 2px solid #e2e8f0 !important;
  height: 56px;
  padding: 0 16px !important;
}

.consent-table >>> tbody tr {
  transition: all 0.2s ease;
}

.consent-table >>> tbody tr:hover {
  background: #f7fafc !important;
  box-shadow: inset 0 0 0 1px #e2e8f0;
}

.consent-table >>> tbody tr.v-data-table__selected {
  background: #ebf8ff !important;
}

.consent-table >>> tbody td {
  padding: 12px 16px !important;
  border-bottom: 1px solid #f0f0f0 !important;
}

.cell-content {
  display: flex;
  align-items: center;
}

.name-cell {
  display: flex;
  align-items: center;
  padding: 4px 0;
}

/* Dialog */
::v-deep(.v-dialog--fullscreen) {
  background-color: rgba(0, 0, 0, 0.7) !important;
}

/* Responsive Design */
@media (max-width: 960px) {
  .page-header {
    padding: 16px 16px;
  }

  .header-content {
    flex-direction: column;
    align-items: stretch;
  }

  .header-left {
    justify-content: center;
  }

  .header-text {
    text-align: center;
  }

  .search-input {
    width: 100%;
  }

  .content-wrapper {
    padding: 16px;
  }

  .section-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 12px;
  }
}

@media (max-width: 600px) {
  .header-title {
    font-size: 20px;
  }

  .header-subtitle {
    font-size: 13px;
  }

  .consent-table >>> tbody td {
    padding: 8px !important;
  }
}

/* Dark Theme Support */
.theme--dark .consent-container {
  background: #1a1a1a;
}

.theme--dark .page-header {
  background: #2d2d2d;
  border-bottom-color: #404040;
}

.theme--dark .header-title {
  color: #e1e8ed;
}

.theme--dark .header-subtitle {
  color: #a0aec0;
}

.theme--dark .filter-section,
.theme--dark .results-section {
  background: #2d2d2d;
  border-color: #404040;
}

.theme--dark .section-title {
  color: #e1e8ed;
}

.theme--dark .filter-label {
  color: #a0aec0;
}

.theme--dark .consent-table >>> thead th {
  background: #1a1a1a !important;
  color: #e1e8ed !important;
  border-bottom-color: #404040 !important;
}

.theme--dark .consent-table >>> tbody tr:hover {
  background: #363636 !important;
}

.theme--dark .consent-table >>> tbody tr.v-data-table__selected {
  background: #1e3a5f !important;
}

.theme--dark .consent-table >>> tbody td {
  border-bottom-color: #404040 !important;
}
</style>