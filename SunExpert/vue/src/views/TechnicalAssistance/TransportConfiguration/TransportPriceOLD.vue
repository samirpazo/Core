<template>
  <div>
    <v-container>
      <v-row>
        <v-col cols="12">
          <v-row style="margin-top: 4px;">
            <v-col cols="12" lg="12" md="12">
              <template>
                <v-card>
                  <v-data-table
                    item-key="ZonID"
                    dense
                    :items="itemsZon"
                    :headers="headersZon"
                    v-model="selectedZon"
                    :items-per-page="5"
                    @click:row="rowClickZon">
                  </v-data-table>
                </v-card>
              </template>
            </v-col>

            <v-col cols="12" lg="12" md="12">
              <template>
                <s-crud
                  :config="configCrud"
                  :filter="filter"
                  edit
                  add
                  @addEvent="AddEvent()"
                  @save="save($event)"
                  search-input
                  ref="crudTransportPrice"
                  title="Configuracion de Precios"
                  @EditEvent="EditEvent()"
                  @rowSelected="rowSelected($event)"
                  no-full
                >
                  <template v-slot:filter>
                    <v-container>
                      <v-row justify="center">
                        <v-col
                          lg="8"
                          md="8"
                          cols="12"
                          style="margin-bottom: 15px;"
                        >
                          <s-select-definition
                            v-model="filter.TypeCultive"
                            label="Cultivo"
                            :def="1173"
                          >
                          </s-select-definition>
                        </v-col>
                      </v-row>
                    </v-container>
                  </template>

                  <template slot-scope="props">
                    <v-container>
                      <v-row justify="center">
                        <v-col lg="4" md="4" cols="12">
                          <s-select-definition
                            v-model="props.item.TypeCultive"
                            label="Cultivo"
                            :def="1173"
                            :disabled="disabled"
                            @input="GetParameters(props.item)"
                          >
                          </s-select-definition>
                        </v-col>

                        <v-col lg="4" md="4" cols="12">
                          <s-select-definition
                            v-model="props.item.TypeCoste"
                            :def="1229"
                            label="Costo"
                            :disabled="disabled"
                            @input="GetParameters(props.item)"
                          >
                          </s-select-definition>
                        </v-col>

                        <!-- 
                          @input="GetParameters(props.item)"
                          <v-col cols="4" lg="2" md="2"> -->
                        <!-- <v-checkbox
                              style="margin:0px;padding:0px;"
                              label="Configurar Precio por Zona"
                              color="success"
                              v-model="chkZon"
                              @click="valueChk()"
                              
                            >
                            
                            </v-checkbox> -->
                        <!-- </v-col> -->
                      </v-row>

                      <v-row justify="center">
                        <v-col
                          lg="4"
                          md="4"
                          cols="12"
                          v-for="item in itemsParameters"
                          style="display: flex;"
                        >
                          <!-- {{item}} -->

                          <s-select-definition
                            :label="item.TspName"
                            :def="item.TspValue"
                            v-if="
                              item.TypeTransportParamName ==
                                's-select-definition'
                            "
                            v-model="item.TspValueNumber"
                          ></s-select-definition>

                          <s-text
                            v-if="item.TypeTransportParamName == 's-text'"
                            :label="item.TspName"
                            v-model="item.TspValueNumber"
                          >
                          </s-text>
                          <span style="display: contents;">
                            <v-checkbox v-model="item.TspCalculate">
                            </v-checkbox>
                            <v-checkbox v-model="item.TspCalculateAditional">
                            </v-checkbox>
                          </span>
                        </v-col>
                      </v-row>

                      <v-row justify="center" style="margin-top: -20px;">
                        <!-- <v-col lg="3" md="3" cols="4" @click="valueChkRoute()">
                          <v-checkbox label="Aplica Vehiculo"> </v-checkbox>
                        </v-col> -->
                        <!-- <v-col lg="3" md="3" cols="4" @click="valueChkRoute()">
                          <v-checkbox label="Aplica Ruta"> </v-checkbox>
                        </v-col>

                        <v-col lg="3" md="3" cols="4" @click="valueChkRoute()">
                          <v-checkbox label="Aplica Rango"> </v-checkbox>
                        </v-col> -->
                      </v-row>

                      <!-- 

                      <v-row justify="center" style="margin-top: -20px;">
                        <v-col lg="2" md="2" cols="6">
                          <s-text label="Ruta Inicio (Km)" number></s-text>
                        </v-col>
                        <v-col lg="2" md="2" cols="6">
                          <s-text label="Ruta Fin (Km)" number></s-text>
                        </v-col>

                        <v-col lg="2" md="2" cols="6">
                          <s-text label="Rango Inicio (Unidad)" number></s-text>
                        </v-col>
                        <v-col lg="2" md="2" cols="6">
                          <s-text label="Rango Fin (Unidad)" number></s-text>
                        </v-col>
                        <v-col lg="2" md="2" cols="6">
                          <s-text label="Capacidad" number></s-text>
                        </v-col>

                        <v-col lg="2" md="2" cols="4">
                          <s-text
                            v-model="props.item.cPrice"
                            label="Precio"
                            decimal
                          ></s-text>
                        </v-col>

                        <v-col lg="2" md="2" cols="4">
                          <s-text
                            v-model="props.item.cPrice"
                            label="Adicional"
                            decimal
                          ></s-text>
                        </v-col>
                      </v-row> -->

                      <!-- <v-col
                            lg="3"
                            md="3"
                            xl="3"
                            sm="3"
                            class="s-col-form"
                            cols="6"
                          >
                            <s-select-generic
                              v-model="props.item.cVehicleID"
                              label="Tipo Vehiculo"
                              itemtext="cDescription"
                              itemvalue="cCodeVeh"
                              id="cDescription"
                              :config="configVehicle"
                              @input="inputVehicle($event)"
                        
                            >
                            </s-select-generic>
                          </v-col> -->
                      <!-- <v-col
                            lg="1"
                            md="1"
                            xl="1"
                            sm="1"
                            class="s-col-form"
                            cols="6"
                          >
                            <s-text
                              v-model="cCapacity"
                              label="Capacidad"
                              disabled
                            ></s-text>
                          </v-col> -->

                      <!-- <v-col
                            lg="2"
                            md="2"
                            xl="2"
                            sm="2"
                            class="s-col-form"
                            cols="6"
                          >
                            <s-select-definition
                              v-model="props.item.cTypeTripID"
                              :def="1200"
                              label="Tipo de Viaje"
                            >
                            </s-select-definition>
                          </v-col> -->

                      <v-row style="margin-bottom: 10px;">
                        <!-- <v-col
                          lg="3"
                          md="3"
                          xl="3"
                          sm="3"
                          class="s-col-form"
                          cols="4"
                        >
                          <s-select-definition
                            v-model="props.item.cKmRouteID"
                            :def="1197"
                            label="Ruta (Km)"
                          >
                          </s-select-definition>
                        </v-col> -->

                        <!-- <v-col
                          lg="3"
                          md="3"
                          xl="3"
                          sm="3"
                          class="s-col-form"
                          cols="4"
                        >
                          <s-text
                            v-model="props.item.cPriceAditional"
                            label="Precio Adicional"
                            decimal
                          ></s-text>
                        </v-col> -->
                        <!-- <s-text
                          v-model="props.item.Tp"
                          label="ID"
                          number
                          hidden
                        ></s-text> -->
                      </v-row>
                    </v-container>
                  </template>
                  <template v-slot:SecStatus="{ row }">
                    <v-chip
                      x-small
                      :color="row.SecStatus == 1 ? 'info' : 'warning'"
                    >
                      {{ row.SecStatus == 1 ? "Activo" : "Inactivo" }}
                    </v-chip>
                  </template>
                </s-crud>
              </template>
            </v-col>
          </v-row>
          <!-- </v-card> -->
        </v-col>
      </v-row>
    </v-container>
  </div>
</template>
<script>
//Service
import _sTransportPriceService from "../../../services/Technicalassistance/TransportPriceService";

export default {
  components: {},
  props: {},
  data: () => ({
    itemsParameters: [],
    itemsDataType: [],
    selected: {},
    execute: true,
    disabled: false,

    filter: { TypeCultive: 0, ZonID: 0 },

    itemsZon: [],
    headersZon: [
      { text: "Codigo", value: "ZonID", width: 10 },
      { text: "Zona", value: "ZonName", width: 500 },
    ],
    selectedZon: [],
    ZonID: 0,
  }),

  created() {

    _sTransportPriceService
        .GetZon(
          this.$fun.getUserID()
        )
        .then((r) => {
          this.itemsZon = r.data;
    });
  },

  computed: {
    configCrud() {
      return {
        service: _sTransportPriceService,
        model: {
          TrpID: "ID",
          SecStatus: "",
        },
        headers: [
          /* { text: "Zona", value: "ZonName", width: 20 }, */
          { text: "Cultivo", value: "TypeCultiveName", width: 20 },
          { text: "Costo", value: "TypeCosteName", width: 20 },
          { text: "Estado", value: "SecStatus", width: 30 },
        ],
      };
    },
  },
  methods: {
    rowClickZon: function(item, row) {
      this.selectedZon = [item];
      this.filter.ZonID = this.selectedZon[0].ZonID;
      this.ZonID = this.selectedZon[0].ZonID;
    },

    rowSelected(val) {
      this.selected = val[0];
      console.log("rowSelected", this.selected);
    },

    GetParameters(item) {
      if (this.execute == true) {
        _sTransportPriceService
          .GetParameters(
            {
              TypeCultive: item.TypeCultive,
              TypeCoste: item.TypeCoste,
              ZonID: item.ZonID,
              Execute: this.execute,
            },
            this.$fun.getUserID()
          )
          .then((r) => {
            this.itemsParameters = r.data;
          });
      }
      //this.itemsParameters.TspNameFull = this.itemsParameters.map((task) => task.TspName );

      /*  this.itemsParameters.TypeValueNameFull = [
                ...new Map(this.itemsParameters.map(
                    (item) => [item["TypeValueName"], item]
                )).values(),
            ];

            this.itemsDataType = this.itemsParameters.TypeValueNameFull.filter((x) => x.TypeValueName)
            console.log("itemsDataType",this.itemsDataType);

            console.log("task_names", this.itemsParameters); */

      //console.log("itemsParameters", this.itemsParameters);
    },

    EditEvent(val) {
      this.disabled = true;
      this.itemsParameters = []; //Vaciamos el Objeto
      this.execute = false;

      _sTransportPriceService
        .GetParameters(
          {
            TypeCultive: 0,
            TypeCoste: 0,
            ZonID: 0,
            Execute: this.execute,
            TrpID: this.selected.TrpID,
          },
          this.$fun.getUserID()
        )
        .then((r) => {
          this.itemsParameters = r.data;
          console.log("Editar items", this.itemsParameters);
        });
    },

    AddEvent() {
      this.disabled = false;
      this.itemsParameters = []; //Vaciamos el Objeto
      this.execute = true;
    },

    isValidatedHeader(val) {
      var isValidated = true;

      if (this.ZonID  == 0 || this.ZonID == undefined || this.ZonID == null) {
        this.$fun.alert("Debe especificar Zona", "warning");
        isValidated = false;
        return;
      }

      /* if (typeof val.ZonID == "object") {
        this.$fun.alert("Debe especificar Zona", "warning");
        isValidated = false;
        return;
      } */

      if (val.TypeCultive == null) {
        this.$fun.alert("Debe especificar Cultivo", "warning");
        isValidated = false;
        return;
      }

      if (val.TypeCoste == null) {
        this.$fun.alert("Debe especificar Costo", "warning");
        isValidated = false;
        return;
      }

      if (this.itemsParameters.length == 0) {
        this.$fun.alert(
          "Debe especificar Parámetros para la Configuracion",
          "warning"
        );
        isValidated = false;
        return;
      }

      return isValidated;
    },
    isValidatedItems() {
      var isValidated = true;
      this.itemsParameters.forEach((element) => {
        console.log(element);
        //Agregar Validaciones
      });

      return isValidated;
    },

    save(val) {

      console.log("Guardar", val);

      if (!this.isValidatedHeader(val)) {
        return;
      }
      if (!this.isValidatedItems()) {
        return;
      }

      val.ZonID = this.ZonID;
      val.SecStatus = 1;
      val.UsrCreateID = this.$fun.getUserID();

      this.itemsParameters.forEach((element) => {
        element.TrdName = element.TspName;
        element.TrdValueNumber = element.TspValueNumber;
        if (element.TspValueNumber == undefined) {
          element.TspValueNumber = 0;
        }
        element.UsrCreateID = this.$fun.getUserID();
      });

      val.items = this.itemsParameters;
      val.save();

      console.log("Guardar", val);
    },


    /*  valueChkRoute() {
      if (this.chkRoute) {
        this.chkRoute = false;
      } else {
        this.chkRoute = true;
      }
    }, */

    //Guardamos
    /*    save(item) {
      var items = [item];
      items.forEach((element) => {
        element.cCapacity = this.cCapacity;
        element.cCodeID = item.cTransportPriceID;
        element.UserCreateID = this.$fun.getUserID();
        element.cChkZon = this.chkZon ? 1 : 0;
      });

      item = items[0];
      console.log(item);

      this.$fun.alert("Seguro de Guardar?", "question").then((val) => {
        if (val.value) {
          _sTransportPriceService
            .savePrice(item, this.$fun.getUserID())
            .then((r) => {
              this.$fun.alert("Guardado Correctamente", "success");
              this.$refs.crudTransportPrice.refresh();
            });
        }
      });
    }, */

    /*   inputVehicle(val) {
      _sTransportPriceService
        .GetVehicleCapacity(val, this.$fun.getUserID())
        .then((r) => {
          this.cCapacity = r.data;
        });
    },

    //Prueba
    valueChk() {
      if (this.chkZon == false) {
        this.$fun.alert(
          "Para registrar un precio General deben estar Inactivos las configuraciones por Zona segun Cultivo, Si quiere ahorrarse el tiempo, Proceda a grabar y el sistema por hara port ti, Gracias por Confiar en nosotros",
          "warning"
        );
      }
    },

    verifycZonID(val) {
      //Si Codigo Zona es 0=null, no seleecionamos el CheckBox
      console.log(val[0]);

      if (val[0] !== undefined) {
        if (val[0].cZonID == null) {
          this.chkZon = false;
        } else {
          this.chkZon = true;
        }
      }
    }, */
  },
};
</script>
