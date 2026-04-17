<template>
	<div>
		<s-crud
			:filter="filter"
			:config="config"
			title="Californianos"
			add
			edit
			remove
			@save="save($event)"
		>
			<template v-slot="props">
				<v-container>
					<v-row>
						<v-col cols="4" lg="4" md="4" sm="12">
							<s-text
								ref="textClfName"
								v-model="props.item.ClfName"
								label="Nombre"
							></s-text>
						</v-col>
						<v-col cols="4" lg="4" md="4" sm="12">
							<s-text
								ref="textClfCapacity"
								number
								v-model="props.item.ClfCapacity"
								label="Capacidad"
							></s-text>
						</v-col>
						<!-- 1362 -->
						<v-col cols="4" lg="4" md="4" sm="12">
							<s-select
								:items="itemsStateTunnel"
								item-value="MtsID"
								item-text="MtsDescription"
								label="Estado"
								v-model="props.item.MtsID"
							>
							</s-select>
						</v-col>
					</v-row>
				</v-container>
			</template>
		</s-crud>
	</div>
</template>

<script>
	import _sCalifornianService from "@/services/FrozenProduction/MaturationCalifornianService.js"
	import _sMaturationTunnelPalletService from '@/services/FrozenProduction/MaturationTunnelPalletService';

	export default {
		data() {
			return {
				config:{
					model: {
						ClfID: "ID"
					},
					service: _sCalifornianService,
					headers: [
						{text: "ID", value: "ClfID"},
						{text: "Descripción", value: "ClfName"},
						{text: "Capacidad", value: "ClfCapacity"},
						{text: "Estado", value: "MtsDescription"},
					]
				},
				filter: {}
			}
		},

		methods: {
			initialize(){
				_sMaturationTunnelPalletService.listStateMaturation(this.$fun.getUserID()).then(r => {
					if(r.status == 200){
						this.itemsStateTunnel = r.data
					}
				})
			},

			save(item) {
				if(item.ClfName == ""){
					this.$refs.textClfName.error("Ingrese descripción");
					return;
				}
				if(item.ClfCapacity == ""){
					this.$refs.textClfCapacity.error("Ingrese capacidad");
					return;
				}
				item.save();
			}
		},

		created () {
			this.initialize();
		},
	}
</script>
