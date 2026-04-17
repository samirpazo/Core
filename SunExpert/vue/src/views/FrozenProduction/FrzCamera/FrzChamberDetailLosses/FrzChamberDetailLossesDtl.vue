<template>
    <div>
      <s-crud 
        title="Detalle de Mermas" 
        :filter="filter" height="150"
        @rowSelected="rowSelected($event)"
        :config="configCertificate" 
       
        ref="scrudcertification"
      >
      
        <template v-slot:PalletGroupID="{ row }">
          <v-chip small :style="[{backgroundColor: genColor()}]">
            {{ row.PalletGroupID }}
          </v-chip>
        </template>
      </s-crud>
    </div>
  </template>
<script>

  import _sFrzChamberDetailLosseService from "@/services/FrozenProduction/FrzChamberDetailLosseDtlService.js";
 
  
  export default {
    components: {},
    props: {
      parentID: { type: Number, default: 0 },
      farmLotID: { type: Number, default: 0},
    },
  
    data: () => ({
      filter: {},
      configCertificate: {
        model: {
            // CplID: "int",
            PacID: "int",
            CplID: "ID",
            PalletGroupID: "",
        },
        service: _sFrzChamberDetailLosseService,
        headers: [
          { text: "ID", value: "CplID" },
          { text: "Pallet Ticket", value: "PalletGroupID", width: 100 },
          { text: "Observación", value: "Observations" },
          { text: "Cajas descarte", value: "NumberBoxesLosses" },
          { text: "Peso descarte", value: "WeightNetBoxesLosses" },
          { text: "Hora descarte", value: "HourBegin" },
        ],
      },

    }),
    methods: {
      rowSelected(rows) {
        if (rows.length > 0) {
          this.itemSelected = rows;
        }
      },
  
      Initialize() {
        this.filter = { PacID: this.farmLotID };
      },
      genColor(){
        let rojo = Math.floor(Math.random() * 256)
        let verde = Math.floor(Math.random() * 256)
        let azul = Math.floor(Math.random() * 256)

        return `rgb(${rojo}, ${verde}, ${azul})`
      }
    },
    watch: {
   
      parentID() {
        this.Initialize();
      },
      farmLotID() {
        this.Initialize();
      },
      
    },
    created() {
      this.filter = { PacID: this.parentID };
      
    },
  };
  </script>
  