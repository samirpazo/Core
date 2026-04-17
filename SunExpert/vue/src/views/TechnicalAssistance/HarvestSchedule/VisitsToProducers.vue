<template lang="">
    <v-card>
        
        <s-crud
            :config="config"
            title="Visita a Productores"
            :filter="filter"
            search-input
            add
            edit
            remove
            @save="save($event)"
            @rowSelected="rowSelected($event)"
            @add="add()"
            @edit="edit(item)"
            ref="scrudVisitsToProducers"
            addNoFunction
            pdf
            @pdf="pdf()"
        >
            <template v-slot:filter>
                <v-container>
                    <v-row style="margin-bottom: 5px;">
                        <v-col cols="12" md="4">
                            <s-date
                                v-model="filter.BeginDate"
                                label="Fecha Desde"
                                clearable
                            ></s-date>
                        </v-col>
                        <v-col cols="12" md="4">
                            <s-date
                                v-model="filter.EndDate"
                                label="Fecha Hasta"
                                clearable
                            ></s-date>
                        </v-col>
                    </v-row>
                </v-container>
            </template>

            <template v-slot:FltStatus="{ row }">
				<v-chip
					style="margin:0px"
					x-small
					:color="row.FltStatus == 1 ? 'success' : 'error'"
				>
					{{ row.FltStatus == 1 ? "Activo" : "Inactivo" }}
				</v-chip>
			</template>
        </s-crud>

        <productor-visita-form
            v-model="showProductorDialog"
            :edit-data="editingData"
            @saved="onFormSaved($event)"
        />

        <v-dialog v-if="showProductorDialogPdf" v-model="showProductorDialogPdf" fullscreen persistent>
            <pdf-productor-visita
                @close="showProductorDialogPdf = false"
                :data="data"
            />
        </v-dialog>
    </v-card>

</template>

<script>

import SText from '@/components/Utils/SText.vue';
import TasVisitsToProducersService from '../../../services/Technicalassistance/TasVisitsToProducersService';
import sToolbarPerson from "@/components/Utils/Person/sToolbarPerson";
import ProductorVisitaForm from './ProductorVisitaForm.vue';
import PdfProductorVisita from './PdfProductorVisita.vue';

export default {
    components: {
        SText,
        sToolbarPerson,
        ProductorVisitaForm,
        PdfProductorVisita
    },
    data() {
        return {
            data: {},
            item: {},
            showProductorDialog: false,
            showProductorDialogPdf: false,
            editingData: {},

            filter: {
                BeginDate: "",
                EndDate: "",
                UsrID: this.$fun.getUserID()
            },
            config: {
                service: TasVisitsToProducersService,
                model: {
                    FltID: "ID",
                    VtpDate: "date",
                },
                headers: [
                    { text: "ID", value: "FltID" },
                    { text: "Fecha", value: "VtpDate" },
                    { text: "Estado", value: "FltStatus" },
                    { text: "Lote", value: "FltName" },
                    { text: "Cultivo", value: "CultiveText" },
                    { text: "Variedad", value: "VrtIDText" },
                    { text: "Tipo de Cultivo", value: "TypeCropText" },
                    { text: "Productor", value: "PrdCardName" },
                ]
            }
        }
    },
    methods: {
        save(item){
            console.log(item);
            item.save();
        },
        onFormSaved(item){
            console.log(item);
            this.$refs.scrudVisitsToProducers.refresh();
            // item.save();
        },
        rowSelected(item){
            console.log(item);
            if(item.length > 0){
                this.item = item[0];
            }else{
                this.item = {};
            }
        },
        add(){
            this.editingData = {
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
                TypeCultiveText: '',
                VrtDescription: '',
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
                    { name: 'MARITIMO', field: 'VtpPercentageMarine', VtpPercentageMarine: null },
                    { name: 'AEREO', field: 'VtpPercentageAerial', VtpPercentageAerial: null },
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
            };
            this.showProductorDialog = true
        },
        edit(item){
            this.editingData = {...item};
            console.log(this.editingData);
            this.showProductorDialog = true
        },
        pdf(){
            console.log(this.item);
            this.data = {...this.item};
            this.showProductorDialogPdf = true;
        }
    }
}

</script>