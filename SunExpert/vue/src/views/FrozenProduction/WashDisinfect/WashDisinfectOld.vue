<template>
  <div>
    <v-container style="display: contents">
      <v-row>
        <div class="col-md-12 col-sm-12">
          <v-card dense>
            <v-row style="margin: auto">
              
              <v-col
                cols="6"
                lg="3"
                md="4"
                :key="col.MtpID"
                v-for="col in pallets"
              >
              <v-btn
                      small
                      fab
                      color="info"
                      style="margin-top: 0px; margin-left: -12px; position: absolute; z-index: 2;"
                      @click="openModal(col)"
                    >
                      <v-icon>fas fa-pump-soap</v-icon>
                    </v-btn>
                <v-card style="display: grid; background: #eaeaea">
                  <v-card-title>
                    <b style="text-align-last: center;"><span style="text-align-last: center;" 
                      >{{ "N° Guía: " + col.RcfNumberHarvestGuide }} <br> {{ col.RcfID }}
                    </span></b>
                  </v-card-title>
                  <v-img
                    lazy-src="../../../assets/pallets44.png"
                    max-height="200"
                    max-width="200"
                    src="../../../assets/pallets44.png"
                  >
                    <v-btn
                      style="
                        border-radius: 100%;
                        height: 54%;
                        width: 36%;
                        margin: auto;
                        display: flex;
                        justify-content: space-evenly;
                      "
                      color="warning"
                      @click="viewDetail(col)"
                    >
                      <span class="white--text text-h4">
                        {{ col.LlpID }}
                      </span>
                    </v-btn>
                  </v-img>
                </v-card>
                <!-- botones de muestreo y pesado -->
                <!-- <v-row style="margin-top: 0.1em">
                  <v-col cols="12">
                    <v-btn
                      block
                      outlined
                      small
                      
                      color="info"
                      style="width: 100%"
                      @click="openModal(col)"
                    >
                      <v-icon>fas fa-pump-soap</v-icon>
                    </v-btn>
                  </v-col>
                </v-row> -->
              </v-col>
            </v-row>
          </v-card>
        </div>
      </v-row>
    </v-container>

    <!-- ventana modal de pesos  -->
   <!--  <v-dialog
      v-model="dialogWeigh"
      v-if="dialogWeigh"
      fullscreen
      hide-overlay
      persistent
      transition="dialog-bottom-transition"
    >
      
      <v-card class="m-0 p-0">
        <s-toolbar
          label="Control de Pesado"
          dark
          :color="'#BAB6B5'"
          close
          @close="closeWeighed()"
          class="mb-6"
        ></s-toolbar>
        <weighed-by-batch :ship="ship"></weighed-by-batch>
      </v-card>
    </v-dialog> -->
    <!-- modal del muestreo  v-->

    <!-- <v-dialog
      v-model="BrixGrade"
      fullscreen
      hide-overlay
      transition="dialog-bottom-transition"
      v-if="BrixGrade"
    >
      <v-card v-if="ship == 1" class="elevation-0">
        <BrixFresh :items="itemsampling" @close="BrixGrade = false"></BrixFresh>
      </v-card>
      <v-card v-else class="elevation-0">
        <FrozenBrix :items="itemsampling" @close="BrixGrade = false">
        </FrozenBrix>
      </v-card>
    </v-dialog> -->

    <v-dialog
      v-model="openDialog"
      v-if="openDialog"
      persistent
      transition="dialog-bottom-transition"
      width="700"
      
    >
      <create-disinfected-pallet
        @closeModal="closeModal"
        :TypeCultive="TypeCultive"
        :pallet="pallet"
      ></create-disinfected-pallet>
    </v-dialog>

    <v-dialog
      v-model="dialogDetail"
      width="500"
    >
      <v-card>
        <s-toolbar
          label="Detalle"
          dark
          :color="'#BAB6B5'"
          close
          @close="dialogDetail = false"
          
        ></s-toolbar>
        <v-container>
          <v-row style="margin:auto">
            <v-col cols="12" lg="6" md="6">
              <s-text label="Tipo Selección" readonly v-model="detail.TypeSelectionFrozenName"></s-text>
            </v-col>
            <v-col cols="12" lg="6" md="6">
              <s-text label="Categoría" readonly v-model="detail.TypeFrozenCategoryName"></s-text>
            </v-col>
            <v-col cols="12" lg="6" md="6">
              <s-text label="Tipo Cultivo" readonly v-model="detail.TypeCropName"></s-text>
            </v-col>
            <v-col cols="12" lg="6" md="6">
              <s-text label="Cultivo" readonly v-model="detail.TypeCultiveName"></s-text>
            </v-col>
          </v-row>
       </v-container>
      </v-card>
    </v-dialog>

  </div>
</template>

<script>
import _sMaturationTunnelPalletService from "@/services/FrozenProduction/MaturationTunnelPalletService.js";
import CreateDisinfectedPallet from "./CreateDisinfectedPallet.vue";

export default {
  components: {
    CreateDisinfectedPallet,
  },

  data() {
    return {
      openDialog: false,
			dialogWeigh : false,
			BrixGrade: false,
      filter: {
        FtmID: 0,
        TypeMaturation: 0,
        MtpStatus: 2,
      },
      pallets: [],
      pallet: {},
      TypeCultive: 0,
      dialogDetail: false,
      detail: [],
    };
  },

  methods: {
    intitialize() {
      console.log("filter ", this.filter);
      _sMaturationTunnelPalletService
        .list(this.filter, this.$fun.getUserID())
        .then((resp) => {
          if (resp.status == 200) {
            this.pallets = resp.data;
            console.log("response ", resp.data);
          }
        });
    },

    openModal(items) {
      this.TypeCultive = items.TypeCultive;
      this.pallet = items;
      this.openDialog = true;
      /* this.PalletNro = items.TypePallet;
				this.TypeFrozenCategory = items.TypeFrozenCategory; */
    },

    WeighMaterial() {
      this.dialogWeigh = true;
    },

    ModalBrix() {
      this.BrixGrade = true;
    },

    closeModal() {
      this.openDialog = false;
      this.intitialize();
    },

    viewDetail(item)
    {
      this.dialogDetail = true;
      this.detail = item;
    }
  },

  created() {
    this.intitialize();
  },
};
</script>