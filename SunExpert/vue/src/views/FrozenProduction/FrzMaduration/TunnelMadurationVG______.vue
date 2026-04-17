<template>
  <div>
    <v-row>
      <v-col lg="12">
        <tunnel-maduration :isAdmin="true"  @rowSelected="rowSelected($event)"  :height="100">></tunnel-maduration>  
           
      </v-col>
     
    </v-row>
  </div>
</template>

<script>

import TunnelMaduration from '../FrzTunnel/FrzTunnel.vue';

export default {
  components: {
        TunnelMaduration       
  },

   data() {
    return {
      parentID: 0,
      ftmID:0,
     
    };
  },

  methods: {
    rowSelected(rows) {
     this.ftmID=rows[0].FtmID;
         },
   
  },
};
</script>
