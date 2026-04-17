<template>
  <div>
    <s-crud
      height="200"
      :config="configCrud"
      :filter="filter"
      searchInput
      title="Documentos Pendientes"
      :single-row="this.isMobile"
      @rowSelected="rowSelected($event)"
      ref="sCrudApproval"
      sortable
    >
      <template v-slot:SecStatus="{ row }">
        <v-icon small class="mr-2" @click="viewDetail(row)">
          {{ iconmobil }}
        </v-icon>
      </template>
      <template v-if="!this.isMobile" v-slot:options>
        <v-tooltip>
          <template v-slot:activator="{ on }">
            <v-btn text v-on="on" :disabled="selected.length == 0" small elevation="0" @click="AddMasive(true)">
              <v-icon style="font-size:16px;" color="success">far fa-thumbs-up</v-icon>
            </v-btn>
          </template>
          <span>Aprobacion Masivas</span>
        </v-tooltip>
        <v-tooltip>
          <template v-slot:activator="{ on }">
            <v-btn text v-on="on" :disabled="selected.length == 0" small elevation="0" @click="DenyMasive(true)">
              <v-icon style="font-size:16px;" color="error">far fa-thumbs-down</v-icon>
            </v-btn>
          </template>
          <span>Desaprobar Masivas</span>
        </v-tooltip>
      </template>
    </s-crud>

    <v-col style="padding: 0px; margin-top: 6px" v-if="!this.isMobile">
      <s-toolbar :label="cabecera"></s-toolbar>
      <v-data-table v-if="this.typeorder == 1" hide-default-footer dense :items="itemsDetail" :headers="headersDetail" item-key="name" />
      <v-data-table v-else hide-default-footer dense :items="itemsDetail" :headers="headersOrder" />
    </v-col>

    <v-dialog v-model="dialogDelete" max-width="500px">
      <v-card>
        <v-card-title class="headline">Esta seguro de Rechazar?</v-card-title>
        <v-card-text>
          <s-textarea label="Motivo de Rechazo" v-model="AtsObservation" />
        </v-card-text>
        <v-card-actions>
          <v-btn color="red darken-1" text @click="closeDelete">Cancelar</v-btn>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" dark @click="denyItemConfirm()">confirmar</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <v-dialog v-model="dialogViewRequeriment" persistent max-width="600px">
      <v-card elevation="2">
        <v-toolbar>
          <v-toolbar-title>Requerimiento </v-toolbar-title>
          <v-spacer></v-spacer>
          <v-btn icon @click="dialogViewRequeriment = false">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </v-toolbar>
        <v-list>
          <v-list-item>
            <v-list-item-avatar>
              <v-icon class="grey lighten-1" dark>
                far fa-clipboard
              </v-icon>
            </v-list-item-avatar>

            <v-list-item-content>
              <v-list-item-title v-text="this.detail.ReqDocumentNumber"></v-list-item-title>

              <v-list-item-subtitle>N°Requerimiento</v-list-item-subtitle>
            </v-list-item-content>
          </v-list-item>
          <v-divider inset></v-divider>
          <v-list-item>
            <v-list-item-avatar>
              <v-icon class="grey lighten-1" dark>
                far fa-calendar-alt
              </v-icon>
            </v-list-item-avatar>

            <v-list-item-content>
              <v-list-item-title v-text="this.detail.SecCreate"></v-list-item-title>

              <v-list-item-subtitle>F.Creacion</v-list-item-subtitle>
            </v-list-item-content>
          </v-list-item>
          <v-divider></v-divider>
        </v-list>

        <v-list three-line>
          <v-subheader style="height: 6px;font-weight: bold;">Listado de Items</v-subheader>
          <v-list-item-group v-model="selected">
            <template v-for="(item, index) in this.detail.Detail">
              <v-list-item :key="index" style="min-height: 0.5px;">
                <template>
                  <v-list-item-content style="align-items: flex-start;">
                    <v-list-item-subtitle class="text--primary" v-text="item.DerDescription"></v-list-item-subtitle>
                  </v-list-item-content>

                  <v-list-item-action>
                    <v-list-item-action-text></v-list-item-action-text>
                    {{ item.DerQuantity }}
                    {{ item.UnitMeasurement }}
                  </v-list-item-action>
                </template>
              </v-list-item>

              <v-divider v-if="index < items.length - 1" :key="index"></v-divider>
            </template>
          </v-list-item-group>
        </v-list>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="red darken-1" dark @click="denyItem($event)" style="width: 90px;">Desaprobar</v-btn>
          <v-btn color="blue darken-1" dark @click="approvalMobil($event)" style="width: 90px;">APROBAR</v-btn>
          <v-spacer></v-spacer>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <v-dialog v-model="dialogViewOrder" persistent max-width="600px">
      <v-card>
        <v-toolbar>
          <v-toolbar-title>Orden</v-toolbar-title>
          <v-spacer></v-spacer>
          <v-btn icon @click="dialogViewOrder = false">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </v-toolbar>
        <v-list>
          <v-list-item>
            <v-list-item-avatar>
              <v-icon class="grey lighten-1" dark>
                far fa-clipboard
              </v-icon>
            </v-list-item-avatar>
            <v-list-item-content>
              <v-list-item-title v-text="this.detail.OrdDocumentNumber"></v-list-item-title>
              <v-list-item-subtitle>N°Requerimiento</v-list-item-subtitle>
            </v-list-item-content>
          </v-list-item>
          <v-divider inset></v-divider>
          <v-list-item>
            <v-list-item-avatar>
              <v-icon class="grey lighten-1" dark>
                far fa-calendar-alt
              </v-icon>
            </v-list-item-avatar>

            <v-list-item-content>
              <v-list-item-title v-text="this.detail.SecCreate"></v-list-item-title>

              <v-list-item-subtitle>F.Creacion</v-list-item-subtitle>
            </v-list-item-content>
          </v-list-item>
           <v-list-item>
            <v-list-item-avatar>
              <v-icon class="grey lighten-1" dark>
                fas fa-dollar-sign
              </v-icon>
            </v-list-item-avatar>

            <v-list-item-content>
              <v-list-item-title v-text="this.detail.OrdTotal"></v-list-item-title>

              <v-list-item-subtitle>Monto Total</v-list-item-subtitle>
            </v-list-item-content>
          </v-list-item>
          <v-divider></v-divider>
        </v-list>

        <v-list three-line>
          <v-subheader style="height: 6px;font-weight: bold;margin-bottom:3px;">Listado de Items</v-subheader>
          <v-list-item-group v-model="selected">
            <template v-for="(item, index) in this.detail.Detail">
              <v-list-item :key="index" style="min-height: 0.5px;">
                <template>
                    <v-row>
                      <v-col cols=8 class="pr-1 mr-0 pr-0" >
                    <v-list-item-action style="font-size:11px" class="mr-0 pr-0 text--primary"> {{item.OddDescription }} </v-list-item-action>
                      </v-col>
                       <v-col cols=1 class="pl-1 pr-1" >
                            <v-list-item-action style="font-size:11px"> {{ item.UnitMeasurement}} </v-list-item-action>
                      </v-col>
                      <v-col cols=1 class="pl-1 pr-1"  style=" text-align: right">
                            <v-list-item-action style="font-size:11px"> {{ item.OddQuantity }} </v-list-item-action>
                      </v-col>
                   
                      <v-col cols=2 class="pl-1 "    style=" text-align: right"
>
                            <v-list-item-action style="font-size:11px;aling:right;"> {{ item.OddAmount}} </v-list-item-action>
                      </v-col>
                    </v-row>
                 

                  
                </template>
              </v-list-item>

              <v-divider v-if="index < items.length - 1" :key="index" style="height: 1px;"></v-divider>
            </template>
          </v-list-item-group>
        </v-list>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="red darken-1" dark @click="denyItem($event)" style="width: 90px;">Desaprobar</v-btn>
          <v-btn color="blue darken-1" dark @click="approvalMobil($event)" style="width: 90px;">APROBAR</v-btn>
          <v-spacer></v-spacer>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>
<script>
import _sNotification from "@/services/Logistics/ApprovalNotification";
import _sRequirement from "@/services/Logistics/RequirementService";
import _sOrder from "@/services/Logistics/OrderPurchaseService";
export default {
  components: {},
  props: {},
  data: () => ({
    filter: { UsrID: 0, PstID: 0 },
    dialogDelete: false,
    dialogViewRequeriment: false,
    dialogViewOrder: false,

    filterDetail: {
      ReqID: 0,
    },
    selected: {},
    reqID: 0,
    typeorder: 0,
    items: [],
    requeriment: [],
    detail: [],
    AtsObservation: "",
    itemsDetail: [],
    headersDetail: [
      { text: "ArticuloID", value: "ArtCode", sortable: true, width: 80 },
      { text: "Descripcion", value: "DerDescription" },
      { text: "Unid. Medida", value: "UnitMeasurement", sortable: false },
      { text: "Cantidad", value: "DerQuantity", sortable: false, align: "end" },
      { text: "Centro Costos", value: "CceName", sortable: false },
      { text: "Tipo Costo", value: "TypeCostName", sortable: false },
      { text: "Linea Negocio", value: "BslName", sortable: false },
      
    ],
    cabecera: "Detalle",
    headersOrder: [
      { text: "ArticuloID", value: "ArtCode", sortable: true, width: 80 },
      { text: "Descripcion", value: "OddDescription" },
      { text: "Unid. Medida", value: "UnitMeasurement", sortable: false },
      { text: "Cantidad", value: "OddQuantity", sortable: false },
      { text: "Proveedor", value: "CardName", sortable: true, width: 280 },
      { text: "Precio Unitario", value: "OddUnitPrice", sortable: false },
      { text: "Total", value: "OddAmount", sortable: false },
      { text: "Moneda", value: "TypeCurrencyName", sortable: false },
      { text: "Centro Costos", value: "CceName", sortable: false },
      { text: "Tipo Costo", value: "TypeCostName", sortable: false },
      { text: "Linea Negocio", value: "BslName", sortable: false },
    ],
    isMasive: false,
    denyitem: {},
    requerimentMobil: {},
    isDeny: false,
    denyMobil: {},
    iconmobil: "far fa-envelope",
  }),
  watch: {
    dialogDelete(val) {
      val || this.closeDelete();
    },
    filterDetail() {
      return { ReqID: this.reqID };
    },
    dialogViewOrder() {
      if (this.dialogViewOrder == false) this.iconmobil = "far fa-envelope";
    },
    dialogViewRequeriment() {
      if (this.dialogViewRequeriment == false) this.iconmobil = "far fa-envelope";
    },
  },
  created() {
    this.filter.UsrID = this.$fun.getUserID();
    this.filter.PstID = this.$fun.getUserInfo().CtrContract.PstID;
  },
  computed: {
    configCrud() {
      return {
        model: {
          AtsID: "ID",
          AtsDateTransaction: "date",
          AleStatus: "int",
          AtsStatus: "",
          SecCreate: "date",
          SecStatus: "int",
        },
        service: _sNotification,
        headers: this.isMobile
          ? [
              { text: "", value: "SecStatus", align: "center", width: "5" },
              { text: "N°Req", value: "DocumentNumber" },
              { text: "Fecha", value: "AtsDateTransaction" },
              { text: "Usuario", value: "UsrName" },
            ]
          : [
              { text: "N°Req", value: "DocumentNumber", width: "180" },
              { text: "Operación", value: "TypeApprovalText", width: "120", sorteable: true },
              { text: "Fecha", value: "AtsDateTransaction", width: "100", sorteable: true },
              { text: "Usuario", value: "UsrName", width: "180" },
              { text: "Área", value: "AreName", sorteable: true },
              { text: "Observacion", value: "AtsObservation" },
               { text: "Estado", value: "TrsStatus", sortable: false },
            ],
      };
    },
    isMobile() {
      return this.$vuetify.breakpoint.xs;
    },
  },
  methods: {
    rowSelected(item) {
      this.selected = item;
      console.log(this.selected);
      if (item.length > 0) {
        this.reqID = item[item.length - 1].DocEntry;
        this.typeorder = item[item.length - 1].TypeApproval;
      } else {
        this.reqID = 0;
        this.typeorder = 0;
        this.itemsDetail = [];
        this.cabecera = "Detalle";
      }
      if (this.reqID != 0) this.getdataGeneral(this.reqID, this.typeorder);
      //this.filterDetail.ReqID = this.reqID;
    },
    getdataGeneral(id, type) {
      if (type == 1) {
        this.requeriment = { ReqID: id };
        // Requerimiento
        console.log("re", this.requeriment);
        _sRequirement.byID(this.requeriment, this.$fun.getUserID()).then((r) => {
          if (r.status == 200) {
            this.detail = { ...r.data };
            this.itemsDetail = this.detail.Detail;
            this.cabecera = "Detalle de Requerimiento " + this.detail.ReqDocumentNumber;
          }
        });
      } else {
        this.requeriment = { OrdID: id };
        _sOrder.byID(this.requeriment, this.$fun.getUserID()).then((r) => {
          if (r.status == 200) {
            this.detail = { ...r.data };
            this.itemsDetail = this.detail.Detail;
            this.cabecera = "Detalle Orden " + this.detail.OrdDocumentNumber;
          }
        });
      }
    },
    getdata(id, type) {
      if (type == 1) {
        this.dialogViewRequeriment = true;
        this.dialogViewOrder = false;
        this.requeriment.ReqID = id;
        // Requerimiento
        _sRequirement.byID(this.requeriment, this.$fun.getUserID()).then((r) => {
          if (r.status == 200) {
            console.log("data", r.data);
            this.detail = { ...r.data };
            this.detail.SecCreate = this.moment(this.detail.SecCreate, this.$const.FormatDateDB).format(this.$const.FormatDateView);
          }
        });
      } else {
        this.dialogViewRequeriment = false;
        this.dialogViewOrder = true;

        this.requeriment.OrdID = id;
        _sOrder.byID(this.requeriment, this.$fun.getUserID()).then((r) => {
          if (r.status == 200) {
            this.detail = { ...r.data };
            //this.detail.SecCreate = this.moment(this.detail.SecCreate, this.$const.FormatDateDB).format(this.$const.FormatDateView);
            //console.log(this.detail.SecCreate);
          }
        });
      }
    },
    //mostrar detalle
    viewDetail(item) {
      this.requerimentMobil = item;
      this.iconmobil = "far fa-envelope-open";
      this.isDeny = true;
      this.denyMobil = item;
      this.getdata(item.DocEntry, item.TypeApproval);
    },
    //_sDetail.

    denyItem(item) {
      if (item != null) {
        this.dialogDelete = true;
        this.isMasive = false;
        this.AtsObservation = "";
        this.denyitem = item;
        this.isDeny = this.isMobile;
        console.log("evento", this.isDeny);
      }
    },
    closeDelete() {
      this.dialogDelete = false;
      this.$nextTick(() => {
        this.editedItem = Object.assign({}, this.defaultItem);
        this.editedIndex = -1;
      });
    },
    denyItemConfirm(item) {
      if (this.isMasive) {
        this.selected.forEach((element) => {
          element.AtsStatus = 3;
          element.AtsObservation = this.AtsObservation;
        });
        this.save(this.selected, 2);
      } else {
        if (this.isDeny) {
          this.denyMobil.AtsStatus = 3;
          this.denyMobil.AtsObservation = this.AtsObservation;
          this.items.push(this.denyMobil);
        } else {
          this.denyitem.AtsStatus = 3;
          this.denyitem.AtsObservation = this.AtsObservation;
          this.items.push(this.denyitem);
        }
        this.save(this.items, 2);
      }
      this.closeDelete();
    },
    refresh() {
      this.items = [];
      this.dialogViewRequeriment = false;
      this.dialogViewOrder = false;
      this.$refs.sCrudApproval.refresh();
    },
    AddMasive(item) {
      this.selected.forEach((element) => {
        element.AtsStatus = 2;
      });
      this.save(this.selected, 1);
    },
    DenyMasive(item) {
      this.AtsObservation = "";
      this.dialogDelete = true;
      this.isMasive = true;
    },
    save(item, transaction) {
      this.$fun.alert('Confirmar Operación?','question').then((r)=>{
if(r.value){
  var message;
      if (transaction == 1) {
        message = "Guardado Correctamente";
      } else {
        message = "Actualizado Correctamente";
      }
      _sNotification.save(item, this.$fun.getUserID()).then((r) => {
        this.$fun.alert(message, "success");
        this.refresh();
      });
}
      });
    
    },

    approvalItem(item) {
      item.AtsStatus = 2;

      this.items.push(item);
      this.save(this.items, 1);
      console.log(this.items);
    },
    approvalMobil() {
      console.log("aprobar", this.requerimentMobil);
      this.requerimentMobil.AtsStatus = 2;

      this.items.push(this.requerimentMobil);
      console.log(this.items);
      this.save(this.items, 1);
    },
  },
};
</script>
