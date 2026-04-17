<template>
  <v-card>
    <s-toolbar
      dark
      color="#BDBDBD"
      :label="dataTunnel.FtmDescription"
      close
      @close="closeDetail"
    ></s-toolbar>
    <v-row>
      <div class="col-md-12 col-sm-12">
        <v-card outlined>
          <v-row style="margin: auto" justify="center">
            <v-col align="center" cols="12">
              <h2>
                <b
                  >{{ dataTunnel.FtmDescription }} en proceso de:
                  <v-chip :color="dataTunnel.inTunnelStateColor">{{
                    dataTunnel.inTunnelStateName
                  }}</v-chip></b
                >
              </h2>
            </v-col>
          </v-row>
        </v-card>

        <v-card dense>
          <v-row style="margin: auto">
            <v-alert
              v-model="alert"
              border="right"
              :color="dataTunnel.inTunnelStateColor"
              dark
              dense
              shaped
              style="color: black; border-radius: 10px 10px 10px 10px; z-index: 5; width: 100%; right: 0px; top: 5%; margin-top: ;}"
            >
              <!-- #9EB8F6 -->
              <div>
                <v-row justify="center">
                  <v-col cols="6" lg="4" md="4">
                    <b>Capacidad Total: {{ dataTunnel.FtmCapacity }}</b>
                  </v-col>
                  <v-col cols="6" lg="4" md="4">
                    <b>Capacidad Usado: {{ dataTunnel.inParihuelaUsage }}</b>
                  </v-col>
                  <v-col cols="12" lg="4" md="4" align="center">
                    <b
                      >Capacidad Disponible:
                      {{ dataTunnel.ParihuelaAvailableUnit }}</b
                    >
                  </v-col>
                </v-row>
              </div>
            </v-alert>
          </v-row>
        </v-card>

        <v-card dense>
          <v-row style="margin: auto">
            <v-col cols="12">
              <v-card flat>
                <v-row>
                  <v-col align="center" cols="12" lg="12" md="12">
                    <drag-drop
                      :dropzones="itemsPositionAll"
                      :originalData="dataPrihuela"
                      :dropzonesTitle="'PALLETS EN TÚNEL'"
                      :inPlace="true"
                      :hidden="false"
                    >
                      <template #dd-card="{ cardData }">
                        <frz-custom-card-parihuela-tunnel
                          :data="cardData"
                          @viewMovimients="viewMovimients($event)"
                          @viewSendProccess="viewSendProccess($event)"
                        />
                      </template>
                    </drag-drop>
                  </v-col>
                </v-row>
              </v-card>
            </v-col>
          </v-row>
        </v-card>
      </div>
    </v-row>

    <v-dialog
      persistent
      v-model="openModalMovimients"
      v-if="openModalMovimients"
      width="1200"
    >
      <frz-pallet-movimients
        :itemMovimients="itemMovimients"
        @close="openModalMovimients = false"
      ></frz-pallet-movimients>
    </v-dialog>

    <v-dialog v-model="viewModalSendProccess" persistent width="600">
      <v-card>
        <v-container>
          <v-row>
            <s-toolbar
              dark
              color="#BDBDBD"
              label="Enviar a Proceso"
              close
              @close="viewModalSendProccess = false"
              save
              @save="sendProcess()"
            >
            </s-toolbar>
          </v-row>
          <v-row>
            <v-col>
              <sselect-client-sap
                v-model="palletProcess.CustomerID"
                label="Cliente"
              ></sselect-client-sap>
            </v-col>
            <v-col>
              <s-select-definition
                v-model="palletProcess.TypeProcess"
                label="Tipo de Proceso"
                :def="1340"
              >
              </s-select-definition>
            </v-col>
            <v-col>
              <s-text
                v-model="palletProcess.PprWeightGross"
                decimal
                label="Peso Bruto"
                @input="inputWeightGross($event)"
              ></s-text>
            </v-col>
          </v-row>
          <v-row>
            <v-col cols="4">
              <s-text
                v-model="palletProcess.PprWeightJaba"
                decimal
                label="Peso Jaba"
              ></s-text>
            </v-col>
            <v-col cols="4">
              <s-text
                v-model="palletProcess.PprWeightNet"
                decimal
                label="Peso Neto"
              ></s-text>
            </v-col>
            <v-col cols="4">
              <s-select
                label="Medio Ingreso"
                full
                item-value="SplID"
                item-text="SplName"
                :items="samplingLocation"
                v-model="palletProcess.SplID"
              ></s-select>
            </v-col>

            <v-col hidden>
              <s-select-definition
                @getDataInitial="getDataInitial($event)"
                label="Proceso"
                :def="1231"
              >
              </s-select-definition>
            </v-col>
          </v-row>
        </v-container>
      </v-card>
    </v-dialog>
  </v-card>
</template>

<script>
import _sMaturationTunnelPalletService from "@/services/FrozenProduction/MaturationTunnelPalletService";
import FrzCustomCardParihuelaTunnel from "./FrzCustomCardParihuelaTunnel.vue";
import FrzPalletMovimients from "./FrzPalletMovimients.vue";
import _sPalletProcessService from "@/services/FrozenProduction/PalletProcessService.js";
import SselectClientSap from "@/components/Sale/SselectClientSap.vue";
import SSelectSamplingLocation from '../../../components/FrozenProduction/WashDisinfect/SSelectSamplingLocation.vue';
import _sSamplingLocationService from '@/services/FrozenProduction/SamplingLocationService.js';
import SSelect from '../../../components/Utils/SSelect.vue';

export default {
  props: {
    dataTunnel: null,
    dataPrihuela: null,
  },

  components: {
    SSelectSamplingLocation,
    FrzCustomCardParihuelaTunnel,
    FrzPalletMovimients,
    SselectClientSap,
    SSelect,
  },

  data() {
    return {
      itemsPositionAll: [],
      alert: true,
      itemMovimients: [],
      openModalMovimients: false,

      palletProcess: {},
      viewModalSendProccess: false,
      samplingLocation: []
    };
  },

  methods: {
    inputWeightGross(weight) {
      this.palletProcess.PprWeightNet =
        this.palletProcess.PprWeightGross -
        this.palletProcess.PprWeightJaba * this.palletProcess.PprQuantityJaba;
    },

    getDataInitial(data) {
      data.forEach((element) => {
        if (element.DedValue == 1) {
          this.palletProcess.PprWeightJaba = element.DedHelper;
        }
      });
      console.log("aaaaaaaaaaaaaa ", this.weightJaba);
    },

    generatedPositions() {
      for (var i = 0; i < this.dataTunnel.FtmCapacity; i++) {
        var objrrr = { id: i + 1, name: "Posición 0" + (i + 1), children: [] };
        this.itemsPositionAll.push(objrrr);
      }

      this.itemsPositionAll.forEach((element) => {
        element.children = [];
        var obkkk = this.dataPrihuela.find((x) => x.MtpPosition == element.id);

        if (obkkk !== undefined) {
          element.children.push(obkkk);

          this.dataPrihuela = this.dataPrihuela.filter(
            (x) => x.LlpID != obkkk.LlpID
          );
        }
      });
    },

    viewMovimients(item) {
      _sMaturationTunnelPalletService
        .listMovimients({ LlpID: item.LlpID }, this.$fun.getUserID())
        .then((resp) => {
          if (resp.status == 200) {
            resp.data.forEach((element) => {
              element.MtpDateBegin = this.$moment(element.MtpDateBegin).format(
                this.$const.FormatDateTimeDB
              );

              if (element.MtpDateEnd !== null) {
                element.MtpDateEnd = this.$moment(element.MtpDateEnd).format(
                  this.$const.FormatDateTimeDB
                );
              }
            });

            this.itemMovimients = resp.data;
            console.log("movimient", this.itemMovimients);

            this.openModalMovimients = true;
          }
        });

      console.log("viewMovimients", item);
    },

    viewSendProccess(item) {
      this.viewModalSendProccess = true;
      this.palletProcess.LlpID = item.LlpID;
      this.palletProcess.SecStatus = 1;
      this.palletProcess.UsrCreateID = this.$fun.getUserID();
      this.palletProcess.TypeSelectionFrozen = item.TypeSelectionFrozen;
      this.palletProcess.TypeFrozenCategory = item.TypeFrozenCategory;
      this.palletProcess.PprQuantityJaba = item.LlpQuantityJaba;
      this.palletProcess.TypeCrop = item.TypeCrop;
      this.palletProcess.TypeCultive = item.TypeCultive;
      this.palletProcess.VrtID = item.VrtID;
      this.palletProcess.FtsID = item.FtsID;
      this.palletProcess.PprOrigin = 2;
      this.palletProcess.PprOriginID = item.MtpID;

      _sSamplingLocationService
      .list(this.palletProcess, this.$fun.getUserID())
      .then(resp => {
        if(resp.status == 200)
        {
          this.samplingLocation = resp.data;
          console.log("🚀 ~ file: PalletInTunnelDetail.vue ~ line 299 ~ viewSendProccess ~ this.samplingLocation", this.samplingLocation)
        }
      })
    },

    sendProcess()
    {
      if(this.palletProcess.CustomerID == undefined || this.palletProcess.CustomerID == null){
        this.$fun.alert("Ingrese cliente", "warning");
        return;
      }
      if(this.palletProcess.PprWeightNet == 0){
        this.$fun.alert("Ingrese peso", "warning");
        return;
      }

      this.$fun.alert("¿Seguro de envíar a proceso?", "question")
      .then(r => {
        if(r.value){
          _sPalletProcessService
          .save(this.palletProcess, this.$fun.getUserID())
          .then((resp) => {
            if(resp.status == 200){
              this.$fun.alert("Pallet enviado a proceso correctamente", "success");
              this.viewModalSendProccess = false;
              this.closeDetail();
              //this.generatedPositions();
            }
          });
          
        }
      })
    },

    closeDetail() {
      this.$emit("closeDetail");
    },
  },

  created() {
    console.log(this.dataTunnel);
    console.log(this.dataPrihuela);

    this.generatedPositions();
  },
};
</script>











































/* 			Initialize()
			{
				let filter = {
					FtmID: this.dataTunnel.FtmID,
				}

				_sMaturationTunnelPalletService
				.list(filter, this.$fun.getUserID()).then(resp => {
					if(resp.status == 200){
						this.pallets = resp.data;
						console.log('dataaa ', this.pallets);
					}
				})
			}, */
	<v-col
							cols="12"
							lg="3"
							md="6"
							v-for="item in pallets"
							:key="item.MtpID"
						>
							<v-card dense class="pb-2">
								<v-list-item>
									<v-list-item-content>
										<v-list-item-title>
											<!-- <v-chip
												color="#BBDEFB"
											>
												{{item.PrfYuliano}}
											</v-chip>
											
											<v-chip 
												small
												v-if="item.LlpIsSaldo == 1"
												color="red"
												text-color="white"
											>
												{{"Saldo"}}
											</v-chip> -->
										</v-list-item-title>
									</v-list-item-content>
								</v-list-item>
								<v-divider class="my-2"></v-divider>
								<v-card-text class="justify-end">
									<!-- <v-row>
										<v-col cols="6">
											<h4>N° Parihuela: {{item.LlpID}}</h4>
											<h4>{{item.TypeSelectionFrozenName}}</h4>
											<h4>{{item.TypeFrozenCategoryName}}</h4>
											<h4>{{item.TypeCropName}}</h4>
											<h4>{{item.TypeCultiveName}}</h4>
											<h4>{{item.VrtName}}</h4>
											<h4>{{item.LlpQuantityJaba + " Jabas"}}</h4>
											<h4>Fecha/Hora Entrada: {{item.MtpDateBegin}}</h4>
										</v-col>
										<v-col cols="6">
											<v-img
												lazy-src="../../../assets/pallets44.png"
												max-height="150"
												max-width="150"
												src="../../../assets/pallets44.png"
												class="rounded-lg"
												>
											</v-img>
										</v-col>
									</v-row> -->
								</v-card-text>
							</v-card>
						</v-col>











												<v-col
								cols="6"
								lg="3"
								md="4"
								v-for="col in pallets"
							>
								<v-card style="display: grid; background: #eaeaea;">
									<v-card-title>
										<span class="text-h6 font-weight-light"
											>{{ }}
											<!-- <v-chip :color="'info'">
												{{ col.TypePalletHelper }}
											</v-chip> -->
										</span>
									</v-card-title>
									<v-img
										lazy-src="../../../assets/pallets44.png"
										max-height="200"
										max-width="200"
										src="../../../assets/pallets44.png"
										><v-btn
											style="border-radius: 100%; height: 44%; width: 30%; margin: auto; display: flex; justify-content: space-evenly; "
											color="warning"
											@click="openModal(col)"
										>
											<span class="white--text text-h4">{{
												
											}}</span>
										</v-btn>
									</v-img>
								</v-card>
								<v-row style="margin-top: 0.1em;">
									<v-col cols="7">
										<s-select-definition
											:def="1181"
											style="border-right: groove;"
										
										/>
									</v-col>
									<v-col cols="5">
										<v-btn
											outlined
											small
											elevation="3"
											color="success"
											style="width:100%"
											@click="clickSend(col)"
										>
											Enviar
										</v-btn>
									</v-col>
								</v-row>
							</v-col>