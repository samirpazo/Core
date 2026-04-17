<template lang="">
  <v-card>
    <s-crud
      :config="config"
      title="Contrato de Productores"
      :filter="filter"
      search-input
      add
      edit
      remove
      @save="save($event)"
      ref="scrudProducerContract"
      @rowSelected="rowSelected($event)"
    >
      <template v-slot:filter>
        <v-container>
          <v-row style="margin-bottom: 5px">
            <v-col cols="12" md="3">
              <s-select-producer
                label="Productor"
                v-model="filter.PrdID"
              ></s-select-producer>
            </v-col>

            <v-col cols="12" md="3">
              <s-select
                label="Estado"
                v-model="filter.StatusContract"
                :items="[
                  { text: 'Vigente', value: 1 },
                  { text: 'Vencido', value: 2 },
                  { text: 'Por vencer', value: 3 },
                ]"
                item-value="value"
                item-text="text"
                clearable
              ></s-select>
            </v-col>

            <v-col cols="12" md="3">
              <s-date
                label="Fecha de Inicio"
                v-model="filter.BeginDateContract"
                clearable
              ></s-date>
            </v-col>

            <v-col cols="12" md="3">
              <s-date
                label="Fecha de Fin"
                v-model="filter.EndDateContract"
                clearable
              ></s-date>
            </v-col>
          </v-row>
        </v-container>
      </template>

      <template v-slot:PctTermsOfPayment="{ row }">
        <span
          style="white-space: pre-wrap; word-break: break-word"
          v-text="row.PctTermsOfPayment"
        ></span>
      </template>

      <!-- Formatear fechas -->
      <template v-slot:BeginDateContract="{ row }">
        {{ formatDate(row.BeginDateContract) }}
      </template>

      <template v-slot:EndDateContract="{ row }">
        {{ formatDate(row.EndDateContract) }}
      </template>

      <!-- Estado con color -->
      <template v-slot:StatusContractName="{ row }">
        <v-chip
          x-small
          class="font-weight-bold"
          :color="getStatusColor(row.StatusContract)"
          dark
        >
          {{ row.StatusContractName || "N/A" }}
        </v-chip>
      </template>

      <template v-slot="props">
        <v-container>
          <v-row>
            <v-col cols="12" md="5">
              <s-select-producer-farm-lot
                v-model="ObjProducer"
                label="Productor"
                :text="props.item.PrdCardName"
                return-object
              ></s-select-producer-farm-lot>
            </v-col>
            <v-col cols="12" md="2">
              <s-select-campaign-area
                label="Campaña"
                v-model="props.item.CmaId"
                typeArea="1"
                clearable
                @input="updateAllWeeklyProjections"
              ></s-select-campaign-area>
            </v-col>
          </v-row>
          <v-row>
            <v-col cols="12" md="3">
              <s-select-definition
                v-model="props.item.TypeProducerContract"
                :def="1629"
                clearable
                label="Tipo de Contrato"
              >
              </s-select-definition>
            </v-col>
            <v-col cols="12" md="2">
              <s-date
                label="Fecha de Inicio Contrato"
                v-model="props.item.BeginDateContract"
                clearable
              ></s-date>
            </v-col>
            <v-col cols="12" md="2">
              <s-date
                label="Fecha de Fin Contrato"
                v-model="props.item.EndDateContract"
                clearable
              ></s-date>
            </v-col>
          </v-row>
          <v-row>
            <v-col cols="12" md="2">
              <s-text
                label="Precio por Kg"
                decimal
                v-model="props.item.PctPrice"
                suffix="S/."
                :maxDecimal="3"
                :min="0"
              ></s-text>
            </v-col>
            <v-col cols="12" md="2">
              <s-text
                label="Volumen Estimado"
                decimal
                v-model="props.item.PctVolume"
                suffix="t"
                :maxDecimal="3"
                :min="0"
              ></s-text>
            </v-col>
          </v-row>
          <v-row>
            <v-col cols="5">
              <s-textarea
                label="Condiciones de Pago"
                v-model="props.item.PctTermsOfPayment"
              ></s-textarea>
            </v-col>
          </v-row>

          <v-row>
            <!-- TABLA DE FUNDOS (FARMLOTS) -->
            <v-col
              cols="12"
              v-if="
                ObjProducer &&
                ObjProducer.FarmLots &&
                ObjProducer.FarmLots.length > 0
              "
            >
              <v-data-table
                :headers="headersFarmLots"
                :items="ObjProducer.FarmLots"
                item-key="FltID"
                class="elevation-1"
                dense
                hide-default-footer
              >
                <template v-slot:top>
                  <v-toolbar flat dense>
                    <v-toolbar-title style="font-size: 14px; font-weight: bold">
                      <v-icon size="18" class="mr-2">mdi-sprout</v-icon>
                      Fundos del Productor
                    </v-toolbar-title>
                  </v-toolbar>
                </template>
              </v-data-table>
            </v-col>
          </v-row>
        </v-container>
      </template>
    </s-crud>
  </v-card>
</template>

<script>
import TasProducerContractService from "../../../services/Technicalassistance/TasProducerContractService";
import sToolbarPerson from "@/components/Utils/Person/sToolbarPerson";
import sSelectProducer from "@/components/HarvestSchedule/SSelectProducer";
import sSelectProducerFarmLot from "@/components/TecnicalAssistence/ProducersFarms/sSelectProducerFarmLot";
import SSelectCampaignArea from "@/components/Utils/SSelectCampaignArea.vue";
import _WeeklyProjectionService from "../../../services/Technicalassistance/WeeklyProjectionService";

export default {
  components: {
    sToolbarPerson,
    sSelectProducer,
    sSelectProducerFarmLot,
    SSelectCampaignArea,
  },
  data() {
    return {
      filter: {
        PctProducer: null,
        BeginDateContract: null,
        EndDateContract: null,
        StatusContract: null,
      },
      config: {
        service: TasProducerContractService,
        model: {
          PctID: "ID",
        },
        headers: [
          { text: "ID", value: "PrdID" },
          { text: "Campaña", value: "CmaName" },
          { text: "Fecha Inicio", value: "BeginDateContract" },
          { text: "Fecha Fin", value: "EndDateContract" },
          {
            text: "Estado",
            value: "StatusContractName",
            align: "center",
            width: 100,
          },
          { text: "Tipo de Contrato", value: "TypeProducerContractName" },
          { text: "Nombre", value: "PrdCardName" },
          { text: "Precio por Kg", value: "PctPrice" },
          { text: "Volumen Estimado (t)", value: "PctVolume" },
          { text: "Condiciones de Pago", value: "PctTermsOfPayment" },
        ],
      },
      ObjProducer: [],
      headersFarmLots: [
        { text: "Fundo", value: "FagName", width: 150 },
        { text: "Lote", value: "FltName", width: 100 },
        { text: "Dirección", value: "FagAddress", width: 180 },
        { text: "Cultivo", value: "TypeCultiveText", width: 120 },
        { text: "Variedad", value: "VrtIDText", width: 120 },
        { text: "Hectáreas", value: "FltHectares", align: "right", width: 90 },
        { text: "Plantas", value: "FltPlants", align: "right", width: 90 },
        {
          text: "Volumen (Tn)",
          value: "FltVolume",
          align: "right",
          width: 100,
        },
        { text: "Zona", value: "ZonIDText", width: 100 },
        { text: "Sub Zona", value: "SzoIDText", width: 120 },
        {
          text: "Potencial Jabas",
          value: "FltJabasPotential",
          align: "right",
          width: 110,
        },
        {
          text: "Est. Fenológico",
          value: "typeStatePhenologicalName",
          width: 140,
        },
        {
          text: "% Fenológico",
          value: "StpPercentage",
          align: "right",
          width: 100,
        },
        {
          text: "Inicio Cosecha (Sem)",
          value: "DateBeginharvest",
          align: "right",
          width: 150,
        },
        {
          text: "Fin Cosecha (Sem)",
          value: "DateEndharvest",
          align: "right",
          width: 140,
        },
        {
          text: "Proyección Jabas",
          value: "WptProjectedJabas",
          align: "right",
          width: 120,
        },
      ],
    };
  },
  watch: {
    ObjProducer(newVal) {
      // console.log("🔥 OBJETO PRODUCTOR SELECCIONADO:", newVal);
      this.updateAllWeeklyProjections();
    },
  },
  methods: {
    async updateAllWeeklyProjections() {
      if (
        !this.ObjProducer ||
        !this.ObjProducer.FarmLots ||
        this.ObjProducer.FarmLots.length === 0
      ) {
        return;
      }

      // Accedemos a "row" porque es como s-crud llama internamente al objeto que se está editando
      const currentCmaId = this.$refs.scrudProducerContract?.row?.CmaId;
      console.log("🔥 CAMPAÑA SELECCIONADA:", currentCmaId);
      if (!currentCmaId) {
        return;
      }

      const userId = this.$fun.getUserID();

      // For each farm lot, fetch the projection data asynchronously
      const enhancedFarmLots = await Promise.all(
        this.ObjProducer.FarmLots.map(async (farmLot) => {
          try {
            const response =
              await _WeeklyProjectionService.TasWeeklyProjectionLoteCampaign(
                farmLot.FltID,
                currentCmaId,
                userId,
              );

            const projectionData = response.data || {};

            return {
              ...farmLot,
              typeStatePhenologicalName:
                projectionData.typeStatePhenologicalName || "---",
              StpPercentage: projectionData.StpPercentage || "---",
              DateBeginharvest: projectionData.DateBeginharvest || "---",
              DateEndharvest: projectionData.DateEndharvest || "---",
              WptProjectedJabas: projectionData.WptProjectedJabas || "---",
            };
          } catch (error) {
            console.error(
              `Error fetching weekly projection for FltID ${farmLot.FltID}:`,
              error,
            );
            return {
              ...farmLot,
              typeStatePhenologicalName: "---",
              StpPercentage: "---",
              DateBeginharvest: "---",
              DateEndharvest: "---",
              WptProjectedJabas: "---",
            };
          }
        }),
      );

      // Overwrite the FarmLots array with the newly enhanced array
      // Using Vue.set or reassignment to guarantee reactivity trigger
      this.$set(this.ObjProducer, "FarmLots", enhancedFarmLots);
    },
    refresh(item) {
      console.log("refresh");
      this.$emit("refresh", item);
      console.log(item);
    },
    save(item) {
      if (!this.ObjProducer || !this.ObjProducer.PrdID) {
        this.$fun.alert("Debe seleccionar un Productor", "warning");
        return;
      }

      if (!item.BeginDateContract) {
        this.$fun.alert(
          "Debe ingresar la Fecha de Inicio de Contrato",
          "warning",
        );
        return;
      }

      if (!item.EndDateContract) {
        this.$fun.alert("Debe ingresar la Fecha de Fin de Contrato", "warning");
        return;
      }

      if (this.$moment(item.EndDateContract).isBefore(item.BeginDateContract)) {
        this.$fun.alert(
          "La Fecha de Fin no puede ser menor a la Fecha de Inicio",
          "warning",
        );
        return;
      }

      // Si pasa la validación, asignamos y guardamos
      item.PrdID = this.ObjProducer.PrdID;
      item.PrdCardName = this.ObjProducer.PrdCardName;
      item.UsrCreateID = this.$fun.getUserID();
      item.save();
    },
    rowSelected(item) {
      if (item.length == 0) {
        this.ObjProducer = [];
      }
    },
    formatDate(date) {
      if (!date) return "";
      return this.$moment(date).format(
        this.$const.FormatDateView || "DD/MM/YYYY",
      );
    },
    getStatusColor(status) {
      if (status == 1) return "success"; // Verde
      if (status == 2) return "error"; // Rojo
      if (status == 3) return "warning"; // Amarillo
      return "grey";
    },
  },
};
</script>
<style scoped>
/* Asegurar que las celdas y cabeceras de la tabla no colapsen y causen superposición, especialmente cuando hay muchas columnas */
::v-deep .v-data-table > .v-data-table__wrapper > table > thead > tr > th {
  white-space: nowrap;
}

::v-deep .v-data-table > .v-data-table__wrapper > table > tbody > tr > td {
  white-space: nowrap;
}
</style>
