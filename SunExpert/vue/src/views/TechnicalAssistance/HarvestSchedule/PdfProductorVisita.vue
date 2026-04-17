<template>
  <div class="d-flex align-center flex-column ">
      <v-card>
          <s-toolbar label="Visita a Productor" dark color="#8e8f91" close @close="$emit('close')"></s-toolbar>
            <v-card-title style="font-size: small;">
              <v-row>
                  <v-col align="right">
                      <v-tooltip bottom="">
                          <template v-slot:activator="{ on }">
                              <v-btn v-on="on" fab x-small color="info" @click="downloadPdf()">
                                  <v-icon medium>mdi-printer</v-icon>
                              </v-btn>
                          </template>
                          <span>Imprimir</span>
                      </v-tooltip>
                  </v-col>
              </v-row>
            </v-card-title>
            <hr>
            <vue-html2pdf
                :show-layout="true"
                :float-layout="false"
                :enable-download="false"
                :preview-modal="false"
                :filename="'Visita a Productor.pdf'"
                :paginate-elements-by-height="1200"
                :pdf-quality="2"
                pdf-format="a4"
                pdf-orientation="portrait"
                pdf-content-width="800px" 
                :manual-pagination="true"
                :margin="1"
                :htmlToPdfOptions = "htmlToPdfOptions"
                @progress="onProgress($event)"
                @startPagination="startPagination()"
                @hasPaginated="hasPaginated()"
                @beforeDownload="beforeDownload($event)"
                @hasDownloaded="hasDownloaded($event)" ref="html2Pdf">
                <section slot="pdf-content">
                    <div style="font-family: Arial, Helvetica, sans-serif; width: 710px; margin: 40px auto; padding: 0px; box-sizing: border-box; font-size: 11px;">
                        <!-- Encabezado con 3 secciones -->
                        <div style="display: flex; width: 100%;">
                            <!-- Sección Izquierda - Logo -->
                            <div style="flex: 1; display: flex; justify-content: start; align-items: start;  padding: 10px;">
                                <img src="/static/logo_sp.png" alt="Logo" style="width: 160px; height: auto;">
                            </div>

                            <!-- Sección Central - Título -->
                            <div style="flex: 1.5; display: flex; justify-content: center; align-items: center;  padding: 10px; text-align: center;">
                                <h2 style="margin: 0; font-size: 18px; font-weight: bold; line-height: 30px;">FORMATO DE VISITA A PRODUCTORES</h2>
                            </div>

                            <!-- Sección Derecha - Información -->
                            <div style="flex: 1; font-size: 9.5px; text-align: center; font-weight: bold; line-height: 12px;" @dblclick="openEditModal">
                                <div style="display: flex; gap: 2px;">
                                    <div style="flex: 1.5; text-align: end; white-space: nowrap;">CODIGO&nbsp;&nbsp;&nbsp;:</div>
                                    <div style="flex: 1; text-align: start;">{{formData?.codigo}}</div>
                                </div>
                                <div style="display: flex; gap: 2px;">
                                    <div style="flex: 1.5; text-align: end; white-space: nowrap;">Versión&nbsp;&nbsp;&nbsp;:</div>
                                    <div style="flex: 1; text-align: start;">{{formData?.version}}</div>
                                </div>
                                <div style="display: flex; gap: 2px;">
                                    <div style="flex: 1.5; text-align: end; white-space: nowrap;">Fecha de Creación&nbsp;&nbsp;&nbsp;:</div>
                                    <div style="flex: 1; text-align: start;">{{formData?.fechaCreacion}}</div>
                                </div>
                                <div style="display: flex; gap: 2px;">
                                    <div style="flex: 1.5; text-align: end; white-space: nowrap;">Última Revisión&nbsp;&nbsp;&nbsp;:</div>
                                    <div style="flex: 1; text-align: start;">{{formData?.ultimaRevision}}</div>
                                </div>
                                <div style="display: flex; gap: 2px;">
                                    <div style="flex: 1.5; text-align: end; white-space: nowrap;">Página&nbsp;&nbsp;&nbsp;:</div>
                                    <div style="flex: 1; text-align: start;">{{formData?.paginas}}</div>
                                </div>
                                <div style="display: flex; gap: 2px;">
                                    <div style="flex: 1.5; text-align: end; white-space: nowrap;">Anexo&nbsp;&nbsp;&nbsp;:</div>
                                    <div style="flex: 1; text-align: start;">{{formData?.anexo}}</div>
                                </div>
                            </div>
                        </div>

                        <!-- Contenido principal -->
                        <hr size="2" style="margin: 10px 0;">
                        <div style="display: flex; flex-direction: column; gap: 10px;">
                            <div style="display: flex; justify-content: space-between; align-items: center; gap: 5px;">
                                <div style="width: 150px; display: flex; gap: 4px;">ID: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.FltID }}</span></div>
                                <div style="flex: 1;"></div>
                                <div style="width: 200px; display: flex; gap: 4px;">FECHA: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ $fun.formatDateView(data?.VtpDate) }}</span></div>
                            </div>
                            <div style="display: flex; justify-content: space-between; align-items: center; gap: 5px;">
                                <div style="flex: 1; display: flex; gap: 4px;">PRODUCTOR: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.PrdCardName }}</span></div>
                                <div style="width: 200px; display: flex; gap: 4px;">CELULAR: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.FlpPhone }}</span></div>
                            </div>
                            <div style="display: flex; justify-content: space-between; align-items: center; gap: 5px;">
                                <div style="flex: 1; display: flex; gap: 4px;">FUNDO: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.FagName }}</span></div>
                                <div style="width: 120px; display: flex; gap: 4px; text-wrap: nowrap;">ÁREA (Has): <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.FltHectaresFull }}</span></div>
                                <div style="width: 120px; display: flex; gap: 4px; text-wrap: nowrap;">TM/Ha: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.FltVolume }}</span></div>
                            </div>
                            <div style="display: flex; justify-content: space-between; align-items: center; gap: 5px;">
                                <div style="flex: 1; display: flex; gap: 4px;">DIRECCIÓN: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.FagAddress }}</span></div>
                                <div style="width: 150px; display: flex; gap: 4px;">ZONA: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.ZonIDText }}</span></div>
                                <div style="width: 200px; display: flex; gap: 4px; text-wrap: nowrap;">SUB ZONA: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.SzoIDText }}</span></div>
                            </div>
                            <div style="display: flex; justify-content: space-between; align-items: center; gap: 5px;">
                                <div style="flex: 1; display: flex; gap: 4px;">CULTIVO: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.CultiveText }}</span></div>
                                <div style="flex: 1; display: flex; gap: 4px;">VARIEDAD: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.VrtIDText }}</span></div>
                                <div style="display: flex; gap: 5px; margin: 0px 5px;">
                                    <!-- Orgánico -->
                                    <v-chip
                                        dense
                                        x-small
                                        outlined
                                        color="black"
                                        class="chip-marked"
                                        :class="{ 'chip-crossed': data.TypeCropText === 'ORGANICO' || data.TypeCropText === 'ORGÁNICO' }"
                                    >
                                        ORGANICO
                                    </v-chip>
                                    <!-- Convencional -->
                                    <v-chip
                                        dense
                                        x-small
                                        outlined
                                        color="black"
                                        class="chip-marked"
                                        :class="{ 'chip-crossed': data.TypeCropText === 'CONVENCIONAL' }"
                                    >
                                        CONVENCIONAL
                                    </v-chip>
                                </div>
                                <div style="width: 120px; display: flex; gap: 4px;">LOTE: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.FkFltIDText }}</span></div>
                                <div style="width: 150px; display: flex; gap: 4px; text-wrap: nowrap;">N° DE PLANTAS: <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.VtpPlants }}</span></div>
                            </div>
                        </div>
                        <div style="display: flex; flex-direction: column; gap: 20px; margin-top: 30px;">
                            <div style="flex: 1; display: flex; gap: 20px;">
                                <div style="flex: 1.5; display: flex; flex-direction: column; gap: 20px;">
                                    <div style="width: 100%; display: flex; gap: 4px; text-wrap: nowrap;"><b>PRODUCCIÓN ESTIMADA:</b> <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.VtpEstimatedProduction }}</span><v-chip x-small color="black" outlined dense style="width: 110px;" class="chip-marked">Toneladas</v-chip></div>
                                    
                                    <div style="width: 100%; display: flex; flex-direction: column; gap: 10px;">
                                        <b>EL FUNDO TIENE POTENCIAL DE CRECIMIENTO (DETALLAR):</b>
                                        <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: left;">{{ data?.VtpGrowthPotential }}</span>
                                    </div>
                                </div>
                                <div style="flex: 1; display: flex; flex-direction: column; gap: 10px;">
                                    <div>
                                        <b>PERIODO DE COSECHA:</b>
                                    </div>
                                    <div style="display: flex; gap: 10px;">
                                        <div style="border: 1px solid #000; text-align: center; padding: 2px; border-radius: 5px; width: 120px;">INICIO DE CAMPAÑA</div>
                                        <div style="flex: 1; text-align: right;">%</div>
                                        <div style="border: 1px solid #000; text-align: center; padding: 2px; border-radius: 5px; width: 50px; margin-right: 10px;">{{ data?.VtpCampaignStartPercentage }}</div>
                                    </div>
                                    <div style="display: flex; gap: 10px;">
                                        <div style="border: 1px solid #000; text-align: center; padding: 2px; border-radius: 5px; width: 120px;">MITAD DE CAMPAÑA</div>
                                        <div style="flex: 1; text-align: right;">%</div>
                                        <div style="border: 1px solid #000; text-align: center; padding: 2px; border-radius: 5px; width: 50px; margin-right: 10px;">{{ data?.VtpMidCampaignPercentage }}</div>
                                    </div>
                                    <div style="display: flex; gap: 10px;">
                                        <div style="border: 1px solid #000; text-align: center; padding: 2px; border-radius: 5px; width: 120px;">FIN DE CAMPAÑA</div>
                                        <div style="flex: 1; text-align: right;">%</div>
                                        <div style="border: 1px solid #000; text-align: center; padding: 2px; border-radius: 5px; width: 50px; margin-right: 10px;">{{ data?.VtpEndOfCampaignPercentage }}</div>
                                    </div>
                                </div>
                            </div>
                            <div style="flex: 1; display: flex; gap: 5px;">
                                <b style="text-wrap: nowrap;">DESEA SEGMENTACIÓN DE PRECIOS:</b>
                                <!-- SI -->
                                <v-chip
                                    dense
                                    x-small
                                    outlined
                                    color="black"
                                    class="chip-marked"
                                    style="width: 40px;"
                                    :class="{ 'chip-crossed': data.VtpPriceSegmentation == '1' }"
                                >
                                    SI
                                </v-chip>
                                <!-- NO -->
                                <v-chip
                                    dense
                                    x-small
                                    outlined
                                    color="black"
                                    class="chip-marked"
                                    style="width: 40px;"
                                    :class="{ 'chip-crossed': data.VtpPriceSegmentation == '0' }"
                                >
                                    NO
                                </v-chip>
                                
                                MOTIVO:<span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.VtpSegmentationReason }}</span>
                            </div>
                        </div>
                        <div style="display: flex; flex-direction: column; gap: 10px; margin-top: 20px;">
                            <b>CON QUE EMPRESAS NEGOCIA SU FRUTA Y EN QUE PORCENTAJES</b>
                            <table class="tablePdfProductorVisita">
                                <thead>
                                    <tr>
                                        <th>EMPRESA</th>
                                        <th style="width: 100px;">%</th>
                                        <th style="text-align: left;">BENEFICIOS QUE LE OTORGA</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr v-for="(item, index) in data?.TasNegotiationCompanies" :key="index">
                                        <td class="lado">{{ item.NcsName }}</td>
                                        <td><div style="border: 1px solid #000; text-align: center; padding: 2px; border-radius: 5px; width: 50px; margin: 0 auto; height: 100%;">{{ item.NcsPercentage }}</div></td>
                                        <td class="lado">{{ item.NcsBenefits }}</td>
                                    </tr>
                                </tbody>
                            </table>
                            <div style="flex: 1; display: flex; gap: 5px; margin-top: 10px;">
                                OTROS:
                                <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: left;">{{ data?.VtpOtherCompanies }}</span>
                            </div>
                        </div>

                        <div style="display: flex; flex-direction: column; gap: 20px; margin-top: 20px;">
                            <div style="flex: 1; display: flex; gap: 5px; align-items: end;">
                                <b style="text-wrap: nowrap;">QUE % DE SU PRODUCCIÓN VENDE A SUNSHINE:</b>
                                <div><div style="border: 1px solid #000; text-align: center; padding: 2px; border-radius: 5px; width: 50px; height: 20px;">{{ data?.VtpSunshinePercentage }}</div></div>
                                <span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: center;">{{ data?.VtpSunshineCommentary }}</span>
                            </div>
                            <div style="flex: 1; display: flex;">
                                <b style="text-wrap: nowrap;">CALIDAD DE LA FRUTA:</b>
                                <div style="display: flex; justify-content: space-around; width: 100%;">
                                    <!-- EXCELENTE -->
                                    <v-chip
                                        dense
                                        x-small
                                        outlined
                                        color="black"
                                        class="chip-marked"
                                        style="width: 100px;"
                                        :class="{ 'chip-crossed': data.VtpQualityFruit == '1' }"
                                    >
                                        EXCELENTE
                                    </v-chip>
                                    <!-- BUENA -->
                                    <v-chip
                                        dense
                                        x-small
                                        outlined
                                        color="black"
                                        class="chip-marked"
                                        style="width: 100px;"
                                        :class="{ 'chip-crossed': data.VtpQualityFruit == '2' }"
                                    >
                                        BUENA
                                    </v-chip>

                                    <!-- REGULAR -->
                                    <v-chip
                                        dense
                                        x-small
                                        outlined
                                        color="black"
                                        class="chip-marked"
                                        style="width: 100px;"
                                        :class="{ 'chip-crossed': data.VtpQualityFruit == '3' }"
                                    >
                                        REGULAR
                                    </v-chip>
                                </div>
                            </div>
                            <div style="flex: 1; display: flex; gap: 30px;">
                                <b style="text-wrap: nowrap;">EMPAQUE DE FRUTA:</b>
                                <div style="display: flex; width: 100%; gap: 30px;">
                                    <div style="display: flex; gap: 10px; align-items: center;">
                                        <div style="border: 1px solid #000; text-align: center; padding: 2px; border-radius: 5px; width: 80px; height: 20px;">MARITIMO</div>
                                        <div>%</div>
                                        <div style="border: 1px solid #000; text-align: center; padding: 2px; border-radius: 5px; width: 50px; height: 20px;">{{ data?.VtpPercentageMarine }}</div>
                                    </div>
                                    <div style="display: flex; gap: 10px; align-items: center;">
                                        <div style="border: 1px solid #000; text-align: center; padding: 2px; border-radius: 5px; width: 80px; height: 20px;">AEREO</div>
                                        <div>%</div>
                                        <div style="border: 1px solid #000; text-align: center; padding: 2px; border-radius: 5px; width: 50px; height: 20px;">{{ data?.VtpPercentageAerial }}</div>
                                    </div>
                                </div>
                            </div>
                            <div style="flex: 1; display: flex; gap: 10px; flex-direction: column;">
                                <b style="text-wrap: nowrap;">FACTORES DE DECISIÓN DE VENTA:</b>
                                <div style="display: flex; width: 100%;">
                                    <ul style="display: flex; flex-direction: column; gap: 10px; width: 100%; padding-left: 30px;">
                                        <li>
                                            <div style="display: flex; justify-content: space-between; align-items: center; width: 250px;">
                                                PRECIO 
                                                <v-chip
                                                    dense
                                                    x-small
                                                    outlined
                                                    color="black"
                                                    class="chip-marked"
                                                    style="width: 50px; height: 20px;"
                                                    :class="{ 'chip-crossed': data.VtpPriceFactor == '1' }"
                                                >
                                                </v-chip>
                                            </div>
                                        </li>
                                        <li>
                                            <div style="display: flex; justify-content: space-between; align-items: center; width: 250px;">
                                                CUMPLIMIENTO DE CONTRATO 
                                                <v-chip
                                                    dense
                                                    x-small
                                                    outlined
                                                    color="black"
                                                    class="chip-marked"
                                                    style="width: 50px; height: 20px;"
                                                    :class="{ 'chip-crossed': data.VtpContractComplianceFactor == '1' }"
                                                >
                                                </v-chip>
                                            </div>
                                        </li>
                                        <li>
                                            <div style="display: flex; justify-content: space-between; align-items: center; width: 250px;">
                                                VOLUMEN DE COSECHA 
                                                <v-chip
                                                    dense
                                                    x-small
                                                    outlined
                                                    color="black"
                                                    class="chip-marked"
                                                    style="width: 50px; height: 20px;"
                                                    :class="{ 'chip-crossed': data.VtpHarvestVolumeFactor == '1' }"
                                                >
                                                </v-chip>
                                            </div>
                                        </li>
                                        <li>
                                            <div style="display: flex; justify-content: space-between; align-items: center; gap: 5px;">
                                                OTRO:<span style="border-bottom: 1px solid #000; width: 100%; display: inline-block; text-align: left;">{{ data?.VtpOtherDecisionFactor }}</span>
                                            </div>
                                        </li>
                                    </ul>
                                </div>
                            </div>
                            <div style="flex: 1; display: flex; gap: 20px; flex-direction: column;">
                                <b style="text-wrap: nowrap;">¿QUÉ VENTAJAS TIENE SUNSHINE RESPECTO A LA COMPETENCIA?</b>
                                <div style="display: flex; width: 100%;">
                                    <ul class="guiones" style="padding: 0;">
                                        <li v-for="(item, index) in data?.TasSunshineAdvantages" :key="index">{{ item?.SasComment }}</li>
                                    </ul>
                                </div>
                            </div>
                            <div style="flex: 1; display: flex; gap: 20px; flex-direction: column;">
                                <b style="text-wrap: nowrap;">¿QUÉ OPORTUNIDADES DE MEJORAR DEBEMOS CONSIDERAR PARA QUE NOS VENDA EL 100% DE SU FRUTA?</b>
                                <div style="display: flex; width: 100%;">
                                    <ul class="guiones" style="padding: 0;">
                                        <li v-for="(item, index) in data?.TasOpportunitiesForImprovement" :key="index">{{ item?.OftComment }}</li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                    </div>
                </section>
            </vue-html2pdf>
      </v-card>

    <v-dialog v-model="editModal" max-width="500px">
        <v-card>
            <s-toolbar label="Editar Datos del Formulario" dark color="#8e8f91" 
                    close @close="editModal = false"></s-toolbar>
            <v-card-text>
                <v-container>
                    <v-row>
                        <v-col cols="12">
                            <s-text v-model="editForm.codigo" label="Código"></s-text>
                        </v-col>
                        <v-col cols="12">
                            <s-text v-model="editForm.version" label="Versión"></s-text>
                        </v-col>
                        <v-col cols="12">
                            <s-text v-model="editForm.fechaCreacion" label="Fecha de Creación"></s-text>
                        </v-col>
                        <v-col cols="12">
                            <s-text v-model="editForm.ultimaRevision" label="Última Revisión"></s-text>
                        </v-col>
                        <v-col cols="12">
                            <s-text v-model="editForm.paginas" label="Última Revisión"></s-text>
                        </v-col>
                        <v-col cols="12">
                            <s-text v-model="editForm.anexo" label="Anexo"></s-text>
                        </v-col>
                    </v-row>
                </v-container>
            </v-card-text>
            <v-card-actions>
                <v-spacer></v-spacer>
                <v-btn color="error" @click="editModal = false">Cancelar</v-btn>
                <v-btn color="success" @click="saveFormData">Guardar</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
  </div>
</template>
<script>
import VueHtml2pdf from 'vue-html2pdf'
import qrCode from "vue-qr-generator";
import _constapp from "@/plugins/const";
import _sContractService from '@/services/HumanResource/HmnContractService.js';
import { DateTime, Duration } from 'luxon';
import _sGenParam from "@/services/General/ParameterService";

export default {

  props: {
    data: {
      type: Object,
      default: null,
    }
  },
  components: {
    VueHtml2pdf,
    qrCode
  },
  data() {
    return {
        htmlToPdfOptions: {
            filename: `Visita a Productor ${this.data?.PrdCardName} ${this.$fun.formatDateView(this.data?.VtpDate)}.pdf`,
            jsPDF: {
                unit: 'in',
                format: 'a4',
                orientation: 'portrait'
            },
            html2canvas: {
                useCORS: true,
                scale: 7,
            },
        },
        formData: {},
        editForm: {
            codigo: "",
            version: "",
            fechaCreacion: "",
            ultimaRevision: "",
            paginas: "",
            anexo: ""
        },
        editModal: false,
        dataAttributes: {}
    }
  },
  methods: {
    capitalize(str) {
        return str.trim().split(/\s+/).map(palabra =>
          palabra.charAt(0).toUpperCase() + palabra.slice(1).toLowerCase()
        ).join(" ");
    },
    downloadPdf() {
      this.$refs.html2Pdf.generatePdf();
    },
    onProgress(progress) {
      this.progress = progress;
      console.log(`PDF generation progress: ${progress}%`)
    },
    startPagination() {
      console.log(`PDF has started pagination`)
    },

    hasPaginated() {
      console.log(`PDF has been paginated`)
    },

    beforeDownload({ html2pdf, options, pdfContent }) {
      console.log(`On Before PDF Generation`)
      html2pdf().set(options).from(pdfContent).toPdf().get('pdf').then((pdf) => {
        // const totalPages = pdf.internal.getNumberOfPages()
        // for (let i = 1; i <= totalPages; i++) {
        //   pdf.setPage(i)
        //   pdf.setFontSize(10)
        //   pdf.setTextColor(150)
        //   pdf.text('Page ' + i + ' of ' + totalPages, (pdf.internal.pageSize.getWidth() * 0.88), (pdf.internal.pageSize.getHeight() - 0.3))
        // }
      }).save()
    },

    getData(){
        _sGenParam
        .listoptions({ Search: "PdfProductorVisita" }, this.$fun.getUserID())
        .then((resp) => {
            if (resp.status == 200) {
                if(!resp.data.length) return;
                this.dataAttributes = resp.data[0];
                this.formData = {...JSON.parse(this.dataAttributes.PrmValue)} || {};
                console.log(resp.data[0]);
            }
        });
    },
    openEditModal() {
        if(!this.$fun.isAdmin()) return;
        this.editForm = {...this.formData};
        this.editModal = true;
    },
    saveFormData() {
        const data = {...this.dataAttributes}
        data.PrmValue = JSON.stringify(this.editForm);
        _sGenParam.save(data, this.$fun.getUserID()).then((resp) => {
            if (resp.status == 200) {
                this.editModal = false;
                this.getData();
            }
        })
    },
  },
  created() {
    console.log('printData:', this.data);

    if(this.data.TasNegotiationCompanies.length < 4){
        while(this.data.TasNegotiationCompanies.length < 4){
            this.data.TasNegotiationCompanies.push({NcsName: '', NcsPercentage: null, NcsBenefits: ''});
        }
    }

    if(this.data.TasSunshineAdvantages.length < 3){
        while(this.data.TasSunshineAdvantages.length < 3){
            this.data.TasSunshineAdvantages.push({SasComment: ''});
        }
    }

    if(this.data.TasOpportunitiesForImprovement.length < 2){
        while(this.data.TasOpportunitiesForImprovement.length < 2){
            this.data.TasOpportunitiesForImprovement.push({OftComment: ''});
        }
    }

    this.getData();
  }
}
</script>

<style>
.v-dialog--fullscreen{
    /* backdrop-filter: blur(2px) !important; */
	background-color: rgba(0, 0, 0, 0.6) !important;
}

.chip-marked {
  position: relative;
  border: 1px solid black !important;
  overflow: hidden;
  padding: 2px !important;
  display: flex;
  justify-content: center;
  border-radius: 5px !important;
}

.chip-crossed::before,
.chip-crossed::after {
  content: "" !important;
  position: absolute !important;
  top: 50% !important;
  left: 50% !important;
  width: 140% !important;
  height: 2px !important;
  background-color: red !important;
  pointer-events: none !important;
}

.chip-crossed::before {
  transform: translate(-50%, -50%) rotate(352deg) !important;
}

.chip-crossed::after {
  transform: translate(-50%, -50%) rotate(-352deg) !important;
}

.tablePdfProductorVisita {
    border-collapse: collapse;
    width: 100%;
}

.tablePdfProductorVisita td, .tablePdfProductorVisita th {
    text-align: center;
    padding: 5px 0px 0px 0px;
    height: 25px;
}

.tablePdfProductorVisita td.lado{
    border-bottom: 1px solid #000;
}

.guiones {
  list-style: none;
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.guiones li::before {
  content: "- ";
}
</style>