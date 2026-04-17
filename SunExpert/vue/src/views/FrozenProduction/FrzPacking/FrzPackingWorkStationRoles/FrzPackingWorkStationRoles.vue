<template>
	<div>
		<s-crud
			title="Roles zonas"
			:config="config"
			:filter="filter"
			add
			edit 	
            remove
			search-input
            @rowSelected="rowSelected($event)"
            @save="save($event)"
		>
        <!-- remove -->
			<template v-slot="props">
				<v-container>
                    <v-row>
                        <v-col cols="6" lg="6" md="6" sm="12">
                            <s-text
								label="Nombre de Zona"
								v-model="props.item.WsrDescription"
                                ref="txtWsrDescription"
							>
							</s-text>
                        </v-col>
                        
                        <v-col cols="6" lg="6" md="6" sm="12">
                            <s-select-definition
								label="Estado"
								v-model="props.item.WsrState"
                                :def="1154"
                                ref="txtWsrState"
							>
							</s-select-definition>
                        </v-col>
                    </v-row>
                </v-container>
                <v-container>
                    <!--Mostrar Grupos Produccion-->
                    <v-row class="pt-3 pr-3 pl-3">
                        <v-spacer></v-spacer>
                        <v-divider></v-divider>
                        <v-container> 
                            <v-row>
                                <v-col cols="6" lg="6" md="6" sm="12">
                                    <s-text
                                        label="Rol"
                                        v-model="newItem.SrdDescription"
                                        ref="txtSrdDescription"
                                    >
                                    </s-text>
                                </v-col>
                                <v-col>  
                                    <!--  -->
                                    <v-btn 
                                        rounded 
                                        fab 
                                        x-small 
                                        @click="addSampling()"
                                        ><i class="fas fa-plus"></i
                                    ></v-btn> 
                                </v-col>
                            </v-row>
                            <v-row> 
                                <v-col class="pl-0 pt-0">
                                    <v-data-table
                                        dense
                                        :headers="headersRol"
                                        :items="itemsDataRol"
                                        hide-default-footer
                                        :items-per-page="-1"
                                        disable-sort
                                        >
                                        <template v-slot:item.Actions="{ item }">
                                            <v-btn
                                                @click="clickDeleteDamage(item)"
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
                        </v-container>
                    </v-row>
                    <!--Fin de mostrar Grupos de Produccion-->
				</v-container>
			</template>
           
            <template v-slot:WsrState="{ row }">
				<v-chip x-small=""  :color="row.WsrState == 1 ? 'success': 'error'" >
					{{ row.WsrState == 1 ? 'Activo': 'Inactivo' }}
				</v-chip>
        	</template>
            <template v-slot:NumberRol="{ row }">
				<v-chip x-small=""  color="warning" >
					{{ row.NumberRol}}
				</v-chip>
        	</template>
		</s-crud> 
	</div>
</template>



<script>
    import { Datetime } from 'vue-datetime';

    import _sFrzPackingWorkStationRolesService from "@/services/FrozenProduction/FrzPackingWorkStationRoles.js" 

	export default {
        components: { Datetime },
		data: () =>({

            itemsDataRol: [],
            headersRol: [
                { text: "#", value: "Item" },
                { text: "Rol", value: "SrdDescription" },  
                { text: "", value:"Actions"},
            ],
            newItem: {},
            config: {
                model: {
                    WsrID: "ID",
                    WsrState: "",
                    NumberRol: ""
                },
                service: _sFrzPackingWorkStationRolesService,
                headers: [
                    {text: "ID", value: "WsrID"},
                    {text: "Descripcion", value: "WsrDescription"},
                    {text: "N° Roles", value: "NumberRol"},
                    {text: "Estado", value: "WsrState"},                   
                ]
            },
            itemsDeleteRol: [],
            filter:{}
		}),
 
		methods: {
            // SelectText(){
            //     const input = document.getElementById("textRol")
            //     input.focus();
            //     input.select();
            // },
            addSampling(){
                let existReason = false;
                this.itemsDataRol.forEach(element => {
                    if(element.SrdDescription == this.newItem.SrdDescription){
                        existReason = true;
                        console.log('Rol ya existe ',existReason)
                    }
                });
                if (existReason){
                    this.$fun.alert("Rol ya Ingresado", "warning");
                    this.$refs.txtSrdDescription.focus();
                    this.$refs.txtSrdDescription.select();
                    // this.SelectText();
                    return ;
                }
                
                if(this.newItem.SrdDescription == ''){
                    this.$fun.alert("Ingrese Rol", "warning");
                    this.$refs.txtSrdDescription.focus();
                    return;
                }
                let newItems = {};
                newItems.SrdDescription = this.newItem.SrdDescription;
                newItems.Item = this.itemsDataRol.length + 1;
                newItems.SecStatus =  1;

                this.itemsDataRol.push(structuredClone(newItems));
                this.$refs.txtSrdDescription.focus();
                this.newItem.SrdDescription = ''

                this.newItems = {};

                
            },
            
            save(item) {
                
                if(!item.WsrDescription){
                    this.$fun.alert("Ingresar Descripcion ", "warning");
                    this.$refs.txtWsrDescription.focus();
                    return;
                }
                if(this.itemsDataRol.length <= 0 ){
                    this.$fun.alert("Ingrese Roles", "warning");
                    this.$refs.txtSrdDescription.focus();
                    return;
                }

                this.itemsRolAdd = [...this.itemsDataRol, ...this.itemsDeleteRol];

                item.UsrCreateID = this.$fun.getUserID();
                item.FrzPackingWorkStationRolesDetail = this.itemsRolAdd;

                console.log("a guardar", item)
                // return
                item.save().then((r) => {
                if (r.status == 200) {
                    this.$fun.alert("Registrado correctamente", "success");
                    this.$emit("close");

                    this.itemsDataRol = []
                }
                });
            },
            
 
            clickDeleteDamage(item) {
               
                this.itemsDataRol = this.itemsDataRol.filter(
                    (x) => {
                    return x.Item != item.Item
                    }
                );
                item.SecStatus = 0;
                if(item.WsrID > 0)
                {
                    this.itemsDeleteRol.push({ ...item} );
                    
                }
                
            },
           
            rowSelected(item){
                console.log("rowSelected-->", item);
                this.itemsDataRol = []
                if(item.length == 0)
                {
                    return;
                }
                _sFrzPackingWorkStationRolesService.listDetailRol({ WsrID: item[0].WsrID }, this.$fun.getUserID())
                .then((r) => {
                    if (r.status == 200) {

                        //this.PgdID = r.data.PgdID;
                        r.data.forEach((el, index) => {
                            el.Item = index + 1;
                        });

                        this.itemsDataRol = r.data;
                    }
                   
                })
            },            
           
            
        },
        created () {

	    },
        mounted(){

        }

            
	}
</script>

