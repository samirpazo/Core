<template>
  <div>
    <v-row>
      <v-col lg="12">
        <farm-lot
          :isAdmin="true"
          v-on:rowSelectFarmLot="getFarmLotID"
          @rowSelected="rowSelected($event)"
        ></farm-lot>
      </v-col>
      <v-col v-if="farmLotID != 0" lg="12">
        <certification
          :farmLotID="farmLotID"
          :typeCrop="typeCrop"
          :lots="lots"
          :height="200"
          :isAdmin="true"
        ></certification>
      </v-col>
    </v-row>
  </div>
</template>
<script>
import FarmLot from "@/views/TechnicalAssistance/Certification/FarmLot";
import Certification from "@/views/TechnicalAssistance/Certification/Certification";
/* import Producer from "@/views/TechnicalAssistance/Certification/Producer"; */

export default {
  components: { FarmLot, Certification },
  data() {
    return {
      typeCrop: null,
      parentID: 0,
      FltID: 0,
      farmLotID: 0,
      lots: [],
    };
  },
  methods: {
    rowSelected(rows) {
      this.parentID = rows[0].FltID;
    },
    getFarmLotID(farmLotID, typeCrop) {
      console.log("aqui", farmLotID, typeCrop);

      this.farmLotID = farmLotID;
      this.typeCrop = typeCrop;
    },
  },
};
</script>
