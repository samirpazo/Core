<template>
  <div>
    <s-crud
      title="Registro de cámaras de embarque"
      :config="config"
      add
      @save="save($event)"
      edit
      :filter="filter"
    >
      <template v-slot:filter>
        <v-container>
          <v-row justify="center" class="s-col-form">
            <v-col cols="12" lg="4" md="6">
              <s-date 
              v-model="filter.DateBegin"
              label="Fecha Inicio"></s-date>
            </v-col>
            <v-col cols="12" lg="4" md="6">
              <s-date
              v-model="filter.DateEnd" 
              label="Fecha Fin"></s-date> 
            </v-col>
          </v-row>
        </v-container>
      </template>

      <template scope="props">
        <v-container>
          <v-row
            justify="center"
            style="padding-bottom: 30px; padding-top: 10px"
          >
            <v-col justify="center" cols="12" md="12">
              <s-scanner-qr
                :config="configScann"
                :autofocus="false"
                return-object
                @onValue="onValue($event)"
                @onData="onData($event)"
                :readonly="false"
              ></s-scanner-qr>
            </v-col>
          </v-row>
          <v-row> </v-row>
          <v-container>
            <v-row justify="center">
              <v-col cols="12" lg="4" md="6" class="s-col-form">
                <v-chip dark color="light-green darken-2" style="display: inline-block" small
                  >Ingreso/Salida (Camara)</v-chip  
                >
                <v-switch
                  style="display: inline"
                  v-model="FbcStatusValue"
                  label="salida"
                  color="blue"
                  value="red"
                ></v-switch>
              </v-col>

              <v-col cols="12" lg="4" md="6" class="s-col-form">
                <s-select-definition :def="1345" label="Cámara" v-model="props.item.TypeChamber">
                </s-select-definition>
              </v-col>
              <v-col cols="12" lg="4" md="6"  class="s-col-form">
                <s-select-definition :def="1346" label="Posición de cámara" v-model="props.item.TypeChamberPosition">
                </s-select-definition>
              </v-col>
              <v-col cols="12" lg="4" md="6"  class="s-col-form">
                <s-date v-model="props.item.FbcDate" label="Fecha"></s-date>
              </v-col>
              <v-col cols="12" lg="4" md="6" class="s-col-form">
                <s-select-definition
                  v-model="props.item.TypeDestiny"
                  label="Tipo de destino"
                  :def="1343">
                </s-select-definition>
              </v-col>
              <v-col cols="12" lg="4" md="6"  class="s-col-form">
                <s-text
                  number
                  v-model="props.item.FbcQuantityBox"
                  label="Cantidad cajas"
                >
                </s-text>
              </v-col>
            </v-row>
            <v-row justify="center">
              <v-col cols="12" lg="12" md="12"  class="s-col-form">
                <s-textarea
                  v-model="props.item.FbcObservations"
                  label="Observaciones"
                ></s-textarea>
              </v-col>
            </v-row>
          </v-container>
        </v-container>
      </template>

      <template v-slot:Status="{ row }">
        <v-chip x-small :color="row.Status == 1 ? 'success' : 'primary'">
          {{ row.Status == 1 ? "En camara" : "No camara" }}
        </v-chip>
      </template>
    </s-crud>
  </div>
</template>

<script>
import _sBoardingChamber from "@/services/FrozenProduction/BoardingChamberService";
import _sMaturationTunnelPalletService from "@/services/FrozenProduction/MaturationTunnelPalletService.js";
import SSelectDefinition from "../../../components/Utils/SSelectDefinition.vue";

export default {
  components: { SSelectDefinition },
  data: () => ({
    configScann: {},
    ExpID: 0,
    FbcStatusValue: false,
    filter: {DateBegin:null, DateEnd:null},
    config: {
      service: _sBoardingChamber,
      model: {
        FbcID: "ID",
        FbcDate: "date",
        Status: "",
      },
      headers: [
        { text: "Estado", value: "Status", width: "10%", sorteable: true },
        { text: "ID", value: "FbcID", width: "10%", sorteable: true },
        { text: "Fecha", value: "FbcDate", width: "10%", sorteable: true },
        {
          text: "Destino",
          value: "TypeDestinyName",
          width: "10%",
          sorteable: true,
        },
        /* {
          text: "Linea Empaque",
          value: "UwoLinePackingID",
          width: "10%",
          sorteable: true,
        }, */
        {
          text: "Cámara",
          value: "TypeChamberName",
          width: "10%",
          sorteable: true,
        },
        {
          text: "Posición Cámara",
          value: "TypeChamberPositionName",
          width: "10%",
          sorteable: true,
        },
        /* {
          text: "Centro Producción",
          value: "UfdProductionCenter",
          width: "10%",
          sorteable: true,
        }, */
        {
          text: "Cant Cajas",
          value: "FbcQuantityBox",
          width: "10%",
          sorteable: true,
        },
        {
          text: "Cliente",
          value: "UwoCustomerID",
          width: "10%",
          sorteable: true,
        },
        /* {
          text: "Peso Neto",
          value: "ExpWeightNet",
          width: "10%",
          sorteable: true,
        },
        {
          text: "Peso Bruto",
          value: "ExpGrossWeight",
          width: "10%",
          sorteable: true,
        }, 
        {
          text: "Peso Descarte",
          value: "ExpDestareWeight",
          width: "10%",
          sorteable: true,
        },*/
        /* {
          text: "Presentación",
          value: "TypePresentationBox",
          width: "10%",
          sorteable: true,
        },
        {
          text: "Cultivo",
          value: "TypeCropName",
          width: "10%",
          sorteable: true,
        },
        {
          text: "Tipo Cultivo",
          value: "TypeCultiveName",
          width: "10%",
          sorteable: true,
        }, */
        // { text: "Variedad", value: "VrtName", width: "10%", sorteable: true },
      ],
    },
  }),

  methods: {
    onValue(val) {
      console.log("datos", val);
      if (val == "Sin datos" || isNaN(val)) {
        this.$fun.alert("El QR Leido no contiene datos", "warning");
      } else {
        console.log("codigo de la parihuela", val);

        this.ExpID = val;

        // _sMaturationTunnelPalletService
        //   .getMtp(val, this.$fun.getUserID())
        //   .then((r) => {
        //     if (r.status == 200) {
        //       console.log("datos traidos del servicio", r.data);
        //       this.MtpID = r.data.MtpID;
        //       this.itemsDetailPallet.push(r.data);
        //       this.getMainData(); // ejecutamos la funcion para acceder a los datos
        //       console.log("Datos almacenados", this.itemsDetailPallet);
        //     }
        //   });
      }
    },

    onData(val) {},

    save(item) {
      item.FbcStatus = this.FbcStatusValue ? 2 : 1;
      item.ExpID = item.ExpID ? item.ExpID : this.ExpID;

      item.UsrUpdateID = this.$fun.getUserID();
      item.UsrCreateID = this.$fun.getUserID();
      console.log("datos a guardar", item);
      item.save();

      $this.$refs.crudChamber.refresh();
    },
  },
};
</script>