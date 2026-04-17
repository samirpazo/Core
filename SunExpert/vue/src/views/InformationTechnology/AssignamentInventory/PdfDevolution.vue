<template>
    <div class="d-flex align-center flex-column">
        <v-card>
            <s-toolbar
                label="Devolución de Equipos"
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
							color="warning"
							@click="downloadPdf(1)"
						>	<v-icon medium>mdi-printer</v-icon>
						</v-btn>
                        <v-btn 
                            fab
                            style="margin-right: 40px;"
                            x-small
                            color="info"
                            @click="downloadPdf(0)"
                        >	<v-icon medium>mdi-folder-google-drive</v-icon>
                        </v-btn>
                        <v-btn 
							fab 
                            x-small
							color="success"
							@click="saveSignaturesAndFingerPrints()"
						>	<v-icon medium>mdi-content-save</v-icon>				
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
                :filename="'Devolución.pdf'"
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
                            <div style="flex: 1; display: flex; justify-content: center; align-items: center;  padding: 10px;">
                                <img src="/static/logo_sp.png" alt="Logo" style="width: 140px; height: auto;">
                            </div>

                            <!-- Sección Central - Título -->
                            <div style="flex: 1.5; display: flex; justify-content: center; align-items: center;  padding: 10px; text-align: center;">
                                <h2 style="margin: 0; font-size: 13px; font-weight: bold; line-height: 14px;">ACTA DE DEVOLUCIÓN DE EQUIPO INFORMÁTICO</h2>
                            </div>

                            <!-- Sección Derecha - Información -->
                            <div style="flex: 1; font-size: 9.5px; text-align: center; border-bottom: 2px solid #000; font-weight: bold; line-height: 12px;" @dblclick="openEditModal">
                                <div style="display: flex; gap: 2px;">
                                    <div style="flex: 1.5; text-align: end; white-space: nowrap;">CÓDIGO&nbsp;&nbsp;&nbsp;:</div>
                                    <div style="flex: 1; text-align: start;">{{formData?.codigo}}</div>
                                </div>
                                <div style="display: flex; gap: 2px;">
                                    <div style="flex: 1.5; text-align: end; white-space: nowrap;">VERSIÓN&nbsp;&nbsp;&nbsp;:</div>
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
                                    <div style="flex: 1.5; text-align: end; white-space: nowrap;">Páginas&nbsp;&nbsp;&nbsp;:</div>
                                    <div style="flex: 1; text-align: start;">{{formData?.paginas}}</div>
                                </div>
                                <div style="display: flex; gap: 2px;">
                                    <div style="flex: 1.5; text-align: end; white-space: nowrap;">Anexo&nbsp;&nbsp;&nbsp;:</div>
                                    <div style="flex: 1; text-align: start;">{{formData?.anexo}}</div>
                                </div>
                            </div>
                        </div>

                        <!-- Contenido principal -->
                        <div style="display: flex; width: 100%; margin-top: 40px; background-color: #BFBFBF; font-weight: bold; padding: 2px 10px; border-radius: 2px;">
                            Datos de Usuario
                        </div>
                        <div style="display: flex; width: 100%;">
                            <div style="display: flex; flex: 1;">
                                <div style="background-color: #F2F2F2; font-weight: bold; width: 80px; padding: 2px 10px;">Nombre</div>
                                <div style="width: 100%; padding: 2px 5px; word-break: break-word; overflow-wrap: break-word;">{{item.NtpFullName}}</div>
                            </div>
                            <div style="display: flex; flex: 1;">
                                <div style="background-color: #F2F2F2; font-weight: bold; width: 80px; padding: 2px 10px;">DNI</div>
                                <div style="width: 100%; padding: 2px 5px; word-break: break-word; overflow-wrap: break-word;">{{item.PrsDocumentNumber}}</div>
                            </div>
                        </div>
                        <div style="display: flex; width: 100%;">
                            <div style="display: flex; flex: 1;">
                                <div style="background-color: #F2F2F2; font-weight: bold; width: 80px; padding: 2px 10px;">Cargo</div>
                                <div style="width: 100%; padding: 2px 5px; word-break: break-word; overflow-wrap: break-word;">{{item.PstName}}</div>
                            </div>
                            <div style="display: flex; flex: 1;">
                                <div style="background-color: #F2F2F2; font-weight: bold; width: 80px; padding: 2px 10px;">Área</div>
                                <div style="width: 100%; padding: 2px 5px; word-break: break-word; overflow-wrap: break-word;">{{item.AreName}}</div>
                            </div>
                        </div>
                        <template v-for="(itemDetail) in item.ItemsDetail">
                            <div style="display: flex; width: 100%; background-color: #BFBFBF; font-weight: bold; padding: 2px 10px; border-radius: 2px;">
                                Datos del Equipo
                            </div>
                            <div style="display: grid; grid-template-columns: 120px 143.3px 80px 143.3px 80px 143.3px; width: 100%; line-height: 14px;">
                                <div style="padding: 2px 10px; font-weight: bold; background-color: #F2F2F2; grid-row: span 2 / span 2;">Tipo de Equipo</div>
                                <div style="padding: 2px 5px; word-break: break-word; overflow-wrap: break-word; grid-row: span 2 / span 2;">{{ itemDetail.CgeTypeEquipmentName }}</div>
                                <div style="padding: 2px 10px; font-weight: bold; background-color: #F2F2F2;">Marca</div>
                                <div style="padding: 2px 5px; word-break: break-word; overflow-wrap: break-word;">{{ itemDetail.CgeBrandName}}</div>
                                <div style="padding: 2px 10px; font-weight: bold; background-color: #F2F2F2; grid-column-start: 3; grid-row-start: 2;">Número de Serie</div>
                                <div style="padding: 2px 5px; word-break: break-word; overflow-wrap: break-word; grid-column-start: 4; grid-row-start: 2;">{{itemDetail.CgeSerie}}</div>
                                <div style="padding: 2px 10px; font-weight: bold; background-color: #F2F2F2; grid-row: span 2 / span 2; grid-column-start: 5; grid-row-start: 1;">Modelo</div>
                                <div style="padding: 2px 5px; word-break: break-word; overflow-wrap: break-word; grid-row: span 2 / span 2; grid-column-start: 6; grid-row-start: 1;">{{ itemDetail.CgeModelName }}</div>
                            </div>
                            <div style="display: flex; width: 100%; background-color: #BFBFBF; font-weight: bold; padding: 2px 10px; border-radius: 2px;">
                                Accesorios
                            </div>
                            <template v-for="(itemAccessory) in itemDetail.ItemsAccessory">
                                <div v-if="validatedItems(itemAccessory)" style="display: grid; grid-template-columns: repeat(7, 101.43px); width: 100%; line-height: 14px;">
                                    <div style="background-color: #D9D9D9; font-weight: bold; padding: 2px 10px;">{{ itemAccessory.EayAccessoryName }}</div>
                                    <div style="padding: 2px 10px; word-break: break-word; overflow-wrap: break-word; background-color: #F2F2F2; font-weight: bold;">Marca</div>
                                    <div style="padding: 2px 5px; word-break: break-word; overflow-wrap: break-word;">{{ itemAccessory.EayBrandName }}</div>
                                    <div style="padding: 2px 10px; word-break: break-word; overflow-wrap: break-word; background-color: #F2F2F2; font-weight: bold;">Modelo</div>
                                    <div style="padding: 2px 5px; word-break: break-word; overflow-wrap: break-word;">{{ itemAccessory.EayModelName }}</div>
                                    <div style="padding: 2px 10px; word-break: break-word; overflow-wrap: break-word; background-color: #F2F2F2; font-weight: bold;">Serie</div>
                                    <div style="padding: 2px 5px; word-break: break-word; overflow-wrap: break-word;">{{ itemAccessory.EaySerie }}</div>
                                </div>
                                <div v-else style="display: grid; grid-template-columns: 101.43px 1fr; width: 100%; line-height: 14px;">
                                    <div style="background-color: #D9D9D9; font-weight: bold; padding: 2px 10px;">{{ itemAccessory.EayAccessoryName }}</div>
                                    <div style="padding: 2px 5px; word-break: break-word; overflow-wrap: break-word;">{{ itemAccessory.EayObservation }}</div>
                                </div>
                            </template>
                        </template>

                        <div style="display: flex; width: 100%; background-color: #BFBFBF; font-weight: bold; padding: 2px 10px; border-radius: 2px; margin-top: 40px;">
                            Observaciones
                        </div>
                        <div style="background-color: #F2F2F2; width: 100%; min-height: 150px; cursor: pointer; position: relative;" ref="observationContainer">
                            <textarea 
                                v-if="isEditing" 
                                v-model="EanTextObservationDevolution" 
                                style="padding: 2px 10px; border: none; min-height: 150px; width: 100%; outline: none; line-height: 14px;"
                                @click.stop
                            ></textarea>
                            <div 
                                v-else 
                                v-html="formattedEanTextObservationDevolution" 
                                style="padding: 2px 10px; min-height: 150px; line-height: 14px; font-size: 11px;"
                                @click="activateEditing"
                            ></div>
                        </div>
                        
                        <div style="display: flex; margin-top: 40px;">
                            <div style="flex: 1; margin-top: 80px; display: flex; justify-content: center;">
                                <p style="font-size: 12px; display: flex; flex-direction: column; justify-content: center; align-items: center; position: relative; margin: 0;">
                                    <div style="display: flex; flex-direction: column; justify-content: center; align-items: center; position: relative; max-width: max-content;">
                                        <div style="width: 100%; height: 80px; display: flex; justify-content: center; align-items: center; position: absolute; top: -80px;">
                                            <div style="width: 100%; display: flex;">
                                                <div style="display: flex; flex-direction: column; justify-content: center; align-items: center; width: 100%; cursor: pointer;" @click="funDialogSignatureUser()">
                                                    <span v-if="!EanSignatureUserDevolution && !EanSignatureUserDevolutionDB" style="height:80px; width: 100%;"></span>
                                                    <img :src="EanSignatureUserDevolution" v-if="EanSignatureUserDevolution" 
                                                    alt="Firma Usuario" 
                                                    style="max-width: 100%; height: 80px; object-fit: contain; padding: 5px;"/>
                                                    <img :src="EanSignatureUserDevolutionDB" v-if="!EanSignatureUserDevolution && EanSignatureUserDevolutionDB" 
                                                    alt="Firma Usuario" 
                                                    style="max-width: 100%; height: 80px; object-fit: contain; padding: 5px;"/>
                                                </div>
                                                <div style="width: 60px; height: 80px; border: 1px solid #000; text-align: center; display: flex; justify-content: center; align-items: center;">
                                                    <s-finger-print v-if="EanFingerPrintUserDevolutionDB && !EanFingerPrintUserDevolution" contentIMG :srcImg="EanFingerPrintUserDevolutionDB" notBtn :stylesDiv="{ width: '60px', height: '80px', 'cursor': 'pointer' }" @fingerprintSaved="handleFingerprintUser"></s-finger-print>
                                                    <s-finger-print v-if="!EanFingerPrintUserDevolutionDB && !EanFingerPrintUserDevolution" contentIMG notBtn :stylesDiv="{ width: '60px', height: '80px', 'cursor': 'pointer' }" @fingerprintSaved="handleFingerprintUser"></s-finger-print>
                                                    <s-finger-print v-if="EanFingerPrintUserDevolution" contentIMG :srcImg="EanFingerPrintUserDevolution" notBtn :stylesDiv="{ width: '60px', height: '80px', 'cursor': 'pointer' }" @fingerprintSaved="handleFingerprintUser"></s-finger-print>
                                                </div>
                                            </div>
                                        </div>
                                        <span style="border-top: 1px solid #000;">&nbsp;&nbsp;&nbsp;&nbsp; <span style="font-weight: bold;">Nombre : </span>{{ item.NtpFullName }}&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                        <span><span style="font-weight: bold;">DNI : </span>{{ item.PrsDocumentNumber }}</span>
                                        <span><span style="font-weight: bold;">Fecha : </span>{{ this.$fun.formatDateView(item.SecCreate) }}</span>
                                    </div>
                                </p>
                            </div>
                            <div style="flex: 1; margin-top: 80px; display: flex; justify-content: center;">
                                <p style="font-size: 12px; display: flex; flex-direction: column; justify-content: center; align-items: center; position: relative; margin: 0;">
                                    <div style="display: flex; flex-direction: column; justify-content: center; align-items: center; position: relative; max-width: max-content;">
                                        <div style="width: 100%; height: 80px; display: flex; justify-content: center; align-items: center; position: absolute; top: -80px;">
                                            <div style="width: 100%; display: flex;">
                                                <div style="display: flex; flex-direction: column; justify-content: center; align-items: center; width: 100%; cursor: pointer;" @click="funDialogSignatureResponsible">
                                                    <span style="height:80px; width: 100%;" v-if="!EanSignatureResponsibleDevolution && !EanSignatureResponsibleDevolutionDB"></span>
                                                    <img :src="EanSignatureResponsibleDevolution" v-if="EanSignatureResponsibleDevolution" 
                                                    alt="Firma Responsable" 
                                                    style="max-width: 80%; height: 80px; object-fit: contain; padding: 5px;" />
                                                    <img :src="EanSignatureResponsibleDevolutionDB" v-if="EanSignatureResponsibleDevolutionDB && !EanSignatureResponsibleDevolution" 
                                                    alt="Firma Responsable" 
                                                    style="max-width: 80%; height: 80px; object-fit: contain; padding: 5px;" />
                                                </div>
                                                <div style="width: 60px; height: 80px; border: 1px solid #000; text-align: center; display: flex; justify-content: center; align-items: center;">
                                                    <div style="width: 60px; height: 80px; border: 1px solid #000; text-align: center; display: flex; justify-content: center; align-items: center;">
                                                    <s-finger-print v-if="EanFingerPrintResponsibleDevolutionDB && !EanFingerPrintResponsibleDevolution" contentIMG :srcImg="EanFingerPrintResponsibleDevolutionDB" notBtn :stylesDiv="{ width: '60px', height: '80px', 'cursor': 'pointer' }" @fingerprintSaved="handleFingerprintResponsible"></s-finger-print>
                                                    <s-finger-print v-if="!EanFingerPrintResponsibleDevolutionDB && !EanFingerPrintResponsibleDevolution" contentIMG notBtn :stylesDiv="{ width: '60px', height: '80px', 'cursor': 'pointer' }" @fingerprintSaved="handleFingerprintResponsible"></s-finger-print>
                                                    <s-finger-print v-if="EanFingerPrintResponsibleDevolution" contentIMG :srcImg="EanFingerPrintResponsibleDevolution" notBtn :stylesDiv="{ width: '60px', height: '80px', 'cursor': 'pointer' }" @fingerprintSaved="handleFingerprintResponsible"></s-finger-print>
                                                </div>
                                                </div>
                                            </div>
                                        </div>
                                        <span style="border-top: 1px solid #000; min-width: 240px;">&nbsp;&nbsp;&nbsp;&nbsp;<span style="font-weight: bold;">Nombre : </span>{{ item.UsrCreateName? item.UsrCreateName : this.$fun.getUserInfo().NtpFullName }} &nbsp;&nbsp;&nbsp;&nbsp;</span>
                                        <span><span style="font-weight: bold;">DNI : </span>{{ item.UsrCreatePrsDocumentNumber ? item.UsrCreatePrsDocumentNumber : this.$fun.getUserInfo().PrsDocumentNumber }}</span>
                                        <span><span style="font-weight: bold;">Fecha : </span>{{ this.$fun.formatDateView(item.SecCreate) }}</span>
                                    </div>
                                </p>
                            </div>
                        </div>
                    </div>
                </section>
                </vue-html2pdf>
        </v-card>
        <v-dialog v-model="dialogSignatureUser" v-if="dialogSignatureUser" max-width="800px" persistent>
            <v-card>
                <s-toolbar label="Firma del Usuario" dark color="#8e8f91" close @close="dialogSignatureUser = false"></s-toolbar>
                <v-container>
                    <v-row>
                        <v-col>
                            <s-signature-pad ref="signaturePadUser" style="height: 400px;" @save-signature="handleSignatureUser" />
                        </v-col>
                    </v-row>
                </v-container>
            </v-card>
        </v-dialog>
        <v-dialog v-model="dialogSignatureResponsible" v-if="dialogSignatureResponsible" max-width="800px" persistent>
            <v-card>
                <s-toolbar label="Firma del Responsable" dark color="#8e8f91" close @close="dialogSignatureResponsible = false"></s-toolbar>
                <v-container>
                    <v-row>
                        <v-col>
                            <s-signature-pad ref="signaturePadResponsible" style="height: 400px;" @save-signature="handleSignatureResponsible" />
                        </v-col>
                    </v-row>
                </v-container>
            </v-card>
        </v-dialog>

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
    import _sHelper from "@/services/HelperService";
    import EquimentAssignamentNew from "../../../services/InformationTechnology/EquimentAssignamentNew";
    import GenUploadFiles from "../../../services/General/GenUploadFiles";
    import sFingerPrint from "@/components/Utils/RecursosHm/sFingerPrint";
    import _sGenParam from "@/services/General/ParameterService";

    export default{ 
       
        props:{
            item: {
				type: Object,
				default: null,
			},
        },
        components:{
            VueHtml2pdf,
            sFingerPrint
        },
        data(){
            return{
                EanSignatureUserDevolution: null,
                EanFingerPrintUserDevolution: null,
                EanSignatureResponsibleDevolution: null,
                EanFingerPrintResponsibleDevolution: null,

                EanSignatureUserDevolutionDB: null,
                EanFingerPrintUserDevolutionDB: null,
                EanSignatureResponsibleDevolutionDB: null,
                EanFingerPrintResponsibleDevolutionDB: null,

                isEditing: false,
                EanTextObservationDevolution: "",
                dialogSignatureUser: false,
                dialogSignatureResponsible: false,
                htmlToPdfOptions: {
                    filename: `Devolución_${this.item.EanID}_a_${this.item.PrsDocumentNumber}.pdf`,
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
                rootFolderId: null,
                client_id: null,
                download: 1,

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
        methods:{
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
            getData(){
                _sGenParam
                .listoptions({ Search: "PdfDevolution" }, this.$fun.getUserID())
                .then((resp) => {
                    if (resp.status == 200) {
                        if(!resp.data.length) return;
                        this.dataAttributes = resp.data[0];
                        this.formData = {...JSON.parse(this.dataAttributes.PrmValue)} || {};
                        console.log(resp.data[0]);
                    }
                });
            },
            handleClickOutside(event) {
                if (this.$refs.observationContainer && !this.$refs.observationContainer.contains(event.target)) {
                    this.isEditing = false;
                    document.removeEventListener("click", this.handleClickOutside);
                }
            },            
            activateEditing(event) {
                event.stopPropagation();
                this.isEditing = true;

                setTimeout(() => {
                    document.addEventListener("click", this.handleClickOutside);
                });
            },
            loginWithGoogle(callback) {
                const client = google.accounts.oauth2.initTokenClient({
                    client_id: this.client_id,
                    scope: 'https://www.googleapis.com/auth/drive.file',
                    callback: (response) => {
                        if (response && response.access_token) {
                            this.googleAccessToken = response.access_token;
                            if (typeof callback === 'function') callback();
                        } else {
                            console.error('Fallo en login GIS', response);
                        }
                    },
                });

                client.requestAccessToken();
            },
            async uploadPdfToDrive(blob, fileName) {
                const rootFolderId = this.rootFolderId; // Carpeta principal
                const areaFolderId = await this.getOrCreateFolder(this.item.AreName, rootFolderId);

                const fileId = await this.findFileIdByName(fileName, areaFolderId);

                const metadata = fileId
                    ? { name: fileName, mimeType: 'application/pdf' }
                    : { name: fileName, mimeType: 'application/pdf', parents: [areaFolderId] };

                const form = new FormData();
                form.append('metadata', new Blob([JSON.stringify(metadata)], { type: 'application/json' }));
                form.append('file', blob);

                const url = fileId
                    ? `https://www.googleapis.com/upload/drive/v3/files/${fileId}?uploadType=multipart`
                    : `https://www.googleapis.com/upload/drive/v3/files?uploadType=multipart`;

                const method = fileId ? 'PATCH' : 'POST';

                try {
                    const res = await fetch(url, {
                        method,
                        headers: new Headers({ Authorization: `Bearer ${this.googleAccessToken}` }),
                        body: form
                    });

                    const json = await res.json();
                    console.log(fileId ? 'Archivo reemplazado' : 'Archivo subido nuevo', json);
                    this.$fun.alert(`¡PDF ${fileId ? 'reemplazado' : 'subido'} correctamente!`, "success");
                } catch (err) {
                    console.error('Error subiendo/reemplazando PDF:', err);
                    this.$fun.alert("Error subiendo el PDF a Drive", "error");
                }
            },
            async findFileIdByName(fileName, parentId) {
                const query = `name='${fileName}' and '${parentId}' in parents and trashed = false`;
                const res = await fetch(`https://www.googleapis.com/drive/v3/files?q=${encodeURIComponent(query)}&fields=files(id,name)`, {
                    headers: {
                        Authorization: `Bearer ${this.googleAccessToken}`,
                    },
                });

                const data = await res.json();
                return data.files?.[0]?.id || null;
            },
            async getOrCreateFolder(folderName, rootFolderId) {
                const sanitizedFolderName = folderName.replace(/[\\/#%&{}<>*? $!'":@+`|=]/g, '_').trim();

                // 1. Buscar carpeta existente
                const query = `name='${sanitizedFolderName}' and mimeType='application/vnd.google-apps.folder' and '${rootFolderId}' in parents and trashed=false`;
                const res = await fetch(`https://www.googleapis.com/drive/v3/files?q=${encodeURIComponent(query)}&fields=files(id,name)`, {
                    headers: {
                        Authorization: `Bearer ${this.googleAccessToken}`
                    }
                });

                const data = await res.json();
                if (data.files && data.files.length > 0) {
                    return data.files[0].id; // carpeta ya existe
                }

                // 2. Crear nueva carpeta
                const metadata = {
                    name: sanitizedFolderName,
                    mimeType: 'application/vnd.google-apps.folder',
                    parents: [rootFolderId]
                };

                const createRes = await fetch('https://www.googleapis.com/drive/v3/files', {
                    method: 'POST',
                    headers: {
                        Authorization: `Bearer ${this.googleAccessToken}`,
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify(metadata)
                });

                const folder = await createRes.json();
                return folder.id;
            },
            funDialogSignatureUser(){
                this.dialogSignatureUser = true;
            },
            funDialogSignatureResponsible(){
                this.dialogSignatureResponsible = true;
            },
            handleSignatureUser(image) {
                this.EanSignatureUserDevolution = image;
                this.dialogSignatureUser = false;
            },
            handleSignatureResponsible(image) {
                this.EanSignatureResponsibleDevolution = image;
                this.dialogSignatureResponsible = false;
            },
            handleFingerprintUser(image) {
                this.EanFingerPrintUserDevolution = image;
            },
            handleFingerprintResponsible(image) {
                this.EanFingerPrintResponsibleDevolution = image;
            },
            validatedItems(item) {
                if(!item.EayBrand && !item.EayModel && !item.EaySerie){
                    return false;
                }else{
                    return true;
                }
            },
            downloadPdf(download){
                this.download = download;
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

			// beforeDownload ({ html2pdf, options, pdfContent }) {
            //     //console.log(`On Before PDF Generation`)
            //         html2pdf().set(options).from(pdfContent).toPdf().get('pdf').then((pdf) => {
            //             // const totalPages = pdf.internal.getNumberOfPages()
            //             // for (let i = 1; i <= totalPages; i++) {
            //             // 	pdf.setPage(i)
            //             // 	pdf.setFontSize(10)
            //             // 	pdf.setTextColor(150)
            //             // 	pdf.text('Page ' + i + ' of ' + totalPages, (pdf.internal.pageSize.getWidth() * 0.88), (pdf.internal.pageSize.getHeight() - 0.3))
            //             // } 
            //         }).save()
            // },
            beforeDownload({ html2pdf, options, pdfContent }) {

                if(!this.download){
                    html2pdf()
                        .set(options)
                        .from(pdfContent)
                        .toPdf()
                        .get('pdf')
                        .then((pdf) => {
                            const pdfBlob = pdf.output('blob'); // Obtenemos el blob del PDF generado
                            const fileName = options.filename || `Devolución_${this.item.EanID}_a_${this.item.PrsDocumentNumber}.pdf`;
    
                            if (this.googleAccessToken) {
                                this.uploadPdfToDrive(pdfBlob, fileName);
                            } else {
                                this.loginWithGoogle(() => {
                                    this.uploadPdfToDrive(pdfBlob, fileName);
                                });
                            }
                        });
    
                    // Evitar que vue-html2pdf descargue automáticamente
                    return false;
                }else{
                    html2pdf().set(options).from(pdfContent).toPdf().get('pdf').then((pdf) => {
                    }).save()
                }
            },
            saveSignaturesAndFingerPrints(){
                this.item.UsrCreateID = this.$fun.getUserID();
                this.item.EanTextObservationDevolution = this.EanTextObservationDevolution;
				this.$fun.alert("¿Seguro de guardar?", "question")
					.then(async r => {
						if(r.value){

							if (this.EanSignatureUserDevolution) {
								try {
									const respImg = await GenUploadFiles.upload(this.EanSignatureUserDevolution, `EanSignatureUserDevolution_${this.item.EanID}`, 'routeTIInfraestructura', true);
									this.item.EanSignatureUserDevolution = respImg.data.fileName;
								} catch (error) {
									this.$fun.alert("Error al subir la foto", "warning");
                                    console.error("Error al subir la foto", error);
								}
							}

                            if (this.EanSignatureResponsibleDevolution) {
								try {
									const respImg = await GenUploadFiles.upload(this.EanSignatureResponsibleDevolution, `EanSignatureResponsibleDevolution_${this.item.EanID}`, 'routeTIInfraestructura', true);
									this.item.EanSignatureResponsibleDevolution = respImg.data.fileName;
								} catch (error) {
                                    this.$fun.alert("Error al subir la foto", "warning");
                                    console.error("Error al subir la foto", error);
								}
							}

                            if (this.EanFingerPrintUserDevolution) {
								try {
									const respImg = await GenUploadFiles.upload(this.EanFingerPrintUserDevolution, `EanFingerPrintUserDevolution_${this.item.EanID}`, 'routeTIInfraestructura', true);
									this.item.EanFingerPrintUserDevolution = respImg.data.fileName;
								} catch (error) {
                                    this.$fun.alert("Error al subir la foto", "warning");
                                    console.error("Error al subir la foto", error);
								}
							}

                            if (this.EanFingerPrintResponsibleDevolution) {
								try {
									const respImg = await GenUploadFiles.upload(this.EanFingerPrintResponsibleDevolution, `EanFingerPrintResponsibleDevolution_${this.item.EanID}`, 'routeTIInfraestructura', true);
									this.item.EanFingerPrintResponsibleDevolution = respImg.data.fileName;
								} catch (error) {
                                    this.$fun.alert("Error al subir la foto", "warning");
                                    console.error("Error al subir la foto", error);
								}
							}

							await EquimentAssignamentNew.save(this.item, this.$fun.getUserID());
							this.$fun.alert("Se ha guardado correctamente", "success");
						}
					});
            }
        },
        watch: {
            dialogSignatureUser(newValue) {
                if (newValue) {
                    this.$nextTick(() => {
                        this.$refs.signaturePadUser?.resizeCanvas();
                    });
                }
            },
            dialogSignatureResponsible(newValue) {
                if (newValue) {
                    this.$nextTick(() => {
                        this.$refs.signaturePadResponsible?.resizeCanvas();
                    });
                }
            }
        },
        computed: {
            formattedEanTextObservationDevolution() {
                if (!this.EanTextObservationDevolution) return "";
                return this.EanTextObservationDevolution.replace(/\n/g, "<br>");
            }
        },
        beforeDestroy() {
            document.removeEventListener("click", this.handleClickOutside);
        },
        mounted() {
            document.addEventListener("click", this.handleClickOutside);

            GenUploadFiles.getFile("routeTIInfraestructura", this.item.EanSignatureUserDevolution, true)
            .then(base64 => {
                this.EanSignatureUserDevolutionDB = base64;
            })
            .catch(error => console.error("Error al obtener imagen:", error));

            GenUploadFiles.getFile("routeTIInfraestructura", this.item.EanSignatureResponsibleDevolution, true)
            .then(base64 => {
                this.EanSignatureResponsibleDevolutionDB = base64;
            })
            .catch(error => console.error("Error al obtener imagen:", error));

            GenUploadFiles.getFile("routeTIInfraestructura", this.item.EanFingerPrintUserDevolution, true)
            .then(base64 => {
                this.EanFingerPrintUserDevolutionDB = base64;
            })
            .catch(error => console.error("Error al obtener imagen:", error));

            GenUploadFiles.getFile("routeTIInfraestructura", this.item.EanFingerPrintResponsibleDevolution, true)
            .then(base64 => {
                this.EanFingerPrintResponsibleDevolutionDB = base64;
            })

            _sGenParam
            .search({ PrmName: "rootFolderId" }, this.$fun.getUserID())
            .then((resp) => {
                if (resp.status == 200) {
                    this.rootFolderId = resp.data.PrmValue;
                    console.log(this.rootFolderId);
                }
            });

            _sGenParam
            .search({ PrmName: "client_id" }, this.$fun.getUserID())
            .then((resp) => {
                if (resp.status == 200) {
                    this.client_id = resp.data.PrmValue;
                    console.log(this.client_id);
                }
            });

            this.getData();

            this.EanTextObservationDevolution = this.item.EanTextObservationDevolution;
        }
    }
</script>