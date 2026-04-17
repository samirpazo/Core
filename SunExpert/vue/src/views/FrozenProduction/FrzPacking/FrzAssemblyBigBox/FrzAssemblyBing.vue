<template>
    <div style="height: 100%;" class="col-md-12 col-sm-12">
        <s-crud
            title="Kilos"
            ref="scrudbings"
            excel
            edit
            add 
            :filter="filter"
            searchInput
            sortable
            :config="config"
            remove
            @rowSelected="rowSelected($event)"
            @addEvent="addEvent()"           
            @save="saveBags($event)">

        
            <template scope="props">
                <v-card>
                    <v-row style="margin: auto">
                        <v-col lg="12" cols="12" style="padding-bottom: 0px;">
                            <v-card-text>
                                <v-container grid-list-xs class="ma-0 pa-0">
                                    <v-row>                                        
                                        <v-col cols="4" lg="3" md="6" sm="12">
                                                <s-text
                                                    label="Peso Neto"
                                                    v-model="WeightNet"
                                                    ref="txtWeightNet"
                                                    decimal
                                                ></s-text>
                                            </v-col>
                                    </v-row>                                    
                                </v-container>
                            </v-card-text>
                        </v-col>
                    </v-row>
                </v-card>
            </template>
            <template v-slot:Options="{ row }">
                <!-- <v-btn 
                    x-small
                    fab
                    color="light-green darken-1"
                    @click="SendBing(row)"> -->
                    <v-icon @click="SendBing(row)" color="success">
                        fa-light fa-people-carry
                    </v-icon> 
                <!-- </v-btn> -->
            </template>
            <template v-slot:SecStatus="{row}">
                <v-icon :color="row.SecStatus == 1 ? 'success': 'default'">mdi-checkbox-blank-circle</v-icon>
            </template>
        </s-crud>   
        <v-dialog v-model="dialogSendBing"
            v-if="dialogSendBing">
            <send-bing :LineSelect="LineSelect" @closeDialog="closedialogSendBing()"></send-bing>
        </v-dialog>
    </div>
</template>

<script>
    import _sAssemblyBigBox from '@/services/FrozenProduction/FrzCtnAssemblyBigBoxService.js'
    import SSelectClient from "@/components/FrozenProduction/Maturation/SSelectClienteMaturation";
    import _sPackingLines from '@/services/FrozenProduction/FrzPackingLines.js'
    import SendBing from "./FrzPackingSendBing.vue"

    export default {
        components: {SSelectClient, SendBing},
        props:{
            SelectLine:{
                default: null,
                type:Object,
            },
            IDPli:{
                default: null,
                type:Number,
            }
        },
        data()
        {
            return {
                config:{
                    service: _sAssemblyBigBox ,
                    model:{
                        AbbID: "ID",  
                        SecStatus: "SecStatus",
                        Options: "Options",  
                    },
                    headers:[
                        {text: "Asignar", value: "Options",  align: "center", width: "10%", sortable: true},
                        {text: "ID", value: "AbbID",  align: "center", width: "10%", sortable: true},
                        {text: "Hora Periodo", value: "TypePeriodName",  align: "center", width: "20"},
                        {text: "Tipo Corte", value: "TypeCutName",  align: "center", width: "20"},
                        {text: "Cliente", value: "CumNombre",  align: "center", width: "80"},
                        {text: "Linea" , value: "LineName" , align: "center", width: "50"},
                        {text: "Peso Neto", value: "WeightNet",  align: "center", width: "100"},
                        {text: "Estado", value: "SecStatus",  align: "center", width: "30"},
                    ]
                },
                filter:{ typeArmed: 2, PliID: this.IDPli},
                PklID: 0,
                PliID: 0,
                dialogSendBing: false,
                LineSelect: {}
            }
        },
        created(){
            this.getLinesPackings();
        },
        methods:
        {
            getLinesPackings()
            {
                _sPackingLines.get({}, this.$fun.getUserID()).then(r => {
                    if(r.status == 200)
                    {
                        this.linesPackings = r.data;
                    }
                });
            },
            saveBags(item)
            {                
                if (this.WeightNet == 0 || this.WeightNet == null) {
                    this.$fun.alert("Agregar Peso", "warning");
                    return;
                }                     
                
                
                item.WeightNet = this.WeightNet;
                item.UsrCreateID = this.$fun.getUserID();
                item.UsrUpdateID = this.$fun.getUserID();   
                item.typeArmed = 2;//bings   
                item.PklID = this.PklID;   
                item.PliID = this.PliID;        
                item.save();
                   
            },
            addEvent(){
                this.WeightNet = 0;
            },
            rowSelected(item)
            {   
                this.itemsDataWeight = [];               
                if(item.length > 0 && item[0].AbbID > 0)
                {            
                                                  
                    this.AbbID = item[0].AbbID;                    
                    this.WeightNet = item[0].WeightNet;   
                    _sAssemblyBigBox.getitem(item[0], this.$fun.getUserID())
                    .then((r) => {
                        if(r.status == 200)
                        {                        
                            item[0] = r.data;                                             
                        }
                    });
                }
            },
            SendBing(row){
                this.dialogSendBing = true;
                this.LineSelect = row;
            },
            closedialogSendBing(){
                this.dialogSendBing = false;                
                this.$refs.scrudbings.refresh();
            }
        },
        mounted(){
            this.PklID = this.SelectLine.PklID;
            this.PliID = this.SelectLine.PliID;
        },
    }
</script>