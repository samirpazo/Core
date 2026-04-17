<template>
    <div class="" style="max-width: 100%;">
        <v-card class="gradient-primary" flat>
            <v-card-title class="pa-3">
                <div class="header-content">
                    <div class="header-left">
                        <v-avatar size="32" color="white" class="mr-4">
                            <v-icon color="dark" size="24">mdi-truck-check</v-icon>
                        </v-avatar>
                        <div style="flex: 1 1 0%;">
                            <h1 class="text-h4 font-weight-bold white--text mb-1">
                                Proveedores de Transporte
                            </h1>
                            <!-- <p class="text-subtitle1 white--text opacity-80 mb-0">
                                    Gestión y confirmación de recibos de pagos
                                </p> -->
                        </div>
                    </div>
                    <v-text-field v-model="filter.Search" placeholder="Buscar transportistas..."
                        prepend-inner-icon="mdi-magnify" outlined dense hide-details class="search-field-header"
                        clearable dark color="white" @click:clear="filter.Search = ''">
                    </v-text-field>
                    <v-btn class="grey" color="white" dark v-if="close" icon @click="$emit('close')">
                        <v-icon>mdi-close</v-icon>
                    </v-btn>
                </div>
            </v-card-title>
        </v-card>

        <s-crud title="" :filter="filter" noSearch height="400" :config="config" add edit remove
            @rowSelected="rowSelected($event)" @addEvent="cleanFields()" @save="save($event)" ref="crudcarriers">
            <template slot-scope="props">
                <v-card>
                    <v-row class="pa-3">
                        <v-col lg="3" md="6" sm="12" class="s-col-form" cols="12">
                            <s-text v-model="carrier.SpcDocument" type="number" label="RUC"
                                @keyupEnter="searchSunat($event)" :maxlength="11" />
                        </v-col>
                        <v-col lg="5" md="6" sm="12" class="s-col-form" cols="12">
                            <s-text v-model="carrier.SpcCompanyName" label="Razón Social" />
                        </v-col>
                        <v-col lg="4" md="6" sm="12" class="s-col-form" cols="12">
                            <s-text v-model="carrier.SpcDirection" label="Dirección" />
                        </v-col>
                    </v-row>
                </v-card>
            </template>

            <template v-slot:SpcOptions="{ row }">
                <!-- <v-tooltip bottom="">
                    <template v-slot:activator="{ on }">
                        <v-btn v-on="on" x-small color="primary" style="padding-top: 12px;padding-bottom: 12px;"
                            @click="openDialog(row)">
                            <v-icon>mdi-upload</v-icon>
                        </v-btn>
                    </template>
<span>documentos</span>
</v-tooltip> -->

                <div class="pt-1 pb-1"
                    style="display: inline-flex;flex-direction: column;gap: 4px; justify-content: center;align-items: center;">
                    <v-tooltip bottom="">
                        <template v-slot:activator="{ on }">
                            <v-btn v-on="on" x-small color="primary" style="padding-top: 12px;padding-bottom: 12px;"
                                @click="openDialog(row)">
                                <v-icon>mdi-upload</v-icon>
                            </v-btn>
                        </template>
                        <span>documentos</span>
                    </v-tooltip>
                    <div class="d-flex align-center" style="width: 100px;">
                        <v-progress-linear :value="getProgreso(row)" height="10" :color="getColor(getProgreso(row))"
                            rounded class="white--text text-center">
                            <template v-slot:default>
                                <strong style="font-size: 9px;">{{ getProgreso(row) }}%</strong>
                            </template>
                        </v-progress-linear>
                    </div>
                </div>
            </template>
        </s-crud>

        <!-- Modal de carga de archivos -->
        <SpcDocuments v-if="carrier.SpcID > 0" :SpcID.sync="carrier.SpcID" :dialogFiles.sync="dialogFiles">
        </SpcDocuments>

        <!-- <SpcDocumentsTransport v-if="carrier.SpcID > 0" :SpcID.sync="carrier.SpcID" :dialogFiles.sync="dialogFiles"
            :typeFiles="typeFiles">
        </SpcDocumentsTransport> -->

    </div>
</template>

<script>
import _SpcCarrierService from "@/services/SupplyChain/Transport/SpcCarrierService.js";
import _sSunarp from "@/services/General/SearchSunarp.js";
import _sDefinition from "@/services/General/DefinitionService.js";
import SpcDocuments from "./SpcDocuments.vue";
import SpcDocumentsTransport from "./SpcDocumentsTransport.vue";

export default {
    components: { SpcDocuments, SpcDocumentsTransport },
    props: {
        close: {
            type: Boolean,
            default: false
        }
    },
    data: () => ({
        filter: {
            Search: ''
        },
        dialogFiles: false,
        selected: [],
        config: {
            model: {
                SpcID: "ID",
                SpcDocument: "string",
                SpcCompanyName: "string",
                SpcCommercialName: "string",
                SpcDirection: "string",
                SecCreate: "date",
                SpcOptions: ""
            },
            service: _SpcCarrierService,
            headers: [
                { text: "ID", value: "SpcID", width: 40, align: "center" },
                { text: "Documentación", value: "SpcOptions", align: 'center' },
                { text: "RUC", value: "SpcDocument", align: "center" },
                { text: "Razón Social", value: "SpcCompanyName" },
                { text: "Dirección", value: "SpcDirection" },
                { text: "Registro", value: "SecCreate" },
            ],
        },
        carrier: {
            SpcID: 0,
            SpcDocument: '',
            SpcCompanyName: '',
            SpcCommercialName: '',
            SpcDirection: '',
            SecStatus: 1,
            UsrCreateID: 0,
        },
        typeFiles: [],
    }),
    methods: {
        searchSunat(value) {
            if (value == "" || value.length !== 11) {
                this.$fun.alert("Ingrese un documento válido", "warning");
                return;
            }

            _sSunarp.Search(value, this.$fun.getUserID()).then(resp => {
                if (resp.status == 200) {
                    this.carrier.SpcCompanyName = resp.data.SunName;
                    this.carrier.SpcDirection = resp.data.SunAddress;
                }
            })

        },
        rowSelected(item) {
            if (item && item.length > 0) {
                this.selected = item;
                this.carrier = { ...item[0] }
            }
        },
        save() {

            if (this.carrier.SpcDocument == "" || this.carrier.SpcDocument.length !== 11) {
                this.$fun.alert("Ingrese un documento válido", "warning");
                return;
            }
            if (this.carrier.SpcCompanyName == "") {
                this.$fun.alert("Ingrese razón social", "warning");
                return;
            }

            this.carrier.UsrCreateID = this.$fun.getUserID()
            _SpcCarrierService.save(this.carrier, this.$fun.getUserID()).then(result => {
                if (result.status == 200) {
                    this.$fun.alert("Registrado correctamente", "success");
                    this.$emit('refresh', result.data);
                    this.$refs.crudcarriers.refresh();
                    this.cleanFields();
                }
            })
        },

        cleanFields() {
            this.carrier = {
                SpcID: 0,
                SpcDocument: '',
                SpcCompanyName: '',
                SpcCommercialName: '',
                SpcDirection: '',
                SecStatus: 1,
                UsrCreateID: 0,
            }
        },

        getProgreso(item) {
            if (!item.CountDocuments) return 0;
            return Math.round((item.CountDocuments / this.typeFiles.length) * 100);
        },

        getColor(porcentaje) {
            if (porcentaje < 10) return "grey";
            if (porcentaje < 30) return "red";
            if (porcentaje <= 50) return "orange";
            if (porcentaje <= 70) return "yellow";
            if (porcentaje <= 90) return "primary";
            return "success";
        },

        async openDialog(data) {
            this.carrier = { ...data }
            this.dialogFiles = true;
        },

        async setTypeFiles() {
            const response = await _sDefinition.definitiongroup(1596, 0, this.$fun.getUserID());
            if (response.status == 200) {
                this.typeFiles = response.data.map((x, index) => ({
                    item: index + 1,
                    SpcdID: 0,
                    SpcID: 0,
                    SpcType: x.DedValue,
                    SpcTypeName: x.DedDescription,
                    SpcFilename: null,
                    attach: null,
                    SpcOthers: false,
                    SpcStartDate: null,
                    SpcExpireDate: null
                }))
                // console.log(this.typeFiles);
            }
        }
    },

    watch: {
        dialogFiles(value) {
            if (!value) {
                this.$refs.crudcarriers.refresh();
            }
        }
    },
    mounted() {
        this.setTypeFiles();
    }
};
</script>

<style scoped>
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
</style>
