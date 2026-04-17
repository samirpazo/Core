<template>
	<div>
		<!-- <v-card
			class="mx-auto"
			
		> -->
		<v-container>
			<v-row v-for="row in rows" >
				<v-col v-for="column in columns">
					<!-- <cooling-pallet
						ref="boxlayette" 
						@updateLayette="updateLayette($event)"  
						:layette="getExists((row-1),(column-1))"
					></cooling-pallet> -->
					<basket-map 
						ref="boxlayette" 
						@updateLayette="updateLayette($event)"  
						:layette="getExists((row-1),(column-1))"
					>
					</basket-map>

					<!-- <bas-ketp-map-empty></bas-ketp-map-empty> -->
				</v-col>
				
			</v-row>
			<v-row >
				<!-- <basket-map ref="boxlayette" @updateLayette="updateLayette($event)" v-for="item in listLayette" :key="item.LayID" :layette="item"></basket-map> -->
				<!-- <basket-map></basket-map>
				<basket-map></basket-map>
				<basket-map></basket-map> -->
			</v-row>
		</v-container>
			
		<!-- </v-card> -->
	</div>
</template>

<script>
import BasketMap from '@/components/FreshProduction/BesketMap/BasketMap.vue'

import _sLayetteService from '../../../services/FreshProduction/CreateLayetteService';
import signalr from "signalr";
import BasKetpMapEmpty from '../../../components/FreshProduction/BesketMap/BasKetpMapEmpty.vue';


export default {
	components: { BasketMap, BasKetpMapEmpty },
	data() {
		return {
			listLayette: [],
			rows: 0,
			columns: 0
		}
	},




	methods: {
		updateLayette(item) {

			console.log("guardarrrrrrrrrrrrrrrrrr", item);
			_sLayetteService.save(item, this.$fun.getUserID())
			
			.then((resp) => {
				if(resp.status == 200){
					_sLayetteService.list(this.$fun.getUserID())
					.then((resp) => {
						if(resp.status == 200){
							let data = resp.data;
							this.listLayette = data;
						}
					});
				}
			});
		},

		getExists(row, column)
		{
			const layette = this.listLayette.find(element => element.LytRow == row && element.LytColumn == column);
			console.log("getExists", layette);
			return layette;
			/* this.listLayette.forEach(element => {
				var layette = {};
				if(element.LayRow == row && element.LayColumn == column){
					layette = element
					console.log('asd');
					return layette;
				}
			}); */
		}
	},


	created () {
		_sLayetteService.list(this.$fun.getUserID())
		.then((resp) => {
			if(resp.status == 200){
				let data = resp.data;
				
				this.listLayette = data;
				console.log("dddddddddddddddddddddd",this.listLayette);
			}
		});

		_sLayetteService.getrowcolumncooling(this.$fun.getUserID())
		.then((resp) => {
			if(resp.status == 200){
				let data = resp.data;
				this.rows = parseInt(data[0].count);
				this.columns = parseInt(data[1].count);
				console.log('rowww ', data);
			}
		});
	},
	
	mounted () {
		let recaptchaScript = document.createElement("script");
		recaptchaScript.setAttribute("src", this.$const.URL + "/signalr/hubs");
		document.head.appendChild(recaptchaScript);

		recaptchaScript.addEventListener("load", () => {
			$.connection.hub.url = this.$const.URL + "/signalr";

			var chat = $.connection.notification;
			chat.client.sendMessageGroupHydrothermal = (group) => {
					_sLayetteService.list(this.$fun.getUserID())
				.then((resp) => {
					if(resp.status == 200){
						
						let data = resp.data;
						this.listLayette = data;
					}
				}); 
			}

			$.connection.hub.start({ jsonp: true }).done((e) => {
				chat.invoke(
					"addToGroup",
					"ghost"
				);
			});
    	});

		
	},
}
</script>