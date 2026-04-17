



<template>
    <div>
        <div v-if="dialogCircuit">
            <v-dialog v-model="dialogCircuit" width="80%">
                <s-toolbar color="primary" dark label="Circuitos Asociados a la Operación" @close='dialogCircuit=false' close></s-toolbar>
                <v-card>
                    <v-container>
                        <v-row>
                            <v-col lg=7>
                                <v-data-table dense item-key="AccID" :items="circuits" height="320"
                                              :headers="[{value:'AccID',text:'ID'},{value:'AccName',text:'Circuito'}]" @dblclick:row="createCircuit"
                                              v-model=selectedCircuit @click:row="rowClickCircuit" />
                            </v-col>
                            <v-col lg=5>
                                <s-crud v-if="this.filterLevels.AccID!=null" no-toolbar
                                        :config="configLevels" :filter=filterLevels title="Niveles" />
                            </v-col>
                        </v-row>
                    </v-container>
                </v-card>
            </v-dialog>
        </div>
        <div>
            <s-toolbar close save  @save="save()"  label='Nueva Orden de Compra' @close="$emit('onClose')" />
            <v-card>
                <v-col>
                    <v-row>
                        <v-col lg="10"   cols=12>
                            <v-row>
                                <v-col class="pb-0" cols=12 lg=5> <s-supplier :readonly='!isEditable' label="Proveedor" v-model="Supplier" /> </v-col>
                                <v-col class="pb-0" lg="3" cols=12><s-contact-supplier :disabled='!isEditable' label="Contacto" :SupID="SupID" v-model="orderLocal.ConID" /></v-col>
                                <v-col class="pb-0" lg="2" cols=6><s-select-definition :disabled='!isEditable' :def="1129" label="Moneda" v-model="orderLocal.TypeCurrency" /></v-col>
                                <v-col class="pb-0" lg="2" cols=6><s-date label="Fecha" v-model=dateOrder :disabled='!isEditable'></s-date></v-col>
                            </v-row>
                            <v-row>
                                <v-col>
                                    <data-table-item v-model=itemsCom ></data-table-item>
                                </v-col>
                            </v-row>
                            <v-col style="padding-top:24px">
                                <v-row>
                                    <v-col lg="9" cols=12>
                                        <v-row>
                                            <v-col lg="4" class="s-col-form">
                                                <s-select-definition :def="1145" label="Encargado de Compras" :disabled='!isEditable' v-model="orderLocal.OfficePurchase" />
                                            </v-col>

                                        </v-row>
                                    </v-col>
                                    <v-col lg="3">
                                        <v-row>
                                            <v-col lg="6" class="s-col-form"><v-label>SUB-TOTAL</v-label></v-col>
                                            <v-col lg="6" class="s-col-form"><h4 class="text-right">{{orderLocal.OrdSubTotal?orderLocal.OrdSubTotal.toFixed(2):'0.00' }}</h4> </v-col>
                                        </v-row>

                                        <v-row>
                                            <v-col class="s-col-form"><v-label>IMPUESTO</v-label></v-col>
                                            <v-col class="s-col-form"><h4 class="text-right">{{orderLocal.OrdTaxAmount?orderLocal.OrdTaxAmount.toFixed(2):'0.00' }}</h4></v-col>
                                        </v-row>
                                        <v-row>
                                            <v-col class="s-col-form"> <v-label>TOTAL</v-label> </v-col>
                                            <v-col class="s-col-form"><h4 class="text-right">{{orderLocal.OrdTotal?orderLocal.OrdTotal.toFixed(2):'0.00' }}</h4></v-col>
                                        </v-row>
                                    </v-col>
                                </v-row>
                            </v-col>
                        </v-col>
                        <v-divider vertical></v-divider>
                        <v-col lg=2 cols=12 class="pt-2">
                            <v-card elevation="0" height="520">
                                <v-col class="">
                                    <v-row><v-col class="s-col-text"><s-select-Campaign :disabled='!isEditable' label="Campaña" v-model="orderLocal.CmpID" /></v-col> </v-row>
                                    <v-row><v-col class="s-col-text"><s-text label="N° Cotización" :disabled='!isEditable' v-model="orderLocal.QuoteNumber" /></v-col></v-row>
                                    <v-row>
                                        <v-col class="s-col-text"><s-select-definition :disabled='!isEditable' label="Clase de Operación" v-model="orderLocal.ClassOperationPurchase" :def="1147" /></v-col>
                                    </v-row>
                                    <v-row>
                                        <v-col class="s-col-text"><s-select-definition :disabled='!isEditable' label="Tipo Compra" :def="1146" v-model="orderLocal.TypePurchase" /></v-col>
                                    </v-row>
                                    <v-row>
                                        <v-col class="s-col-text"><s-textarea :disabled='!isEditable' label="Comentarios" v-model="orderLocal.OrdObservation" /> </v-col>
                                    </v-row>
                                    <v-row>
                                        <v-col lg="12" cols=12 class="s-col-text">
                                            <v-row>
                                                <v-col lg=10><v-file-input :disabled='!isEditable' label="Anexo 01" v-model="Attach1" hide-details /></v-col>
                                                <v-col><v-btn color="success" class="mt-5" :disabled=false icon x-small @click='openFile(Attach1)'> <v-icon>mdi-download</v-icon>  </v-btn></v-col>
                                            </v-row>
                                        </v-col>
                                        <v-col lg="12" cols=12 class="s-col-text">
                                            <v-row>
                                                <v-col lg=10><v-file-input :disabled='!isEditable' label="Anexo 02" v-model="Attach2" hide-details /></v-col>
                                                <v-col><v-btn color="success" class="mt-5" :disabled=false icon x-small @click='openFile(Attach2)'> <v-icon>mdi-download</v-icon>  </v-btn></v-col>
                                            </v-row>
                                        </v-col>
                                        <v-col cols=12 lg="12" class="s-col-text">
                                            <v-row>
                                                <v-col lg=10><v-file-input :disabled='!isEditable' label="Anexo 03" v-model="Attach3" hide-details /></v-col>
                                                <v-col><v-btn color="success" class="mt-5" :disabled=false icon x-small @click='openFile(Attach3)'> <v-icon>mdi-download</v-icon>  </v-btn></v-col>
                                            </v-row>
                                        </v-col>
                                        <v-col cols=12 lg="12" class="s-col-text">
                                            <v-row>
                                                <v-col lg=10><v-file-input :disabled='!isEditable' label="Anexo 04" v-model="Attach4" hide-details /></v-col>
                                                <v-col><v-btn color="success" class="mt-5" :disabled=false icon x-small @click='openFile(Attach4)'> <v-icon>mdi-download</v-icon>  </v-btn></v-col>
                                            </v-row>
                                        </v-col>
                                    </v-row>
                                </v-col>
                            </v-card>
                        </v-col>
                    </v-row>
                </v-col>
            </v-card>
        </div>
    </div>
</template>
</s-crud></v-col> </v-row>
 </div>
</template>
<script>
    import OrderAttentionPurchase from '@/views/Logistics/OrderStore/OrderPurcharseAttentionAdd.vue';  
    import DataTableItem from '@/views/Logistics/OrderPurchase/DataTableItem.vue';
    import OrderAttentionService from '@/views/Logistics/Requirement/ServiceAttentionAdd.vue';
    import _sApprovalTransaction from "../../../services/Security/ApprovalTransactionService";
    import SContactSupplier from "../../../components/Utils/Logistics/SContactSupplier.vue";
    import SSupplier from "../../../components/Utils/Logistics/SSupplier.vue";
    import _sRequirementDetail from "../../../services/Logistics/RequirementDetailService";
    import _sRequirement from "../../../services/Logistics/RequirementService";
    import _sGeneral from "@/services/HelperService.js";
    import _sOrderPurchase from "../../../services/Logistics/OrderPurchaseService";
    import SCircuitApproval from "../../../components/Utils/Security/SCircuitApproval.vue";
    import _sApprovalLevel from "@/services/Security/ApprovalLevelsService";
    import SSelectBusinessLine from '../../../components/Utils/SSelectBusinessLine.vue';
    import SSelectDefinition from '../../../components/Utils/SSelectDefinition.vue';
    import SArticle from '@/components/Utils/Logistics/SArticleSearch.vue';
    export default {
        components: {DataTableItem, SSupplier, SContactSupplier, SArticle, SCircuitApproval, SSelectBusinessLine, SSelectDefinition, OrderAttentionPurchase, OrderAttentionService },
        props: { order: {}, value: null },
        data: () => ({
            typeOrder: 3,
            itemsCom:[{ OddDescription: 'ss',}],
            item: {
                OddDescription: '',
                ArtCode: '',
            },
            selectedTax: false,
            circuits: [],
            message: '',
            processing: false,
            selectedCircuit: [],
            filterLevels: {},
            configLevels: {
                model: {
                    AccID: "int",
                    AlvID: "ID",
                    SecStatus: "boleam",
                    PstID: "int",
                    PstName: "string",
                },
                service: _sApprovalLevel,
                headers: [
                    { text: "Cargo", value: "PstName" },
                    { text: "Nivel", value: "TypeLevelText" },
                ],
            },
            optionApproved: false, dateOrder: null,
            selectedSAP: [], transactionApproved: null,
            tax: null,
            dialogCircuit: false,

            orderLocal: { TypeOrder: null }, dialogAdd: false,
            itemsConcept: [],
            itemsAccount: [],
            AcoID: null,
            ConID: null,
            ConName: null,
            SupID: "",
            Supplier: null,
            itemsSAP: [], itemsRemove: [],
            dialogLoad: false,
            Attach1: null, Attach2: null, Attach3: null, Attach4: null,
            headersSAP: [
                { text: "Descripción", value: "OddDescription", sortable: false, width: 540, },
                { text: "Cuenta Mayor", value: "AcoName", width: 220, sortable: false },
                { text: "Prc. U.", value: "OddUnitPrice", sortable: false, width: 90 },
                { text: "Impuesto", value: "TaxCode", sortable: false, width: 60 },
                { text: "(%)Imp", value: "OddTaxPercentage", sortable: false, width: 70, },
                { text: "SubTotal", value: "OddAmount", sortable: false, width: 70, align: 'right' },
                { text: "Centro Costo", value: "CceName", sortable: false, width: 300 },
                { text: "Linea de Negocio", value: "BslName", sortable: false, width: 300, },
                { text: "Tipo Costo", value: "TypeCostName", sortable: false, width: 100, },
                { text: "Proyecto", value: "PrjName", sortable: false, width: 300 },
                { text: "Comentario", value: "OddObservation", sortable: false, width: 400, },
            ],
        }),
        computed: {
            isEditable() {
                return (this.orderLocal.OrdStatus == 3 && this.$fun.getUserID() == this.orderLocal.UsrCreateID) || this.orderLocal.OrdID == null
            }
        },
        methods: {
            inputArticle(article, item) {
                console.log(article);
                item.UnitMeasurement = article.UnitOfMeasuarement;
                item.ArtCode = article.ArtCode;
                item.OddDescription = article.ArtName;
            },
            inputCenterCost(center, item) {
                if (center)
                    item.CceID = center.GenID
                else item.CceID = 0;
            },
            selectedAttention(items) {
                for (let i = 0; i < items.length; i++) {
                    items[i].OddDescription = items[i].DerDescription;
                    items[i].OddQuantity = items[i].DerQuantity;
                    items[i].Line = i + this.itemsSAP.length + 1;
                }
                this.itemsSAP.push(...items);
                this.dialogAdd = false;
            },
            rowClickCircuit: function (item, row) {
                this.selectedCircuit = [item];
                this.filterLevels = { AccID: item.AccID };
            },
            createCircuit(item) {
                this.$fun.alert('Guardar con ' + this.selectedCircuit[0].AccName, 'question').then((r) => {
                    if (r.value) {
                        this.orderLocal.UsrUpdateID = this.selectedCircuit[0].AccID;
                        this.dialogCircuit = false;
                        this.orderLocal.Detail = this.itemsSAP;
                        _sOrderPurchase.save(this.orderLocal, this.$fun.getUserID(), this.selectedCircuit[0].AccID).then((r) => {
                            this.$emit("onClose"); this.$fun.alert("Agregado Correctamente", "success"); this.$emit("close");
                        });

                    }
                });
            },
        
            rowClick: function (item, row) { this.selectedSAP = [item]; },
            saveAccount(item) {
                if (this.AcoID != null) {
                    let edit = this.itemsSAP.find((x) => x.Line == item.Line);
                    let indexEdit = this.itemsSAP.indexOf(item);
                    edit.AcoName = this.AcoID.CsaDescription;
                    edit.OddAccount = this.AcoID.CsaAccount;
                    this.itemsSAP.splice(indexEdit, 1, edit);
                }
            },
            save() {
                if (this.Supplier == null) { this.$fun.alert("Falta proveedor", "warning"); return; }
                if (this.itemsSAP.length < 1) { this.$fun.alert("Falta Items", "warning"); return; }
                for (let i = 0; i < this.itemsSAP.length; i++) {//alert(this.itemsSAP[i].OddDescription);
                    if (this.itemsSAP[i].OddDescription) { if (this.itemsSAP[i].OddDescription.trim().length < 1) { this.$fun.alert("Falta Descripción", "warning"); return; } }
                    else { this.$fun.alert("Falta Descripción", "warning"); return; }
                    if (this.itemsSAP[i].OddUnitPrice == null || this.itemsSAP[i].OddUnitPrice == 0) { this.$fun.alert("Precio inválido, " + this.itemsSAP[i].OddDescription, "warning"); return; }
                    if (this.itemsSAP[i].CceID == null) { this.$fun.alert("Falta Centro de Costo en, " + this.itemsSAP[i].OddDescription, "warning"); return; }
                    if (this.itemsSAP[i].BslID == null) { this.$fun.alert("Falta Linea de Negocio en, " + this.itemsSAP[i].OddDescription, "warning"); return; }
                    if (this.itemsSAP[i].TypeCost == null) { this.$fun.alert("Falta Tipo de Costo, " + this.itemsSAP[i].OddDescription, "warning"); return; }
                    if (this.itemsSAP[i].TaxCode == null) { this.$fun.alert("Agrege Impuesto a, " + this.itemsSAP[i].OddDescription, "warning"); return; }
                    if (this.itemsSAP[i].OddUnitPrice == null || this.itemsSAP[i].OddUnitPrice == 0) { this.$fun.alert("Precio inválido, " + this.itemsSAP[i].OddDescription, "warning"); return; }
                    if (this.typeOrder == 3) {
                        if (this.itemsSAP[i].OddAccount == null) {
                            this.$fun.alert("Agrege Concepto a, " + this.itemsSAP[i].OddDescription, "warning"); return;
                        }
                        this.itemsSAP[i].OddQuantity = 1;
                    }
                    this.itemsSAP[i].TypeCurrency = this.orderLocal.TypeCurrency;
                    this.itemsSAP[i].SisCode = this.itemsSAP[i].SisID;
                    this.itemsSAP[i].SitCode = this.itemsSAP[i].SitID;

                }
                this.orderLocal.Detail = this.itemsSAP;
                this.orderLocal.SupCode = this.Supplier.SupID;
                this.orderLocal.OrdAttach1 = this.Attach1 != null ? this.Attach1.name : "";
                this.orderLocal.OrdAttach2 = this.Attach2 != null ? this.Attach2.name : "";
                this.orderLocal.OrdAttach3 = this.Attach3 != null ? this.Attach3.name : "";
                this.orderLocal.OrdAttach4 = this.Attach4 != null ? this.Attach4.name : "";
                this.orderLocal.CardName = this.Supplier.SupName;
                this.orderLocal.OrdDate = this.dateOrder;
                if (this.Attach1 == null) {
                    this.$fun.alert("Falta adjuntar archivo", "warning");
                    return;
                }
                this.$fun.alert('Seguro de guardar?', 'question').then((r) => {
                    if (r.value) {
                        this.orderLocal.Detail.push(...this.itemsRemove);
                        _sOrderPurchase.save(this.orderLocal, this.$fun.getUserID(), 0).then((r) => {
                            if (r.data.length > 1) {
                                this.circuits = r.data;
                                this.dialogCircuit = true;
                            } else {
                                this.$fun.alert("Guardado Correctamente", "success");
                                this.$emit("onClose");
                            }
                        });
                    }
                })

            },
        },
        created() {
            this.orderLocal.ManagerPurchase = this.$fun.getUserSAPInfo().UssWorkerID;
            _sRequirement.ConceptService(this.$fun.getUserID()).then((r) => {
                this.itemsConcept = r.data;
                if (this.itemsConcept.length > 0) this.ConName = this.itemsConcept[0].ConName;
            });
        },
        watch: {
            ConName() {
                _sRequirement
                    .AccountConceptService(this.ConName, this.$fun.getUserID()).then((ar) => {
                        this.itemsAccount = ar.data;
                        if (this.itemsAccount.length > 0) this.AcoID = this.itemsAccount[0];
                    });
            },
            Supplier() {
                if (this.Supplier != null) if (this.Supplier.SupID != null) this.SupID = this.Supplier.SupID;
            },
        },
    };
</script>
