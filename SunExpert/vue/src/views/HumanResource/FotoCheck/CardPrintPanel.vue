<template>
  <v-row>
    <!-- SELECTOR DE TRABAJADORES -->
    <v-col cols="12">
      <s-crud
        searchInput
        ref="gridWorker"
        title="Trabajadores"
        :config="config"
        :filter="filterWorker"
      >
        <!-- 
      :single-row="false"
              add
        addNoFunction
        @add="addWorker()"
         @rowSelected="selectedWorker($event)"
       -->
        <template v-slot:filter>
          <v-container>
            <v-row justify="center"
              ><v-col lg="6">
                <s-select-area v-model="filterWorker.AreID" label="Área" /></v-col
            ></v-row>
          </v-container>
        </template>
        <template v-slot:gen_fotocheck="{ row }">
          <v-btn x-small color="success" @click="GenPhotocheckWkr(row)">
            <v-icon>mdi-account-details-outline</v-icon>
          </v-btn>
        </template>
      </s-crud>
    </v-col>
    <!-- <v-col cols="6">
      <v-card class="mt-3">
        <v-card-title>
          Trabajadores seleccionados ({{ itemsCard.length }})
          <v-spacer></v-spacer>
          <v-btn small text @click="clear">Limpiar</v-btn>
        </v-card-title>
        <v-data-table
          dense
          @click:row="rowClick"
          selectable-key="isSelectable"
          v-model="selected"
          :headers="configPanel.headers"
          item-key="PrsDocumentNumber"
          :items="itemsCard"
        ></v-data-table>
        <v-card-actions>
          <v-btn
            color="primary"
            :disabled="itemsCard.length === 0 || loading"
            :loading="loading"
            @click="generateCards"
          >
            <v-icon left>mdi-card-account-details</v-icon>
            Generar Fotochecks ({{ itemsCard.length }})
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-col> -->
    <!-- PANEL DE PREVIEW (Oculto, solo para renderizado) -->
    <v-col cols="6" style="display: none">
      <div v-for="(w, i) in itemsCard" :key="w.PrsDocumentNumber">
        <card-builder :worker="w" :ref="`builder_${i}`" :photo-border-type="BorderTypeCardParameter" :photo-border-color="BorderColorCardParameter" />
      </div>
      <!-- Reverso único para todos -->
      <card-back-builder :worker="{ WorkerName: 'Template' }" ref="backBuilder" />
    </v-col>

    <!-- DIALOG PREVIEW FINAL -->
    <v-dialog v-model="showDialog" max-width="90%">
      <card-preview :cards="generatedCards" @close="showDialog = false" />
    </v-dialog>
  </v-row>
</template>

<script>
import _sCardService from "../../../services/HumanResource/CardService";
import CardBuilder from "./CardBuilder.vue";
import CardBackBuilder from "./CardBackBuilder.vue";
import CardPreview from "./CardPreview.vue";
import _sHelper from "@/services/HelperService";
import _sGenParamService 		from "@/services/General/ParameterService";

export default {
  components: { CardBuilder, CardBackBuilder, CardPreview },

  data() {
    return {
      BorderTypeCardParameter: 'circle',
      BorderColorCardParameter: '#FFFFFF',      
      builders: [],
      backBuilders: [],
      selected: [],
      generatedCards: [],
      selectionBefore: [],
      itemsCard: [],
      showDialog: false,
      loading: false,
      config: {
        service: _sCardService,
        model: {
          PrsDocumentNumber: "ID",
          gen_fotocheck: "",
        },
        headers: [
          { text: "Documento", value: "PrsDocumentNumber", sortable: false },
          { text: "Trabajador", value: "WorkerName", sortable: true },
          // { text: "Versión", value: "CrdVersion", sortable: true },
          { text: "Código", value: "CrdCode", sortable: true },
          { text: "Area", value: "AreName", sortable: true },
          { text: "gen. fotocheck", value: "gen_fotocheck", sortable: false },
        ],
      },
      filterWorker: { AreID: 0 },
      configPanel: {
        headers: [
          { text: "ID", value: "WkrID", sortable: false },
          { text: "Documento", value: "PrsDocumentNumber", sortable: false },
          { text: "Trabajador", value: "WorkerName", sortable: true },
        ],
      },
    };
  },

  mounted() {
        _sGenParamService.search(
      { PrmName: "BorderTypeCardParameter" },
      this.$fun.getUserID(),
    )
    .then(resp => {
      if(resp.data != null)
      {        
        this.BorderTypeCardParameter = resp.data.PrmValue ||"circle";
      }
    });
        _sGenParamService.search(
      { PrmName: "BorderColorCardParameter" },
      this.$fun.getUserID(),
    )
    .then(resp => {
      if(resp.data != null)
      {
        this.BorderColorCardParameter = resp.data.PrmValue ||"#FFFFFF";
      }
    });

  },
  methods: {
    addWorker() {
      this.selectionBefore.forEach((element) => {
        if (this.itemsCard.find((x) => x == element) == null)
          this.itemsCard.push(element);
      });
    },
    selectedWorker(items) {
      this.selectionBefore = items;
    },
    clear() {
      this.itemsCard = [];
    },
    rowClick: function (item, row) {
      this.selected = [item];
      this.row = Object.assign({}, item);
      this.getImage(item.PrsDocumentNumber);
    },
    getImage(document) {
      // Llamamos al servicio para obtener la imagen en Base64
      _sHelper
        .getPhotoWorkerBase64(document, this.$fun.getUserID())
        .then((rsp) => {
          if (rsp.status === 200) {
            // La respuesta 'rsp.data' contiene la cadena Base64
            this.personImage = "data:image/jpg;base64," + rsp.data; // Asignamos la cadena Base64 directamente
            return this.personImage;
          } else {
            console.error("No se pudo cargar la imagen");
          }
        })
        .catch((error) => {
          console.error("Error al obtener la imagen:", error);
        });
    },
    GenPhotocheckWkr(row) {
      this.itemsCard = [];
      if (this.itemsCard.find((x) => x == row) == null) this.itemsCard.push(row);
      this.$nextTick(() => {
        this.generateCards();
      });
    },
    async generateCards() {
      if (this.itemsCard.length === 0) {
        this.$fun.alert("No hay trabajadores seleccionados", "warning");
        return;
      }

      // Mostrar loading
      this.loading = true;
      this.generatedCards = [];

      try {
        // Generar el reverso una sola vez (es igual para todos)
        const backBuilder = this.$refs.backBuilder;
        const backImage = backBuilder ? await backBuilder.generateBackImage() : null;

        // Generar frontal para cada trabajador
        for (let i = 0; i < this.itemsCard.length; i++) {
          const worker = this.itemsCard[i];

          // Crear builder temporal para este trabajador
          const builderComponent = this.$refs[`builder_${i}`];
          if (!builderComponent || !builderComponent[0]) {
            console.error("Builder no disponible para:", worker.WorkerName);
            continue;
          }

          const front = await builderComponent[0].generateImage();

          if (front) {
            this.generatedCards.push({
              dni: worker.PrsDocumentNumber,
              front,
              back: backImage, // Mismo reverso para todos
              data: worker,
            });
          }
        }

        this.loading = false;

        if (this.generatedCards.length > 0) {
          this.showDialog = true;
        } else {
          this.$fun.alert("No se pudieron generar las tarjetas", "error");
        }
      } catch (error) {
        this.loading = false;
        console.error("Error generando fotochecks:", error);
        this.$fun.alert("Error al generar fotochecks: " + error.message, "error");
      }
    },
  },
};
</script>

<style scoped></style>
