<template>
  


  <v-card
    color="#DFF0F8"
    width="180"
	height="220"
	class="my-1 ml-1"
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

		sendObservation(item)
		{
			this.observation = item;
			this.layette.CoolingStatus = 3;
			this.layette.LayObservation = this.observation;
			this.$emit('updateLayette', this.layette);
			this.$fun.alert('Canastilla recogida', 'success');
		},

		pickUpLayette()
		{
			
		},

		hideModal()
		{
			this.dialog = false;
		}
	},
  }
</script>