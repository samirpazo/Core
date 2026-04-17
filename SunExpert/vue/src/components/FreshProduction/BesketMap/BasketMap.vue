<template>
  <v-card
    color="#DFF0F8"
    width="auto"
	height="180"
	class="my-1 ml-1"
	v-if="layette"
  >
	<!-- max-width="400" 
	class="mx-auto"-->
    <v-card-title class="justify-center">
      <v-icon
        large
        left
      >
        mdi-domain
      </v-icon>
      <span>Canastilla {{layette.LytID}}</span>
    </v-card-title>

    <v-card-text class=text-center>
		<v-btn
			style="margin-top: -10px"
			class="mx-2"
			fab
			dark
			small
			:color="layette.TypeCoolingStatusColor"
		>
			<i :class="layette.TypeCoolingStatusIcon"></i>
		</v-btn>
    </v-card-text>

    <v-card-actions>
		<v-col style="margin-top: -10px">
			<v-row class="justify-center">
				<countdown @updateLayette="updateLayette($event)" :cooling="cooling" :item="layette" @changeCooling="changeCooling"></countdown>
			</v-row>
			<v-row class="justify-center">
				<v-btn
					depressed
					color="primary"
					small
					@click="pickUpLayette"
				>
					<i class="fas fa-truck-pickup"></i>
				</v-btn>
			</v-row>
		</v-col>
		
    </v-card-actions>

	<!-- <pick-up-observation :dialog="dialog" @hideModal="hideModal" @sendObservation="sendObservation($event)"></pick-up-observation> -->

  </v-card>


  <v-card
    color="#DFF0F8"
    width="180"
	height="180"
	class="my-1 ml-1"
	v-else
  >
    <v-card-title class="justify-center">
      <v-icon
        large
        left
      >
        mdi-domain
      </v-icon>
      <span>Canastilla Vacia</span>
    </v-card-title>

    <v-card-text class=text-center>
    </v-card-text>

    <v-card-actions>
		
    </v-card-actions>

  </v-card>


	

</template>

<script>
import Countdown from './Countdown.vue';
import PickUpObservation from './PickUpObservation.vue';
  export default {
  components: { Countdown, PickUpObservation },

	props: {
		layette: {
			type: Object,		
		},
	},

    data: () => ({
      cooling: true,
	  dialog: false,
	  observation: "",
    }),
	methods: {
		changeCooling()
		{
			this.cooling = false;
		},

		updateLayette(item)
		{
			this.$emit('updateLayette', item);
		},

		/* sendObservation(item)
		{
			this.observation = item;
			this.layette.CoolingStatus = 3;
			this.layette.LayObservation = this.observation;
			this.$emit('updateLayette', this.layette);
			this.$fun.alert('Canastilla recogida', 'success');
		}, */

		pickUpLayette()
		{
			this.$fun.alert('Seguro de recoger?', 'question')
			.then(resp => {
				if(resp.value){
					this.layette.CoolingStatus = 3;
					this.layette.LayObservation = this.observation;
					this.$emit('updateLayette', this.layette);
					this.$fun.alert('Canastilla recogida', 'success');
					//this.dialog = true;
					//este si sirve lo de abajo solo que lo comente para que no se actualice
					/* this.layette.CoolingStatus = 3;
					this.layette.observation = this.observation;
					this.$emit('updateLayette', this.layette); */
				}
			});
		},

		hideModal()
		{
			this.dialog = false;
		}
		/* updateCooling() {
			setInterval(() => {
				this.cooling = false;
			}, 1000);
		} */
	},
	created () {
		console.log("layetteeeeeeeeeeeeeeeeee",this.layette);
		/* console.log('ddd', this.layette); */
		/* setInterval(() => {
				this.cooling = false;
			}, 6000); */
	},
  }
</script>