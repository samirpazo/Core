<template>
	<div>
		<span v-if="cooling">{{REMAINING_MINUTES + 'M ' + REMAINING_SECONDS + 'S '}}</span>
	</div>
</template>

<script>
	export default {
		props: {
			cooling: {
				type: Boolean,
				default: true,
			},
			item: {
				type: Object,
				default: {}
			}
		},
		data() {
			return {
				coolingTime: 30,
				REMAINING_DAYS: 0,
				REMAINING_HOURS: 0,
				REMAINING_MINUTES: 0,
				REMAINING_SECONDS: 0,
				MILLISECONDS_OF_A_SECOND: 1000,
				observer: new Date()
			}
		},
		methods: {
			/* updateCountdown(newLayDateEnd, dateNow) {
				const MILLISECONDS_OF_A_SECOND = 1000;
				const MILLISECONDS_OF_A_MINUTE = MILLISECONDS_OF_A_SECOND * 60;
				const MILLISECONDS_OF_A_HOUR = MILLISECONDS_OF_A_MINUTE * 60;
				const MILLISECONDS_OF_A_DAY = MILLISECONDS_OF_A_HOUR * 24
				
					const refreshIntervalId  = setInterval(() => {
						const DATE_TARGET = newLayDateEnd				
						
						const NOW = new Date()
						const DURATION = DATE_TARGET - NOW;
						this.REMAINING_DAYS = Math.floor(DURATION / MILLISECONDS_OF_A_DAY);
						this.REMAINING_HOURS = Math.floor((DURATION % MILLISECONDS_OF_A_DAY) / MILLISECONDS_OF_A_HOUR);
						this.REMAINING_MINUTES = Math.floor((DURATION % MILLISECONDS_OF_A_HOUR) / MILLISECONDS_OF_A_MINUTE);
						this.REMAINING_SECONDS = Math.floor((DURATION % MILLISECONDS_OF_A_MINUTE) / MILLISECONDS_OF_A_SECOND);

						if(this.REMAINING_HOURS <= 0 && this.REMAINING_MINUTES <= 0 && this.REMAINING_SECONDS <= 0){
							clearInterval(refreshIntervalId);
							this.REMAINING_HOURS= 0;
							this.REMAINING_MINUTES= 0;
							this.REMAINING_SECONDS= 0;
						}
					}, MILLISECONDS_OF_A_SECOND);
				
				
			} */
		},

		watch: {
			observer()
			{
				
				const dateNow = new Date();
				const oldLayDateEnd = new Date(this.item.LytDateEnd);
				const newLayDateEnd = new Date(this.item.LytDateEnd);
				newLayDateEnd.setMinutes(newLayDateEnd.getMinutes() + this.item.CoolingTime);

				//aquí verificamos si ya se cumplio la hora para cambiarlo de estado a
				if(dateNow.getHours() == newLayDateEnd.getHours() && dateNow.getMinutes() == newLayDateEnd.getMinutes() && dateNow.getSeconds() == newLayDateEnd.getSeconds()){
					/* this.item.TypeCoolingStatus = 2;
					console.log('este es el que se va a actualizar', this.item);
					this.$emit('updateLayette', this.item); */
					//alert()
				}
				//fin
				if(newLayDateEnd.getTime() > dateNow.getTime())
				{
					this.updateCountdown(newLayDateEnd, dateNow);
				}

			}
		},

		created () {
			//aquí se crea el temporizador para que siempre este observando el tiempo//
			const newLayDateEnd = new Date(this.item.LytDateBegin);
			newLayDateEnd.setMinutes(newLayDateEnd.getMinutes() + this.item.CoolingTime);
			setInterval(() => {
				this.observer = new Date();
				//console.log('observer ', this.observer);
			}, this.MILLISECONDS_OF_A_SECOND);
			//fin de crear//


			const dateNow = new Date();
			const fecha = new Date(this.item.LytDateBegin);
			fecha.setMinutes(fecha.getMinutes() + this.item.CoolingTime);
			if (dateNow.getTime() < fecha.getTime()){
				console.log('ejeje');
				const MILLISECONDS_OF_A_SECOND = 1000;
				const MILLISECONDS_OF_A_MINUTE = MILLISECONDS_OF_A_SECOND * 60;
				const MILLISECONDS_OF_A_HOUR = MILLISECONDS_OF_A_MINUTE * 60;
				const MILLISECONDS_OF_A_DAY = MILLISECONDS_OF_A_HOUR * 24
				setInterval(() => {
					const DATE_TARGET = fecha				
					
					const NOW = new Date()
					const DURATION = DATE_TARGET - NOW;
					this.REMAINING_DAYS = Math.floor(DURATION / MILLISECONDS_OF_A_DAY);
					this.REMAINING_HOURS = Math.floor((DURATION % MILLISECONDS_OF_A_DAY) / MILLISECONDS_OF_A_HOUR);
					this.REMAINING_MINUTES = Math.floor((DURATION % MILLISECONDS_OF_A_HOUR) / MILLISECONDS_OF_A_MINUTE);
					this.REMAINING_SECONDS = Math.floor((DURATION % MILLISECONDS_OF_A_MINUTE) / MILLISECONDS_OF_A_SECOND);

					if(this.REMAINING_MINUTES < 0 && this.REMAINING_SECONDS < 0){
						return;
					}
				}, MILLISECONDS_OF_A_SECOND);
			}

			/* let fecha = new Date(this.item.LayDateBegin);
			fecha.setMinutes(fecha.getMinutes() + this.item.CoolingTime);
			
			const MILLISECONDS_OF_A_SECOND = 1000;
			const MILLISECONDS_OF_A_MINUTE = MILLISECONDS_OF_A_SECOND * 60;
			const MILLISECONDS_OF_A_HOUR = MILLISECONDS_OF_A_MINUTE * 60;
			const MILLISECONDS_OF_A_DAY = MILLISECONDS_OF_A_HOUR * 24
			setInterval(() => {
				const DATE_TARGET = fecha				
				
				const NOW = new Date()
				const DURATION = DATE_TARGET - NOW;
				this.REMAINING_DAYS = Math.floor(DURATION / MILLISECONDS_OF_A_DAY);
				this.REMAINING_HOURS = Math.floor((DURATION % MILLISECONDS_OF_A_DAY) / MILLISECONDS_OF_A_HOUR);
				this.REMAINING_MINUTES = Math.floor((DURATION % MILLISECONDS_OF_A_HOUR) / MILLISECONDS_OF_A_MINUTE);
				this.REMAINING_SECONDS = Math.floor((DURATION % MILLISECONDS_OF_A_MINUTE) / MILLISECONDS_OF_A_SECOND);

				if(this.REMAINING_MINUTES < 0 && this.REMAINING_SECONDS < 0){
					return;
				}
			}, MILLISECONDS_OF_A_SECOND); */
			
		},
	}
</script>