<template>
	<div>
		<s-crud
			title="Defectos"
            ref="sCrudDefects"
			:config="config"
            :filter="filter"
			add
            @save="save($event)"
			edit
            remove
			search-input
            @rowSelected="rowSelected($event)"
		>
            <template v-slot="props">
                <v-container>
                    <v-row justify="center">
                        <v-col cols="3" lg="3" md="6" sm="12">
                            <s-select-definition 
                                :def=1173 
                                label="Tipo Cultivo" 
                                v-model=props.item.TypeCultive>
                            </s-select-definition>  
                        </v-col>
                        <v-col cols="3" lg="3" md="6" sm="12">
                            <s-select-definition 
                                :def=1463 
                                label="Tipo Corte" 
                                v-model=props.item.TypeCut>
                            </s-select-definition>
                        </v-col>
                        <v-col cols="3" lg="3" md="6" sm="12">
                            <s-text
                                label="Descripcion"
                                v-model="props.item.DfpName"
                            >
                            </s-text>
                        </v-col>
                    </v-row>
                </v-container>
            </template>
		</s-crud> 
        
	</div>
</template>



<script>
	import _sFrzDefectsProcessService from "@/services/FrozenProduction/FrzDefectsProcessService.js";
    
	export default {
		data: () =>({
            filter: {
                
            },
            item: null,
            config: {
                model: {
                    DfpID: "ID",
                },
                service: _sFrzDefectsProcessService,
                headers: [
                    {text: "ID", value: "DfpID"},
                    {text: "Tipo Cultivo", value: "TypeCultiveName"},
                    {text: "Tipo Corte", value: "TypeCutName"},
                    {text: "Descripción", value: "DfpName"},
                ]
            },

		}),
 
		methods: {
            rowSelected(item) {
                if (item && item.length > 0) {
                    this.item = item[0];
                } else {
                    this.item = null;
                }
            },
            save(item) {
                if(item.TypeCultive == null || item.TypeCultive == undefined){
                    this.$fun.alert("Debe seleccionar un tipo de cultivo", "warning");
                    return;
                }
                if(item.TypeCut == null || item.TypeCut == undefined){
                    this.$fun.alert("Debe seleccionar un tipo de corte", "warning");
                    return;
                }
                if(item.DfpName == null || item.DfpName == ""){
                    this.$fun.alert("Debe ingresar una descripción", "warning");
                    return;
                }
                item.save();
            },
        },
            
	}
</script>