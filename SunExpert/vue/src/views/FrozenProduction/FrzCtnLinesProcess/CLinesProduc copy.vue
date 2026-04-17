<template>
    <div>
        <v-chip
            style="margin: 0px"
            small
            :color="TypeAction == 1 ? 'red' : 'info'"
        >       
            <v-icon v-if="LstEndProcees.ClpID" left x-small bordered style="cursor:pointer;" @click="finallyLineProcess()">
                fas fa-hand-paper
            </v-icon>

            <v-icon v-else left x-small bordered style="cursor:pointer;" @click="startLineProcess()">
                mdi-arrow-right-drop-circle-outline
            </v-icon>
            <!-- <v-icon v-if="!LstEndProcees.ClpID" left x-small bordered style="cursor:pointer;" @click="finallyLineProcess()">
                fas fa-hand-paper
            </v-icon> -->
            {{line.LncDescription}}

            <v-icon v-if="!LstEndProcees.ClpID" small style="cursor:pointer; margin:0px 0px 0px 5px" @click="openDialog(line)"> fas fa-cog </v-icon>
        </v-chip>       
        <div v-if="line.ClpState == 1" class="containerLine">
            <div class="lineSide" v-if="!LstEndProcees.ClpID">
                <div v-for="table in itemsTablesOne" > 
                    <c-tables-lines
                    @refreshlines="refreshlines()"
                    :table="table" 
                    :lineprocess="line">
                    </c-tables-lines>
                </div>
            </div>

            <div v-if="!LstEndProcees.ClpID" class="grafLine">
                <v-btn
                    v-if="!LstEndProcees.ClpID"
                    class="mt-10"
                    fab 
                    x-small
                    @click="openDialogStop(line)" 
                    :color="TypeAction == 1 ? 'success' : 'warning'"
                >
                    <v-icon v-if="TypeAction == 2 || TypeAction == 0">far fa-pause-circle</v-icon>
                    <v-icon v-if="TypeAction == 1">far fa-play-circle</v-icon>
                </v-btn>
                <br><br><br><br><br><br><br><br><br><br><br><br><br><br><br><br>
                
            </div>
            <div 
                class="textLineVertical grafLineEndProcess"
                v-else="LstEndProcees.ClpID">
                Proceso Finalizado
            </div>

            <div class="lineSide" v-if="!LstEndProcees.ClpID">
                <div v-for="table in itemsTablesTwo"> 
                    <c-tables-lines 
                    @refreshlines="refreshlines()"
                    :table="table"
                    :lineprocess="line">
                    </c-tables-lines>
                </div>
                
            </div>
        </div>


        <!-- v-else -->

        <div v-if="line.ClpState == 2 " class="containerLineLocked">
            <div class="lineSide">
                <div v-for="table in itemsTablesOne" > 
                    <c-tables-lines 
                    @refreshlines="refreshlines()"
                    :table="table"
                    :lineprocess="line" >
                    </c-tables-lines>
                </div>
            </div>

            <div class="grafLine">
                <br><br><br><br><br><br><br><br><br><br><br><br><br><br><br><br><br><br><br>
            </div>

            <div class="lineSide">
                <div v-for="table in itemsTablesTwo"> 
                    <c-tables-lines 
                    @refreshlines="refreshlines()"
                    :table="table"
                    :lineprocess="line">
                    </c-tables-lines>
                </div>
                
            </div>
        </div>
        <v-chip
            style="margin: 0px"
            small
            :color="line.CecColor"
        >
            {{line.CecDescription}}
        </v-chip>

        <!-- MODAL DE MESAS  -->
        <v-dialog
            v-model="modelDialog"
            persistent
            max-width="1000"
            height="400px"
            v-if="modelDialog">

            <v-card>
                <s-toolbar     
                    label="DETALLES"
                    dark
                    close
                    @close="closeDialog()"
                   
                    @save="save()"
                    color="primary">                
                </s-toolbar>
                <v-card outlined class="pa-md-4 mx-lg-auto">
                    <v-row>
                        <v-col cols="4" lg="4" md="6" sm="12" hidden class="s-col-form">
                            <s-select hidden
                                label="Linea"
                                v-model="line.PdcID"
                                @input="inputProdLines($event)"
                            ></s-select>
                        </v-col>
                        <v-col lg="12" cols="12" style="padding-bottom: 10px;">
                            <v-tabs v-model="ItemSelect">
                                <v-tab href="#ConfLine">Configuracion de Linea</v-tab>
                                <v-tab href="#ResponsablesLineas">Responsables de Lineas</v-tab>
                            </v-tabs>
                            <v-tabs-items v-model="ItemSelect">
                                <v-tab-item :value="'ConfLine'">
                                    <v-container>
                                        <v-row>
                                            <v-col cols="4" lg="4" md="6" sm="12" hidden class="s-col-form">
                                                <s-text
                                                    label="Linea"
                                                    v-model="line.ClpID"
                                                ></s-text>
                                            </v-col>
                                            <v-col cols="4" lg="4" md="6" sm="12" class="s-col-form">	
                                                <s-select
                                                    :items="ExitCategorys"
                                                    item-value="CecID"
                                                    item-text="CecDescription"
                                                    label="Salida de Tipo de Congelamiento"
                                                    v-model="line.CecID"
                                                    :categoryID="line.PdcID"
                                                />							
                                            </v-col>
                                            <v-col cols="4" lg="4" md="6" sm="12" class="s-col-form">	
                                                <s-select-definition
                                                    label="Tipo corte"
                                                    :def="1429"
                                                    v-model="line.TypeCut"
                                                ></s-select-definition>
                                            </v-col>
                                            <v-col cols="4" lg="4" md="6" sm="12" class="s-col-form">
                                                <s-select-definition
                                                    label="Estado"
                                                    v-model="line.ClpState"
                                                    :def="1154"
                                                ></s-select-definition>
                                            </v-col>
                                        </v-row>
                                        <v-row>
                                            <v-col cols="4" lg="4" md="6" sm="12" class="s-col-form">
                                                <s-select-definition
                                                    label="Cultivo"
                                                    :def="1173"
                                                    v-model="line.TypeCultive"
                                                ></s-select-definition>
                                            </v-col>
                                            <v-col cols="4" lg="4" md="6" sm="12" class="s-col-form">
                                                <s-select-definition
                                                    label="Tipo Cultivo"
                                                    :def="1172"
                                                    v-model="line.TypeCrop"
                                                ></s-select-definition>
                                            </v-col>
                                        </v-row>

                                        <v-row>
                                            <v-col cols="4" lg="4" md="6" sm="12" class="s-col-form">
                                                <s-select-client
                                                    clearable
                                                    label="Cliente"
                                                    v-model="line.CumID"
                                                    full>
                                                </s-select-client>
                                            </v-col>
                                            <v-col cols="auto">
                                                <v-btn density="compact" 
                                                    fab 
                                                    style="margin: 10px"
                                                    rounded
                                                    elevation="2" 
                                                    x-small 
                                                    @click="SaveStationWork()">
                                                    <v-icon color="primary">
                                                        fa-solid fa-plus
                                                    </v-icon>
                                                </v-btn>
                                            </v-col>
                                        </v-row>
                                        <v-row>
                                            <v-col>
                                                <s-text
                                                    label="Cliente"
                                                    v-model="line.CustomerCardName"
                                                    readonly
                                                ></s-text>
                                            </v-col>
                                        </v-row>
                                    </v-container>
                                </v-tab-item>
                                <v-tab-item :value="'ResponsablesLineas'">
                                    <div v-if="$fun.isAdmin()">
                                        <br>
                                        <v-row class="pt-3 pr-3 pl-3">
                                            <h4>Asignar responsable de la Linea </h4>
                                            <v-spacer></v-spacer>
                                            <v-btn rounded fab x-small @click="addItemGP()"
                                                ><i class="fas fa-plus"></i
                                            ></v-btn>   
                                        </v-row>   
                                        <v-divider></v-divider>
                                        <v-col cols="4" lg="4" md="6" sm="12" hidden class="s-col-form">
                                            <s-text
                                                label="Responsable"
                                                v-model="line.NtpID"
                                            ></s-text>
                                        </v-col>
                                        <!-- <v-col cols="4" lg="4" md="6" sm="12" class="s-col-form">
                                            <s-text
                                                readonly
                                                label="Responsable"
                                                v-model.trim="line.NtpDatePersons"
                                            ></s-text>
                                        </v-col> -->
                                        <v-row >
                                            
                                            <v-col cols="3" lg="3" md="3" sm="12">		
                                                <s-toolbar-person
                                                    v-model="line.PrsDocumentNumber"
                                                    @returnPerson="hadReturnPerson($event)"
                                                    ref="focusPrsDocument"
                                                    noCamera
                                                    noEdit
                                                />					
                                            </v-col>
                                            <v-col cols="4" lg="4" md="6" sm="12">
                                                <s-text
                                                    label="Nombres"
                                                    v-model.trim="newPerson.PgdName"
                                                    ref="focusPgdName"
                                                ></s-text>
                                            </v-col>
                                            <v-col cols="4" lg="4" md="6" sm="12">
                                                <s-text
                                                    label="Apellidos"
                                                    v-model.trim="newPerson.PgdLastName"
                                                ></s-text>
                                            </v-col>
                                            <v-col cols="4" lg="4" md="6" sm="12" hidden>
                                                <s-text
                                                    label="DNI"
                                                    v-model.trim="newPerson.PrsDocumentNumber"
                                                ></s-text>
                                            </v-col>
                                        </v-row>
                                        <v-row>
                                            <v-col class="pl-0 pt-0">
                                                <v-data-table
                                                    dense
                                                    :headers="headerResponsable"
                                                    :items="itemsDataPG"
                                                    hide-default-footer
                                                    :items-per-page="-1"
                                                    disable-sort
                                                >
                                                    <template v-slot:item.Actions="{ item }">
                                                        <v-btn
                                                            @click="clickDeleteItemGP(item)"
                                                            x-small
                                                            fab
                                                            color="error"
                                                        >
                                                        <v-icon style="font-size: 16px !important"
                                                        >mdi-close</v-icon
                                                        >
                                                        </v-btn>
                                                    </template>
                                                </v-data-table>
                                            </v-col>
                                        </v-row>
                                        <v-row>
                                            <v-col>
                                                <v-btn  
                                                    color="primary"
                                                    @click="ClickRefreshLines()">
                                                    Guardar
                                                </v-btn> 
                                            </v-col>
                                        </v-row>
                                    </div>
                                </v-tab-item>
                            </v-tabs-items>
                        </v-col>
                    </v-row>
                </v-card>
            </v-card>
        </v-dialog>
        <!-- FIN DE MODAL DE MESAS  -->

        <!-- MODAL PARA LAS PARADAS POR LINEA -->
        <v-dialog
            v-if="dialogStop"
            v-model="dialogStop"
            persistent
            width="500"
        >
            <stop
                @refreshlines="refreshlines()"
                @closeDialogStop="closeDialogStop()"
                :lineSelected="lineSelected"
            ></stop>
        </v-dialog>
 </div>
</template>


<script>
    import('../../../styles/linesPacking.css');

    import _sFrzCtnLinesProcessService from "@/services/FrozenProduction/FrzCtnLinesProcess.js"
    import _sStop from "@/services/FrozenProduction/FrzCtnLinesProcessStop.js"

    import SToolbarPerson from "@/components/Utils/Person/sToolbarPerson";


    import cTablesLines from "./CTablesLines.vue";
    import sSelectCustomer from "@/components/Sale/SselectClientSap.vue";
    import Stop from './Stop.vue';
    import SSelectClient from "@/components/FrozenProduction/Maturation/SSelectClienteMaturation";


  
  export default {
    components: { cTablesLines, SToolbarPerson, sSelectCustomer, Stop ,SSelectClient},
    props: {
      line: {
        type: Object,
        required: true,
    },
    },
    data: () => ({
       
        ExitCategorys:[],
        itemsTablesLines:[],
        itemsTablesOne:[],
        itemsTablesTwo:[],
        modelDialog : false,
        newPerson: {},
        dialogStop: false,
        lineSelected: {},
        TypeAction: 0,
        lastStop: {},
        LstEndProcees:{},
        ItemSelect: "tab-Funciones",
        headerResponsable: [
            { text:"item", value :"Line"},
            { text: "Nombre", value: "PgdName"},
            { text: "Apellidos", value: "PgdLastName"},
            { text: "dni", value: "PrsDocumentNumber"},
            { text: "", value: "Actions" },
        ],
        itemsDataPG:[],
    }),
    
    methods: {
        refreshlines(){
            this.$emit("refreshlines")
            
        },

        hadReturnPerson(line){
           
            if (line != null) {
                this.newPerson.PgdName = line.NtpName.trim();
                this.newPerson.PgdLastName = line.NtpPaternalSurname.trim() +" "+ line.NtpMaternalSurname.trim();
                this.newPerson.PrsDocumentNumber = line.PrsDocumentNumber;
                

                // this.newPerson.PrsID = item.PrsID;
                this.newPerson.NtpID = line.NtpID;
                this.newPerson.NtpName = line.NtpName;
                // this.newPerson.CtrID = item.CtrID;
                // this.newPerson.WrkID = item.WkrID;

            }
     
        },

        openDialog(line) {
            this.items = line;
            this.modelDialog = true;
        },

        closeDialog(){
            this.modelDialog = false;
        },

        TablesLinesLst(ClpID){
            
            _sFrzCtnLinesProcessService.listTablesByLines({ClpID},this.$fun.getUserID()).then(r => {
                if(r.status == 200){
                    this.itemsTablesLines = r.data
                    
                    
                    // this.itemsTablesOne = this.itemsTablesLines
                    this.itemsTablesOne = this.itemsTablesLines.filter(x => x.CttPosition == 1)
                    this.itemsTablesTwo = this.itemsTablesLines.filter(x => x.CttPosition == 2)
                }
            })
        },
        
        save() {

            this.$fun.alert("Esta seguro de Modificar?", "question").then((r) => { // activar o inactivar linea 
            if (r.value) {

                this.line.NtpID = this.newPerson.NtpID ? this.newPerson.NtpID : this.line.NtpID
                // this.line.NtpID=this.newPerson.NtpID
                // let ntpId = this.$fun.isAdmin() ? null : this.$fun.getUserInfo().NtpID;
                this.line.UsrCreateID = this.$fun.getUserID();
                this.line.UsrUpdateID = this.$fun.getUserID(); // agrega el ID del usuario que modifico el registro

            _sFrzCtnLinesProcessService
                .save(this.line, this.$fun.getUserID())
                .then((r) => {
                    if (r.status == 200) {
                        this.$fun.alert("Registrado correctamente", "success");
                        this.$emit("close", this.line);
                        this.modelDialog = false; //verificar
                    }
                });
            }
            });
		},

        inputProdLines(PdcID){
                
                _sFrzCtnLinesProcessService.listExitcatByCat( { PdcID }, this.$fun.getUserID()).then(r =>{
                if(r.status == 200)
                {
                    this.ExitCategorys = r.data;         
                          
                }
            });   
        },

        openDialogStop(line)
        {
            
            if(this.TypeAction == 2 || this.TypeAction == 0)
            {
                this.lineSelected = line;
                this.dialogStop = true;
            }
            else
            {
                this.savePlay();
            }
        },

        closeDialogStop()
        {
            this.getLastStopByLine();
            this.dialogStop = false;
        },

        getLastStopByLine()
        {
            if(this.line != null)
            {
                _sStop
                .lasstopbyline(this.line, this.$fun.getUserID())
                .then(resp => {
                    if(resp.status == 200)
                    {
                        if(resp.data != null)
                        {
                            this.TypeAction = resp.data.TypeAction;
                            this.lastStop = resp.data;
                            console.log("this.lastStop", this.lastStop);
                        }
                        
                    }
                });
            }
        },

        savePlay()
		{
            this.$fun.alert("¿Seguro de reanudar?", "question")
            .then(r =>{
                if(r.value)
                {
                    this.lastStop.LpsID = 0;
                    this.lastStop.LpsDate = new Date();
                    this.lastStop.TypePlace = 1;
                    this.lastStop.TypeAction = 2;
                    this.lastStop.TypeCategory = null;
                    this.lastStop.LpsResponsible = null;
                    this.lastStop.LpsReason = null;
                    this.lastStop.SecStatus = 1;
                    this.lastStop.UsrCreateID = this.$fun.getUserID();
                    this.lastStop.UsrUpdateID = this.$fun.getUserID();

                    _sStop
                    .save(this.lastStop, this.$fun.getUserID())
                    .then(resp => {
                        if(resp.status == 200)
                        {
                            this.$fun.alert("Reanudado correctamente", "success");
                            this.getLastStopByLine();
                            this.refreshlines()
                            return;
                        }
                    })
                }
            })
		},
        finallyLineProcess(){
            

            this.$fun.alert("¿Esta seguro de finalizar Proceso?", "question")
            .then((r) => {
                if (r.value) {
                    let obj = {
                        ClpID : this.line.ClpID,
                        UsrUpdateID : this.$fun.getUserID(),
                    }
                    _sFrzCtnLinesProcessService.linesEnd(obj, this.$fun.getUserID())
                    .then((r) => {
                        if (r.status == 200) {
                            this.$fun.alert("Proceso Terminado Correctamente", "success");
                            this.$emit("refreshlines");
                        }
                    })
                    
                }
            });
        },
        startLineProcess(){
            console.log('Iniciar Proceso',this.line.ClpID);
            this.$fun.alert("¿Esta seguro de Iniciar Proceso?", "question")
            .then((r) => {
                if (r.value) {
                    let obj = {
                        ClpID : this.line.ClpID,
                        UsrUpdateID : this.$fun.getUserID(),
                        UsrCreateID : this.$fun.getUserID(),
                    }
                    _sFrzCtnLinesProcessService.linesStartProcess(obj, this.$fun.getUserID())
                    .then((r) => {
                        if (r.status == 200) {
                            this.$fun.alert("Proceso Iniciado Correctamente", "success");
                            this.$emit("refreshlines");
                        }
                    })
                    
                }
            });

        },
        linesEndProcess(){
           
            _sFrzCtnLinesProcessService.linesEndProcess({ClpID : this.line.ClpID}, this.$fun.getUserID())
           .then((r) => {
               if (r.status == 200) {
                   if(r.data != null)
                   {
                       this.LstEndProcees = r.data;
                       
                   }
               }
           })
        },
        addItemGP(){
            let existPerson = false;
            this.itemsDataPG.forEach(element => {
                if(element.PrsDocumentNumber == this.newPerson.PrsDocumentNumber){
                    existPerson = true;
                    console.log('trabajador existe ',existPerson)
                }
            });
            if (existPerson){
                this.$fun.alert("Trabajador ya Ingresado", "warning");
                return ;
            }
                if (!this.newPerson.PgdName) {
                this.$refs.focusPgdName.error("Debe ingresar el nombre de un Responsable");
                return;
                } else {

                this.newPerson.Line = this.itemsDataPG.length + 1;
                this.newPerson.SecStatus = 1;
                this.itemsDataPG.push({...this.newPerson});
                //console.log("items agregados",this.newPerson)
                this.newPerson = {};

                this.PgdName = "";
                this.$refs.focusPgdName.focus();
                
                
            }
        },
        clickDeleteItemGP(item) {
                
            this.itemsDataPG = this.itemsDataPG.filter(
                (x) => {
                return x.Line != item.Line
                }
            );
            item.SecStatus = 0;
            if(item.PgdID > 0)
            {
                this.itemsDeletePG.push({ ...item} );                    
            }
            
        },  
       
        
    },
    created () {
        this.getLastStopByLine();
        this.linesEndProcess();
	},
    mounted(){
        
        this.TablesLinesLst(this.line.ClpID);
       
    }

  };

</script>