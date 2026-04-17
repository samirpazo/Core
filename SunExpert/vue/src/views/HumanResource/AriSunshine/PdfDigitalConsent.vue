<template>
    <div class="d-flex align-center flex-column">
        <v-card>
            <s-toolbar
                label="AUTORIZACIÓN - ARI BOLETAS"
                dark
                :color="'#8e8f91'"
                close
                @close="$emit('close')"
                class="mb-6"
            ></s-toolbar>
            <v-card-title style="font-size: small;">
              <v-row>
                <v-col align="right">
                  <v-btn 
                    fab
                    style="margin-right: 40px;"
                    x-small
                    color="info"
                    @click="downloadPdf()"
                    :loading="isGenerating"
                    :disabled="isGenerating"
                  >	
                    <v-icon medium>mdi-printer</v-icon>				
                  </v-btn>
                </v-col>
              </v-row>
              <v-row v-if="isGenerating">
                <v-col>
                  <v-progress-linear
                    :value="generationProgress"
                    color="info"
                    height="25"
                  >
                    <strong>{{ Math.ceil(generationProgress) }}%</strong>
                  </v-progress-linear>
                  <div class="text-center mt-2">
                    {{ progressMessage }}
                  </div>
                </v-col>
              </v-row>	
            </v-card-title>
            <hr>
            
            <vue-html2pdf
                v-show="false"
                :show-layout="false"
                :float-layout="false"
                :enable-download="false"
                :preview-modal="false"
                filename="temp.pdf"
                :paginate-elements-by-height="750"
                :pdf-quality="2"
                pdf-format="a4"
                pdf-orientation="landscape"
                pdf-content-width="1120px" 
                :manual-pagination="true"
                :margin="0"
                :htmlToPdfOptions="htmlToPdfOptions"
                @beforeDownload="beforeDownload($event)" 
                ref="html2Pdf"
            >
                <section slot="pdf-content">
                  <template v-for="(item, index) in currentBatchItems">
                    <div :key="index" style="width: 1080px; margin: 20px auto; padding: 20px; box-sizing: border-box; font-size: 12px; background: white; display: flex;">
                        
                        <!-- PRIMERA PÁGINA (IZQUIERDA) -->
                        <div style="width: 50%; padding: 25px; border-right: 1px dashed #ccc;">
                          <div style="text-align: center; margin-bottom: 24px;">
                            <div style="text-decoration: underline; font-weight: bold; font-size: 12px; margin-bottom: 3px;">
                              AUTORIZACIÓN PARA ENTREGA DIGITAL DE BOLETAS DE PAGO
                            </div>
                            <div style="text-decoration: underline; font-weight: bold; font-size: 12px;">
                              Y USO DEL APLICATIVO ARI SUNSHINE
                            </div>
                          </div>

                          <div style="margin-bottom: 36px; font-style: italic; text-align: end;">
                            Fecha: {{ $fun.formatDateView($fun.getDate()) }}
                          </div>

                          <div style="margin-bottom: 24px; line-height: 1.5;">
                            Yo, <strong>{{ item.NtpFullName }}</strong>
                          </div>

                          <div style="margin-bottom: 24px; line-height: 1.5; text-align: justify;">
                            Identificado(a) con DNI N° <strong>{{ item.PrsDocumentNumber }}</strong>, en calidad de trabajador de Sunshine Export S.A.C., por el presente documento:
                          </div>

                          <div style="margin-bottom: 12px; line-height: 1.5; text-align: justify;">
                            <strong>AUTORIZO</strong> de manera expresa a la empresa <strong>Sunshine Export S.A.C.</strong> a que la entrega de mis boletas de pago se realice de manera digital, a través del aplicativo ARI Sunshine, dejando constancia que he recibido información de su uso y que esta modalidad reemplaza la entrega física de las mismas.
                          </div>

                          <div style="margin-bottom: 12px; line-height: 1.5; text-align: justify;">
                            Declaro haber recibido de la empresa mi código <strong>QR personal</strong>, el cual me permitirá registrarme por primera vez en el aplicativo ARI Sunshine, siendo este de uso exclusivo y bajo mi absoluta responsabilidad.
                          </div>

                          <div style="line-height: 1.5; text-align: justify;">
                            Reconozco que el acceso a mis boletas digitales es personal e intransferible, por lo que me comprometo a mantener en reserva mis credenciales de acceso.
                          </div>

                          <div style="display: flex; justify-content: space-around; margin-top: 30px; margin-bottom: 20px; align-items: end;">
                            <div style="text-align: center; width: 200px;">
                              <div style="border-top: 1px solid black; padding-top: 10px; padding-bottom: 10px; font-size: 10px;">
                                FIRMA DEL TRABAJADOR
                              </div>
                            </div>
                            <div style="text-align: center; width: 100px; border: 1px solid black; height: 150px; display: flex; align-items: end; justify-content: center;">
                              <div style="border-top: 1px solid black; padding-top: 10px; padding-bottom: 10px; font-size: 10px; width: 100%;">
                                HUELLA DIGITAL
                              </div>
                            </div>
                          </div>

                          <div style="margin-top: 20px; font-size: 9px; font-style: italic;">
                            *Adjunto instructivo y link de video explicativo
                          </div>
                        </div>

                        <!-- SEGUNDA PÁGINA (DERECHA) -->
                        <div style="width: 50%; padding: 25px;">
                          <div style="text-align: center; margin-bottom: 24px;">
                            <div style="text-decoration: underline; font-weight: bold; font-size: 12px; margin-bottom: 3px;">
                              AUTORIZACIÓN PARA ENTREGA DIGITAL DE BOLETAS DE PAGO
                            </div>
                            <div style="text-decoration: underline; font-weight: bold; font-size: 12px;">
                              Y USO DEL APLICATIVO ARI SUNSHINE
                            </div>
                          </div>

                          <div style="margin-bottom: 36px; font-style: italic; text-align: end;">
                            Fecha: {{ $fun.formatDateView($fun.getDate()) }}
                          </div>

                          <div style="margin-bottom: 24px; line-height: 1.5;">
                            Yo, <strong>{{ item.NtpFullName }}</strong>
                          </div>

                          <div style="margin-bottom: 24px; line-height: 1.5; text-align: justify;">
                            Identificado(a) con DNI N° <strong>{{ item.PrsDocumentNumber }}</strong>, declaro haber autorizado a <strong>Sunshine Export S.A.C.</strong> a que la entrega de mis boletas de pago se realice de manera digital a través del aplicativo <strong>ARI Sunshine,</strong> dejando constancia que he recibido información de su uso y que esta modalidad reemplaza la entrega física de las mismas.
                          </div>

                          <div style="margin-bottom: 60px; line-height: 1.5; text-align: justify;">
                            Asimismo, declaro haber recibido mi <strong>código QR personal</strong> para el registro en el aplicativo, siendo de uso exclusivo y bajo mi responsabilidad.
                          </div>

                          <div style="text-align: center; margin-top: 25px;" v-if="item.CodeQr">
                            <qrcode-vue
                              :value="$fun.encrypt(item.CodeQr.trim())"
                              :size="180"
                              level="Q"
                              render-as="svg"
                            />
                          </div>
                        </div>
                    </div>
  
                    <div class="html2pdf__page-break" />
                  </template>
                </section>
            </vue-html2pdf>
            <section>
              <template v-for ="(item, index) in sortedItems">
                <div style="width: 1080px; margin: 20px auto; padding: 20px; box-sizing: border-box; font-size: 12px; background: white; display: flex;">
                    
                    <!-- PRIMERA PÁGINA (IZQUIERDA) -->
                    <div style="width: 50%; padding: 25px; border-right: 1px dashed #ccc;">
                      <div style="text-align: center; margin-bottom: 24px;">
                        <div style="text-decoration: underline; font-weight: bold; font-size: 12px; margin-bottom: 3px;">
                          AUTORIZACIÓN PARA ENTREGA DIGITAL DE BOLETAS DE PAGO
                        </div>
                        <div style="text-decoration: underline; font-weight: bold; font-size: 12px;">
                          Y USO DEL APLICATIVO ARI SUNSHINE
                        </div>
                      </div>

                      <div style="margin-bottom: 36px; font-style: italic; text-align: end;">
                        Fecha: {{ $fun.formatDateView($fun.getDate()) }}
                      </div>

                      <div style="margin-bottom: 24px; line-height: 1.5;">
                        Yo, <strong>{{ item.NtpFullName }}</strong>
                      </div>

                      <div style="margin-bottom: 24px; line-height: 1.5; text-align: justify;">
                        Identificado(a) con DNI N° <strong>{{ item.PrsDocumentNumber }}</strong>, en calidad de trabajador de Sunshine Export S.A.C., por el presente documento:
                      </div>

                      <div style="margin-bottom: 12px; line-height: 1.5; text-align: justify;">
                        <strong>AUTORIZO</strong> de manera expresa a la empresa <strong>Sunshine Export S.A.C.</strong> a que la entrega de mis boletas de pago se realice de manera digital, a través del aplicativo ARI Sunshine, dejando constancia que he recibido información de su uso y que esta modalidad reemplaza la entrega física de las mismas.
                      </div>

                      <div style="margin-bottom: 12px; line-height: 1.5; text-align: justify;">
                        Declaro haber recibido de la empresa mi código <strong>QR personal</strong>, el cual me permitirá registrarme por primera vez en el aplicativo ARI Sunshine, siendo este de uso exclusivo y bajo mi absoluta responsabilidad.
                      </div>

                      <div style="line-height: 1.5; text-align: justify;">
                        Reconozco que el acceso a mis boletas digitales es personal e intransferible, por lo que me comprometo a mantener en reserva mis credenciales de acceso.
                      </div>

                      <div style="display: flex; justify-content: space-around; margin-top: 30px; margin-bottom: 20px; align-items: end;">
                        <div style="text-align: center; width: 200px;">
                          <div style="border-top: 1px solid black; padding-top: 10px; padding-bottom: 10px; font-size: 10px;">
                            FIRMA DEL TRABAJADOR
                          </div>
                        </div>
                        <div style="text-align: center; width: 100px; border: 1px solid black; height: 150px; display: flex; align-items: end; justify-content: center;">
                          <div style="border-top: 1px solid black; padding-top: 10px; padding-bottom: 10px; font-size: 10px; width: 100%;">
                            HUELLA DIGITAL
                          </div>
                        </div>
                      </div>

                      <div style="margin-top: 20px; font-size: 9px; font-style: italic;">
                        *Adjunto instructivo y link de video explicativo
                      </div>
                    </div>

                    <!-- SEGUNDA PÁGINA (DERECHA) -->
                    <div style="width: 50%; padding: 25px;">
                      <div style="text-align: center; margin-bottom: 24px;">
                        <div style="text-decoration: underline; font-weight: bold; font-size: 12px; margin-bottom: 3px;">
                          AUTORIZACIÓN PARA ENTREGA DIGITAL DE BOLETAS DE PAGO
                        </div>
                        <div style="text-decoration: underline; font-weight: bold; font-size: 12px;">
                          Y USO DEL APLICATIVO ARI SUNSHINE
                        </div>
                      </div>

                      <div style="margin-bottom: 36px; font-style: italic; text-align: end;">
                        Fecha: {{ $fun.formatDateView($fun.getDate()) }}
                      </div>

                      <div style="margin-bottom: 24px; line-height: 1.5;">
                        Yo, <strong>{{ item.NtpFullName }}</strong>
                      </div>

                      <div style="margin-bottom: 24px; line-height: 1.5; text-align: justify;">
                        Identificado(a) con DNI N° <strong>{{ item.PrsDocumentNumber }}</strong>, declaro haber autorizado a <strong>Sunshine Export S.A.C.</strong> a que la entrega de mis boletas de pago se realice de manera digital a través del aplicativo <strong>ARI Sunshine,</strong> dejando constancia que he recibido información de su uso y que esta modalidad reemplaza la entrega física de las mismas.
                      </div>

                      <div style="margin-bottom: 60px; line-height: 1.5; text-align: justify;">
                        Asimismo, declaro haber recibido mi <strong>código QR personal</strong> para el registro en el aplicativo, siendo de uso exclusivo y bajo mi responsabilidad.
                      </div>

                      <div style="text-align: center; margin-top: 25px;" v-if="item.CodeQr">
                        <qrcode-vue
                          :value="$fun.encrypt(item.CodeQr.trim())"
                          :size="180"
                          level="Q"
                          render-as="svg"
                          ref="qrComponent"
                        />
                      </div>
                    </div>

                </div>

                <div class="html2pdf__page-break" />
              </template>
            </section>
        </v-card>
    </div>
</template>

<script>
import VueHtml2pdf from 'vue-html2pdf';
import QrcodeVue from "qrcode.vue";
import { PDFDocument } from 'pdf-lib';

export default{ 
    props:{
        items: {
            type: Array,
            default: () => [],
        },
    },
    components:{
        VueHtml2pdf,
        QrcodeVue
    },
    data(){
        return{
            htmlToPdfOptions: {
                margin: [0, 0, 0, 0],
                filename: 'temp.pdf',
                jsPDF: {
                    unit: 'in',
                    format: 'a4',
                    orientation: 'landscape'
                },
                html2canvas: {
                    useCORS: true,
                    scale: 4,
                },
            },
            BATCH_SIZE: 5,
            currentBatch: 0,
            totalBatches: 0,
            currentBatchItems: [],
            generatedPDFBytes: [],
            isGenerating: false,
            generationProgress: 0,
            progressMessage: '',
        }
    },
    computed:{
        sortedItems() {
            return [...this.items].sort((a, b) => {
                const an = (a.NtpFullName || '').toString().trim();
                const bn = (b.NtpFullName || '').toString().trim();
                return an.localeCompare(bn, 'es', { sensitivity: 'base' });
            });
        },
    },
    methods:{
        async downloadPdf(){
            if (this.items.length === 0) {
                alert('No hay items para generar el PDF');
                return;
            }

            this.isGenerating = true;
            this.generatedPDFBytes = [];
            this.totalBatches = Math.ceil(this.sortedItems.length / this.BATCH_SIZE);
            this.currentBatch = 0;
            this.generationProgress = 0;

            await this.generateNextBatch();
        },

        async generateNextBatch() {
            if (this.currentBatch >= this.totalBatches) {
                await this.mergePDFs();
                return;
            }

            const startIndex = this.currentBatch * this.BATCH_SIZE;
            const endIndex = Math.min(startIndex + this.BATCH_SIZE, this.sortedItems.length);
            
            this.currentBatchItems = this.sortedItems.slice(startIndex, endIndex);
            this.progressMessage = `Generando lote ${this.currentBatch + 1} de ${this.totalBatches}`;
            
            await this.$nextTick();
            
            setTimeout(() => {
                this.$refs.html2Pdf.generatePdf();
            }, 200);
        },

        async beforeDownload({ html2pdf, options, pdfContent }) {
            try {
                const pdfBlob = await html2pdf()
                    .set(options)
                    .from(pdfContent)
                    .toPdf()
                    .output('blob');

                const arrayBuffer = await pdfBlob.arrayBuffer();
                this.generatedPDFBytes.push(arrayBuffer);
                
                this.currentBatch++;
                this.generationProgress = (this.currentBatch / this.totalBatches) * 95;

                await this.generateNextBatch();
            } catch (error) {
                console.error('Error generando lote:', error);
                this.isGenerating = false;
                alert('Error al generar el PDF. Por favor intente nuevamente.');
            }
        },

        async mergePDFs() {
            try {
                this.progressMessage = 'Combinando PDFs...';
                this.generationProgress = 95;

                const mergedPdf = await PDFDocument.create();

                for (const pdfBytes of this.generatedPDFBytes) {
                    const pdf = await PDFDocument.load(pdfBytes);
                    const copiedPages = await mergedPdf.copyPages(pdf, pdf.getPageIndices());
                    copiedPages.forEach((page) => mergedPdf.addPage(page));
                }

                const mergedPdfBytes = await mergedPdf.save();
                const blob = new Blob([mergedPdfBytes], { type: 'application/pdf' });
                
                const url = URL.createObjectURL(blob);
                const a = document.createElement('a');
                a.href = url;
                a.download = 'AUTORIZACIÓN - ARI BOLETAS.pdf';
                document.body.appendChild(a);
                a.click();
                document.body.removeChild(a);
                URL.revokeObjectURL(url);

                this.progressMessage = '¡Completado!';
                this.generationProgress = 100;
                
                setTimeout(() => {
                    this.isGenerating = false;
                    this.generationProgress = 0;
                    this.generatedPDFBytes = [];
                }, 1500);

            } catch (error) {
                console.error('Error al combinar PDFs:', error);
                this.isGenerating = false;
                alert('Error al combinar los PDFs.');
            }
        },
    },
    mounted() {
    },
    created() {
    }
}
</script>