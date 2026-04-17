<template>
    <s-crud
        title="Categorías"
        :config="configVariedades"
        @save="save($event)"
        edit
        add
        remove
        :filter="filter"
        search-input
        ref="crud"
    >
        <template slot-scope="props">
            <v-row justify="center">
                <v-col cols="12" class="s-col-form" lg="5">
                    <s-text label="Nombre de la Categoría" v-model="props.item.ArcDescription">              
                    </s-text>          
                </v-col>                
                <v-col cols="12" class="s-col-form" lg="5">
                    <s-select-definition 
                    label="Estado"
                    v-model="props.item.ArcStatus" 
                    :def="1152"
                    >
                    </s-select-definition>
                </v-col>
            </v-row>
        </template>

        <template v-slot:ArcStatus="{ row }">
            <v-chip style="margin:0px" 
            x-small  
            :color="row.ArcStatus == 1 ? 'success' : 'error'"
            >
            {{row.ArcStatus == 1 ? "Activo" : "Inactivo"}}
            </v-chip>
        </template>

        <template v-slot:SecStatus="{ row }">
        <v-chip
            style="margin:0px"
            x-small
            :color="row.SecStatus == 1 ? 'success' : 'error'"
            >
            {{ row.SecStatus == 1 ? "Activo" : "Inactivo" }}
            </v-chip>
        </template>
    </s-crud>
    
</template>

<template>
  
</template>

<script>
//import _sCultiveMaterial from "@/services/Technicalassistance/AsignmentCultiveMaterial";
//import SSelectArticleCategory from "@/components/logistics/SSelectArticleCategory";
import _sCategory from "@/services/Logistics/ArtCategoryService";

export default {
  components: {},
  props: {
    CategoryID: { type: Number, default: 0 },
    addNoFunction: { type: Boolean, default: false },
  },

  data() {
    return {
      dialogEdit: false,
      ArcID: 0,
    };
  },

  computed: {
    configVariedades() {
      return {
        model: {
          //RETORNAR PROPIEDAD COMPUTADA
         // CultArcID: "ID",
         // CultID: "int",
          ArcID: "int",
          ArcDescription: "string",
          ArcStatus: "int",
          //
        },
        service: _sCategory,
        headers: this.$fun.getSecurity().IsLevelAdmin
          ? [
              //Vista de tabla para admin
              { text: "ID", value: "ArcID", sortable: false },
              { text: "Nombre", value: "ArcDescription", sortable: false },
              { text: "Estado", value: "ArcStatus", sortable: false},
            ]
          : [
              // CABECERA EN CASO NO SE LOGEE COMO ADMIN
              { text: "ID", value: "ArcID", sortable: false },
              { text: "Nombre", value: "ArcDescription", sortable: false },
              { text: "Estado", value: "ArcStatus", sortable: false},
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
      this.filter = { CultID: this.CategoryID };
    },

    edit(item) {
      this.dialogEdit = true;
    },

    rowSelected(rows) {
      if (rows.length > 0) {
        this.$emit("rowSelected", rows);
      }
    },

    save(item) {
      item.ArcID = this.ArcID;
     // item.CultID = this.CultiveID;
      /* if (item.ArcID == 0) {
        this.$fun.alert("Registre la categoría", "warning");
        return;
      } */
      if(this.validationForm(item));
      console.log(item);
      item.save();
    },

    validationForm(item){
      return true;
    }
  },
  watch: {
    // este DedID es el que esta en variety, vista general en DedID  ="dedID"
    CategoryID() {
      this.Initialize();
    },
  },
  created() {
    this.filter = { CatID: this.CategoryID };
  },
};
</script>
