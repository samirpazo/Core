<template>
  <div>
    <v-row>
      <v-col
        ><s-crud
          :filter="filterRequirement"
          expandDetail
          add-no-function
          height="auto"
          title="Requerimiento de Servicios"
          edit
          add
          remove
          excel
          pdf
          :config="config"
        >
          <template v-slot:expanded="{ item }">
            <div style=" margin-top:6px;"><b style="font-size:16px;margin-right:3px;">Comentario: </b> {{ item.ReqObservation }}</div>
            <v-row
              ><v-col style="padding:0px;">
                <v-data-table dense :headers="headersDetail" item-key="name" class="elevation-1"></v-data-table>
              </v-col>
            </v-row>
          </template>
          <template v-slot:filter>
            <div>
              <v-col style="padding-top:0px;padding-bottom:0px;">
                <v-row justify="center">
                  <v-col lg="2"> <s-select-definition clearable label="Estados" :def="1128"></s-select-definition></v-col>
                  <v-col lg="2"> <s-select-campaign label="Campaña"> </s-select-campaign></v-col>
                  <v-col lg="3"> <s-select-area v-model="filterRequirement.AreID" label="Área"> </s-select-area></v-col>

                  <v-col lg="2"> <s-date v-model="filterRequirement.BeginDate" label="Fecha Inicio"></s-date></v-col>
                  <v-col lg="2"> <s-date v-model="filterRequirement.EndDate" label="Fecha Fin"></s-date></v-col>
                </v-row>
              </v-col>
            </div>
          </template> </s-crud
      ></v-col>
    </v-row>
  </div>
</template>

<script>
import _sRequirement from "../../../services/Logistics/RequirementService";
export default {
  name: "RequirementService",
  components: {},
  props: {},

  data: () => ({
    filterRequirement: { BeginDate: null, EndDate: null },
    config: {
      model: {
        ReqDocumentNumber: "ID",
      },
      service: _sRequirement,
      headers: [
        { text: "N° Requerimiento", value: "ReqDocumentNumber", sortable: false },
        { text: "Fecha", value: "MltBeginHour", sortable: false },
        { text: "Campaña", value: "CmpName", sortable: false },
        { text: "Solicitante", value: "UsrName", sortable: false },
        { text: "Área", value: "AreName", sortable: false },
        { text: "F. Autoriz", value: "MltEndHour", sortable: false },
        { text: "F.Cancel", value: "MltEndHour", sortable: false },
        { text: "F. Atención", value: "MltPriceDefault", sortable: false },
        { text: "Orden Compra", value: "MltDiscountDefault", sortable: false },
        { text: "Estado", value: "ReqStatus", sortable: false },
      ],
    },

    //service: Service,
    headersDetail: [
      { text: "Descripción", value: "TypeMealText", sortable: false },
      { text: "Centro de Costo", value: "MltBeginHour", sortable: false },
      { text: "Tipo de Costo", value: "MltEndHour", sortable: false },
      { text: "Linea de Negocio", value: "MltEndHour", sortable: false },
      { text: "Proyecto", value: "MltEndHour", sortable: false },
      { text: "N° Orden", value: "MltEndHour", sortable: false },
      { text: "Fecha Orden", value: "MltEndHour", sortable: false },
      { text: "Estado", value: "MltPriceDefault", sortable: false },
    ],
  }),
  methods: {},
  created() {
    this.filterRequirement.BeginDate = this.$moment().format("YYYY-MM-DD");
    this.filterRequirement.EndDate = this.$moment().format("YYYY-MM-DD");
  },
};
</script>
