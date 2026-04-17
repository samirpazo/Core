<template>
    <v-dialog v-model="isOpen" persistent width="1100">
        <v-card class="elevation-4" style="border-radius: 12px; overflow: hidden;">

            <!-- Header con gradiente -->
            <v-card-title class="primary white--text pa-6"
                style="background: linear-gradient(135deg, #1976d2 0%, #1565c0 100%);">
                <v-row align="center" no-gutters>
                    <v-col>
                        <div class="d-flex align-center">
                            <v-icon large color="white" class="mr-3">mdi-file-upload</v-icon>
                            <div>
                                <h2 class="text-h5 font-weight-bold mb-1">
                                    Importación Masiva de Proyecciones Semanales
                                </h2>
                                <p class="mb-0 caption" style="opacity: 0.9;">
                                    Descargue la plantilla, complete los datos y cargue el archivo
                                </p>
                            </div>
                        </div>
                    </v-col>

                    <div class="d-flex" style="gap: 4px;">
                        <v-tooltip bottom>
                            <template v-slot:activator="{ on }">
                                <v-btn class="inline-block" v-on="on" @click="createExcelTemplate" fab dark small
                                    color="success">
                                    <i class="fas fa-download"></i>
                                </v-btn>
                            </template>
                            <span>Descargar Plantilla (con semanas del año)</span>
                        </v-tooltip>
                        <v-btn class="inline-block" fab dark small color="primary" @click="closeDialog">
                            <v-icon dark>mdi-close</v-icon>
                        </v-btn>
                    </div>
                </v-row>
            </v-card-title>

            <!-- Filtros -->
            <v-container>
                <v-row justify="start">
                    <v-col cols="4">
                        <s-select-campaign-area label="Campaña" v-model="filter.CmaID" noDefault clearable typeArea="1"
                            full />
                    </v-col>
                    <v-col cols="4">
                        <s-select label="Año" :items="years" outlined hide-details dense v-model="WptYear" clearable
                            @change="changeyear($event)" />
                    </v-col>
                </v-row>
            </v-container>

            <!-- Card de carga de Excel -->
            <v-container class="pa-3">
                <v-row justify="center">
                    <v-col cols="12">
                        <v-card outlined class="pa-3 rounded-xl"
                            style="border: 2px dashed #1976d2; background-color: #f5f9ff;">
                            <div class="text-center">
                                <h3>Importar Proyecciones Semanales</h3>
                                <p class="grey--text text--base">
                                    Descargue la plantilla, llene los datos y cargue el archivo aquí
                                </p>
                            </div>
                            <v-file-input v-model="excelFile" label="Seleccionar archivo Excel para cargar"
                                accept=".xlsx,.xls" @change="handleFileSelect()" small-chips show-size
                                prepend-icon="mdi-file-upload" />
                        </v-card>
                    </v-col>
                </v-row>
            </v-container>

            <AlertSunshine :dialog="loadingImport" />

            <!-- Vista previa de datos -->
            <v-container v-if="headersData.length > 0">
                <v-row justify="center">
                    <v-col cols="12">
                        <v-card outlined style="border-radius: 8px;">
                            <v-card-title class="pb-2">
                                <v-icon color="primary" class="mr-2">mdi-table-eye</v-icon>
                                <span class="text-h6 font-weight-medium">Vista Previa de Datos</span>
                                <v-spacer></v-spacer>

                                <v-chip color="info" outlined small>
                                    {{ headersData.length }} registros
                                </v-chip>

                                <v-chip color="error" outlined small class="ml-2" v-if="totalErrores > 0">
                                    {{ totalErrores }} filas con errores
                                </v-chip>

                            </v-card-title>

                            <v-divider></v-divider>

                            <v-card-text class="pa-0">
                                <v-data-table :headers="headersTablePreview" :items="filteredRows()"
                                    :items-per-page="10" class="elevation-0" loading-text="Cargando datos...">
                                </v-data-table>
                            </v-card-text>
                        </v-card>
                    </v-col>
                </v-row>

                <!-- Sección de acciones -->
                <v-row v-if="totalErrores == 0
                    && this.filter.CmaID > 0" class="">
                    <v-col cols="12">
                        <div class="d-flex justify-end">
                            <v-btn large outlined color="grey darken-1" class="mr-3 text-none" @click="closeDialog">
                                <v-icon left>mdi-close</v-icon>
                                Cancelar
                            </v-btn>
                            <v-btn large color="success" class="text-none px-8" @click="saveExcel()"
                                :loading="savingData" :disabled="savingData">
                                <v-icon left>mdi-content-save</v-icon>
                                Guardar Registros
                            </v-btn>
                        </div>
                    </v-col>
                </v-row>

            </v-container>

        </v-card>
    </v-dialog>
</template>

<script>
import _WeeklyProjectionService from "@/services/Technicalassistance/WeeklyProjectionService";
import CreationPeriods from "@/services/HumanResource/CreationPeriods";

// Patrón para identificar columnas de semana: terminan en [PdsID]
const WEEK_COL_PATTERN = /\[(\d+)\]$/;

// Validaciones de campos fijos
const FIELD_VALIDATIONS = {
    ID_LOTE: { required: true, type: 'int' },
    DNI_SUPERVISOR: { required: true, type: 'string' },
};

export default {
    props: {
        isOpen: {
            type: Boolean,
            required: true
        }
    },
    data() {
        return {
            filter: {
                CmaID: null,
                PrsSuperviceID: null,
                PdsID: null,
                FltID: '',
                TypeCultive: 0,
                VrtID: 0,
            },
            WptYear: 0,
            years: [],
            excelFile: null,
            loadingImport: false,
            headersData: [],
            headersTablePreview: [],
            savingData: false,
            // Lista de semanas detectadas en el Excel, cada una: { header, PdsID }
            weekColumns: [],
        };
    },
    methods: {
        closeDialog() {
            this.headersData = [];
            this.weekColumns = [];
            this.$emit('update:isOpen', false);
            this.$emit("close");
        },
        changeyear(event) {
            this.WptYear = event ? event : 0;
        },

        // ────────────────────────────────────────────────
        // DESCARGA PLANTILLA CON SEMANAS COMO COLUMNAS
        // ────────────────────────────────────────────────
        async createExcelTemplate() {
            if (!this.WptYear) {
                this.$fun.alert("Seleccione el Año antes de descargar la plantilla", "warning");
                return;
            }

            try {
                // 1. Traer las semanas del backend según el año
                const res = await CreationPeriods.list(1, this.WptYear, this.$fun.getUserID());
                const periods = res.data || [];

                if (periods.length === 0) {
                    this.$fun.alert("No hay semanas registradas para el año seleccionado", "warning");
                    return;
                }

                const ExcelJS = require("exceljs");
                const workbook = new ExcelJS.Workbook();
                const worksheet = workbook.addWorksheet("Datos Generales");

                // 2. Columnas fijas + columnas de semana
                // Formato semana: "PdsName [PdsID]" ej: "S01 [5]"
                const fixedHeaders = ["ID_LOTE", "DNI_SUPERVISOR", "SUPERVISOR"];
                const weekHeaders = periods.map(p => `${p.PdsName} [${p.PdsID}]`);
                const allHeaders = [...fixedHeaders, ...weekHeaders];

                worksheet.addRow(allHeaders);

                // 3. Estilo encabezados fijos (azul)
                const fixedStyle = {
                    font: { bold: true, color: { argb: "FFFFFFFF" } },
                    fill: { type: "pattern", pattern: "solid", fgColor: { argb: "FF1976D2" } },
                    alignment: { vertical: "middle", horizontal: "center" },
                };
                // Estilo columnas de semana (verde)
                const weekStyle = {
                    font: { bold: true, color: { argb: "FFFFFFFF" } },
                    fill: { type: "pattern", pattern: "solid", fgColor: { argb: "FF388E3C" } },
                    alignment: { vertical: "middle", horizontal: "center" },
                };

                worksheet.getRow(1).eachCell((cell, colIndex) => {
                    cell.style = colIndex <= fixedHeaders.length ? fixedStyle : weekStyle;
                });

                // 4. Ancho de columnas
                worksheet.columns = allHeaders.map((h, i) => ({
                    width: i < fixedHeaders.length ? 20 : 18,
                }));

                // 5. Descargar
                const buffer = await workbook.xlsx.writeBuffer();
                const blob = new Blob([buffer], {
                    type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                });
                const link = document.createElement("a");
                link.href = URL.createObjectURL(blob);
                link.download = `Plantilla_ProyeccionesSemanales_${this.WptYear}.xlsx`;
                link.click();

            } catch (error) {
                console.error(error);
                this.$fun.alert("Error al generar la plantilla", "error");
            }
        },

        // ────────────────────────────────────────────────
        // LECTURA Y VALIDACIÓN DEL ARCHIVO
        // ────────────────────────────────────────────────
        async handleFileSelect() {
            this.loadingImport = true;

            if (!this.excelFile) {
                this.resetImport();
                return;
            }

            try {
                const ExcelJS = require("exceljs");
                const reader = new FileReader();

                reader.onload = async (e) => {
                    const workbook = new ExcelJS.Workbook();
                    await workbook.xlsx.load(e.target.result);

                    const wsHeaders = workbook.getWorksheet("Datos Generales");
                    if (!wsHeaders) {
                        this.$fun.alert("No existe la hoja 'Datos Generales'", "error");
                        this.loadingImport = false;
                        return;
                    }

                    const rowsTable = this.leerHojaExcel(wsHeaders);
                    this.generateDynamicHeaders(wsHeaders);

                    this.headersData = await this.validateRows(rowsTable);
                    this.loadingImport = false;

                    this.$fun.alert(`Cargado: ${rowsTable.length} registros`, "success");
                };

                reader.readAsArrayBuffer(this.excelFile);

            } catch (error) {
                this.loadingImport = false;
                this.$fun.alert("Error al procesar el archivo Excel", "error");
            }
        },

        resetImport() {
            this.loadingImport = false;
            this.headersData = [];
            this.weekColumns = [];
        },

        leerHojaExcel(ws) {
            const data = [];

            // Leer encabezados (fila 1) y detectar columnas de semana
            const headers = ws.getRow(1).values.slice(1).map(h => h?.toString().trim());

            // Detectar columnas de semana
            this.weekColumns = [];
            headers.forEach(h => {
                if (!h) return;
                const match = h.match(WEEK_COL_PATTERN);
                if (match) {
                    this.weekColumns.push({ header: h, PdsID: parseInt(match[1]) });
                }
            });

            ws.eachRow({ includeEmpty: true }, (row, rowNumber) => {
                if (rowNumber === 1) return;

                const rowData = {};
                let hasData = false;

                row.eachCell({ includeEmpty: true }, (cell, colNumber) => {
                    let value = cell.value;
                    if (value && typeof value === "object" && value.result !== undefined) {
                        value = value.result;
                    }
                    if (value !== null && value !== undefined && value !== "") {
                        hasData = true;
                    }
                    const header = headers[colNumber - 1];
                    if (header) rowData[header] = value;
                });

                if (!hasData) return;
                rowData.Fila = rowNumber;
                data.push(rowData);
            });

            return data;
        },

        async validateRows(rows) {
            return await Promise.all(rows.map(row => this.validateRow(row)));
        },

        async validateRow(row) {
            const errors = [];

            // Validar campos fijos
            Object.entries(FIELD_VALIDATIONS).forEach(([field, rules]) => {
                let value = row[field];
                if (rules.required) {
                    if (value === null || value === undefined || (typeof value === 'string' && value.trim() === '')) {
                        errors.push(`El campo ${field} es obligatorio`);
                        return;
                    }
                }
                if (rules.type && value !== null && value !== undefined) {
                    if (rules.type === 'string') {
                        value = String(value);
                        if (value.trim() === '') errors.push(`El campo ${field} no puede estar vacío`);
                    }
                }
            });

            // Consultar supervisor por DNI
            let PrsSuperviceID = null;
            if (errors.length === 0 && row.DNI_SUPERVISOR) {
                try {
                    const r = await _WeeklyProjectionService
                        .FilterListSupervice(row.DNI_SUPERVISOR, this.$fun.getUserID());
                    PrsSuperviceID = r.data.PrsID;
                } catch {
                    errors.push(`No existe supervisor con documento ${row.DNI_SUPERVISOR}`);
                }
            }

            // Validar que al menos una semana tenga cantidad
            const hasAnyWeek = this.weekColumns.some(wc => {
                const val = row[wc.header];
                return val !== null && val !== undefined && val !== '' && Number(val) > 0;
            });
            if (errors.length === 0 && !hasAnyWeek) {
                errors.push("Debe ingresar cantidad en al menos una semana");
            }

            return {
                ...row,
                PrsSuperviceID,
                isValid: errors.length === 0,
                errors,
                errorMessages: errors.join("; "),
            };
        },

        generateDynamicHeaders(worksheet) {
            const headers = [];

            // Columnas fijas
            const fixedCols = ["Fila", "ID_LOTE", "DNI_SUPERVISOR", "SUPERVISOR"];
            fixedCols.forEach(col => {
                headers.push({ text: col, value: col, width: col === "Fila" ? 50 : 120 });
            });

            // Columnas de semana detectadas
            this.weekColumns.forEach(wc => {
                headers.push({ text: wc.header, value: wc.header, width: 130, sortable: false });
            });

            // Id Supervisor y Errores al final
            headers.push({ text: "Id Supervisor", value: "PrsSuperviceID", width: 100, sortable: false });
            headers.push({ text: "Errores", value: "errorMessages", width: 200, sortable: false });

            this.headersTablePreview = headers;
        },

        filteredRows() {
            if (!this.headersData || !this.headersTablePreview) return [];
            const visibleKeys = this.headersTablePreview.map(h => h.value);
            return this.headersData.map(row => {
                const filteredRow = {};
                visibleKeys.forEach(key => { filteredRow[key] = row[key]; });
                return filteredRow;
            });
        },

        // ────────────────────────────────────────────────
        // GUARDADO: un registro por (lote × semana)
        // ────────────────────────────────────────────────
        async saveExcel() {
            this.savingData = true;

            if (!this.filter.CmaID) {
                this.$fun.alert("Seleccione la Campaña antes de guardar", "warning");
                this.savingData = false;
                return;
            }
            if (!this.WptYear) {
                this.$fun.alert("Seleccione el Año antes de guardar", "warning");
                this.savingData = false;
                return;
            }

            try {
                const TasWeeklyProjection = [];

                this.headersData.forEach(row => {
                    // Por cada semana que tenga cantidad
                    this.weekColumns.forEach(wc => {
                        const cantidad = row[wc.header];
                        if (cantidad === null || cantidad === undefined || cantidad === '' || Number(cantidad) <= 0) return;

                        TasWeeklyProjection.push({
                            WptID: 0,
                            FltID: row.ID_LOTE,
                            CmaID: this.filter.CmaID,
                            SecStatus: 1,
                            UsrCreateID: this.$fun.getUserID(),
                            PrsSuperviceID: row.PrsSuperviceID || 0,
                            PdsID: wc.PdsID,
                            WptYear: this.WptYear,
                            WptProjectedJabas: Number(cantidad),
                            Type: 1,
                        });
                    });
                });

                if (TasWeeklyProjection.length === 0) {
                    this.$fun.alert("No hay datos válidos para guardar", "warning");
                    return;
                }

                const r = await _WeeklyProjectionService.saveList(TasWeeklyProjection, this.$fun.getUserID());
                const esSuccess = r && (r.status === 200 || r.status === 201 || r.status === 204 || !r.status);

                if (esSuccess) {
                    this.$fun.alert(`¡Excelente! ${TasWeeklyProjection.length} registros guardados correctamente`, "success");
                    this.resetImport();
                    this.closeDialog();
                }
            } catch (err) {
                const mensaje =
                    err.response?.data?.Message ||   // backend tipo { Message: "" }
                    err.response?.data?.message ||   // backend tipo { message: "" }
                    err.response?.data ||            // backend devuelve string directo
                    err.message ||                   // error genérico axios
                    "Error desconocido";

                this.$fun.alert(mensaje, "error");
            } finally {
                this.savingData = false;
            }
        },
    },
    created() {
        this.years = this.$fun.getNext3Years();
    },
    computed: {
        totalErrores() {
            if (!this.headersData) return 0;
            return this.headersData.filter(row => row.errors && row.errors.length > 0).length;
        }
    }
}
</script>

<style scoped></style>