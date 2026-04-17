<template>
    <div>
        <v-container>
            <s-crud
                :filter="filter"
				:config="config"
				add
				edit
				remove
				title="Filas"
				height="auto"
                @save="save($event)"
            >
            <template scope="props">
                <v-row style="margin:auto">
                    <v-col lg="8" cols="12" class="pt-0">
                        <s-text
                            v-model="
                                props.item.ChrDescription
                            "
                            label="Descripción"
                        ></s-text>
                    </v-col>
                    <!-- <v-col lg="4" cols="12" class="pt-0">
                        <s-text
                            v-model="
                                props.item.ChpPosition
                            "
                            number
                            :min="0"
                            label="Posición"
                        ></s-text>
                    </v-col> -->
                </v-row>
            </template>
            </s-crud>
        </v-container>
    </div>
</template>
<script>

    import _sPrfChamberRowsService from "@/services/FreshProduction/PrfChamberRowsService";

    export default {
        props: {
            ChaID : {
				required: false,
				default: 0,
            }
        },
  		components: {  },
		data () {
			return { 
                filter: {},
                config: {
					model: {
						ChrID: "ID", 
                        SecStatus: "status",
					},
					service: _sPrfChamberRowsService,
					headers: [ 
						{ text: "ID", value: "ChrID" },
						{ text: "Descripción", value: "ChrDescription" },
						{ text: "Posicion", value: "ChrPosition" },
					],
				},
			}
		},
        methods:{
            save(item) {
                 console.log(item);
                item.ChaID = this.ChaID;
                if(item.SecStatus == null)item.SecStatus = 1; 
                if (item.ChrDescription.length == 0) {
                    this.$fun.alert("Registre definición", "warning");
                    return;
                }
                item.save();
            },
        },
        mounted(){
            this.filter.ChaID = this.ChaID;
        }
    }
</script>