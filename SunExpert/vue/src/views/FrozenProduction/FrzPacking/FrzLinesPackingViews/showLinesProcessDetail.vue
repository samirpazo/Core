<template>
	<div>
        <s-toolbar dense dark color="#7b7b7b" close save @save="save()" @close="$emit('close')"> </s-toolbar>
            <v-container>
                <v-row>
                    <!-- CULTIVO -->
                    <v-col cols="4" lg="4" md="6" sm="12">
                        <s-select-definition
                            label="Turno"
                            v-model="itemHead.TypeTurn"
                            :def="1062"
                            ref="txtTurno"
                            @input="changeFilter($event)"
                        ></s-select-definition>
                    </v-col>
                    <!-- TURNO -->
                    <v-col cols="3" lg="3" md="6" sm="12">	
                        <s-select-definition
                            label="Cultivo"
                            v-model="itemHead.TypeCultive"
                            :def="1173"
                            ref="txtCultivo"
                            @input="changeFilter($event)"
                        ></s-select-definition>		
                    </v-col>
                    <!-- LINEAS -->
                    <v-col cols="3" lg="3" md="6" sm="12">	
                        <s-select
                            :items="ProductionLines"
                            item-value="PloID"
                            item-text="PloDescription"
                            label="Linea"
                            v-model="itemHead.PloID"
                            ref="txtLineas"
                        />							
                    </v-col>        
                </v-row>
            </v-container>
	</div>
</template>


<script>
	import _sFrzPackingLinesOutProcessService from "@/services/FrozenProduction/FrzPackingLinesOutProcessService.js" //LINEAS EN PRODUCTION

    

	export default {
		data() {
			return {
                ProductionLines:[],
                itemHead: {}
			}
		},

        watch:
        {
           
        },

		methods: {
			save() {
                if(!this.itemHead.TypeTurn)
                {
                    this.$fun.alert("Ingrese Turno", "warning");
                    this.$refs.txtTurno.focus();
                    return;
                }

                if(!this.itemHead.TypeCultive)
                {
                    this.$fun.alert("Ingrese Cultivo", "warning");
                    this.$refs.txtCultivo.focus();
                    return;
                }
                if(!this.itemHead.PloID  || this.itemHead.PloID == undefined)
                {
                    this.$fun.alert("Ingrese Linea", "warning");
                    this.$refs.txtLineas.focus();
                    return;
                }

                this.itemHead.UsrCreateID = this.$fun.getUserID();

                // let obj ={
                //     PloID : this.itemHead.PloID,
                //     TypeTurn : this.itemHead.TypeTurn,
                //     TypeCultive	 : this.itemHead.TypeCultive,
                //     UsrCreateID : this.itemHead.UsrCreateID = this.$fun.getUserID(),
                // }
                
                this.$fun.alert("Esta seguro de guardar?", "question").then((r) => {
                    if (r.value) {
                        _sFrzPackingLinesOutProcessService
                        .save(this.itemHead, this.$fun.getUserID())
                        .then((r) => {
                            if (r.status == 200) {
                                this.$fun.alert("Registrado correctamente", "success");
                                this.$emit("refreshlines");
                                this.$emit("close");
                                
                            }
                        });
                    }
                });
			},

            inputProdLine(){
                console.log('TypeTurn',this.itemHead.TypeTurn)
                console.log('TypeCultive',this.itemHead.TypeCultive)
                // console.log(TypeCultive)
                //this.ProductionLines =[];
               
                this.itemHead.TypeTurn;
                this.itemHead.TypeCultive;
             
                
                _sFrzPackingLinesOutProcessService.listLineas(this.itemHead,this.$fun.getUserID()).then(r =>{
                    if(r.status == 200)
                    {
                        this.ProductionLines = r.data;     
                                    
                    }

                });   
            },

            changeFilter(item)
            {
                if(this.itemHead.TypeTurn != undefined && this.itemHead.TypeCultive != undefined)
                {
                    this.inputProdLine();
                }
            }


		},
        created(){
            
        },
        mounted(){
           
        }
        
	}
</script>