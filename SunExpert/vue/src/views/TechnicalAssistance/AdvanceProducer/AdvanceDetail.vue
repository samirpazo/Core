<template>
  <div>
    <v-card>
      <s-toolbar
        @save="save()"
        :save="isUserCreated"
        close
        @close="$emit('close')"
        :label="
          advanceProducer.AdpID > 0
            ? 'Actualizar Adelanto'
            : 'Registrar Adelanto'
        "
      >
        <v-tooltip bottom="" v-if="approvedOption">
          <template v-slot:activator="{ on }">
            <v-btn text v-on="on" small @click="approved()">
              <v-icon color="green" style="font-size: 16px">
                far fa-thumbs-up</v-icon
              ></v-btn
            >
          </template>
          <span>Aprobar</span>
        </v-tooltip>

        <v-tooltip bottom="" v-if="approvedOption">
          <template v-slot:activator="{ on }">
            <v-btn text v-on="on" small @click="dialogDissaproved = true">
              <v-icon color="red" style="font-size: 16px">
                far fa-thumbs-down</v-icon
              ></v-btn
            >
          </template>
          <span>Desaprobar</span></v-tooltip
        >
      </s-toolbar>

      <v-divider></v-divider>
      <v-col style="padding-top: 4px; padding-bottom: 4px">
        <v-row>
          <!-- ===== COLUMNA IZQUIERDA: CABECERA ===== -->
          <v-col cols="12" md="4" class="pr-md-4">
            <v-card
              class="elevation-3"
              style="border-radius: 8px; overflow: hidden; height: 100%"
            >
              <v-card-title
                class="py-1 px-4 primary d-flex align-center"
                style="
                  min-height: 32px;
                  font-size: 12px;
                  font-weight: 600;
                  letter-spacing: 0.5px;
                "
              >
                <v-icon size="16" color="white" class="mr-3"
                  >mdi-information-outline</v-icon
                >
                <span style="color: white">DATOS DEL ADELANTO</span>
              </v-card-title>
              <v-divider></v-divider>
              <v-card-text
                class="pa-3 pt-3"
                style="background-color: #fafdff; height: calc(100% - 32px)"
              >
                <v-row align="baseline">
                  <v-col cols="4" style="padding: 0px">
                    <s-date
                      ref="APDate"
                      label="Fecha"
                      v-model="advanceProducer.ApplicationDate"
                      style="padding: 0px 12px"
                      :disabled="viewMode"
                    />
                  </v-col>
                  <v-col cols="4" class="mt-2">
                    <s-select-campaign-area
                      label="Campaña"
                      v-model="advanceProducer.CmaID"
                      typeArea="1"
                      :disabled="viewMode"
                    ></s-select-campaign-area>
                  </v-col>
                  <v-col cols="4" class="mt-2">
                    <s-select-definition
                      :disabled="viewMode"
                      :def="1129"
                      label="Moneda"
                      v-model="advanceProducer.TypeCurrency"
                    />
                  </v-col>
                </v-row>
                <v-row align="baseline">
                  <v-col cols="6" class="mt-2">
                    <div style="padding-top: -2px; margin-top: -2px">
                      <v-label><b>Tipo de Adelanto</b></v-label>
                      <v-btn-toggle
                        v-model="advanceProducer.TypeAdvance"
                        mandatory
                        class="control"
                        rounded-pill
                        dense
                        aria-label="Modo"
                      >
                        <v-btn
                          v-for="opt in options"
                          :key="opt.value"
                          :value="opt.value"
                          class="seg-btn"
                          :aria-pressed="
                            String(advanceProducer.TypeAdvance === opt.value)
                          "
                          style="height: fit-content !important"
                          :disabled="viewMode"
                        >
                          <v-icon color="primary" v-if="opt.icon" left>{{
                            opt.icon
                          }}</v-icon>
                          <span class="inline-block text-caption">{{
                            opt.label
                          }}</span>
                        </v-btn>
                      </v-btn-toggle>
                    </div>
                  </v-col>
                  <v-col cols="6" class="mt-2">
                    <s-select-area
                      disabled
                      label="Área"
                      :text="user?.CtrContract?.AreName"
                      v-model="advanceProducer.AreID"
                    />
                  </v-col>

                  <v-col cols="12" class="mt-2">
                    <s-select-producer-farm-lot
                      v-model="objProducer"
                      label="Productor"
                      :text="advanceProducer.PrdCardName"
                      return-object
                      :disabled="viewMode"
                    ></s-select-producer-farm-lot>
                  </v-col>
                </v-row>

                <v-row justify="start">
                  <v-col cols="12" class="mt-2">
                    <s-textarea
                      label="Justificación"
                      v-model="advanceProducer.AdpJustification"
                      ref="APJustification"
                      :readonly="viewMode == true"
                      style="padding: 0px"
                      :rows="2"
                      dense
                    ></s-textarea>
                  </v-col>
                </v-row>
                <v-row justify="start">
                  <v-col cols="12" class="mt-2">
                    <s-textarea
                      label="Observación"
                      v-model="advanceProducer.Observation"
                      ref="APObservation"
                      :readonly="viewMode == true"
                      style="padding: 0px"
                      :rows="2"
                      dense
                    ></s-textarea>
                  </v-col>
                </v-row>
              </v-card-text>
            </v-card>
          </v-col>

          <!-- ===== COLUMNA DERECHA: SELECCIÓN DETALLE FUNDO ===== -->
          <v-col cols="12" md="8">
            <v-card
              class="elevation-3"
              style="border-radius: 8px; overflow: hidden; height: 100%"
            >
              <v-card-title
                class="py-1 px-4 primary d-flex align-center"
                style="
                  min-height: 32px;
                  font-size: 12px;
                  font-weight: 600;
                  letter-spacing: 0.5px;
                "
              >
                <v-icon size="16" color="white" class="mr-3">mdi-sprout</v-icon>
                <span style="color: white">SELECCIÓN DE FUNDOS</span>
                <v-divider></v-divider>

                <s-toolbar
                  iconColor="white"
                  color="transparent"
                  label=""
                  :add="viewMode == false"
                  :edit="isFundoEditable()"
                  :remove="isFundoEditable()"
                  @add="addFundo()"
                  @edit="editFundo()"
                  @removed="removeFundo()"
                  @clear="clearFormFundo()"
                  clear
                />
              </v-card-title>
              <v-divider></v-divider>
              <v-card-text
                class="pa-3 pt-3"
                style="background-color: #fafdff; height: calc(100% - 32px)"
              >
                <v-row class="mb-2">
                  <v-col cols="12">
                    <v-card rounded="" class="elevation-0 mt-1">
                      <v-row>
                        <v-col class="s-col-form" cols="12" md="4" lg="2">
                          <s-search-lot-by-cod-senasa
                            :key="fundoSearchKey"
                            @searchSenasa="searchSenasaFundo($event)"
                            :value="CodeSenasaFundo"
                            :disabled="viewMode"
                          />
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="4" lg="10">
                          <s-text
                            readonly
                            label="Fundo"
                            v-model="objFundo.FagName"
                          ></s-text>
                        </v-col>
                      </v-row>
                      <v-row>
                        <v-col class="s-col-form" cols="12" md="2" lg="2">
                          <s-text
                            readonly
                            label="Lote"
                            v-model="objFundo.FltName"
                          ></s-text>
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="3" lg="3">
                          <s-text
                            readonly
                            label="Zona"
                            v-model="objFundo.ZonIDText"
                          ></s-text>
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="3" lg="3">
                          <s-text
                            readonly
                            label="Sub Zona"
                            v-model="objFundo.SzoIDText"
                          ></s-text>
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="4" lg="4">
                          <s-text
                            readonly
                            label="Dirección"
                            v-model="objFundo.FagAddress"
                          ></s-text>
                        </v-col>
                      </v-row>
                      <v-row>
                        <v-col class="s-col-form" cols="12" md="3" lg="2">
                          <s-text
                            readonly
                            label="Tipo de Cultivo"
                            v-model="objFundo.TypeCropText"
                          ></s-text>
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="3" lg="2">
                          <s-text
                            readonly
                            label="Cultivo"
                            v-model="objFundo.TypeCultiveText"
                          ></s-text>
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="3" lg="2">
                          <s-text
                            readonly
                            label="Variedad"
                            v-model="objFundo.VrtIDText"
                          ></s-text>
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="2" lg="2">
                          <s-text
                            readonly
                            label="Hectareas"
                            v-model="objFundo.FltHectares"
                          ></s-text>
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="2" lg="2">
                          <s-text
                            readonly
                            label="Total Plantas"
                            v-model="objFundo.FltPlants"
                          ></s-text>
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="2" lg="2">
                          <s-text
                            readonly
                            label="Volumen (Tn)"
                            v-model="objFundo.FltVolume"
                          ></s-text>
                        </v-col>
                      </v-row>
                      <v-row>
                        <v-col class="s-col-form" cols="12" md="2" lg="2">
                          <s-text
                            readonly
                            label="Estado Fenologico"
                            v-model="
                              TasWeeklyProjectionLoteCampaign.typeStatePhenologicalName
                            "
                          ></s-text>
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="2" lg="2">
                          <s-text
                            readonly
                            label="% Estado Fenologico"
                            v-model="
                              TasWeeklyProjectionLoteCampaign.StpPercentage
                            "
                          ></s-text>
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="2" lg="2">
                          <s-text
                            readonly
                            label="Semana Inicio Cosecha"
                            v-model="
                              TasWeeklyProjectionLoteCampaign.DateBeginharvest
                            "
                          ></s-text>
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="2" lg="2">
                          <s-text
                            readonly
                            label="Semana Fin Cosecha"
                            v-model="
                              TasWeeklyProjectionLoteCampaign.DateEndharvest
                            "
                          ></s-text>
                        </v-col>

                        <v-col class="s-col-form" cols="12" md="2" lg="2">
                          <s-text
                            readonly
                            label="Potencial de Jabas"
                            v-model="objFundo.FltJabasPotential"
                          ></s-text>
                        </v-col>
                        <v-col class="s-col-form" cols="12" md="2" lg="2">
                          <s-text
                            readonly
                            label="Proyeccion de Jabas"
                            v-model="
                              TasWeeklyProjectionLoteCampaign.WptProjectedJabas
                            "
                          ></s-text>
                        </v-col>
                      </v-row>
                    </v-card>
                  </v-col>
                </v-row>

                <v-row>
                  <v-col cols="12">
                    <s-toolbar label="Fundos Asociados"></s-toolbar>
                    <v-card rounded="" class="elevation-0">
                      <v-col style="padding: 0px">
                        <v-data-table
                          mobile-breakpoint="0"
                          item-key="ApfNumLine"
                          dense
                          :items="fundos.filter((f) => f.SecStatus !== 0)"
                          v-model="selectedFundo"
                          :headers="headersFundos"
                          class="elevation-0"
                          :items-per-page="-1"
                          @click:row="rowClickFundo"
                          height="120"
                        >
                          <template v-slot:item.PrdText="{ item }">
                            <div class="text-start pa-0">
                              {{ item.PrdText }}
                            </div>
                          </template>
                        </v-data-table>
                      </v-col>
                    </v-card>
                  </v-col>
                </v-row>
              </v-card-text>
            </v-card>
          </v-col>
        </v-row>

        <!-- ===== SECCIÓN DETALLE ITEMS ===== -->
        <v-card
          class="mt-3 elevation-3"
          style="border-radius: 8px; overflow: hidden"
        >
          <v-card-title
            class="py-1 px-4 primary d-flex align-center"
            style="
              min-height: 32px;
              font-size: 12px;
              font-weight: 600;
              letter-spacing: 0.5px;
            "
          >
            <v-icon size="16" color="white" class="mr-3"
              >mdi-format-list-bulleted</v-icon
            >
            <span style="color: white">DETALLE DEL ADELANTO</span>
          </v-card-title>
          <v-divider></v-divider>
          <v-card-text class="pa-3 pt-3" style="background-color: #fafdff">
            <v-row>
              <v-col md="4" sm="12" col="12">
                <s-toolbar
                  color=""
                  label=""
                  :add="viewMode == false"
                  :edit="isItemEditable()"
                  :remove="isItemEditable()"
                  @add="add()"
                  @edit="edit()"
                  @removed="removeItem()"
                  @save="add()"
                  @clear="clearFormDetail()"
                  clear
                />
                <v-divider></v-divider>
                <v-card rounded="" class="elevation-0">
                  <v-row>
                    <v-col
                      v-if="advanceProducer.TypeAdvance === 1"
                      class="s-col-form"
                      lg="12"
                    >
                      <s-article-search v-model="article" :disabled="viewMode" />
                    </v-col>
                    <v-col
                      v-else-if="advanceProducer.TypeAdvance === 2"
                      class="s-col-form"
                      lg="12"
                      cols="12"
                    >
                      <s-text
                        label="Descripción | Motivo"
                        text
                        ref="Description"
                        v-model="item.Description"
                        :readonly="viewMode"
                      />
                    </v-col>

                    <v-col class="s-col-form" lg="6" cols="12">
                      <s-text
                        :label="
                          advanceProducer.TypeAdvance === 1
                            ? 'Cantidad'
                            : 'Monto'
                        "
                        decimal
                        ref="LsQuantity"
                        v-model="item.Quantity"
                        :readonly="viewMode"
                      />
                    </v-col>

                    <v-col class="s-col-form" lg="6" cols="12" v-if="advanceProducer.TypeAdvance === 1">
                      <s-text
                        label="Precio Unitario"
                        decimal
                        ref="LsUnitPrice"
                        v-model="item.UnitPrice"
                        :readonly="viewMode"
                      />
                    </v-col>
                  </v-row>
                </v-card>
              </v-col>

              <v-col md="8" sm="12" col="12">
                <s-toolbar label="Detalle"></s-toolbar>
                <v-card rounded="" class="elevation-0">
                  <v-col style="padding: 0px">
                    <v-data-table
                      mobile-breakpoint="0"
                      item-key="LsNumLine"
                      dense
                      :items="items.filter((i) => i.SecStatus !== 0)"
                      v-model="selected"
                      :height="
                        !isEditable
                          ? '120'
                          : $vuetify.breakpoint.xs
                          ? 'auto'
                          : '120'
                      "
                      :headers="headersDetail"
                      class="elevation-0"
                      :items-per-page="-1"
                      @click:row="rowClick"
                      :sort-by="['LsNumLine']"
                      :sort-desc="[true]"
                    >
                      <template v-slot:item.TypeAdvance="{ item }">
                        <div class="text-start pa-0">
                          {{
                            options.find((x) => x.value === item.TypeAdvance)
                              ?.label ?? "---"
                          }}
                        </div>
                      </template>
                      <template v-slot:item.Description="{ item }">
                        <div class="text-start text-uppercase pa-0">
                          {{ item.Description }}
                        </div>
                      </template>
                      <template v-slot:item.Quantity="{ item }">
                        <div class="text-end pa-0">
                          {{ item.Quantity }}
                        </div>
                      </template>
                      <template v-slot:item.UnitPrice="{ item }">
                        <div class="text-end pa-0">
                          {{ item.TypeAdvance == 1 ? item.UnitPrice : '---' }}
                        </div>
                      </template>
                    </v-data-table>
                  </v-col>
                </v-card>
              </v-col>
            </v-row>
          </v-card-text>
        </v-card>
      </v-col>
    </v-card>

    <div v-if="dialogCircuit">
      <v-dialog v-model="dialogCircuit" width="80%" persistent>
        <s-toolbar
          color="primary"
          dark
          label="Circuitos Asociados a la Operación"
          @close="dialogCircuit = false"
          close
        ></s-toolbar>
        <v-card>
          <v-container>
            <v-row>
              <v-col lg="7">
                <v-data-table
                  dense
                  item-key="AccID"
                  :items="circuits"
                  :items-per-page="-1"
                  :headers="[
                    { value: 'AccID', text: 'ID' },
                    { value: 'AccName', text: 'Circuito' },
                    {
                      value: 'actions',
                      text: 'Acciones',
                      sortable: false,
                      align: 'center',
                      width: 120,
                    },
                  ]"
                  @dblclick:row="saveWithCircuit"
                  v-model="selectedCircuit"
                  @click:row="rowClickCircuit"
                >
                  <template v-slot:item.actions="{ item }">
                    <v-tooltip bottom>
                      <template v-slot:activator="{ on }">
                        <v-btn
                          icon
                          v-on="on"
                          small
                          elevation="0"
                          @click="saveWithCircuit(item)"
                        >
                          <v-icon color="green darken-4" x-small
                            >mdi-check
                          </v-icon>
                        </v-btn>
                      </template>
                      <span>Asignar circuito</span>
                    </v-tooltip>
                  </template>
                </v-data-table>
              </v-col>
              <v-col lg="5">
                <s-crud
                  v-if="this.filterLevels.AccID != null"
                  no-toolbar
                  :config="configLevels"
                  :filter="filterLevels"
                  title="Niveles"
                />
              </v-col>
            </v-row>
          </v-container>
        </v-card>
      </v-dialog>
    </div>

    <v-dialog v-model="dialogDissaproved" max-width="500px">
      <v-card>
        <v-card-title class="headline">Esta seguro de Rechazar?</v-card-title>
        <v-card-text>
          <s-textarea
            autofocus
            label="Motivo de Rechazo"
            v-model="AtsObservation"
          />
        </v-card-text>
        <v-card-actions>
          <v-btn color="red darken-1" text @click="closeDelete">Cancelar</v-btn>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" dark @click="disapproved()"
            >confirmar</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>

<script>
import _AdvanceProducerService from "../../../services/Technicalassistance/AdvanceProducerService";
import _AdvanceProducerApprovalService from "../../../services/Technicalassistance/AdvanceProducerApprovalService";
import sArticleSearch from "@/components/Utils/Logistics/SArticleSearch";
import SSearchLotByCodSenasa from "@/components/HarvestSchedule/sSearchLotByCodSenasa.vue";
import SSelectDefinition from "@/components/Utils/SSelectDefinition.vue";
import SSelectCampaignArea from "../../../components/Utils/SSelectCampaignArea.vue";
import _sApprovalLevel from "@/services/Security/ApprovalLevelsService";
import _sAdvanceProducerApproval from "@/services/Technicalassistance/AdvanceProducerApprovalService.js";
import _WeeklyProjectionService from "../../../services/Technicalassistance/WeeklyProjectionService";
import sSelectProducerFarmLot from "@/components/TecnicalAssistence/ProducersFarms/sSelectProducerFarmLot";

export default {
  name: "AdvanceDetail",
  components: {
    sArticleSearch,
    SSearchLotByCodSenasa,
    SSelectDefinition,
    SSelectCampaignArea,
    sSelectProducerFarmLot,
  },
  props: {
    editData: {
      type: Object,
      default: () => ({}),
    },
    value: {
      type: Number,
      default: null,
    },
    isViewMode: {
      type: Boolean,
      default: false,
    },
  },
  data: () => ({
    options: [
      { value: 1, label: "INSUMOS", icon: "mdi-leaf" },
      { value: 2, label: "DINERO", icon: "mdi-cash-check" },
    ],
    objProducer: {},
    // ===== Items =====
    items: [],
    selected: [],
    article: null,
    item: {
      LsNumLine: 0,
      ApdID: 0,
      LsID: 0,
      ArtCode: "",
      Description: "",
      Quantity: 0,
      UnitPrice: 0,
      SecStatus: 1,
    },
    headersDetail: [
      { text: "Item", value: "LsNumLine", width: 80, align: "center" },
      {
        text: "Adelanto",
        value: "TypeAdvance",
        width: 80,
        align: "center",
        sortable: false,
      },
      { text: "Descripción", value: "Description", sortable: false },
      {
        text: "Total",
        value: "Quantity",
        sortable: false,
        width: 70,
        align: "center",
      },
      {
        text: "P. Unitario",
        value: "UnitPrice",
        sortable: false,
        width: 80,
        align: "center",
      },
    ],
    // ===== Fundo =====
    fundos: [],
    selectedFundo: [],
    objFundo: {},
    CodeSenasaFundo: "",
    fundoSearchKey: 0,
    itemsResponsiblesFundo: [],
    fundo: {
      ApfNumLine: 0,
      ApfID: 0,
      AdpID: 0,
      PrdID: null,
      FltID: null,
      PrdCardCodeRc: null,
      FagName: "",
      FltName: "",
      PrdText: "",
      ResponsibleName: "",
      SecStatus: 1,
    },
    headersFundos: [
      { text: "#", value: "ApfNumLine", width: 55, align: "center" },
      { text: "Fundo", value: "FagName", sortable: false },
      { text: "Lote", value: "FltName", sortable: false, width: 100 },
      { text: "Direccion", value: "FagAddress", sortable: false },
      { text: "Tipo Cultivo", value: "TypeCropText", sortable: false },
    ],
    // ===== Header =====
    advanceProducer: {
      AdpID: 0,
      CmaID: null,
      TypeAdvance: 1,
      AdpJustification: "",
      ApplicationDate: "",
      TypeCurrency: 1,
      AdpStatus: 4,
      SecStatus: 1,
    },
    data: {},
    config: {
      model: {
        service: _AdvanceProducerService,
      },
    },
    dialogCircuit: false,
    circuits: [],
    selectedCircuit: [],
    filterLevels: {},
    configLevels: {
      model: {
        AccID: "int",
        AlvID: "ID",
        SecStatus: "boleam",
        PstID: "int",
        PstName: "string",
        OddAmount: "",
        OddUnitPrice: "",
        TaxCode: "",
      },
      service: _sApprovalLevel,
      headers: [
        { text: "Cargo", value: "PstName" },
        { text: "Nivel", value: "TypeLevelText" },
      ],
    },
    approvedOption: false,
    isUserCreated: true,
    viewMode: false,
    transactionApproved: null,
    full: [],
    AtsObservation: null,
    dialogDissaproved: false,
    TasWeeklyProjectionLoteCampaign: {
      typeStatePhenologicalName: "",
      StpPercentage: null,
      DateBeginharvest: "",
      DateEndharvest: "",
      WptProjectedJabas: null,
    },
  }),
  computed: {
    isEditable() {
      return this.advanceProducer.AdpID > 0;
    },
    user() {
      return this.$fun.getUserInfo();
    },
  },
  watch: {
    article(item) {
      this.item.ArtCode = item ? item.ArtCode : "";
      this.item.Description = item ? item.ArtName : "";
      this.item.LsID = 0;
      console.log("article", item);
    },
    "advanceProducer.TypeAdvance"(value, oldvalue) {
      this.item.LsID = 0;
      this.item.Description = "";
      if (this.items.length > 0) {
        this.items = this.items.filter((x) => x.TypeAdvance == value);
      }
    },
    "advanceProducer.CmaID"() {
      if (this.fundo && this.fundo.FltID) {
        this.updateWeeklyProjection();
      }
    },
    objProducer(val) {
      if (val && val.PrdID) {
        this.advanceProducer.PrdID = val.PrdID;
      } else {
        this.advanceProducer.PrdID = null;
      }
    },
    editData: {
      immediate: true,
      handler(item) {
        if (Object.keys(item).length > 0) {
          console.log("editData en watcher", item);
          this.advanceProducer = { ...item };
          this.advanceProducer.AdpID = item.AdpID;
          this.advanceProducer.CmaID = item.CmaID;
          this.advanceProducer.TypeAdvance = item.TypeAdvance;
          this.advanceProducer.AdpStatus = item.AdpStatus;
          this.advanceProducer.ApplicationDate = item.ApplicationDate;
          this.advanceProducer.SecStatus = item.SecStatus;
          this.advanceProducer.AdpJustification = item.AdpJustification;
          this.advanceProducer.Observation = item.Observation;
          this.advanceProducer.TypeCurrency = item.TypeCurrency || 1;
          this.advanceProducer.PrdCardName = item.PrdCardName;


          this.objProducer = {
            PrdID: item.PrdID,
            PrdCardName: item.PrdCardName || item.PrdText || "",
          };

          // Cargar fundos desde AdvanceProducerFarmLot
          if (
            item.AdvanceProducerFarmLot &&
            item.AdvanceProducerFarmLot.length > 0
          ) {
            this.fundos = item.AdvanceProducerFarmLot.map((f, idx) => ({
              ...f,
              ApfNumLine: f.ApfID || idx + 1,
              ApfID: f.ApfID || 0,
              AdpID: f.AdpID || 0,
              PrdID: f.PrdID,
              FltID: f.FltID,
              PrdCardCodeRc: f.PrdCardCodeRc,
              FagName: f.FagName || "",
              FltName: f.FltName || "",
              PrdText: f.PrdCardName || f.PrdText || "",
              ResponsibleName:
                f.PrdCardCodeRcFullName || f.ResponsibleName || "",
              SecStatus: f.SecStatus !== undefined ? f.SecStatus : 1,
            }));
          }

          // Cargar items
          if (
            item.AdvanceProducerDetail &&
            item.AdvanceProducerDetail.length > 0
          ) {
            this.items = item.AdvanceProducerDetail.map((d) => ({
              LsNumLine: d.ApdID,
              ApdID: d.ApdID,
              LsID: d.LsID,
              ArtCode: d.ArtCode,
              Description: d.Description,
              DedDescription: d.DedDescription,
              Quantity: d.Quantity,
              UnitPrice: d.UnitPrice,
              TypeAdvance: d.TypeAdvance,
              SecStatus: d.SecStatus,
            }));
          }

          if (this.isViewMode) {
            this.viewMode = true;
            this.isUserCreated = false;
          } else {
            this.viewMode = false;
            this.isUserCreated = true;
          }
        }
      },
    },
  },
  methods: {
    async updateWeeklyProjection() {
      if (!this.fundo.FltID || !this.advanceProducer.CmaID) {
        this.TasWeeklyProjectionLoteCampaign = {};
        return;
      }
      try {
        const response =
          await _WeeklyProjectionService.TasWeeklyProjectionLoteCampaign(
            this.fundo.FltID,
            this.advanceProducer.CmaID,
            this.$fun.getUserID(),
          );
        this.TasWeeklyProjectionLoteCampaign = response.data || {};
      } catch (error) {
        console.error("Error fetching weekly projection:", error);
        this.TasWeeklyProjectionLoteCampaign = {};
      }
    },
    // ===== Métodos de Fundo =====
    async searchSenasaFundo(item) {
      console.log("item", item);
      // Guard: si estamos cargando un fundo por edición programática, ignoramos el evento
      if (this._skipSearchFundo) return;
      if(this.advanceProducer.PrdID == null && item != null){
        this.$fun.alert("Seleccionar un Productor", "warning");
        return;
      }
      if (item != null && item.PrdID != this.advanceProducer.PrdID) {
        this.$fun.alert("Seleccionar un Lote del Productor seleccionado", "warning");
        return;
      }

      if (item) {
        this.$nextTick().then(async () => {
          this.objFundo = { ...item };
          this.fundo.PrdID = item.PrdID;
          this.fundo.FltID = item.FltID;
          this.fundo.FagName = item.FagName || "";
          this.fundo.FltName = item.FltName || "";
          this.fundo.PrdText = item.PrdText || item.FagName || "";
          this.loadResponsiblesFundo();

          await this.updateWeeklyProjection();
          // console.log("datos fundo");
          // console.log(this.objFundo);
          // console.log("datos proyecioon semana");
          // console.log(this.TasWeeklyProjectionLoteCampaign);
        });
      } else {
        this.itemsResponsiblesFundo = [];
        this.objFundo = {};
        this.fundo.PrdID = null;
        this.fundo.FltID = null;
        this.fundo.FagName = "";
        this.fundo.FltName = "";
        this.fundo.PrdText = "";
        this.fundo.PrdCardCodeRc = null;
        this.TasWeeklyProjectionLoteCampaign = {};
      }
    },
    loadResponsiblesFundo() {
      _AdvanceProducerService
        .getResponsibles({ FltID: this.fundo.FltID }, this.$fun.getUserID())
        .then((r) => {
          this.itemsResponsiblesFundo = r.status == 200 ? r.data : [];
          if (
            this.itemsResponsiblesFundo.length > 0 &&
            !this.fundo.PrdCardCodeRc
          ) {
            this.fundo.PrdCardCodeRc = this.itemsResponsiblesFundo[0].FrcID;
          }
        })
        .catch((error) => {
          console.error("Error al cargar responsables de fundo:", error);
        });
    },
    clearFormFundo() {
      this.fundo = {
        ApfNumLine: 0,
        ApfID: 0,
        AdpID: 0,
        PrdID: null,
        FltID: null,
        PrdCardCodeRc: null,
        FagName: "",
        FltName: "",
        PrdText: "",
        ResponsibleName: "",
        SecStatus: 1,
      };
      this.objFundo = {};
      this.CodeSenasaFundo = "";
      this.fundoSearchKey++; // Fuerza re-montaje del componente de búsqueda
      this.itemsResponsiblesFundo = [];
      this.selectedFundo = [];
      this.TasWeeklyProjectionLoteCampaign = {};
    },
    rowClickFundo(item) {
      this.selectedFundo = [item];
    },
    isFundoEditable() {
      return this.selectedFundo.length > 0 && this.viewMode == false;
    },
    editFundo() {
      if (this.selectedFundo.length > 0) {
        const f = this.selectedFundo[0];
        // Bloquear searchSenasaFundo mientras asignamos por edición
        this._skipSearchFundo = true;
        this.CodeSenasaFundo = f.FltID;
        this.fundo = { ...f };
        this.objFundo = {
          ...f,
          PrdText: f.PrdText,
          FagName: f.FagName,
          FltName: f.FltName,
          PrdID: f.PrdID,
          FltID: f.FltID,
        };
        this.TasWeeklyProjectionLoteCampaign = {
          typeStatePhenologicalName: f.typeStatePhenologicalName,
          StpPercentage: f.StpPercentage,
          DateBeginharvest: f.DateBeginHarvest,
          DateEndharvest: f.DateEndHarvest,
          WptProjectedJabas: f.WptProjectedJabas,
        };
        this.loadResponsiblesFundo();
        this.$nextTick(() => {
          this._skipSearchFundo = false;
        });
      }
    },
    addFundo() {
      if (!this.fundo.FltID) {
        this.$fun.alert("Seleccionar un lote / fundo", "warning");
        return;
      }
      if (!this.fundo.PrdCardCodeRc) {
        this.$fun.alert("Seleccionar Responsable por Cobrar", "warning");
        return;
      }
      // Verificar duplicado (solo entre los activos)
      if (
        this.fundo.ApfNumLine === 0 &&
        this.fundos.find(
          (x) => x.FltID == this.fundo.FltID && x.SecStatus !== 0,
        )
      ) {
        this.$fun.alert("Este lote ya fue agregado", "warning");
        return;
      }
      const resp = this.itemsResponsiblesFundo.find(
        (x) => x.FrcID === this.fundo.PrdCardCodeRc,
      );
      const ResponsibleName = resp ? resp.FullName : "";
      const UsrCreateID = this.$fun.getUserID();
      const activeLines = this.fundos.filter((f) => f.SecStatus !== 0);
      const maxLine =
        activeLines.length > 0
          ? Math.max(...activeLines.map((f) => f.ApfNumLine))
          : 0;
      let TasFundo = {
        ...this.fundo,
        ...this.objFundo,
        ...this.TasWeeklyProjectionLoteCampaign,
        ResponsibleName,
        UsrCreateID,
        AdpID: this.advanceProducer.AdpID > 0 ? this.advanceProducer.AdpID : 0,
        ApfNumLine:
          this.fundo.ApfNumLine > 0 ? this.fundo.ApfNumLine : maxLine + 1,
        SecStatus: 1,
      };
      if (this.fundo.ApfNumLine > 0) {
        // Modo edición: actualizar en el array local
        this.fundos = this.fundos.map((x) =>
          x.ApfNumLine == TasFundo.ApfNumLine ? { ...TasFundo } : x,
        );
      } else {
        // Modo agregar: insertar en el array local
        this.fundos.push(TasFundo);
      }
      this.clearFormFundo();
    },
    removeFundo() {
      if (this.selectedFundo.length > 0) {
        const fundoRemove = this.selectedFundo[0];
        this.$fun
          .alert("Seguro de Eliminar Fundo?", "question")
          .then((result) => {
            if (result.value) {
              // Marcar como eliminado (SecStatus=0); se ocultará en la tabla
              // pero se enviará en el payload al guardar para que el backend lo elimine
              this.fundos = this.fundos.map((x) =>
                x.ApfNumLine == fundoRemove.ApfNumLine
                  ? { ...x, SecStatus: 0 }
                  : x,
              );
              this.selectedFundo = [];
              this.clearFormFundo();
            }
          });
      }
    },
    // ===== Métodos de Items =====
    searchSenasa() {
      // Mantenido por compatibilidad, ya no se usa en el header
    },
    clearFormDetail() {
      this.item = {
        LsNumLine: 0,
        ApdID: 0,
        LsID: 0,
        ArtCode: "",
        Description: "",
        Quantity: 0,
        UnitPrice: 0,
        SecStatus: 1,
      };
      this.article = null;
      this.selected = [];
    },
    clearForm() {
      this.advanceProducer = {
        AdpID: 0,
        CmaID: null,
        TypeAdvance: 1,
        AdpJustification: "",
        ApplicationDate: "",
        TypeCurrency: 1,
        AdpStatus: null,
        SecStatus: 1,
      };
      this.items = [];
      this.fundos = [];
      this.objProducer = {};
      this.clearFormFundo();
    },
    edit() {
      if (this.selected.length > 0) {
        this.item = { ...this.selected[0] };
        this.article = {
          ArtCode: this.selected[0].ArtCode,
          ArtName: this.selected[0].Description,
        };
      }
    },
    add() {
      const TypeAdvance = this.advanceProducer.TypeAdvance.toString().trim();

      if (
        TypeAdvance == 1 &&
        (this.item.ArtCode == undefined ||
          this.item.ArtCode == null ||
          this.item.ArtCode.toString().trim() == "")
      ) {
        this.$fun.alert("Seleccionar insumo", "warning");
        return;
      }
      if (TypeAdvance == 2 && this.item.Description.toString().trim() == "") {
        this.$fun.alert("Agregar Descripción", "warning");
        return;
      }
      // Verificar duplicado (solo entre los activos)
      if (
        this.item.LsNumLine == 0 &&
        this.items.find(
          (x) =>
            x.Description.toString().toLowerCase() ==
              this.item.Description.toString().toLowerCase() &&
            x.SecStatus !== 0,
        )
      ) {
        this.$fun.alert("Descripción ya fue agregada", "warning");
        return;
      }
      this.item.Quantity = parseFloat(this.item.Quantity);
      if (
        typeof this.item.Quantity !== "number" ||
        isNaN(this.item.Quantity) ||
        this.item.Quantity <= 0
      ) {
        console.log("Cantidad inválida:", this.item.Quantity);

        let msg = TypeAdvance == 1 ? "Cantidad" : "Monto";
        this.$fun.alert(msg + " debe ser mayor a cero", "warning");
        this.$refs.LsQuantity.focus();
        return;
      }

      this.item.UnitPrice = parseFloat(this.item.UnitPrice || 0);
      if (
        TypeAdvance == 1 &&
        (typeof this.item.UnitPrice !== "number" ||
          isNaN(this.item.UnitPrice) ||
          this.item.UnitPrice <= 0)
      ) {
        this.$fun.alert("El Precio Unitario debe ser mayor a cero", "warning");
        this.$refs.LsUnitPrice.focus();
        return;
      }

      const activeLines = this.items.filter((i) => i.SecStatus !== 0);
      const maxLine =
        activeLines.length > 0
          ? Math.max(...activeLines.map((i) => i.LsNumLine))
          : 0;
      const UsrCreateID = this.$fun.getUserID();
      let TasAdvanceProducerDetail = {
        ...this.item,
        UsrCreateID,
        AdpID: this.advanceProducer.AdpID > 0 ? this.advanceProducer.AdpID : 0,
        TypeAdvance: this.advanceProducer.TypeAdvance,
        LsNumLine: this.item.LsNumLine > 0 ? this.item.LsNumLine : maxLine + 1,
        SecStatus: 1,
        ArtCode: this.item.ArtCode ? this.item.ArtCode : "",
        LsID: null, // Asegurar LsID en 0
      };

      if (this.item.LsNumLine > 0) {
        // Modo edición: actualizar en el array local
        this.items = this.items.map((x) =>
          x.LsNumLine == this.item.LsNumLine
            ? { ...TasAdvanceProducerDetail }
            : x,
        );
      } else {
        // Modo agregar: insertar en el array local
        this.items.push(TasAdvanceProducerDetail);
      }
      this.clearFormDetail();
    },
    removeItem() {
      if (this.selected.length > 0) {
        let itemRemove = this.selected[0];
        this.$fun
          .alert("Seguro de Eliminar Registro?", "question")
          .then((result) => {
            if (result.value) {
              // Marcar como eliminado (SecStatus=0); se ocultará en la tabla
              // pero se enviará en el payload al guardar para que el backend lo elimine
              this.items = this.items.map((x) =>
                x.LsNumLine == itemRemove.LsNumLine
                  ? { ...x, SecStatus: 0 }
                  : x,
              );
              this.selected = [];
              this.clearFormDetail();
            }
          });
      }
    },
    rowClick: function (item) {
      console.log("rowclick item:", item);

      this.selected = [item];
    },
    async save() {
      console.log("save advanceProducer", this.advanceProducer);

      if (
        this.advanceProducer.ApplicationDate == undefined ||
        this.advanceProducer.ApplicationDate.toString().trim() == ""
      ) {
        this.$fun.alert("Seleccionar Fecha", "warning");
        return;
      }
      if (this.fundos.length == 0) {
        this.$fun.alert("Agregar al menos un Fundo", "warning");
        return;
      }
      if (
        this.advanceProducer.CmaID == undefined ||
        this.advanceProducer.CmaID <= 0
      ) {
        this.$fun.alert("Seleccionar campaña", "warning");
        return;
      }
      if (
        this.advanceProducer.AdpJustification == undefined ||
        this.advanceProducer.AdpJustification.toString().trim() == ""
      ) {
        this.$fun.alert("Ingresar justificación", "warning");
        this.$refs.APJustification.focus();
        return;
      }
      if (this.items.length == 0) {
        this.$fun.alert("Agregar detalle de item", "warning");
        return;
      }

      const requestID = this.$fun.getUserID();
      const advanceProducer = {
        ...this.advanceProducer,
        UsrCreateID: requestID,
        AdvanceProducerDetail: this.items,
        AdvanceProducerFarmLot: this.fundos,
      };
      this.advanceProducer = { ...advanceProducer };

      const obj = {
        UsrCreateID: this.$fun.getUserID(),
        TypeApproval: 3,
        TransactionID: 1,
        DocEntry:
          this.advanceProducer.AdpID > 0 ? this.advanceProducer.AdpID : 0,
      };

      const circuitsResponse = await _AdvanceProducerService.getCircuits(
        obj,
        requestID,
      );

      if (circuitsResponse.status == 200 && circuitsResponse.data.length > 0) {
        this.circuits = circuitsResponse.data;
        this.dialogCircuit = true;
      } else {
        this.saveWithCircuit();
      }
    },

    isItemEditable() {
      return this.selected.length > 0 && this.viewMode == false;
    },
    rowClickCircuit: function (item, row) {
      this.selectedCircuit = [item];
      this.filterLevels = { AccID: item.AccID };
    },
    saveWithCircuit() {
      console.log("advanceProducer", this.advanceProducer);

      const isUpdate = this.advanceProducer.AdpID > 0;
      const message = isUpdate
        ? "Seguro de Actualizar Registro?"
        : "Seguro de Guardar Registro?";
      const successMessage = isUpdate
        ? "Actualizado correctamente."
        : "Registrado correctamente.";

      if (isUpdate) {
        this.advanceProducer.AdpStatus = 4;
      }

      this.$fun.alert(message, "question").then((result) => {
        if (result.value) {
          this.advanceProducer.AccID = this.selectedCircuit[0]?.AccID || null;
          this.advanceProducer.UsrCreateID = this.$fun.getUserID();
          this.advanceProducer.UsrUpdateID = this.$fun.getUserID();
          // Asegurar que los fundos van en el payload
          this.advanceProducer.AdvanceProducerFarmLot = this.fundos;
          _AdvanceProducerService
            .save(this.advanceProducer, this.$fun.getUserID())
            .then((res) => {
              if (res.status == 200) {
                this.$emit("close");
                this.$fun.alert(successMessage, "success");
                this.clearForm();
                this.clearFormDetail();
              }
            })
            .catch((error) => {
              console.error("Error al guardar:", error);
              this.$fun.alert("Error al guardar el registro.", "error");
            });
        }
      });
    },
    approved() {
      this.full = [];
      this.transactionApproved.AtsStatus = 2;
      this.transactionApproved.UsrCreateID = this.$fun.getUserID();
      this.full.push(this.transactionApproved);

      this.saveApproval(this.full, 1);
    },
    disapproved() {
      this.full = [];
      this.transactionApproved.AtsStatus = 3;
      this.transactionApproved.UsrCreateID = this.$fun.getUserID();
      this.transactionApproved.AtsObservation = this.AtsObservation;
      this.full.push(this.transactionApproved);

      this.saveApproval(this.full, 2);
    },
    closeDelete() {
      this.dialogDissaproved = false;
      this.AtsObservation = "";
    },
    saveApproval(item, transaction) {
      console.log("item", item);
      this.$fun.alert("Confirmar Operación?", "question").then((r) => {
        if (r.value) {
          var message;
          if (transaction == 1) {
            message = "Guardado Correctamente";
          } else {
            message = "Actualizado Correctamente";
          }

          _sAdvanceProducerApproval
            .save(item, this.$fun.getUserID())
            .then((r) => {
              this.$fun.alert(message, "success");
              this.$emit("close");
            });
        }
      });
    },
  },
  created() {
    console.log("this.value", this.value);
    if (this.value != null && this.value > 0) {
      _AdvanceProducerApprovalService
        .byID({ AdpID: this.value }, this.$fun.getUserID())
        .then((r) => {
          let data = r.data;
          if (Object.keys(data).length > 0) {
            this.advanceProducer = { ...data };
            this.advanceProducer.AdpID = data.AdpID;
            this.advanceProducer.CmaID = data.CmaID;
            this.advanceProducer.AdpStatus = data.AdpStatus;
            this.advanceProducer.ApplicationDate = data.ApplicationDate;
            this.advanceProducer.TypeAdvance = data.TypeAdvance || 1;
            this.advanceProducer.SecStatus = data.SecStatus;

            this.objProducer = {
              PrdID: data.PrdID,
              PrdCardName: data.PrdCardName || data.PrdText || "",
            };

            // Cargar fundos

            const reqID = this.$fun.getUserID();
            const paramPg = {
              filter: {},
              draw: 1,
              start: 0,
              length: -1,
              order: [{ dir: "asc", column: "" }],
              searchText: "",
            };
            _AdvanceProducerService
              .getAdvanceProducerFarmLots(paramPg, this.value, reqID)
              .then((res) => {
                if (res.status == 200 && res.data && res.data.data) {
                  this.fundos = res.data.data.map((f, idx) => ({
                    ...f,
                    ApfNumLine: f.ApfID || idx + 1,
                    ApfID: f.ApfID || 0,
                    AdpID: f.AdpID || 0,
                    PrdID: f.PrdID,
                    FltID: f.FltID,
                    PrdCardCodeRc: f.PrdCardCodeRc,
                    FagName: f.FagName || "",
                    FltName: f.FltName || "",
                    PrdText: f.PrdCardName || f.PrdText || "",
                    ResponsibleName:
                      f.PrdCardCodeRcFullName || f.ResponsibleName || "",
                    SecStatus: f.SecStatus !== undefined ? f.SecStatus : 1,
                  }));
                }
              });

            // Cargar items
            if (
              data.AdvanceProducerDetail &&
              data.AdvanceProducerDetail.length > 0
            ) {
              this.items = data.AdvanceProducerDetail.map((item) => ({
                ...item,
                LsNumLine: item.ApdID,
                ApdID: item.ApdID,
                LsID: item.LsID,
                ArtCode: item.ArtCode,
                Description: item.Description,
                DedDescription: item.DedDescription,
                Quantity: item.Quantity,
                UnitPrice: item.UnitPrice || 0,
                TypeAdvance: item.TypeAdvance || data.TypeAdvance,
                SecStatus: item.SecStatus,
              }));
            }

            if (this.advanceProducer.Transaction != null)
              if (this.advanceProducer.Transaction.UsersApproved.length > 0)
                if (
                  this.advanceProducer.Transaction.UsersApproved.find(
                    (x) => x.UsrID == this.$fun.getUserID(),
                  )
                )
                  if (this.advanceProducer.AdpStatus == 4)
                    this.approvedOption = true;

            if (
              this.advanceProducer.UsrCreateID == this.$fun.getUserID() &&
              this.advanceProducer.AdpStatus == 3
            ) {
              this.viewMode = false;
              this.isUserCreated = true;
            } else {
              this.viewMode = true;
              this.isUserCreated = false;
            }
          }

          this.transactionApproved = r.data.Transaction;
        });
    }
  },
};
</script>

<style scoped>
/* Contenedor de botones */
.control {
  position: relative;
  display: flex;
  width: 100%;
  border-radius: 0.925rem;
  justify-content: space-between;
  z-index: 1;
  background: transparent !important;
  box-shadow: none !important;
}

/* Cada botón */
.seg-btn {
  flex: 1 1 0;
  min-width: 0;
  /* border-radius: 0.625rem; */
  transition: color 0.2s ease;
  justify-content: center;
  padding: 0.365rem !important;
}

/* Usamos atributo aria-pressed ya presente para detectar el activo */
.seg-btn[aria-pressed="true"] {
  background-color: var(--v-light-blue, #1976d2);
  color: white !important;
  box-shadow: 0 2px 6px rgba(0, 0, 0, 0.12);
}

.seg-btn[aria-pressed="true"] .v-icon {
  color: white !important;
}
</style>
