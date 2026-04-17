<template>
    <div class="d-flex align-center flex-column">
        <v-card>
            <s-toolbar
                label="Monitoreo de lavado y desinfección de materia prima"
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
						>	<v-icon medium>mdi-printer</v-icon>				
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
                    :filename="`Monitoreo_de_lavado_y_desinfección_de_materia_prima.pdf`"
                    :paginate-elements-by-height="750"
                    :pdf-quality="2"
                    pdf-format="a4"
                    pdf-orientation="landscape"
                    pdf-content-width="1120px" 
                    :manual-pagination="true"
                    :margin="0"
                    :htmlToPdfOptions = "htmlToPdfOptions"
                    @progress="onProgress($event)"
                    @startPagination="startPagination()"
                    @hasPaginated="hasPaginated()"
                    @beforeDownload="beforeDownload($event)"
                    @hasDownloaded="hasDownloaded($event)" ref="html2Pdf"
                >
                <section slot="pdf-content">
                        <div style="width: 1080px; margin: 20px auto; padding: 0px; box-sizing: border-box; font-size: 6.1px;">
                            <!-- Encabezado con 3 secciones -->
                            <div style="display: flex; width: 100%;">
                                <!-- Sección Izquierda - Logo -->
                                <div style="flex: 0.4; display: flex; justify-content: center; align-items: center;  padding: 10px;">
                                    <img src="/static/logo_sp.png" alt="Logo" style="width: 110px; height: auto;">
                                </div>

                                <!-- Sección Central - Título -->
                                <div style="flex: 2; display: flex; justify-content: center; align-items: center;  padding: 10px; text-align: center;">
                                    <h2 style="margin: 0; font-size: 10px; font-weight: bold; line-height: 14px;">MONITOREO DE LAVADO Y DESINFECCIÓN DE MATERIA PRIMA </h2>
                                </div>

                                <!-- Sección Derecha - Información -->
                                <div style="flex: 0.5; font-size: 5px; text-align: center; line-height: 7px;">
                                    <div style="display: flex; gap: 2px;">
                                        <div style="flex: 1.5; text-align: end; white-space: nowrap;">CÓDIGO&nbsp;&nbsp;&nbsp;:</div>
                                        <div style="flex: 1; text-align: start;">AP-FR-204</div>
                                    </div>
                                    <div style="display: flex; gap: 2px;">
                                        <div style="flex: 1.5; text-align: end; white-space: nowrap;">VERSIÓN&nbsp;&nbsp;&nbsp;:</div>
                                        <div style="flex: 1; text-align: start;">14</div>
                                    </div>
                                    <div style="display: flex; gap: 2px;">
                                        <div style="flex: 1.5; text-align: end; white-space: nowrap;">Fecha de Creación&nbsp;&nbsp;&nbsp;:</div>
                                        <div style="flex: 1; text-align: start;">20/09/2021</div>
                                    </div>
                                    <div style="display: flex; gap: 2px;">
                                        <div style="flex: 1.5; text-align: end; white-space: nowrap;">Última Revisión&nbsp;&nbsp;&nbsp;:</div>
                                        <div style="flex: 1; text-align: start;">6/02/2025</div>
                                    </div>
                                    <div style="display: flex; gap: 2px;">
                                        <div style="flex: 1.5; text-align: end; white-space: nowrap;">Páginas&nbsp;&nbsp;&nbsp;:</div>
                                        <div style="flex: 1; text-align: start;">1 de 1</div>
                                    </div>
                                    <div style="display: flex; gap: 2px;">
                                        <div style="flex: 1.5; text-align: end; white-space: nowrap;">Anexos&nbsp;&nbsp;&nbsp;:</div>
                                        <div style="flex: 1; text-align: start;">00</div>
                                    </div>
                                </div>
                            </div>

                            <table style="margin-top: 2px; line-height: 9px;" class="pdfTableDisinfection">
                                <thead>
                                    <tr>
                                        <th>
                                            PROCEDIMIENTO
                                        </th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>
                                            Se toma una muestra del agua y se evalua los parámetros que se indican a continuación, toda no conformidad tiene que ser reportada y comunicada a las áreas pertinentes, el control no adecuado del mismo genera problemas graves a todo el proceso.
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <b>A. PROCEDIMIENTO DE CLORO</b><br>
                                            <div style="display: flex;">
                                                <div>
                                                    <b>1</b>: Tomar 10 ml de muestra a analizar,
                                                </div>
                                                <div>
                                                    &nbsp;<b>2</b>: Adicionar 15 gotas de cada reactivo (cloro1, cloro2, cloro3) el útimo reactivo hará que la muestra tome un color oscuro,
                                                </div>
                                                <div style="display: flex; justify-content: center; flex-direction: column;">
                                                    <div>
                                                        &nbsp;<b>3</b>: Luego con un material de medida y reactivo (cloro4)  titular, <b>4</b>:Calcular, y registrar la concentración del desinfectante .
                                                    </div>
                                                    <div style="text-align: center;">
                                                        <b>
                                                            ppm de cloro libre =(886.5/ Volumen de muestra)x Gasto
                                                        </b>
                                                    </div>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <b>B. PROCEDIMIENTO DE TSUNAMI 100</b><br>
                                            <div style="display: flex; flex-direction: column;">
                                                <div>
                                                    <b>1</b>: Tomar 10ml de muestra a analizar, <b>2</b>: Adicionar 10 gotas de ácido fosfórico <b>#071</b> y homogenizar, <b>3</b>: Adicionar 5 gotas de yoduro de potasio <b>#018</b> y homogenizar virando a color amarillo ambar, <b>4</b>: adicionar 5 gotas de yoduro de almidón <b>#038</b> ,homogenizar virando a color azul/negro, <b>5</b>: añadir tiosulfato de sodio N/20 <b>#069</b> o N/40 <b>#076</b>  una gota a la vez, contar y mezclar entre cada gota hasta que vire de azul/negro a incoloro, <b>6</b>:Calcular, y registrar la concentración del desinfectante .
                                                </div>
                                                <div style="font-weight: bold;">
                                                     &nbsp;Cálculo N/40 #076 : N° de gotas x5ppm=ppm de ácido peracético.
                                                     <br>
                                                     &nbsp;Cálculo N/20 #069 : N° de gotas x10ppm=ppm de ácido
                                                     <br>
                                                     peracético.
                                                </div>
                                                <div>
                                                    <b>C. PROCEDIMIENTO DIVERCONTACT P16</b>
                                                </div>
                                                <div>
                                                    <b>1</b>: Tomar 10ml de muestra a analizar, <b>2</b>: Adicionar 5 gotas de ácido fosfórico RD1 y homogenizar, <b>3</b>: Adicionar 5 gotas de yoduro de potasio RD2 y homogenizar virando a color amarillo ambar, <b>4</b>: adicionar 5 gotas de yoduro de almidónRD3 ,homogenizar virando a color azul/negro, <b>5</b>: añadir tiosulfato de sodio RD4  una gota a la vez, contar y mezclar entre cada gota hasta que vire de azul/negro a incoloro, <b>6</b>:Calcular, y registrar la concentración del desinfectante .
                                                </div>
                                                <div style="font-weight: bold;">
                                                     &nbsp;Cálculo reactivo Diversey RD4 : N° de gotas x5ppm=ppm de ácido peracético.
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <div style="padding: 2px 0px;">
                                                <b>C. PROCESO ORGÁNICO:</b><br>
                                                <div>
                                                    Trabajar con agua de red. Medir el cloro residual (Ver punto A. Procedimiento de cloro) cuyos parámetros deben encontrarse entre 0.5-5ppm. De estar fuera del parámetro comunicar al supervisor para las acciones correctivas.
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <b>NOTA:  Para el repotenciado y/o cambio de las aguas dependerán de la limpieza de la fruta.</b>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <div style="display: flex; padding: 4px 0px;">
                                <div style="flex: 0.9; display: flex;"><b>FECHA CALIBRADO:</b><div style="width: 60px; border-bottom: 1px solid #000;"></div></div>
                                <div style="flex: 0.9; display: flex;"><b>MATERIA PRIMA:</b><div style="width: 60px; border-bottom: 1px solid #000;"></div></div>
                                <div style="flex: 1.3; display: flex;"><b>TIPO DE CULTIVO:</b></div>
                                <div style="flex: 0.9; display: flex;"><b>TURNO:</b><div style="width: 60px; border-bottom: 1px solid #000;"></div></div>
                            </div>
                            <table class="pdfTableDisinfection2">
                                <thead>
                                    <tr>
                                        <th>Hora de<br>Desinfección</th>
                                        <th>Tipo de<br>Envase</th>
                                        <th>Cantidad</th>
                                        <th>Lote de Materia Prima</th>
                                        <th>Lugar de<br>toma de<br>muestra*</th>
                                        <th>Desinfectante o detergente**</th>
                                        <th>Lote del<br>desinfectante<br>detergente</th>
                                        <th>Desinfectante<br>(ml) Detergente<br>(ml) inicial ppm</th>
                                        <th>Repotenciado<br>(ml)</th>
                                        <th>Concentración de<br>desinfectante<br>(ppm) / Detergente</th>
                                        <th>Tiempo de<br>Inmersion<br>(min)</th>
                                        <th>Nivel de agua de la tina/<br>Tina de desinfección<br>(C/NC)</th>
                                        <th style="width: 20%;">Acción correctiva / Observaciones</th>
                                        <th style="width: 10%;">Responsable<br>del control</th>
                                        <th>VB de Aseguramiento de<br>la Calidad</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr v-for="i in 14" :key="i">
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                        <td>&nbsp;</td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>

                        <!-- <div class="html2pdf__page-break" /> -->
                </section>
            </vue-html2pdf>
        </v-card>
    </div>
</template>
<script>
import VueHtml2pdf from 'vue-html2pdf';

export default{ 
    
    props:{
        data: {
            type: Object,
            default: null,
        },
    },
    components:{
        VueHtml2pdf
    },
    data(){
        return{
            htmlToPdfOptions: {
                margin: [0, 0, 0, 0],
                filename: `Monitoreo_de_lavado_y_desinfección_de_materia_prima.pdf`,
                jsPDF: {
                    unit: 'in',
                    format: 'a4',
                    orientation: 'landscape'
                },
                html2canvas: {
                useCORS: true,
                scale: 8,
                },
            },
        }
    },
    computed: {
    },
    methods:{
        downloadPdf(){
            this.$refs.html2Pdf.generatePdf();
        },
        onProgress(progress) {
            this.progress = progress;
            //console.log(`PDF generation progress: ${progress}%`)
        },
        startPagination() {
            //console.log(`PDF has started pagination`)
        },

        hasPaginated () {
            //console.log(`PDF has been paginated`)
        },

        beforeDownload ({ html2pdf, options, pdfContent }) {
            //console.log(`On Before PDF Generation`)
                html2pdf().set(options).from(pdfContent).toPdf().get('pdf').then((pdf) => {
                    // const totalPages = pdf.internal.getNumberOfPages()
                    // for (let i = 1; i <= totalPages; i++) {
                    // 	pdf.setPage(i)
                    // 	pdf.setFontSize(10)
                    // 	pdf.setTextColor(150)
                    // 	pdf.text('Page ' + i + ' of ' + totalPages, (pdf.internal.pageSize.getWidth() * 0.88), (pdf.internal.pageSize.getHeight() - 0.3))
                    // } 
                }).save()
        },
    },
    watch: {

    },
    mounted() {

    },
    created() {

    }
}
</script>
<style>
.pdfTableDisinfection,
.pdfTableDisinfection2{
    border-collapse: collapse;
    border: 0.1mm solid #000 !important;
    width: 100%;
    color: #000;
}

.pdfTableDisinfection th,
.pdfTableDisinfection td{
    border: 0.1mm solid #000 !important;
    padding: 0px 2px 2px;
    text-align: left;
}

.pdfTableDisinfection2 th,
.pdfTableDisinfection2 td{
    border: 0.1mm solid #000 !important;
    padding: 0px 2px;
    text-align: center;
}
</style>