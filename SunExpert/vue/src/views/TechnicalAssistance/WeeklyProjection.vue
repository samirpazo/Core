<template>
  <div>
    <v-card>
      <s-crud :config="config" title="Lotes de Proyecciones Semanales" :filter="filter" search-input add edit remove
        excel @save="save($event)" ref="scrudWeeklyProjection" @rowSelected="rowSelected($event)">
        <template v-slot:options>
          <v-tooltip bottom>
            <template v-slot:activator="{ on }">
              <v-btn icon v-on="on" small elevation="0" @click="openReport">
                <v-icon color="default" x-small> mdi-chart-bar </v-icon>
              </v-btn>
            </template>
            <span>Programado vs. real</span>
          </v-tooltip>

          <v-tooltip bottom="">
            <template v-slot:activator="{ on }">
              <v-btn v-on="on" text black @click="showImportModal = true" small>
                <i class="fas fa-file-import"></i>
              </v-btn>
            </template>
            <span>Importar Excel</span>
          </v-tooltip>


        </template>
        <template v-slot:filter>
          <v-container fluid>
            <v-row class="d-flex justify-start" dense>
              <v-col class="s-col-form" md="4" lg="2">
                <s-select label="Año" :items="years" outlined hide-details dense v-model="filter.WptYear" clearable
                  @change="changeyear($event)"></s-select>
              </v-col>
              <v-col class="s-col-form" md="4" lg="2">
                <s-periods label="Semana" v-model="filter.PdsID" value-id="PdsID" :year="filter.WptYear" :type="1"
                  clearable />
              </v-col>
              <v-col class="s-col-form" cols="6" md="4" lg="3">
                <s-select-definition clearable style="" :def="1173" label="Cultivo" v-model="filter.TypeCultive" />
              </v-col>
              <v-col class="s-col-form" cols="12" md="4" lg="2">
                <s-select-variety :cultiveID="filter.TypeCultive" label="Variedad" full v-model="filter.VrtID"
                  clearable />
              </v-col>
              <v-col class="s-col-form" cols="12" md="4" lg="3">
                <s-select-campaign-area label="Campaña" v-model="filter.CmaID" noDefault clearable typeArea="1" full />
              </v-col>
              <v-col class="s-col-form" cols="12" md="4" lg="3">
                <s-select-supervice full clearable label="Supervisor" v-model="filter.PrsSuperviceID" />
              </v-col>

              <v-col class="s-col-form" md="4" lg="2">
                <s-text label="Lote" v-model="filter.FltID"></s-text>
              </v-col>

            </v-row>
          </v-container>
        </template>
        <template v-slot="props">
          <v-container>
            <v-row>
              <v-col class="s-col-form" md="3">
                <s-select-campaign-area label="Campaña" v-model="props.item.CmaID" noDefault clearable typeArea="1"
                  full />
              </v-col>
              <v-col cols="12" class="s-col-form" sm="6" md="6" lg="12">
                <s-select-supervice full label="Supervisor" v-model="props.item.PrsSuperviceID" />
              </v-col>
              <v-col class="s-col-form" md="3">
                <s-search-lot-by-cod-senasa @searchSenasa="searchSenasa($event, props.item)"
                  v-model="props.item.FltCodSenasa" />
              </v-col>
              <v-col class="s-col-form" md="3">
                <s-text readonly label="ID Lote" v-model="props.item.FltID"></s-text>
              </v-col>
              <v-col class="s-col-form" md="3">
                <s-text readonly label="Productor" v-model="props.item.FagName"></s-text>
              </v-col>
              <v-col class="s-col-form" md="3">
                <s-text readonly label="Tipo Cultivo" v-model="props.item.TypeCropText"></s-text>
              </v-col>
              <v-col class="s-col-form" md="3">
                <s-text readonly label="Cultivo" v-model="props.item.TypeCultiveText"></s-text>
              </v-col>
              <v-col class="s-col-form" md="3">
                <s-text readonly label="Variedad" v-model="props.item.VrtDescription"></s-text>
              </v-col>
              <v-col class="s-col-form" md="2">
                <s-select label="Año" :items="years" outlined hide-details dense
                  v-model="props.item.WptYear"></s-select>
              </v-col>
              <v-col class="s-col-form" md="2">
                <s-periods label="Semana" v-model="week" :value-id="props.item.PdsID" :year="props.item.WptYear"
                  :type="1" return-object />
              </v-col>
              <v-col class="s-col-form" md="2">
                <s-date label="Fecha de Inicio" v-model="props.item.WptDateBegin" outlined dense disabled />
              </v-col>
              <v-col class="s-col-form" md="2">
                <s-date label="Fecha de Fin" v-model="props.item.WptDateEnd" outlined dense disabled />
              </v-col>
              <v-col class="s-col-form" md="3">
                <s-text label="Cantidad de Jabas Proyectadas" v-model="props.item.WptProjectedJabas"></s-text>
              </v-col>
            </v-row>
          </v-container>
        </template>
      </s-crud>
      <!-- Modal Reporte: Proyección vs Real -->
      <v-dialog v-model="showReportDialog" max-width="1000" @input="onToggleReportDialog" persistent>
        <v-card>
          <v-card-title class="headline">
            <v-btn icon @click="showReportDialog = false"
              style="position: absolute; right: 10px;"><v-icon>mdi-close</v-icon></v-btn>
          </v-card-title>
          <v-card-text>
            <TasReportWeeklyProyectionXReal v-if="showReportRealVSProjected" />
          </v-card-text>
        </v-card>
      </v-dialog>
    </v-card>


    <!-- Componente Modal de Importación -->
    <WeeklyProjectionImportModal :isOpen.sync="showImportModal" @close="showImportModalFunction" />


  </div>
</template>


<script>
import { defineAsyncComponent } from "vue";
import sToolbarPerson from "@/components/Utils/Person/sToolbarPerson";
import SSearchLotByCodSenasa from "@/components/HarvestSchedule/sSearchLotByCodSenasa.vue";
import WeeklyProjectionService from "@/services/Technicalassistance/WeeklyProjectionService";
import SPeriods from "@/components/Utils/SPeriods.vue";
import SSelectVariety from "@/components/HarvestSchedule/SSelectVariety";

import SSelectSupervice from "@/components/HarvestSchedule/SSelectSupervice";
import WeeklyProjectionImportModal from "@/components/TecnicalAssistence/WeeklyProjection/WeeklyProjectionImportModal.vue";

const TasReportWeeklyProyectionXReal = defineAsyncComponent(() =>
  import("@/views/TechnicalAssistance/Reports/TasReportWeeklyProyectionXReal.vue")
);

export default {
  components: {
    sToolbarPerson,
    SSearchLotByCodSenasa,
    SPeriods,
    SSelectSupervice,
    SSelectVariety,
    TasReportWeeklyProyectionXReal,
    WeeklyProjectionImportModal
  },
  data() {
    return {
      showImportModal: false,
      filter: {
        CmaID: null,
        PrsSuperviceID: null,
        PdsID: null,
        FltID: '',
        TypeCultive: 0,
        VrtID: 0,
        WptYear: 0,
      },

      filterDetail: {
        WptID: 0,
        PdsDateBegin: null,
        PdsDateEnd: null,
      },
      years: [],
      week: null,
      showReportDialog: false,
      showReportRealVSProjected: false,
      config: {
        service: WeeklyProjectionService,
        model: {
          WptID: "ID",
          WptProjectedJabas: "number",
          PdsDateBegin: "date",
          PdsDateEnd: "date",
        },
        headers: [
          { text: "ID", value: "WptID" },
          { text: "Campaña", value: "CmaName", sortable: false },
          { text: "Semana", value: "PdsName", sortable: false },
          { text: "Fecha Inicio", value: "PdsDateBegin", sortable: false },
          { text: "Fecha fin", value: "PdsDateEnd", sortable: false },
          {
            text: "Supervisor",
            value: "SuperviceName",
            width: 200,
            align: "center",
          },
          { text: "ID Lote", value: "FltID", sortable: false },
          { text: "Fundo", value: "FagName", sortable: false },
          // { text: "Estado", value: "FltStatus", sortable: false },
          { text: "Lote", value: "FltName", width: 50 },
          { text: "Cultivo", value: "TypeCultiveText" },
          { text: "Variedad", value: "VrtDescription" },
          {
            text: "Tipo de Cultivo",
            value: "TypeCropText",
            width: 100,
          },
          {
            text: "Javas Proyectadas",
            value: "WptProjectedJabas",
            width: 100,
          },
        ],
      },
    };
  },
  methods: {
    openReport() {
      this.showReportDialog = true;
      this.$nextTick(() => {
        this.showReportRealVSProjected = true;
      });
    },
    onToggleReportDialog(val) {
      // Se desmonta el componente cuando el diálogo se cierra
      if (!val) {
        this.showReportRealVSProjected = false;
      }
    },
    save(item) {
      if (item.WptProjectedJabas <= 0) {
        this.$fun.alert("La cantidad de jabas proyectadas debe ser mayor a 0", "warning");
        return;
      }
      //validar supervisor
      if (!item.PrsSuperviceID || item.PrsSuperviceID <= 0) {
        this.$fun.alert("Debe seleccionar un supervisor", "warning");
        return;
      }
      item.PdsID = this.week.PdsID;
      item.WptYear = this.week.PdsAnio;
      item.UsrCreateID = this.$fun.getUserID();
      item.save();
    },
    searchSenasa(event, item) {
      if (event) {
        item.FagName = event.FagName;
        item.TypeCropText = event.TypeCropText;
        item.TypeCultiveText = event.TypeCultiveText;
        item.VrtID = event.VrtID;
        item.VrtDescription = event.VrtIDText;
        item.FltID = event.FltID;
      }
    },
    rowSelected(item) {
      if (item) {
        this.filterDetail.WptID = item[0]?.WptID || 0;
      }
    },
    changeyear(event) {
      this.filter.WptYear = event ? event : 0;
      this.filter.PdsID = event ? this.filter.PdsID : null;
    },
    showImportModalFunction() {
      this.showImportModal = false;
      this.$refs.scrudWeeklyProjection.refresh();
    }
  },
  watch: {
    week() {
      this.$refs.scrudWeeklyProjection.row.WptDateBegin = this.$fun.formatDateView(
        this.week.PdsDateBegin
      );
      this.$refs.scrudWeeklyProjection.row.WptDateEnd = this.$fun.formatDateView(
        this.week.PdsDateEnd
      );
    },
    year() { },
  },
  created() {
    this.years = this.$fun.getNext3Years();
    this.year = this.$moment().year();
  },
};
</script>
