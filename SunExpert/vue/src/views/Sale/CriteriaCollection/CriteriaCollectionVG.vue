<template>
  <div>
    <v-row>
    <v-col lg="12">
        <criteria-collection :isAdmin="true"  @rowSelected="rowSelected($event)" :height="200">></criteria-collection>       
      </v-col>
    </v-row>
  </div>
</template>

<script>
import criteriaCollection from './CriteriaCollection.vue';

export default {
  components: {      
    criteriaCollection
    },

   data() {
    return {
      parentID: 0,
      craID:0, 
      craState:0,     
    };
  },
  methods: {
 
  },
};
</script>
