<template>
    <div>
      <v-row>
        <v-col lg="12" md="12" sm="12">
          <Analysis @rowSelected="rowSelected($event)"></Analysis>
        </v-col>
  
        <v-col lg="12" md="12" sm="12">
          <AnalysisDetail :RmnID="RmnID" :groupAnalysis="parentID"></AnalysisDetail>
        </v-col>
      </v-row>
    </div>
  </template>
  
  <script>
  import Analysis from "@/views/TechnicalAssistance/RawMaterialAnalysis/Analysis/Analysis";
  import AnalysisDetail from "@/views/TechnicalAssistance/RawMaterialAnalysis/Analysis/AnalysisDetail";
  
  export default {
    components: { Analysis, AnalysisDetail},
    data(){
      return {
        parentID: 0,
        RmnID: 0,
      };
    },
    methods: {
      rowSelected(rows) {
        if (rows.length > 0) {
          this.RmnID = rows[0].RmnID;
          this.parentID = Number(rows[0].RmnTypeAnalysisGroup);
        }
      },
    },
  };
  </script>
  