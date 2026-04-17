<template>
	<div>
		<v-row>
			<v-col cols="12" lg="12" md="12">
				<s-crud
					title="Detalles"
					add
					edit
					remove
					:config="config"
					@save="save($event)"
					:filter="filter"
                    search-input
				>
					<template v-slot="props">
						<v-container class="">
							<v-row>
                                <v-col cols="6" class="s-col-form">
                                    <s-select-definition
                                        label="Tipo de Analisis"
                                        :def="groupAnalysis"
										:add="$fun.isAdmin()"
                                        v-model="props.item.RmdTypeSubstance">
                                    </s-select-definition>
                                </v-col>
                                <v-col cols="6" class="s-col-form">
                                    <s-text
                                        v-model="props.item.RmdValue"
                                        label="Valor">
                                    </s-text>
                                </v-col>
							</v-row>
						</v-container>
					</template>
				</s-crud>
			</v-col>
		</v-row>
	</div>
</template>
<script>
	import _sService from "../../../../services/Technicalassistance/TasRawMaterialAnalysisDetailService";

	export default {
		components: {
        },
        props: {
            RmnID: { type: Number, default: 0 },
            groupAnalysis: { type: Number, default: 0 },
        },
		data: () => ({
            filter: {
                RmnID: 0
            },
            RmnGroupAnalysis: 0,
			config: {
				model: {
					RmdID: "ID",
				},
				service: _sService,
				headers: [
					{ text: "ID", value: "RmnID" },
					{ text: "Sustencia", value: "RmdTypeSubstanceName" },
                    { text: "Valor", value: "RmdValue" }
				],
			},
		}),
        watch:{
            RmnID(){
                this.Initialize();
            },
            RmnGroupAnalysis(){
                this.Initialize();
            }
        },
		methods: {
            Initialize() {
                this.RmnGroupAnalysis = this.groupAnalysis;
                this.filter = {RmnID: this.RmnID };
            },
			save(item) {
                item.RmnID = this.RmnID;
                console.log(item);
				item.save();
			},
            
		},
        created() {
            this.Initialize();
        }
	};
</script>
