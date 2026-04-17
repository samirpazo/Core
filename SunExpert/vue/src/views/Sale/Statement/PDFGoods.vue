<template>
    <div class="d-flex align-center flex-column">
        <v-card>
            <s-toolbar
                label="Declaración de Información Alimentaria"
                dark
                :color="'#8e8f91'"
                close
                @close="$emit('close')"
                class="mb-6"
            ></s-toolbar>
            <v-card-title style="font-size: small;">
                <v-row>
                    <v-col align="right">
                        <v-btn fab x-small color="info" @click="downloadPdf()">
                            <v-icon medium>mdi-printer</v-icon>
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
                :filename="`DS_${data.solicitudNum}`"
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
                @hasDownloaded="hasDownloaded($event)"
                ref="html2Pdf">

                <section slot="pdf-content">

                    <!-- ==================== PÁGINA 1 ==================== -->
                    <div style="position: relative; min-height: 115vh; font-family: Helvetica, sans-serif; font-size: 12px;">
                        <div style="padding: 40px 60px;">

                            <!-- Header institucional -->
                            <table style="width: 100%; border-collapse: collapse; margin-bottom: 20px;">
                                <tr>
                                    <td style="width: 130px; border: 1px solid #000; padding: 8px; text-align: center; vertical-align: middle;">
                                        <img src="/static/logo_mapa.png" alt="MAPA" style="height: 70px;" />
                                        <!-- <div style="font-size: 9px; font-weight: bold; margin-top: 4px;">
                                            MINISTERIO<br/>DE AGRICULTURA,<br/>PESCA<br/>Y ALIMENTACIÓN
                                        </div> -->
                                    </td>
                                    <td style="border: 1px solid #000; padding: 10px; vertical-align: top;">
                                        <div style="font-weight: bold; font-size: 11px; margin-bottom: 6px;">
                                            DIRECCIÓN GENERAL DE SANIDAD DE LA PRODUCCIÓN AGROALIMENTARIA Y BIENESTAR ANIMAL (DGSPABA)
                                        </div>
                                        <div style="font-weight: bold; font-size: 11px;">
                                            SUBDIRECCION GENERAL DE ACUERDOS SANITARIOS Y CONTROL EN FRONTERA (SGASCF)
                                        </div>
                                    </td>
                                </tr>
                            </table>

                            <!-- Título principal -->
                            <div style="text-align: center; font-weight: bold; text-decoration: underline; font-size: 13px; margin-bottom: 20px;">
                                DECLARACIÓN DE INFORMACIÓN ALIMENTARIA GENERAL DE MERCANCÍAS DE USO Y/O CONSUMO HUMANO
                            </div>

                            <!-- A la atención de -->
                            <div style="margin-bottom: 16px;">
                                <strong>A LA ATENCIÓN DE:</strong>
                            </div>
                            <div style="margin-bottom: 20px;">
                                Servicio de Control Oficial en Frontera de: 
                                <span style="text-decoration: underline; margin-left: 10px;">{{ data.frontera }}</span>
                            </div>

                            <!-- Datos de la mercancía -->
                            <div style="margin-bottom: 8px;">
                                <strong>DATOS DE LA/S MERCANCÍA/S:</strong>
                            </div>
                            <div style="margin-bottom: 20px;">
                                Nº Solicitud CEXVEG/CHED/NOA: 
                                <span style="text-decoration: underline; margin-left: 10px;">{{ data.solicitudNum }}</span>
                            </div>

                            <!-- Datos del responsable -->
                            <div style="margin-bottom: 8px;">
                                <strong>DATOS DEL RESPONSABLE/REPRESENTANTE LEGAL DE LA MERCANCÍA/S:</strong>
                            </div>
                            <div style="margin-bottom: 4px;">
                                Empresa (Razón Social): <span style="text-decoration: underline; margin-left: 6px;">{{ data.empresa }}</span>
                            </div>
                            <div style="margin-bottom: 4px;">
                                Domicilio social: <span style="text-decoration: underline; margin-left: 6px;">{{ data.domicilio }}</span>
                            </div>
                            <div style="margin-bottom: 4px;">
                                NIF/CIF: <span style="text-decoration: underline; margin-left: 6px;">{{ data.nif }}</span>
                            </div>
                            <div style="margin-bottom: 20px;">
                                Persona responsable y cargo: <span style="text-decoration: underline; margin-left: 6px;">{{ data.personaResponsable }}</span>
                            </div>

                            <!-- Declaración responsable -->
                            <div style="margin-bottom: 12px;">
                                <strong>DECLARACIÓN RESPONSABLE INFORMACIÓN GENERAL DE MERCANCÍAS:</strong>
                            </div>
                            <div style="text-align: justify; margin-bottom: 20px; line-height: 1.6;">
                                Como representante de la/s mercancía/s arriba citada/s, declaro que la/s mercancía/s 
                                presentada/s a los servicios de control oficial en frontera arriba citados:(Márquese lo que 
                                proceda y continue en el apartado indicado):
                            </div>

                            <!-- Punto 1 -->
                            <div style="margin-bottom: 12px; text-align: justify;">
                                <span style="margin-right: 8px;">1.</span> 
                                Presenta/n los siguientes <strong style="text-decoration: underline;">ingredientes <sup>(1)</sup>:</strong> 
                                (Señálense los ingredientes e incluir nombre científico de las especies vegetales, o adjúntese la ficha técnica del producto):
                            </div>

                            <!-- Tabla ingredientes -->
                            <table style="width: 100%; border-collapse: collapse; font-size: 12px;">
                                <tr>
                                    <td style="border: 1px solid #000; padding: 10px; vertical-align: top; width: 45%;">
                                        <div><strong>Denominación comercial del alimento:</strong></div>
                                        <div style="color: #555; font-size: 11px;">Commercial name of the food:</div>
                                        <br/>
                                        <div><strong>Descripción exacta del alimento:</strong></div>
                                        <div style="color: #555; font-size: 11px;">Exact description of the food:</div>
                                        <br/>
                                        <div><strong>Nombre científico de las especies vegetales:</strong></div>
                                        <div style="color: #555; font-size: 11px;">Scientific name of the plant species:</div>
                                    </td>
                                    <td style="border: 1px solid #000; padding: 10px; vertical-align: top;">
                                        <div>{{ data.denominacionComercial }}</div>
                                        <div style="color: #555; font-size: 11px;">{{ data.denominacionComercialEN }}</div>
                                        <br/>
                                        <div>{{ data.descripcionAlimento }}</div>
                                        <div style="color: #555; font-size: 11px;">{{ data.descripcionAlimentoEN }}</div>
                                        <br/>
                                        <div><i>{{ data.nombreCientifico }}</i></div>
                                    </td>
                                </tr>
                            </table>

                        </div>

                        <!-- Footer pág 1 -->
                        <div style="position: absolute; bottom: 0; left: 0; width: 100%; padding: 0 60px 10px; box-sizing: border-box;">
                            <div style="display: flex; justify-content: space-between; font-size: 10px; color: #555; border-top: 1px solid #ccc; padding-top: 6px;">
                                <span>bzn-importacion@mapa.es</span>
                                <span>Página 1 de 4</span>
                            </div>
                        </div>
                    </div>

                    <!-- Salto de página -->
                    <div class="html2pdf__page-break"/>

                    <!-- ==================== PÁGINA 2 ==================== -->
                    <div style="position: relative; min-height: 115vh; font-family: Helvetica, sans-serif; font-size: 12px;">
                        <div style="padding: 40px 60px;">

                            <!-- Header institucional (se repite en cada página) -->
                            <table style="width: 100%; border-collapse: collapse; margin-bottom: 25px;">
                                <tr>
                                    <td style="width: 130px; border: 1px solid #000; padding: 8px; text-align: center; vertical-align: middle;">
                                        <img src="/static/logo_mapa.png" alt="MAPA" style="height: 70px;" />
                                        <!-- <div style="font-size: 9px; font-weight: bold; margin-top: 4px;">
                                            MINISTERIO<br/>DE AGRICULTURA,<br/>PESCA<br/>Y ALIMENTACIÓN
                                        </div> -->
                                    </td>
                                    <td style="border: 1px solid #000; padding: 10px; vertical-align: top;">
                                        <div style="font-weight: bold; font-size: 11px; margin-bottom: 6px;">
                                            DIRECCIÓN GENERAL DE SANIDAD DE LA PRODUCCIÓN AGROALIMENTARIA Y BIENESTAR ANIMAL (DGSPABA)
                                        </div>
                                        <div style="font-weight: bold; font-size: 11px;">
                                            SUBDIRECCION GENERAL DE ACUERDOS SANITARIOS Y CONTROL EN FRONTERA (SGASCF)
                                        </div>
                                    </td>
                                </tr>
                            </table>

                            <!-- Punto 2: Aditivos -->
                            <div style="margin-bottom: 16px; text-align: justify;">
                                <span style="margin-right: 8px;">2.</span>
                                En cuanto a <strong style="text-decoration: underline;">Aditivos alimentarios<sup>(1)</sup></strong>:
                            </div>
                            <div style="margin-left: 30px; margin-bottom: 8px;">
                                <span style="margin-right: 8px;">{{ data.aditivos.noContiene ? '☒' : '☐' }}</span> No contiene aditivos alimentarios.
                            </div>
                            <div style="margin-left: 30px; margin-bottom: 16px; text-align: justify;">
                                <span style="margin-right: 8px;">{{ data.aditivos.contiene ? '☒' : '☐' }}</span>
                                Contiene/n aditivo/s alimentario/s, son conformes con las disposiciones del Reglamento (CE) 1333/2008 del Parlamento Europeo y del Consejo, de 16 de diciembre de 2008, sobre aditivos alimentarios y su identificación y cantidades empleados en su fabricación son los siguientes:
                            </div>
                            <table style="width: 100%; border-collapse: collapse; margin-bottom: 30px;">
                                <tr>
                                    <td style="border: 1px solid #000; padding: 10px; min-height: 120px; vertical-align: top;">
                                        <template v-if="data.StrAdditives === 1">
                                            <div style="font-size: 12px; line-height: 1.4;">{{ data.StrDescription }}</div>
                                            <div style="min-height: 80px;"></div>
                                        </template>
                                        <template v-else>
                                            <div><strong>No contiene</strong></div>
                                            <div style="color: #555; font-size: 11px;">Not contain</div>
                                            <div style="min-height: 100px;"></div>
                                        </template>
                                    </td>
                                </tr>
                            </table>

                            <!-- Punto 3: Aromas -->
                            <div style="margin-bottom: 16px; text-align: justify;">
                                <span style="margin-right: 8px;">3.</span>
                                En cuanto a <strong style="text-decoration: underline;">Aromas/ ingredientes aromatizantes <sup>(1)</sup></strong>:
                            </div>
                            <div style="margin-left: 30px; margin-bottom: 8px;">
                                <span style="margin-right: 8px;">{{ data.aromas.noContiene ? '☒' : '☐' }}</span> No contiene aromas u otros ingredientes aromatizantes.
                            </div>
                            <div style="margin-left: 30px; margin-bottom: 16px; text-align: justify;">
                                <span style="margin-right: 8px;">{{ data.aromas.contiene ? '☒' : '☐' }}</span>
                                Contiene aromas u otros ingredientes alimentarios, son conformes con las disposiciones del Reglamento (CE) 1334/2008 sobre los aromas y determinados ingredientes alimentarios con propiedades aromatizantes utilizados en los alimentos y su identificación y cantidades empleadas son las siguientes:
                            </div>
                            <table style="width: 100%; border-collapse: collapse;">
                                <tr>
                                    <td style="border: 1px solid #000; padding: 10px; vertical-align: top;">
                                        <div><strong>No contiene</strong></div>
                                        <div style="color: #555; font-size: 11px;">Not contain</div>
                                        <div style="min-height: 100px;"></div>
                                    </td>
                                </tr>
                            </table>

                        </div>

                        <!-- Footer pág 2 -->
                        <div style="position: absolute; bottom: 0; left: 0; width: 100%; padding: 0 60px 10px; box-sizing: border-box;">
                            <div style="display: flex; justify-content: space-between; font-size: 10px; color: #555; border-top: 1px solid #ccc; padding-top: 6px;">
                                <span>bzn-importacion@mapa.es</span>
                                <span>Página 2 de 4</span>
                            </div>
                        </div>
                    </div>

                    <!-- Salto de página -->
                    <div class="html2pdf__page-break"/>

                    <!-- ==================== PÁGINA 3 ==================== -->
                    <div style="position: relative; min-height: 115vh; font-family: Helvetica, sans-serif; font-size: 12px;">
                        <div style="padding: 40px 60px;">

                            <!-- Header institucional -->
                            <table style="width: 100%; border-collapse: collapse; margin-bottom: 25px;">
                                <tr>
                                    <td style="width: 130px; border: 1px solid #000; padding: 8px; text-align: center; vertical-align: middle;">
                                        <img src="/static/logo_mapa.png" alt="MAPA" style="height: 70px;" />
                                        <!-- <div style="font-size: 9px; font-weight: bold; margin-top: 4px;">
                                            MINISTERIO<br/>DE AGRICULTURA,<br/>PESCA<br/>Y ALIMENTACIÓN
                                        </div> -->
                                    </td>
                                    <td style="border: 1px solid #000; padding: 10px; vertical-align: top;">
                                        <div style="font-weight: bold; font-size: 11px; margin-bottom: 6px;">
                                            DIRECCIÓN GENERAL DE SANIDAD DE LA PRODUCCIÓN AGROALIMENTARIA Y BIENESTAR ANIMAL (DGSPABA)
                                        </div>
                                        <div style="font-weight: bold; font-size: 11px;">
                                            SUBDIRECCION GENERAL DE ACUERDOS SANITARIOS Y CONTROL EN FRONTERA (SGASCF)
                                        </div>
                                    </td>
                                </tr>
                            </table>

                            <!-- Punto 4: Enzimas -->
                            <div style="margin-bottom: 16px; text-align: justify;">
                                <span style="margin-right: 8px;">4.</span>
                                En cuanto a <strong style="text-decoration: underline;">Enzimas alimentarias <sup>(1)</sup></strong>:
                            </div>
                            <div style="margin-left: 30px; margin-bottom: 8px;">
                                <span style="margin-right: 8px;">{{ data.enzimas.noContiene ? '☒' : '☐' }}</span> No contiene enzimas alimentarias.
                            </div>
                            <div style="margin-left: 30px; margin-bottom: 16px; text-align: justify;">
                                <span style="margin-right: 8px;">{{ data.enzimas.contiene ? '☒' : '☐' }}</span>
                                Contiene aromas u otros ingredientes alimentarios, son conformes con las disposiciones del Reglamento (CE) 1332/2008 sobre enzimas alimentarias y su/s identificación/es, características técnicas y condiciones de uso/s son las siguientes:
                            </div>
                            <table style="width: 100%; border-collapse: collapse; margin-bottom: 30px;">
                                <tr>
                                    <td style="border: 1px solid #000; padding: 10px; vertical-align: top;">
                                        <div><strong>No contiene</strong></div>
                                        <div style="color: #555; font-size: 11px;">Not contain</div>
                                        <div style="min-height: 100px;"></div>
                                    </td>
                                </tr>
                            </table>

                            <!-- Punto 5: OGMs -->
                            <div style="margin-bottom: 16px; text-align: justify;">
                                <span style="margin-right: 8px;">5.</span>
                                En cuanto a <strong style="text-decoration: underline;">Organismos Modificados Genéticamente (OGMs) <sup>(1)</sup></strong>:
                            </div>
                            <div style="margin-left: 30px; margin-bottom: 8px;">
                                <span style="margin-right: 8px;">{{ data.ogms.noContiene ? '☒' : '☐' }}</span> No contiene OGMs, ni productos o ingredientes producidos a partir de OGMs
                            </div>
                            <div style="margin-left: 30px; margin-bottom: 16px; text-align: justify;">
                                <span style="margin-right: 8px;">{{ data.ogms.contiene ? '☒' : '☐' }}</span>
                                Contiene OGMs, productos o ingredientes producidos a partir de OGMs, son conformes con las disposiciones del Reglamento (CE) 1829/2003 sobre alimentos y piensos modificados genéticamente y del Reglamento (CE) 1830/2003 sobre trazabilidad y etiquetado de OGMs y de los alimentos y pienso producidos a partir de éstos:
                            </div>
                            <table style="width: 100%; border-collapse: collapse;">
                                <tr>
                                    <td style="border: 1px solid #000; padding: 10px; vertical-align: top;">
                                        <div><strong>No contiene</strong></div>
                                        <div style="color: #555; font-size: 11px;">Not contain</div>
                                        <div style="min-height: 100px;"></div>
                                    </td>
                                </tr>
                            </table>

                        </div>

                        <!-- Footer pág 3 -->
                        <div style="position: absolute; bottom: 0; left: 0; width: 100%; padding: 0 60px 10px; box-sizing: border-box;">
                            <div style="display: flex; justify-content: space-between; font-size: 10px; color: #555; border-top: 1px solid #ccc; padding-top: 6px;">
                                <span>bzn-importacion@mapa.es</span>
                                <span>Página 3 de 4</span>
                            </div>
                        </div>
                    </div>

                    <!-- Salto de página -->
                    <div class="html2pdf__page-break"/>

                    <!-- ==================== PÁGINA 4 ==================== -->
                    <div style="position: relative; min-height: 115vh; font-family: Helvetica, sans-serif; font-size: 12px;">
                        <div style="padding: 40px 60px;">

                            <!-- Header institucional -->
                            <table style="width: 100%; border-collapse: collapse; margin-bottom: 25px;">
                                <tr>
                                    <td style="width: 130px; border: 1px solid #000; padding: 8px; text-align: center; vertical-align: middle;">
                                        <img src="/static/logo_mapa.png" alt="MAPA" style="height: 70px;" />
                                        <!-- <div style="font-size: 9px; font-weight: bold; margin-top: 4px;">
                                            MINISTERIO<br/>DE AGRICULTURA,<br/>PESCA<br/>Y ALIMENTACIÓN
                                        </div> -->
                                    </td>
                                    <td style="border: 1px solid #000; padding: 10px; vertical-align: top;">
                                        <div style="font-weight: bold; font-size: 11px; margin-bottom: 6px;">
                                            DIRECCIÓN GENERAL DE SANIDAD DE LA PRODUCCIÓN AGROALIMENTARIA Y BIENESTAR ANIMAL (DGSPABA)
                                        </div>
                                        <div style="font-weight: bold; font-size: 11px;">
                                            SUBDIRECCION GENERAL DE ACUERDOS SANITARIOS Y CONTROL EN FRONTERA (SGASCF)
                                        </div>
                                    </td>
                                </tr>
                            </table>

                            <!-- Punto 6: Otras declaraciones -->
                            <div style="margin-bottom: 16px;">
                                <span style="margin-right: 8px;">6.</span> Otras declaraciones pertinentes:
                            </div>

                            <!-- Líneas en blanco -->
                            <div style="margin-bottom: 30px;">
                                <div v-for="n in 10" :key="n" style="border-bottom: 1px solid #000; margin-bottom: 16px; min-height: 16px;"></div>
                            </div>

                            <!-- Fecha y firma -->
                            <div style="text-align: center; margin-bottom: 40px;">
                                En, …. {{ data.fecha }}
                            </div>

                            <!-- Firma -->
                            <div style="text-align: center; margin-bottom: 6px;">
                                <img
                                    src="/static/firma_gerente.png"
                                    alt="Firma"
                                    style="height: 100px;"
                                />
                            </div>

                            <div style="text-align: center; margin-top: 20px; font-size: 13px;">
                                <div>INTERESADO/A o REPRESENTANTE</div>
                                <div>(Documento firmado electrónicamente)</div>
                            </div>

                            <!-- Nota al pie (1) -->
                            <div style="margin-top: 60px; font-size: 10px; text-align: justify; border-top: 1px solid #ccc; padding-top: 8px;">
                                <sup>(1)</sup> En caso de que la partida este compuesta por varios tipos de productos, debe indicarse en primer lugar el producto 
                                concreto al que se refiere y a continuación desglosar la información correspondiente a ese producto.
                            </div>

                        </div>

                        <!-- Footer pág 4 -->
                        <div style="position: absolute; bottom: 0; left: 0; width: 100%; padding: 0 60px 10px; box-sizing: border-box;">
                            <div style="display: flex; justify-content: space-between; font-size: 10px; color: #555; border-top: 1px solid #ccc; padding-top: 6px;">
                                <span>bzn-importacion@mapa.es</span>
                                <span>Página 4 de 4</span>
                            </div>
                        </div>
                    </div>

                </section>
            </vue-html2pdf>
        </v-card>
    </div>
</template>

<script>
    import VueHtml2pdf from 'vue-html2pdf'

    export default {
        props: {
            data: {
                type: Object,
                default: () => ({
                    frontera: 'ALGECIRAS',
                    solicitudNum: 'SEGU9713505',
                    empresa: 'SUNSHINE EXPORT SAC',
                    domicilio: 'CAR.TAMBOGRANDE-LAS LOMAS KM. 1077+179M PIURA - PIURA - TAMBO GRANDE',
                    nif: '20329725431',
                    personaResponsable: 'AMERICO LUNA VALDEIGLESIAS',
                    denominacionComercial: 'Mango Fresco',
                    denominacionComercialEN: 'Fresh Mangoes',
                    descripcionAlimento: 'Mango Fresco, variedad Kent',
                    descripcionAlimentoEN: 'Fresh Mangoes, variety Kent',
                    nombreCientifico: 'Mangífera Indica L',
                    aditivos:  { noContiene: true,  contiene: false },
                    aromas:    { noContiene: true,  contiene: false },
                    enzimas:   { noContiene: true,  contiene: false },
                    ogms:      { noContiene: true,  contiene: false },
                    fecha: '20/02/2026',
                    firmaBase64: null,
                })
            }
        },
        components: { VueHtml2pdf },
        data() {
            return { progress: 0 }
        },
        methods: {
            downloadPdf() { this.$refs.html2Pdf.generatePdf() },
            onProgress(p) { this.progress = p },
            startPagination() {},
            hasPaginated() {},
            beforeDownload({ html2pdf, options, pdfContent }) {
                html2pdf().set(options).from(pdfContent).toPdf().get('pdf').then(() => {}).save()
            },
            hasDownloaded(e) { console.log('descargado', e) }
        }
    }
</script>