<template>
  <s-crud @returnObject='refresh($event)'
    no-border
    title="Asignación de Artículos a Cultivos"
    :config="this.config"
    @save="saveDed($event)"
    add
    @clearForm="clearForm()"
    edit
    restore
    @rowSelected="rowSelected($event)" 
    remove
    :filter="filter"
   
  >
  <!-- FILTRAR POR CULTIVO EN LA VISTA GENERAL -->
    <template v-slot:filter>
      <v-col>
        <v-row justify="center">
          <v-col lg="3" >
            <s-select-definition clearable v-model="filter.Cultive" :def="1173" label="Cultivo"> 
            </s-select-definition>
          </v-col>
        </v-row>
      </v-col>
    </template>
  <!-- FIN DEL FILTRO POR CULTIVO -->

  
    <template scope="props">
      <v-container style="padding-top:0px;" v-if="props.item != null" class="pb-0">
        
        <v-row>
          <v-col lg="4" v-if=isEditable>
              <s-toolbar color="" label="Nuevo Item" :add=isEditable :edit=isEditable :remove=isEditable 
              @add=add() @edit=edit() @removed=removeItem() @save=add() @clear=clearForm() :clear=isEditable 
              />  
              
              <v-card rounded="" class="elevation-0" >
                <v-col style="padding-bottom:24px;">
                  <v-row justify="center">
                    <v-col class="s-col-form" lg="12">
                      <s-text v-if="Type == 3" :maxlength="100" autofocus label="Descripción" ref="DerDescription" v-model="item.DerDescription"/>
                      <s-article-search v-else :readonly=editItem  v-model="article" />
                      
                    </v-col>
                  </v-row>      
                </v-col>
              </v-card>
            </v-col>
            
              <template>
                <v-container>
                  
                  <v-row justify="center">
                      <v-col cols="12" class="s-col-form" md="3">
                        <s-select-definition label="Cultivo" :def="1173" v-model="props.item.Cultive"></s-select-definition>
                      </v-col>
                      <!-- <v-col cols="12" class="s-col-form" md="3">
                        <s-article-search label="Nombre del Artículo"></s-article-search>
                      </v-col> -->
                      <v-col cols="12" class="s-col-form" md="3">
            <s-select-definition v-model="props.item.DedStatus" :def="1152" label="Estado"></s-select-definition>
          </v-col>
                    </v-row>
                    <v-row>
                    <v-col>
                      <s-toolbar remove color="primary" add dark  label="Asignación"></s-toolbar>
                    </v-col>
                    <v-col>
                      <s-toolbar remove color="primary" add dark   label="Asignación"></s-toolbar>
                    </v-col>
                    
                  </v-row>
                </v-container>
              </template>

           <v-row>
             <!-- articulos -->
             <v-col :lg='!isEditable?12:8' cols="12" class="s-col-form" md="6">
              <s-toolbar label="Detalle de Artículos" ></s-toolbar>  
                  <v-card rounded="" class="elevation-0"  >       
                    <v-col style="padding:0px" >                     
                      <v-data-table mobile-breakpoint="0"
                      item-key="DerNumLine"
                      dense
                      :items="items"
                      :height='!isEditable?"290": $vuetify.breakpoint.xs?"auto":"272"'
                      :headers="headersDetail"
                      class="elevation-0" 
                      v-model="selected"
                      :items-per-page="-1"
                      @click:row="rowClick"
                    >
                    </v-data-table>
                    
                    </v-col>        
                  </v-card>
                  
            </v-col>

            <!-- asignacion -->
            <v-col :lg='!isEditable?12:8' cols="12" class="s-col-form" md="6">
              <s-toolbar label="Asignación de Artículos" ></s-toolbar>  
                  <v-card rounded="" class="elevation-0"  >       
                    <v-col style="padding:0px" >                     
                      <v-data-table mobile-breakpoint="0"
                      item-key="DerNumLine"
                      dense
                      :items="items"
                      :height='!isEditable?"290": $vuetify.breakpoint.xs?"auto":"272"'
                      :headers="headersDetail"
                      class="elevation-0" 
                      v-model="selected"
                      :items-per-page="-1"
                      @click:row="rowClick"
                    >
                    </v-data-table>
                    
                    </v-col>
                  </v-card>                 
            </v-col>
           </v-row>          
         
        </v-row>
      </v-container>
    </template>
    <template v-slot:SecStatus="{ row }">
        <v-chip style="margin:0px" x-small :color="row.SecStatus == 1 ? 'success' : 'error'">
            {{ row.SecStatus == 1 ? "Activo" : "Inactivo" }}
        </v-chip>
      </template> 
      <template v-slot:DedStatus="{ row }">
        <v-chip style="margin:0px" x-small :color="row.DedStatus == 1 ? 'success' : 'error'">
            {{ row.DedStatus == 1 ? "Activo" : "Inactivo" }}
        </v-chip>
      </template>
  </s-crud>
</template>

<script>
import _sDefinitionDetail from "@/services/General/DefinitionDetailService";
import SSelectDefinition from '../../../components/Utils/SSelectDefinition.vue';
import SText from '../../../components/Utils/SText.vue';
import sArticleSearch from "@/components/Utils/Logistics/SArticleSearch";
export default {
  components: { SSelectDefinition, SText ,sArticleSearch},
  
  props: {
    defID: 0,
   
    defDescription: "",
  },
  data: () => ({
    dedValue:0,
      config: {
      title: "Definiciones Detalles",
      service: _sDefinitionDetail,
      model: {
        
        DedID: "ID",
        DefID: "int",
        DedDescription: "string",
        DedAbbreviation: "string",
        DedHelper: "string",
        DedValue: "int",
        SecStatus: "status",
      },
      headers: [
          {
            //
          text: "ID",
          value: "DedID",
          width: "5%",
          align: "end",
          sorteable: true,
        },
        {
          text: "Descripción del Artículo",
          value: "DerDescription", 
          width: "55%",
          sorteable: true,
        },
        
        {
          text: "Cultivo",
          value: "Cultive", 
          width: "15%",
          sorteable: true,
        },
        
        {
          text: "Estado",
          value: "SecStatus",
          width: "15%",
          align: "center",
          sorteable: false,
        },
        
      ],
    },
  }),

  computed: {
   
    filter() {
      return { DefID: 1073, SecStatus: 0 };
    },
  },
  methods: {
 rowSelected(items) {
      if (items.length > 0) this.dedValue = items[0].DedValue;
      console.log(items);
      this.$emit("rowSelected", items);
  },

    refresh(item){
      this.$emit('refresh',item);
    },
    clearForm() {
      this.$refs.DedDescription.focus();
    },
    saveDed(item) {
       item.DefID = "1073";
        item.UsrCreateID=0;
        if (item.DedDescription.length == 0) {
        this.$fun.alert("Registre descripción de valor", "warning");
        return;
      }
      item.save();       
    },
  },
};
</script>

