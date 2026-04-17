<template>
    <v-container>
		<div>
			<s-crud
				:config="config"
				edit
				remove
				search-input
				title="Armado de Parihuelas"
        ref="PackingArmedPalletCrud"
				@save="save($event)"
				height="auto"
        :single-row="false"
        :rowDefault="false"
        :filter="filter"
        @rowSelected="selectedRows = $event"
			>
            <template v-slot:filter>
                <v-container>
                    <v-row>
                        <v-col cols="12" sm="6" md="3" lg="2">
                            <s-text label="Numero de Embarque" v-model="filter.PalShipmentNumber"></s-text>
                        </v-col>
                    </v-row>
                </v-container>
            </template>

            <template v-slot:options>
                <v-tooltip bottom>
                    <template v-slot:activator="{ on }">
                        <v-btn v-on="on" text small @click="MassiveModal = true">
                            <v-icon left>mdi-file-excel</v-icon>
                        </v-btn>
                    </template>
                    <span>Importar Masivo</span>
                </v-tooltip>
                <v-tooltip bottom>
                    <template v-slot:activator="{ on }">
                        <v-btn v-on="on" text small @click="generatePackingList()" :disabled="selectedRows.length === 0">
                            <v-icon left>mdi-file-pdf-box</v-icon>
                        </v-btn>
                    </template>
                    <span>Generar Packing List</span>
                </v-tooltip>
            </template>

            </s-crud>
            <!-- Hidden dictionary selectors -->
            <div style="display:none">
                <s-select-definition :def="1173" @getDataInitial="maestros.cultivos = $event" />
                <s-select-definition :def="1665" @getDataInitial="maestros.cuts = $event" />
                <s-select-definition :def="1435" @getDataInitial="maestros.packing = $event" />
            </div>
            
            <v-dialog v-model="MassiveModal" max-width="1200px" transition="dialog-bottom-transition" persistent scrollable>
                <v-card class="rounded-xl elevation-10">
                    <v-toolbar color="primary" dark flat height="70">
                        <v-icon large class="mr-3">mdi-microsoft-excel</v-icon>
                        <v-toolbar-title class="text-h5 font-weight-bold">Importación Masiva de Pallets</v-toolbar-title>
                        <v-spacer></v-spacer>
                        <v-btn icon @click="MassiveModal = false">
                            <v-icon>mdi-close</v-icon>
                        </v-btn>
                    </v-toolbar>
                    
                    <v-card-text class="pa-6 grey lighten-4">
                    <v-card class="rounded-lg elevation-2 mb-4" color="white">
                            <v-card-text class="pb-2">
                                <v-tabs v-model="importMode" background-color="transparent" color="primary" grow height="44">
                                    <v-tab value="excel">
                                        <v-icon left small>mdi-file-excel</v-icon>
                                        Archivo Excel
                                    </v-tab>
                                    <v-tab value="googlesheet">
                                        <v-icon left small>mdi-google-spreadsheet</v-icon>
                                        Google Sheets
                                    </v-tab>
                                </v-tabs>
                            </v-card-text>
                        </v-card>

                        <!-- Configurador Header -->
                        <v-card class="rounded-lg elevation-2 mb-6" color="white">
                            <v-card-text>
                                <v-row align="center">
                                    <v-col cols="12" md="5" class="d-flex align-center">
                                        <v-icon color="primary" class="mr-3" large>mdi-account-tie</v-icon>
                                        <div class="flex-grow-1">
                                            <s-select-client 
                                                clearable 
                                                label="Seleccionar Cliente (Requerido para plantilla)" 
                                                v-model="ClientSelected" 
                                                ref="txtCumID" full returnObject outlined hide-details class="rounded-lg"
                                            />
                                        </div>
                                    </v-col>
                                    
                                    <v-divider vertical class="mx-4 hidden-sm-and-down"></v-divider>
                                    
                                    <!-- MODO: Archivo Excel -->
                                    <v-col v-if="importMode === 0" cols="12" md="6" class="d-flex justify-center justify-md-space-around align-center">
                                        <v-btn 
                                            v-if="!importPreviewData || Object.keys(importPreviewData).length === 0"
                                            x-large 
                                            depressed 
                                            color="blue darken-1" 
                                            class="white--text rounded-lg px-6 font-weight-bold" 
                                            @click="downloadTemplate()" 
                                            :disabled="!ClientSelected"
                                        >
                                            <v-icon left size="24">mdi-cloud-download</v-icon> Obtener Plantilla
                                        </v-btn>
                                        
                                        <v-btn 
                                            v-if="!importPreviewData || Object.keys(importPreviewData).length === 0"
                                            x-large 
                                            depressed 
                                            color="success" 
                                            class="white--text rounded-lg px-6 font-weight-bold" 
                                            @click="$refs.fileInput.click()"
                                        >
                                            <v-icon left size="24">mdi-cloud-upload</v-icon> Cargar Excel
                                        </v-btn>
                                        <input type="file" ref="fileInput" style="display: none" accept=".xlsx, .xls" @change="onFileChange">
                                    </v-col>

                                    <!-- MODO: Google Sheets -->
                                    <v-col v-if="importMode === 1" cols="12" md="6" class="d-flex justify-center align-center">
                                        <v-btn 
                                            v-if="!importPreviewData || Object.keys(importPreviewData).length === 0"
                                            x-large 
                                            depressed 
                                            color="green darken-1" 
                                            class="white--text rounded-lg px-6 font-weight-bold" 
                                            @click="loadFromGoogleSheets()"
                                            :loading="loadingSheet"
                                        >
                                            <v-icon left size="24">mdi-google-spreadsheet</v-icon>
                                            Cargar desde Google Sheets
                                        </v-btn>
                                    </v-col>
                                </v-row>
                            </v-card-text>
                        </v-card>
                        
                        <!-- Area de Resumen de Importacion -->
                        <div v-if="importPreviewData && Object.keys(importPreviewData).length > 0">
                            
                            <h3 class="text-h6 font-weight-black mb-3 grey--text text--darken-3 d-flex align-center">
                                <v-icon color="success" class="mr-2" large>mdi-check-decagram</v-icon> 
                                Archivo Procesado con Éxito
                            </h3>

                            <v-card class="rounded-lg elevation-2 mb-6" color="white">
                                <v-card-title class="subtitle-2 text-uppercase grey--text font-weight-bold pb-2">Datos Detectados</v-card-title>
                                <v-divider></v-divider>
                                <v-card-text class="pt-4 pb-4">
                                    <v-row class="px-2" align="center">
                                        <v-col cols="12" sm="auto" class="py-1">
                                            <span class="grey--text text--darken-1 mr-2 font-weight-medium">Pallets:</span>
                                            <v-chip color="info" text-color="white" class="font-weight-bold">{{ Object.keys(importPreviewData).length }}</v-chip>
                                        </v-col>
                                        <v-col cols="12" sm="auto" class="py-1">
                                            <span class="grey--text text--darken-1 mr-2 font-weight-medium">Cliente:</span>
                                            <v-chip color="primary" outlined class="font-weight-bold"><v-icon left small>mdi-account</v-icon>{{ importPreviewHeader.clientName || 'N/A' }}</v-chip>
                                        </v-col>
                                        <v-col cols="12" sm="auto" class="py-1">
                                            <span class="grey--text text--darken-1 mr-2 font-weight-medium">Var:</span>
                                            <v-chip color="teal" outlined class="font-weight-bold"><v-icon left small>mdi-leaf</v-icon>{{ importPreviewHeader.varietyName || 'N/A' }}</v-chip>
                                        </v-col>
                                        <v-col cols="12" sm="auto" class="py-1">
                                            <span class="grey--text text--darken-1 mr-2 font-weight-medium">Corte:</span>
                                            <v-chip color="deep-purple" outlined class="font-weight-bold"><v-icon left small>mdi-content-cut</v-icon>{{ importPreviewHeader.cutName || 'N/A' }}</v-chip>
                                        </v-col>
                                        <v-col cols="12" sm="auto" class="py-1">
                                            <span class="grey--text text--darken-1 mr-2 font-weight-medium">Presentación:</span>
                                            <v-chip color="orange" outlined class="font-weight-bold"><v-icon left small>mdi-package-variant</v-icon>{{ importPreviewHeader.packingName || 'N/A' }}</v-chip>
                                        </v-col>
                                        <v-col cols="12" sm="auto" class="py-1" v-if="importPreviewHeader.reasonChange">
                                            <span class="grey--text text--darken-1 mr-2 font-weight-medium">Motivo:</span>
                                            <v-chip color="error" class="font-weight-bold"><v-icon left small>mdi-alert</v-icon>{{ importPreviewHeader.reasonChange }}</v-chip>
                                        </v-col>
                                    </v-row>
                                </v-card-text>
                            </v-card>
                            
                            <!-- Minimalist Table -->
                            <v-card class="rounded-lg elevation-2 overflow-hidden">
                                <v-toolbar flat color="grey lighten-4" height="48">
                                    <v-toolbar-title class="subtitle-2 font-weight-bold grey--text text--darken-2">Vista Previa de Ítems a Importar</v-toolbar-title>
                                    <v-spacer></v-spacer>
                                    <v-btn small text color="error" @click="importPreviewData = null" class="font-weight-bold rounded-lg">
                                        <v-icon left>mdi-delete-sweep</v-icon> Descartar Archivo
                                    </v-btn>
                                </v-toolbar>
                                <v-divider></v-divider>
                                <div style="max-height: 480px; overflow-y: auto;">
                                    <v-simple-table dense fixed-header class="minimalist-table">
                                        <template v-slot:default>
                                            <thead class="grey lighten-5">
                                                <tr>
                                                    <th class="text-left font-weight-black grey--text text--darken-3 py-3" style="font-size: 13px;">Pallet</th>
                                                    <th class="text-left font-weight-black grey--text text--darken-3" style="font-size: 13px;">Traza</th>
                                                    <th class="text-left font-weight-black grey--text text--darken-3" style="font-size: 13px;">Cajas</th>
                                                    <th class="text-left font-weight-black grey--text text--darken-3" style="font-size: 13px;">Peso(kg)</th>
                                                    <th class="text-left font-weight-black grey--text text--darken-3" style="font-size: 13px;">Detalles</th>
                                                    <th class="text-left font-weight-black grey--text text--darken-3" style="font-size: 13px;">N° Envío</th>
                                                    <th class="text-left font-weight-black grey--text text--darken-3" style="font-size: 13px;">Obs.</th>
                                                    <th class="text-left font-weight-black grey--text text--darken-3" style="font-size: 13px;">Aux</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <template v-for="(pallet, num) in importPreviewData">
                                                    <tr v-for="(item, idx) in pallet.items" :key="num + '-' + idx" :class="idx % 2 === 0 ? 'bg-white' : 'grey lighten-5'">
                                                        <td v-if="idx === 0" :rowspan="pallet.items.length" class="text-center font-weight-black blue-grey--text text--darken-2" style="vertical-align: middle; border-right: 1px solid #e0e0e0; background-color: #f8fafc;">
                                                            <div class="d-flex flex-column align-center justify-center">
                                                                <v-avatar color="primary lighten-4" size="36" class="mb-1">
                                                                    <v-icon color="primary darken-2">mdi-pallet</v-icon>
                                                                </v-avatar>
                                                                <span>#{{ num }}</span>
                                                            </div>
                                                        </td>
                                                        <td class="text-body-2 font-weight-medium">{{ item.DerTraceabilityCode }}</td>
                                                        <td class="text-body-2 font-weight-bold success--text text--darken-1">{{ item.DerBoxQuantity }}</td>
                                                        <td class="text-body-2 font-weight-bold info--texttext--darken-1">{{ item.DerWeightKg }}</td>
                                                        <td class="text-caption text-truncate" style="max-width: 150px" :title="item.DerProductDescription">{{ item.DerProductDescription }}</td>
                                                        <td class="text-caption font-weight-medium">{{ item.DerShipmentPalletNumber }}</td>
                                                        <td class="text-caption grey--text text-truncate" style="max-width: 150px" :title="item.DerObservations">{{ item.DerObservations || '-' }}</td>
                                                        <td class="text-caption grey--text">{{ item.DerAux1 || '-' }}</td>
                                                    </tr>
                                                </template>
                                            </tbody>
                                        </template>
                                    </v-simple-table>
                                </div>
                            </v-card>
                        </div>
                    </v-card-text>
                    <v-divider></v-divider>
                    <v-card-actions class="pa-5 white">
                        <v-spacer></v-spacer>
                        <v-btn large text color="grey darken-1" class="rounded-lg font-weight-bold mr-2" @click="MassiveModal = false">
                            Cancelar
                        </v-btn>
                        <v-btn 
                            large 
                            depressed 
                            color="success" 
                            class="rounded-lg px-8 font-weight-black elevation-2" 
                            @click="confirmImport()" 
                            :loading="importing" 
                            :disabled="importing || !importPreviewData || Object.keys(importPreviewData).length === 0"
                        >
                            <v-icon left>mdi-content-save-all</v-icon> Procesar y Guardar Todos
                        </v-btn>
                    </v-card-actions>
                </v-card>
            </v-dialog>

            <!-- Dialog for PDF generation -->
            <v-dialog v-model="showPdf" max-width="900" scrollable transition="dialog-bottom-transition">
            <FrzPackingListPdf 
                v-if="showPdf" 
                :palletsData="fullSelectedData"
                :headerDataIn="fullHeaderData"
                @close="showPdf = false" 
            />
        </v-dialog>
        
        <AlertSunshine :dialog="loadingDialog" :text="loadingText" />
        </div>
    </v-container>
</template>

<script>
import ExcelJS from 'exceljs';
import _sFrzPackingArmedImportPalletService from "@/services/FrozenProduction/FrzPackingArmedImportPallet";
import _sHarvest from "@/services/Technicalassistance/HarvestSchedule";
import SSelectClient from "@/components/FrozenProduction/Maturation/SSelectClienteMaturation";
import FrzPackingListPdf from "./FrzPackingListPdf.vue";
import AlertSunshine from "@/components/Utils/AlertSunshine.vue";

export default {
  name: "",
  components: {SSelectClient, FrzPackingListPdf, AlertSunshine},
  props: {},
  data: () => ({
    filter: {
      PalShipmentNumber: "",
    },
    config: {
      model: {
        PalID: "ID",
      },
      service: _sFrzPackingArmedImportPalletService,
      headers: [
        { text: "ID", value: "PalID", sortable: false, width: 60 },
        { text: "Cliente", value: "PalCustomer", sortable: false, width: 120 },
        { text: "N° Embarque", value: "PalShipmentNumber", sortable: false, width: 120 },
        { text: "Producto", value: "PalProduct", sortable: false, width: 150 },
        { text: "Corte", value: "PalCutType", sortable: false, width: 100 },
        { text: "Motivo Cambio", value: "PalChangeReason", sortable: false, width: 150 },
      ],
    },
    MassiveModal: false,
    importMode: 0,
    loadingSheet: false,
    importPreviewData: null,
    importPreviewHeader: {},
    importing: false,
    maestros: {
      cultivos: [],
      varieties: [],
      cuts: [],
      packing: [],
      clients: []
    },
    ClientSelected: null,
    selectedRows: [],
    fullSelectedData: [],
    fullHeaderData: [],
    showPdf: false,
    dialogUpload: false,
    loadingDialog: false,
    loadingText: 'Cargando...',
  }),
  methods: {
    load(){
        this.$refs.PackingArmedPalletCrud.refresh();
    },
    save(item){
        item.save();
    },
    /**
     * Carga datos desde Google Sheets llamando al endpoint del backend.
     * El backend autentica con Service Account y devuelve los datos parseados.
     * Se procesa con la misma lógica que el Excel local.
     */
    async loadFromGoogleSheets() {
        try {
            this.loadingSheet = true;
            const resp = await _sFrzPackingArmedImportPalletService.readGoogleSheet(this.$fun.getUserID());
            if (resp && resp.status === 200 && resp.data) {
                this.processDataFromSheet(resp.data);
            } else {
                this.$fun.alert('No se pudo obtener datos del Google Sheet', 'warning');
            }
        } catch (err) {
            console.error('Error al cargar Google Sheet:', err);
            this.$fun.alert('Error al conectar con Google Sheets: ' + (err.response?.data || err.message), 'error');
        } finally {
            this.loadingSheet = false;
        }
    },
    /**
     * Convierte la respuesta del backend (GoogleSheetImportResultCE) al mismo
     * formato que processa processExcel: importPreviewData + importPreviewHeader.
     * Esto permite reutilizar toda la lógica de confirmación/guardado sin cambios.
     */
    processDataFromSheet(sheetData) {
        const pallets = {};

        let clientObj = this.ClientSelected;
        let clientName = clientObj ? clientObj.CumNombre : (sheetData.clientName || '');

        (sheetData.rows || []).forEach(row => {
            const palletNum = row.palletNumber || 0;
            const traceability = row.traceabilityCode || '';

            if (palletNum > 0 && traceability) {
                if (!pallets[palletNum]) {
                    pallets[palletNum] = { items: [] };
                }
                pallets[palletNum].items.push({
                    DerPalletNumber:        palletNum,
                    DerCode:                row.code || '',
                    DerSupplierID:          row.supplierID || '',
                    DerTraceabilityCode:    traceability,
                    DerBoxQuantity:         row.boxQuantity || 0,
                    DerWeightKg:            row.weightKg || 0,
                    DerCustomerLot:         row.customerLot || '',
                    DerExpirationDateStr:   row.expirationDate || '',
                    DerProductionDateStr:   row.productionDate || '',
                    DerCLP:                 row.clp || '',
                    DerProductDescription:  row.productDescription || '',
                    DerAdditionalData:      row.additionalData || '',
                    DerShipmentPalletNumber: row.shipmentPalletNumber || '',
                    DerObservations:        row.observations || '',
                    DerAux1:                row.aux1 || '',
                });
            }
        });

        this.importPreviewData = pallets;
        this.importPreviewHeader = {
            clientObj,
            clientName,
            prepackingDate:  sheetData.prepackingDate  || '',
            shipmentNumber:  sheetData.shipmentNumber  || '',
            version:         parseInt(sheetData.version) || 1,
            ovNumber:        sheetData.ovNumber         || '',
            varietyName:     sheetData.varietyName      || '',
            cutName:         sheetData.cutName          || '',
            packingName:     sheetData.packingName      || '',
            reasonChange:    sheetData.reasonChange     || '',
        };
    },
    async generatePackingList() {
        if (this.selectedRows.length === 0) {
            this.$fun.alert('Seleccione al menos un pallet', 'warning');
            return;
        }

        try {
            this.loadingText = "Cargando detalles del Packing List...";
            this.loadingDialog = true;
            
            var ids = this.selectedRows.map(x => x.PalID).join(',');
            var shipmentNumber = this.selectedRows[0].PalShipmentNumber || '';
            console.log("ids", ids, shipmentNumber);
            const [respList, respHeader] = await Promise.all([
                _sFrzPackingArmedImportPalletService.getList(ids, this.$fun.getUserID()),
                _sFrzPackingArmedImportPalletService.getHeaderList(shipmentNumber, this.$fun.getUserID())
            ]);
            
            this.loadingDialog = false;

            if (respList && respList.status === 200 && respList.data) {
                this.fullSelectedData = respList.data;
                this.fullHeaderData = (respHeader && respHeader.data) ? respHeader.data : [];
                this.showPdf = true;
            } else {
                this.$fun.alert('Error al obtener datos', 'error');
            }
        } catch (error) {
            console.error(error);
            this.loadingDialog = false;
            this.$fun.alert('Ocurrió un error al cargar el Packing List', 'error');
        }
    },
    async onFileChange(e) {
        const files = e.target.files;
        if (files.length > 0) {
            await this.readExcel(files[0]);
        }
        
        // Fix: Reset the file input so selecting the same file triggers change again
        if (this.$refs.fileInput) {
            this.$refs.fileInput.value = null;
        }
    },
    readExcel(file) {
        return new Promise((resolve, reject) => {
            const reader = new FileReader();
            reader.onload = async (e) => {
                try {
                    const data = new Uint8Array(e.target.result);
                    const workbook = new ExcelJS.Workbook();
                    await workbook.xlsx.load(data);
                    await this.processExcel(workbook);
                    resolve();
                } catch (err) {
                    reject(err);
                }
            };
            reader.onerror = reject;
            reader.readAsArrayBuffer(file);
        });
    },
    parseSafeDate(val) {
        if (!val) return null;
        if (typeof val === 'object' && val instanceof Date && !isNaN(val.getTime())) return val;
        let str = val.toString().trim();
        if(str === '[object Object]') return null; // Safe guard for unhandled objects

        let parsed = new Date(str);
        if (!isNaN(parsed.getTime())) return parsed;
        
        // Manual fallback for DD-MMM-YY or DD/MM/YYYY
        const parts = str.split(/[-/]/);
        if (parts.length === 3) {
            let day = parseInt(parts[0], 10);
            let monthStr = parts[1].toLowerCase().substring(0, 3);
            let months = {jan:0,feb:1,mar:2,apr:3,may:4,jun:5,jul:6,aug:7,sep:8,oct:9,nov:10,dec:11};
            let month = months[monthStr] !== undefined ? months[monthStr] : parseInt(parts[1], 10) - 1;
            let year = parseInt(parts[2], 10);
            if (year < 100) year += 2000;
            
            const d2 = new Date(year, month, day);
            if (!isNaN(d2.getTime())) return d2;
        }
        return null;
    },
    async processExcel(workbook) {
        const sheet = workbook.getWorksheet(1);
        const pallets = {};
        
        let clientObj = this.ClientSelected;
        let clientName = clientObj ? clientObj.CumNombre : sheet.getRow(2).getCell(2).value?.toString() || "";

        // Extract exact header info based on the image provided
        const prepackingDate = sheet.getRow(1).getCell(2).value?.toString() || ""; 
        const shipmentNumber = sheet.getRow(3).getCell(2).value?.toString() || ""; 
        const version = parseInt(sheet.getRow(4).getCell(2).value) || 1; 
        const ovNumber = sheet.getRow(5).getCell(2).value?.toString() || ""; 

        const varietyName = sheet.getRow(1).getCell(8).value?.toString() || ""; // H1
        const cutName = sheet.getRow(2).getCell(8).value?.toString() || "";     // H2
        const packingName = sheet.getRow(3).getCell(8).value?.toString() || ""; // H3
        const reasonChange = sheet.getRow(4).getCell(8).value?.toString() || "";// H4 - where we put Motivo Cambio

        sheet.eachRow((row, rowNumber) => {
            if (rowNumber <= 8) return; // Skip headers which are at row 8

            const palletNum = parseInt(row.getCell(1).value) || 0;
            const code = row.getCell(2).value?.toString() || "";
            const supplierId = row.getCell(3).value?.toString() || "";
            const traceability = row.getCell(4).value?.toString() || "";
            const boxes = parseFloat(row.getCell(5).value) || 0;
            const weight = parseFloat(row.getCell(6).value) || 0;
            const customerLot = row.getCell(7).value?.toString() || "";
            const expirationDate = row.getCell(8).value?.toString() || "";
            const productionDate = row.getCell(9).value?.toString() || "";
            const clp = row.getCell(10).value?.toString() || "";
            const productDescription = row.getCell(11).value?.toString() || "";
            
            // New columns
            const additionalData = row.getCell(12).value?.toString() || "";
            const shipmentPalletNum = row.getCell(13).value?.toString() || "";
            const obs = row.getCell(14).value?.toString() || "";
            const aux1 = row.getCell(15).value?.toString() || "";

            if (palletNum > 0 && traceability) {
                if (!pallets[palletNum]) {
                    pallets[palletNum] = { items: [] };
                }
                
                pallets[palletNum].items.push({
                    DerPalletNumber: palletNum,
                    DerCode: code,
                    DerSupplierID: supplierId,
                    DerTraceabilityCode: traceability,
                    DerBoxQuantity: boxes,
                    DerWeightKg: weight,
                    DerCustomerLot: customerLot,
                    DerExpirationDateStr: expirationDate, // Send as string or date
                    DerProductionDateStr: productionDate, // Send as string or date
                    DerCLP: clp,
                    DerProductDescription: productDescription,
                    DerAdditionalData: additionalData, // Ensure backend supports it
                    DerShipmentPalletNumber: shipmentPalletNum,
                    DerObservations: obs,
                    DerAux1: aux1
                });
            }
        });

        this.importPreviewData = pallets;
        this.importPreviewHeader = { 
            clientObj, prepackingDate, clientName, shipmentNumber, version, ovNumber, 
            varietyName, cutName, packingName, reasonChange 
        };
    },
    confirmImport() {
        this.$fun.alert("¿Desea guardar los registros importados?", "question").then(res => {
            if (res.value) {
                this.importing = true;
                this.linkAndSavePallets(
                    this.importPreviewData, 
                    this.importPreviewHeader
                ).finally(() => {
                    this.importing = false;
                });
            }
        });
    },
    async linkAndSavePallets(pallets, headerInfo) {
        const details = [];
        for (const palletNum in pallets) {
            for (const item of pallets[palletNum].items) {
                const det = {
                    DerPalletNumber: item.DerPalletNumber,
                    DerCode: item.DerCode,
                    DerSupplierID: item.DerSupplierID,
                    DerTraceabilityCode: item.DerTraceabilityCode,
                    DerBoxQuantity: item.DerBoxQuantity,
                    DerWeightKg: item.DerWeightKg,
                    DerCustomerLot: item.DerCustomerLot,
                    DerCLP: item.DerCLP,
                    DerProductDescription: item.DerProductDescription,
                    DerShipmentPalletNumber: item.DerShipmentPalletNumber,
                    DerObservations: item.DerObservations,
                    DerAux1: item.DerAux1,
                    SecStatus: 1,
                    UsrCreateID: this.$fun.getUserID()
                };
                
                if (item.DerAdditionalData) {
                   det.DerAdditionalData = item.DerAdditionalData;
                }
                
                // Optional Date parsing if they are valid
                const expDate = this.parseSafeDate(item.DerExpirationDateStr);
                if (expDate) det.DerExpirationDate = expDate;

                const prodDate = this.parseSafeDate(item.DerProductionDateStr);
                if (prodDate) det.DerProductionDate = prodDate;

                details.push(det);
            }
        }

        const safePrepacking = this.parseSafeDate(headerInfo.prepackingDate);

        // Normalize string for safety
        const norm = (str) => (str || '').toString().trim().toLowerCase();

        // 1. Resolve manual client
        const cumID = headerInfo.clientObj ? headerInfo.clientObj.CumId : null;
        let finalClientName = headerInfo.clientObj ? headerInfo.clientObj.CumNombre : headerInfo.clientName;

        const cutObj = this.maestros.cuts.find(c => norm(c.DedDescription).includes(norm(headerInfo.cutName)));
        const typeCut = cutObj ? cutObj.DedValue : null;

        const packObj = this.maestros.packing.find(p => norm(p.DedDescription).includes(norm(headerInfo.packingName)));
        const typePacking = packObj ? packObj.DedValue : null;

        // 2. Resolve Variety and Cultive based on "PalProduct" (e.g. "MANGO KENT")
        let typeCultive = null;
        let vrtID = null;
        
        const productName = norm(headerInfo.varietyName);
        const cultObj = this.maestros.cultivos.find(c => productName.startsWith(norm(c.DedDescription)) || productName.includes(norm(c.DedDescription)));
        
        if (cultObj) {
            typeCultive = cultObj.DedValue;
            try {
                // Fetch varieties for this crop
                const resp = await this.$http.post(_sHarvest.GetUrllistVariaty(), {}, {
                    params: {
                        TypeCultive: typeCultive,
                        search: "",
                        requestID: this.$fun.getUserID()
                    }
                });
                if (resp && resp.status === 200) {
                    this.maestros.varieties = resp.data;
                    const varNamePart = productName.replace(new RegExp(norm(cultObj.DedDescription), 'gi'), "").trim();
                    const varObj = this.maestros.varieties.find(v => norm(v.VrtDescription) === varNamePart || norm(v.VrtDescription).includes(varNamePart));
                    if (varObj) {
                        vrtID = varObj.VrtID;
                    }
                }
            } catch (e) {
                console.error("Error obteniendo variedades:", e);
            }
        }

        const payload = {
            PalID: 0,
            PalPrepackingDate: safePrepacking ? safePrepacking.toISOString() : new Date().toISOString(),
            PalCustomer: finalClientName || "",
            PalShipmentNumber: headerInfo.shipmentNumber || "",
            PalVersion: headerInfo.version || 1,
            PalSaleOrderNumber: headerInfo.ovNumber || "",
            PalProduct: headerInfo.varietyName || "",
            PalCutType: headerInfo.cutName || "",
            PalPresentation: headerInfo.packingName || "",
            PalChangeReason: headerInfo.reasonChange || "",
            // Additional parsed IDs
            CumID: cumID,
            TypeCultive: typeCultive,
            VrtID: vrtID,
            TypeCut: typeCut,
            TypePacking: typePacking,
            SecStatus: 1,
            UsrCreateID: this.$fun.getUserID(),
            Detail: details
        };

        try {
            const resp = await _sFrzPackingArmedImportPalletService.save(payload, this.$fun.getUserID());
            if (resp.status == 200) {
                this.$fun.alert("Importación completada.", "success");
                this.MassiveModal = false;
                if(this.$refs.fileInput) this.$refs.fileInput.value = null;
                this.importPreviewData = null;
                this.load();
            } else {
                console.log("Error al importar pallets.");
            }
        } catch (err) {
            console.error("Error al guardar pallets importados:", err);
        }
    },
    async downloadTemplate() {
        try {
            const workbook = new ExcelJS.Workbook();
            const worksheet = workbook.addWorksheet("Plantilla");

            worksheet.getCell("A1").value = "Fecha de Prepacking:";
            worksheet.getCell("B1").value = new Date().toLocaleDateString();
            worksheet.getCell("A2").value = "Cliente(s):";
            worksheet.getCell("B2").value = this.ClientSelected ? this.ClientSelected.CumNombre : "";
            worksheet.getCell("A3").value = "N° de Embarque:";
            worksheet.getCell("B3").value = "";
            worksheet.getCell("A4").value = "N° Versión:";
            worksheet.getCell("B4").value = "1";
            worksheet.getCell("A5").value = "N° OV:";
            worksheet.getCell("B5").value = "";

            worksheet.getCell("G1").value = "Producto/ Variedad:";
            worksheet.getCell("H1").value = "";
            worksheet.getCell("G2").value = "Tipo de Corte:";
            worksheet.getCell("H2").value = "";
            worksheet.getCell("G3").value = "Presentación:";
            worksheet.getCell("H3").value = "";
            worksheet.getCell("G4").value = "Motivo de Cambio:";
            worksheet.getCell("H4").value = "";

            const headers = [
                "N° DE PALLET",                 // A
                "CODIGO",                       // B
                "ID PROVEEDOR",                 // C
                "CÓDIGO DE TRAZABILIDAD",       // D
                "N° DE CAJAS",                  // E
                "PESO (Kg)",                    // F
                "LOTE CLIENTE",                 // G
                "FECHA DE VENCIMIENTO",         // H
                "FECHA PRODUCCION",             // I
                "CLP",                          // J
                "PRODUCTO / TIPO DE CORTE / PRESENTACION", // K
                "DATOS ADICIONALES",            // L
                "N° ENVIO/N° PALLET",           // M
                "OBSERVACIONES",                // N
                "AUXILIAR1"                     // O
            ];
            worksheet.getRow(8).values = headers;

            worksheet.getRow(8).font = { bold: true };
            // Optional styling for headers logic
            for(let i=1; i<=15; i++) {
                worksheet.getColumn(i).width = 15;
            }
            worksheet.getColumn(4).width = 25; // CÓDIGO TRAZABILIDAD
            worksheet.getColumn(11).width = 40; // PRODUCTO/CORTE/PRES
            
            const buffer = await workbook.xlsx.writeBuffer();
            const blob = new Blob([buffer], { type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" });
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = url;
            a.download = "Plantilla_Importar_Pallets.xlsx";
            a.click();
            window.URL.revokeObjectURL(url);
        } catch (error) {
            console.error(error);
            this.$fun.alert("Error al generar plantilla", "error");
        }
    }
  }
};
</script>