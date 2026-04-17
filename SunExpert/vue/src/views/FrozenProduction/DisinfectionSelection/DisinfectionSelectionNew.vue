<template>
	<v-card class="m-0 p-0">
		<v-col cols="12" lg="12" md="12" style="display: contents;">
			<template style="margin-top: 10px;">
				<s-crud					
					:filter="filter"
					:config="config"
					add
					edit
					search-input
					title="Lavado y desinfección"  
					@rowSelected="rowSelected($event)"
					@save="save"
				>
					<template v-slot="props">
						<v-container>
							<v-row>
								<v-col>
									<s-time
										label="Hora"
										v-model="props.item.DssHour"
									></s-time>
								</v-col>
								<v-col>
									<s-select-definition
										v-model="props.item.TypeDisinfectant"
										label="Tipo desinfectante"
										:def="1329">
									</s-select-definition>
								</v-col>
								<v-col>
									<s-select
										v-model="props.item.FltID"
										label="Lote"
										:items="lots"
										item-text="PrdCardName"
										item-value="FltID"
										autocomplete
									></s-select>
								</v-col>
								<v-col>
									<s-select-definition
										v-model="props.item.TypeSampleLocation"
										label="Lugar de muestra"
										:def="1373"
									>
									</s-select-definition>
								</v-col>
								<v-col>
									<s-text
										v-model="props.item.DssDisinfectantDetergent"
										label="Desin.(ml)/Deter.(ml)"
									></s-text>
								</v-col>
							</v-row>
							<v-row>
								<v-col>
									<s-text
										v-model="props.item.DssRepowering"
										label="Repotenciado"
									></s-text>
								</v-col>
								<v-col>
									<s-text
										v-model="props.item.DssConcentration"
										label="Con. de des.(ppm)/Deter. %"
									></s-text>
								</v-col>
								<v-col>
									<s-text
										v-model="props.item.DssDiveTime"
										label="Tiempo Inmersión (min)"
									></s-text>
								</v-col>
								<v-col>
									<s-select-definition
										v-model="props.item.TypeWaterLevel"
										label="Nivel de agua"
										:def="1331">
									</s-select-definition>
								</v-col>
								<v-col>
									<s-select-definition
										v-model="props.item.TypeCorrelativeAction"
										label="Acción Correctiva"
										:def="1330">
									</s-select-definition>
								</v-col>
							</v-row>
							<v-row>
								<v-col>
									<s-textarea
										v-model="props.item.DssObservation"
										label="Observaciones"
									></s-textarea>
								</v-col>
							</v-row>
						</v-container>
					</template>

				</s-crud>
			</template>
		</v-col>
	</v-card>
</template>

<script>
	import _sDisinfectedSelectionService from "@/services/FrozenProduction/FrzDisinfectedSelectionService";

	export default {
		data: () => ({
			filter: {},
			config: {
				service: _sDisinfectedSelectionService,
				model: {
					DssID: "ID",
					//DssHour: "time"
				},
				headers: [
					{ text: "ID", value: "DssID", width: 100 },
					{ text: "Hora", value: "DssHour", width: 100 },
					{ text: "Lugar Muestra", value: "TypeDisinfectantName", width: 100 },
					{ text: "Lote", value: "FltID", width: 100 },
					{ text: "Desinfectante/Detergente", value: "DssDisinfectantDetergent", width: 100 },
					{ text: "Repotenciado", value: "DssRepowering", width: 100 },
					{ text: "Concentración", value: "DssConcentration", width: 100 },
					{ text: "Tiempo Inmersión", value: "DssDiveTime", width: 100 },
					{ text: "Nivel de agua", value: "TypeWaterLevelName", width: 100 },
					{ text: "Acción Correctiva", value: "TypeCorrelativeActionName", width: 100 },
					{ text: "Lugar Muestra", value: "TypeSampleLocationName", width: 100 },
				],
			},
			lots: []
		}),


		methods: {
			Initialize()
			{
				_sDisinfectedSelectionService
				.lotreceptioncalibratedlist(this.$fun.getUserID())
				.then(resp => {
					if(resp.status == 200){
						this.lots = resp.data;
                        console.log("🚀 ~ file: DisinfectionSelectionNew.vue ~ line 136 ~ this.lots", this.lots)
					}
				})
			},

			save(item)
			{
				console.log('savee ', item);
				item.PrsID = this.$fun.getUserID();
				item.save();
			},

			rowSelected(val) {
				
			},

		},

		created () {
			this.Initialize();
		},
	};
</script>

<style></style>
