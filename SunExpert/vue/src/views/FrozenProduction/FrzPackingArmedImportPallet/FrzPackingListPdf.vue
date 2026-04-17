<template>
    <div class="d-flex align-center flex-column">
        <!-- Email Dialog -->
        <v-dialog v-model="emailDialog" max-width="500px">
            <v-card>
                <v-card-title class="headline">Enviar Packing List por Correo</v-card-title>
                <v-card-text>
                    <v-text-field
                        v-model="emailForm.to"
                        label="Correos Destino (separados por coma)"
                        placeholder="comercial@sunshineperu.com, calidad@sunshineperu.com"
                        outlined
                        dense
                    ></v-text-field>
                    <v-text-field
                        v-model="emailForm.subject"
                        label="Asunto"
                        outlined
                        dense
                    ></v-text-field>
                    <v-textarea
                        v-model="emailForm.body"
                        label="Cuerpo del Correo"
                        outlined
                        dense
                        rows="4"
                    ></v-textarea>
                </v-card-text>
                <v-card-actions>
                    <v-spacer></v-spacer>
                    <v-btn color="grey" text @click="emailDialog = false">Cancelar</v-btn>
                    <v-btn color="primary" text @click="sendPdfEmail()">Enviar Correo</v-btn>
                </v-card-actions>
            </v-card>
        </v-dialog>
        
        <v-dialog v-model="loadingDialog" hide-overlay persistent width="300">
            <v-card color="primary" dark>
                <v-card-text class="pt-3 text-center">
                    {{ loadingText }}
                    <v-progress-linear indeterminate color="white" class="mb-0 mt-2"></v-progress-linear>
                </v-card-text>
            </v-card>
        </v-dialog>

        <v-card width="100%">
            <s-toolbar
                label="Impresión de Packing List"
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
							x-small
							color="success"
                            class="mr-2"
                            title="Enviar por Correo"
							@click="openEmailDialog()"
						>	<v-icon medium>mdi-email</v-icon>				
						</v-btn>
						<v-btn 
							fab 	
							x-small
							color="info"
                            title="Descargar PDF"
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
                :filename="'PACKING_LIST_' + headerData.customer + '_' + $moment().format('YYYYMMDD_HHmmss')"
                :paginate-elements-by-height="1200"
                :pdf-quality="2"
                pdf-format="a4"
                pdf-orientation="portrait"
                pdf-content-width="800px" 
                :manual-pagination="true"
				:margin="1"
                @progress="onProgress($event)"
                @beforeDownload="beforeDownload($event)"
                ref="html2Pdf">
                <section slot="pdf-content">
                    <div style="
                        position: relative;
                        font-family: Arial, sans-serif;
                    ">
                        <!-- HEADER LOGO -->
                        <div style="padding: 30px 40px 10px 40px;">
                            <img src="/static/logo_sp.png" alt="Sunshine Logo" style="width: 150px; height: auto;">
                        </div>

                        <!-- TITLE -->
                        <div style="padding: 0 40px;">
                            <div style="background-color: #e0e0e0; border: 1px solid #000; text-align: center; padding: 10px 0; margin-bottom: 20px;">
                                <h1 style="font-size: 20px; font-weight: bold; margin: 0; font-family: Arial, sans-serif;">PACKING LIST</h1>
                            </div>
                        </div>

                        <!-- TOP HEADER DATA -->
                        <div style="padding: 0 40px; margin-bottom: 20px; font-size: 10px; line-height: 1.5;">
                            <table style="width: 100%; border-collapse: collapse; border: 1px solid #000;">
                                <tbody>
                                    <tr>
                                        <td style="width: 25%; font-weight: bold; padding: 3px 5px;">LOADING DATE</td>
                                        <td style="width: 5%; text-align: center;">:</td>
                                        <td style="width: 20%; padding: 3px 5px;">{{ headerExtra.LoadingDate }}</td>
                                        <td style="width: 25%; font-weight: bold; padding: 3px 5px;">CONTAINER N°</td>
                                        <td style="width: 5%; text-align: center;">:</td>
                                        <td style="width: 20%; padding: 3px 5px;">{{ headerExtra.ContainerNumber }}</td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: bold; padding: 3px 5px;">CUSTOMER</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerData.customer }}</td>
                                        <td style="font-weight: bold; padding: 3px 5px;">BOXES</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ totals.boxes }}</td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: bold; padding: 3px 5px;">PURCHASE ORDER N°</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerData.po }}</td>
                                        <td style="font-weight: bold; padding: 3px 5px;">NET WEIGHT</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ totals.netWeight.toFixed(2) }}</td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: bold; padding: 3px 5px;">DESCRIPTION OF GOODS</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerData.product }}</td>
                                        <td style="font-weight: bold; padding: 3px 5px;">GROSS WEIGHT</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.GrossWeight ? parseFloat(headerExtra.GrossWeight).toFixed(2) : totals.netWeight.toFixed(2) }}</td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: bold; padding: 3px 5px;">VARIETY</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerData.variety }}</td>
                                        <td style="font-weight: bold; padding: 3px 5px;">TEMPERATURE</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.Temperature }}</td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: bold; padding: 3px 5px;">PRESENTATION</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerData.presentation }}</td>
                                        <td style="font-weight: bold; padding: 3px 5px;">CUSTOMS SEAL</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.CustomsSeal }}</td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: bold; padding: 3px 5px;">BOOKING</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.Booking }}</td>
                                        <td style="font-weight: bold; padding: 3px 5px;">SHIPPING SEAL</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.ShippingSeal }}</td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: bold; padding: 3px 5px;">SHIPPING LINE</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.ShippingLine }}</td>
                                        <td style="font-weight: bold; padding: 3px 5px;">SUNSHINE SEALS</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.SunshineSeals }}</td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: bold; padding: 3px 5px;">VESSEL & VOYAGE</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.VesselVoyage }}</td>
                                        <td style="font-weight: bold; padding: 3px 5px;">STICKERS SEALS</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.StickersSeals }}</td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: bold; padding: 3px 5px;">POD</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.POD }}</td>
                                        <td style="font-weight: bold; padding: 3px 5px;">OTHER SEALS</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.OtherSeals }}</td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: bold; padding: 3px 5px;">ETD</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.ETD }}</td>
                                        <td style="font-weight: bold; padding: 3px 5px;">THERMOREGISTER BRAND</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.ThermoregisterBrand }}</td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: bold; padding: 3px 5px;">ETA</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.ETA }}</td>
                                        <td style="font-weight: bold; padding: 3px 5px;">THERMOREGISTER N°</td>
                                        <td style="text-align: center;">:</td>
                                        <td style="padding: 3px 5px;">{{ headerExtra.ThermoregisterNumber }}</td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>

                        <!-- DETAILS TABLE -->
                        <div style="padding: 0 40px; margin-bottom: 30px; font-size: 10px;">
                            <div style="text-align: center; border: 1px solid #000; border-bottom: none; font-weight: bold; padding: 5px 0;">
                                BOXES PER PRODUCTION CODE
                            </div>
                            <table style="width: 100%; border-collapse: collapse; border: 1px solid #000; text-align: center;">
                                <thead>
                                    <tr style="background-color: #e0e0e0;">
                                        <th style="border: 1px solid #000; padding: 5px;">DESCRIPTION<br>OF GOODS</th>
                                        <th style="border: 1px solid #000; padding: 5px;">PRODUCTION<br>CODE</th>
                                        <th style="border: 1px solid #000; padding: 5px;">QUANTITY<br>OF BOXES</th>
                                        <th style="border: 1px solid #000; padding: 5px;">NET<br>WEIGHT (KG)</th>
                                        <th style="border: 1px solid #000; padding: 5px;">EXPIRATION<br>DATE</th>
                                        <th style="border: 1px solid #000; padding: 5px;">HARVEST</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr v-for="(item, index) in tableDetails" :key="index">
                                        <td style="border: 1px solid #000; padding: 5px;">{{ item.description }}</td>
                                        <td style="border: 1px solid #000; padding: 5px;">{{ item.code }}</td>
                                        <td style="border: 1px solid #000; padding: 5px;">{{ item.boxes }}</td>
                                        <td style="border: 1px solid #000; padding: 5px;">{{ item.netWeight }}</td>
                                        <td style="border: 1px solid #000; padding: 5px;">{{ item.expiration }}</td>
                                        <td v-if="index === 0" :rowspan="tableDetails.length" style="border: 1px solid #000; padding: 5px; vertical-align: middle;">
                                            {{ overallHarvest }}
                                        </td>
                                    </tr>
                                    <tr v-if="tableDetails.length === 0">
                                        <td colspan="6" style="border: 1px solid #000; padding: 10px;">No hay detalles disponibles</td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>

                        <!-- SUMMARY -->
                        <div style="padding: 0 40px; margin-bottom: 20px; font-size: 10px;">
                            <div style="text-decoration: underline; margin-bottom: 5px;">SUMMARY</div>
                            <table style="width: 60%; border-collapse: collapse; border: 1px solid #000; text-align: center;">
                                <thead>
                                    <tr style="background-color: #e0e0e0;">
                                        <th style="border: 1px solid #000; padding: 5px;">DESCRIPTION<br>OF GOODS</th>
                                        <th style="border: 1px solid #000; padding: 5px;">BOXES</th>
                                        <th style="border: 1px solid #000; padding: 5px;">NET WEIGHT (KG)</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr v-for="(sum, idx) in summary" :key="'sum-'+idx">
                                        <td style="border: 1px solid #000; padding: 5px;">{{ sum.description }}</td>
                                        <td style="border: 1px solid #000; padding: 5px;">{{ sum.boxes }}</td>
                                        <td style="border: 1px solid #000; padding: 5px;">{{ sum.netWeight.toFixed(2) }}</td>
                                    </tr>
                                    <tr style="background-color: #e0e0e0; font-weight: bold;">
                                        <td style="border: 1px solid #000; padding: 5px;">TOTAL</td>
                                        <td style="border: 1px solid #000; padding: 5px;">{{ totals.boxes }}</td>
                                        <td style="border: 1px solid #000; padding: 5px;">{{ totals.netWeight.toFixed(2) }}</td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>

                        <!-- OBSERVATIONS -->
                        <div style="padding: 0 40px; font-size: 10px; line-height: 1.4;">
                            <div style="font-weight: bold; font-style: italic;">OBSERVATIONS:</div>
                            <div style="border-bottom: 1px solid #000;">
                                <span style="font-style: italic;">Thermoregister Block number: AT THE BEGINNING AND THE END THE CONTAINER</span>
                            </div>
                            <div style="border-bottom: 1px solid #000; margin-top: 5px; width: 35%;">
                                <div style="background-color: #00ffff; display: inline-block; padding: 1px 15px; border: 1px solid #000; border-bottom: none; font-weight: bold;">
                                    LOADED ON {{ palletsCount }} PALLET
                                </div>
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
    import GenEmailService from "@/services/General/GenEmailService.js"

    export default{ 
        name: 'FrzPackingListPdf',
        components:{
            VueHtml2pdf
        },
        props:{
            palletsData: {
				type: Array,
				default: () => [],
			},
            headerDataIn: {
                type: Array,
                default: () => []
            }
        },
        data(){
            return{
                loadingDialog: false,
                loadingText: 'Cargando...',
                emailDialog: false,
                isForEmail: false,
                emailForm: {
                    to: '',
                    subject: '',
                    body: ''
                },
                headerExtra: {},
                headerData: {
                    customer: '',
                    po: '',
                    product: '',
                    variety: '',
                    presentation: ''
                },
                tableDetails: [],
                summary: [],
                totals: {
                    boxes: 0,
                    netWeight: 0
                },
                palletsCount: 0,
                overallHarvest: ''
            }
        },
        watch: {
            palletsData: {
                immediate: true,
                handler(newVal) {
                    if (newVal && newVal.length > 0) {
                        this.processData();
                    }
                }
            }
        },
        methods:{ 
            processData() {
                if (!this.palletsData || this.palletsData.length === 0) return;

                // Assuming all selected pallets share similar header info
                const firstPallet = this.palletsData[0];
                this.headerData.customer = firstPallet.PalCustomer || '';
                this.headerData.po = firstPallet.PalSaleOrderNumber || '';
                this.headerData.product = firstPallet.PalProduct || '';
                this.headerData.variety = firstPallet.PalProduct || ''; // Often variety is part of product name
                this.headerData.presentation = firstPallet.PalPresentation || firstPallet.PalCutType || '';
                
                if (this.headerDataIn && this.headerDataIn.length > 0) {
                    this.headerExtra = this.headerDataIn[0];
                } else {
                    this.headerExtra = {};
                }

                const uniquePallets = new Set();
                this.tableDetails = [];
                let t_boxes = 0;
                let t_weight = 0;

                const summaryMap = {};

                const harvestSet = new Set();

                // Process each details (flat list)
                this.palletsData.forEach(d => {
                    uniquePallets.add(d.PalID);
                    
                    if (d.DerProductDescription || d.DerBoxQuantity > 0) {
                        const desc = d.DerProductDescription || '';
                        const boxes = d.DerBoxQuantity || 0;
                        const weight = d.DerWeightKg || 0;
                        const harvestVal = d.DerAux1 || d.DerShipmentPalletNumber || '';

                        if (harvestVal) harvestSet.add(harvestVal);

                        this.tableDetails.push({
                            description: desc,
                            code: d.DerTraceabilityCode || '',
                            boxes: boxes,
                            netWeight: weight,
                            expiration: d.DerExpirationDate ? this.$moment(d.DerExpirationDate).format('YYYY-MM-DD') : ''
                        });

                        t_boxes += boxes;
                        t_weight += weight;

                        if (!summaryMap[desc]) {
                            summaryMap[desc] = { description: desc, boxes: 0, netWeight: 0 };
                        }
                        summaryMap[desc].boxes += boxes;
                        summaryMap[desc].netWeight += weight;
                    }
                });

                this.palletsCount = uniquePallets.size;
                this.totals.boxes = t_boxes;
                this.totals.netWeight = t_weight;
                this.summary = Object.values(summaryMap);
                this.overallHarvest = Array.from(harvestSet).join(', ');
            },
            downloadPdf(){
                this.isForEmail = false;
                this.$refs.html2Pdf.generatePdf();
            },
            openEmailDialog() {
                const shipmentName = this.headerExtra.PalShipmentNumber || 'Desconocido';
                this.emailForm.to = 'comercial@sunshineperu.com, calidad@sunshineperu.com';
                this.emailForm.subject = `Packing List - Embarque: ${shipmentName}`;
                this.emailForm.body = `Estimados,\n\nAdjunto sírvase encontrar el Packing List correspondiente al embarque ${shipmentName}.\n\nSaludos cordiales.`;
                this.emailDialog = true;
            },
            sendPdfEmail() {
                if (!this.emailForm.to) {
                    this.$fun.alert('Especifique al menos un destinatario', 'warning');
                    return;
                }
                this.isForEmail = true;
                this.emailDialog = false;
                this.loadingText = "Generando y enviando correo...";
                this.loadingDialog = true;
                this.$refs.html2Pdf.generatePdf();
            },
            onProgress(progress) {
				console.log(`PDF generation progress: ${progress}%`)
			},
			beforeDownload ({ html2pdf, options, pdfContent }) {
                html2pdf().set(options).from(pdfContent).toPdf().get('pdf').then(async (pdf) => {
                    if (!this.isForEmail) {
                        const filename = 'PACKING_LIST_' + this.headerData.customer + '_' + this.$moment().format('YYYYMMDD_HHmmss') + '.pdf';
                        pdf.save(filename);
                    } else {
                        const pdfBaseUrl = pdf.output('datauristring');
                        const base64Data = pdfBaseUrl.split(',')[1];
                        
                        const payload = {
                            emailTo: this.emailForm.to,
                            subject: this.emailForm.subject,
                            bodyMail: this.emailForm.body.replace(/\n/g, '<br>'),
                            nameFile: `PACKING_LIST_${this.headerExtra.PalShipmentNumber || 'Doc'}.pdf`,
                            attachmentBytes: base64Data
                        };

                        try {
                            const response = await GenEmailService.sendEmail(payload, this.$fun.getUserID());
                            this.loadingDialog = false;
                            
                            if (response && response.status === 200) {
                                this.$fun.alert('Correo enviado exitosamente', 'success');
                            } else {
                                this.$fun.alert('Error al enviar el correo.', 'error');
                            }
                        } catch (error) {
                            console.error(error);
                            this.loadingDialog = false;
                            
                            this.$fun.alert('Ocurrió un error en el servidor al enviar correo', 'error');
                        }
                    }
                });
            }
        }
    }
</script>
