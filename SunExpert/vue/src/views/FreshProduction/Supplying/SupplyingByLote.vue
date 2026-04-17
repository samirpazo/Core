<template>
  <div style="padding-top: 10px">
    <v-card>
      <v-row>
        <v-col>
          <v-data-table
            dense
            :items="itemsDetailPallet"
            :headers="headerSupplying"
            height="auto"
            v-model="selected">
            <template v-slot:item.Actions="{ item }">
              <v-row>
                <v-col>
                  <v-btn
                    @click="addSupplyintDetail(item)"
                    dark
                    outlined
                    color="blue accent-3"
                    small
                    >Abastecer</v-btn>
                </v-col>
              </v-row>
            </template>
          </v-data-table>
        </v-col>
      </v-row>
      <!-- <v-row>
        <v-col>
          <s-toolbar
            color="blue accent-2"
            dark
            label="Lotes abastecidos"
          ></s-toolbar>
          <v-data-table
            dense
            :items="itemsDetailPalletDelete"
            :headers="headerSupplyingDelete"
            v-model="selectedDelete"
          >
            <template v-slot:item.Actions="{ item }">
              <v-row>
                <v-col>
                  <v-btn
                    @click="deleteSupplyintDetail(item)"
                    dark
                    outlined
                    color="blue accent-3"
                    small>
                    <v-icon style="font-size: 16px !important">
                      mdi-minus-circle-outline
                    </v-icon>
                  </v-btn>
                </v-col>
              </v-row>
            </template>
          </v-data-table>
        </v-col>
      </v-row> -->
    </v-card>
  </div>
</template>
<script>
import _sSupplying from "@/services/FreshProduction/SupplyingService";
import _sSupplyingDetail from "@/services/FreshProduction/SupplyingDetailService";

export default {
  components: {},
  props: {
    LlpID: { type: Number,default: 0},
    TypeDestiny2 : {type : Number, default :0},
    SppIDHeader: { type:Number, default:0}
  },

  data: () => ({
    SppIDLocal:null,
    itemsDetailPallet: [],
    itemsDetailPalletDelete : [],
    selected: [],
    selectedDelete : [],
    headerSupplying: [
      { text: "Acciones", value: "Actions", width: 100 },
      // { text: "ID", value: "LppID", width: 50 },
      { text: "Cod Lote", value: "RcfID", width: 100 },
      { text: "Tipo calibre", value: "TypeCaliberName", width: 100 },
      { text: "Tipo cultivo", value: "TypeCropName", width: 200 },
      { text: "Cultivo", value: "TypeCultiveName", width: 200 },
      { text: "Cant. Cajas", value: "SpdQuantityJaba", width: 100 },
      { text: "Variedad", value: "VrtDescription" },
    ],
    headerSupplyingDelete: [
      { text: "Cod Lote", value: "RcfID", width: 100 },
      { text: "Tipo calibre", value: "TypeCaliberName", width: 200 },
      { text: "Tipo cultivo", value: "TypeCropName", width: 200 },
      { text: "Cultivo", value: "TypeCultiveName", width: 200 },
      { text: "Cant. Cajas", value: "SpdQuantityJaba", width: 100 },
      { text: "Variedad", value: "VrtDescription" },
      { text: "Acciones", value: "Actions", width: 100 },
    ],
    filter: {},
    config: {},
  }),
  methods: {
    
    getDataByLote() {

      _sSupplyingDetail
        .getSupplyingByLote(this.$fun.getUserID(), this.LlpID)
        .then((r) => {
          console.log('todos mis detalles', r.data)
          this.itemsDetailPallet = r.data;
        });
    },

    addSupplyintDetail(item) {

      item.SppID = this.SppIDLocal;
      let items = []
      items.push(item)
      var DataSupplying = {}
      DataSupplying.TypeDestiny=this.TypeDestiny2;
      DataSupplying.LlpID = this.LlpID;
      DataSupplying.SppID = this.SppIDLocal;
      DataSupplying.SppState = 2;
      DataSupplying.SppQuantityJaba = 0;
      DataSupplying.UsrCreateID = this.$fun.getUserID();
      DataSupplying.DataSupplyingDetail = items

      items.forEach((element)=>{
        element.UsrCreateID=this.$fun.getUserID()
      });

      console.log('Datos generales a guardar', DataSupplying);
  
      _sSupplying.save(DataSupplying, this.$fun.getUserID())
      .then((r)=>{
        if(r.status==200){
          //id abastecim cab
          this.SppIDLocal = r.data.SppID;
          this.$fun.alert('Datos registrados correctamente','success')
          this.getDataByLote();
          // this.SupplyingDetailRemove()
        }
      });
    },

    // SupplyingDetailRemove () {
    //   let newDetailPallet = this.itemsDetailPallet.filter((state)=>{
    //     return state.LlpState = 3
    //   })
    //   this.itemsDetailPalletDelete = newDetailPallet;
    //   console.log('datos que han sido abastecidos',newDetailPallet)
    // },
  },

  created() {
    //NECESITAS SABER SI ESE LOTE YA TIENE CAB ABSTECIMIENTO
    this.getDataByLote();
    console.log("el dato que paso es ", this.LlpID);
    this.SppIDLocal=this.SppIDHeader;
    console.log("el id que paso es ", this.SppIDHeader)
  },

};
</script>