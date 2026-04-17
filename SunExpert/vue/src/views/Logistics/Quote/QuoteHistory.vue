<template>
    <v-container>
		<div>
			<s-crud
				:config="config"
        :filter="filter"
				remove
				search-input
				title="Cotizaciones"
        ref="QuoteHistoryCrud"
				@save="save($event)"
				height="auto"
        @rowSelected="onRowSelected($event)"
			>
        <template v-slot:options>
            <v-tooltip bottom>
                <template v-slot:activator="{ on }">
                    <v-btn
                        icon
                        v-on="on"
                        :disabled="!selectedQuoteId"
                        @click="openDetail"
                    >
                        <v-icon>mdi-eye</v-icon>
                    </v-btn>
                </template>
                <span>Ver Detalles</span>
            </v-tooltip>
            <v-tooltip bottom>
                <template v-slot:activator="{ on }">
                    <v-btn
                        icon
                        v-on="on"
                        :disabled="!canCreateOrder"
                        @click="createOrder"
                    >
                        <v-icon>mdi-file-document-edit-outline</v-icon>
                    </v-btn>
                </template>
                <span>Generar OC</span>
            </v-tooltip>
        </template>
      </s-crud>
    </div>

    <!-- Quote Detail Dialog -->
    <v-dialog v-model="showDetail" max-width="95%">
      <QuoteDetail 
        v-if="selectedQuoteId" 
        :quoteId="selectedQuoteId" 
        @close="showDetailModal"
      />
    </v-dialog>
    
    <v-dialog v-model="dialogOrder" transition="dialog-bottom-transition">
        <OrderPurchaseEdit
            v-if="dialogOrder"
            :order="order"
            :value="null" 
            :typeOrder="order.TypeOrder"
            :isStatusActive="true"
            @onOrderCreated="handleOrderCreated"
            @onClose="dialogOrder = false; load()"
        />
    </v-dialog>
  </v-container>
</template>

<script>

import _sLgsQuotation from "@/services/Logistics/LgsQuotationService.js";
import QuoteDetail from "./QuoteDetail.vue";
import OrderPurchaseEdit from "@/views/Logistics/OrderPurchase/OrderPurchaseEdit.vue";
import _sRequirementDetail from "@/services/Logistics/RequirementDetailService";

export default {
  name: "QuoteHistory",
  components: {
    QuoteDetail,
    OrderPurchaseEdit
  },
  props: {},
  data: () => ({
    showDetail: false,
    selectedQuoteId: null,
    selectedQuoteStatus: null,
    dialogOrder: false,
    order: { detail: [] },
    filter: {
        BeginDate: null,
        EndDate: null,
        AreID: null,
        QttStatus: null,
        SupID: null,
        UsrID: null,
    },
    config: {
      model: {
        QttID: "ID",
        QttDateLimit: "datetime"
      },
      service: _sLgsQuotation,
      headers: [
        { text: "ID", value: "QttID", sortable: false, width: 60 },
        { text: "Nro. Documento", value: "QttDocumentNumber", sortable: false, width: 60 },
        { text: "Fecha Limite", value: "QttDateLimit", sortable: false, width: 100 },
        { text: "Moneda", value: "TypeCurrencyName", sortable: false, width: 100 },
        { text: "Usuario", value: "NtpFullName", sortable: false, width: 100 },
        { text: "Estado", value: "QttStatusName", sortable: false, width: 100 },
      ],
    },
    MassiveModal: false,
  }),
  methods: {
    load(){
        this.$refs.QuoteHistoryCrud.refresh();
    },
    save(item){
        item.save();
    },
    onRowSelected(items) {
        if (items && items.length > 0) {
            this.selectedQuoteId = items[0].QttID;
            this.selectedQuoteStatus = items[0].QttStatus;
        } else {
            this.selectedQuoteId = null;
            this.selectedQuoteStatus = null;
        }
    },
    openDetail() {
        if (this.selectedQuoteId) {
            this.showDetail = true;
        }
    },
    handleOrderCreated(payload) {
        if (!this.selectedQuoteId) return;

        _sLgsQuotation.byID({ QttID: this.selectedQuoteId }, this.$fun.getUserID())
            .then(res => {
                let quote = res.data;
                console.log("data que va a guardar", quote);
                if (quote) {
                    quote.QttStatus = 5; // Estado 5: En Orden de Compra
                    _sLgsQuotation.save(quote, this.$fun.getUserID())
                        .then(() => {
                            console.log("orden creada")
                            this.load(); 
                        })
                        .catch(err => console.error("Error updating quote status", err));
                }
            });
    },
    createOrder() {
        if (!this.selectedQuoteId) return;

        this.loading = true;
        this.$fun.alert("Cargando detalles de la cotización...", "info");

        _sLgsQuotation.byID({ QttID: this.selectedQuoteId }, this.$fun.getUserID())
            .then(res => {
                const quote = res.data;
                const approvedSupplier = quote.Supplier.find(s => s.QtsStatus === 3); // 3 = Approved

                if (!approvedSupplier) {
                    this.loading = false;
                    this.$fun.alert("No hay proveedor aprobado en esta cotización.", "warning");
                    return;
                }

                let derIds = [];
                let quoteItemsMap = {};

                const processItem = (item) => {
                    if (item.DerID) {
                        derIds.push(item.DerID);
                        quoteItemsMap[item.DerID] = item;
                    }
                };

                if (approvedSupplier.Detail) {
                    approvedSupplier.Detail.forEach(processItem);
                }
                // REMOVED DetailGroup processing as per user request (sup view only)

                if (derIds.length === 0) {
                    this.loading = false;
                    this.$fun.alert("No se encontraron items asociados a requerimientos.", "warning");
                    return;
                }

                // Determine Type: Purchase (1) or Service (3)
                
                const fetchRequirements = (typeReq) => {
                     return _sRequirementDetail.pagination({ 
                         itemsPerPage: -1,
                         filter: { Everybody: 1, TypeRequirement: typeReq } 
                     }, this.$fun.getUserID());
                };

                // Try Purchase first
                fetchRequirements(1).then(reqRes => {
                    let allReqs = reqRes.data.data || [];
                    let matchItems = allReqs.filter(r => derIds.includes(r.DerID));
                    
                    let finalTypeOrder = 1;

                    // If no matches, try Service (3)
                    if (matchItems.length === 0) {
                         fetchRequirements(3).then(reqRes3 => {
                             allReqs = reqRes3.data.data || [];
                             matchItems = allReqs.filter(r => derIds.includes(r.DerID));
                             
                             if (matchItems.length > 0) {
                                 finalTypeOrder = 3;
                                 this.buildAndShowOrder(quote, approvedSupplier, matchItems, quoteItemsMap, finalTypeOrder);
                             } else {
                                this.loading = false;
                                this.$fun.alert("No se pudieron recuperar los detalles de los requerimientos. Es posible que ya estén atendidos o anulados.", "warning");
                             }
                         });
                    } else {
                        // Found in Purchase
                        this.buildAndShowOrder(quote, approvedSupplier, matchItems, quoteItemsMap, finalTypeOrder);
                    }
                });

            })
            .catch(err => {
                this.loading = false;
                this.$fun.alert("Error al cargar la cotización.", "error");
                console.error(err);
            });
    },
    buildAndShowOrder(quote, supplier, sapItems, quoteItemsMap, typeOrder) {
        
        const details = sapItems.map(sapItem => {
             const quoteItem = quoteItemsMap[sapItem.DerID];
             
             // Create a clean copy to avoid reference issues
             let newItem = { ...sapItem };

             if (quoteItem) {
                 // Update SAP Item with Quote Values
                 // Ensure Price is a number
                 newItem.OddUnitPrice = quoteItem.QdtUnitPrice ? Number(quoteItem.QdtUnitPrice) : 0;
                 
                 // OddQuantity (Atendido) = QdtAmount (Cotizado). Fallback to Request Quantity.
                 let quotedAmount = quoteItem.QdtAmount ? Number(quoteItem.QdtAmount) : 0;
                 let quotedQuantity = quoteItem.QdtQuantity ? Number(quoteItem.QdtQuantity) : 0;
                 let requestedQuantity = sapItem.DerQuantity ? Number(sapItem.DerQuantity) : 0;

                 if (quotedAmount > 0) {
                     newItem.OddQuantity = quotedAmount;
                 } else {
                     newItem.OddQuantity = quotedQuantity > 0 ? quotedQuantity : requestedQuantity;
                 }
                 
                 // Map Discount
                 newItem.OddDiscountPercentage = quoteItem.QdtDiscountPercentage || 0;

                 // Calculate Amount with Discount
                 let grossAmount = newItem.OddUnitPrice * newItem.OddQuantity;
                 let discountAmt = grossAmount * (newItem.OddDiscountPercentage / 100);
                 newItem.OddAmount = grossAmount - discountAmt;
                 
                 // Correctly map description from Quote if available and not empty
                 if(quoteItem.DerDescription && quoteItem.DerDescription.trim() !== '') {
                     newItem.OddDescription = quoteItem.DerDescription;
                 } else {
                     newItem.OddDescription = sapItem.DerDescription;
                 }
                 
                 newItem.OddObservation = quoteItem.QdtObservation || sapItem.DerObservation || '';
             } else {
                 // Fallback if quoteItem not found
                 newItem.OddQuantity = Number(sapItem.DerQuantity);
                 newItem.OddDescription = sapItem.DerDescription;
                 newItem.OddObservation = sapItem.DerObservation || '';
                 newItem.OddUnitPrice = 0;
                 newItem.OddAmount = 0;
             }
             
             newItem.OddMeasureUnit = sapItem.UnitMeasurement;

             // Ensure Line number
             newItem.Line = sapItem.DerNumLine; 
             if (!newItem.Line) newItem.Line = sapItem.Line;

             return newItem;
        });
        
        this.order = {
            TypeOrder: typeOrder,
            OrdStatus: 1,
            SupID: supplier.SupID || supplier.SupCode,
            SupName: supplier.SupName,
            ConID: supplier.ConID, 
            TypeCurrency: quote.TypeCurrency,
            OrdDocRate: quote.QttCurrencyRate || 1, 
            OrdDiscountPercentage: supplier.QtsDiscountPercentage || 0,
            detail: details,
            QuoteNumber: quote.QttDocumentNumber,
            OrdDate: this.$fun.getDate()
        };
        
        this.dialogOrder = true;
        this.loading = false;
    },
    showDetailModal() {
      this.showDetail = false;
      this.load();
    }
  },
  computed: {
    canCreateOrder() {
        return this.selectedQuoteId && this.selectedQuoteStatus === 3;
    }
  }
};
</script>