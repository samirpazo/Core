<template v-slot:no-data>
  <div>
    <v-container>
      <v-row>
        <v-col cols="12">
          <s-toolbar
            color="primary"
            dark
            label="Asistencia Cuadrilla"
          ></s-toolbar>
          <v-card>
            <v-row style="margin-top: 4px;">
              <v-col cols="12" lg="6" md="6">
                <template>
                  <s-crud
                    :single-row="false"
                    class="ag-theme-alpine"
                    ref="gridAssitence01"
                    height="350px"
                    :filter="filter"
                    :config="configHarvester"
                    add
                    addNoFunction
                    @add="addHarvester()"
                    @rowSelected="selectedHarvester($event)"
                    title="Listado Asistencia de Cosechadores"
                    no-full
                  >
                    <template v-slot:filter>
                      <v-container>
                        <v-row style="margin-bottom: 10px;">
                          <v-col
                            lg="4"
                            md="4"
                            xl="4"
                            sm="4"
                            class="s-col-form"
                            cols="4"
                          >
                            <s-search-person-crews
                              ref="tbIasForeman"
                              return-object
                              @returnPerson="hadReturnHarvesterSearch($event)"
                              :autofocus="false"
                            />
                          </v-col>
                          <v-col
                            lg="8"
                            md="8"
                            xl="8"
                            sm="8"
                            class="s-col-form"
                            cols="8"
                          >
                            <s-select-generic
                              label="Capataz"
                              itemtext="cForemanName"
                              itemvalue="cForemanDni"
                              id="cForemanName"
                              :config="configForeman"
                              v-model="filter.cForemanDni"
                            >
                            </s-select-generic>

                           <!--  <s-select-foreman
                              clearable
                              full
                              label="Capataz"
                              v-model="filter.cForemanDni"
                            ></s-select-foreman> -->

                          </v-col>
                        </v-row>
                      </v-container>
                    </template>
                    <template v-slot:cAssistence="{ row }">
                      <v-simple-checkbox
                        hide-details=""
                        disabled=""
                        style="margin:0px;padding:0px;"
                        :value="row.cAssistence == 1 ? true : false"
                      >
                      </v-simple-checkbox>
                    </template>
                  </s-crud>
                </template>
              </v-col>

              <v-col cols="12" lg="6" md="6">
                <template>
                  <s-crud
                    class="ag-theme-alpine"
                    ref="gridAssitence02"
                    height="350px"
                    :filter="filter"
                    :config="configHarvesterList"
                    @rowSelected="selectedDelete($event)"
                    noSearch
                    title=""
                    no-full
                  >
                    <template v-slot:filter>
                      <v-container>
                        <v-row style="margin-bottom: -40px;">
                          <v-col
                            lg="6"
                            md="6"
                            xl="6"
                            sm="6"
                            class="s-col-form"
                            cols="6"
                          >
                            <s-select-generic
                              label="Fundo"
                              itemtext="FullDescription"
                              itemvalue="cFundID"
                              id="cFundID"
                              :config="configFundAsignement"
                              v-model="objFundAsignement"
                              return-object
                              @input="recargar($event)"
                            >
                            </s-select-generic>
                          </v-col>

                          <v-col cols="4" lg="4" md="4">
                            <v-checkbox
                              style="margin:0px;padding:0px;"
                              label="Asistencia Externa"
                              color="success"
                              v-model="chkAssistenceExtern"
                              @click="valueChkAssistenceExtern()"
                            >
                            </v-checkbox>
                          </v-col>

                          <v-col
                            lg="2"
                            md="2"
                            xl="2"
                            sm="2"
                            class="s-col-form"
                            cols="2"
                          >
                            <v-btn
                              style="margin-top: 6px; margin-left: -30px;"
                              small
                              block
                              color="primary"
                              @click="btnDelete()"
                            >
                              Eliminar
                            </v-btn>
                          </v-col>
                        </v-row>

                        <v-row
                          style="margin-bottom: 10px;"
                          v-if="chkAssistenceExtern == true"
                        >
                          <v-col
                            lg="4"
                            md="4"
                            xl="4"
                            sm="4"
                            class="s-col-form"
                            cols="4"
                          >
                            <s-text
                              label="Nro. Documento"
                              v-model="NumberDniExtern"
                              @keyupEnter="
                                btnGrabar(NumberDniExtern, namePersonExtern)
                              "
                            >
                            </s-text>
                          </v-col>

                          <v-col
                            lg="6"
                            md="6"
                            xl="6"
                            sm="6"
                            class="s-col-form"
                            cols="6"
                          >
                            <s-text
                              label="Persona"
                              v-model="namePersonExtern"
                              @keyupEnter="
                                btnGrabar(NumberDniExtern, namePersonExtern)
                              "
                            >
                            </s-text>
                          </v-col>
                          <v-col
                            lg="2"
                            md="2"
                            xl="2"
                            sm="2"
                            class="s-col-form"
                            cols="2"
                          >
                            <v-btn
                              style="margin-top: 15px; margin-left: -10px;"
                              small
                              block
                              color="primary"
                              @click="
                                btnGrabar(NumberDniExtern, namePersonExtern)
                              "
                            >
                              Grabar
                            </v-btn>
                          </v-col>
                          <!-- <v-data-table
                            :headers="configHarvester.headers"
                            :items="desserts"
                          >
                          </v-data-table> -->
                        </v-row>

                        <v-row
                          style="margin-bottom: 10px;"
                          v-if="chkAssistenceExtern == false"
                        >
                          <v-col
                            lg="4"
                            md="4"
                            xl="4"
                            sm="4"
                            class="s-col-form"
                            cols="4"
                          >
                            <s-search-person-crews
                              ref="tbIasPerson"
                              return-object
                              @returnPerson="hadReturnPerson($event)"
                              :autofocus="false"
                            />
                          </v-col>

                          <v-col
                            lg="6"
                            md="6"
                            xl="6"
                            sm="6"
                            class="s-col-form"
                            cols="6"
                          >
                            <s-text
                              disabled
                              label="Persona"
                              v-model="fullNamePerson"
                            >
                            </s-text>
                          </v-col>
                          <!-- <v-data-table
                            :headers="configHarvester.headers"
                            :items="desserts"
                          >
                          </v-data-table> -->
                        </v-row>
                      </v-container>
                    </template>
                  </s-crud>
                </template>
              </v-col>
            </v-row>
          </v-card>
        </v-col>
      </v-row>
    </v-container>
  </div>
</template>
<script>
//Service
import _sCrewsLoadAssistanceService from "../../../services/Technicalassistance/CrewsAssistanceLoadService";
import _sCrewsAssistanceService from "@/services/Technicalassistance/CrewsAssistenceService";

//Component
import SSelectGeneric from "@/components/Utils/SSelectGeneric.vue";
import SSearchPersonCrews from "@/components/Utils/CrewsAssistance/sSearchPersonCrews.vue";
import SSelectForeman from "@/components/HarvestSchedule/SSelectForeman";

export default {
  components: { SSelectGeneric, SSearchPersonCrews, SSelectForeman },
  data: () => ({

    objFundAsignement: [],
    configForeman: {},
    configFundAsignement: {},
    filter: {
      cForemanDni: "",
      cHarvestScheduleID: "",
    },
    /*  configHarvester: {
      service: _sCrewsLoadAssistanceService,
      model: {
        cHarvesterDni: "ID",
        cAssistence: "int",
      },
      headers: [
        { text: "Asistio", value: "cAssistence", width: 10 },
        { text: "Doc. Identidad", value: "cHarvesterDni", width: 30 },
        { text: "Cosechador", value: "cHarvesterName", width: 340 },
      ],
    }, */

    configHarvesterList: {
      service: _sCrewsAssistanceService,
      model: {
        cHarvesterID: "ID",
      },
      headers: [
        { text: "Doc. Identidad", value: "cHarvesterDni", width: 30 },
        { text: "Cosechador", value: "cHarvesterName", width: 240 },
        { text: "Cuadrilla", value: "cGangName", width: 100 },
      ],
    },

    selectionBefore: [],
    selectionDelete: [],

    listHarvester: {
      cPrsID: 0,
      cForemanDni: "",
      cHarvesterDni: "",
      cHarvesterName: "",
      cUserCreateID: 0,
      cExternal: 0,
      cHarvestScheduleID: "",
    },

    fullNamePerson: "",
    documento: "",
    chkAssistenceExtern: false,

    NumberDniExtern: "",
    namePersonExtern: "",
  }),

  created() {
    this.configForeman = {
      url: _sCrewsLoadAssistanceService.GetForeman(this.cSupervisorDoc),
      params: { search: "", requestID: this.$fun.getUserID() },
    };

    this.configFundAsignement = {
      url: _sCrewsLoadAssistanceService.GetFundoAsignement(
        this.filter.cForemanDni
      ),
      params: { search: "", requestID: this.$fun.getUserID() },
    };

    //this.filter.cHarvestScheduleID = this.objFundAsignement.cHarvestScheduleID;
  },

  watch: {
    "filter.cForemanDni"() {
      //alert(this.filter.cForemanDni)
      this.configFundAsignement = {
        url: _sCrewsLoadAssistanceService.GetFundoAsignement(
          this.filter.cForemanDni
        ),
        params: { search: "", requestID: this.$fun.getUserID() },
      };
      //this.filter.cHarvestScheduleID = this.objFundAsignement.cHarvestScheduleID;
    },
  },

  computed: {
    configHarvester() {
      return {
        service: _sCrewsLoadAssistanceService,
        model: {
          cHarvesterDni: "ID",
          cAssistence: "int",
        },
        headers: [
          { text: "Asistio", value: "cAssistence", width: 10 },
          { text: "Doc. Identidad", value: "cHarvesterDni", width: 30 },
          { text: "Cosechador", value: "cHarvesterName", width: 340 },
        ],
      };
    },
  },
  methods: {
    //Cargar Capataz en ComboBox
    LoadForeman(val) {
      if (val !== undefined) {
        this.configForeman = {
          url: _sCrewsLoadAssistanceService.GetForeman(""),
          params: { search: "", requestID: this.$fun.getUserID() },
        };
      }
    },

    selectedHarvester(items) {
      items.forEach((element) => {
        element.cUserCreateID = this.$fun.getUserID();
        element.cForemanDni = this.filter.cForemanDni;
      });
      this.selectionBefore = items;
    },

    selectedDelete(items) {
      this.selectionDelete = items;
    },

    //Grabar Asistencia Masiva de Personal
    addHarvester() {

      if(this.objFundAsignement == null){
        this.$fun.alert("Capataz no esta Programado a ningun Fundo - Lote", "warning");
        return;
      }
      //console.log(this.objFundAsignement);

      this.selectionBefore.forEach((element) => {
        element.cHarvestScheduleID = this.objFundAsignement.cHarvestScheduleID;
        element.cFundID = this.objFundAsignement.cFundID;
      });

      _sCrewsLoadAssistanceService
        .SaveHarvester(this.selectionBefore, this.$fun.getUserID())
        .then((r) => {
          this.$fun.alert(r.data + "\n", "warning");
          this.$refs.gridAssitence01.refresh();
          this.$refs.gridAssitence02.refresh();
        });
    },

    //Metodo para Grabar persona externa
    btnGrabar(val, val2) {
      //console.log("Se proceder a grabar" + val + " / " + val2);

      if(this.objFundAsignement == null){
        this.$fun.alert("Capataz no esta Programado a ningun Fundo - Lote", "warning");
        return;
      };

      if (val.length == 0) {
        this.$fun.alert("Debe Ingresar un Doc. de Identidad", "warning");
        return;
      }
      if (val.length < 8) {
        this.$fun.alert("Doc. de Identidad no es valido", "warning");
        return;
      }

      if (val2.length == 0) {
        this.$fun.alert("Ingrese Nombre de Persona externa", "warning");
        return;
      }

      this.listHarvester.cPrsID = 0;
      this.listHarvester.cForemanDni = this.filter.cForemanDni;
      this.listHarvester.cHarvesterDni = val;
      this.listHarvester.cHarvesterName = val2;
      this.listHarvester.cUserCreateID = this.$fun.getUserID();
      this.listHarvester.cExternal = this.chkAssistenceExtern ? 1 : 0;

      _sCrewsAssistanceService
        .SaveHarvesterExtern(this.listHarvester, this.$fun.getUserID())
        .then((r) => {
          this.$fun.alert(r.data, "warning");
          this.$refs.gridAssitence01.refresh();
          this.$refs.gridAssitence02.refresh();
          this.NumberDniExtern = "";
          this.namePersonExtern = "";
        });
    },

    //Borrar Asistencia
    btnDelete() {
      var item = this.selectionDelete[0];
      console.log(item);
      if (item == undefined) {
        this.$fun.alert("No se ha seleccionado registro ?", "warning");
        return;
      }

      this.$fun
        .alert("Seguro de Eliminar Asistencia?", "question")
        .then((val) => {
          if (val.value) {
            _sCrewsAssistanceService
              .DeleteHarvester(item.cHarvesterID, this.$fun.getUserID())
              .then((r) => {
                this.$fun.alert("Eliminado Correctamente", "success");
                this.$refs.gridAssitence02.refresh();
                this.$refs.gridAssitence01.refresh();
                this.fullNamePerson = "";
              });
          }
        });
    },

    //Grabar Personal de la Empresa por FotoCheck
    hadReturnPerson(val) {

      if(this.objFundAsignement == null){
        this.$fun.alert("Capataz no esta Programado a ningun Fundo - Lote", "warning");
        return;
      };

      if (val != null) {
        this.fullNamePerson = val.NtpFullName;

        this.listHarvester.cPrsID = val.PrsID;
        this.listHarvester.cForemanDni = this.filter.cForemanDni;
        this.listHarvester.cHarvesterDni = val.PrsDocumentNumber;
        this.listHarvester.cHarvesterName = val.NtpFullName;
        this.listHarvester.cUserCreateID = this.$fun.getUserID();
        this.listHarvester.cExternal = this.chkAssistenceExtern ? 1 : 0;

        this.listHarvester.cHarvestScheduleID = this.objFundAsignement.cHarvestScheduleID;
        this.listHarvester.cFundID = this.objFundAsignement.cFundID;

        _sCrewsAssistanceService
          .SaveHarvester(this.listHarvester, this.$fun.getUserID())
          .then((r) => {
            this.$fun.alert(r.data, "warning");
            this.$refs.gridAssitence01.refresh();
            this.$refs.gridAssitence02.refresh();
            this.fullNamePerson = "";
          });
      }
    },

    //Listar Cosechador segun Capataz, Con el Lector de Codigo QR
    hadReturnHarvesterSearch(val) {
      console.log(val);
      this.filter = {
        cForemanDni: val.PrsDocumentNumber,
      };
    },

    recargar(val){

      console.log(val);
      if(val != null){
        if(val.length != 0 && val != null &&val!= undefined){
                this.filter.cHarvestScheduleID = val.cHarvestScheduleID?val.cHarvestScheduleID:0;
        }
      }  
    },

    //Pruebas
    valueChkAssistenceExtern() {
      console.log(this.chkAssistenceExtern);
    },
  },
};
</script>
