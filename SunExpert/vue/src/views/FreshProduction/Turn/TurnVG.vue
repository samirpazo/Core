<template>
  <div>
    <v-row>
      <v-col lg="6">
       <turn :isAdmin="true"  @rowSelected="rowSelected($event)" :height="200"> >
        </turn>
      </v-col > 
         <v-col lg="6">
        <turn-detail :TrnID1="trnID" :TrnState="trnState" :tArea="TArea" :isAdmin="true" :height="200"></turn-detail>
      </v-col>  
    </v-row>
  </div>
</template>

<script>
import Turn from './Turn.vue';
import TurnDetail from './TurnDetail.vue';

export default {
  components: {
        Turn,
    TurnDetail
    },

   data() {
    return {
      parentID: 0,
      trnID:0, 
      trnState:0, 
      TArea:0,    
    };
  },
  methods: {
   /* rowSelected(row) {
     this.trnID=row; 
    },*/
     rowSelected(rows) {
     console.log(rows);
     this.trnID=rows.TrnID; 
      this.trnState=rows.TrnStatus;
      this.TArea=rows.TypeArea;
    },
  },
};
</script>
