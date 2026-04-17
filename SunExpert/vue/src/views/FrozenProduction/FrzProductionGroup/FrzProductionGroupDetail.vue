<template>
    <div>
        <v-card style="max-width: 1200px; margin: auto;">
            <s-toolbar dense dark color="#7b7b7b" @save="savePersons()" @close="close()" save close label="Grupos"></s-toolbar>
            <v-container style="max-width: 100%;">
                <v-card-title class="primary--text">Datos Generales</v-card-title>
                <v-card-text>
                    <v-row>
                        <v-col cols="4" lg="4" md="6" sm="12">
                            <s-text
                                label="Nombre del Grupo"
                                v-model="item.PdgNameGroup"
                                ref="txtNombre"
                            ></s-text>
                        </v-col>

                        <v-col cols="4" lg="4" md="6" sm="12">
                            <s-select-definition
                                label="Estado"
                                v-model="item.PdgStatus"
                                :def="1154"
                            ></s-select-definition>
                        </v-col>
                        <v-col cols="12" lg="2" md="4" sm="12" >
                            <s-select-definition
                                label="Turno"
                                :def="1278"
                                v-model="item.TypeTurn"
                                
                            ></s-select-definition>
                        </v-col>
                    </v-row>
                    <v-row class="pt-4 pb-4 pr-3 pl-3">
                        <h3>Detalle de Grupo</h3>
                        <v-spacer></v-spacer>
                        <v-btn rounded fab x-small @click="addItemGP()"
                            ><i class="fas fa-plus"></i
                        ></v-btn>   
                    </v-row>
                    <v-divider class="mb-3"></v-divider>
                    <v-row>
                        <v-col cols="12" md="4">                                        
                            <s-toolbar-person
                                v-model="item.PrsDocumentNumber"
                                @returnPerson="hadReturnPerson($event, item)"
                                ref="focusPrsDocument"
                                noCamera
                                noEdit
                            />
                        </v-col>
                        <v-col cols="12" md="4">
                            <s-text
                                label="Nombres"
                                v-model.trim="newPerson.PgdName"
                                ref="focusPgdName"
                                :readonly="true"
                            ></s-text>
                        </v-col>
                        <v-col cols="12" md="4">
                            <s-text
                                label="Apellidos"
                                v-model.trim="newPerson.PgdLastName"
                                :readonly="true"
                            ></s-text>
                        </v-col>
                        <!-- <v-col cols="12" lg="3">
                            <s-select-definition
                                label="Rol"
                                :def="1580"
                                v-model="newPerson.PgdRol"
                            ></s-select-definition>
                        </v-col> -->
                    </v-row>
                    <v-row>
                        <v-col>
                            <v-data-table
                                dense
                                :headers="headerProductionGroup"
                                :items="itemsDataPG"
                                hide-default-footer
                                :items-per-page="-1"
                                disable-sort
                            >
                                    <!-- eslint-disable-next-line vue/valid-v-slot -->
                                <template v-slot:item.Line="{ item }">
                                    {{ item.Line + 1 }}
                                </template>
                                <!-- eslint-disable-next-line vue/valid-v-slot -->
                                <template v-slot:item.Actions="{ item }">
                                    <v-btn
                                        @click="clickDeleteItemGP(item)"
                                        x-small
                                        block
                                        rounded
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
                </v-card-text>
            </v-container>
        </v-card>
    </div>
</template>

<script>
    import _sProductionGroupService from "@/services/FrozenProduction/FrzProductionGroupService.js";
    import SToolbarPerson from "@/components/Utils/Person/sToolbarPerson";

    export default {
        components:{SToolbarPerson},
        props:{
            value:{
                required: false,
                default: -1,
            },
            selectGroup:{
                required: false,
                default: Array,
            }
        },
        data() {
            return {
                headerProductionGroup: [
                    { text:"Item", value :"Line"},
                    { text: "Nombre", value: "PgdName"},
                    { text: "Apellidos", value: "PgdLastName"},
                    { text: "DNI", value: "PrsDocumentNumber"},
                    // { text: "ROL", value: "PgdRol"},
                    { text: "Eliminar", value: "Actions" },
                ],
                newPerson: {},
                newPersonDefault: {
                    PgdName             :'',
                    PgdLastName         :'',
                    PrsDocumentNumber   :'',
                    PrsID               :'',
                    NtpID               :'',
                    CtrID               :'',
                    WrkID               :'',
                },
                itemsDataPG:[],
                itemsDeletePG: [],
                item: {},
                PdgNameGroup: '',
            }
        },
        watch:{
            value(){
                this.getdataPersons();
            }
        }, 
        created(){
            this.getdataPersons();
        },
        methods:
        {
            close()
            {
                this.$emit("close");     
            },
            hadReturnPerson(item) {                    
                if (item != null) {
                    this.newPerson = {
                        ...this.newPerson,
                        PgdName: item.NtpName ? item.NtpName.trim() : '',
                        PgdLastName: (item.NtpPaternalSurname ? item.NtpPaternalSurname.trim() : '') + " " + (item.NtpMaternalSurname ? item.NtpMaternalSurname.trim() : ''),
                        PrsDocumentNumber: item.PrsDocumentNumber || '',
                        PrsID: item.PrsID || '',
                        NtpID: item.NtpID || '',
                        CtrID: item.CtrID || '',
                        WrkID: item.WkrID || ''
                    };
                }
                console.log("Data de Person", item);
                console.log("New Person", this.newPerson);
            },
            addItemGP(){
                // let existPerson = false;
                // this.itemsDataPG.forEach(element => {
                //     if(element.PrsDocumentNumber == this.newPerson.PrsDocumentNumber){
                //         existPerson = true;
                //         console.log('trabajador existe ',existPerson)
                //     }
                // });
                let existPerson = this.itemsDataPG.some(element=> element.PrsDocumentNumber == this.newPerson.PrsDocumentNumber )

                if (existPerson){
                    this.$fun.alert("Trabajador ya Ingresado", "warning");
                    return ;
                }
                 if (!this.newPerson.PgdName) {
                    this.$refs.focusPgdName.error("Debe ingresar el nombre de un trabajador");
                    return;
                 } else {

                    // this.newPerson.Line = this.itemsDataPG.length + 1;
                    
                    this.newPerson.SecStatus = 1;
                    this.newPerson.UsrCreateID = this.$fun.getUserID();
                    this.newPerson.UsrUpdateID = this.$fun.getUserID();
                    this.itemsDataPG.push({...this.newPerson});
                    this.itemsDataPG = this.itemsDataPG.map((item, index) => ({
                        ...item,
                        Line : index ,
                    }));
                    //console.log("items agregados",this.newPerson)
                    this.newPerson = {
                        ...this.newPersonDefault
                    };
                    this.item.PrsDocumentNumber = null;

                    this.PgdName = "";
                    this.$refs.focusPgdName.focus();
                    
                    
                }
            },
            
            clickDeleteItemGP(item) {

                let editedIndex = this.itemsDataPG.indexOf(item);
                this.itemsDataPG.splice(editedIndex, 1);
                
                // this.itemsDataPG = this.itemsDataPG.filter(
                //     (x) => {
                //     return x.Line != item.Line
                //     }
                // );
                this.itemsDataPG = this.itemsDataPG.map((item, index) => ({
                    ...item,
                    Line : index ,
                }));

                if(item.PgdID > 0)
                {
                    item.SecStatus = 0;
                    this.itemsDeletePG.push({ ...item} );                    
                }
                
            },  
            
            savePersons() {

                if(this.item.PdgNameGroup == "")
                {
                    this.$fun.alert("Ingrese el nombre", "warning");
                    this.$refs.txtNombre.focus();
                    return;
                }
                
                if(this.itemsDataPG.length <= 0 ){
                    this.$fun.alert("Grupo debe tener Integrantes", "warning");
                    this.$refs.focusPrsDocument.focus();
                    return;
                }
                
                this.itemsDataPGAdd = [...this.itemsDataPG, ...this.itemsDeletePG];
                
                this.item.FrzProductionGroupDetail = this.itemsDataPGAdd;
                this.item.UsrCreateID = this.$fun.getUserID();
                this.item.UsrUpdateID = this.$fun.getUserID();

                this.$fun.alert("Estas seguro de guardar?", "question").then((r) => {
                    if(r.value){
                
                        _sProductionGroupService.save(this.item, this.$fun.getUserID()).then((r) => {
                        if (r.status == 200) {
                            this.$fun.alert("Registrado correctamente", "success");
                            this.$emit("close");

                            this.itemsDataPG = []
                        }
                        });
                    }
                })
            },
            getdataPersons()
            {
                console.log("value ", this.value);
                // this.item = {}
                if(this.value > 0){

                    if(this.selectGroup.length > 0)
                    {   
                        this.item = this.selectGroup[0];
                    }
                    this.itemsDataPG = []
                    
                    
                    _sProductionGroupService.listdetail({ PdgID: this.value }, this.$fun.getUserID())
                    .then((r) => {
                        if (r.status == 200) {
                            r.data.forEach((el, index) => {
                                el.Line = index + 1;
                            });
                            this.itemsDataPG = r.data;
                        }
                    
                    })
                }else{
                    this.item = {};
                    this.itemsDataPG = [];
                }
            }
        }
    }
</script>