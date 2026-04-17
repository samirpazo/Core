<template>
  <div>
      <v-btn
        absolute
        top
        right
        @click="togglePanel"
        x-small
        :color="'success'"
        class="btn-panel"
      >
        <v-icon>{{ showPanel ? 'mdi-chevron-double-right' : 'mdi-chevron-double-left' }}</v-icon>
      </v-btn>
      
    <v-row>
      
      <v-col :lg="showPanel ? 8 : 12">
        <v-dialog v-if=showQuoteEdit v-model="showQuoteEdit" width="70%" persistent transition="dialog-bottom-transition">
          <QuoteEdit :items=this.itemsSAP @close='showQuoteEdit = false; itemsSAP = []'></QuoteEdit>
        </v-dialog>

        <v-dialog
          v-model="deleteDialog"
          max-width="700"
          persistent
        >
          <v-card>
            <v-card-title class="headline error white--text">
              <v-icon color="white" class="mr-2">mdi-alert-circle</v-icon>
              Confirmar Anulación
            </v-card-title>

            <v-card-text class="pt-4">
              <v-alert
                type="warning"
                text
                dense
                class="mb-4"
              >
                Está a punto de anular {{ itemsToDelete.length }} requerimiento(s)
              </v-alert>

              <div class="mb-4">
                <div class="subtitle-1 font-weight-bold mb-2">
                  Requerimientos a anular:
                </div>
                <v-simple-table dense>
                  <template v-slot:default>
                    <thead>
                      <tr>
                        <th class="text-left">N° Requerimiento</th>
                        <th class="text-left">Línea</th>
                        <th class="text-left">Descripción</th>
                        <th class="text-left">Comentario</th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr v-for="item in itemsToDelete" :key="item.DerID">
                        <td>{{ item.ReqDocumentNumber }}</td>
                        <td>{{ item.DerNumLine }}</td>
                        <td>{{ item.DerDescription }}</td>
                        <td>{{ item.DerObservation }}</td>
                      </tr>
                    </tbody>
                  </template>
                </v-simple-table>
              </div>

              <v-textarea
                v-model="DerReasonRemoved"
                label="Motivo de Anulación *"
                placeholder="Ingrese el motivo por el cual se anulan estos requerimientos (mínimo 4 caracteres)"
                outlined
                rows="3"
                counter
                :rules="[rules.required, rules.minLength]"
                :error-messages="reasonError"
                @input="reasonError = ''"
              ></v-textarea>

              <div class="caption red--text">
                * Campo obligatorio. Debe ingresar al menos 4 caracteres válidos (sin contar espacios).
              </div>
            </v-card-text>

            <v-divider></v-divider>

            <v-card-actions>
              <v-spacer></v-spacer>
              <v-btn
                text
                @click="closeDeleteModal"
              >
                Cancelar
              </v-btn>
              <v-btn
                color="error"
                @click="confirmDelete"
                :disabled="!isReasonValid"
              >
                <v-icon left small>mdi-delete</v-icon>
                Anular
              </v-btn>
            </v-card-actions>
          </v-card>
        </v-dialog>

        <div>
          <v-dialog v-if="dialogLoad" v-model="dialogLoad" persistent transition="dialog-bottom-transition">
            <order-edit 
              @onClose=" dialogLoad = false; refresh();" 
              @clearItems='itemsSAP = [];'
              @onCloseClear=" dialogLoad = false; refresh(); itemsSAP = [];"
              :typeOrder="1" 
              :order="order" 
              isStatusActive
              @clearItemsCard="clearItemsCard();"></order-edit>
          </v-dialog>
        </div>
        <s-toolbar :add="$fun.getSecurity().IsAllowAdd" remove excel @excel='excel($event)' @add='previewSap(true)' @removed=openDeleteModal(itemsSAP) search-input
          label="Requerimientos de Compra" search :searchIcon="''"  @searchBtnEvent='searchBtnEvent' @textSearch='textSearch = $event'>
          <template v-slot:options>
            <v-tooltip bottom="">
              <template v-slot:activator="{ on }">
                <v-btn small text v-on="on" elevation="0" @click="printQoute(true)">
                  <v-icon style="font-size:16px;">fas fa-book-reader</v-icon>
                </v-btn>
              </template>
              <span>Generar Solicitud de Cotización</span>
            </v-tooltip>
          </template>
        </s-toolbar>
        <v-card elevation="0">
          <v-container>
            <v-col class="pt-0">
              <v-row :style="justify='left'" dense>
                <v-col sm="4">
                  <s-select-area label="Filtro por Área" clearable v-model="filter.AreID"></s-select-area>
                </v-col>
                <v-col sm="4">
                  <s-articles-items label="Rubro de Articulos" clearable v-model="filter.ItemsCod"></s-articles-items>
                </v-col>
                <v-col sm="2">
                  <s-select-definition :def="1592" v-model="filter.TypePriority" label="Prioridad" clearable></s-select-definition>
                </v-col>
                <v-col sm="2">
                  <s-switch class="mt-2" v-model="filter.Everybody" label="Todos" @input="change($event)"></s-switch>
                </v-col>
                <v-col sm="5">
                  <s-date label="Fecha Inicio" v-model="filter.BeginDate" :nullable="clearDate" :disabled="clearDate"></s-date>
                </v-col>
                <v-col sm="5">
                  <s-date label="Fecha Fin" v-model="filter.EndDate" :nullable="clearDate" :disabled="clearDate"></s-date>
                </v-col>
              </v-row>
            </v-col>
          </v-container>
        </v-card>
        <v-data-table :loading="loading" fixed-header :items=itemsDetail v-model="itemsSAP" height="420" dense show-select item-key="DerID" @item-selected="onItemSelected"
          :headers=config.headers>
          <!-- <template v-slot:[`item.action`]="{ item }">
            <v-btn x-small elevation="0" @click="showRowData(item)">
              <v-icon color="success" x-small>
                    fas fa-check
                  </v-icon>
            </v-btn>
          </template> -->
          <!-- eslint-disable-next-line vue/valid-v-slot -->
          <template v-slot:item.DerStatus="{ item }">
            <v-chip x-small :color="item.DerStatus == 7 ? 'error' : item.DerStatus == 6 ? 'primary' : ''">
              {{ item.DerStatus == 7 ? 'Artículo de Baja' : item.DerStatus == 6 ? 'Cotizado' : 'Autorizado' }}
            </v-chip>
          </template>
          <!-- eslint-disable-next-line vue/valid-v-slot -->
          <template v-slot:item.ReqAuthorizationDate="{ item }">
            {{ $moment(item.ReqAuthorizationDate).format('L') }}
          </template>
        </v-data-table>
      </v-col>

      <v-slide-x-transition>
        <v-col lg="4" class="transition-column-right" :class="{ 'hidden-panel': !showPanel }">
          <v-card class="mx-auto" max-width="500" border flat>
            <v-toolbar class="s-card-title" dense rounded elevation="0">
              <v-toolbar-title class="">Requerimientos 
                <v-chip
                  v-if="itemsCard.length"
                  class="ml-2"
                  small
                  color="blue"
                  text-color="white"
                >
                  {{ itemsCard.length }}
                </v-chip>
              </v-toolbar-title>
              <v-spacer></v-spacer>
              <v-btn text x-small @click="showDialogCard()" v-if="$fun.getSecurity().IsAllowAdd">
                <v-icon x-small>far fa-eye </v-icon>
              </v-btn>
            </v-toolbar>
            <v-col>

              <v-list dense>
                <template v-if="itemsCard.length">
                  <v-list-item
                    v-for="(item, index) in itemsCard"
                    :key="index"
                    class="d-flex justify-space-between align-center"
                  >
                    <v-list-item-content>
                      <v-list-item-title>
                        <strong>{{ item.ReqDocumentNumber }}</strong> - {{ item.DerDescription }}
                      </v-list-item-title>
                      <v-list-item-subtitle>
                        N° articulo: {{ item.ArtCode }} | UM. : {{ item.UnitMeasurement }}
                      </v-list-item-subtitle>
                    </v-list-item-content>
                    <v-list-item-action>
                      <v-btn icon small @click="removeItem(index)">
                        <v-icon color="error">mdi-delete</v-icon>
                      </v-btn>
                    </v-list-item-action>
                  </v-list-item>
                </template>
                <template v-else>
                  <v-list-item>
                    <v-list-item-content class="text-center">
                      <v-list-item-title>No hay requerimientos añadidos</v-list-item-title>
                    </v-list-item-content>
                  </v-list-item>
                </template>
              </v-list>

            </v-col>
          </v-card>
        </v-col>
      </v-slide-x-transition>
    </v-row>
  </div>
</template>
<script>
import OrderEdit from "@/views/Logistics/OrderPurchase/OrderPurchaseEdit.vue";
import QuoteEdit from "@/views/Logistics/Quote/QuoteEdit.vue";
import _sRequirementDetail from "@/services/Logistics/RequirementDetailService";
import _sRequirement from "../../../services/Logistics/RequirementService";
import _sOrderPurchase from "@/services/Logistics/OrderPurchaseService";
import _sOtherSupport from "@/services/Security/OtherSupportService.js";
import SArticlesGroup from "@/components/Utils/Logistics/SArticlesGroup.vue";
import SArticlesItems from "@/components/Utils/Logistics/SArticlesItems.vue";
import _sGenParamService 		from "@/services/General/ParameterService";

export default {
  name: "OrderPurchaseAttention",
  components: {
    SArticlesGroup,
    SArticlesItems,
    OrderEdit, QuoteEdit
  },
  props: { model: false },
  data: () => ({
    loading: false,
    itemsDetail: [],
    itemsCard: [],
    showQuoteEdit: false,
    showPanel: false,
    textSearch: '',
    filter: {

      AreID: 0,
      BeginDate: null,
      EndDate: null,
      TypeRequirement: 1,
      ItemsCod: -1,
      Everybody: 1,
      TypePriority: null
    },
    clearDate: true,
    config: {
      service: _sRequirementDetail,
      model: {
        DerID: "ID",
        ReqDocumentNumber: "string",
        ReqAuthorizationDate: "date",
        ReqDate: "date",
        ReqAccount: "string",
        ImpDiscount: "double",
        AvgPrice: "numeric",
        DiscPrcnt: "numeric",
        OddNumberLine: 0, DerStatus: ''
      },
      headers: [
        // { text: "Acción", value: "action", sortable: false, width: 100, },
        { text: "Est", value: "DerStatus", width: 70, },
        { text: "N° Requerimiento", value: "ReqDocumentNumber", width: 160, },
        { text: "Tipo de Prioridad", value : "TypePriorityName", sortable: false },
        { text: "N° articulo", value: "ArtCode", width: 70, },
        { text: "Artículo", value: "DerDescription", width: 530, },
        { text: "UM", value: "UnitMeasurement", width: 70, },
        { text: "Cant.Sol.", value: "DerQuantity", width: 90, },
        { text: "Cant.Aten.", value: "DerQuantityServed", width: 70, },
        // {text: "Cant.Pend.",value: "DerQuantity", width: 100,},
        { text: "F.Autorizacion", value: "ReqAuthorizationDate", width: 120, },
        { text: "Moneda", value: "LastPurCur", width: 100, },
        { text: "U.Prc. Compra", value: "LastPurPrc", width: 120, },
        { text: "Stock Principal", value: "OnHand", width: 120, },
        { text: "Centro de Costo", value: "CceName", sortable: false, width: 250, },
        { text: "T.Costo", value: "TypeCostName", },
        { text: "Linea Negocio", value: "BslName", sortable: false, width: 250, },
        { text: "Proyecto", value: "PrjName", sortable: false, width: 250 },
        { text: "Comentario", value: "DerObservation", sortable: false, width: 300 },
        // { text: "Tipo de Prioridad", value : "TypePriorityName", sortable: false }
      ],
    },
    value: null,
    itemsSAP: [],
    SupID: "",
    Supplier: null,
    dialogLoad: false,
    TaxCode: null,
    itemsConcept: [],
    itemsAccount: [],
    AcoID: null,
    ConID: null,
    ConName: null,
    order: { detail: [] },
    exchangeList: [],
    exchangeDate: null,
    DocCurrency: null,
    enableLocalStorageSync: 0,
    deleteDialog: false,
    itemsToDelete: [],
    DerReasonRemoved: '',
    reasonError: '',
    rules: {
      required: value => !!value || 'El motivo es obligatorio',
      minLength: value => {
        const trimmed = (value || '').replace(/\s/g, '');
        return trimmed.length >= 4 || 'Debe ingresar al menos 4 caracteres válidos';
      }
    }
  }),
  mounted() {
    this.initialize();
    this.refresh();
  },
  created() {
    _sGenParamService.search(
      { PrmName: "lgsEnableLocalStorageSync" },
      this.$fun.getUserID(),
    )
    .then(resp => {
      if(resp.data != null)
      {
        this.enableLocalStorageSync = parseInt(resp.data.PrmValue) || 0;
      }
    });

    const storedItems = localStorage.getItem("purchaseRequirement");
    if (storedItems) {
      try {
        this.itemsCard = JSON.parse(storedItems);
      } catch (error) {
        console.error("Error al parsear los datos de localStorage:", error);
        this.itemsCard = [];
      }
    }

    // Cargar los datos de la tabla
    _sRequirementDetail.pagination({ filter: this.allRegister(this.filter) }, this.$fun.getUserID()).then((r) => {
      console.log("ver data ", r.data.data);
      this.itemsDetail = r.data.data;
      
      if (this.enableLocalStorageSync === 1) {
        this.syncChecksWithLocalStorage();
      }
    });
  },
  methods: {
    syncChecksWithLocalStorage() {
      // Marcar los items que están en itemsCard
      this.itemsSAP = this.itemsDetail.filter(item => 
        this.itemsCard.some(cardItem => cardItem.DerID === item.DerID)
      );
    },
    onItemSelected(event) {
      if (event.value) {
        // Agregar el item si está seleccionado y no existe
        if (!this.itemsCard.find(x => x.DerID === event.item.DerID)) {
          this.itemsCard.push(event.item);
          this.updateLocalStorageP();
        }
      } else {
        // Eliminar el item si está deseleccionado
        const index = this.itemsCard.findIndex(x => x.DerID === event.item.DerID);
        if (index !== -1) {
          this.itemsCard.splice(index, 1);
          this.updateLocalStorageP();
        }
      }
    },
    allRegister(lfilter){
      let ofilter = {...lfilter};
      if (ofilter.Everybody == 1) {
        ofilter.BeginDate = null;
        ofilter.EndDate = null;
      }  
      return ofilter;
    },
    excel() {
       
      _sRequirementDetail.excel({ filter: this.allRegister(this.filter) }, this.$fun.getUserID()).then((r) => {
        this.$fun.downloadFile(r.data, this.$const.TypeFile.EXCEL, 'Requerimientos por atender');
      });
    },
    initialize() { },
    refresh() {
       this.loading = true;
      _sRequirementDetail.pagination({ filter: this.allRegister(this.filter), searchText: this.textSearch }, this.$fun.getUserID()).then((r) => {
        this.itemsDetail = r.data.data;
        this.itemsSAP = [];
        this.loading = false;
        
        if (this.enableLocalStorageSync === 1) {
          this.syncChecksWithLocalStorage();
        }
      });
    },
    openDeleteModal(items) {
      if (!items || items.length === 0) {
        this.$fun.alert("No ha seleccionado ningún registro", "warning");
        return;
      }
      
      this.itemsToDelete = [...items];
      this.DerReasonRemoved = '';
      this.reasonError = '';
      this.deleteDialog = true;

      console.log("itemsToDelete", this.itemsToDelete);
    },

    closeDeleteModal() {
      this.deleteDialog = false;
      this.itemsToDelete = [];
      this.DerReasonRemoved = '';
      this.reasonError = '';
    },

    confirmDelete() {
      const trimmedReason = this.DerReasonRemoved.replace(/\s/g, '');
      
      if (trimmedReason.length < 4) {
        this.reasonError = 'Debe ingresar al menos 4 caracteres válidos (sin contar espacios)';
        return;
      }

      const items = this.itemsToDelete.map(item => ({
        ...item,
        DerStatus: 9,
        UsrUpdateID: this.$fun.getUserID(),
        DerReasonRemoved: this.DerReasonRemoved
      }));

      this.deleted(items);
    },
    deleted(items) {
      // items.map((item) => {
      //   item.DerStatus = 9;
      //   item.UsrUpdateID = this.$fun.getUserID();
      //   return item;
      // })
      this.$fun.alert('Seguro de Anular?', 'question').then((r) => {
        if (r.value) {
          _sRequirementDetail.save(items, this.$fun.getUserID()).then(() => {
            this.$fun.alert('Anulado Correctamente', 'success');
            this.closeDeleteModal();
            this.clearItemsCard();
            this.refresh();
          });
        }
      });

    },
    rowSelected(items) {
      if (items.length > 0) {
        this.itemsSAP = items;
        for (let i = 0; i < this.itemsSAP.length; i++) {
          this.itemsSAP[i].OddNumberLine = i + 1;
          items.forEach((element) => {
            this.itemsSAP[i].OddQuantity = element.DerQuantity;
          });
        }
      } else this.itemsSAP = [];
    },
    change() {
      let dateCurrent = this.$fun.getDate(0);
      
      if (this.filter.Everybody == 1) { 
        dateCurrent = null; 
      }  
      this.filter.BeginDate = dateCurrent;
      this.filter.EndDate = dateCurrent;
      
      this.clearDate = this.filter.Everybody == 1 ? true : false;
      this.$emit("input", dateCurrent); 
    },
    previewSap() {
      if (this.model) { this.$emit('selected', this.itemsSAP); return; }
      //  this.itemsSAP.map((e)=>e.DerQuantity=e.DerQuantity-e.DerQuantityServed);
      // console.log(this.itemsSAP);
      this.order.detail = this.itemsSAP;

      for (let i = 0; i < this.order.detail.length; i++) {
        this.order.detail[i].OddMeasureUnit = this.order.detail[i].UnitMeasurement;
        this.order.detail[i].OddDescription = this.order.detail[i].DerDescription;
        this.order.detail[i].OddObservation = this.order.detail[i].DerObservation;
        this.order.detail[i].OddQuantity = this.order.detail[i].DerQuantity;
        this.order.detail[i].Line = i + 1;
      }
      if (this.itemsSAP.length > 0) this.dialogLoad = true;
    },
    close() {
      this.dialogLoad = false;
    },
    SavePrice(item) {
      if (item.OddQuantity == null) item.DiscPrcnt = 0;
      else item.AvgPrice = item.OddUnitPrice * item.OddQuantity;
      this.SumTotal();
    },
    saveCalcuteImp(item) {
      if (item.ImpDiscount == null) item.DiscPrcnt = 0;
      else item.DiscPrcnt = item.AvgPrice * (item.ImpDiscount / 100);
    },
    saveTax(item) {
      if (this.TaxCode != null) {
        this.$nextTick().then(() => {
          alert(this.TaxCode.DedDescription);
          this.itemsSAP[item.OddNumberLine - 1].TaxCode = this.TaxCode.DedAbbreviation;
          this.itemsSAP[item.OddNumberLine - 1].ImpDiscount = this.TaxCode.DedHelper;
          this.itemsSAP[item.OddNumberLine - 1].DiscPrcnt = item.AvgPrice == null ? 0 : item.AvgPrice * (item.ImpDiscount / 100);
          this.itemsSAP = Object.assign(this.itemsSAP, []);
          this.SumTotal();
        });
      }
    },
    saveAccount(item) {
      if (this.AcoID != null) {
        this.$nextTick().then(() => {
          this.itemsSAP[item.OddNumberLine - 1].ReqAccount = this.AcoID.CsaAccount;
          this.itemsSAP = Object.assign(this.itemsSAP, []);
        });
      }
    },
    SumTotal() {
      this.itemsSAP.forEach((element) => {
        this.Opor.OrdSubTotal = +element.AvgPrice;
        this.Opor.OrdTaxAmount = +element.DiscPrcnt;
      });

      this.Opor.OrdTotal = this.Opor.OrdSubTotal + this.Opor.DiscPrcnt + this.Opor.OrdTaxAmount;
    },
    Isvalidate() { },
    load() {
      this.Opor.TypeCurrency = this.DocCurrency.DedValue;
      this.Opor.OrdDate = this.$fun.getDate();
      this.Opor.Detail = this.itemsSAP;
      if (this.Isvalidate()) {
        this.Opor.OrdCardCode = this.Supplier.SupID;
        this.Opor.OrdCardName = this.Supplier.SupName;

        this.$fun.alert("Seguro de Guardar?", "question").then((val) => {
          if (val.value) {
            this.processingSAP = true;
            _sOrderPurchase.save(this.Opor, this.$fun.getUserSAPInfo().UsrID).then(
              (r) => {
                if (r.status == 200) this.$fun.alert("Registro correcto", "success");
                this.dialogLoad = false;
              },
              (e) => {
                this.dialogLoad = false;
              }
            );
          }
        });
      }
    },

    SelectRate(item) {
      let Rate;
      let Currency = 0;
      if (this.DocCurrency != null) {
        this.exchangeList.forEach((element) => {
          if (item.DedAbbreviation == element.name) {
            Rate = element.value;
            Currency = item.DedValue;
          }
        });
      } else Rate = 0;
      this.Opor.OrdDocRate = Rate;
    },
    printQoute() {
      this.showQuoteEdit = true;
      /*  let req = {
          ReqID: 0,
          RequestCollectedSAP: this.$fun.getUserInfo().NtpFullName,
          Detail: this.itemsSAP,
        };
        _sRequirement.quote(req, this.$fun.getUserID()).then((r) => {
          this.$fun.downloadFile(r.data, this.$const.TypeFile.PDF, this.$fun.getUserID());
        });
        console.log(req);*/
    },
    showRowData(row) {
      if (this.itemsCard.find((x) => x == row) == null) this.itemsCard.push(row);
      this.updateLocalStorageP();
    },
    removeItem(index) {
      const itemToRemove = this.itemsCard[index];
      
      this.itemsCard.splice(index, 1);
      
      if (this.enableLocalStorageSync === 1) {
        const sapIndex = this.itemsSAP.findIndex(x => x.DerID === itemToRemove.DerID);
        if (sapIndex !== -1) {
          this.itemsSAP.splice(sapIndex, 1);
        }
      }
      
      this.updateLocalStorageP();
    },
    showDialogCard() {
      if (this.itemsCard.length > 0) {

        this.order.detail = this.itemsCard;
        for (let i = 0; i < this.order.detail.length; i++) {
          this.order.detail[i].OddDescription =
            this.order.detail[i].DerDescription;
          this.order.detail[i].OddObservation =
            this.order.detail[i].DerObservation;
          this.order.detail[i].OddQuantity = this.order.detail[i].DerQuantity;;
          this.order.detail[i].Line = i + 1;
          this.order.detail[i].OddAccount = this.order.detail[i].ReqAccount;
        }

        this.dialogLoad = true;
      } else this.$fun.alert("No ha seleccionado ningún registro", "warning");
    },
    updateLocalStorageP() {
      // Guardar en localStorage
      localStorage.setItem("purchaseRequirement", JSON.stringify(this.itemsCard || []));
    },
    clearItemsCard() {
        this.itemsCard = [];
        if (this.enableLocalStorageSync === 1) {
          this.itemsSAP = [];
        }
        this.updateLocalStorageP();
    },
    togglePanel() {
      if (this.showPanel) {
        const sidePanel = document.querySelector('.transition-column-right');
        if (sidePanel) {
          sidePanel.classList.add('hidden-panel');
        }

        setTimeout(() => {
          this.showPanel = false;
        }, 500);
      } else {

        this.showPanel = true;

        this.$nextTick(() => {
          const sidePanel = document.querySelector('.transition-column-right');
          if (sidePanel) {
            sidePanel.classList.remove('hidden-panel');
          }
        });
      }
    },
    searchBtnEvent() {
      console.log("Buscar por: ", this.textSearch);
      this.refresh();
    },
  },
  computed: {
    isReasonValid() {
      const trimmed = this.DerReasonRemoved.replace(/\s/g, '');
      return trimmed.length >= 4;
    }
  },
  watch: {
    'filter.BeginDate'() {
      this.refresh();
    },
    'filter.EndDate'() {
      this.refresh();
    },
    'filter.Everybody'() {
      this.refresh();
    },
    'filter.ItmsGrpCod'() {
      this.refresh();
    },
    'filter.AreID'() {
      this.refresh();
    },
    'filter.ItemsCod'() {
      this.refresh();
    },
    'filter.TypePriority'() {
      this.refresh();
    },
  }
};
</script>

<style>
.transition-column-right {
  transition: all 0.5s ease;
  opacity: 1;
  transform: scale(1);
}

.hidden-panel {
  opacity: 0;
  transform: scale(0.5);
  width: 0 !important;
  padding: 0 !important;
  margin: 0 !important;
  overflow: hidden;
}

.btn-panel {
  margin-right: -16px;
  margin-top: -3px;
  z-index: 100;
}
</style>