<template>
    <div>
        <v-row>
            <v-col class="col-md-12 col-lg-6 col-xl-6">
                <s-crud 
                :single-row="false" 
                add 
                addNoFunction 
                @add="addWorker()" 
                searchInput
                @rowSelected="selectedWorker($event)" 
                title="Trabajadores" 
                :config="config"
                :filter="filter" 
                @doubleClick="assignWorker($event)"
                colorToolbar="info"
                >
                    <template v-slot:filter>
                        <v-container>
                            <v-row justify="center">
                                <v-col cols="12" md="3">
                                    <s-select-campaign-se 
                                        label="Campaña"
                                        v-model="filter.CmpID"
                                        clearable
                                    />
                                </v-col>
                                <v-col cols="12" md="3">
                                    <s-select-definition 
                                        :def="1060" 
                                        label="Planilla" 
                                        v-model="filter.TypePayroll"
                                        clearable
                                    />
                                </v-col>
                                <v-col cols="12" md="3">
                                    <s-select-area
                                        label="Área"
                                        full
                                        clearable
                                        v-model="filter.AreID"
                                    >
                                    </s-select-area>
                                </v-col>
                                <v-col cols="12" md="3">
                                    <s-select-definition
                                        :def="1278"
                                        label="Turno"
                                        v-model="filter.TypeTurn"
                                        clearable
                                    />
                                </v-col>
                            </v-row>
                        </v-container>
                    </template>
                </s-crud>
            </v-col>
            <v-col class="col-md-12 col-lg-6 col-xl-6">
                <s-toolbar
                    label="Asistencia Masiva"
                    remove
                    :search="false"
                    @removed="removeEvent($event)"
                    :color="'orange'"
                    dark
                    >
                    <template v-slot:options>
                        <v-tooltip bottom>
                        <template v-slot:activator="{ on }">
                            <v-btn text v-on="on" small @click="removeAllWorkers()" elevation="0">
                            <v-icon style="font-size:18px;">mdi-delete-sweep</v-icon>
                            </v-btn>
                        </template>
                        <span>Eliminar todos</span>
                        </v-tooltip>
                        <v-tooltip bottom>
                        <template v-slot:activator="{ on }">
                            <v-btn text v-on="on" small @click="massiveAssistance()" elevation="0">
                            <v-icon style="font-size:18px;">mdi-calendar-clock</v-icon>
                            </v-btn>
                        </template>
                        <span>Asistencia masiva</span>
                        </v-tooltip>
                    </template>
                </s-toolbar>
                <v-card>
                    <v-data-table
                        dense
                        @click:row="rowClick"
                        selectable-key="isSelectable"
                        v-model="selected"
                        :headers="configPanel.headers"
                        item-key="PrsDocumentNumber"
                        :items="itemsCard"
                    ></v-data-table>
                </v-card>
                <v-progress-circular 
                    v-if="loading"
                    indeterminate
                    :size="50"
                    color="primary"
                ></v-progress-circular>
            </v-col>
        </v-row>

        <!-- Componente de Asistencia Masiva -->
        <MassiveAttendance
            v-model="showMassive"
            :workers="itemsCard"
            :loading="isLoading"
            title="Registrar Asistencia Masiva"
            worker-label="Trabajadores Seleccionados"
            save-text="Guardar Asistencia"
            cancel-text="Cancelar"
            loading-text="Procesando asistencia..."
            @save="handleSaveAttendance"
            @cancel="handleCancelAttendance"
            @validation-error="handleValidationError"
            @confirmation-required="handleConfirmationRequired"
            @global-config-applied="handleGlobalConfigApplied"
        />

        <v-dialog v-model="showErrorDialog" max-width="800">
            <v-card>
                <v-card-title class="headline">Registros con error</v-card-title>
                <v-card-text>
                <v-data-table :items="failedSaves" :headers="errorHeaders" class="elevation-1">
                    <template v-slot:item.MrkMarking="{ item }">
                    {{ new Date(item.MrkMarking).toLocaleString() }}
                    </template>
                </v-data-table>
                </v-card-text>
                <v-card-actions>
                <v-spacer></v-spacer>
                <v-btn color="primary" text @click="showErrorDialog = false">Cerrar</v-btn>
                </v-card-actions>
            </v-card>
        </v-dialog>

        <Loader v-if="isLoadingComponent"/>
    </div>
</template>
  
<script>
import _sMarking from "../../../services/HumanResource/HmnMarkingService";
import sToolbarPerson from "@/components/Utils/Person/sToolbarPerson";
import _sHmnWorkerService from "../../../services/HumanResource/WorkerService";
import MassiveAttendance from "@/components/HumanResource/sMarkingMassive.vue"; // 👈 Importar el componente
import Loader from "@/components/Layout/Loader.vue";

export default {
  components: {
    sToolbarPerson,
    MassiveAttendance,
    Loader
  },
  data() {
    return {
        filter: {
            AreID: null,
            CtrStatus: 1,
            CmpID: 0,
        },
        marking: {},
        showMassive: false, // 👈 Esta prop controla si se muestra el modal
        isLoading: false,   // 👈 Esta prop controla el estado de carga
        selected: [],
        selectedBefore: [],
        itemsCard: [],
        loading: false,
        isLoadingComponent: false,
        configPanel: {
            headers: [
                { text: "DOCUMENTO", value: "PrsDocumentNumber", sortable: false },
                { text: "EMPLEADO", value: "WkrName", sortable: true },
                { text: "ÁREA", value: "AreName", sortable: true },
            ],
        },
        config: {
            service: _sHmnWorkerService,
            model: {
                PrsDocumentNumber: "ID",
            },
            headers: [
            { text: "DOCUMENTO", value: "PrsDocumentNumber", sortable: false },
            { text: "EMPLEADO", value: "WkrName", sortable: true },
            { text: "ÁREA", value: "AreName", sortable: true },
            ],
        },
        failedSaves: [],
        showErrorDialog: false,
        errorHeaders: [
            { text: 'Dni', value: 'PrsDocumentNumber' },
            { text: 'Nombre', value: 'WkrName' },
            { text: 'Tipo', value: 'Tipo' },
            { text: 'Fecha Configurada', value: 'FechaConfigurada' },
            { text: 'Hora Marcación', value: 'MrkMarking' }
        ]
    };
  },
  methods: {
    addWorker() {
        this.selectedBefore.forEach((element) => {
          if (!this.itemsCard.find((x) => x.PrsDocumentNumber == element.PrsDocumentNumber)) this.itemsCard.push(element);
        });
    },
    selectedWorker(items) {
        this.selectedBefore = items;
    },
    removeEvent(value) {
        if (this.selected.length == 1) {
            this.itemsCard = this.itemsCard.filter((x) => x != this.selected[0]);
        }
    },
    removeWorker(values) {
        if(this.selected.length > 0){
          this.selected.forEach((element) => {
            this.itemsCard = this.itemsCard.filter((x) => x != element);
          })
        }
    },
    clear() {
        this.itemsCard = [];
    },
    rowClick: function(item, row) {
        if (true) {
            this.selected = [item];
            this.row = Object.assign({}, item);
        }
    },
    assignWorker(worker) {
        if (this.itemsCard.find((x) => x == worker) == null) this.itemsCard.push(worker);
    },
    massiveAssistance() {
        if (this.itemsCard.length === 0) {
            this.$fun.alert("Por favor seleccione al menos un empleado", "warning");
        } else {
            this.showMassive = true;
        }
    },
    cancel() {
        this.showMassive = false;
    },
    removeAllWorkers() {
        this.itemsCard = [];
        this.selected = [];
    },
    async handleSaveAttendance(attendanceData) {
        console.log('attendanceData:', attendanceData);

        const userID = this.$fun.getUserID();
        const failedSaves = [];

        if (!attendanceData || !attendanceData.dateConfigurations || !Array.isArray(attendanceData.dateConfigurations)) {
            this.$fun.alert("No se recibió la lista de fechas correctamente.", "error");
            return;
        }

        const confirm = await this.$fun.alert("¿Seguro que desea guardar la asistencia?", "question");
        if (!confirm.value) return;

        this.isLoading = true;
        this.isLoadingComponent = true;

        try {
            for (const config of attendanceData.dateConfigurations) {
                for (const worker of attendanceData.workers) {
                    // Entrada
                    if (config.entryDateTime) {
                        const entrada = {
                            ...worker,
                            MrkTypeStatusMarking: 1,
                            MrkIncidence: 0,
                            MrkMarking: config.entryDateTime,
                            MrkObservation: "marcacion-masiva",
                            UsrCreateID: userID,
                            UsrID: userID
                        };

                        try {
                            const response = await _sMarking.save(entrada, userID);
                            if (response.status !== 200) {
                                throw new Error("Error al guardar entrada");
                            }
                        } catch (e) {
                            failedSaves.push({
                                ...entrada,
                                FechaConfigurada: config.date,
                                Tipo: "Entrada",
                                Error: e.message
                            });
                        }
                    }

                    // Salida
                    if (config.exitDateTime) {
                        const salida = {
                            ...worker,
                            MrkTypeStatusMarking: 2,
                            MrkIncidence: 1,
                            MrkObservation: "marcacion-masiva",
                            MrkMarking: config.exitDateTime,
                            UsrCreateID: userID,
                            UsrID: userID
                        };

                        try {
                            const response = await _sMarking.save(salida, userID);
                            if (response.status !== 200) {
                                throw new Error("Error al guardar salida");
                            }
                        } catch (e) {
                            failedSaves.push({
                                ...salida,
                                FechaConfigurada: config.date,
                                Tipo: "Salida",
                                Error: e.message
                            });
                        }
                    }
                }
            }
            console.log("failedSaves:", failedSaves);
            if (failedSaves.length > 0) {
                this.failedSaves = failedSaves; // 👈 lo guardas en data
                this.showErrorDialog = true;    // 👈 activas el diálogo
                this.$fun.alert("Se registraron errores en algunos trabajadores", "warning");
            } else {
                this.$fun.alert("Asistencia registrada correctamente", "success");
            }

        } catch (e) {
            console.error("Error general:", e);
            this.$fun.alert("Error inesperado al registrar asistencia", "error");
        } finally {
            this.isLoading = false;
            this.isLoadingComponent = false;
            this.showMassive = false;
            this.selectedBefore = [];
            this.selected = [];
            this.clear();
        }
    },

    handleCancelAttendance() {
        console.log('Usuario canceló la asistencia masiva');
        this.showMassive = false;
    },
    handleValidationError(message) {
        this.$fun.alert(message.message, 'error');
    },
    handleConfirmationRequired(message) {
        console.log('Confirmación requerida:', message);

        this.$fun.alert(message.message, 'warning');
    },
    handleGlobalConfigApplied(config) {
        console.log('Configuración global aplicada:', config);
        this.$fun.message.success('Configuración global aplicada correctamente');
        // Aquí podrías actualizar el estado del componente o realizar otras acciones
        this.showMassive = false; // Cerrar el modal si es necesario
    },

  },
};
</script>
  