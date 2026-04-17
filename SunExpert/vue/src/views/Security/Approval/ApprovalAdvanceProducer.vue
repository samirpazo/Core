<template>
  <div>
    <s-crud
      :height="$vuetify.breakpoint.xs ? 'auto' : '200'"
      :config="configCrud"
      :filter="filter"
      searchInput
      title="Aprobación de Adelanto de Insumos"
      :single-row="this.isMobile"
      @rowSelected="rowSelected($event)"
      ref="sCrudApprovalAdvanceProducer"
    >
      <template v-slot:SecStatus="{ row }">
        <v-icon small class="mr-2" @click="viewDetail(row)">
          {{ iconmobil }}
        </v-icon>
      </template>
      <template v-if="!this.isMobile" v-slot:options>
        <v-tooltip>
          <template v-slot:activator="{ on }">
            <v-btn
              text
              v-on="on"
              :disabled="selected.length == 0"
              small
              elevation="0"
              @click="AddMasive(true)"
            >
              <v-icon style="font-size: 16px" color="success"
                >far fa-thumbs-up</v-icon
              >
            </v-btn>
          </template>
          <span>Aprobacion Masivas</span>
        </v-tooltip>
        <v-tooltip>
          <template v-slot:activator="{ on }">
            <v-btn
              text
              v-on="on"
              :disabled="selected.length == 0"
              small
              elevation="0"
              @click="DenyMasive(true)"
            >
              <v-icon style="font-size: 16px" color="error"
                >far fa-thumbs-down</v-icon
              >
            </v-btn>
          </template>
          <span>Desaprobar Masivas</span>
        </v-tooltip>
      </template>
    </s-crud>

    <v-col style="padding: 0px; margin-top: 6px" v-if="!this.isMobile">
      <div v-if="itemsFarmLots && itemsFarmLots.length > 0">
        <s-toolbar label="Fundos Asociados"></s-toolbar>
        <v-data-table
          :items-per-page="-1"
          hide-default-footer
          dense
          :items="itemsFarmLots"
          :headers="headersFarmLots"
          item-key="ApfID"
          class="mb-5 elevation-1"
        />
      </div>

      <s-toolbar :label="cabecera"></s-toolbar>
      <v-data-table
        v-if="this.typeorder == 1"
        :items-per-page="-1"
        hide-default-footer
        dense
        :items="itemsDetail"
        :headers="headersDetail"
        item-key="name"
        class="elevation-1"
      >
        <template v-slot:item.SubCategoryArticle="{ item }">
          <span class="text-center pa-0">
            {{
              item.TypeAdvance == 2
                ? item.TypeAdvanceText
                : item.SubCategoryArticle
            }}
          </span>
        </template>

        <template v-slot:item.UnitOfMeasuarement="{ item }">
          <span class="text-center pa-0">
            {{ item.TypeAdvance == 2 ? "--" : item.UnitOfMeasuarement }}
          </span>
        </template>
      </v-data-table>
      <v-data-table
        v-else
        hide-default-footer
        :items-per-page="-1"
        dense
        :items="itemsDetail"
        :headers="headersOrder"
        class="elevation-1"
      />
    </v-col>

    <v-dialog v-model="dialogDelete" max-width="500px">
      <v-card>
        <v-card-title class="headline">Esta seguro de Rechazar?</v-card-title>
        <v-card-text>
          <s-textarea
            autofocus
            label="Motivo de Rechazo"
            v-model="AtsObservation"
          />
        </v-card-text>
        <v-card-actions>
          <v-btn color="red darken-1" text @click="closeDelete">Cancelar</v-btn>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" dark @click="denyItemConfirm()"
            >confirmar</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>

    <v-dialog v-model="dialogApprove" max-width="500px">
      <v-card>
        <v-card-title class="headline">¿Está seguro de Aprobar?</v-card-title>
        <v-card-text>
          <s-textarea
            autofocus
            label="Motivo de Aprobación (Opcional)"
            v-model="AtsObservation"
          />
        </v-card-text>
        <v-card-actions>
          <v-btn color="red darken-1" text @click="closeApprove"
            >Cancelar</v-btn
          >
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" dark @click="approveItemConfirm()"
            >confirmar</v-btn
          >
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
              <v-icon class="grey lighten-1" dark> far fa-clipboard </v-icon>
            </v-list-item-avatar>

            <v-list-item-content>
              <v-list-item-title
                v-text="this.detail.AdpDocumentNumber"
              ></v-list-item-title>

              <v-list-item-subtitle>N°Requerimiento</v-list-item-subtitle>
            </v-list-item-content>
          </v-list-item>
          <v-divider inset></v-divider>
          <v-list-item>
            <v-list-item-avatar>
              <v-icon class="grey lighten-1" dark> far fa-calendar-alt </v-icon>
            </v-list-item-avatar>

            <v-list-item-content>
              <v-list-item-title
                v-text="$fun.formatDateView(this.detail.SecCreate)"
              ></v-list-item-title>

              <v-list-item-subtitle>F.Creacion</v-list-item-subtitle>
            </v-list-item-content>
          </v-list-item>
          <v-divider></v-divider>
        </v-list>

        <v-list three-line>
          <v-subheader style="height: 6px; font-weight: bold; padding: 15px">
            Listado de Items
          </v-subheader>
          <v-list-item-group v-model="selected">
            <div
              v-for="(item, index) in detail.AdvanceProducerDetail"
              :key="index"
            >
              <v-list-item style="min-height: 0.5px">
                <template>
                  <v-list-item-content style="align-items: flex-start">
                    <v-list-item-subtitle
                      class="text--primary"
                      v-text="item.LsDescription"
                    >
                    </v-list-item-subtitle>
                  </v-list-item-content>

                  <v-list-item-action>
                    <v-list-item-action-text></v-list-item-action-text>
                    {{ item.Quantity }}
                    {{ item.DedUnit }}
                  </v-list-item-action>
                </template>
              </v-list-item>

              <v-divider v-if="index < detail.AdvanceProducerDetail.length - 1">
              </v-divider>
            </div>
          </v-list-item-group>
        </v-list>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn
            color="red darken-1"
            dark
            @click="denyItem($event)"
            style="width: 90px"
            >Desaprobar</v-btn
          >
          <v-btn
            color="blue darken-1"
            dark
            @click="approveItem()"
            style="width: 90px"
            >APROBAR</v-btn
          >
          <v-spacer></v-spacer>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>
<script>
import _sAdvanceProducerApproval from "@/services/Technicalassistance/AdvanceProducerApprovalService.js";
import _sOrder from "@/services/Logistics/OrderPurchaseService";
import _sService from "@/services/Logistics/ApprovalNotification.js";
import _AdvanceProducerService from "../../../services/Technicalassistance/AdvanceProducerService";

export default {
  components: {},
  props: {},
  data: () => ({
    filter: { UsrID: 0, PstID: 0 },
    dialogDelete: false,
    dialogApprove: false,
    dialogViewRequeriment: false,
    dialogViewOrder: false,
    dialogOrder: false,
    filterDetail: {
      AdpID: 0,
    },
    selected: {},
    apdID: 0,
    typeorder: 1,
    items: [],
    data: [],
    detail: [],
    AtsObservation: "",
    itemsDetail: [],
    itemsFarmLots: [],
    headersFarmLots: [
      {
        text: "Fundo",
        value: "FagName",
        sortable: false,
        align: "center",
        width: 250,
      },
      {
        text: "Lote",
        value: "FltName",
        sortable: false,
        align: "center",
        width: 80,
      },
      {
        text: "Productor",
        value: "PrdCardName",
        sortable: false,
        align: "start",
        width: 250,
      },
      {
        text: "Responsable",
        value: "PrdCardCodeRcFullName",
        sortable: false,
        align: "start",
        width: 250,
      },
      {
        text: "Zona",
        value: "ZonIDText",
        sortable: false,
        align: "start",
        width: 200,
      },
      {
        text: "S. Zona",
        value: "SzoIDText",
        sortable: false,
        align: "start",
        width: 200,
      },
      {
        text: "Dirección",
        value: "FagAddress",
        sortable: false,
        align: "start",
        width: 250,
      },
      {
        text: "T. Cultivo",
        value: "TypeCropText",
        sortable: false,
        align: "center",
        width: 100,
      },
      {
        text: "Cultivo",
        value: "TypeCultiveText",
        sortable: false,
        align: "center",
        width: 100,
      },
      {
        text: "Variedad",
        value: "VrtIDText",
        sortable: false,
        align: "center",
        width: 100,
      },
      {
        text: "Hectareas.",
        value: "FltHectares",
        sortable: false,
        align: "right",
        width: 80,
      },
      {
        text: "Plantas",
        value: "FltPlants",
        sortable: false,
        align: "right",
        width: 80,
      },
      {
        text: "Volumen (Tn)",
        value: "FltVolume",
        sortable: false,
        align: "right",
        width: 80,
      },
      {
        text: "Fenológico",
        value: "typeStatePhenologicalName",
        sortable: false,
        align: "start",
        width: 100,
      },
      {
        text: "% Fenológico",
        value: "StpPercentage",
        sortable: false,
        align: "right",
        width: 80,
      },
      {
        text: "Inicio Cosecha",
        value: "DateBeginHarvest",
        sortable: false,
        align: "center",
        width: 100,
      },
      {
        text: "Fin Cosecha",
        value: "DateEndHarvest",
        sortable: false,
        align: "center",
        width: 100,
      },
      {
        text: "Potencial. Jabas",
        value: "FltJabasPotential",
        sortable: false,
        align: "right",
        width: 90,
      },
      {
        text: "Proyeccion. Jabas",
        value: "WptProjectedJabas",
        sortable: false,
        align: "right",
        width: 90,
      },
    ],
    headersDetail: [
      { text: "# Insumo", value: "ApdID", sortable: true, width: 80 },
      {
        text: "Tipo Insumo",
        value: "SubCategoryArticle",
        sortable: true,
        width: 200,
      },
      { text: "Descripción", value: "Description" },
      { text: "Unid. Medida", value: "UnitOfMeasuarement", sortable: false },
      { text: "Cantidad", value: "Quantity", sortable: false },
    ],
    cabecera: "Detalle",
    headersOrder: [
      { text: "# Insumo", value: "LsID", sortable: true, width: 80 },
      {
        text: "Tipo Insumo",
        value: "DedDescription",
        sortable: true,
        width: 80,
      },
      { text: "Descripcion", value: "LsDescription" },
      { text: "Unid. Medida", value: "DedUnit", sortable: false },
      { text: "Cantidad", value: "Quantity", sortable: false },
    ],
    isMasive: false,
    denyitem: {},
    requerimentMobil: {},
    isDeny: false,
    denyMobil: {},
    iconmobil: "far fa-envelope",
    adpID: 0,
  }),
  watch: {
    dialogDelete(val) {
      val || this.closeDelete();
    },
    dialogApprove(val) {
      val || this.closeApprove();
    },
    filterDetail() {
      return { AdpID: this.adpID };
    },
    dialogViewOrder() {
      if (this.dialogViewOrder == false) this.iconmobil = "far fa-envelope";
    },
    dialogViewRequeriment() {
      if (this.dialogViewRequeriment == false)
        this.iconmobil = "far fa-envelope";
    },
  },
  created() {
    this.filter.UsrID = this.$fun.getUserID();
    this.filter.PstID = this.$fun.getUserInfo().CtrContract.PstID;
    this.filter.TypeRequirement = 1;
  },
  computed: {
    configCrud() {
      return {
        model: {
          AtsID: "ID",
          ReqDate: "date",
          AleStatus: "int",
          AtsStatus: "",
          SecCreate: "date",
          SecStatus: "int",
        },
        service: _sAdvanceProducerApproval,
        headers: this.isMobile
          ? [
              { text: "", value: "SecStatus", align: "center", width: "5" },
              { text: "N°Req", value: "AdpDocumentNumber" },
              { text: "Fecha", value: "SecCreate" },
              { text: "Usuario", value: "UsrName" },
            ]
          : [
              { text: "N°Req", value: "AdpDocumentNumber", width: "180" },
              {
                text: "Fecha",
                value: "SecCreate",
                width: "100",
                sorteable: true,
              },
              { text: "Usuario", value: "UsrName", width: "180" },
              { text: "Área", value: "AreName", sorteable: true },
              { text: "Justificacion", value: "AdpJustification" },
              { text: "Observación", value: "Observation" },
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
        this.adpID = item[item.length - 1].AdpID;
        this.typeorder = 1;
      } else {
        this.adpID = 0;
        this.typeorder = 0;
        this.itemsDetail = [];
        this.itemsFarmLots = [];
        this.cabecera = "Detalle";
      }
      if (this.adpID != 0) this.getdataGeneral(this.adpID, this.typeorder);
    },
    getdataGeneral(AdpID, type) {
      const parametersPagination = {
        filter: {},
        draw: 1,
        start: 0,
        length: 10,
        order: [{ dir: "asc", column: "" }],
        searchText: "",
      };
      this.data = { AdpID: AdpID };

      _sAdvanceProducerApproval
        .byID(this.data, this.$fun.getUserID())
        .then((r) => {
          if (r.status == 200) {
            console.log("data", r.data);
            this.detail = { ...r.data };
            this.itemsDetail = this.detail.AdvanceProducerDetail;
            this.cabecera = "Detalle de Items " + this.detail.AdpDocumentNumber;
          }
        });

      _AdvanceProducerService
        .getAdvanceProducerFarmLots(
          parametersPagination,
          AdpID,
          this.$fun.getUserID(),
        )
        .then((res) => {
          if (res.status == 200) {
            const { data } = res.data;
            this.itemsFarmLots = data;
          }
        });
    },
    getdata(id, type) {
      this.dialogViewRequeriment = true;
      this.dialogViewOrder = false;
      this.data.AdpID = id;
      // Requerimiento
      _sAdvanceProducerApproval
        .byID(this.data, this.$fun.getUserID())
        .then((r) => {
          if (r.status == 200) {
            console.log("data", r.data);
            this.detail = { ...r.data };
            this.detail.SecCreate = this.moment(
              this.detail.SecCreate,
              this.$const.FormatDateDB,
            ).format(this.$const.FormatDateView);
          }
        });
    },

    viewDetail(item) {
      this.requerimentMobil = item;
      this.iconmobil = "far fa-envelope-open";
      this.isDeny = true;
      this.denyMobil = item;
      this.getdata(item.AdpID, 1);
    },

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
          element.DocumentNumber = element.AdpDocumentNumber;
          element.DocEntry = element.AdpID;
          element.TypeApproval = 3;
          element.UsrCreateID = this.$fun.getUserID();
          element.UsrUpdateID = this.$fun.getUserID();
          element.AtsStatus = 3;
          element.AtsObservation = this.AtsObservation;
        });
        this.save(this.selected, 2);
      } else {
        if (this.isDeny) {
          this.denyMobil.DocumentNumber = this.denyMobil.AdpDocumentNumber;
          this.denyMobil.DocEntry = this.denyMobil.AdpID;
          this.denyMobil.TypeApproval = 3;
          this.denyMobil.AtsStatus = 3;
          this.denyMobil.UsrCreateID = this.$fun.getUserID();
          this.denyMobil.UsrUpdateID = this.$fun.getUserID();
          this.denyMobil.AtsObservation = this.AtsObservation;
          this.items.push(this.denyMobil);
        } else {
          this.denyitem.DocumentNumber = this.denyitem.AdpDocumentNumber;
          this.denyitem.DocEntry = this.denyitem.AdpID;
          this.denyitem.TypeApproval = 3;
          this.denyitem.AtsStatus = 3;
          this.denyitem.UsrCreateID = this.$fun.getUserID();
          this.denyitem.UsrUpdateID = this.$fun.getUserID();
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
      this.$refs.sCrudApprovalAdvanceProducer.refresh();
    },
    AddMasive(item) {
      this.AtsObservation = "";
      this.dialogApprove = true;
      this.isMasive = true;
    },
    DenyMasive(item) {
      this.AtsObservation = "";
      this.dialogDelete = true;
      this.isMasive = true;
    },
    approveItem() {
      this.AtsObservation = "";
      this.dialogApprove = true;
      this.isMasive = false;
      this.isDeny = this.isMobile;
    },
    closeApprove() {
      this.dialogApprove = false;
      this.$nextTick(() => {
        this.AtsObservation = "";
      });
    },
    approveItemConfirm() {
      if (this.isMasive) {
        this.selected.forEach((element) => {
          element.AtsStatus = 2;
          element.DocumentNumber = element.AdpDocumentNumber;
          element.DocEntry = element.AdpID;
          element.TypeApproval = 3;
          element.UsrCreateID = this.$fun.getUserID();
          element.UsrUpdateID = this.$fun.getUserID();
          element.AtsObservation = this.AtsObservation;
        });
        this.save(this.selected, 1);
      } else {
        this.items = [];
        this.requerimentMobil.DocumentNumber =
          this.requerimentMobil.AdpDocumentNumber;
        this.requerimentMobil.DocEntry = this.requerimentMobil.AdpID;
        this.requerimentMobil.TypeApproval = 3;
        this.requerimentMobil.AtsStatus = 2;
        this.requerimentMobil.AtsObservation = this.AtsObservation;
        this.items.push(this.requerimentMobil);
        this.save(this.items, 1);
      }
      this.closeApprove();
    },
    save(item, transaction) {
      this.$fun.alert("Confirmar Operación?", "question").then((r) => {
        if (r.value) {
          var message;
          if (transaction == 1) {
            message = "Guardado Correctamente";
          } else {
            message = "Actualizado Correctamente";
          }

          _sAdvanceProducerApproval
            .save(item, this.$fun.getUserID())
            .then((r) => {
              this.$fun.alert(message, "success");
              this.refresh();
            });
        }
      });
    },

    approvalMobil() {
      // Replaced by approveItem / approveItemConfirm
    },
  },
};
</script>
