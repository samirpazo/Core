<template>
  <div class="d-flex align-center flex-column ">
      <v-card>
          <s-toolbar label="Contrato por Temporada" dark color="#8e8f91" close @close="$emit('close')"></s-toolbar>
          <v-card-title style="font-size: small;" v-if="this.$fun.isAdmin()">
              <v-row>
                  <v-col align="right">
                      <v-tooltip bottom="">
                          <template v-slot:activator="{ on }">
                              <v-btn v-on="on" fab x-small color="info" @click="(dialog = true) && downloadPdf()">
                                  <v-icon medium>mdi-printer</v-icon>
                              </v-btn>
                          </template>
                          <span>Imprimir Contrato</span>
                      </v-tooltip>
                  </v-col>
              </v-row>
          </v-card-title>

          <hr v-if="this.$fun.isAdmin()">
          <v-container style="padding: 25px;">
          <vue-html2pdf
              :show-layout="true"
              :float-layout="false"
              :enable-download="false"
              :preview-modal="false"
              :filename="`Contrato_${capitalize(data.NtpFullName)}_${data.PrsDocumentNumber}`"
              :paginate-elements-by-height="1200"
              :pdf-quality="2"
              pdf-format="a4"
              pdf-orientation="portrait"
              pdf-content-width="695px"
              :manual-pagination="true"
              :htmlToPdfOptions = "htmlToPdfOptions"
              @progress="onProgress($event)"
              @startPagination="startPagination()"
              @hasPaginated="hasPaginated()"
              @beforeDownload="beforeDownload($event)"
              @hasDownloaded="hasDownloaded($event)" ref="html2Pdf">	
              <section slot="pdf-content"> 
                  <v-container style="padding: 0%;" class="pdf-item">                    
                      <v-row>
                          <v-col style="font-family:Arial, Helvetica, sans-serif; font-weight:normal; font-size: 11px;">
                              <p style="margin: 0%; padding: 0%; text-align: center; font-weight: bold; text-decoration: underline; page-break-inside: avoid;">
                                CONTRATO DE TRABAJO SUJETO A MODALIDAD POR TEMPORADA
                              </p>
                          </v-col>
                      </v-row>
                      <v-row>
                          <v-col style="font-family:Arial, Helvetica, sans-serif; font-weight:normal; font-size: 10px; line-height: 11.6px;">
                              <p style="margin: 0%; padding: 0%; text-align: justify; page-break-inside: avoid;">
                                Conste por el presente documento el Contrato de Trabajo sujeto a modalidad por Temporada que celebran, de una parte <b>SUNSHINE EXPORT S.A.C., con R.U.C. N' 20329725431</b>. con domicilio en Carretera Tambo grande las Lomas km. 1077 + 179 Mts, distrito de Tambo grande, provincia y departamento de Piura, debidamente representada por el Sr. <b>HECTOR AQUILES GUILLEN VASQUEZ</b> en su calidad de <b>GERENTE DE RECURSOS HUMANOS</b> identificado con D.N.I. N° 09556316, a quien en adelante se denominará <b>EL EMPLEADOR</b>, y de la otra parte, el <b>Sr.(a) {{capitalize(data.NtpFullName, false)}}</b>, de nacionalidad {{data.DedFormatNationality ?  data.DedFormatNationality : 'peruana'}}, identificado(a) con <b>{{data.DedDescriptionDocument}} N° {{data.PrsDocumentNumber}}</b>, con domicilio en <b style="text-transform: uppercase;">{{data.PadAddress}}</b>, distrito de <b>{{ data.DisName }}</b>, provincia de <b>{{data.ProName}}</b> y departamento de <b>{{data.DepName}}</b>, a quien en adelante se denominará <b>EL TRABAJADOR</b> en los términos y condiciones siguientes:
                              </p>
                              <div style="page-break-inside: avoid;">
                                <p style="margin: 0%; padding: 0%; text-align: justify; text-decoration: underline; font-weight: bold;">
                                  PRIMERO: DE LA NATURALEZA DE LAS ACTIVIDADES DEL EMPLEADOR
                                </p>
                                <p style="margin: 0%; padding: 0%; text-align: justify;">
                                  <b>EL EMPLEADOR</b> es una Empresa Agroindustrial creada como una persona jurídica de derecho privado, constituida bajo el régimen de la Sociedad Anónima Cerrada, y dedicada a la siembra, cultivo, cosecha, procesamiento, empaque y exportación de frutas frescas, congeladas.
                                </p>
                                <p style="margin: 0%; padding: 0%; text-align: justify;">
                                  <b>EL EMPLEADOR</b> se encuentra comprendido dentro de los alcances del Decreto Legislativo N° 728, Ley de Productividad y Competitividad Laboral y normas conexas y de la Ley N° 31110, vigente desde el 01 de enero del 2021, del D.S. N° 005-2021-MINAGRI REGLAMENTO DE LA LEY Nº31110 y D S N° 006-2021-TR Vigentes desde el 01 de abril de 2021, en cuanto le resulte aplicable.
                                </p>
                              </div>
                              <div style="page-break-inside: avoid;">
                                <p style="margin: 0%; padding: 0%; text-align: justify; text-decoration: underline; font-weight: bold;">
                                  SEGUNDO: DE LA CAUSA OBJETIVA
                                </p>
                                <p style="margin: 0%; padding: 0%; text-align: justify;">
                                  Con la finalidad de llevar a cabo las actividades agroindustriales anteriormente mencionadas, <b>EL EMPLEADOR</b> requiere contratar a trabajadores que se
                                  avoquen a las referidas actividades las cuales sólo se cumplen en determinadas épocas del año y se identifican por "Temporadas y/o Campañas" Estas campañas están sujetas a repetirse en períodos equivalentes en cada ciclo productivo, de acuerdo a la naturaleza de la actividad productiva de <b>EL EMPLEADOR</b>, y si bien tienen una determinada fecha de inicio, no lienen una fecha previsible especifica ni exacta de culminación.
                                </p>
                                <p style="margin: 0%; padding: 0%; text-align: justify;">
                                  <b>EL EMPLEADOR</b> actualmente se encuentra en proceso de la Campaña de <b>"{{data.DescriptionCampana}}"</b>, y el presente contrato se realiza de conformidad con el <b>"Informe do Contratación Laboral por la Ocurrencia de la Campaña de {{data.DescriptionCampana}}"</b> emitido por la Gerencia de Recursos Humanos, el cual en adelante se le denominará <b>"EL INFORME DE CONTRATACION"</b>. A dicho INFORME DE CONTRATÁCIÓN también se remite la causa objetiva del presente contrato.
                                </p>
                              </div>
                              <div style="page-break-inside: avoid;">
                                <p style="margin: 0%; padding: 0%; text-align: justify; text-decoration: underline; font-weight: bold;">
                                  TERCERO: DE LA NATURALEZA DE LAS LABORES DE EL TRABAJADOR
                                </p>
                                <p style="margin: 0%; padding: 0%; text-align: justify;">
                                  <b>EL TRABAJADOR</b> desempeñará sus labores en el cargo de <b>{{data.PstName}}</b>, y dependerá funcionalmente del <b>JEFE(a)</b> de <b>{{data.AreNameJefatura}}</b> cargos adscritos a la Gerencia de <b>{{ data.AreNameGerencia }}</b>. Las labores que realizará el trabajador están directamente vinculadas a su cargo dentro del área para la que se le ha contratado, dentro de dichas labores se comprenden las siguientes:
                                </p>
                              </div>
                              <br>
                              <ul style="margin-left: 10px; page-break-inside: avoid;">
                                <li v-for="(item, index) in data.itemsFunciones" :key="index">{{item.PfnDescription}}</li>
                            </ul>
                            <br>
                            <p style="margin: 0%; padding: 0%; text-align: justify; page-break-inside: avoid;">
                                Ambas partes de común acuerdo declaran y aceptan que la presente enumeración de funciones es meramente enunciativa, mas no limitativa, siendo que corresponden a EL TRABAJADOR todas las labores que resulten inherentes y complementarias al puesto de trabajo para el que se le contrata, asi como. todas las que se establezcan en los documentos internos de gestión, como, por ejemplo, el Manual de Organización y Funciones, para su cargo Asimismo, se indica que su Supervisor y/o Jefe Inmediato le puede indicar la realización de las labores que se encuentren en su Manual de Organización y Funciones, y otras vinculadas al cargo por el que se le contrata. Queda entendido que la prestación de servicios deberá ser efectuada de manera personal, no pudiendo EL TRABAJADOR ser reemplazado ni ayudado por tercera persona.
                            </p>
                            <div style="page-break-inside: avoid;">
                              <p style="margin: 0%; padding: 0%; text-align: justify; text-decoration: underline; font-weight: bold;">
                                  CUARTO: DE LA DURACION DE LA TEMPORADA Y DEL CONTRATO
                              </p>
                              <p style="margin: 0%; padding: 0%; text-align: justify;">
                                La Campaña de <b>"{{data.DescriptionCampana}}"</b> inicia el <b>{{ this.$fun.formatDateView(data.InicioCampana) }}</b> y finalizará aproximadamente el <b>{{ this.$fun.formatDateView(data.FinCampana) }}</b>, por ello, de acuerdo con el <b>"INFORME DE CONTRATACIÓN"</b>, el plazo del presente contrato es de duración temporal y está estrictamente vinculado a la duración de las labores que requiere contratar <b>EL EMPLEADOR</b> para el cargo de <b>{{data.PstName}}</b> por la ocurrencia de la Campaña de <b>"{{data.DescriptionCampana}}"</b>, labores que culminarán de manera previsible el <b>{{ this.$fun.formatDateView(data.FinCampana) }}</b> fecha en la cual el presente contrato concluirá indefectiblemente.
                              </p>
                              <p style="margin: 0%; padding: 0%; text-align: justify;">
                                <b>Por tanto, el presente contrato tiene como fecha de inicio el {{this.$fun.formatDateView(data.AgtBeginDate)}}, y como fecha de término el {{ this.$fun.formatDateView(data.AgtEndDate) }}</b>. No obstante, en caso las labores que fundamentan la presente contratación concluyeran antes del plazo indicado en la presente cláusula, debido a factores propios de la actividad que se realiza (como puede ser fin anticipado de la temporada, factores climatológicos, productivos, etc), previo informe de la Gerencia responsable, las partes acuerdan que en dicho momento el contrato de trabajo quedará resuelto de pleno derecho, extinguiéndose asi el vinculo laboral sin necesidad de que se cumpla el plazo convenido, ello conforme a lo dispuesto en el en el inciso c) del artículo 16 del Texto Único Ordenado de la Ley de Productividad y Competitividad Laboral, aprobado mediante Decreto Supremo N° 003-97-TR.
                              </p>
                            </div>
                            <div style="page-break-inside: avoid;">
                              <p style="margin: 0%; padding: 0%; text-align: justify; text-decoration: underline; font-weight: bold;">
                                QUINTO: DEL PERIODO DE PRUEBA
                              </p>
                              <p style="margin: 0%; padding: 0%; text-align: justify;">
                                Que, respecto al periodo de prueba, las partes se remiten a lo establecido por el artículo 10 del Texto Único Ordenado del Decreto Legislativo N° 728, Ley de Productividad y Competitividad Laboral.
                              </p>
                            </div>
                            <div style="page-break-inside: avoid;">
                              <p style="margin: 0%; padding: 0%; text-align: justify; text-decoration: underline; font-weight: bold;">
                                SEXTO: DE LA REMUNERACIÓN
                              </p>
                              <p style="margin: 0%; padding: 0%; text-align: justify;">
                                Conforme a lo dispuesto por el inciso e) del artículo 2° de la Ley N° 31110, <b>EL TRABAJADOR</b> se encuentra sujeto bajo los alcances del Régimen General de la actividad privada, por lo cual se le asigna un Remuneración Básica Mensual de <b v-if="viewsalary">S/. {{ parseFloat(descryptSalary(data.AgtSalary)).toFixed(2) }} soles ({{numberToWords(descryptSalary(data.AgtSalary))}});</b> <b v-if="!viewsalary"> (El salario solo se muestra cuando el contrato es impreso.) </b> y los beneficios por ley que correspondan.
                              </p>
                            </div>
                            <div style="page-break-inside: avoid;">
                              <p style="margin: 0%; padding: 0%; text-align: justify; text-decoration: underline; font-weight: bold;">
                                SEPTIMO: DE LA JORNADA Y LUGAR DE TRABAJO
                              </p>
                              <p style="margin: 0%; padding: 0%; text-align: justify;">
                                <b>EL TRABAJADOR</b> deberá cumplir una jornada diaria no inferior de ocho (08) horas hasta completar las cuarenta y ocho (48) horas semanales, sujetándose a los horarios y turnos de trabajo que establezca <b>EL EMPLEADOR</b> durante su actividad, reservándose la facultad de poder señalar los horarios de labores que debe desempeñar <b>EL TRABAJADOR</b>, el horario de refrigerio y la designación del dia de descanso semanal que puede ser en domingo o en cualquier otro dia de la semana, y todas las demás facultades que el contrato de trabajo y las leyes laborales le reconocen Las partes acuerdan que la jornada laboral será comunicada directa y oportunamente por <b>EL EMPLEADOR</b>, asi como también el lugar de sede de labores el mismo que puede vanar dependiendo de las necesidades de <b>EL EMPLEADOR</b>. En uso de sus facultades directrices, <b>EL EMPLEADOR</b> está facultado a realizar modificaciones razonables en la jornada y lugar de trabajo de acuerdo a sus necesidades operativas, sin que dichas variaciones signifiquen menoscabo de categoria y/o remuneración.
                              </p>
                            </div>
                            <div style="page-break-inside: avoid;">
                              <p style="margin: 0%; padding: 0%; text-align: justify; text-decoration: underline; font-weight: bold;">
                                OCTAVO: DE LA CONFIDENCIALIDAD
                              </p>
                              <p style="margin: 0%; padding: 0%; text-align: justify;">
                                <b>EL TRABAJADOR</b> se obliga a mantener en estricta confidencialidad, y consecuentemente no divulgar a terceros ajenos a la empresa. dentro de los que se incluyen a los medios de comunicación, toda información de campo, legal, financiera, contable, de seguridad o aquella relativa al desarrollo de sus funciones relacionadas a las operaciones o actividades de <b>EL EMPLEADOR</b>, incluidos sus clientes o el diseño de sus sistemas y procesos de cosecha exportación, importación, producción y/o comercialización y marketing, ya sea que estén incorporados o no en documentos escritos, archivos, cintas magnéticas, casetes, disqueles, videos, películas, entre otros medios que le fueran proporcionados directa o indirectamente por ejecutivos, analistas financieros, contadores o abogados u otros, relacionados directa o indirectamente con <b>EL EMPLEADOR</b>.
                              </p>
                            </div>
                          </v-col>
                      </v-row>
                      <div class="html2pdf__page-break"/>
                      <v-row>
                          <v-col style="font-family:Arial, Helvetica, sans-serif; font-weight:normal; font-size: 11px;">
                              <p style="margin: 0%; padding: 0%; text-align: center; font-weight: bold; page-break-inside: avoid;">
                                CONVENIO DE COMPENSACION DE HORAS EXTRAS CON DIAS DE DESCANSO
                              </p>
                          </v-col>
                      </v-row>
                      <v-row>
                          <v-col style="font-family:Arial, Helvetica, sans-serif; font-weight:normal; font-size: 10px; line-height: 11.6px;">
                              <p style="margin: 0%; padding: 0%; text-align: justify; page-break-inside: avoid;">
                                Conste por el presente documento, el convenio privado de compensación de períodos de trabajo en sobretiempo con periodos equivalentes de descanso que celebran, de una parte, <b>SUNSHINE EXPORT S.A.C., con R.U.C. N' 20329725431</b>, con domicilio en Carretera Tambo grande las Lomas km 1077 + 179 Mts, distrito de Tambo grande, provincia y departamento de Piura, debidamente representada por el Sr. <b>HECTOR AQUILES GUILLEN VASQUEZ</b> en su calidad de <b>GERENTE DE RECURSOS HUMANOS</b> identificado con D.N.I. N° 09556316, a quien en adelante se denominará <b>EL EMPLEADOR</b>, y de la otra parte, el <b>Sr.(a) {{capitalize(data.NtpFullName, false)}}</b>, de nacionalidad {{data.DedFormatNationality ?  data.DedFormatNationality : 'peruana'}}, identificado(a) con <b>{{data.DedDescriptionDocument}} N° {{data.PrsDocumentNumber}}</b>, con domicilio en <b style="text-transform: uppercase;">{{data.PadAddress}}</b>, distrito de <b>{{ data.DisName }}</b>, provincia de <b>{{data.ProName}}</b> y departamento de <b>{{data.DepName}}</b>, a quien en adelante se denominará <b>EL TRABAJADOR</b> en los términos y condiciones siguientes:
                              </p>
                              <br>
                              <p style="margin: 0%; padding: 0%; text-align: justify; page-break-inside: avoid;">
                                <b>Primero: LA EMPRESA y EL TRABAJADOR</b> declaran conocer el contenido y alcances de la norma legal (TUO de la Ley de Jomada de Trabajo, Horario y Trabajo en Sobretiempo, art. 10°) que permite la compensación del trabajo prestado en sobretiempo con el otorgamiento de períodos equivalentes de descanso.
                              </p>
                              <br>
                              <p style="margin: 0%; padding: 0%; text-align: justify; page-break-inside: avoid;">
                                <b>Segundo:</b> En virtud de lo expuesto en la cláusula precedente, ambas partes acuerdan que la labor que realice <b>EL TRABAJADOR</b> en sobretiempo a pedido de <b>LA EMPRESA</b> a partir del {{this.$fun.formatDateView(data.AgtBeginDate)}} hasta el {{this.$fun.formatDateView(data.AgtEndDate)}} será compensada en forma acumulativa o discontinua, según los requerimientos o necesidades operativas de <b>LA EMPRESA</b>, en el curso del siguiente mes a aquél en que se realizó el sobretiempo.
                              </p>
                              <br>
                              <p style="margin: 0%; padding: 0%; text-align: justify; page-break-inside: avoid;">
                                <b>Tercero:</b> Si por alguna razón no prevista a la fecha, o por vencimiento de su fecha de contrato, no fuera posible cumplir en su integridad con la compensación antes referida, ambas partes pactan expresamente que se cumplirá con el período de descanso faltante en el curso del siguiente mes ó se le reintegrará económicamente las horas extras, ó en caso contrario se descontarán económicamente las horas pendientes de reintegro en su respectiva boleta de pago.
                              </p>
                              <br>
                              <p style="margin: 0%; padding: 0%; text-align: justify; page-break-inside: avoid;">
                                En señal de conformidad y de aceptación de lo antes expuesto, y hecho en dos ejemplares de un mismo tenor el presente se suscribe en la ciudad de Tambo grande el {{this.$fun.formatDateView(data.AgtBeginDate)}}.
                              </p>
                          </v-col>
                      </v-row>
                      <br>
                      <v-row>
                          <v-col style="font-family:Arial, Helvetica, sans-serif; font-weight:normal; font-size: 12px; display: flex; justify-content: space-evenly; align-items: end; page-break-inside: avoid;">
                            <p style="font-weight: bold; display: flex; flex-direction: column; justify-content: center; align-items: center; position: relative;">
                                <img src="/static/firmaContrato.jpeg" width="140" alt="" style="padding-bottom: 10px;">
                                <span style="text-decoration: overline;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SUNSHINE EXPORT SAC&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                <span>HECTOR AQUILES GUILLEN VASQUEZ</span>
                                <span>D.N.I. 09556316</span>
                              </p>
                              <p style="font-weight: bold; display: flex; flex-direction: column; justify-content: center; align-items: center; position: relative;">
                                <span style="text-decoration: overline;">&nbsp;&nbsp;{{capitalize(data.NtpFullName, false)}}&nbsp;&nbsp;</span>
                                <span>{{data.DedDescriptionDocument}} N° {{data.PrsDocumentNumber}}</span>
                                <span>&nbsp;</span>
                              </p>
                          </v-col>
                      </v-row>
                  </v-container>
              </section>
          </vue-html2pdf>
        </v-container>
      </v-card>
      <v-dialog v-model="dialog" max-width="320" persistent color="success">
          <v-container style="display: flex; justify-content: center; flex-direction: column; margin-top: 30px;">
              <v-row>
                  <v-col cols="12">
                      <div style="display: flex; justify-content: center;">
                          <div class="typewriter">
                              <div class="slide"><i></i></div>
                              <div class="paper"></div>
                              <div class="keyboard"></div>
                          </div>
                      </div>
                  </v-col>
              </v-row>
              <v-row>
                  <v-col>
                      <p style="color: #fff; font-weight: 500; text-align: center;">
                          Generando contrato ...
                      </p>
                  </v-col>
              </v-row>
          </v-container>
      </v-dialog>
  </div>
</template>
<script>
  import VueHtml2pdf from 'vue-html2pdf'
  import qrCode from "vue-qr-generator";
  import CryptoJS from 'crypto-js';
  import _constapp from "@/plugins/const";
  import _sContractService 	from '@/services/HumanResource/HmnContractService.js';

  export default{ 
     
      props:{
          data: {
      type: Object,
      default: null,
    },
      },
      components:{
          VueHtml2pdf,
          qrCode
      },
      data(){
          return{
              dialog: false,
              viewsalary: false,
              htmlToPdfOptions: {
                margin: 0.5,
                filename: `Contrato_${this.capitalize(this.data.NtpFullName)}_${this.data.PrsDocumentNumber}.pdf`,
                jsPDF: {
                    unit: 'in',
                    format: 'a4',
                    orientation: 'portrait'
                }
              }
          }
      },
      methods:{
          capitalize(str, capitalize = true) {
              if(capitalize){
                return str.trim().split(/\s+/).map(palabra => 
                    palabra.charAt(0).toUpperCase() + palabra.slice(1).toLowerCase()
                ).join(" ");
              }else{
                return str.trim().split(/\s+/).map(palabra => 
                    palabra.toUpperCase()).join(" ");
              }
          },
          descryptSalary(salary) {
            //if(this.$fun.isAdmin() ) {
              const secretKey = _constapp._cKey; // Clave secreta para desencriptar
              const bytes = CryptoJS.AES.decrypt(salary, secretKey);
              return bytes.toString(CryptoJS.enc.Utf8);
            //}
            //return "*****"; // Mostrar asteriscos si no tiene permiso
          },
          numberToWords(num) {
              const units = ["", "UNO", "DOS", "TRES", "CUATRO", "CINCO", "SEIS", "SIETE", "OCHO", "NUEVE"];
              const tens = ["", "DIEZ", "VEINTE", "TREINTA", "CUARENTA", "CINCUENTA", "SESENTA", "SETENTA", "OCHENTA", "NOVENTA"];
              const specials = ["DIEZ", "ONCE", "DOCE", "TRECE", "CATORCE", "QUINCE", "DIECISÉIS", "DIECISIETE", "DIECIOCHO", "DIECINUEVE"];
              const hundreds = ["", "CIEN", "DOSCIENTOS", "TRESCIENTOS", "CUATROCIENTOS", "QUINIENTOS", "SEISCIENTOS", "SETECIENTOS", "OCHOCIENTOS", "NOVECIENTOS"];

              function convertHundreds(n) {
                  if (n < 10) return units[n];
                  if (n < 20) return specials[n - 10];
                  if (n < 100) return tens[Math.floor(n / 10)] + (n % 10 ? " Y " + units[n % 10] : "");
                  return hundreds[Math.floor(n / 100)] + (n % 100 ? " " + convertHundreds(n % 100) : "");
              }

              function convertNumber(n) {
                  if (n === 0) return "CERO";
                  if (n < 1000) return convertHundreds(n);
                  if (n < 1000000) {
                      let thousands = Math.floor(n / 1000);
                      let remainder = n % 1000;
                      return (thousands === 1 ? "MIL" : convertHundreds(thousands) + " MIL") + (remainder ? " " + convertHundreds(remainder) : "");
                  }
                  return "NÚMERO DEMASIADO GRANDE";
              }

              const parts = num.split(".");
              const integerPart = parseInt(parts[0], 10);
              const decimalPart = parts.length > 1 ? parts[1] : "00";

              return `${convertNumber(integerPart)} CON ${decimalPart}/100 SOLES`;
          },
          downloadPdf(){
            console.log("Llama a funciona antes");
            this.viewsalary = true;
            if(this.data.AmsID){
              const items = {
                AmsID : this.data.AmsID,
                UsrCreateID : this.$fun.getUserID()
              }
              _sContractService.savePrint(items, this.$fun.getUserID())
              .then((r) => {
                console.log("Dataaaaaaaaaaaaa:", r.data)
              })
            }
            setTimeout(() => {
              this.$refs.html2Pdf.generatePdf();
            }, 300);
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
                  const totalPages = pdf.internal.getNumberOfPages()
                  for (let i = 1; i <= totalPages; i++) {
                      pdf.setPage(i)
                      pdf.setFontSize(10)
                      pdf.setTextColor(150)
                      // pdf.text('Page ' + i + ' of ' + totalPages, (pdf.internal.pageSize.getWidth() * 0.88), (pdf.internal.pageSize.getHeight() - 0.3))
                  } 
              }).save()
              .then(() => {
                  this.viewsalary = false;
                  this.dialog = false;
              });
    },
      },
      mounted(){
          // console.log('print', this.data);
      }
  }
</script>

<style>
.v-dialog {
  box-shadow: none !important;
}
/* From Uiverse.io by Nawsome */ 
.typewriter {
--blue: #5C86FF;
--blue-dark: #275EFE;
--key: #fff;
--paper: #EEF0FD;
--text: #D3D4EC;
--tool: #FBC56C;
--duration: 3s;
position: relative;
-webkit-animation: bounce05 var(--duration) linear infinite;
animation: bounce05 var(--duration) linear infinite;
}

.typewriter .slide {
width: 92px;
height: 20px;
border-radius: 3px;
margin-left: 14px;
transform: translateX(14px);
background: linear-gradient(var(--blue), var(--blue-dark));
-webkit-animation: slide05 var(--duration) ease infinite;
animation: slide05 var(--duration) ease infinite;
}

.typewriter .slide:before, .typewriter .slide:after,
.typewriter .slide i:before {
content: "";
position: absolute;
background: var(--tool);
}

.typewriter .slide:before {
width: 2px;
height: 8px;
top: 6px;
left: 100%;
}

.typewriter .slide:after {
left: 94px;
top: 3px;
height: 14px;
width: 6px;
border-radius: 3px;
}

.typewriter .slide i {
display: block;
position: absolute;
right: 100%;
width: 6px;
height: 4px;
top: 4px;
background: var(--tool);
}

.typewriter .slide i:before {
right: 100%;
top: -2px;
width: 4px;
border-radius: 2px;
height: 14px;
}

.typewriter .paper {
position: absolute;
left: 24px;
top: -26px;
width: 40px;
height: 46px;
border-radius: 5px;
background: var(--paper);
transform: translateY(46px);
-webkit-animation: paper05 var(--duration) linear infinite;
animation: paper05 var(--duration) linear infinite;
}

.typewriter .paper:before {
content: "";
position: absolute;
left: 6px;
right: 6px;
top: 7px;
border-radius: 2px;
height: 4px;
transform: scaleY(0.8);
background: var(--text);
box-shadow: 0 12px 0 var(--text), 0 24px 0 var(--text), 0 36px 0 var(--text);
}

.typewriter .keyboard {
width: 120px;
height: 56px;
margin-top: -10px;
z-index: 1;
position: relative;
}

.typewriter .keyboard:before, .typewriter .keyboard:after {
content: "";
position: absolute;
}

.typewriter .keyboard:before {
top: 0;
left: 0;
right: 0;
bottom: 0;
border-radius: 7px;
background: linear-gradient(135deg, var(--blue), var(--blue-dark));
transform: perspective(10px) rotateX(2deg);
transform-origin: 50% 100%;
}

.typewriter .keyboard:after {
left: 2px;
top: 25px;
width: 11px;
height: 4px;
border-radius: 2px;
box-shadow: 15px 0 0 var(--key), 30px 0 0 var(--key), 45px 0 0 var(--key), 60px 0 0 var(--key), 75px 0 0 var(--key), 90px 0 0 var(--key), 22px 10px 0 var(--key), 37px 10px 0 var(--key), 52px 10px 0 var(--key), 60px 10px 0 var(--key), 68px 10px 0 var(--key), 83px 10px 0 var(--key);
-webkit-animation: keyboard05 var(--duration) linear infinite;
animation: keyboard05 var(--duration) linear infinite;
}

@keyframes bounce05 {
85%, 92%, 100% {
  transform: translateY(0);
}

89% {
  transform: translateY(-4px);
}

95% {
  transform: translateY(2px);
}
}

@keyframes slide05 {
5% {
  transform: translateX(14px);
}

15%, 30% {
  transform: translateX(6px);
}

40%, 55% {
  transform: translateX(0);
}

65%, 70% {
  transform: translateX(-4px);
}

80%, 89% {
  transform: translateX(-12px);
}

100% {
  transform: translateX(14px);
}
}

@keyframes paper05 {
5% {
  transform: translateY(46px);
}

20%, 30% {
  transform: translateY(34px);
}

40%, 55% {
  transform: translateY(22px);
}

65%, 70% {
  transform: translateY(10px);
}

80%, 85% {
  transform: translateY(0);
}

92%, 100% {
  transform: translateY(46px);
}
}

@keyframes keyboard05 {
5%, 12%, 21%, 30%, 39%, 48%, 57%, 66%, 75%, 84% {
  box-shadow: 15px 0 0 var(--key), 30px 0 0 var(--key), 45px 0 0 var(--key), 60px 0 0 var(--key), 75px 0 0 var(--key), 90px 0 0 var(--key), 22px 10px 0 var(--key), 37px 10px 0 var(--key), 52px 10px 0 var(--key), 60px 10px 0 var(--key), 68px 10px 0 var(--key), 83px 10px 0 var(--key);
}

9% {
  box-shadow: 15px 2px 0 var(--key), 30px 0 0 var(--key), 45px 0 0 var(--key), 60px 0 0 var(--key), 75px 0 0 var(--key), 90px 0 0 var(--key), 22px 10px 0 var(--key), 37px 10px 0 var(--key), 52px 10px 0 var(--key), 60px 10px 0 var(--key), 68px 10px 0 var(--key), 83px 10px 0 var(--key);
}

18% {
  box-shadow: 15px 0 0 var(--key), 30px 0 0 var(--key), 45px 0 0 var(--key), 60px 2px 0 var(--key), 75px 0 0 var(--key), 90px 0 0 var(--key), 22px 10px 0 var(--key), 37px 10px 0 var(--key), 52px 10px 0 var(--key), 60px 10px 0 var(--key), 68px 10px 0 var(--key), 83px 10px 0 var(--key);
}

27% {
  box-shadow: 15px 0 0 var(--key), 30px 0 0 var(--key), 45px 0 0 var(--key), 60px 0 0 var(--key), 75px 0 0 var(--key), 90px 0 0 var(--key), 22px 12px 0 var(--key), 37px 10px 0 var(--key), 52px 10px 0 var(--key), 60px 10px 0 var(--key), 68px 10px 0 var(--key), 83px 10px 0 var(--key);
}

36% {
  box-shadow: 15px 0 0 var(--key), 30px 0 0 var(--key), 45px 0 0 var(--key), 60px 0 0 var(--key), 75px 0 0 var(--key), 90px 0 0 var(--key), 22px 10px 0 var(--key), 37px 10px 0 var(--key), 52px 12px 0 var(--key), 60px 12px 0 var(--key), 68px 12px 0 var(--key), 83px 10px 0 var(--key);
}

45% {
  box-shadow: 15px 0 0 var(--key), 30px 0 0 var(--key), 45px 0 0 var(--key), 60px 0 0 var(--key), 75px 0 0 var(--key), 90px 2px 0 var(--key), 22px 10px 0 var(--key), 37px 10px 0 var(--key), 52px 10px 0 var(--key), 60px 10px 0 var(--key), 68px 10px 0 var(--key), 83px 10px 0 var(--key);
}

54% {
  box-shadow: 15px 0 0 var(--key), 30px 2px 0 var(--key), 45px 0 0 var(--key), 60px 0 0 var(--key), 75px 0 0 var(--key), 90px 0 0 var(--key), 22px 10px 0 var(--key), 37px 10px 0 var(--key), 52px 10px 0 var(--key), 60px 10px 0 var(--key), 68px 10px 0 var(--key), 83px 10px 0 var(--key);
}

63% {
  box-shadow: 15px 0 0 var(--key), 30px 0 0 var(--key), 45px 0 0 var(--key), 60px 0 0 var(--key), 75px 0 0 var(--key), 90px 0 0 var(--key), 22px 10px 0 var(--key), 37px 10px 0 var(--key), 52px 10px 0 var(--key), 60px 10px 0 var(--key), 68px 10px 0 var(--key), 83px 12px 0 var(--key);
}

72% {
  box-shadow: 15px 0 0 var(--key), 30px 0 0 var(--key), 45px 2px 0 var(--key), 60px 0 0 var(--key), 75px 0 0 var(--key), 90px 0 0 var(--key), 22px 10px 0 var(--key), 37px 10px 0 var(--key), 52px 10px 0 var(--key), 60px 10px 0 var(--key), 68px 10px 0 var(--key), 83px 10px 0 var(--key);
}

81% {
  box-shadow: 15px 0 0 var(--key), 30px 0 0 var(--key), 45px 0 0 var(--key), 60px 0 0 var(--key), 75px 0 0 var(--key), 90px 0 0 var(--key), 22px 10px 0 var(--key), 37px 12px 0 var(--key), 52px 10px 0 var(--key), 60px 10px 0 var(--key), 68px 10px 0 var(--key), 83px 10px 0 var(--key);
}
}
</style>