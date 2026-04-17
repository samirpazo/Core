<template>
  <div>
    <v-dialog
      style="no-scroll"
      v-model="dialogOrg"
      v-if="dialogOrg"
      width="615"
      transition="dialog-bottom-transition"
    >
      <v-card style="overflow: hidden !important">
        <v-toolbar
          dark
          style="z-index: 9999"
          elevation="3"
          dense
          color="primary"
        >
          <v-spacer></v-spacer>
          <v-toolbar-items></v-toolbar-items>
        </v-toolbar>
      </v-card>
    </v-dialog>
    <v-container>
      <v-row>
        <v-col lg="12" class="pb-1">
          <s-crud
          edit
            add 
            @addEvent="AddEvent()"        
            searchInput
            @EditEvent="EditEvent"
            title="Programación de Cultivo"
            remove
            @rowSelected="rowSelected($event)"
            :config="config"
            @save="save($event)"
            :filter="filterSchedule"
          >
            <template v-slot:filter>
              <v-container>
                <v-row justify="center" class="s-col-form">
                  <v-col lg="2"
                    ><s-date
                      label="Fecha Inicio"
                      v-model="filterSchedule.HvsBeginDate"
                    ></s-date>
                  </v-col>
                  <v-col lg="2"
                    ><s-date
                      label="Fecha Fin"
                      v-model="filterSchedule.HvsEndDate"
                    ></s-date>
                  </v-col>
                </v-row>
              </v-container>
            </template>
            <template scope="props">
              <v-container v-if="props.item != null">
                <v-card elevation="0"  :disabled="props.item.HvsID>0 &&props.item.HvsStatus==2">
                  <v-row justify="center">
                    <v-col lg="2" class="s-col-form" cols="12" sm="4" md="4">
                      <s-text
                        search-icon
                        @close="closeCodSenasa(props.item)"
                        label="Cod Senasa"
                        clearable
                        @keyupEnter="keypress(props.item)"
                        @input="inputCodSenasa($event, props.item)"
                        v-model="props.item.CodSenasa"
                      />
                    </v-col>
                    <v-col lg="2" class="s-col-form" cols="12" sm="4" md="4">
                      <s-select-campaign
                        number
                        label="N° Campaña"
                        v-model="props.item.HvsNumber"
                      />
                    </v-col>
                    <v-col lg="4" class="s-col-form" cols="12" sm="4" md="4">
                      <s-date
                        label="Fecha"
                        v-model="props.item.HvsDate"
                      ></s-date
                    ></v-col>
                    <v-col lg="4" class="s-col-form" cols="12" sm="4" md="4">
                      <s-select-definition
                        v-model="props.item.DefTypeServiceID"
                        :def="1171"
                        label="Tipo Servicio"
                      >
                      </s-select-definition>
                    </v-col>
                  </v-row>
                  <v-row justify="center">
                    <v-col lg="4" class="s-col-form" cols="12" sm="4" md="4">
                      <s-select-definition
                        v-model="props.item.DefOriginID"
                        :def="1174"
                        label="Procedencia"
                      >
                      </s-select-definition>
                    </v-col>
                    <v-col lg="2" class="s-col-form" cols="12" sm="2" md="2">
                      <s-select-definition
                        :text="props.item.HvsCultiveText"
                        item-text="HvsCultiveText"
                        v-model="props.item.TypeCultive"
                        id="DedValue"
                        :def="1173"
                        disabled
                        label="Cultivo"
                        @input="assignMaterialCultive($event, props.item)"
                      >
                      </s-select-definition>
                    </v-col>
                    <v-col lg="2" class="s-col-form" cols="12" sm="2" md="2">
                      <s-select-definition
                        v-model="props.item.TypeCrop"
                        :def="1172"
                        disabled
                        label="Tipo Cultivo"
                      >
                      </s-select-definition>
                    </v-col>
                    <v-col lg="2" class="s-col-form" cols="12" sm="4" md="4">
                      <s-select-definition
                        v-model="props.item.DefDestinationID"
                        :def="1175"
                        label="Destino"
                      >
                      </s-select-definition>
                    </v-col>
                    <v-col lg="2" class="s-col-form" cols="12" sm="4" md="4">
                      <s-select-definition
                        @input="InputTypeCharge($event)"
                        label="Tipo Carga"
                        :def="1231"
                        v-model="props.item.TypeCharge"/>
                    </v-col>
                  </v-row>
                  <v-row>
                    <v-col lg="4" class="s-col-form" cols="12" sm="4" md="4">
                      <s-select-producer
                        clearable
                        :disabled="searchSenasaActive"
                        :text="props.item.PrdText"
                        item-text="PrdText"
                        item-value="PrdID"
                        return-object
                        v-model="ObjProducer"
                        @input="inputProducer($event, props.item)"
                        label="Productor"
                      />
                    </v-col>
                    <v-col lg="4" class="s-col-form" cols="12" sm="4" md="4">
                      <s-select
                        clearable
                        v-if=ObjProducer
                        label="Fundo"
                        :disabled="searchSenasaActive"
                        :items="itemsFarm"
                        item-text="FagName"
                        item-value="FagID"
                        @input="inputFarm($event, props.item)"
                        v-model="props.item.FagID"
                      />
                    </v-col>
                    <v-col
                      cols="12"
                      class="s-col-form"
                      sm="2"
                      md="2"
                      :lg="props.item.DefTypeProcessID == 2 ? 2 : 4"
                    >
                      <s-select-definition
                        v-model="props.item.DefTypeProcessID"
                        :def="1171"
                        label="Planta Procesadora"
                      ></s-select-definition>
                    </v-col>
                    <v-col
                      cols="12"
                      class="s-col-form"
                      sm="2"
                      md="2"
                      v-if="props.item.DefTypeProcessID == 2"
                    >
                      <s-select-definition
                        label="Empacadora"
                        :def="1226"
                        v-model="props.item.TypeBaler"
                      />
                    </v-col>
                  </v-row>

                  <v-row justify="center">
                    <v-col lg="4" class="s-col-form" cols="12" sm="4" md="4">
                      <s-select
                        clearable
                        label="Lote"
                        item-text="FltName"
                        item-value="FltID"
                        :items="itemsLots"
                        return-object
                        v-model="objFltID"
                        @input="inputLot($event,props.item)"
                      />
                    </v-col>
                    <v-col lg="2" class="s-col-form" cols="12" sm="4" md="4">
                      <s-text
                        label="Zona"
                        disabled
                        v-model="props.item.ZonID"
                      ></s-text>
                    </v-col>
                    <v-col lg="2" class="s-col-form" cols="12" sm="4" md="4">
                      <s-text
                        label="Sub Zona"
                        disabled
                        v-model="props.item.SzoID"
                      ></s-text
                    ></v-col>
                    <v-col lg="4" class="s-col-form" cols="12" sm="4" md="4">
                      <s-text
                        height="5"
                        label="Observación"
                        v-model="props.item.Observation"
                      />
                    </v-col>
                  </v-row>
                  <v-row justify="center">
                    <v-col lg="2" class="s-col-form" cols="12" sm="4" md="4">
                      <s-select-variety
                        :text="props.item.HvsCultiveText"
                        clearable
                        disabled
                        :cultiveID="props.item.TypeCultive"
                        label="Variedad"
                        v-model="props.item.VrtID"
                      >
                      </s-select-variety>
                    </v-col>
                    <v-col lg="2" class="pt-1" cols="12" sm="4" md="4"
                      ><s-text
                        disabled
                        label="Cantidad"
                        v-model="props.item.HvsQuantity"
                      ></s-text>
                    </v-col>
                    <v-col lg="4" class="s-col-form" cols="12" sm="4" md="4">
                      <s-text
                        label="Direccion"
                        disabled
                        v-model="props.item.FagAddress"
                      ></s-text>
                    </v-col>
                    <v-col lg="4" class="s-col-form" cols="12" sm="4" md="4">
                      <s-select-definition :def="1236" label="Estado de Programación Cosecha" v-model="props.item.HvsStatus" >
                      </s-select-definition>
                    </v-col>
                  </v-row>
                  <v-row
                    ><v-col>
                      <v-row>
                        <v-col cols="12">
                          <v-card>
                            <v-row>
                              <v-col class="pb-0 pt-0">
                                <s-toolbar
                                  remove
                                  add                                
                                  :elevation=2
                                  @add="addCapataz(props.item)"
                                  @removed="removeCapataz()"
                                  label="Capataces"
                                ></s-toolbar>
                              </v-col>
                            </v-row>
                            <v-row>
                              <v-col lg="3" class="pt-0 pl-6 pr-6">
                                <s-select-supervice
                                  clearable
                                  label="Supervisor"
                                  id="NtpSuperviceID"
                                  return-object
                                  full
                                  v-model="ObjSupervice"
                                ></s-select-supervice>
                              </v-col>
                              <v-col lg="3" class="pt-0 pl-6 pr-6">
                                <s-select-foreman
                                  clearable
                                  label="Capataz"
                                  full
                                  return-object
                                  v-model="ObjCapataz"
                                ></s-select-foreman>
                              </v-col>
                              <v-col lg="3" class="pt-0 pl-6 pr-6">
                                <s-text
                                  label="Cantidad Cosechadores"
                                  number
                                  v-model="NumCosechadores"
                                />
                              </v-col>
                              <v-col lg="3" class="pt-0 pl-6 pr-6">
                                <s-text
                                  label="Cantidad Jabas"
                                  number
                                  v-model="NumJabas"
                                />
                              </v-col>
                            </v-row>
                            <v-row>
                              <v-col class="pt-0">
                                <template>
                                  <v-data-table
                                    v-model="selectedCapataz"
                                    :headers="headerCapataz"
                                    dense
                                    :items="itemsCapataz"
                                    item-key="GenForemanID"
                                    show-select
                                    label="Edit"
                                    class="elevation-0"
                                  >
                                    <template
                                      v-slot:item.HvsQuantityPerson="{ item }"
                                    >
                                      <s-text
                                        v-model="item.HvsQuantityPerson"
                                      ></s-text>
                                    </template>
                                    <template
                                      v-slot:item.HvsQuantityMaterial="{ item }"
                                    >
                                      <s-text
                                        number
                                        @input="CalcularJabas(item.HvsQuantityMaterial,props.item)"
                                        v-model="item.HvsQuantityMaterial"
                                      ></s-text>
                                    </template>
                                  </v-data-table>
                                </template>
                              </v-col>
                            </v-row>
                          </v-card> </v-col
                      ></v-row>
                      <v-row>
                        <v-col cols="6" class="mt-3">
                          <v-card>
                            <v-row>
                              <v-col class="pb-0 pt-0">
                                <s-toolbar
                                  remove
                                  :elevation=2
                                  @add="saveMaterial()"
                                  @removed="removeMaterial()"
                                  label="Materiales"
                                ></s-toolbar>
                              </v-col>
                            </v-row>
                            <v-row>
                              <v-col class="pt-0">
                                <v-data-table
                                  dense
                                  v-model="selectedMaterial"
                                  :headers="headers1"
                                  :items="itemsMaterial"
                                  item-key="ArcID"
                                  show-select
                                  class="elevation-0"
                                >
                                  <template v-slot:item.MtrQuantity="props">
                                    <s-text
                                      number
                                      v-model="props.item.MtrQuantity"
                                    ></s-text>
                                  </template>
                                </v-data-table>
                              </v-col>
                            </v-row>
                          </v-card>
                        </v-col>
                        <v-col cols="6" class="mt-3">
                          <v-card>
                            <v-row>
                              <v-col cols="12" class="pb-0 pt-0">
                                <s-toolbar
                                  remove
                                  :elevation=2
                                  @removed="removeTransportista()"
                                  label="Transportistas"
                                ></s-toolbar>
                              </v-col>
                              <v-col lg="6" class="pt-0 pl-6 pr-6">
                                <s-select-farm
                                  @dblclick="dblclick($event, props.item)"
                                  v-model="VehPlate"
                                  :typeCharge="typeCharge"
                                />
                              </v-col>
                            </v-row>
                            <v-row>
                              <v-col class="pt-0">
                                <template>
                                  <v-data-table
                                    v-model="selectedTransporte"
                                    :headers="header"
                                    :items="itemsTransport"
                                    item-key="TptEnrollment"
                                    show-select
                                    label="Edit"
                                    dense
                                    class="elevation-0"
                                  >
                                    <template v-slot:item.TypeLoad="props">
                                      <s-select-definition
                                        v-model="props.item.TypeLoad"
                                        :def="1229"
                                      />
                                    </template>
                                  </v-data-table>
                                </template>
                              </v-col>
                            </v-row>
                          </v-card> </v-col
                      ></v-row>
                    </v-col>
                  </v-row>
                </v-card>
              </v-container>
            </template>
            <template v-slot:HVSStatusText='{row}'>
              <v-chip x-small dark :color="row.HvsStatus==1?'warning':row.HvsStatus==2?'success':''">
            {{row.HVSStatusText}}
            </v-chip>
            </template>
          </s-crud>
        </v-col>
      </v-row>
    </v-container>
  </div>
</template>
<script>
import _sFarm from "@/services/Technicalassistance/AgriculturalFarmsService";
import _sHarvest from "@/services/Technicalassistance/HarvestSchedule";
import SSelectArticleCategory from "@/components/logistics/SSelectArticleCategory";
import SSelectTransport from "@/components/HarvestSchedule/SSelectTransport";
import SSelectProducer from "@/components/HarvestSchedule/SSelectProducer";
import SSelectAgricultural from "@/components/HarvestSchedule/SSelectAgricultural";
import SSelectLot from "@/components/HarvestSchedule/SSelectLot";
import SSelectVariety from "@/components/HarvestSchedule/SSelectVariety";
import SSelectSupervice from "@/components/HarvestSchedule/SSelectSupervice";
import SSelectForeman from "@/components/HarvestSchedule/SSelectForeman";
import SSelectFarm from "@/components/HarvestSchedule/SSelectFarm";
import _HSServiceMaterial from "@/services/Technicalassistance/MaintainerCropArticleSap/MaintainerCropArticleSapService";
export default {
  components: {
    SSelectArticleCategory,
    SSelectTransport,
    SSelectProducer,
    SSelectAgricultural,
    SSelectLot,
    SSelectVariety,
    SSelectSupervice,
    SSelectForeman,
    SSelectFarm,
  },
  props: {
  },
  data: () => ({
    VehPlate:null,
    HvsID: 0,
    HvsStatus:0,
    typeCharge: 0,
    itemsFarm: [],
    itemsLots: [],
    itemsPrdID: [],
    searchSenasaActive: false,
    NumCosechadores: "",
    NumJabas: "",
    NumMateriales: "",
    itemsSelectMaterial: [],
    itemsTransport: [],
    selectedMaterial: [],
    selectedTransporte: [],
    objMaterial: [],
    ObjFundo: [],
    objFltID:null,    
    selectedCapataz: [],
    itemsCapataz: [],
    ObjCapataz: [],
    ObjSupervice: null,
    ObjVariedad: null,
    ObjTransport: null,
    ObjProducer:{PrdID:-1  },
    itemsMaterial: [],
    headers1: [
      { text: "ArticuloID", value: "ArcID", width: 80 },
      { text: "Nombre", value: "MtrMaterial" },
      { text: "Cantidad", value: "MtrQuantity", width: 80 },
    ],
    header: [
      { text: "Placa", value: "TptEnrollment", width: 50 },
      { text: "Vehículo", value: "TptVehicle", width: 70 },
      { text: "Chofer", value: "TptDriver", width: 100 },
      { text: "Capacidad", value: "TptTon", width: 30 },
      { text: "Carga", value: "TypeLoad", width: 30 },
    ],
    headerCapataz: [
      { text: "Supervisor", value: "Supervice", width: 200 },
      { text: "Capataz", value: "Worker", width: 200 },
      { text: "N°Cosechadores", value: "HvsQuantityPerson", width: 120 },
      { text: "N°Jabas", value: "HvsQuantityMaterial", width: 120 },
    ],
    filterSchedule: { BeginDate: null, EndDate: null },
    config: {
      model: {
        HvsID: "ID",
        HvsDate: "date",
        HvsStatus:"int",
        HVSStatusText:"string"
      },
      service: _sHarvest,
      headers: [
          { text: "ID", value: "HvsID", width: 10 },
        { text: "Numero", value: "HvsNumber", width: 10 },
        { text: "Fecha", value: "HvsDate" },
        { text: "Tipo Servicio", value: "DefTypeServiceText" },
        { text: "Procedencia", value: "DefOriginText", width: 150 },
        { text: "Cultivo", value: "HvsCultiveText" },
        { text: "Variedad", value: "DefTypeVarietyText" },
        { text: "Tipo Cultivo", value: "HvsCultiveTypeText" },
        { text: "Destino", value: "DefDestinationText", width: 140 },
        { text: "Planta Procesadora", value: "DefTypeProcessText" },
        { text: "Productor", value: "PrdText", width: 250 },
        { text: "Fundo", value: "FagName", width: 280 },
        { text: "Lote", value: "FltName", width: 250 },
        { text: "Estado", value:'HVSStatusText'}
      ],
    },
    dialogOrg: false,
  }),
  methods: {
    InputTypeCharge(item) {
      this.typeCharge = item;
    },
    CalcularJabas(Calcular, hvs) {
      this.itemsCapataz.forEach((element) => {
        hvs.HvsQuantity =
          parseInt(hvs.HvsQuantity) + parseInt(element.HvsQuantityMaterial);
      });
    },
    inputCodSenasa(codsenasa, item) {
      if (codsenasa != "" && codsenasa != null) this.clearSearchSenasa(item);
    },
    clearSearchSenasa(item) {
      this.searchSenasaActive = false;
      this.itemsFarm = [];
      this.itemsLots = [];
      this.itemsPrdID =[];
      this.item.SzoID=null;
      this.ZonID=null;
    },
    closeCodSenasa(item) {
      item.ZonID = null;
      item.SzoID = null;
      item.FagAddress = null;
      item.PrdID=null;
      item.PrdText=null;
      this.ObjProducer=null;
      this.itemsPrdID=[];
      this.clearSearchSenasa(item);
    },
inputLot(objLot,item){
  if(objLot){
item.TypeCultive=objLot.TypeCultive;
item.TypeCrop=objLot.TypeCrop;
item.VrtID=objLot.VrtID;
  }
},
AddEvent(){
  this.ObjProducer=null;
  this.itemsFarm=[];
  this.itemsLots=[];
  this.itemsCapataz=[];
  this.itemsTransport=[];
   this.objFltID=[];
},
    //SELECCIONA FUNDOS
    inputFarm(FagID, item) {
      if (this.searchSenasaActive) return;
      if (FagID == null) {
        this.itemsLots = [];
        return;
      }
      _sHarvest.listLote(FagID, 0, "", this.$fun.getUserID()).then((r) => {
        this.itemsLots = r.data;
        item.ZonID=this.itemsLots[0].ZonDescription
        item.SzoID = this.itemsLots[0].SzoDescription
        if (this.itemsLots.length > 0) 
        if(item.FltID==0||item.FltID ==null||item.FltID == '')
        this.objFltID = this.itemsLots[0];
        else{
        this.objFltID = this.itemsLots.find(x=>x.FltID==item.FltID);
        }
      });
    },
    //SELECCIONA FUNDOS
    inputProducer(producer, item) {
      if (this.searchSenasaActive) return;
      if (producer == null) {
 
        this.itemsFarm = [];
        item.FagID = null;
        return;
      }
      _sHarvest.listAgriculturalFarm(producer.PrdID, "", this.$fun.getUserID())
        .then((r) => {
          this.itemsFarm = r.data;
          if (this.itemsFarm.length > 0) 
          {
        if(item.FagID==0||item.FagID ==null)
         { 
           item.FagID = this.itemsFarm[0].FagID;
          item.SzoID = this.itemsFarm[0].SzoDescription;
          item.ZonID = this.itemsFarm[0].DedDescription;
          item.FagAddress = this.itemsFarm[0].FagAddress;
          }
          }
        });
    },
    removeMaterial() {
      this.selectedMaterial.forEach((element) => {
        this.itemsMaterial = this.itemsMaterial.filter(
          (x) => x.ArcID != element.ArcID
        );
      });
    },
    removeCapataz() {
      this.selectedCapataz.forEach((element) => {
        this.itemsCapataz = this.itemsCapataz.filter(
          (x) => x.GenForemanID != element.GenForemanID
        );
      });
    },
    removeTransportista() {
      this.selectedTransporte.forEach((element) => {
        this.itemsTransport = this.itemsTransport.filter(
          (x) => x.TptEnrollment != element.TptEnrollment
        );
      });
    },
    saveMaterial() {
      let obj = {
        ArcID: this.objMaterial.ArcID,
        MtrMaterial: this.objMaterial.ArcDescription,
        MtrQuantity: "",
        LgsUnt: this.objMaterial.Unt,
      };
      let exist = false;
      this.itemsMaterial.forEach((element) => {
        if (this.objMaterial.ArcID == element.ArcID) {
          exist = true;
        }
      });
      if (exist == false) {
        this.itemsMaterial.push(obj);
      }
      (this.objMaterial = []), (this.NumMateriales = "");
    },
    //Programar Transporte
    dblclick(valor, item) {
      let objPlate = {
        TptEnrollment: valor.VehPlate,
        TptVehicle: valor.TypeVehicleText,
        TptDriver: valor.Driver,
        TptTon: valor.CfvCapacity,
      };
      let ValidatePlate = false;
      if(item.HvsID>0) objPlate.HvsID=item.HvsID;
      this.itemsTransport.forEach((element) => {
        if (element.TptEnrollment == valor.VehPlate) {
          ValidatePlate = true;
          this.$fun.alert("Placa ya Agregada", "warning");
        }
      });
      if (ValidatePlate == false) {
        this.itemsTransport.push(objPlate);
      }
    },
    addCapataz(hvs) {
      let objC = {
        AsfID: this.ObjSupervice.AsfID,
        NtpSuperviceID: this.ObjSupervice.NtpSuperviceID,
        GenForemanID: this.ObjCapataz.NtpID,
        Supervice: this.ObjSupervice.Supervice,
        //NtpSuperviceID: this.ObjSupervice.NtpSuperviceID,
        PrsID: this.ObjCapataz.PrsID,
        Worker: this.ObjCapataz.Foreman,
        HvsQuantityPerson: this.NumCosechadores,
        HvsQuantityMaterial: this.NumJabas,
      };
      if(hvs.HvsID>0){
        objC.HvsID=hvs.HvsID;
      }
      let exist = false;
      this.itemsCapataz.forEach((element) => {
        if (this.ObjCapataz.NtpID == element.GenForemanID) {
          exist = true;
          this.$fun.alert("Capataz Repetitivo", "warning");
        }
      });
      if (this.NumCosechadores == 0 || this.NumCosechadores == null) {
        this.$fun.alert("Ingresar Cantidad Cosechadores", "warning");
      } else if (this.NumJabas == 0 || this.NumJabas == null) {
        this.$fun.alert("Ingresar Cantidad Jabas", "warning");
      } else {
        if (exist == false) {
          var suma = 0;
          this.itemsCapataz.push(objC);
          this.itemsCapataz.forEach((element) => {
            suma = suma + parseInt(element.HvsQuantityMaterial);
            hvs.HvsQuantity = suma;
          });
        }
      }
      this.ObjCapataz = [];
      (this.NumJabas = ""), (this.NumCosechadores = "");
    },
    rowSelected(item) {
      if (item.length > 0) {
        this.HvsID = item[0].HvsID;
        this.HvsStatus = item[0].HvsStatus;
        this.PrdID = item[0].PrdID;
      } else {
        this.HvsID = 0;
      }
    },
    save(item) {
      if(this.ObjProducer==null)
      {
        this.$fun.alert("Llenar Productor","warning")
        return;
      }
      if(this.itemsCapataz.length <= 0)
      {
        this.$fun.alert("Llenar Capataz","warning")
        return;
      }
      if(this.itemsMaterial.length>0)
      {
        let QuantityNull=false;
        this.itemsMaterial.forEach((element)=>{
          if(parseInt( element.MtrQuantity)==0)
          {
              QuantityNull=true;
              return;
          }
        });
        if(QuantityNull){
            this.$fun.alert("Llenar Cantidad de Materiales","warning")
        return;
        }
      }
      if(this.itemsTransport<=0)
      {
        this.$fun.alert("Llenar Transporte","warning")
        return;
      }
      item.FltID=this.objFltID.FltID;
      item.PrdID=this.ObjProducer.PrdID;
      item.DefSzoID = this.ObjFundo.SzoID,
      item.GenSuperviceID = this.ObjSupervice.NtpID;
      item.DetailsMaterial = this.itemsMaterial;
      item.DetailsTransport = this.itemsTransport;
      item.DetailsGenForeman = this.itemsCapataz;
      if (this.validationForm(item));
      item.save();
    },
    validationForm(item) {
      return true;
    },
    keypress(item) {
      this.searchSenasaActive = true;
      _sFarm
        .listFarm(item.CodSenasa, this.$fun.getUserID())
        .then((response) => {
          if (response.data != null) {
            //PRODUCTOR
            item.itemsPrdID=[];
            item.PrdID = response.data[0].PrdID;
            item.PrdText = response.data[0].PrdText;
            //FUNDO
            this.itemsFarm = [];
            this.itemsFarm.push(response.data[0]);
            //LOTE
            item.FagID = response.data[0].FagID;
            this.itemsLots = [];
            this.itemsLots.push(...response.data);
           this.objFltID = response.data[0];
            //Para Cultivo
            item.TypeCultive = response.data[0].TypeCultive;
            item.TypeCrop= response.data[0].TypeCrop;
            item.VrtID = response.data[0].VrtID;
            item.FagAddress = response.data[0].FagAddress;
            //PARA ZONAS Y SUB ZONA
            item.SzoID = response.data[0].DefSzoText;
            item.ZonID = response.data[0].DefZonText;
          }
        });
    },
    assignMaterialCultive(item) {
      if (this.HvsID != 0) {
      }
      else
      {
        this.itemsMaterial = [];
        if (item) {
          _HSServiceMaterial.listMaterial(item, this.$fun.getUserID()).then((response) => {
              let dataM = response.data;
              this.itemsMaterial = [];
              dataM.forEach((element) => {
                let obj = {
                  ArcID: element.ArtID,
                  MtrMaterial: element.MtrMaterial,
                  MtrQuantity:0,
                };
                this.itemsMaterial.push(obj);
              });
            });
        }
      }
    },
    EditEvent(){
      this.loadDataInitalEdit(this.HvsID);
    },
    loadDataInitalEdit(HvsID) {
      //Llena Materiales
      this.itemsMaterial = [];
      _sHarvest.listMaterial(HvsID).then((response) => {
          this.itemsMaterial = [];
          let data = response.data;
          data.forEach((element) => {
            let obj = {
              HvsID: element.HvsID,
              ArcID: element.ArcID,
              MtrMaterial: element.MtrMaterial,
              MtrQuantity: element.MtrQuantity,
              LgsUnt: element.LgsUnt,
              MtrId: element.MtrId,
            };
            this.itemsMaterial.push(obj);
          });
        })
        .catch((err) => {
          console.error("err");
        });
      //Llenar Transporte
      this.itemsTransport = [];
      _sHarvest.listProducerS(HvsID).then((response) => {
          this.itemsTransport = [];
          let datat = response.data;
          datat.forEach((element) => {
            let obj = {
              TptEnrollment: element.TptEnrollment,
              TptVehicle: element.TptVehicle,
              TptDriver: element.TptDriver,
              TptTon: element.TptTon,
              HvsID: element.HvsID,
              TptId: element.TptId,
              TypeLoad:element.TypeLoad
            };
            this.itemsTransport.push(obj);
          });
        })
        .catch((err) => {});
      //Llenar personal
      this.itemsCapataz = [];
      _sHarvest.listGenForemanS(HvsID).then((response) => {
          this.itemsCapataz = [];
          let datap = response.data;
          datap.forEach((element) => {
            let obj = {
              GfrId : element.GfrId,
              HvsQuantityPerson: element.HvsQuantityPerson,
              HvsQuantityMaterial: element.HvsQuantityMaterial,
              GenForemanID: element.GenForemanID,
              NtpSuperviceID: element.NtpSuperviceID,
              Supervice: element.Supervice,
              Worker: element.Worker,
              HvsID: element.HvsID,
            };
            this.itemsCapataz.push(obj);
          });
        })
        .catch((err) => {});
    },
   
  },
  created() {},
}
</script>