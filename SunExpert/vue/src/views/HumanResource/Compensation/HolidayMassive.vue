<template>
  <div>
    <v-row>
      <v-col cols="7">
        <v-card>
          <v-container>
            <!-- <v-row>
              <v-col lg="4">
                <s-select-area
                  label="Área"
                  v-model="filter.AreID"
                  outlined
                  dense
                  class="elevated-field"
                />
              </v-col>
              <v-col lg="4">
                <s-select
                  label="Cuadrilla"
                  :items="quadrille"
                  item-text="GngName"
                  item-value="GngID"
                  v-model="filter.GngID"
                  clearable
                />
              </v-col>
              <v-col lg="4">
                <s-switch
                  v-show="false"
                  label="Mostrar todos"
                  v-model="filter.Everybody"
                />
              </v-col>
            </v-row> -->

            <v-row>
              <v-col lg="12">
                <!-- <v-data-table
                  dense
                  @click:row="rowClickSearch"
                  v-model="selectionBefore"
                  :items-per-page="10"
                  :headers="config.headers"
                  item-key="PrsDocumentNumber"
                  :items="items"
                  fixed-header
                  show-select
                  :loading="loadingTable"
                >
                  <template v-slot:item.AgtBeginDate="{ item }">
                    {{ $fun.formatDateView(item.AgtBeginDate) }}
                  </template>
                </v-data-table> -->

          <!-- :single-row="false" -->
                <s-crud
          searchInput
          :rowDefault="false"
          @rowSelected="rowClickSearch"
          ref="gridWorker"
          title="Trabajadores"
          :config="configWorker"
          :filter="filterWorker"
        >
        <template v-slot:options>
            <v-tooltip bottom="">
              <template v-slot:activator="{ on }">
                <v-btn
                  v-on="on"
                  text
                  black
                  @click="addWorker()"
                  small
                >
                  <v-icon style="font-size: 14px">mdi mdi-arrow-collapse-right</v-icon>
                </v-btn>
              </template>
              <span>Agregar trabajador</span>
            </v-tooltip>
          </template>
          <template v-slot:filter>
            <v-container>
              <v-row justify="center">
                <v-col lg="6">
                  <s-select-area v-model="filterWorker.AreID" label="Área" />
                </v-col>
              </v-row>
            </v-container>
          </template>
        </s-crud>
              </v-col>
            </v-row>
          </v-container>
        </v-card>
      </v-col>

      <v-col cols="5">
        <s-toolbar label="Seleccionados">
          <template v-slot:options>
            <v-tooltip bottom>
              <template v-slot:activator="{ on }">
                <v-btn text v-on="on" small @click="removed" elevation="0">
                  <v-icon style="font-size: 18px">mdi mdi-arrow-collapse-left</v-icon>
                </v-btn>
              </template>
              <span>Eliminar</span>
            </v-tooltip>
            <v-tooltip bottom>
              <template v-slot:activator="{ on }">
                <v-btn text v-on="on" small @click="removeAllWorkers" elevation="0">
                  <v-icon style="font-size: 18px">mdi-delete-sweep</v-icon>
                </v-btn>
              </template>
              <span>Eliminar todos</span>
            </v-tooltip>
          </template>
        </s-toolbar>
        <v-card>
          <v-data-table
            dense
            @click:row="rowClick"
            selectable-key="isSelectable"
            v-model="selected"
            :headers="configPanel.headers"
            item-key="PrsDocumentNumber"
            :items="itemsCard"
          ></v-data-table>
        </v-card>

        <v-card class="mt-3 pa-3">
          <v-row>
            <v-col cols="12" class="s-col-form" sm="3" md="6">
              <s-date label="Fecha de Feriado *" v-model="holidayDate" />
            </v-col>
            <!-- horas a cubrir -->
            <v-col cols="12" class="s-col-form" sm="3" md="6">
              <s-text label="Horas de Trabajo *" decimal v-model="HourQuantity" />
            </v-col>
            <v-col cols="12">
              <v-btn
                color="primary"
                @click="preview()"
                :disabled="itemsCard.length === 0 || !holidayDate"
                >Previsualizar</v-btn
              >
              <v-btn
                color="accent"
                class="ml-2"
                @click="assignHoliday()"
                :disabled="itemsCard.length === 0 || !holidayDate"
                >Asignar Feriado</v-btn
              >
            </v-col>
          </v-row>
        </v-card>
      </v-col>
    </v-row>

    <v-dialog v-model="showPreview" max-width="800">
      <v-card>
        <v-card-title>Previsualizar asignación de feriado</v-card-title>
        <v-card-text>
          <p>
            Fecha: <strong>{{ holidayDate }}</strong>
          </p>
          <p>Total de trabajadores seleccionados: <strong>{{ itemsCard.length }}</strong></p>
          <p>
            Horas a cubrir: <strong>{{ HourQuantity }}</strong>
          </p>
          <v-data-table
            dense
            :headers="previewHeaders"
            :items="previewList"
          ></v-data-table>
        </v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn text @click="showPreview = false">Cerrar</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>

<script>
import WorkerService from "../../../services/HumanResource/WorkerService";

import _sMassiveAssistanceGangService from "@/services/HumanResource/Compensation/HmnMassiveAssistanceGangService";
import _sQuadriService from "@/services/HumanResource/hmnGang.js";
import _sGeneralService from "@/services/General/GenericService";
import HolidayService from "@/services/HumanResource/configuration/HmnHolidayService";

export default {
  data() {
    return {
      items: [],
      itemsCard: [],
      selectionBefore: [],
      selected: [],
      filter: { AreID: null, GngID: null, Everybody: false },
      areas: [],
      quadrille: [],
      loadingTable: false,
      holidayDate: null,
      HourQuantity: 8,
      showPreview: false,
      previewList: [],
      previewHeaders: [
        { text: "Documento", value: "PrsDocumentNumber" },
        { text: "Trabajador", value: "WkrName" },
        { text: "Area", value: "AreName" },
      ],
      config: {
        headers: [
          { text: "Documento", value: "PrsDocumentNumber" },
          { text: "Empleado", value: "WkrName" },
          { text: "Fecha Inicio Contrato", value: "AgtBeginDate" },
          { text: "Cuadrilla", value: "GngName" },
          { text: "Area", value: "AreName" },
        ],
      },
      configPanel: {
        headers: [
          { text: "Documento", value: "PrsDocumentNumber" },
          { text: "Empleado", value: "WkrName" },
        ],
      },
      filterWorker: {
        AreID: 0,
        NoAssigned: false,
        BieID: 0,
      },
      configWorker: {
        service: WorkerService,
        model: {
          WkrID: "ID",
          WkrBiometricDevices: "",
        },
        headers: [
          { text: "Dni", value: "PrsDocumentNumber", sortable: true },
          { text: "Trabajador", value: "WkrName", sortable: false },
          { text: "Area", value: "AreName", sortable: true },
        ],
        listWorkersHeaders: [
          { text: "Trabajador", value: "WkrName", sortable: true },
          { text: "Area", value: "AreName", sortable: true },
        ],
      },
    };
  },
  methods: {
    async getAreas() {
      try {
        const resp = await _sGeneralService.listAreas({}, this.$fun.getUserID());
        if (resp.status === 200) this.areas = resp.data;
      } catch (e) {
        console.error(e);
      }
    },
    async getQuadrille() {
      try {
        const resp = await _sQuadriService.list({ SecStatus: 1 }, this.$fun.getUserID());
        if (resp.status === 200) this.quadrille = resp.data;
      } catch (e) {
        console.error(e);
      }
    },
    textSearch(text) {
      this.filter.Search = text;
    },
    rowClickSearch(item) {
      if (item[0] !== undefined) {
        if (item == this.selectionBefore[0]) this.selectionBefore = [];
        else this.selectionBefore = [item[0]];
      }
    },
    addWorker() {
      this.selectionBefore.forEach((element) => {
        if (
          !this.itemsCard.find((x) => x.PrsDocumentNumber === element.PrsDocumentNumber)
        ) {
          this.itemsCard.push(element);
          const idx = this.items.findIndex(
            (i) => i.PrsDocumentNumber === element.PrsDocumentNumber
          );
          if (idx !== -1) this.items.splice(idx, 1);
        }
      });
      this.selectionBefore = [];
    },
    removed() {
      this.itemsCard = this.itemsCard.filter((item) => !this.selected.includes(item));
      this.selected = [];
    },
    removeAllWorkers() {
      this.items.push(...this.itemsCard);
      this.items.sort((a, b) => (a.WkrName || "").localeCompare(b.WkrName || ""));
      this.itemsCard = [];
      this.selected = [];
    },
    rowClick(item) {
      this.selected = [item];
    },
    preview() {
      this.previewList = this.itemsCard.map((w) => ({
        PrsDocumentNumber: w.PrsDocumentNumber,
        WkrName: w.WkrName,
        AreName: w.AreName,
      }));
      this.showPreview = true;
    },
    async assignHoliday() {
      // Construir payload según lo acordado con backend
      const payload = {
        workers: this.itemsCard.map((w) => w.WkrID),
        HolidayDate:
          typeof this.holidayDate === "string"
            ? this.holidayDate
            : this.$moment(this.holidayDate).format("YYYY-MM-DD"),
        HourQuantity: this.HourQuantity
      };

      // Llamada al servicio (endpoint que backend creará)
      try {
        const res = await HolidayService.assign(payload, this.$fun.getUserID());
        if (res.status === 200) {
          this.$fun.alert("Feriado asignado correctamente", "success");
          this.removeAllWorkers();
          this.$emit("show-error-items", res.data);
        }
      } catch (e) {
        console.error(e);
        if (e.response && Array.isArray(e.response.data)) {
          this.$emit("show-error-items", e.response.data);
        }
      }
    },
  },
};
</script>

<style scoped>
.mt-3 {
  margin-top: 12px;
}
</style>
