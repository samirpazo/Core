<template>
    <v-card>
        <div class="modal" >
            <div class="modal-content" style="width: 70%; ">
                <s-toolbar
                    label="Impresion de Recepcion de Fruta"
                    dark
                    :color="'#BAB6B5'"
                    close
                    @close="$emit('close')"
                    class="mb-6"
                    print @print="downloadPdf()"
                ></s-toolbar>
                <vue-html2pdf
                :show-layout="true"
                :float-layout="false"
                :enable-download="false"
                :preview-modal="true"
                :filename="'Report' "
                :paginate-elements-by-height="1200"
                :pdf-quality="2"
                pdf-format="a4"
                pdf-orientation="portrait"
                pdf-content-width="100%" 
                :manual-pagination="true"
				:margin="1"
                 ref="html2Pdf">	
                <section slot="pdf-content"> 
              
                    <div>
                         
                        <div style="align-items: center;border-bottom: 1.5px solid red;width: 90%; margin: auto; margin-top: 5%" >
                              <table class="table-header" style="border: none;">
                                <tbody style="font-size: 10px;">
                                    <tr style="border: none;">
                                        <td rowspan="6" style="border: none;width: 30%;">
                                            <img  width="100px" 
                                             
                                                src="../../../../public/static/logo_sp.png"
                                                alt="User Image"
                                                ref="userImage"/> 
                                        </td>
                                        <td rowspan="6" style="border: none;text-align: center;width: 40%;">
                                            <p class="text-celd" style="margin-bottom: 0px;text-align: center;">GUIA INTERNA DE MATERIA PRIMA </p>
                                            <P class="text-celd" style="text-align: center;">RECEPCION  CONGELADOS</P>
                                            
                                        </td>
                                        
                                        <td style="border: none;text-align: end;"><span>Codigo :</span>
                                        </td>
                                        <!-- <td style="border: none;"><span>AP-FR-225</span> -->
                                            <td style="border: none;"><span>{{Codigo_Format}}</span>
                                        </td>
                                    </tr>
                                    <tr><td style="border: none;text-align: end;">Versión :</td><td style="border: none;">04</td></tr>
                                    <tr><td style="border: none;text-align: end;">F. de Creación :</td><td style="border: none;">12/10/2013</td></tr>
                                    <tr><td style="border: none;text-align: end;">Última Revisión :</td><td style="border: none;">05/01/2024</td></tr>
                                    <tr><td style="border: none;text-align: end;">Página :</td><td style="border: none;">1 de 1</td></tr>
                                    <tr><td style="border: none;text-align: end;">Anexos :</td><td style="border: none;">0</td></tr>
                                </tbody>
                            </table>                           
                        </div>
                       
                        <div style="align-items: center;">
                            <table class="" style="width: 90%; margin: auto;" >
                                 <thead>
                                     
                                    <tr></tr>
                                    <tr></tr>
                                    <tr></tr>
                                 </thead>
                                <tbody class="table-body">
                                    <tr >                                    
                                        <td >Fecha Recepcion:  {{ $fun.formatDateView(referralGuideSelected.DateDocument) }} </td>
                                        <td > </td>
                                        <td style="border: 1px solid red;"> N° : {{ referralGuideSelected.RfsCode}} </td>                                      
                                    </tr> 
                                    <tr >                                    
                                        <td style="font-weight: bold;"><b>Proveedor : </b> {{ referralGuideSelected.PrdCardNameResponsable }} </td>
                                        <td > Lote de Materia Prima </td>
                                        <td > {{ referralGuideSelected.PrfYuliano }} </td>                                      
                                    </tr> 
                                    <tr >                                    
                                        <td style="font-weight: bold;"><b>Guia de Remision Remitente : </b> {{ referralGuideSelected.RcfNumberReferralGuide }} </td>
                                        <td > N° de Operación </td>
                                        <td style="border: 1px solid black;">  </td>                                      
                                   </tr>  
                                </tbody>                                    
                            </table>
                            <table class="table table-bordered" style="border-collapse: collapse; font-size: 10px; width: 90%; margin: auto;">
                                <tbody>
                                    <tr>
                                        <td style="padding-left: 20px;">Materia Prima : 
                                            
                                        </td>
                                        <td style="text-align: center;">
                                            {{ referralGuideSelected.TypeCultiveName }}</td>
                                        <td>Variedad :</td>
                                        <td colspan="2" style="text-align: center;">{{ referralGuideSelected.VrtName + " - "  + referralGuideSelected.TypeCropName}}</td>
                                        <td colspan="2" style="text-align: center;">Materia Prima no Procesable</td>
                                        <td rowspan="2" style="text-align: center;">Motivo</td>
                                    </tr>
                                    <tr style="text-align: center;">
                                        <td style="">Datos de Recepcion</td>
                                        <td style="width: 60px;">Detalle</td>
                                        <!-- <td style="width: 60px;">Tipo de Envase</td> -->
                                        <td style="width: 60px;">Cantidad Calibrada</td>
                                        <td style="width: 60px;">Peso a Pagar(KG)</td>
                                        <td style="width: 60px;">Peso Calibrado (KG)</td>
                                        <td style="width: 60px;">Peso Descarte (KG)</td>
                                        <td style="width: 60px;">Descarte (%)</td>
                                    </tr>
                                    <tr>
                                        <td >Peso Guia (KG)</td>
                                        <td style="text-align: center;">{{ referralGuideSelected.RcfWeightGuide | numberDefault }}</td> 
                                        <!-- <td style="text-align: center;">{{ referralGuideSelected.TypeChargeName }}</td> -->
                                        <td style="text-align: center;">{{ referralGuideSelected.RcfCalibratedQuantity | numberDefault }}</td> 
                                        <td style="text-align: center;">{{ (parseFloat(referralGuideSelected.RfsWeigth) + parseFloat(referralGuideSelected.RfsWeightDiscart)  ) | numberDefault }}</td>
                                        <!-- <td style="text-align: center;">{{ referralGuideSelected.RcfWeightWash }}</td>  -->
                                        <td style="text-align: center;">{{ referralGuideSelected.RfsWeigth | numberDefault }}</td> 
                                        <td style="text-align: center;">{{ referralGuideSelected.tolWeiDisSelToleranceAcceptedCalculate | numberDefault }}</td>
                                        <!-- <td style="text-align: center;">{{ referralGuideSelected.RfsWeightDiscart }}</td> -->
                                        <td style="text-align: center;">{{ referralGuideSelected.tolWeiDisSelToleranceAcceptedCalculatePR | numberDefault }}</td> 
                                        <td ></td>
                                    </tr>
                                    <tr>
                                        <td >Peso Recepcion (KG)</td>
                                        <td style="text-align: center;">{{ referralGuideSelected.WbbNetWeight | numberDefault }}</td> 
                                        <!-- <td ></td> -->
                                        <td ></td>
                                        <td ></td>
                                        <td ></td>
                                        <td ></td>
                                        <td ></td>
                                        <td ></td>
                                    </tr>
                                    <tr>
                                        <td >Tipo de Envase </td>
                                        <td style="text-align: center;">{{ referralGuideSelected.TypeChargeName }}</td> 
                                        <!-- <td ></td> -->
                                        <td ></td>
                                        <td ></td>
                                        <td ></td>
                                        <td ></td>
                                        <td ></td>
                                        <td ></td>
                                    </tr>
                                    <tr >
                                        <td  style=" ">Cantidad Recepcionada </td>
                                        <td  style=" text-align: center;"> {{ referralGuideSelected.AmountJabasWeigh | numberDefault }}</td>
                                        <!-- <td  style="color: white;height: 17px;"> </td> -->
                                        <td  style="color: white;height: 17px;"> </td>
                                        <td  style="color: white;height: 17px;"> </td>
                                        <td  style="color: white;height: 17px;"> </td>
                                        <td  style="color: white;height: 17px;"> </td>
                                        <td  style="color: white;height: 17px;"> </td>
                                        <td  style="color: white;height: 17px;"> </td>
                                    </tr>
                                    <tr >
                                        <td  style="height: 17px;"> Peso Bolilla </td>
                                        <td  style="color: white;height: 17px;">  </td>
                                        <!-- <td  style="color: white;height: 17px;"> </td> -->
                                        <td  style="color: white;height: 17px;"> </td>
                                        <td  style="height: 17px;text-align: center;"> {{ parseFloat(referralGuideSelected.RfsWeightBolilloc)  | numberDefault }} </td>
                                        <td  style="text-align: center;height: 17px;">{{ parseFloat(referralGuideSelected.RfsWeightBolilloc) | numberDefault }}  </td>
                                        <td  style="color: white;height: 17px;"> </td>
                                        <td  style="color: white;height: 17px;"> </td>
                                        <td  style="color: white;height: 17px;"> </td>
                                    </tr>
                                    <tr >
                                        <td  style="height: 17px;"> Devolucion </td>
                                        <!-- <td  style="color: white;height: 17px;"> {{ isNaN(referralGuideSelected.RfsWeightDevolutionByPay) ?? '0',  referralGuideSelected.RfsWeightDevolutionByPay}} </td> -->
                                        <td  style="color: white;height: 17px;"> {{ referralGuideSelected.RfsWeightDevolutionByPay || 0 }} </td>
                                        <!-- <td  style="color: white;height: 17px;"> </td> -->
                                        <td  style="color: white;height: 17px;"> </td>
                                        <td  style="height: 17px;text-align: center;"> {{ parseFloat(referralGuideSelected.RfsWeightDevolutionByPay)  | numberDefault }} </td>
                                        <td  style="text-align: center;height: 17px;">{{ parseFloat(referralGuideSelected.RfsWeightDevolutionByPay) | numberDefault }}  </td>
                                        <td  style="color: white;height: 17px;"> </td>
                                        <td  style="color: white;height: 17px;"> </td>
                                        <td  style="color: white;height: 17px;"> </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Total (Kilos) a Pagar:</td>
                                        <td>{{ (referralGuideSelected.RcfCalibratedQuantity ) | numberDefault }}</td>
                                        <!-- <td></td>  -->
                                        <td style="text-align: center;">{{ (parseFloat(referralGuideSelected.RfsWeigth) + parseFloat(referralGuideSelected.RfsWeightDiscart) + parseFloat(referralGuideSelected.RfsWeightBolilloc)
                                     + parseFloat(referralGuideSelected.RfsWeightDevolutionByPay) ) | numberDefault }}</td>
                                        <td>{{ (parseFloat(referralGuideSelected.RfsWeigth) + parseFloat(referralGuideSelected.RfsWeightBolilloc) + 
                                    parseFloat(referralGuideSelected.RfsWeightDevolutionByPay) ) | numberDefault }}</td>
                                        <td style="text-align: center;">{{ referralGuideSelected.tolWeiDisSelToleranceAcceptedCalculate | numberDefault }}</td>
                                        <!-- <td style="text-align: center;">{{ referralGuideSelected.RfsWeightDiscart }}</td> -->
                                        <td style="text-align: center;">{{ referralGuideSelected.tolWeiDisSelToleranceAcceptedCalculatePR | numberDefault }}</td> 
                                        <td></td>
                                    </tr>
                                </tbody>
                            </table>
                            <br> 
                            <div style="border: 0.6px solid black;font-size: 10px; width: 90%; margin: auto;">
                                <p style="height: 25px;justify-content:start;padding: 2px;">Observaciones: &nbsp;&nbsp;&nbsp;&nbsp;{{referralGuideSelected.RfsObservation  }}</p>
                            </div>
                            <br>
                            <br>
                           
                        
                           <!-- <div  style="display: inline;font-size: 10px;"> 
                                <div style="margin-bottom: 0px;padding-bottom: 0px;width: 50%;text-align: center;display: inline-block;">
                                    <v-img v-if="SignatureImage 		!= null" 		contain :src="SignatureImage" 		        height="150"></v-img> ______________________________</div>
                                <div style="margin-bottom: 0px;padding-bottom: 0px;width: 50%;text-align: center;display: inline-block;">
                                    <v-img v-if="SignatureImageSuper 		!= null" 		contain :src="SignatureImageSuper" 		height="150"></v-img>______________________________</div>
                            </div>
                            <div  style="font-size: 10px;" > 
                                <div class="col-6 text-center" style="width: 50%;text-align: center;display: inline-block;">RECEPCION CONGELADO</div>
                                <div class="col-6 text-center" style="width: 50%;text-align: center;display: inline-block;">PROVEEDOR</div>
                            </div>-->
                            <div  style="display: inline;font-size: 10px;"> 
                            <v-row >
                               
                                <v-col style="text-align: center;">	
                                <br> 
                                <br> 
                                <!-- <br>  -->
                                 
                                    <!-- <v-img v-if="SignatureImage 		!= null" 		contain :src="SignatureImage" 		height="150">	</v-img> -->
                                    _____________________________</v-col>
                                
                                <v-col style="text-align: center;">
                                <br> 
                                <br> 
                                <!-- <br>  -->
                                
                                    	<!-- <v-img v-if="SignatureImageSuper 	!= null" 		contain :src="SignatureImageSuper" 	height="150">	</v-img> -->
                                        _____________________________</v-col>
                            </v-row>	
                            <v-row >
                                <v-col style="width: 50%;text-align: center;display: inline-block;">RECEPCION CONGELADO</v-col>
                                <v-col style="width: 50%;text-align: center;display: inline-block;">PROVEEDOR</v-col>
                            </v-row>	
                            </div>
                        </div>
                    </div>
                
                </section>> 
                </vue-html2pdf>
            </div>
        </div>
    </v-card>
</template>
<script>
    import moment from 'moment';
    import VueHtml2pdf from 'vue-html2pdf'
    //import jsPDF from 'jspdf';
    import _sHelper from "@/services/HelperService";
    import _sParameter from "@/services/General/ParameterService.js";

    export default{ 
        props:{
            referralGuideSelected: {
				type: Object,
				default: null,
			},
        },
        components:{
            VueHtml2pdf
        },
        data(){
            return{
                SignatureImage: null,
				SignatureImageSuper: null,
                BossName: "GINO HERNAN BENITES CIEZA",
                Codigo_Format: 'SIG-CA-AP-FR-225',
            }
            
        },
        methods:{
            downloadPdf(){
                this.$refs.html2Pdf.generatePdf();
                // this.$refs.html2Pdf.generatePdf();
//                 const contentToExport = this.$refs.testHtml;
//                 const content = document.getElementById('testHtml').innerHTML;
     
//                  // Crear una nueva ventana
//                 const printWindow = window.open('', '_blank');

//                 // Contenido que deseas imprimir
//                 printWindow.document.write(`
//                 <html>
//                     <head>
//                     <title>Imprimir</title>
//                     <style>
//                         /* Aquí puedes añadir estilos para la impresión */
//                         body { font-family: Arial, sans-serif; }
//                         h1 { color: blue; }
//                         .table-container
// {
//     border: solid 1.5px black;
//     /* border-radius: 10px; */
//     width: 99% !important;
//     /* border-collapse: collapse; */
// }

// .table-header th{
//     width: 100px;
//     border-bottom: 2px solid black;
//     font-family: Arial Black, Helvetica, sans-serif;
//     font-size: 9px;
//     font-weight: bold;
//     line-height: 20px;
//     text-align: center;
// }

// .table-body td{
//     text-align: center;
//     font-family: Arial, Helvetica, sans-serif;
//     font-size: 9px;
//     line-height: 20px;
//     padding: 5px;
//     font-weight: bolder;
// }

// .table-body td:first-child{
//     text-align: left;
//     font-family: Arial Black, Helvetica, sans-serif;
//     font-weight: 700;
// }

// .modal {
//   display: flex;
//   justify-content: center;
//   align-items: center;
//   position: relative; 
//   top: 0;
//   left: 0;
//   width: 100%;
//   height: 100%;
//   background-color: rgba(0, 0, 0, 0.5);
//   z-index: 1000;
// }


// .modal-content {
//   background-color: #fff;
//   width: 210mm; /* Ancho de documento A4 */
//   height: 297mm; /* Alto de documento A4 */
//   padding: 20mm; /* Márgenes internos */
//   border: 1px solid #000;
// }

// .table-header{
//     border: solid 2px black;
//     border-radius: 10px;
//     width: 99% !important;
// }
// .table-header td + td {
    
//     border-left: 2px solid black; /* Ajusta el color y el grosor de la línea según sea necesario */
//     padding-left: 20px; /* Añade un espacio adicional a la izquierda para separar el contenido de la línea */
// }

// .text-celd{
//     margin:0px;
//     padding:2px;
//     font-family:Arial Black, Helvetica, sans-serif;
//     font-size: 10px;
//     font-weight:bold;
//     text-align:justify;
// }

// .table-bordered tr td{
//     padding: 2px;
//     border: 1px solid black;
// }
//                     </style>
//                     </head>
//                     <body>
//                     ${content}
//                     </body>
//                 </html>
//                 `);

//                 // Esperar a que se cargue el contenido
//                 printWindow.document.close();
//                 printWindow.focus();
//                 printWindow.print();
//                 printWindow.close();
                // RPT_General_Summary_Data_Maturation

                // const doc = new jsPDF({
                //     unit: 'mm',
                //     format: 'a4',
                //     orientation: 'portrait'
                // });

                // const fontSize = 8;
                // doc.setFontSize(fontSize);
                
                // const margins = { top: 10, bottom: 10, left: 10, right: 10 };
                
                // const columnWidth = [[100, 150,100,150],[70,70,70,70,70]];

                // const tables = contentToExport.querySelectorAll('table');

                // doc.html(contentToExport, {
                //     callback: () => {
                //         doc.save("impresion.pdf");
                //     },
                //     x: margins.left,
                //     y: margins.top,
                //     html2canvas: {
                //         scale: 0.3 // Escalar el contenido para reducir el tamaño
                //     }
                // });     
            },
           
            formatDate(date)
            {
                return moment(date).format('DD/MM/YYYY');
            },
            
            getImage(document, asigSig) {
				 
                 _sHelper.getPhotoFignature(document, this.$fun.getUserID()).then((rsp) => {
                   const blob = new Blob([rsp.data], {
                   type: "image/jpg",
                   });

                   let image = blob;
                   var reader = new FileReader();
                   reader.readAsDataURL(image);
                   reader.onloadend = () => {
                   asigSig(reader.result);
                   };
               });
           },
        },
        mounted(){
            console.log("referralGuideSelected", this.referralGuideSelected);

            },
        created () {
			this.years = this.$fun.getTop10LastYears();
			this.year = this.$moment().year();
            console.log("referralGuideSelected2222", this.referralGuideSelected);
            if(this.referralGuideSelected.PrdCardNameResponsable!=null){
				this.getImage("white", (blob) => {
					this.SignatureImage = blob;
				});
				this.getImage("white", (blob)=> {
					this.SignatureImageSuper = blob;
				} );
			}else{
				this.SignatureImage=null;
				this.SignatureImageSuper=null;
			}
            this.referralGuideSelected.RfsWeightDevolutionByPay = isNaN(this.referralGuideSelected.RfsWeightDevolutionByPay) ? 0 : this.referralGuideSelected.RfsWeightDevolutionByPay; 
            _sParameter.search({ PrmName: "CF-RECEPTION-FROZEN"}, this.$fun.getUserID()).then((r) => {
             
              this.Codigo_Format  = r.data.PrmValue ?? 0;
              console.log("codigo",this.Codigo_Format)
            });
		},
    }
</script>

<style>

.table-container
{
    border: solid 1.5px black;
    /* border-radius: 10px; */
    width: 99% !important;
    /* border-collapse: collapse; */
}

.table-header th{
    width: 100px;
    border-bottom: 2px solid black;
    font-family: Arial Black, Helvetica, sans-serif;
    font-size: 9px;
    font-weight: bold;
    line-height: 20px;
    text-align: center;
}

.table-body td{
    text-align: center;
    font-family: Arial, Helvetica, sans-serif;
    font-size: 9px;
    line-height: 20px;
    padding: 5px;
    font-weight: bolder;
}

.table-body td:first-child{
    text-align: left;
    font-family: Arial Black, Helvetica, sans-serif;
    font-weight: 700;
}

.modal {
  display: flex;
  justify-content: center;
  align-items: center;
  position: relative; 
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: rgba(0, 0, 0, 0.5);
  z-index: 1000;
}


.modal-content {
  background-color: #fff;
  width: 210mm; /* Ancho de documento A4 */
  height: 297mm; /* Alto de documento A4 */
  padding: 20mm; /* Márgenes internos */
  border: 1px solid #000;
}

.table-header{
    border: solid 2px black;
    border-radius: 10px;
    width: 99% !important;
}
.table-header td + td {
    
    border-left: 2px solid black; /* Ajusta el color y el grosor de la línea según sea necesario */
    padding-left: 20px; /* Añade un espacio adicional a la izquierda para separar el contenido de la línea */
}

.text-celd{
    margin:0px;
    padding:2px;
    font-family:Arial Black, Helvetica, sans-serif;
    font-size: 10px;
    font-weight:bold;
    text-align:justify;
}

.table-bordered tr td{
    padding: 2px;
    border: 1px solid black;
}
</style>