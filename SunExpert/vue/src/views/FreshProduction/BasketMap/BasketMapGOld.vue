<template>
	<div>
		<v-row>
			<v-col lg="12" sm="12" md="12">
				<alert-supplies v-if="hasSuppliesNotRecommended" :FltID="FltID" :listSupplies="listSupplies"></alert-supplies>
				
				<basket-map></basket-map>

				<!-- <v-btn
					depressed
					color="primary"
					@click="SubirSAP"
				>
					Primary
				</v-btn> -->

			</v-col>
		</v-row>

		
		
	</div>
</template>

<script>
import BasketMap from './BasketMap.vue'
import _sAlertHistoryService from "@/services/FreshProduction/AlertHistoryService";
import AlertSupplies from '../../../components/FreshProduction/FreshReception/AlertSupplies.vue';

export default {
	components: {
		BasketMap,
		AlertSupplies,
	},

	data() {
		return {
			hasSuppliesNotRecommended: false,
			listSupplies: [],
			FltID: 1085
		}
	},

	methods: {
		SubirSAP() {
			
			let promJabas = 20.4;
			let promJabasRecepcion = 19.4;
			let diferencia = 0.0;
			diferencia = promJabas - promJabasRecepcion;
			if (diferencia < 1) {
				this.$fun.alert('Subir a SAP', 'success');
			} else {
				this.$fun.alert('La diferencia de kilos entre recepcion y calibrado es '+ diferencia + ' kilos, esta seguro que desea proceder?', 'question')
				.then((r) => {
					if(r.value){
						this.$fun.alert('Subir a SAP', 'success');
					}
				});
			}
		}
	},

	created () {

		_sAlertHistoryService.suppliesnotrecommended(1085, '11/17/2021', this.$fun.getUserID())
		.then((resp) => {
			if(resp.status == 200){
				let data = resp.data;
				if(data.length > 0){
					this.hasSuppliesNotRecommended = true;
					data.forEach((element) => {
						this.listSupplies.push(element);
					});
				}
			}
		})
	},

	watch: {
	},
}
</script>