<template>
  <div>
    <s-toolbar
      @save="save()"
      @close="close()"
      save
      close
      label="Reception Surveillance"
    />
    <v-card>
      <v-card-text style="margin-left: 20px">
        <v-row>
          <v-col cols="6" md="6" class="s-col-form">
            <p>Schedule Date: {{ item.cDateHarvestSchedule }}</p>
          </v-col>
          <v-col cols="6" md="6" class="s-col-form">
            <p>Processing Plant: {{ item.cProcessingPlant }}</p>
          </v-col>
          <v-col cols="6" md="6" class="s-col-form" style="margin-top: -15px">
            <p>Nro. Schedule: {{ item.cHarvestNumberProgramming }}</p>
          </v-col>
          <v-col cols="6" md="6" class="s-col-form" style="margin-top: -15px">
            <p>Packer: {{ item.cBaler }}</p>
          </v-col>
        </v-row>

        <v-row style="margin-top: -10px">
          <!-- Inicio Fundo/User -->
          <div class="col-md-5 col-sm-5" style="height: 280px">
            <v-col cols="12" md="12" style="margin-left: -25px">
              <v-toolbar
                dense
                style=" height: 28px; -webkit-box-shadow: 2px 1px 0px 0px rgb(0 0 0 / 10%), 0px 0px 0px 0px rgb(0 0 0 / 4%), 0px 1px 0px 0px rgb(0 0 0 / 2%); border-radius: 5px; col-md-6;"
              >
                <v-toolbar-title style="height: 38px"
                  >Fund / User</v-toolbar-title
                >
              </v-toolbar>
              <v-col cols="12" md="12" style="margin-top: 0px">
                <p>Producer:</p>
              </v-col>
              <v-col cols="12" md="12" style="margin-top: -35px">
                <p>Fund/ Maquilador: {{ item.cNameFund }}</p>
              </v-col>

              <v-col cols="12" md="12" style="margin-top: -35px">
                <p>Codigo Senasa: {{ item.cSenasaCode }}</p>
              </v-col>

              <v-col cols="12" md="12" style="margin-top: -35px">
                <p>Procedencia: {{ item.cNameOrigin }}</p>
              </v-col>

              <v-col cols="12" md="12" style="margin-top: -35px">
                <p>Cultivo:</p>
              </v-col>

              <v-col cols="12" md="12" style="margin-top: -35px">
                <p>Tipo Cultivo:</p>
              </v-col>

              <v-col cols="12" md="12" style="margin-top: -35px">
                <p>Localidad:</p>
              </v-col>

              <v-col cols="12" md="12" style="margin-top: -35px">
                <p>Zona:</p>
              </v-col>

              <v-col cols="12" md="12" style="margin-top: -35px">
                <p>Sub Zona:</p>
              </v-col>

              <v-col cols="12" md="12" style="margin-top: -35px">
                <p>Direccion:</p>
              </v-col>
            </v-col>
          </div>
          <!-- Fin Fundo/User -->

          <div class="col-md-7 col-sm-7" style="margin-top: 0px">
            <!--INICIO DOCUMENTOS-->
            <v-col cols="12" md="12" style="margin-left: -25px">
              <v-toolbar
                dense
                style=" margin-bottom: 15px; height: 28px; -webkit-box-shadow: 2px 1px 0px 0px rgb(0 0 0 / 10%), 0px 0px 0px 0px rgb(0 0 0 / 4%), 0px 1px 0px 0px rgb(0 0 0 / 2%); border-radius: 5px; col-md-6;"
              >
                <v-toolbar-title style="height: 38px"
                  >Documents</v-toolbar-title
                >
              </v-toolbar>
              <v-row>
                <div
                  class="col-lg-4 col-md-4 col-sm-4 col-xs-6"
                  style="margin-top: "
                >
                  <s-date
                    label="Fecha de Cosecha"
                    v-model="item.cDateHarvest"
                  ></s-date>
                </div>

                <div
                  class="col-lg-4 col-md-4 col-sm-4 col-xs-6"
                  style="margin-top: "
                >
                  <s-text
                    label="Nro. Guia de Cosecha"
                    type="text"
                    v-model="item.cNumberHarvestGuide"
                    :mask="'###-###############'"
                  />
                </div>

                <div
                  class="col-lg-4 col-md-4 col-sm-4 col-xs-6"
                  style="margin-top: "
                >
                  <s-text
                    label="Nro. Guia de Remision"
                    type="text"
                    v-model="item.cNumberReferralGuide"
                    :mask="'###-###############'"
                  />
                </div>

                <div
                  class="col-lg-4 col-md-4 col-sm-4 col-xs-6"
                  style="margin-top: -15px"
                >
                  <s-text
                    label="Nro. Guia de Remision Transportista"
                    type="text"
                    v-model="item.cCarrierReferralGuide"
                    :mask="'###-###############'"
                  />
                </div>
                <div
                  class="col-lg-4 col-md-4 col-sm-4 col-xs-6"
                  style="margin-top: -15px"
                >
                  <s-text
                    label="Precinto Sunshine"
                    type="text"
                    v-model="item.cSunshineSeal"
                  />
                </div>

                <div
                  class="col-lg-4 col-md-4 col-sm-4 col-xs-6"
                  style="margin-top: -15px"
                >
                  <s-text
                    label="Precinto Senasa"
                    type="text"
                    v-model="item.cSenasaSeal"
                  />
                </div>

                <div class="col-md-12">
                  <s-textarea
                    style="margin-top: -15px;"
                    v-model="item.cObservations"
                    label="Observaciones"
                  ></s-textarea>
                </div>
              </v-row>
            </v-col>
          </div>
          <!--FIN DOCUMENTOS-->

          <!-- Inicio Vehicle -->
          <div class="col-md-5 col-sm-5">
            <v-col cols="12" md="12" style="margin-left: -25px">
              <v-toolbar
                dense
                style=" height: 28px; -webkit-box-shadow: 2px 1px 0px 0px rgb(0 0 0 / 10%), 0px 0px 0px 0px rgb(0 0 0 / 4%), 0px 1px 0px 0px rgb(0 0 0 / 2%); border-radius: 5px; col-md-6;"
              >
                <v-toolbar-title style="height: 38px">Vehicle</v-toolbar-title>
              </v-toolbar>
              <table border="0" style="margin-top: 10px">
                <tr>
                  <td style="text-align: right">No. Placa:</td>
                  <td style="text-align: right; width: 50px">
                    {{ item.cLicensePlate }}
                  </td>
                </tr>
                <tr>
                  <td style="text-align: right">Fec. Ingreso:</td>
                  <td style="text-align: right; width: 50px">
                    {{ item.cLicensePlate }}
                  </td>
                </tr>
                <tr>
                  <td style="text-align: right">Hora Ingreso:</td>
                  <td style="text-align: right; width: 50px">
                    {{ item.cLicensePlate }}
                  </td>
                </tr>
              </table>

            </v-col>
          </div>
          <!-- Fin Vehicle -->

          <div class="col-md-7 col-sm-7" style="margin-top: -40px">
            <!--INICIO CAPATAZ-->
            <v-col cols="12" md="12" style="margin-left: -25px">
              <v-toolbar
                dense
                style=" margin-bottom: 15px; height: 28px; -webkit-box-shadow: 2px 1px 0px 0px rgb(0 0 0 / 10%), 0px 0px 0px 0px rgb(0 0 0 / 4%), 0px 1px 0px 0px rgb(0 0 0 / 2%); border-radius: 5px; col-md-6;"
              >
                <v-toolbar-title style="height: 38px"
                  >Control de Jabas por Capataz</v-toolbar-title
                >
              </v-toolbar>
              <v-row>
                <s-crud
                  class="ag-theme-alpine"
                  :filter="filter"
                  :config="config"
                  height="100px" ref='crudi'
                  :noSearch="true"
                  :noFooter="true"
                  edit
                  add-no-function
                  @rowSelected="rowSelected($event)"
                  sortable
                  @edit="addJabas()"
                >
                </s-crud>

                <v-dialog
                  v-if="openDialog"
                  v-model="openDialog"
                  persistent
                  max-width="250"
                  transition="dialog-bottom-transition"
                >
                  <v-card rounded="" style="display: flex;">
                    <v-toolbar text dense dark color="primary" max-width="60">
                      <v-btn icon dark @click="openDialog = false">
                        <v-icon>mdi-close</v-icon>
                      </v-btn>
                      <v-toolbar-title>
                        {{ this.cGangID }}
                      </v-toolbar-title>
                    </v-toolbar>
                    <v-col lg="12" style="max-width: 100px;"> 
                      <s-text style="width: 160px;" placeholder="Cant. Jabas" number autofocus  @keyupEnter="saveCantJabas()" v-model="itemJaba.cHarvestedCotsQuantity"> </s-text>
                    </v-col>
                  </v-card>
                </v-dialog>
              </v-row>
            </v-col>
          </div>
        </v-row>
      </v-card-text>
    </v-card>
  </div>
</template>

<script>
//Component
import SCrud                    from '@/components/Utils/SCrud.vue';
import SText                    from "@/components/Utils/SText.vue";

//Service
import _sReceptionService       from "@/services/Technicalassistance/ReceptionSurveillanceService";
import _sReceptionServiceGang   from "@/services/Technicalassistance/ReceptionSurveillanceGangService";


export default {
  components: {
    SText,
    SCrud,
  },
  props: {
    value: {
      required: false,
      default:  "",
    },
  },
  data() {
    return {
      //item: this.defaultReception(),
      item: {
        RecID:                       0,
        cHarvestNumberProgramming:  "",
        cDateHarvestSchedule:       "",
        cNameFund:                  "",
        cSenasaCode:                "",
        cNameOrigin:                "",
        cLicensePlate:              "",
        cDateHarvest:               "",
        cNumberHarvestGuide:        "",
        cNumberReferralGuide:       "",
        cSenasaSeal:                "",
        cSunshineSeal:              "",
        cProcessingPlant:           "",
        cBaler:                     "",
        cObservations:              "",
        cPSeudoEstate:              "",
        cCarrierReferralGuide:      "",
      },
      itemJaba: {
        cGangID: 0,
      },
      filter: {
        cHarvestNumberProgramming: this.value,
      },
      config: {
        service: _sReceptionServiceGang,
        model: {
          cGangID: "ID",
        },
        headers: [
          { text: "ID",               value: "cGangID" },
          { text: "Nro Cuadrilla",    value: "cNumberGang" },
          { text: "Capataz",          value: "cForemanDni" },
          { text: "Lote Nro.",        value: "cLot" },
          { text: "Jabas Prog..",     value: "cQuantityOfJabas" },
          { text: "Jabas Cosechadas", value: "cHarvestedCotsQuantity" },
        ],
        desserts: [],
      },

      selected: {},
      openDialog: false,
      cHarvestedCotsQuantity: 0,
      cGangID: 0,
    };
  },
  created() {
    this.initialize();
  },
  watch: {
    value() {
      console.log("value",this.value);
      this.initialize();
    },
    dialog(val) {
      
      val || this.close();
    },
  },
  computed: {},
  methods: {
    initialize() {
      console.log(this.value)
      if (this.value != null) {
        _sReceptionService
          .GetRecord(
            { cHarvestNumberProgramming: this.value },
            this.$fun.getUserID()
          )
          .then((r) => {
            console.log(r.data);
            this.item = r.data;
            console.log(this.item);
            this.returnObject();
          });
      } else this.item = this.defaultReception();

      this.filter.cHarvestNumberProgramming = this.value;
    },
    rowSelected(item) {
      this.selected = item;
    },
    addJabas() {
      this.itemJaba.cGangID = this.selected.length > 0 ? this.selected[0].cGangID : 0;
      this.openDialog = true;
    },
    saveCantJabas(){
      _sReceptionServiceGang.SaveGang(this.itemJaba, this.$fun.getUserID()).then((r) => {
          this.itemJaba.cCantJabasCosechadas = 0;
          this.$fun.alert("Guardado Correctamente", "success");
          this.$refs.crudi.refresh();
          this.openDialog = false;
        });
    },

    defaultReception() {
      return {
        RecID:                       0,
        cHarvestNumberProgramming:  "",
        cDateHarvestSchedule:       "",
        cNameFund:                  "",
        cSenasaCode:                "",
        cNameOrigin:                "",
        cLicensePlate:              "",
        cDateHarvest:               "",
        cNumberHarvestGuide:        "",
        cNumberReferralGuide:       "",
        cSenasaSeal:                "",
        cSunshineSeal:              "",
        cProcessingPlant:           "",
        cBaler:                     "",
        cObservations:              "",
        cPSeudoEstate:              "",
        cCarrierReferralGuide:      "",
      };
    },
    returnObject() {
      this.$emit("returnObject", this.item);
    },
    close() {
      this.defaultReception.RecID = 0;
      console.log(this.defaultReception);
      //this.initialize();
      this.$emit("close");
    },
    validated(item) {

      let isValid = false;
      let message = "";

      isValid = item.cNumberHarvestGuide !== null && item.cNumberHarvestGuide.length > 0;
      if (!isValid) message = "Ingrese Nro. Guia de Cosecha";
      else {
        isValid = item.cNumberReferralGuide !== null && item.cNumberReferralGuide.length > 0;
        if (!isValid) message = "Ingrese Nro. Guia de Remision";
        else{
            isValid = item.cCarrierReferralGuide !== null && item.cCarrierReferralGuide.length > 0;
            if (!isValid) message = "Ingrese Nro. Guia de Remision Transportista";
        }
      }

      if (!isValid) this.$fun.alert(message, "warning");

      return isValid;
    },

    save() {
      if (this.validated(this.item)) {
        this.$fun.alert("Seguro de Guardar?", "question").then((val) => {

            if (val.value) {
                _sReceptionService.SaveReception(this.item, this.$fun.getUserID()).then((r) => {
                  this.$fun.alert("Guardado Correctamente", "success");
                  this.$emit("save", r.data);
                  this.close();
                });
            }
           
         });
        
      }
    },
  },
};
</script>
