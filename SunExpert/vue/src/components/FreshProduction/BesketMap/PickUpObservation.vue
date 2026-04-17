<template>
  <div class="text-center">
    <v-dialog
      v-model="dialog"
      width="500"
    >

      <v-card>
        <s-toolbar  
            color="primary" 
            save
            @save="sendObservation"
            dark
            close
            @close="close"
            label="Fechas"
        >
        </s-toolbar>

        <v-card-text>
           <v-container>
            <v-row>
              <v-col cols="12" class="s-col-form" sm="12" md="12"> 
                <s-textarea v-model="observation" label="Observación"></s-textarea>
              </v-col>
          </v-row>
         </v-container>
        </v-card-text>

        <v-divider></v-divider>
        
      </v-card>
    </v-dialog>
  </div>
</template>


<script>
import sTextarea from '../../Utils/sTextarea.vue';
  export default {
  components: { sTextarea },

	  props: {
		  dialog: {
			  type: Boolean,
			  default: false
		  },
	  },

	  watch: {
		  /* dialog() {
			  this.dialog = true;
		  }, */
	  },

	  methods: {
      close()
      {
        this.hideModal();
      },

		  hideModal() {
			  this.$emit('hideModal');
		  },

      sendObservation()
      {
        this.$emit('sendObservation', this.observation);
      }
	  },

    data () {
      return {
        observation: ""
      }
    },
  }
</script>