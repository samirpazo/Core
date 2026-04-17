<template>
  <v-dialog
    v-model="dialog"
    fullscreen
    persistent
    scrollable
  >
    <v-card>
      <!-- Header -->
      <v-card-title class="primary white--text pa-4">
        <div class="d-flex align-center justify-space-between" style="width: 100%;">
          <div class="d-flex align-center">
            <v-icon color="white" class="mr-3" large>mdi-account-group</v-icon>
            <div>
              <h2 class="mb-0">Formato de Visita a Productores</h2>
              <span class="subtitle-1 opacity-80">Sunshine - Sistema de Gestión</span>
            </div>
          </div>
          <div class="text-right">
            <div class="caption">CÓDIGO: SIG-CA</div>
            <div class="caption">Versión: 1</div>
            <div class="caption">Fecha de Creación: 19/08/2025</div>
            <div class="caption">Fecha de Actualización: 19/08/2025</div>
          </div>
        </div>
      </v-card-title>

      <!-- Content -->
      <v-card-text class="pa-0">
        <v-container fluid class="pa-6">
          
          <!-- PRIMERA PARTE: Datos Generales -->
          <div class="info-card mb-6">
            <div class="info-header">
              <v-icon small class="mr-2">mdi-clipboard-text-outline</v-icon>
              <span class="info-title">Datos Generales</span>
            </div>
            <div class="info-content" style="margin-bottom: 10px;">
              <v-row class="d-flex align-center justify-space-between">
                <v-col cols="12" md="2" class="s-col-form">
                    <!-- <s-text
                      v-model="form.id"
                      label="ID"
                    ></s-text> -->
                    <s-search-lot-by-cod-senasa
                        ref="searchLotSenasa"
                        v-model="form.FltID"
                        @searchSenasa="searchSenasa($event)"
                    />
                </v-col>
                <v-col cols="12" md="2" class="s-col-form">
                    <s-date
                      v-model="form.VtpDate"
                      label="Fecha"
                    ></s-date>
                </v-col>
              </v-row>

              <v-row>
                <v-col cols="12" md="10" class="s-col-form">
                    <s-text
                      v-model="form.PrdCardName"
                      label="Productor"
                      readonly
                    ></s-text>
                </v-col>
                <v-col cols="12" md="2" class="s-col-form">
                    <s-text
                      v-model="form.FlpPhone"
                      label="Celular"
                      readonly
                    ></s-text>
                </v-col>
              </v-row>

              <v-row>
                <v-col cols="12" md="8" class="s-col-form">
                    <s-text
                      v-model="form.FagName"
                      label="Fundo"
                      readonly
                    ></s-text>
                </v-col>
                <v-col cols="12" md="2" class="s-col-form">
                    <s-text
                      v-model="form.FltHectaresFull"
                      label="Área (Has)"
                      readonly
                    ></s-text>
                </v-col>
                <v-col cols="12" md="2" class="s-col-form">
                    <s-text
                      v-model="form.FltVolume"
                      label="TM/Ha"
                      readonly
                    ></s-text>
                </v-col>
              </v-row>
            
              <v-row>
                <v-col cols="12" md="8" class="s-col-form">
                    <s-text
                    v-model="form.FagAddress"
                    label="Dirección"
                    readonly
                    ></s-text>
                </v-col>
                <v-col cols="12" md="2" class="s-col-form">
                  <s-text
                    v-model="form.ZonIDText"
                    label="Zona"
                    readonly
                  ></s-text>
                </v-col>
                <v-col cols="12" md="2" class="s-col-form">
                  <s-text
                    v-model="form.SzoIDText"
                    label="Sub Zona"
                    readonly
                  ></s-text>
                </v-col>
              </v-row>

              <v-row>
                <v-col cols="12" md="3" class="s-col-form">
                  <s-text
                    v-model="form.CultiveText"
                    label="Cultivo"
                    readonly
                  ></s-text>
                </v-col>
                <v-col cols="12" md="2" class="s-col-form">
                  <s-text
                    v-model="form.VrtIDText"
                    label="Variedad"
                    readonly
                  ></s-text>
                </v-col>
                <v-col cols="12" md="3" class="s-col-form">
                  <s-text
                    v-model="form.TypeCropText"
                    label="Tipo"
                    readonly
                  ></s-text>
                </v-col>
                <v-col cols="12" md="2" class="s-col-form">
                  <s-text
                    v-model="form.FltName"
                    label="Lote"
                    readonly
                  ></s-text>
                </v-col>
                <v-col cols="12" md="2" class="s-col-form">
                  <s-text
                    v-model="form.VtpPlants"
                    label="N° Plantas"
                    readonly
                  ></s-text>
                </v-col>
              </v-row>
            </div>
          </div>

          <!-- SEGUNDA PARTE: Producción y Cosecha -->
          <div class="info-card mb-6">
            <div class="info-header">
                <v-icon small class="mr-2">mdi-chart-line</v-icon>
                <span class="info-title">Producción y Cosecha</span>
            </div>
            <div class="info-content">
                <v-row>
                <!-- Columna izquierda con los 3 campos principales -->
                <v-col cols="12" md="8">
                    <!-- Producción Estimada -->
                    <v-row>
                    <v-col cols="12">
                        <s-text
                            label="Producción Estimada (Toneladas):"    
                            v-model="form.VtpEstimatedProduction"
                            type="decimal"
                            :maxDecimal="2"
                            :min="0"
                            suffix="Toneladas"
                        ></s-text>
                    </v-col>
                    </v-row>

                    <!-- Potencial de Crecimiento -->
                    <v-row class="mt-4">
                    <v-col cols="12">
                        <s-textarea
                            label="El fundo tiene potencial de crecimiento (Detallar):"
                            v-model="form.VtpGrowthPotential"
                        ></s-textarea>
                    </v-col>
                    </v-row>

                    <!-- Segmentación de Precios -->
                    <v-row class="mt-4">
                    <v-col cols="12">
                        <div class="info-row">
                            <span class="info-label" style="margin-bottom: 0;">¿Desea segmentación de precios?</span>
                            <v-radio-group
                                v-model="form.VtpPriceSegmentation"
                                row
                                dense
                                hide-details
                                style="margin: 0; padding: 0;"
                            >
                                <v-radio label="Sí" value="1"></v-radio>
                                <v-radio label="No" value="0"></v-radio>
                            </v-radio-group>
                            <s-text
                                label="Motivo"
                                v-model="form.VtpSegmentationReason"
                            ></s-text>
                        </div>
                    </v-col>
                    </v-row>
                </v-col>

                <!-- Columna derecha con Periodo de Cosecha (row-span) -->
                <v-col cols="12" md="4" class="d-flex flex-column">
                    <div class="info-row h-100">
                    <span class="info-label">Periodo de Cosecha:</span>
                    <div class="mt-2 flex-grow-1 d-flex flex-column justify-space-around">
                        <div
                            v-for="(periodo, index) in form.TasHarvestPeriods"
                            :key="index"
                            class="mb-3"
                        >
                            <div class="d-flex align-center justify-space-between">
                                <v-chip class="mr-2" small outlined>
                                {{ periodo.name }}
                                </v-chip>

                                <s-text
                                v-model="periodo[periodo.field]"
                                type="decimal"
                                :maxDecimal="2"
                                :min="0"
                                suffix="%"
                                dense
                                outlined
                                hide-details
                                class="info-input flex-grow-0"
                                style="max-width: 80px;"
                                />
                            </div>
                        </div>
                    </div>
                    </div>
                </v-col>
                </v-row>
            </div>
            </div>

          <!-- TERCERA PARTE: Empresas con las que negocia -->
          <div class="info-card mb-6">
            <div class="info-header">
              <v-icon small class="mr-2">mdi-domain</v-icon>
              <span class="info-title">Empresas de Negociación</span>
            </div>
            <div class="info-content">
              <div class="info-row mb-4">
                <span class="info-label">Con qué empresas negocia su fruta y en qué porcentajes:</span>
                <div class="mt-3">
                  <v-data-table
                    :headers="companiesHeaders"
                    :items="empresasActivas"
                    class="elevation-1"
                    hide-default-footer
                    disable-pagination
                  >
                    <template v-slot:item.NcsName="{ item, index }">
                      <s-text
                        v-model="item.NcsName"
                        style="margin: 5px;"
                      ></s-text>
                    </template>
                    <template v-slot:item.NcsPercentage="{ item }">
                      <s-text
                        v-model="item.NcsPercentage"
                        type="decimal"
                        :maxDecimal="2"
                        :min="0"
                        suffix="%"
                        dense
                        hide-details
                        style="margin: 5px;"
                      ></s-text>
                    </template>
                    <template v-slot:item.NcsBenefits="{ item }">
                      <s-text
                        v-model="item.NcsBenefits"
                        dense
                        hide-details
                        style="margin: 5px;"
                      ></s-text>
                    </template>
                    <template v-slot:item.Actions="{ index }">
                      <v-btn
                        icon
                        small
                        color="red"
                        @click="removeEmpresa(index)"
                        :disabled="form.TasNegotiationCompanies.length <= 1"
                      >
                        <v-icon small>mdi-delete</v-icon>
                      </v-btn>
                    </template>
                  </v-data-table>
                  
                  <v-btn
                    small
                    color="primary"
                    outlined
                    class="mt-2"
                    @click="addEmpresa"
                  >
                    <v-icon small left>mdi-plus</v-icon>
                    Agregar Empresa
                  </v-btn>

                  <s-text
                    style="margin-top: 5px;"
                    v-model="form.VtpOtherCompanies"
                    label="Otros:"
                    dense
                    outlined
                    hide-details
                  ></s-text>
                </div>
              </div>
            </div>
          </div>

          <!-- CUARTA PARTE: Sunshine y Calidad -->
          <div class="info-card mb-6">
            <div class="info-header">
              <v-icon small class="mr-2">mdi-star-circle</v-icon>
              <span class="info-title">Sunshine y Calidad</span>
            </div>
            <div class="info-content">
              <v-row>
                <v-col cols="12" md="6">
                  <div class="info-row">
                    <span class="info-label">¿Qué % de su producción vende a Sunshine?</span>
                    <div class="d-flex align-center mt-2">
                      <s-text
                        v-model="form.VtpSunshinePercentage"
                        type="decimal"
                        :maxDecimal="2"
                        :min="0"
                        suffix="%"
                        label="Porcentaje"
                        dense
                        outlined
                        hide-details
                        class="info-input mr-3"
                        style="max-width: 100px;"
                      ></s-text>
                      <s-text
                        v-model="form.VtpSunshineCommentary"
                        label="Comentario"
                        dense
                        outlined
                        hide-details
                        style="width: 100%;"
                      ></s-text>
                    </div>
                  </div>
                </v-col>
                <v-col cols="12" md="6">
                  <div class="info-row">
                    <span class="info-label">Calidad de la Fruta:</span>
                    <v-radio-group
                      v-model="form.VtpQualityFruit"
                      row
                      dense
                      hide-details
                      class="mt-2"
                    >
                      <v-radio label="Excelente" value="1"></v-radio>
                      <v-radio label="Buena" value="2"></v-radio>
                      <v-radio label="Regular" value="3"></v-radio>
                    </v-radio-group>
                  </div>
                </v-col>
              </v-row>

              <!-- Empaque de Fruta -->
              <div class="info-row mt-4">
                <span class="info-label">Empaque de Fruta:</span>
                <v-row dense class="mt-2">
                  <v-col
                    v-for="(empaque, index) in form.TasTypesOfPackaging"
                    :key="index"
                    cols="12"
                    md="3"
                  >
                    <div class="d-flex align-center">
                      <s-text
                        v-model="empaque.name"
                        label="Tipo"
                        dense
                        outlined
                        hide-details
                        class="info-input mr-2"
                        readonly
                      ></s-text>
                      <s-text
                        label="Porcentaje"
                        v-model="empaque[empaque.field]"
                        type="decimal"
                        :maxDecimal="2"
                        :min="0"
                        suffix="%"
                        dense
                        outlined
                        hide-details
                        class="info-input"
                        style="max-width: 80px;"
                      ></s-text>
                      <!-- <v-btn
                        icon
                        small
                        color="red"
                        class="ml-2"
                        @click="removeEmpaque(index)"
                        :disabled="form.TasTypesOfPackaging.length <= 1"
                      >
                        <v-icon small>mdi-delete</v-icon>
                      </v-btn> -->
                    </div>
                  </v-col>
                </v-row>
                <!-- <v-btn
                  small
                  color="primary"
                  outlined
                  class="mt-2"
                  @click="addEmpaque"
                >
                  <v-icon small left>mdi-plus</v-icon>
                  Agregar Empaque
                </v-btn> -->
              </div>
            </div>
          </div>

          <!-- QUINTA PARTE: Factores de Decisión -->
          <div class="info-card mb-6">
            <div class="info-header">
              <v-icon small class="mr-2">mdi-check-circle-outline</v-icon>
              <span class="info-title">Factores de Decisión</span>
            </div>
            <div class="info-content">
              <div class="info-row">
                <span class="info-label">Factores de Decisión de Venta:</span>
                <div class="mt-3">
                  <v-row>
                    <v-col
                      v-for="(factor, index) in form.TasDecisionFactors"
                      :key="index"
                      cols="12"
                      md="4"
                    >
                      <v-checkbox
                        v-model="factor[factor.field]"
                        :label="factor.name"
                        dense
                        hide-details
                      ></v-checkbox>
                    </v-col>
                  </v-row>
                  <s-text
                    v-model="form.VtpOtherDecisionFactor"
                    label="Otro:"
                    dense
                    outlined
                    hide-details
                    class="mt-3"
                  ></s-text>
                </div>
              </div>
            </div>
          </div>

          <!-- SEXTA PARTE: Ventajas de Sunshine -->
          <div class="info-card mb-6">
            <div class="info-header">
              <v-icon small class="mr-2">mdi-trophy-outline</v-icon>
              <span class="info-title">Ventajas de Sunshine</span>
            </div>
            <div class="info-content">
              <div class="info-row">
                <span class="info-label">¿Qué ventajas tiene Sunshine respecto a la competencia?</span>
                <div class="mt-3">
                  <s-textarea
                    v-for="(ventaja, index) in ventajasActivas"
                    :key="index"
                    v-model="ventaja.SasComment"
                    :label="`Ventaja ${index + 1}`"
                    dense
                    outlined
                    hide-details
                    :rows="2"
                    class="info-input mb-2"
                    append-icon="mdi-delete"
                    @click:append="removeVentaja(index)"
                  ></s-textarea>
                  <v-btn
                    small
                    color="primary"
                    outlined
                    @click="addVentaja"
                  >
                    <v-icon small left>mdi-plus</v-icon>
                    Agregar Ventaja
                  </v-btn>
                </div>
              </div>
            </div>
          </div>

          <!-- SÉPTIMA PARTE: Oportunidades de Mejora -->
          <div class="info-card mb-6">
            <div class="info-header">
              <v-icon small class="mr-2">mdi-lightbulb-outline</v-icon>
              <span class="info-title">Oportunidades de Mejora</span>
            </div>
            <div class="info-content">
              <div class="info-row">
                <span class="info-label">¿Qué oportunidades de mejorar debemos considerar para que nos venda el 100% de su fruta?</span>
                <div class="mt-3">
                  <s-textarea
                    v-for="(oportunidad, index) in oportunidadesActivas"
                    :key="index"
                    v-model="oportunidad.OftComment"
                    :label="`Oportunidad ${index + 1}`"
                    dense
                    outlined
                    hide-details
                    :rows="2"
                    class="info-input mb-2"
                    append-icon="mdi-delete"
                    @click:append="removeOportunidad(index)"
                  ></s-textarea>
                  <v-btn
                    small
                    color="primary"
                    outlined
                    @click="addOportunidad"
                  >
                    <v-icon small left>mdi-plus</v-icon>
                    Agregar Oportunidad
                  </v-btn>
                </div>
              </div>
            </div>
          </div>
          
        </v-container>
      </v-card-text>

      <!-- Actions -->
      <v-card-actions class="px-6 py-4 grey lighten-5">
        <v-spacer></v-spacer>
        <v-btn
          color="grey"
          text
          @click="closeDialog"
        >
          Cancelar
        </v-btn>
        <v-btn
          color="primary"
          @click="saveForm"
          :loading="saving"
        >
          Guardar
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script>
import SSearchLotByCodSenasa from "@/components/HarvestSchedule/sSearchLotByCodSenasa.vue";
import TasVisitsToProducersService from '../../../services/Technicalassistance/TasVisitsToProducersService';

export default {
  name: 'ProductorVisitaForm',
  components: {
      SSearchLotByCodSenasa
  },
  props: {
    value: {
      type: Boolean,
      default: false
    },
    editData: {
      type: Object,
      default: () => ({})
    }
  },
  data() {
    return {
      saving: false,
      companiesHeaders: [
        { text: 'Empresa', value: 'NcsName', sortable: false },
        { text: '%', value: 'NcsPercentage', sortable: false, width: 130, align: 'center' },
        { text: 'Beneficios que le otorga', value: 'NcsBenefits', sortable: false },
        { text: 'Acciones', value: 'Actions', sortable: false, width: '80px', align: 'center' }
      ],
      form: {
        // Datos Generales
        FltID: '',
        VtpDate: '',
        PrdCardName: '',
        FlpPhone: '',
        FagName: '',
        FltHectaresFull: null,
        FltVolume: null,
        FagAddress: '',
        ZonIDText: '',
        SzoIDText: '',
        CultiveText: '',
        VrtIDText: '',
        TypeCropText: '',
        FltName: '',
        VtpPlants: null,
        
        // Producción y Cosecha
        VtpEstimatedProduction: null,
        TasHarvestPeriods: [
            { name: 'Inicio de Campaña', field: 'VtpCampaignStartPercentage', VtpCampaignStartPercentage: null },
            { name: 'Mitad de Campaña', field: 'VtpMidCampaignPercentage', VtpMidCampaignPercentage: null },
            { name: 'Fin de Campaña', field: 'VtpEndOfCampaignPercentage', VtpEndOfCampaignPercentage: null }
        ],
        VtpGrowthPotential: '',
        VtpPriceSegmentation: null,
        VtpSegmentationReason: '',
        
        // Empresas de Negociación
        TasNegotiationCompanies: [
          { NcsName: '', NcsPercentage: null, NcsBenefits: '' }
        ],
        VtpOtherCompanies: '',
        
        // Sunshine y Calidad
        VtpSunshinePercentage: null,
        VtpSunshineCommentary: '',
        VtpQualityFruit: null,
        TasTypesOfPackaging: [
          { name: 'MARITIMO', field: 'TpgPercentageMarine', VtpPercentageMarine: null },
          { name: 'AEREO', field: 'TpgPercentageAerial', VtpPercentageAerial: null },
        ],
        
        // Factores de Decisión
        TasDecisionFactors: [
          { name: 'Precio', field: 'VtpPriceFactor', VtpPriceFactor: false },
          { name: 'Cumplimiento de Contrato', field: 'VtpContractComplianceFactor', VtpContractComplianceFactor: false },
          { name: 'Volumen de Cosecha', field: 'VtpHarvestVolumeFactor', VtpHarvestVolumeFactor: false }
        ],
        VtpOtherDecisionFactor: '',
        
        // Ventajas de Sunshine
        TasSunshineAdvantages: [
          { SasComment: '' }
        ],
        
        // Oportunidades de Mejora
        TasOpportunitiesForImprovement: [
          { OftComment: '' }
        ]
      }
    }
  },
  computed: {
    dialog: {
      get() {
        return this.value? true : false
      },
      set(val) {
        this.$emit('input', val)
      }
    },
    oportunidadesActivas() {
      return this.form.TasOpportunitiesForImprovement.filter(x => x.SecStatus === null || x.SecStatus === 1)
    },
    ventajasActivas() {
      return this.form.TasSunshineAdvantages.filter(x => x.SecStatus === null || x.SecStatus === 1)
    },
    empresasActivas() {
      return this.form.TasNegotiationCompanies.filter(x => x.SecStatus === null || x.SecStatus === 1)
    }
  },
  watch: {
    dialog(val) {
      if (val) {
        this.initializeForm()
      }
    }
  },
  methods: {
    searchSenasa(item) {
      if (item) {
        console.log(item);
        // Preserve the FltID that's already set by the v-model
        this.form.PrdCardName = item.PrdCardName
        if (item.FltID) {
          this.form.FltID = item.FltID
        }
        this.form.FagName = item.FagName
        this.form.CultiveText = item.CultiveText
        this.form.VrtIDText = item.VrtIDText
        this.form.FltName = item.FltName
        this.form.TypeCropText = item.TypeCropText
        this.form.FagAddress = item.FagAddress
        this.form.VtpPlants = item.FltPlants
        this.form.ZonIDText = item.ZonIDText
        this.form.SzoIDText = item.SzoIDText
        this.form.FltHectaresFull = item.FltHectaresFull
        this.form.FltVolume = item.FltVolume
        this.form.FlpPhone = item.FlpPhone
      }
    },
    getCurrentDate() {
      const today = new Date()
      return today.toLocaleDateString('es-PE', {
        day: '2-digit',
        month: '2-digit', 
        year: 'numeric'
      })
    },
    
    initializeForm() {
        if (Object.keys(this.editData).length > 0) {
            this.form = {};
            this.form = { ...this.editData };

            if(!this.form.TasNegotiationCompanies){
                this.form.TasNegotiationCompanies = []
            }

            if(!this.form.TasSunshineAdvantages){
                this.form.TasSunshineAdvantages = []
            }

            if(!this.form.TasOpportunitiesForImprovement){
                this.form.TasOpportunitiesForImprovement = []
            }                

            this.form.VtpPriceSegmentation = this.form.VtpPriceSegmentation === 1 ? '1' : '0';
            this.form.VtpQualityFruit = this.form.VtpQualityFruit? String(this.form.VtpQualityFruit) : null;

            // 🔄 Convertir 0/1 en true/false (si viene null => false)
            this.form.VtpPriceFactor = this.form.VtpPriceFactor === 1;
            this.form.VtpContractComplianceFactor = this.form.VtpContractComplianceFactor === 1;
            this.form.VtpHarvestVolumeFactor = this.form.VtpHarvestVolumeFactor === 1;

            // Recontruir TasDecisionFactors
            this.form.TasDecisionFactors = [
                { name: "Precio", field: "VtpPriceFactor", VtpPriceFactor: this.form.VtpPriceFactor ?? false },
                { name: "Cumplimiento de Contrato", field: "VtpContractComplianceFactor", VtpContractComplianceFactor: this.form.VtpContractComplianceFactor ?? false },
                { name: "Volumen de Cosecha", field: "VtpHarvestVolumeFactor", VtpHarvestVolumeFactor: this.form.VtpHarvestVolumeFactor ?? false }
            ];

            // Recontruir TasHarvestPeriods (si viene null => null o 0, según tu lógica)
            this.form.TasHarvestPeriods = [
                { name: "Inicio de Campaña", field: "VtpCampaignStartPercentage", VtpCampaignStartPercentage: this.form.VtpCampaignStartPercentage ?? null },
                { name: "Mitad de Campaña", field: "VtpMidCampaignPercentage", VtpMidCampaignPercentage: this.form.VtpMidCampaignPercentage ?? null },
                { name: "Fin de Campaña", field: "VtpEndOfCampaignPercentage", VtpEndOfCampaignPercentage: this.form.VtpEndOfCampaignPercentage ?? null }
            ];

            // Recontruir TasTypesOfPackaging
            this.form.TasTypesOfPackaging = [
                { name: "MARITIMO", field: "VtpPercentageMarine", VtpPercentageMarine: this.form.VtpPercentageMarine ?? null },
                { name: "AEREO", field: "VtpPercentageAerial", VtpPercentageAerial: this.form.VtpPercentageAerial ?? null }
            ];

        } else {
            // Reset form para nuevo registro
            this.form = {};
            this.form.VtpDate = this.$fun.getDate();
        }
    },
    
    // Métodos para Empresas
    addEmpresa() {
      console.log("Agregando empresa");
      this.form.TasNegotiationCompanies.push({
        NcsName: '',
        NcsPercentage: null,
        NcsBenefits: '',
        SecStatus: 1
      })
    },
    
    // Métodos para Empaque
    addEmpaque() {
      this.form.TasTypesOfPackaging.push({
        name: '',
        VtpPercentage: null
      })
    },
    
    removeEmpaque(index) {
      if (this.form.TasTypesOfPackaging.length > 1) {
        this.form.TasTypesOfPackaging.splice(index, 1)
      }
    },
    
    // Métodos para Ventajas
    addVentaja() {
      this.form.TasSunshineAdvantages.push({
        SasComment: '',
        SecStatus: 1
      })
    },
    
    // Métodos para Oportunidades
    addOportunidad() {
      this.form.TasOpportunitiesForImprovement.push({
        OftComment: '',
        SecStatus: 1
      })
    },

    removeOportunidad(index) {
      let item = this.form.TasOpportunitiesForImprovement[index]

      if (item.OftID && item.OftID > 0) {
        // 🔹 Desactivar en lugar de eliminar
        this.form.TasOpportunitiesForImprovement[index].SecStatus = 0
      } else if (this.form.TasOpportunitiesForImprovement.length > 1) {
        // 🔹 Eliminar si es nuevo y hay más de uno
        this.form.TasOpportunitiesForImprovement.splice(index, 1)
      }
    },

    removeVentaja(index) {
      let item = this.form.TasSunshineAdvantages[index]

      if (item.SasID && item.SasID > 0) {
        this.form.TasSunshineAdvantages[index].SecStatus = 0
      } else if (this.form.TasSunshineAdvantages.length > 1) {
        this.form.TasSunshineAdvantages.splice(index, 1)
      }
    },

    removeEmpresa(index) {
      let item = this.form.TasNegotiationCompanies[index]

      if (item.NcsID && item.NcsID > 0) {
        this.form.TasNegotiationCompanies[index].SecStatus = 0
      } else if (this.form.TasNegotiationCompanies.length > 1) {
        this.form.TasNegotiationCompanies.splice(index, 1)
      }
    },
    
    closeDialog() {
      this.dialog = false
    },
    
    async saveForm() {
      this.saving = true
      
      try {
        // Aquí irá la lógica de guardado
        console.log('Datos del formulario:', this.form);
        
        const data = {...this.form};

        const TasDecisionFactors = Object.fromEntries(
            data.TasDecisionFactors.map(f => [f.field, f[f.field]])
        );

        // Realiza las transformaciones necesarias antes de guardar
        data.VtpPriceFactor = TasDecisionFactors.VtpPriceFactor;
        data.VtpContractComplianceFactor = TasDecisionFactors.VtpContractComplianceFactor;
        data.VtpHarvestVolumeFactor = TasDecisionFactors.VtpHarvestVolumeFactor;

        const TasHarvestPeriods = Object.fromEntries(
            data.TasHarvestPeriods.map(f => [f.field, f[f.field]])
        );

        data.VtpCampaignStartPercentage = TasHarvestPeriods.VtpCampaignStartPercentage;
        data.VtpMidCampaignPercentage = TasHarvestPeriods.VtpMidCampaignPercentage;
        data.VtpEndOfCampaignPercentage = TasHarvestPeriods.VtpEndOfCampaignPercentage;

        const TasTypesOfPackaging = Object.fromEntries(
            data.TasTypesOfPackaging.map(f => [f.field, f[f.field]])
        );

        data.VtpPercentageMarine = TasTypesOfPackaging.VtpPercentageMarine;
        data.VtpPercentageAerial = TasTypesOfPackaging.VtpPercentageAerial;

        data.VtpPriceFactor = data.VtpPriceFactor ? 1 : 0;
        data.VtpContractComplianceFactor = data.VtpContractComplianceFactor ? 1 : 0;
        data.VtpHarvestVolumeFactor = data.VtpHarvestVolumeFactor ? 1 : 0;

        data.UsrCreateID = this.$fun.getUserID();
        data.UsrUpdateID = this.$fun.getUserID();

        delete data.TasTypesOfPackaging;
        delete data.TasHarvestPeriods;
        delete data.TasDecisionFactors;

        console.log('Datos a guardar:', data);

        this.$fun.alert("¿Estas seguro de guardar?", "question").then(async (r) => {
            if(r.value){
                await TasVisitsToProducersService.save(data, this.$fun.getUserID())
                  .then((response) => {
                    if (response.status === 200) {
                      console.log('Respuesta de guardado:', response.data)
                      this.$fun.alert('Guardado correctamente', 'success');
                      this.$emit('saved', response.data)
                      this.closeDialog()
                    }
                  })
            }});
      } catch (error) {
        console.error('Error al guardar:', error)
      } finally {
        this.saving = false
      }
    }
  }
}
</script>

<style scoped>
.opacity-80 {
  opacity: 0.8;
}

/* Estilos para las cards de información */
.info-card {
  background: white;
  border-radius: 12px;
  border: 1px solid #e0e0e0;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
  transition: all 0.3s ease;
  height: 100%;
}

.info-card:hover {
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.12);
  transform: translateY(-2px);
}

.info-header {
  background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
  padding: 12px 16px;
  border-bottom: 1px solid #e0e0e0;
  border-radius: 12px 12px 0 0;
  display: flex;
  align-items: center;
}

.info-title {
  font-weight: 600;
  font-size: 14px;
  color: #424242;
  letter-spacing: 0.5px;
}

.info-content {
  padding: 16px;
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.info-row {
  display: flex;
  flex-direction: column;
  /* gap: 4px; */
}

.info-label {
  font-size: 10px;
  font-weight: 600;
  color: #757575;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  margin-bottom: 4px;
}

.info-input .v-text-field__details {
  display: none !important;
}

.info-input .v-input__control {
  min-height: auto !important;
}

.info-input .v-text-field > .v-input__control > .v-input__slot {
  min-height: 36px !important;
}

.section-content {
  margin: 0 -8px;
}

.section-content .col {
  padding: 8px;
}
</style>