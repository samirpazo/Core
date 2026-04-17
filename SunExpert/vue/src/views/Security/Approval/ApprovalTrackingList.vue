<template>
  <v-container
    fluid
    class="pa-6"
    style="background-color: #f4f6f8; min-height: 100vh"
  >
    <!-- Header -->
    <v-row class="mb-2">
      <v-col>
        <h2 class="text-h5 font-weight-bold text-primary">
          <v-icon color="primary" large class="mr-2"
            >mdi-text-box-search-outline</v-icon
          >
          Seguimiento de Aprobaciones
        </h2>
        <div class="text-subtitle-2 grey--text text--darken-1 mt-1">
          Consulta y seguimiento del histórico de estados de las aprobaciones.
        </div>
      </v-col>
    </v-row>

    <!-- Top Card: Filtros -->
    <v-card elevation="2" rounded="lg" class="pa-5 mb-6">
      <div class="text-subtitle-1 font-weight-bold mb-4" style="color: #424242">
        <v-icon color="secondary" small class="mr-1">mdi-filter-variant</v-icon>
        Filtros de Búsqueda
      </div>

      <v-row align="center">
        <v-col cols="12" md="3" sm="6">
          <s-date
            label="Fecha Inicio"
            v-model="filter.BeginDate"
            outlined
            dense
            hide-details
            @input="loadData"
          />
        </v-col>
        <v-col cols="12" md="3" sm="6">
          <s-date
            label="Fecha Fin"
            v-model="filter.EndDate"
            outlined
            dense
            hide-details
            @input="loadData"
          />
        </v-col>
        <v-col cols="12" md="3" sm="6">
          <s-select
            label="Estado"
            v-model="filter.AtsStatus"
            :items="statusList"
            item-value="value"
            item-text="text"
            outlined
            dense
            hide-details
            clearable
            @input="loadData"
          />
        </v-col>
        <v-col cols="12" md="3" sm="6">
          <s-select-definition
            v-model="filter.TypeApproval"
            :def="1130"
            clearable
            label="Proceso de Circuito"
            @input="loadData"
          >
          </s-select-definition>
        </v-col>
      </v-row>
    </v-card>

    <!-- Bottom Card: DataTable -->
    <v-card elevation="2" rounded="lg" class="pa-5">
      <div class="text-subtitle-1 font-weight-bold mb-4" style="color: #424242">
        <v-icon color="secondary" small class="mr-1">mdi-table</v-icon>
        Resultados Obtenidos
      </div>

      <v-data-table
        dense
        :headers="headers"
        :items="items"
        :options.sync="options"
        :server-items-length="totalRegistros"
        :loading="loading"
        loading-text="Cargando información..."
        no-data-text="No se encontraron registros."
        :footer-props="{
          'items-per-page-options': [10, 25, 50, 100],
          'items-per-page-text': 'Filas por página:',
        }"
        class="elevation-0"
        @update:options="loadData"
      >
        <!-- Formatear fechas -->
        <template v-slot:item.AtsDateTransaction="{ item }">
          {{ formatDate(item.AtsDateTransaction) }}
        </template>

        <!-- Estado con color -->
        <template v-slot:item.AtsStatusName="{ item }">
          <v-chip
            x-small
            class="font-weight-bold"
            :color="getStatusColor(item.AtsStatus)"
            dark
          >
            {{ item.AtsStatusName || "N/A" }}
          </v-chip>
        </template>
      </v-data-table>
    </v-card>
  </v-container>
</template>

<script>
import AdvanceProducerApprovalService from "@/services/Technicalassistance/AdvanceProducerApprovalService";

export default {
  name: "ApprovalTrackingList",
  data() {
    return {
      items: [],
      totalRegistros: 0,
      loading: false,
      options: {
        page: 1,
        itemsPerPage: 10,
        sortBy: [],
        sortDesc: [],
      },
      filter: {
        BeginDate: null,
        EndDate: null,
        Search: "",
        PstID: null, // Nuevo parámetro para el backend
        AtsStatus: null,
        TypeApproval: null,
      },
      statusList: [
        { value: 1, text: "Pendiente" },
        { value: 2, text: "Aprobado" },
        { value: 3, text: "Desaprobado" },
      ],
      headers: [
        // NOTA: Ajusta estos valores value a cómo devuelve las columnas tu SP 'TasApprovalTransactionListStatus_P'
        {
          text: "Fecha Transacción",
          value: "AtsDateTransaction",
          sortable: true,
        },
        { text: "N° Documento", value: "DocumentNumber", sortable: true },
        { text: "Usuario", value: "UserPerson", sortable: true },
        { text: "Cargo", value: "PstName", sortable: true },
        { text: "Estado", value: "AtsStatusName", sortable: true },
        { text: "Observación", value: "AtsObservation", sortable: true },
      ],
    };
  },
  created() {
    this.filter.PstID = this.$fun.getUserInfo().CtrContract.PstID;
  },
  methods: {
    loadData() {
      this.loading = true;

      const { page, itemsPerPage, sortBy, sortDesc } = this.options;

      const dtr = {
        filter: this.filter,
        draw: 1,
        start: (page - 1) * itemsPerPage,
        length: itemsPerPage,
        searchText: this.filter.Search || "",
        orderColumn: sortBy && sortBy.length > 0 ? sortBy[0] : "",
        orderDir:
          sortDesc && sortDesc.length > 0 && sortDesc[0] ? "desc" : "asc",
        order: [], // Mantenemos el array vacio por si la clase DataTableRequest genérica lo requiere
      };

      const requestID = this.$fun.getUserID();

      AdvanceProducerApprovalService.ApprovalTrackingList(dtr, requestID)
        .then((res) => {
          if (res.status === 200 && res.data) {
            // El DaTableAdapter de C# por defecto envía data y recordsTotal
            this.items = res.data.data || [];
            this.totalRegistros = res.data.recordsTotal || 0;
          }
        })
        .catch((err) => {
          console.error("Error al cargar seguimiento:", err);
          this.$fun.alert("Error al cargar los datos", "error");
        })
        .finally(() => {
          this.loading = false;
        });
    },
    formatDate(date) {
      if (!date) return "";
      return this.$moment(date).format(
        this.$const.FormatDateView || "DD/MM/YYYY",
      );
    },
    getStatusColor(status) {
      if (status == 1) return "warning"; // Amarillo
      if (status == 2) return "success"; // Verde
      if (status == 3) return "error"; // Rojo
      return "grey";
    },
  },
  // Vuetify 2 desencadenará loadData automáticamente la primera vez por el @update:options
};
</script>

<style scoped>
.text-primary {
  color: #1976d2;
}
.v-card {
  border: 1px solid #e1e8ed;
}
</style>
