<template>
  
    <s-crud 
    title="Trabajadores por turno"
    :config="configVariedades"
    remove   
    :filter="filter"
    search-input  
    ref="crud"
    >
    
   <template v-slot:filter>
      <v-col lg="12">
     <s-select-activity-area 
     label="Actividad" 
     return-object 
     :typeArea="tArea" 
     v-model="ObjectItem"
     @select="documentFocus"
      ></s-select-activity-area>
     </v-col>
     <v-col lg="12">
        <s-text v-model="Dni" label="DNI." @keyupEnter="save" ref="textdni"  ></s-text> 
     </v-col>
    
   </template>
     <template v-slot:Estado="{ row }">
        <v-chip style="margin:0px" x-small :color="row.Estado == 'Inactivo' ? 'error' : 'success'">
            {{ row.Estado}}
        </v-chip>
      </template> 
       <template v-slot:Print="{ row }">
       <v-btn> <i class=''>mdi-printer </i></v-btn>
       
      </template> 
     </s-crud>

</template>


<script>
import _service from "@/services/FreshProduction/PrfAssignTurnWorKerDetailService";
import SText from '../../../components/Utils/SText.vue';
import SSelectActivityArea from '../../../components/FreshProduction/Turn/sSelectActivityArea.vue';


export default {
  name: "RequirementServiceDetailTurn",
  components: {SText, SSelectActivityArea  },
  props: {
    Dni:{ type: String, default: "" },
    Aux:{ type: String, default: "" },
    TrnID1:{ type: Number, default: 0 },
    TrnState:{ type: Number, default: 0 },
    tArea:{ type: Number, default: 0 },
    parentID: { type: Number, default: 0 },
    addNoFunction: { type: Boolean, default: false },
  },

  data() {
    return {
      dialogEdit: false,   
      filter:{},
      ObjectItem:{}, 
       parameterqr: [], 
       Separadorqr:",",
       assign: {
        TrnID: 0,
        AtaID:0,
        WkrID: "",
        AgtStatus: 0,
        SecStatus:0,
        UsrCreateID:0,
        UsrUpdateID:0,
      },

     };     
  },

  computed: {
   
    configVariedades() {
      return {
        model: {
          //RETORNAR PROPIEDAD COMPUTADA
          AgdID: "ID",
          TrnID: "int",         
          WkrID: "int", 
           PrsDocumentNumber: "string",
              WkrName: "string",
              Print:''
              //falta status
          //
          }, 
        service: _service,
        headers:  this.$fun.getSecurity().IsLevelAdmin  
          ? [
              //Vista de tabla para admin
              { text: "ID", value: "AgdID", sortable: false },
              { text: "ID. Trabajador", value: "WkrID", sortable: false },
              { text: "DOC.Identidad", value: "PrsDocumentNumber", sortable: false }, 
              { text: "Persona", value: "WkrName", sortable: false }, 
               { text: "Actividad", value: "AtaDescription", sortable: false },  
                { text: "Print", value: "Print", sortable: false },             
            ]
          : [ 
                // CABECERA EN CASO NO SE LOGEE COMO ADMIN            
            { text: "ID", value: "AgdID", sortable: false },
              { text: "ID. Trabajador", value: "WkrID", sortable: false },
              { text: "DOC.Identidad", value: "PrsDocumentNumber", sortable: false }, 
              { text: "Persona", value: "WkrName", sortable: false }, 
               { text: "Actividad", value: "AtaDescription", sortable: false },   
                 { text: "Print", value: "Print", sortable: false },                       
            ],
      };
    }, 
    
    isAdmin() {
      this.$fun.getSecurity().IsLevelAdmin;
         },  
  },
  

  methods: {
     documentFocus() {
      this.$refs.textdni.focus();
    },

 Initialize() {
 
   //DedID: this.DedID -- base de datos: campo actual
   this.filter = {TrnID: this.TrnID1};
      _service
        .codigoQR(this.$fun.getUserID())
        .then((r) => {
          this.parameterqr = r.data;
          if (this.parameterqr.length > 0) 
          {
            this.Separadorqr=this.parameterqr[0].PrmValue;
          }
        
         else{
         }
       
        });

    },


    edit(item) {
      this.dialogEdit = true;
    
    },
    refresh() {
      //this.assign = [];
      this.Dni = "";
      this.Aux = "";
      this.$refs.crud.refresh();
    },

    rowSelected(rows) {
      if (rows.length > 0) {
        this.$emit("rowSelected", rows);   
       }
    },

    save() {

    if (this.TrnState==1)
    {
     this.assign.TrnID=this.TrnID1;
     this.Aux=this.Dni.split(this.Separadorqr,1)[0];
     this.assign.WkrID=this.Aux.slice(1,this.Aux.length);
     this.assign.AgtStatus=1;
     this.assign.AtaID=this.ObjectItem.AtaID;
     this.assign.UsrCreateID=this.$fun.getUserID();
     this.assign.UsrUpdateID=this.$fun.getUserID();
     this.assign.SecStatus=1;
     console.log(this.assign);
     if(this.assign.WkrID.length>0)
     {
    _service.save(this.assign,this.$fun.getUserID()).then((res) => {
            this.refresh();
            this.$fun.alert("Guardado Correctamente", "success");
            if (value == 0) {
              this.$emit("removed");
            }
          });     
    }
    else{
       this.$fun.alert("Debe ingresar un trabajador", "warning");
    }
    }
    else{
      this.$fun.alert("El turno seleccionado no se encuentra vigente", "warning");
    }
    }


  },


  watch: {
    // este DedID es el que esta en variety, vista general en DedID  ="dedID"
    TrnID1(){ 
       this.Initialize();    
      },
      tArea(){ 
          },
  },
   created() {
    this.filter = { TrnID: 0 };
      
  },
};
</script>
