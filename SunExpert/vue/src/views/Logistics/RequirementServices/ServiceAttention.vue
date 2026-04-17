<template>
  <div>
    <div  v-if=dialogLoad>
    <v-dialog
      v-model="dialogLoad"
 persistent
      transition="dialog-bottom-transition"
    >
      <order-purchase-edit @onClose=onClose()  :typeOrder=3 :order=order></order-purchase-edit>
    </v-dialog>
</div>
    <v-row>
      <v-col
        ><s-crud @rowSelected=rowSelected($event)
          :single-row="false"
          :filter="filterRequirement"
          title="Atención de Requerimientos de Servicios"
          remove
          excel ref="crudAttention"
          pdf
          :config="config"
          height="350"
          load
          @load="showDialog()" 
        >
          <template v-slot:filter>
              <v-col style="">
                <v-row justify="center">
                  <v-col lg="3">
                    <s-select-area
                      v-model="filterRequirement.AreID"
                      label="Área"
                    >
                    </s-select-area
                  ></v-col>
         
                  <v-col lg="2">
                    <s-date
                      v-model="filterRequirement.BeginDate" clearable
                      label="Fecha Inicio"
                    ></s-date
                  ></v-col>
                  <v-col lg="2">
                    <s-date clearable
                      v-model="filterRequirement.EndDate"
                      label="Fecha Fin"
                    ></s-date
                  ></v-col>
                </v-row>
              </v-col> </template></s-crud></v-col
    ></v-row>
  </div>
</template>
</s-crud></v-col> </v-row>
 </div>
</template>
<script>
import SContactSupplier from '../../../components/Utils/Logistics/SContactSupplier.vue';
import SSupplier from '../../../components/Utils/Logistics/SSupplier.vue';
import _sRequirementDetail from "../../../services/Logistics/RequirementDetailService";
import _sRequirement from "../../../services/Logistics/RequirementService";
import OrderPurchaseEdit from '../OrderPurchase/OrderPurchaseEdit.vue';
export default {
  name: "RequirementService",
  components: {SSupplier,SContactSupplier, OrderPurchaseEdit},
  props: {},

  data:()=> ({TaxCode:null,selectedSAP:[],order:{TypeOrder:3,detail:[]},
    itemsConcept:[],itemsAccount:[],AcoID:null,ConID:null,ConName:null,
     SupID:'',Supplier:null,itemsSAP:[],
    dialogLoad: false,
    filterRequirement: { BeginDate: null, EndDate: null },

    config: {
     
      model: {
        DerID: "ID",
        ReqAuthorizationDate: "datetime",
        ReqDate: "datetime",
      },
      service: _sRequirementDetail,
      headers: [
        {text: "N° Requerimiento", value: "ReqDocumentNumber", width:150,sortable: false, },
        { text: "Linea", value: "DerNumLine", sortable: false },
        { text: "Solicitud", value: "ReqDate", sortable: false,width:125 },
        { text: "Autorización", value: "ReqAuthorizationDate",sortable: false,width:125 },
        { text: "Descripción", value: "DerDescription", sortable: false ,width:600},
      
        { text: "Tipo Costo", value: "TypeCostName", sortable: false ,width:100},
          { text: "Centro de Costo", value: "CceName", sortable: false,width:250 },
        { text: "Linea Negocio", value: "BslName", sortable: false,width:250 },
        { text: "Proyecto", value: "PrjName", sortable: false ,width:250},
        { text: "Comentario", value: "ReqObservation", sortable: false,width:300},
      ],
    },
  }),
  methods: {
        rowSelected(items){
      this.items=items;

    },
    onClose(){this.dialogLoad=false; this.$refs.crudAttention.refresh();},
    onSave(){},
    showDialog(){
        if(this.items.length>0){
     
      this.itemsSAP=[];
    
  this.itemsSAP=this.items;
   this.order.detail=this.itemsSAP;
      for(let i= 0;i<this.order.detail.length;i++){
        this.order.detail[i].OddDescription=this.order.detail[i].DerDescription;
        this.order.detail[i].OddObservation=this.order.detail[i].DerObservation;
        this.order.detail[i].OddQuantity=1;
        this.order.detail[i].Line=i+1;
         this.order.detail[i].AcoName='0';
      }    
   

   this.dialogLoad=true;
}else this.$fun.alert('No ha seleccionado ningún registro','warning');
    },
     rowClick: function (item, row) {
      this.selectedSAP = [item];
    },
    saveAccount(item){ 
   
if (this.AcoID!=null){
 let edit=    this.itemsSAP.find(x=>x.Line==item.Line);
 let indexEdit= this.itemsSAP.indexOf(item);
 edit.AcoName=this.AcoID.CsaDescription;

this.itemsSAP.splice(indexEdit,1,edit);

}
    },
   
  },
  created() {
    this.filterRequirement.BeginDate = this.$moment().format("YYYY-MM-DD");
    this.filterRequirement.EndDate = this.$moment().format("YYYY-MM-DD");
      this.filterRequirement.TypeRequirement=3;
  },
 
};
</script>
