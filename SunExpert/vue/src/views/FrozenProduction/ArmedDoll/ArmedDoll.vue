<template>
    <div class="modern-container">
        <!-- Header Card -->
        <div class="header-section">
            <div class="header-content">
                <div class="title-section">
                    <h1 class="main-title">
                        <v-icon class="title-icon">mdi-account-group</v-icon>
                        Armar Muñeco
                    </h1>
                    <p class="subtitle">Gestión de transferencia de materia</p>
                </div>
                <div class="switch-section">
                    <div class="switch-container">
                        <span class="switch-label">Recordar filtros</span>
                        <s-switch 
                            v-model="recordateFilters" 
                            :true-value="1" 
                            :false-value="0"
                            color="primary"
                        />
                    </div>
                </div>
            </div>
        </div>

        <!-- Main Content -->
        <v-row class="main-content">
            <!-- Left Panel - Materia Prima -->
            <v-col cols="12" lg="7" class="pr-lg-3">
                <v-card class="material-card" elevation="3">
                    <!-- Stats Header -->
                    <v-card-title class="stats-header primary white--text">
                        <div class="d-flex align-center w-100">
                            <v-icon class="mr-3" large>mdi-factory</v-icon>
                            <div class="flex-grow-1">
                                <h3 class="headline font-weight-bold">Materia Prima en Proceso</h3>
                                <div class="stats-info mt-2">
                                    <v-chip class="mr-3" color="white" text-color="primary" label>
                                        <v-icon small class="mr-1">mdi-weight-kilogram</v-icon>
                                        Enviados: {{ SuLlpWeightOriginalNet | numberDefaultKg }}
                                    </v-chip>
                                    <v-chip color="white" text-color="primary" label>
                                        <v-icon small class="mr-1">mdi-package-variant</v-icon>
                                        Por C.: {{ SuCantPorC | numberDefaultKg }}
                                    </v-chip>
                                </div>
                            </div>
                        </div>
                    </v-card-title>

                    <v-card-text class="pa-4">
                        <!-- Filters Row -->
                        <v-row class="pb-4">
                            <v-col cols="12" md="6">
                                <s-select-definition
                                    :def="1173"
                                    v-model="filterProcess.TypeCultive"
                                    label="Tipo de Cultivo"
                                    @input="changeCultive($event)"
                                />
                            </v-col>
                            <v-col cols="12" md="6">
                                <s-select
                                    label="Medio de Ingreso"
                                    full
                                    item-value="SplID"
                                    item-text="SplName"
                                    :items="samplingLocation"
                                    v-model="splID"
                                    @input="splIDFilter($event)"
                                />
                            </v-col>
                        </v-row>

                        <!-- Data Table -->
                        <v-card class="table-card" elevation="2">
                            <v-data-table
                                :headers="headerPalletGoing"
                                :items="palletsGoing"
                                dense
                                class="modern-table"
                                :items-per-page="10"
                                height="320px"
                            > 
                                <!-- eslint-disable-next-line vue/valid-v-slot -->
                                <template v-slot:item.DldQuantity="{ item }"> 
                                    <v-card class="quantity-input pa-2" outlined>
                                        <s-text 
                                            v-model.number="item.DldQuantity"
                                            number
                                            value="4"
                                            :min="0"
                                            :maxlength="1"
                                            :max="4"
                                            dense
                                            hide-details
                                        />
                                    </v-card>
                                </template>
                                <!-- eslint-disable-next-line vue/valid-v-slot -->
                                <template v-slot:item.Armed="{ item }">
                                    <v-btn
                                        color="success"
                                        :disabled="false"
                                        fab
                                        small
                                        @click="armed(item)"
                                        class="armed-btn"
                                    >
                                        <v-icon>mdi-send</v-icon>
                                    </v-btn>
                                </template>
                            </v-data-table>
                        </v-card>
                    </v-card-text>
                </v-card>
            </v-col>

            <!-- Right Panel - Muñecos Transferidos -->
            <v-col cols="12" lg="5" class="pl-lg-3">
                <v-card class="transfer-card" elevation="3">
                    <!-- Transfer Header -->
                    <v-card-title class="transfer-header warning white--text" style="position: relative;">
                        <div class="d-flex align-center w-100">
                            <v-icon class="mr-3" large>mdi-dolly</v-icon>
                            <div class="flex-grow-1">
                                <h3 class="headline font-weight-bold">Muñecos Transferidos</h3>
                                <v-chip class="mt-2" color="white" text-color="warning" label>
                                    <v-icon small class="mr-1">mdi-weight-kilogram</v-icon>
                                    {{ SuToAverageWeightJabaN | numberDefaultKg }}
                                </v-chip>
                            </div>
                        </div>
                        <img v-if="backgroundMuneco" src="/static/SUPERMAN.png" alt="" style="z-index: 1; ;width: 100px; height: 90px; object-fit: cover; position: absolute; bottom: 0; right: 0; object-position: top; opacity: 0.15;">
                    </v-card-title>

                    <v-card-text class="pa-4">
                        <!-- Transfer Table -->
                        <v-card class="table-card mb-4" elevation="1">
                            <v-data-table
                                :headers="headerDollArmed"
                                :items="detailsArmed"
                                v-model="armdedSelected"
                                dense
                                item-key="LpsID"
                                show-select
                                class="modern-table"
                                :items-per-page="5"
                            >
                                <!-- eslint-disable-next-line vue/valid-v-slot -->
                                <template v-slot:item.remove="{ item }">
                                    <v-btn
                                        @click="clickDelete(item)"
                                        small
                                        fab
                                        color="error"
                                        class="remove-btn"
                                    >
                                        <v-icon small>mdi-close</v-icon>
                                    </v-btn>
                                </template>
                            </v-data-table>
                        </v-card>

                        <!-- Control Panel -->
                        <v-card class="control-panel" elevation="2">
                            <v-card-title class="control-header info white--text">
                                <v-icon class="mr-2">mdi-cog</v-icon>
                                Panel de Control
                            </v-card-title>
                            <v-card-text class="pa-4">
                                <!-- Codigo Base -->
                                <v-card class="mb-4" outlined>
                                    <v-card-text class="pa-3">
                                        <s-text
                                            label="Código - Jaba Base"
                                            disabled
                                            v-model="DlpCodBase"
                                            ref="txtDlpCodBase"
                                            number
                                            :min="0"
                                            outlined
                                        />
                                    </v-card-text>
                                </v-card>

                                <!-- Tipo de Envío -->
                                <v-card class="mb-4" outlined>
                                    <v-card-text class="pa-3">
                                        <s-select-definition
                                            :def="1425"
                                            label="Tipo de Envío"
                                            radio
                                            row
                                            v-model.number="typeSend"
                                        />
                                    </v-card-text>
                                </v-card>

                                <!-- Send Button -->
                                <v-btn 
                                    @click="openModal()"
                                    color="primary"
                                    block
                                    large
                                    class="send-btn"
                                    elevation="2"
                                >
                                    <v-icon class="mr-2">mdi-send</v-icon>
                                    Enviar Muñeco
                                </v-btn>
                            </v-card-text>
                        </v-card>
                    </v-card-text>
                </v-card>
            </v-col>
        </v-row>

        <!-- Location Component -->
        <v-row class="mt-6">
            <v-col cols="12">
                <v-card class="location-card" elevation="2">
                    <v-card-title class="location-header success white--text">
                        <v-icon class="mr-2" large>mdi-map-marker</v-icon>
                        Ubicación de Muñecos
                    </v-card-title>
                    <v-card-text class="pa-4">
                        <LocationDoll :key="componentKey" :filter="filterProcess" />
                    </v-card-text>
                </v-card>
            </v-col>
        </v-row>

        <!-- Modal Dialog -->
        <v-dialog
            v-model="dialogSend"
            v-if="dialogSend"
            persistent
            transition="dialog-bottom-transition"
            fullscreen
        >
            <v-card class="dialog-card">
                <v-app-bar dark color="primary" elevation="0">
                    <v-toolbar-title class="headline font-weight-bold">
                        <v-icon class="mr-2">mdi-send</v-icon>
                        Procesar Envío
                    </v-toolbar-title>
                    <v-spacer></v-spacer>
                    <v-btn icon @click="ClosedialogSend()">
                        <v-icon>mdi-close</v-icon>
                    </v-btn>
                </v-app-bar>
                
                <v-container class="pa-6">
                    <v-row v-if="typeSend == 1">
                        <v-col>
                            <v-card elevation="2">
                                <v-card-title class="primary white--text">
                                    <v-icon class="mr-2">mdi-map-marker</v-icon>
                                    Seleccionar Ubicación
                                </v-card-title>
                                <v-card-text class="pa-4">
                                    <location-doll 
                                        @emitLocation="emitLocation($event)"
                                        armed
                                        notFilter
                                        :key="componentKey" :filter="filterProcess"
                                    />
                                </v-card-text>
                            </v-card>
                        </v-col>
                    </v-row>
                    <v-row v-if="typeSend == 2">
                        <v-col>
                            <v-card elevation="2">
                                <v-card-title class="primary white--text">
                                    <v-icon class="mr-2">mdi-table</v-icon>
                                    Seleccionar Mesa de Trabajo
                                </v-card-title>
                                <v-card-text class="pa-4">
                                    <tables-line 
                                        :filter="filterProcess"
                                        :detailsArmed="armdedSelected[0]"
                                        @emitTable="emitTable($event)"
                                    />
                                </v-card-text>
                            </v-card>
                        </v-col>
                    </v-row>
                </v-container>
            </v-card>
        </v-dialog>
    </div>
</template>

<script>
    import _armedDoolService from '@/services/FrozenProduction/ArmedDollService'
    import _sParameter from "@/services/General/ParameterService.js";
    import _sSamplingLocationService from '@/services/FrozenProduction/SamplingLocationService.js';

    import LocationDoll from './LocationDoll.vue'
    import TablesLine from '@/components/FrozenProduction/Aconditionado/TablesLine.vue'

    export default {
        components: {
            LocationDoll,
            TablesLine,
        },
        data() {
            return  {
                palletsGoing : [],
                backgroundMuneco: false,
                headerPalletGoing: [
                    { text: "#", value: "LlpID" },
                    { text: "N° Pallet", value: "LlpCorrelative" },
                    { text: "Destino", value: "TypeDestination" },
                    //{ text: "Seleccion", value: "TypeSelectionFrozenName" },
                    { text: "Peso Promedio Kg", value: "AverageKgJaba" },
                    { text: "Calibre", value: "TypeFrozenCategoryName" },
                    { text: "Lote M.", value: "PrfYuliano" },
                    // { text: "Jabas recep.", value: "LpsQuantityJaba" },  
                    { text: "Stock", value: "StockJaba" }, 
                    { text: "N° Jabas", value: "DldQuantity" },
                    { text: "Armar", value: "Armed" },
                ],
                selectedItem: [],
                headerDollArmed: [
                    { text: "#", value: "LlpID" },
                    { text: "N° Pallet", value: "LlpCorrelative" },
                    { text: "Lote de materia prima", value: "PrfYuliano" },
                    { text: "Cantidad de Jabas", value: "DldQuantity" },
                    { text: "Eliminar", value: "remove" },
                ],
                armdedSelected: [],
                detailsArmed: [],
                headerDoll: [
                    { text: "#", value: "DlpID" },
                    { text: "N° Lote", value: "RcfID" },
                    { text: "Correlativo", value: "DlpCorrelative" },
                    { text: "Lote de materia prima", value: "DlpJuliano" },
                    { text: "Cantidad de Jabas", value: "DlpQuantity" },
                    { text: "Variedad", value: "VrtName" },
                    { text: "Lugar", value: "TypeSendName" },
                    { text: "Ubicacion", value: "DlpPosition" },
                    { text: "Tipo Cultivo", value: "TypeCropName" },
                ],
                dollsArmed: [],
                selectedDoll: [],
                maxJabas: 0,
                filter: {},
                filterProcess: {
                    TypeCultive: 0,
                },
                samplingLocation: [],
                splID:0,
                dialogSend: false,
                typeSend: 0, 
                ClpID: 0,//linea en proceso
                componentKey: 0,
                DlpCodBase: 0,
              //  SumWeightNetProccess: 0,
               // QuantityJaba: 0,
                WeightJaba: 0,
               // JabasSend: 0,
               // WeightSendLine: 0,
                SuLlpWeightOriginalNet:0,
                SuToAverageWeightJabaN:0,
                SuCantPorC:0,
                recordateFilters:0,
            }
        },
// selectedItemd: {},
        watch: {
            "filterProcess.TypeCultive"(){
                this.samplingLocation = [];
                this.SuLlpWeightOriginalNet=0;
                this.SuToAverageWeightJabaN=0;
                this.SuCantPorC=0;
               // this.SumWeightNetProccess = 0;
               // this.QuantityJaba = 0;
                this.WeightJaba = 0;
                //this.JabasSend = 0;
               // this.WeightSendLine = 0;
                _sSamplingLocationService
                .list( this.filterProcess , this.$fun.getUserID())
                .then(resp => {
                    if(resp.status == 200)
                    {
                        this.samplingLocation = resp.data;
                    }
                })
            },
            recordateFilters(val) {
                localStorage.setItem("recordateFiltersDoll", val);
                  let filters = {
                        TypeCultive : this.filterProcess.TypeCultive,
                        splID : this.splID
                    }
                if (val == 1) { 
                     console.log("Data a localStore22222",filters);                 
                    localStorage.setItem("filterDoll", JSON.stringify(filters));
                } else {
                    localStorage.removeItem("filterDoll");
                }
                // localStorage.setItem("processInitialData", JSON.stringify(filters));
            },
            filterProcess: {
                handler(val) {
                    if (!val || !val.TypeCultive ) return;

                    const data = {
                        TypeCultive: val.TypeCultive,
                        splID: this.splID
                    };
                    if(this.recordateFilters == 1){
                        console.log("Data a localStore111",data);
                        localStorage.setItem("filterDoll", JSON.stringify(data));
                    }
                    // localStorage.setItem("processInitialData", JSON.stringify(data));
                },
                deep: true
            },
            splID(val){
                const data = {
                    TypeCultive: this.filterProcess.TypeCultive,
                    splID: this.splID
                };
                if(this.recordateFilters == 1){
                    console.log("Data a localStore3333",data);
                    localStorage.setItem("filterDoll", JSON.stringify(data));
                }
            },
        },
        methods: {
            getDataFilters() {
                const recordateFilters = localStorage.getItem('recordateFiltersDoll');
                this.recordateFilters = recordateFilters == '1' ? 1 : 0;
                if (this.recordateFilters == 1) {                   
                    const filterDoll =  JSON.parse(localStorage.filterDoll);
                    console.log("Data processInitial",filterDoll.splID);
                    this.filterProcess = filterDoll ? filterDoll : { TypeCultive: null };
                    this.splID = filterDoll?.splID ? filterDoll.splID : 0;                    
                }
            }, 
            ClosedialogSend(){
                this.dialogSend = false;
                this.forceRender();
            },
            changeCultive(cultive){
                this.palletsGoing = [];
            },
            forceRender() {                
                this.componentKey += 1;
            },
            clickDelete( item ){
                
                
                this.detailsArmed =
                    this.detailsArmed.filter(
                    (x) => x.LpsID != item.LpsID
                    );
            },
            emitLocation(obj){
                
                
                let column = obj.item.DedDescription
                let rows = obj.item2.DedDescription

                this.save( 1, rows, column, null );
                
            },
            emitTable( table ){
               
                this.ClpID = table.ClpID;
                this.save( 2, null, null, table );
            },
            openModal(){
                
                if(this.detailsArmed.length == 0){
                    this.$fun.alert("Agregar jabas para crear muñeco", "warning")
                    return;
                }
                if(this.armdedSelected.length == 0){
                    this.$fun.alert("Debe seleccionar al menos una fila en Muñeco Trasnferidos para crear muñeco","warning");
                    return;
                }
                // if(!this.DlpCodBase){
                //     this.$fun.alert("Agregar codigo Jaba", "warning")
                //     return;
                // }
                if(!this.typeSend){
                    this.$fun.alert("Seleccione tipo destino", "warning")
                    return;
                }                

                this.dialogSend = true;
            },
            splIDFilter(splID){
                 
                 this.palletsGoing = [];

                 this.splID = splID;

                this.loadPalletGoing( this.splID );
            },
            loadPalletGoing(splID){
                _armedDoolService.palletGoing({ splID }, this.$fun.getUserID())
                    .then((r) => {

                        if (r.status == 200) {
                            this.SuLlpWeightOriginalNet=0;
                            this.SuToAverageWeightJabaN=0;
                            this.SuCantPorC=0;
                            console.log("palletsGoing", r.data);
                            this.palletsGoing = r.data;
                            this.WeightJaba = 0;
                            this.palletsGoing.forEach( (r) => 
                            {
                                this.SuLlpWeightOriginalNet += r.LlpWeightOriginalNet;
                                this.SuToAverageWeightJabaN += r.ToAverageWeightJabaN;
                                this.SuCantPorC += r.CantPorC;
                            });
                            /*this.SumWeightNetProccess = 0;
                            this.QuantityJaba = 0;
                            this.WeightJaba = 0;
                            this.JabasSend = 0;
                            this.WeightSendLine = 0;
                            this.palletsGoing = r.data;
                            console.log("palletgoing",this.palletsGoing);
                            this.palletsGoing.forEach( (r) => 
                            {
                                this.SumWeightNetProccess += r.LpsWeightPalletNet;
                                this.QuantityJaba += r.LpsQuantityJaba;
                                this.JabasSend += r.BusyDolls;
                            });
                            if(this.SumWeightNetProccess > 0)
                            {
                                this.WeightJaba = this.SumWeightNetProccess / this.QuantityJaba;
                                this.WeightSendLine = this.WeightJaba * this.JabasSend;
                            }*/
                            this.getDlpCodBase();
                        }
                    });
            },
            getDlpCodBase()
            {
                _armedDoolService.getDlpCodBase({ TypeCultive: this.filterProcess.TypeCultive }, this.$fun.getUserID())
                    .then((r) => {                        
                        this.DlpCodBase = r.data.DlpCodBase;
                    });
            },
            remove(item){

            },
            armed(item){
                
                let sum = item.DldQuantity ?? 0;

                if ( item.DldQuantity == 0 || item.DldQuantity === null || item.DldQuantity === undefined) {
                    this.$fun.alert("La cantidad de jabas debe ser mayor a 0", "warning")
                    return;
                }

                if ( item.DldQuantity > item.StockJaba) {
                    this.$fun.alert("La cantidad de jabas para armar debe ser menor o igual a las recepcionadas", "warning")
                    return;
                }
                
                if (this.detailsArmed.filter( d => d.LpsID == item.LpsID ).length > 0) {
                    this.$fun.alert("No se puede agregar de el mismo pallet", "warning")
                    return;
                }

                this.detailsArmed.forEach((d) => { sum += d.DldQuantity; });
                if (sum > this.maxJabas) {
                    this.$fun.alert("La cantidad de jabas debe ser menor o igual a " + this.maxJabas, "warning")
                    return;
                }

                console.log("this.detailsArmed",item);

                this.detailsArmed.push({...item})
                this.armdedSelected = this.detailsArmed;
            },
            save(typeSend, row, col, table){

                this.detailsArmed.sort(function(a, b) {
                    return a.DldQuantity - b.DldQuantity;
                })
 
                let repreDoll = this.armdedSelected[this.armdedSelected.length - 1]
                if (!repreDoll) {
                    return;
                }
                let sum = 0;
                this.armdedSelected.forEach((d) => { sum += d.DldQuantity; });
                if(typeSend==2 && table?.difProcess==1 && (table?.DescripcionIQF===null || table?.DescripcionIQF==="")){
                    this.$fun.alert("Campo observacón es obligatorio", "warning")
                    return;
                }
                console.log("descripcionIqf111111",table?.DescripcionIQF);
                let doll = {
                    DlpQuantity: sum,
                    DlpJuliano: repreDoll.PrfYuliano,
                    FrzDollProccessDetails: this.armdedSelected,
                    TypeSend: typeSend,
                    VrtID: repreDoll.VrtID,
                    TypeCultive: repreDoll.TypeCultive,
                    TypeCrop: repreDoll.TypeCrop,
                    DlpRow: row,
                    DlpCol: col,
                    CttID: table?.CttID,
                    DescripcionIQF: table?.DescripcionIQF,
                    TypeSelectionFrozen: repreDoll.TypeSelectionFrozen,
                    TypeFrozenCategory: repreDoll.TypeFrozenCategory,
                    UsrCreateID: this.$fun.getUserID(),
                    ClpID: this.ClpID,
                    DlpCodBase : this.DlpCodBase,
                    AverageWeightJabaN : sum * this.WeightJaba,
                }
                console.log(doll);
                this.$fun.alert("¿Esta seguro de guardar?", "question").then((r) => {

                    if (r.value) {
                     
                        _armedDoolService.save( doll, this.$fun.getUserID())
                        .then((r) => {

                            if (r.status == 200) {
                                this.$fun.alert("Guardado correctamente", "success")
                                // this.palletsGoing = r.data;
                                
                                // this.detailsArmed = this.detailsArmed.filter(x=> x.LpsID != this.armdedSelected[0].LpsID);                              
                                const remainingItems = this.detailsArmed.filter(
                                    item => !this.armdedSelected.some(selected => selected.LpsID === item.LpsID)
                                );                                

                                this.detailsArmed = remainingItems;
                                this.armdedSelected = remainingItems;
                                this.loadList();
                                this.dialogSend = false;
                                this.loadPalletGoing( this.splID );
                                this.forceRender();
                                this.DlpCodBase= '';
                                this.getDlpCodBase();
                            }
                        })    
                    } 
                })

               


            },
            loadList(){
                _armedDoolService.list(this.filter, this.$fun.getUserID())
                .then((r) => {
                    if (r.status == 200) {
                        this.dollsArmed = r.data;
                        
                    }
                });
            },
            
           
        },
        created(){
            _sParameter.search({ PrmName: "maxjabasmunecosacondicionado"}, this.$fun.getUserID()).then((r) => {
               
              this.maxJabas  = r.data.PrmValue ?? 0;
            });
            this.getDataFilters();
            _sParameter.search({ PrmName: "backgroundMuneco"}, this.$fun.getUserID()).then((r) => {
               
              this.backgroundMuneco  = r.data.PrmValue ?? 0;
            });
           
        },
        mounted(){ 
        }
    }

</script>

<style scoped>
.header-section {
    margin-bottom: 20px;
}

.header-content {
    background: rgba(255, 255, 255, 0.95);
    backdrop-filter: blur(10px);
    border-radius: 20px;
    padding: 10px 30px;
    box-shadow: 0 8px 32px rgba(0, 0, 0, 0.1);
    display: flex;
    justify-content: space-between;
    align-items: center;
}

.title-section {
    display: flex;
    flex-direction: column;
    gap: 8px;
}

.main-title {
    font-size: 2.2rem;
    font-weight: 700;
    color: #2c3e50;
    margin: 0;
    display: flex;
    align-items: center;
    gap: 15px;
}

.title-icon {
    font-size: 2.5rem !important;
    color: #667eea;
}

.subtitle {
    color: #7f8c8d;
    font-size: 1.1rem;
    margin: 0;
}

.switch-section {
    display: flex;
    align-items: center;
}

.switch-container {
    display: flex;
    align-items: center;
    gap: 12px;
    padding: 5px 10px;
    background: rgba(102, 126, 234, 0.1);
    border-radius: 15px;
    border: 2px solid rgba(102, 126, 234, 0.2);
}

.switch-label {
    font-weight: 500;
    color: #2c3e50;
}

.stats-header {
    background: linear-gradient(135deg, #1976d2 0%, #42a5f5 100%);
    border-radius: 0;
}

.transfer-header {
    background: linear-gradient(135deg, #ff9800 0%, #ffb74d 100%);
}

.location-header {
    background: linear-gradient(135deg, #4caf50 0%, #81c784 100%);
}

.stats-info .v-chip {
    margin-bottom: 5px;
    font-weight: 500;
}

.table-card {
    border-radius: 10px;
    overflow: hidden;
}

.modern-table {
    background: rgba(255, 255, 255, 0.9);
}

.modern-table .v-data-table-header {
    background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
}

.modern-table tbody tr:hover {
    background: rgba(25, 118, 210, 0.05) !important;
}

.quantity-input {
    border-radius: 8px;
    background: rgba(255, 255, 255, 0.9);
}

.control-panel {
    border-radius: 10px;
    overflow: hidden;
}

.control-header {
    background: linear-gradient(135deg, #17a2b8 0%, #20c997 100%);
}

.send-btn {
    background: linear-gradient(135deg, #1976d2 0%, #42a5f5 100%) !important;
    border-radius: 25px;
    font-weight: bold;
    text-transform: none;
    transition: all 0.3s ease;
}
</style>