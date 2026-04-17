<template>
    <v-container fluid>
        <v-card class="gradient-primary" flat>
            <v-card-title class="pa-3">
                <div class="header-content">
                    <div class="header-left">
                        <v-avatar size="32" color="white" class="mr-4">
                            <v-icon color="dark" size="24">mdi-license</v-icon>
                        </v-avatar>
                        <div style="flex: 1 1 0%;">
                            <h1 class="text-h4 font-weight-bold white--text mb-1">
                                Licencias de Software
                            </h1>
                        </div>
                    </div>
                    <v-text-field v-model="filter.Search" placeholder="Buscar licencias..."
                        prepend-inner-icon="mdi-magnify" outlined dense hide-details class="search-field-header"
                        clearable dark color="white" @click:clear="filter.Search = ''">
                    </v-text-field>
                </div>
            </v-card-title>
        </v-card>

        <s-crud edit :filter="filter" noSearch :config="config" add @addEvent="addEvent($event)" remove
            title="Licencias" @save="saveLicence" height="400" ref="scrudLicencias" @dblClick="edit($event)" exportExcel
            @exportExcel="exportExcel()">

            <template scope="props">
                <v-row dense>
                    <v-col cols="12" class="s-col-form" sm="4" lg="3">
                        <s-select-definition :def="1545" label="Licencia" v-model="form.TelLicence" clearable />
                    </v-col>
                    <v-col cols="12" class="s-col-form" sm="4" lg="3">
                        <s-select-definition :def="1546" label="Edición" v-model="form.TelEdition" clearable />
                    </v-col>
                    <!-- <v-col cols="12" class="s-col-form" sm="4" lg="3">
                        <s-select-definition :def="1617" label="Plan" v-model="form.TelPlan" :add="$fun.isAdmin()"
                            clearable />
                    </v-col> -->

                    <v-col cols="12" class="s-col-form" sm="4" lg="2">
                        <s-select-definition :def="1618" label="Tipo Adquisición" v-model="form.TelAcquisition"
                            clearable />
                    </v-col>
                    <v-col cols="12" class="s-col-form" sm="4" lg="2">
                        <s-select-definition :def="1617" label="Ciclo de Pago" v-model="form.TelCycle" clearable
                            :disabled="form.TelAcquisition == 1" />
                    </v-col>
                    <v-col cols="12" class="s-col-form" sm="4" lg="2">
                        <s-text label="Máximo Usuarios" v-model="form.TelQuantityUsers" type="number" :min="1" />
                    </v-col>
                    <v-col cols="12" class="s-col-form" sm="4" lg="2">
                        <s-text label="Precio" decimal v-model="form.TelPrice" type="text" />
                    </v-col>
                    <v-col cols="12" class="s-col-form" sm="4" lg="2">
                        <s-select-definition :def="1129" label="Moneda de Pago" v-model="form.TelCurrency"
                            :add="$fun.isAdmin()" clearable />
                    </v-col>
                    <v-col cols="12" class="s-col-form" sm="4" lg="3">
                        <s-text label="Correo asociado" v-model="form.TelEmail" type="text" />
                    </v-col>
                    <v-col cols="12" class="s-col-form" sm="4" lg="3">
                        <s-text label="Serie Licencia" v-model="form.TelSerial" type="text" />
                    </v-col>
                    <v-col cols="12" class="s-col-form" sm="4" lg="2">
                        <s-date v-model="form.TelStartDate" label="Fecha Inicio" />
                    </v-col>
                    <v-col v-if="form.TelAcquisition == 2" cols="12" class="s-col-form" sm="4" lg="2">
                        <s-date v-model="form.TelExpirationDate" label="Fecha Expiración" />
                    </v-col>
                    <v-col cols="12" class="s-col-form" sm="8" lg="9">
                        <s-textarea label="Observación" v-model="form.TelObservation" :rows="1" />
                    </v-col>
                </v-row>
            </template>

            <template v-slot:filter>
                <v-container fluid>
                    <v-row dense>
                        <v-col cols="12" class="s-col-form" sm="6" md="4" lg="2">
                            <s-select-definition :def="1546" label="Edición" v-model="filter.TelEdition" clearable />
                        </v-col>
                        <v-col cols="12" class="s-col-form" sm="6" md="4" lg="2">
                            <s-select-definition :def="1618" label="Tipo Adquisición" v-model="filter.TelAcquisition"
                                clearable />
                        </v-col>
                        <v-col cols="12" class="s-col-form" sm="6" md="4" lg="2">
                            <s-select-definition :def="1617" label="Ciclo de Pago" v-model="filter.TelCycle"
                                clearable />
                        </v-col>
                        <v-col cols="12" class="s-col-form" sm="6" md="4" lg="2">
                            <s-date v-model="filter.BeginDate" label="Fecha Inicio" clearable />
                        </v-col>
                        <v-col cols="12" class="s-col-form" sm="6" md="4" lg="2">
                            <s-date v-model="filter.EndDate" label="Fecha Expiración" clearable />
                        </v-col>
                    </v-row>
                </v-container>
            </template>

            <template v-slot:DevicesConnected="{ row }">
                <v-tooltip bottom>
                    <template v-slot:activator="{ on, attrs }">
                        <v-btn class="rounded-lg px-1" color="primary" small dark elevation="2"
                            @click="showDevices(row)" v-bind="attrs" v-on="on">
                            <v-avatar size="16" left class="primary darken-2">
                                <span class="white--text text-caption">{{ row.DevicesConnected }}</span>
                            </v-avatar>
                            <v-icon class="ml-1" size="10">mdi-cellphone-link</v-icon>
                        </v-btn>
                    </template>
                    <span>Ver Dispositivos</span>
                </v-tooltip>
            </template>

            <template v-slot:TelPrice="{ row }">
                {{ row.TelPrice }} {{ row.TelCurrencySymbol }}
            </template>

            <template v-slot:TelExpirationDate="{ row }">
                <span class="text-caption primary--text" v-if="row.TelAcquisition == 1">
                    PERMANENTE
                </span>
                <span v-else-if="row.TelAcquisition == 2">
                    {{ $fun.formatDateView(row.TelExpirationDate) }}
                </span>
                <span class="text-caption text-gray" v-else></span>
            </template>

            <template v-slot:TelStatusLicence="{ row }">
                <v-chip class="px-2 white--text font-weight-semibold" x-small dark outlined
                    :color="row.TelStatusLicence == 'Activo' ? 'success' : 'red'">
                    {{ row.TelStatusLicence }}
                </v-chip>
            </template>
        </s-crud>

        <v-dialog v-model="devicesDialog" max-width="900" persistent>
            <v-card class="rounded-xl">
                <div class="modern-header">
                    <div class="header-content">
                        <div class="header-left">
                            <v-icon class="header-icon" size="28" color="white">mdi-cellphone-link</v-icon>
                            <h2 class="header-title" style="text-transform: uppercase; font-size: 1.2rem">
                                Dispositivos vinculados
                            </h2>
                        </div>
                        <div class="header-actions">
                            <v-btn icon large class="close-btn" @click="devicesDialog = false">
                                <v-icon color="white">mdi-close</v-icon>
                            </v-btn>
                        </div>
                    </div>
                </div>

                <v-col cols="12" md="5" v-if="form.DevicesConnected < form.TelQuantityUsers">
                    <v-row dense align="end">
                        <s-text class="flex-grow-1" v-model="CgeSerie" label="Serie del equipo"
                            @keyupEnter="searchCgeEquipment"></s-text>
                        <v-btn color="primary" fab x-small dark elevation="2" @click="searchCgeEquipment">
                            <v-icon>mdi-feature-search-outline</v-icon>
                        </v-btn>
                    </v-row>
                </v-col>

                <v-container fluid class="px-4 py-0">
                    <v-card flat class="transparent">
                        <v-card-title class="text-base font-weight-bold px-0 py-0" v-if="filteredEquipments.length > 0">
                            <v-icon left color="primary" large>mdi-laptop</v-icon>
                            Equipos de Cómputo Encontrados
                            <v-spacer></v-spacer>
                            <v-chip small color="primary" outlined class="px-2">
                                {{ filteredEquipments.length }}
                                {{ filteredEquipments.length === 1 ? 'equipo' : 'equipos' }}
                            </v-chip>
                        </v-card-title>

                        <div class="equipment-grid pa-0 pt-2" v-if="filteredEquipments.length > 0">
                            <v-card v-for="equipment in filteredEquipments" :key="equipment.CgeID"
                                class="rounded-xl equipment-card"
                                :class="{ 'selected-card': form.CgeID === equipment.CgeID }"
                                :elevation="form.CgeID === equipment.CgeID ? 8 : 2"
                                @click="selectEquipment(equipment.CgeID)">
                                <v-card-text class="pa-2">
                                    <v-row align="center" no-gutters>
                                        <v-col cols="auto" class="">
                                            <v-radio :value="equipment.CgeID" color="primary" class="mt-0"
                                                style="display: none;"></v-radio>
                                        </v-col>

                                        <v-col>
                                            <v-row no-gutters>
                                                <v-col cols="12">
                                                    <div class="block w-full text-center mx-auto">
                                                        <v-icon size="100"
                                                            :color="form.CgeID === equipment.CgeID ? 'primary' : 'grey'"
                                                            class="text-center">
                                                            {{ getEquipmentIcon(equipment.CgeTypeEquipmentName) }}
                                                        </v-icon>
                                                    </div>
                                                    <h5 class="text-xs font-weight-medium text-center">
                                                        {{ equipment.CgeTypeEquipmentName }}
                                                        {{ equipment.CgeBrandName }}
                                                        {{ equipment.CgeModelName }}
                                                    </h5>

                                                    <v-col cols="12" class="d-flex align-center">
                                                        <v-icon small color="grey darken-1"
                                                            class="mr-2">mdi-barcode</v-icon>
                                                        <span class="text-caption grey--text text--darken-3">
                                                            <!-- <span class="font-weight-medium">Serie:</span> -->
                                                            {{ equipment.CgeSerie }}
                                                        </span>
                                                    </v-col>
                                                    <!-- <v-col cols="12" class="d-flex align-center">
                                                        <v-icon small color="grey darken-1"
                                                            class="mr-2">mdi-account</v-icon>
                                                        <span class="text-caption grey--text text--darken-3">
                                                            {{ equipment.NtpFullName || 'Sin asignar' }}
                                                        </span>
                                                    </v-col>
                                                    <v-col cols="12" class="d-flex align-center">
                                                        <v-icon small color="grey darken-1"
                                                            class="mr-2">mdi-office-building</v-icon>
                                                        <span class="text-caption grey--text text--darken-3">
                                                            <span class="font-weight-medium">Área:</span>
                                                            {{ equipment.AreName || 'No asignado' }}
                                                        </span>
                                                    </v-col> -->
                                                </v-col>
                                            </v-row>
                                        </v-col>
                                    </v-row>
                                </v-card-text>
                            </v-card>
                        </div>

                        <!-- <v-card v-else flat class="text-center pa-2">
                            <v-icon size="64" color="grey lighten-1">mdi-laptop-off</v-icon>
                            <p class="text-h6 grey--text mt-2 mb-0">No se encontraron equipos</p>
                        </v-card> -->

                        <v-card-actions v-if="filteredEquipments.length > 0" class="pa-0 py-2">
                            <v-spacer></v-spacer>
                            <v-btn class="rounded-lg" color="primary" @click="saveAsignacion"
                                :loading="isSaving">VINCULAR</v-btn>
                        </v-card-actions>
                    </v-card>
                </v-container>

                <v-card class="pb-4" flat>
                    <v-data-table :headers="headersDevicesHistory" :items="itemsDevicesHistory" dense
                        class="custom-table" :items-per-page="15" item-key="TlhID">
                        <template v-slot:item.SecCreate="{ item }">
                            {{ $fun.formatDateView(item.SecCreate) }}
                        </template>
                        <template v-slot:item.Status="{ item }">
                            <v-chip class="px-2 white--text font-weight-semibold" x-small dark outlined
                                :color="item.Status == 1 ? 'success' : 'red'">
                                {{ item.Status == 1 ? 'ACTIVO' : 'Removido el ' + $fun.formatDateView(item.EndDate) }}
                            </v-chip>
                        </template>
                        <template v-slot:item.TelOptions="{ item }">
                            <v-tooltip v-if="item.Status == 1" bottom>
                                <template v-slot:activator="{ on, attrs }">
                                    <v-btn color="error" fab x-small dark elevation="2" @click="removeAsignacion(item)"
                                        v-bind="attrs" v-on="on">
                                        <v-icon>mdi-attachment-remove</v-icon>
                                    </v-btn>
                                </template>
                                <span>Quitar Licencia</span>
                            </v-tooltip>
                        </template>
                    </v-data-table>
                </v-card>
            </v-card>
        </v-dialog>
    </v-container>
</template>
<script>
// import _service from "@/services/InformationTechnology/LicenseService";
import _service from "@/services/InformationTechnology/TicEquipmentLicenseService";
import _serviceTicEquipment from "@/services/InformationTechnology/TicEquipmentService";
import SPurchase from "@/views/General/Acquisition/Acquisition";

export default {
    components: { SPurchase },

    data() {
        return {
            openDialog: false,
            devicesDialog: false,
            isSaving: false,
            isValidatedEquipment: false,
            CgeSerie: '',
            filteredEquipments: [],
            itemsDevicesHistory: [],
            form: {
                telID: 0,
                TelLicence: 0,
                TelSerial: null,
                TelEdition: 0,
                TelExpirationDate: '',
                TelStartDate: '',
                TelEmail: null,
                TelObservation: null,
                SecStatus: 1,
                TelStatus: 1,
                CgeID: null,
                UsrCreateID: null,
                TelCycle: 0,
                TelAcquisition: 0,
                MaxUsers: 1,
                TelPrice: 0,
                TelCurrency: 0,
            },
            filter: {
                Search: '',
                TelEdition: 0,
                TelAcquisition: 0,
                TelCycle: 0,
                BeginDate: '',
                EndDate: '',
            },
            config: {
                model: {
                    TelID: "ID",
                    TelStartDate: "date",
                    TelExpirationDate: "date",
                },
                headers: [
                    { text: "ID", value: "TelID" },
                    { text: "Descripción Licencia", value: "TelLicenceName", width: "180" },
                    { text: "Edición", value: "TelEditionName", width: "150" },
                    { text: "Licencia", value: "TelSerial", width: "120" },
                    { text: "Correo", value: "TelEmail" },
                    { text: "Tipo Adquisición", value: "TelAcquisitionName", align: "center", width: "90" },
                    { text: "Ciclo Pago", value: "TelCycleName", align: "center", width: "90" },
                    { text: "Precio", value: "TelPrice", width: "70" },
                    { text: "Max Usuarios", value: "TelQuantityUsers", width: "50", align: "center" },
                    { text: "F. Adquisición", value: "TelStartDate" },
                    { text: "F. Expiración", value: "TelExpirationDate" },
                    { text: "Estado", value: "TelStatusLicence", align: "center" },
                    { text: "Dispositivos Activos", value: "DevicesConnected", align: "center" },
                    { text: "Observación", value: "TelObservation", width: "150" },
                ],
                service: _service,
            },
            headersDevicesHistory: [
                { text: "ID", value: "TlhID", width: "50" },
                { text: "Equipo", value: "CgeTypeEquipmentName" },
                { text: "Marca", value: "CgeBrandName", width: "100" },
                { text: "Modelo", value: "CgeModelName", width: "100" },
                { text: "Serie", value: "CgeSerie", width: "100" },
                { text: "F. Asignación", value: "SecCreate", width: "90" },
                { text: "Estado", value: "Status", width: "80", align: "center" },
                { text: "Acciones", value: "TelOptions", width: "80", align: "center" },
            ]
        };
    },
    watch: {
        'form.TelAcquisition': function (newVal) {
            const oldCycle = this.form.TelCycle;
            this.form.TelCycle = newVal == 1 ? 1 : (oldCycle == 1 ? 0 : oldCycle);
        }
    },
    methods: {
        addEvent() {
            this.form = {
                telID: 0,
                TelLicence: 0,
                TelSerial: null,
                TelEdition: 0,
                TelExpirationDate: '',
                TelStartDate: '',
                TelEmail: null,
                TelObservation: null,
                SecStatus: 1,
                TelStatus: 1,
                CgeID: null,
                UsrCreateID: null,
                TelCycle: 0,
                TelAcquisition: 0,
                TelQuantityUsers: 1,
                TelPrice: 0,
                TelCurrency: 0,
            };
        },
        saveLicence() {
            if (this.form.TelLicence == null || this.form.TelLicence == 0) {
                this.$fun.alert("Seleccione un tipo de licencia", "info");
                return;
            }
            if (this.form.TelEdition == null || this.form.TelEdition == 0) {
                this.$fun.alert("Seleccione tipo de edicion", "info");
                return;
            }
            if (this.form.TelAcquisition == null || this.form.TelAcquisition == 0) {
                this.$fun.alert("Seleccione tipo de adquisición", "info");
                return;
            }
            if (this.form.TelCycle == null || this.form.TelCycle == 0) {
                this.$fun.alert("Seleccione ciclo de pago", "info");
                return;
            }
            if (this.form.TelAcquisition == 2 && this.form.TelCycle == 1) {
                this.$fun.alert("Seleccione un ciclo de pago diferente", "info");
                return;
            }
            if (this.form.TelQuantityUsers == null || this.form.TelQuantityUsers == 0) {
                this.$fun.alert("Ingrese cantidad de usuarios", "info");
                return;
            }
            if (this.form.TelPrice == null || this.form.TelPrice < 0) {
                this.$fun.alert("Ingrese precio de licencia válido", "info");
                return;
            }
            if (this.form.TelCurrency == null || this.form.TelCurrency == 0) {
                this.$fun.alert("Seleccione moneda de pago", "info");
                return;
            }
            if (this.form.TelStartDate == '') {
                this.$fun.alert("Seleccione una fecha de inicio", "info");
                return;
            }
            if (this.form.TelExpirationDate == '') {
                this.$fun.alert("Seleccione una fecha de expiración", "info");
                return;
            }
            // if (this.form.TelEmail == null) {
            //   this.$fun.alert("Seleccione un correo", "info");
            //   return;
            // }
            const mensaje = this.form.telID == 0 ? "Registrar nueva Licencia" : "Actualizar Licencia";
            this.$fun.alert(`${mensaje}?`, "question").then((res) => {
                if (res.value) {
                    this.save()
                }
            })
        },
        save() {
            this.form.UsrCreateID = this.$fun.getUserID();
            this.form.TelExpirationDate = this.form.TelAcquisition == 1 ? null : this.form.TelExpirationDate;
            console.log(this.form);
            _service.save(this.form, this.$fun.getUserID()).then((response) => {
                this.CgeSerie = '';
                this.form.TicLicenseHistories = null;
                this.filteredEquipments = [];
                this.openDialog = false;

                if (response.status == 200) {
                    this.$refs.scrudLicencias.refresh();
                    const alerta = this.form.telID == 0 ? "Agregado Correctamente" : "Actualizado Correctamente";
                    this.$fun.alert(alerta, "success");
                }
                this.loadDevicesHistory()
            });
        },
        edit(licence) {
            this.form = { ...licence };
        },
        searchCgeEquipment() {
            if (this.CgeSerie == '' || this.CgeSerie == null || this.CgeSerie.length < 3) {
                this.filteredEquipments = [];
                this.form.CgeID = null;
                this.$fun.alert("Ingresar serie válida del equipo", "info");
                return;
            }

            _serviceTicEquipment.findBySerie({ Search: this.CgeSerie }, this.$fun.getUserID()).then((response) => {
                this.filteredEquipments = response.status == 200 ? response.data : [];
            });
        },
        saveAsignacion() {
            if (this.form.CgeID == null) {
                this.$fun.alert("Seleccione un equipo", "info");
                return;
            }

            if ((this.form.DevicesConnected + 1) > this.form.TelQuantityUsers) {
                this.$fun.alert("La cantidad de equipos supera el máximo de usuarios permitidos", "info");
                return;
            }

            this.$fun.alert("Asignar Licencia al equipo seleccionado ?", "question").then((res) => {
                if (res.value) {
                    const values = {
                        TlhID: 0,
                        TelID: this.form.TelID,
                        CgeID: this.form.CgeID,
                        EndDate: null,
                        Status: 1,
                        UsrCreateID: this.$fun.getUserID(),
                    }
                    this.saveOrUpdateHistory(values, () => {
                        this.form.DevicesConnected++;
                    })
                }
            })
        },
        removeAsignacion(history) {
            this.$fun.alert("Quitar licencia del equipo seleccionado ?", "question").then((res) => {
                if (res.value) {
                    const values = {
                        ...history, Status: 0, EndDate: new Date(), UsrCreateID: this.$fun.getUserID()
                    }
                    this.saveOrUpdateHistory(values, () => {
                        this.form.DevicesConnected--;
                    });
                }
            })
        },
        selectEquipment(CgeID) {
            this.form.CgeID = CgeID;
        },
        getEquipmentIcon(type) {
            const icons = {
                'laptop': 'mdi-laptop',
                'desktop': 'mdi-desktop-tower',
                'servidor': 'mdi-server',
                'impresora': 'mdi-printer',
                'monitor': 'mdi-monitor',
                'tablet': 'mdi-tablet'
            }
            return icons[type.toLowerCase()] || 'mdi-devices'
        },
        showDevices(licence) {
            this.CgeSerie = '';
            this.form = { ...licence };
            this.filteredEquipments = [];
            this.loadDevicesHistory(() => this.devicesDialog = true)
        },
        loadDevicesHistory(callback = () => { }) {
            const filters = { TelID: this.form.TelID }
            _service.listDevicesHistory(filters, this.$fun.getUserID()).then((response) => {
                this.itemsDevicesHistory = response.status == 200 ? response.data : [];
                callback()
            });
        },
        saveOrUpdateHistory(history, callback = () => { }) {
            _service.SaveHistoryLicense(history, this.$fun.getUserID()).then((response) => {
                this.CgeSerie = '';
                this.form.TicLicenseHistories = null;
                this.filteredEquipments = [];

                if (response.status == 200) {
                    this.loadDevicesHistory()
                    this.$fun.alert("Licencia asignada al equipo", "success");
                    this.$refs.scrudLicencias.refresh();
                    callback()
                }
            });
        }
    },
};
</script>

<style scoped>
.modern-header {
    background: linear-gradient(135deg, #606060 0%, #525c64 100%);
    padding: 12px;
    color: white;
    box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
}

.header-icon {
    background: rgba(255, 255, 255, 0.2);
    padding: 8px;
    border-radius: 12px;
    backdrop-filter: blur(10px);
}

.header-text,
.header-title {
    flex: 1;
}

.gradient-primary {
    background: linear-gradient(135deg, #a4a4a4 29%, #322d38 100%);
}

.header-content {
    display: flex;
    gap: 8px;
    justify-content: space-between;
    align-items: center;
    width: 100%;
}

.header-left {
    width: 100%;
    display: flex;
    gap: 8px;
    align-items: center;
    flex: 1 1 0%;
}

.header-right {
    display: flex;
    justify-items: center;
    align-items: center !important;
    min-width: 300px;
}

.search-field-header {
    padding: 8px;
    align-items: center !important;
    background-color: rgba(255, 255, 255, 0.15);
    border-radius: 1rem;
    max-width: 250px;
}

.search-field-header>>>.v-input__slot {
    background-color: rgba(255, 255, 255, 0.15) !important;
}

@media (max-width:768px) {
    .header-content {
        flex-direction: column;
    }

    .search-field-header {
        width: 100%;
        max-width: 80%;
    }
}

.equipment-card {
    cursor: pointer;
    transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
    border: 2px solid transparent;
    position: relative;
    overflow: hidden;
}

.equipment-card:hover {
    transform: translateY(-2px);
    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.15) !important;
}

.selected-card {
    border-color: var(--v-primary-base);
    background-color: rgba(var(--v-primary-base), 0.02);
}

.equipment-grid {
    display: grid;
    grid-template-columns: repeat(auto-fill, minmax(180px, 1fr));
    gap: 8px;
}


/* Improve radio button alignment */
.v-input--radio-group__input {
    gap: 0 !important;
}
</style>