<template>
  
    <s-crud @returnObject='refresh($event)'
    no-border
    title="Turnos"
    :config="configTurnos"
    @save="save($event)"
    add
    @clearForm="clearForm()"
    @rowSelected="rowSelected($event)"
    remove    
    :filter="filter"
    search-input  
    ref="crud"
    >
      <template v-slot:filter>
      <v-col>
        <v-row justify="center">
          <v-col lg="8" >
            <s-select-definition clearable v-model="filter.TypeArea" :def="1281" label="Area"> 
            </s-select-definition>
          </v-col>
        </v-row>
      </v-col>
    </template>

   <template scope="props">
        <!--  <v-container class="pb-0"> -->
          
      <v-card-text class="pa-0" >
        <v-row justify="left">

             <v-col cols="6" class="s-col-form">
                <s-text v-model="props.item.TrnDescription" label="Descripción" > </s-text> 
              </v-col> 
               <v-col cols="5" class="s-col-form">
                <s-text v-model="props.item.TnrObservation" label="Observación" > </s-text> 
              </v-col>

              <v-col cols="12" class="s-col-form" sm="3" md="3" lg="11">
            <s-select-definition v-model="props.item.TypeArea" label="Area" :def="1281"></s-select-definition>
          </v-col>

               </v-row> 
        <v-row>
          <v-col cols="12" sm="6" lg="12">
            <v-card elevation="0" class="px-0 ma-0" tile>
              <v-card-title class="primary--text pt-2">Hora de Inicio</v-card-title>
              <v-card-text>
                <v-row>
                  <v-col cols="8" lg="6" class="s-col-form">
                    <s-date
                      label="Fecha y Hora"
                      nullable
                      v-model="props.item.TnrDateBegin"
                      type="datetime"
                    />
                  </v-col>
                  </v-row>
              </v-card-text>
            </v-card>
          </v-col>
         </v-row>
      </v-card-text>  


          </template>
           <template v-slot:TrnStatus="{ row }">
        <v-chip style="margin:0px" x-small :color="row.TrnStatus == 1 ? 'success' : 'error'">
          {{ row.TrnStatus == 1 ? "Vigente" : "Finalizado" }}
        </v-chip>
      </template>

     <template v-slot:Estado="{ row }">
        <v-chip style="margin:0px" x-small :color="row.Estado == 'Finalizado' ? 'error' : 'success'">
            {{ row.Estado}}
        </v-chip>
      </template> 
      <template v-slot:Buttom="{ row }">
                <v-btn icon color="primary" v-if="row.Buttom == 1"   @click="finish">
                    <v-icon>
                    far fa-window-close
                    </v-icon>
                    </v-btn>
                    <div v-else>

                    </div>
            </template>
     </s-crud>

</template>


<script>
import _sVarietyService from "@/services/FreshProduction/PrfTurnService";
export default {
  name: "RequirementServiceTurn",
  components: {  },
  props: {
    typeArea:{ type: Number, default: 0 },
       parentID: { type: Number, default: 0 },
    addNoFunction: { type: Boolean, default: false },
  },

  data() {
    return {
      trnID:0,
      dialogEdit: false,
       trnID: 0,  
       itemsSelect: [],
       itemsFarm: [], 
       filter: { TypeArea: 0},  
     };     
  },

  computed: {
   
    configTurnos() {
      return {
        model: {
          //RETORNAR PROPIEDAD COMPUTADA
          TrnID: "ID",
          TrnObservation: "string",         
          DedDescription: "string", 
          Estado: "string",
          TrnStatus: "status",
          Buttom: "int",
          
          //
          }, 
        service: _sVarietyService,
        headers:  this.$fun.getSecurity().IsLevelAdmin  
          ? [
              //Vista de tabla para admin
              { text: "ID", value: "TrnID", sortable: false },
              { text: "Area", value: "DedDescription", sortable: false },
              { text: "Hora Inicio", value: "TnrDateBegin", sortable: false }, 
              { text: "Hora Fin", value: "TrnDateEnd", sortable: false },  
               { text: "Estado", value: "TrnStatus", sortable: false }, 
                { text: "Finalizar", value: "Buttom", sortable: false },        
            ]
          : [ 
                // CABECERA EN CASO NO SE LOGEE COMO ADMIN            
            { text: "ID", value: "TrnID", sortable: false },
            { text: "Area", value: "DedDescription", sortable: false },
             { text: "Hora Inicio", value: "TnrDateBegin", sortable: false }, 
             { text: "Hora Fin", value: "TrnDateEnd", sortable: false },  
              { text: "Estado", value: "TrnStatus", sortable: false }, 
               { text: "Finalizar", value: "Buttom", sortable: false },         
            ],
      };
    }, 
    
    isAdmin() {
      this.$fun.getSecurity().IsLevelAdmin;
         },  
  },
  

  methods: {

 Initialize() {
   //DedID: this.DedID -- base de datos: campo actual
       this.filter = {TypeArea: this.typeArea};
     
    },
    finish(){
      this.itemsSelect.TrnStatus=2;
      this.itemsSelect.TrnDateEnd=new Date();
      this.itemsSelect.UsrUpdateID= this.$fun.getUserID();
      this.itemsSelect.SecStatus=1;
      _sVarietyService.save(this.itemsSelect, this.$fun.getUserID())
      .then((resp) => {
        if(resp.status ==200){
          this.$fun.alert("Guardado correctamente","success");
        }
      })
    },


    edit(item) {
      this.dialogEdit = true;
    
    },

    rowSelected(rows) {
      if (rows.length > 0) {
      this.trnID = rows[0].TrnID;
      this.$emit("rowSelected",  rows[0]); 
       this.itemsSelect=rows[0];
      }
    },

    save(item) {  

        _sVarietyService
        .turnexist(this.$fun.getUserID(), item.TypeArea)
        .then((r) => {
          this.itemsFarm = r.data;
          if (this.itemsFarm.length > 0) 
         this.$fun.alert("Ya hay un turno vigente para el area seleccionada","warning")
          else{
        item.SecStatus=1
        item.TrnStatus=1
        item.save(); 
          }
       
        });

           
      
    },    
  },
  watch: {
    // este DedID es el que esta en variety, vista general en DedID  ="dedID"
    typeArea(){   
        
      this.Initialize();    
      },
  },
   created() {
    this.filter = { TypeArea: 0 };
  },
};
</script>
