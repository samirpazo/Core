<template>
    <div>
        <v-container>
            <s-crud
				:filter="filter"
				:config="config" 
				edit 
				search-input 
				title="Tratamiento"
				no-full 
			>
				<template v-slot:filter>
					 
				</template>
				<!-- :disabled="props.item.TypeBalance == false ? true: false" -->
				<template scope="props">
					 
				</template>
 
			</s-crud>
        </v-container>
    </div>
</template>

<script>
    import _sHydrotreatmentService from "../../../services/FreshProduction/HydrotreatmentService";
     

    export default {
        components: {   },
        data() {
            return {
                filter: {},
                config: {
                    config: {
                        service: _sHydrotreatmentService,
                        model: {
                            PltID: "TnkID", 
                        },
                        headers: [
                            
                            { text: "ID Tratamiento", value: "TnkID"  }, 
                            
                        ],
                    },
                },
            }
        }
    }
</script>