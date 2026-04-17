<template>
    <div class="d-flex align-center flex-column ">
        <v-card>
            <s-toolbar
                label="Impresion de Declaracion Jurada"
                dark
                color="#8e8f91"
                close
                @close="$emit('close')"
            ></s-toolbar>
            <v-card-title style="font-size: small;">
                <v-row>
                    <v-col align="right">
                        <v-btn 
                            fab     
                            x-small
                            color="info"
                            @click="downloadPdf()"
                        >   <v-icon medium>mdi-printer</v-icon>                
                        </v-btn>
                    </v-col>
                </v-row>    
            </v-card-title>
            <hr>
            
            <vue-html2pdf
                :show-layout="true"
                :float-layout="false"
                :enable-download="false"
                :preview-modal="false"
                :filename="`DeclaracionJurada_${data.invoiceNumber}`"
                :paginate-elements-by-height="1200"
                :pdf-quality="2"
                pdf-format="a4"
                pdf-orientation="portrait"
                pdf-content-width="800px" 
                :manual-pagination="true"
                :margin="1"
                @progress="onProgress($event)"
                @startPagination="startPagination()"
                @hasPaginated="hasPaginated()"
                @beforeDownload="beforeDownload($event)"
                @hasDownloaded="hasDownloaded($event)" ref="html2Pdf">
                <section slot="pdf-content">
                    <div style="
                        position: relative;
                        min-height: 127.5vh;
                        font-family: Helvetica, sans-serif;
                    ">
                        <!-- CONTENIDO PRINCIPAL -->
                        <div style="padding: 140px 120px; font-family: Helvetica, sans-serif; line-height: 1.6; font-size: 12px;">
                            
                            <!-- Logo -->
                            <div style="position: absolute; top: 40px; left: 40px;">
                                <img src="/static/logo_sp.png" alt="Sunshine Logo" style="height: 40px;" />
                            </div>

                            <!-- Número de declaración -->
                            <div style="margin-bottom: 20px;">
                                Declaración Jurada N° {{ data.declaracionNumero }}
                            </div>

                            <!-- Título centrado con subrayado -->
                            <div style="text-align: center; margin-bottom: 10px;">
                                <strong style="text-decoration: underline; font-size: 13px;">DECLARACIÓN</strong>
                            </div>

                            <!-- Lugar y fecha -->
                            <div style="text-align: right; margin-bottom: 30px;">
                                Piura, {{ data.fecha }}
                            </div>

                            <!-- Atención y referencia -->
                            <div style="margin-bottom: 20px;">
                                <div><strong>ATENCIÓN:</strong> {{ data.atencion }}</div>
                                <div><strong>REFERENCIA:</strong> FACTURA N° {{ data.invoiceNumber }}</div>
                            </div>

                            <!-- Cuerpo -->
                            <div style="text-align: justify; margin-bottom: 20px; line-height: 1.8;">
                                <strong>SUNSHINE EXPORT S.A.C.</strong>, identificada con 
                                <strong>RUC N°{{ data.ruc }}</strong>, con domicilio fiscal en 
                                {{ data.domicilio }}; representada por el {{ data.representanteCargo }} - 
                                {{ data.representanteNombre }}, identificado con CE N° {{ data.representanteCE }}, declara:
                            </div>

                            <!-- Ley -->
                            <div style="text-align: justify; margin-bottom: 20px; line-height: 1.8;">
                                Que según lo establecido en la ley 7/2022, de 8 de abril, de residuos y suelos 
                                contaminados para una economía circular; la mercancía amparada en la factura número 
                                {{ data.invoiceNumber }} con fecha {{ data.fechaFactura }}, en lo referente a artículos 
                                que contengan plástico diseñados para contener, proteger, manipular, distribuir y 
                                presentar mercancía:
                            </div>

                            <!-- Dato plásticos -->
                            <div style="margin-left: 40px; margin-bottom: 60px; line-height: 1.8;">
                                Contiene plásticos no reciclados o reutilizables: 
                                <strong>{{ data.plasticosKg }} Kilogramo(s) Neto(s).</strong>
                            </div>

                            <!-- Firma -->
                            <div style="margin-top: 80px;">
                                <img 
                                    v-if="data.firmaBase64" 
                                    :src="data.firmaBase64" 
                                    alt="Firma" 
                                    style="height: 100px; display: block; margin-bottom: 4px;"
                                />

                            </div>

                        </div>

                        <!-- FOOTER FIJO ABAJO — igual al certificado de trabajo -->
                        <div style="
                            position: absolute;
                            bottom: 0;
                            left: 0;
                            width: 100%;
                        ">
                            <div style="
                                text-align: center;
                                font-size: 11px;
                                padding: 20px;
                            ">
                                <p style="margin: 0; font-weight: bold;">
                                    Carretera Tambogrande - Las Lomas Km.1077 + 179m; Tambogrande - Piura - Perú
                                    Telf.: +51 73 368262 / +51 73 368031 / www.sunshineperu.com
                                </p>
                            </div>

                            <!-- Barra naranja degradada -->
                            <div style="
                                height: 32px;
                                background: linear-gradient(to right, #FF0000, #FF6B00);
                            "></div>
                        </div>

                    </div>
                </section>
            </vue-html2pdf>
        </v-card>
    </div>
</template>

<script>
import VueHtml2pdf from 'vue-html2pdf'
import qrCode from "vue-qr-generator";

    export default{
        name: "PDFDeclaration",
        props:{
            data: {
                type: Object,
                default: () => ({
                    declaracionNumero: '069-2026/AC-TAMBOGRANDE',
                    fecha: '20 de febrero de 2026',
                    atencion: 'AXARFRUIT SL',
                    invoiceNumber: 'F018 - 00009871',
                    ruc: '20329725431',
                    domicilio: 'Car. Tambogrande-Las Lomas Km. 1077+179m, Tambogrande-Piura',
                    representanteCargo: 'Jefe Aseguramiento de la Calidad',
                    representanteNombre: 'Rocco Cifelli',
                    representanteCE: '000640614',
                    fechaFactura: '18/02/2026',
                    plasticosKg: '84.2',
                    firmaBase64: null,
                })
            },
        },
        components:{
            VueHtml2pdf,
            qrCode
        },
        data(){
            return {
                progress: 0,
            }
        },
        methods:{
            capitalize(str) {
                return str.trim().split(/\s+/).map(palabra => 
                    palabra.charAt(0).toUpperCase() + palabra.slice(1).toLowerCase()
                ).join(" ");
            },
            downloadPdf(){
                this.$refs.html2Pdf.generatePdf();
            },
            onProgress(progress) {
                this.progress = progress;
                console.log(`PDF generation progress: ${progress}%`)
            },
            startPagination() {
                console.log(`PDF has started pagination`)
            },
            hasPaginated () {
                console.log(`PDF has been paginated`)
            },
            beforeDownload ({ html2pdf, options, pdfContent }) {
                console.log(`On Before PDF Generation`)
                html2pdf().set(options).from(pdfContent).toPdf().get('pdf').then((pdf) => {
                    // footer pages logic aquí si se necesita
                }).save()
            },
            hasDownloaded(e) {
                console.log('PDF descargado', e)
            }
        },
        mounted(){
            // console.log('print', this.data);
        }
    }
</script>