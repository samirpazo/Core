<template lang="">
    <div>
        <v-dialog v-model="dialogAdd" persistent max-width="800">
            <v-card>
                <v-card-title class="headline">Confirmar Registro de Entregas</v-card-title>
                <v-card-text>
                    <v-data-table
                        :headers="headersAdd"
                        :items="items"
                        hide-default-footer
                        dense
                        class="elevation-1"
                    >
                        <template v-slot:item.U_SYP_FGUIA="{ item }">
                            {{ $fun.formatDateView(item.U_SYP_FGUIA) }}
                        </template>
                    </v-data-table>
                    <div class="mt-4">¿Estás seguro de registrar las entregas seleccionadas?</div>
                </v-card-text>
                <v-card-actions>
                    <v-spacer></v-spacer>
                    <v-btn color="grey darken-1" text @click="dialogAdd = false">Cancelar</v-btn>
                    <v-btn color="primary" @click="confirmAdd">Confirmar Registro</v-btn>
                </v-card-actions>
            </v-card>
        </v-dialog>

        <!-- Nuevo Modal de Registro por Lotes Agrupado por Cliente -->
        <v-dialog v-model="dialogRegister" persistent max-width="1000">
            <v-card>
                <v-card-title class="headline">Confirmar Envío para revisión de calidad</v-card-title>
                <v-card-text style="max-height: 70vh; overflow-y: auto;">
                    <div v-for="(group, gIndex) in itemsGrouped" :key="gIndex" class="mb-6 elevation-2 pa-2 rounded">
                        <v-toolbar flat dense color="grey lighten-4">
                            <v-toolbar-title class="subtitle-1 font-weight-bold">{{ group.CardName }} ({{ group.CardCode }})</v-toolbar-title>
                            <v-spacer></v-spacer>
                            <span class="mr-4"><strong>Items:</strong> {{ group.items.length }}</span>
                            <v-btn icon color="error" small @click="removeGroup(gIndex)">
                                <v-icon small>mdi-delete-sweep</v-icon>
                            </v-btn>
                        </v-toolbar>
                        <v-data-table
                            :headers="headersRegister"
                            :items="group.items"
                            hide-default-footer
                            dense
                            disable-pagination
                        >
                            <template v-slot:item.U_SYP_FGUIA="{ item }">
                                {{ $fun.formatDateView(item.U_SYP_FGUIA) }}
                            </template>
                            <template v-slot:item.actions="{ item, index }">
                                <v-btn icon color="error" x-small @click="removeItemFromGroup(gIndex, index)">
                                    <v-icon x-small>mdi-delete</v-icon>
                                </v-btn>
                            </template>
                        </v-data-table>
                    </div>
                </v-card-text>
                <v-card-actions>
                    <v-spacer></v-spacer>
                    <v-btn color="grey darken-1" text @click="dialogRegister = false">Cancelar</v-btn>
                    <v-btn color="primary" @click="confirmBatchRegister">Procesar Todos los registros</v-btn>
                </v-card-actions>
            </v-card>
        </v-dialog>
        <v-card>
            <v-tabs v-model="filter.Exist" color="primary" grow>
                <v-tab :value="0">Por Registrar</v-tab>
                <v-tab :value="1">Registrados</v-tab>
            </v-tabs>
            <v-divider></v-divider>
            <s-crud
                v-show="filter.Exist === 0"
                :config="config"
                title="Pendientes por Registrar"
                :filter="filter"
                search-input
                add
                @add="addFunction(items)"
                :single-row="false"
                ref="scrudStatement"
                addNoFunction
                clickRowNoSelect
                @rowSelected="rowSelected($event)"
                :rowDefault="false"
            >
                <template v-slot:filter>
                    <v-container>
                        <v-row style="margin-bottom: 5px;">
                            <v-col>
                                <s-select
                                    label="Año"
                                    :items="years"
                                    outlined
                                    hide-details
                                    dense
                                    v-model="filter.Year"
                                ></s-select>
                            </v-col>
                            <v-col>
                                <s-periods
                                    label="Periodo Mensual"
                                    :type="2"
                                    v-model="filter.Period"
                                    :year="filter.Year"
                                    return-object
                                ></s-periods>
                            </v-col>
                            <v-col>
                                <s-date
                                    v-model="filter.DateBegin"
                                    label="Fecha Desde"
                                    clearable
                                ></s-date>
                            </v-col>
                            <v-col>
                                <s-date
                                    v-model="filter.DateEnd"
                                    label="Fecha Hasta"
                                    clearable
                                ></s-date>
                            </v-col>
                        </v-row>
                    </v-container>
                </template>
            </s-crud>

            <s-crud
                v-show="filter.Exist === 1"
                :config="configRegister"
                title="Entregas Registradas"
                :filter="filter"
                search-input
                ref="scrudStatementRegister"
                clickRowNoSelect
                :rowDefault="false"
                :single-row="filter.Send === 1"
                @rowSelected="rowSelected($event)"
                addNoFunction
                :add="filter.Send === 0"
                @add="addFunctionRegister(items)"
                :group-by="filter.Send === 1 ? 'StrID' : null"
            >
                <template v-slot:group.header="{ group, items, isOpen, toggle, headers }">
                    <td :colspan="headers.length" class="text-start pr-4" style="background-color: #f5f5f5;">
                        <div class="d-flex align-center" style="width: 100%;">
                            <v-btn icon @click="toggle" x-small class="mr-2">
                                <v-icon>{{ isOpen ? 'mdi-minus' : 'mdi-plus' }}</v-icon>
                            </v-btn>
                            <span class="font-weight-bold">ID Lote: {{ group }}</span>
                            <span class="ml-4 grey--text text--darken-3 font-weight-medium">| Cliente: {{ items[0].CardName }}</span>
                            <span class="ml-4 grey--text text--darken-3 font-weight-medium" v-if="items[0].StrDate">| Fecha Reg: {{ $fun.formatDateView(items[0].StrDate) }}</span>
                            
                            <v-spacer></v-spacer>

                            <v-btn 
                                v-if="items[0].StrID && items[0].NtpID"
                                small 
                                color="info" 
                                depressed
                                @click.stop="openDetailByItem(items[0])"
                            >
                                <v-icon left small>mdi-file-pdf-box</v-icon>
                                Ver Declaración (PDF)
                            </v-btn>
                        </div>
                    </td>
                </template>

                <template v-slot:item.action_goods="{ item }">
                    <v-tooltip bottom>
                        <template v-slot:activator="{ on, attrs }">
                            <v-btn 
                                v-if="item.StrID && item.NtpID"
                                icon 
                                small 
                                color="success" 
                                v-bind="attrs"
                                v-on="on"
                                @click.stop="openGoodsByItem(item)"
                            >
                                <v-icon small>mdi-file-pdf-box</v-icon>
                            </v-btn>
                        </template>
                        <span>Ver Información Alimentaria (PDF)</span>
                    </v-tooltip>

                    <v-tooltip bottom>
                        <template v-slot:activator="{ on, attrs }">
                            <v-btn 
                                v-if="item.StrID && item.NtpID"
                                icon 
                                small 
                                color="warning" 
                                v-bind="attrs"
                                v-on="on"
                                @click.stop="openDeclarationByItem(item)"
                            >
                                <v-icon small>mdi-file-certificate</v-icon>
                            </v-btn>
                        </template>
                        <span>Ver Declaración Jurada (PDF)</span>
                    </v-tooltip>
                </template>
                <template v-slot:filter>
                    <v-container>
                        <v-row style="margin-bottom: 5px;">
                            <v-col>
                                <s-select
                                    label="Año"
                                    :items="years"
                                    outlined
                                    hide-details
                                    dense
                                    v-model="filter.Year"
                                ></s-select>
                            </v-col>
                            <v-col>
                                <s-periods
                                    label="Periodo Mensual"
                                    :type="2"
                                    v-model="filter.Period"
                                    :year="filter.Year"
                                    return-object
                                ></s-periods>
                            </v-col>
                            <v-col>
                                <s-date
                                    v-model="filter.DateBegin"
                                    label="Fecha Desde"
                                    clearable
                                ></s-date>
                            </v-col>
                            <v-col>
                                <s-date
                                    v-model="filter.DateEnd"
                                    label="Fecha Hasta"
                                    clearable
                                ></s-date>
                            </v-col>
                            <v-col cols="auto" class="d-flex align-center">
                                <s-switch
                                    v-model="filter.Send"
                                    label="Enviado a Calidad"
                                    :true-value="1"
                                    :false-value="0"
                                />
                            </v-col>
                        </v-row>
                    </v-container>
                </template>
            </s-crud>
        </v-card>

        <!-- Detalle del Lote (Vista PDF) -->
        <v-dialog v-model="dialogDetail" max-width="1000" persistent>
             <p-d-f-additives-declaration 
                v-if="dialogDetail && selectedBatch"
                :data="selectedBatch" 
                hideOptions
                @close="dialogDetail = false"
            />
        </v-dialog>

        <!-- Detalle de Información Alimentaria (Vista PDF) -->
        <v-dialog v-model="dialogGoods" max-width="1000" persistent>
             <p-d-f-goods 
                v-if="dialogGoods && selectedGoods"
                :data="selectedGoods" 
                @close="dialogGoods = false"
            />
        </v-dialog>

        <!-- Declaración Jurada (Vista PDF) -->
        <v-dialog v-model="dialogDeclaration" max-width="1000" persistent>
             <p-d-f-declaration 
                v-if="dialogDeclaration && selectedDeclaration"
                :data="selectedDeclaration" 
                @close="dialogDeclaration = false"
            />
        </v-dialog>
    </div>

</template>

<script>

import StatementService from "../../../services/Sale/StatementService";
import StatementRegisterService from "../../../services/Sale/StatementRegisterService";
import sToolbarPerson from "@/components/Utils/Person/sToolbarPerson";
import PDFAdditivesDeclaration from './PDFAdditivesDeclaration.vue';
import PDFDeclaration from "./PDFDeclaration.vue";
import PDFGoods from "./PDFGoods.vue";

export default {
    components: {
        sToolbarPerson,
        PDFAdditivesDeclaration,
        PDFDeclaration,
        PDFGoods
    },
    data() {
        return {
            filter: {
                Year: null,
                Period: {},
                DateBegin: null,
                DateEnd: null,
                Exist: 0,
                Send: 0,
                ExistC: 0
            },
            dialogAdd: false,
            dialogRegister: false,
            dialogDetail: false,
            dialogGoods: false,
            dialogDeclaration: false,
            loadingDetail: false,
            selectedBatch: null,
            selectedGoods: null,
            selectedDeclaration: null,
            years: [],
            items: [],
            itemsGrouped: [],
            headersAdd: [
                { text: "Fecha de Guia", value: "U_SYP_FGUIA" },
                { text: "Contenedor", value: "U_SYP_CONTENEDOR" },
                { text: "Cliente", value: "CardName" },
                { text: "Nave", value: "U_SYP_NAVE" },
                { text: "Viaje", value: "U_SYP_VIAJE" },
            ],
            headersRegister: [
                { text: "Fecha de Guia", value: "U_SYP_FGUIA" },
                { text: "Contenedor", value: "U_SYP_CONTENEDOR" },
                { text: "Nave", value: "U_SYP_NAVE" },
                { text: "Viaje", value: "U_SYP_VIAJE" },
                { text: "Acción", value: "actions", sortable: false, width: "100px" },
            ],
            config: {
                service: StatementService,
                model: {
                    DocEntry: "ID",
                    U_SYP_FGUIA: "date"
                },
                headers: [
                    { text: "Fecha de Guia", value: "U_SYP_FGUIA" },
                    { text: "Contenedor", value: "U_SYP_CONTENEDOR" },
                    { text: "Cliente", value: "CardName" },
                    { text: "Nave", value: "U_SYP_NAVE" },
                    { text: "Viaje", value: "U_SYP_VIAJE" },
                ]
            },
            configRegister: {
                service: StatementRegisterService,
                model: {
                    DocEntry: "ID",
                    U_SYP_FGUIA: "date"
                },
                headers: [
                    { text: "ID Lote", value: "StrID" },
                    { text: "Fecha de Guia", value: "U_SYP_FGUIA" },
                    { text: "Contenedor", value: "U_SYP_CONTENEDOR" },
                    { text: "Cliente", value: "CardName" },
                    { text: "Nave", value: "U_SYP_NAVE" },
                    { text: "Viaje", value: "U_SYP_VIAJE" },
                    { text: "PDF", value: "action_goods", sortable: false, width: "50px" },
                ]
            }
        }
    },
    created() {
        this.years = this.$fun.getTop5LastYears();
        this.filter.Year = this.$moment().year();
    },
    methods: {
        addFunction(items){
            if(!items || items.length === 0) {
                this.$fun.alert('Seleccione al menos un registro', 'warning');
                return;
            }
            this.dialogAdd = true;
        },
        addFunctionRegister(items){
            if(!items || items.length === 0) {
                this.$fun.alert('Seleccione al menos un registro', 'warning');
                return;
            }
            
            // Agrupar por CardCode
            const grouped = items.reduce((acc, item) => {
                const key = item.CardCode;
                if (!acc[key]) {
                    acc[key] = {
                        CardCode: item.CardCode,
                        CardName: item.CardName,
                        items: []
                    };
                }
                acc[key].items.push(item);
                return acc;
            }, {});

            this.itemsGrouped = Object.values(grouped);
            this.dialogRegister = true;
        },
        removeItemFromGroup(gIndex, iIndex) {
            this.itemsGrouped[gIndex].items.splice(iIndex, 1);
            if (this.itemsGrouped[gIndex].items.length === 0) {
                this.removeGroup(gIndex);
            }
        },
        removeGroup(gIndex) {
            this.itemsGrouped.splice(gIndex, 1);
            if (this.itemsGrouped.length === 0) {
                this.dialogRegister = false;
            }
        },
        async confirmBatchRegister() {
            try {
                if (this.itemsGrouped.length === 0) return;

                for (let group of this.itemsGrouped) {
                    let registro = {
                        StrID: 0,
                        StrDescription: null,
                        StrSignature: null,
                        StrName: null,
                        StrDate: null,
                        NtpID: null,
                        SecStatus: 1,
                        UsrCreateID: this.$fun.getUserID(),
                        UsrUpdateID: 0,
                        itemsDetail: group.items.map(x => {
                            return {
                                ...x,
                                UsrCreateID: this.$fun.getUserID(),
                                UsrUpdateID: this.$fun.getUserID()
                            }
                        })
                    };
                    await StatementRegisterService.save(registro, this.$fun.getUserID());
                }

                this.$fun.alert('Procesamiento por lotes completado correctamente', 'success');
                this.dialogRegister = false;
                this.$refs.scrudStatementRegister.refresh();
                this.items = [];
            } catch (error) {
                this.$fun.alert('Error durante el procesamiento por lotes', 'error');
            }
        },
        async confirmAdd(){
            try{
                if(!this.items || this.items.length === 0) return;
                
                for (let item of this.items){
                    item.UsrCreateID = this.$fun.getUserID()
                    item.UsrUpdateID = this.$fun.getUserID()
                    await StatementService.save(item, this.$fun.getUserID())
                }

                this.$fun.alert('Se han registrado las entregas de mercancia correctamente', 'success');
            }catch(error){
                this.$fun.alert('Error al registrar las entregas de mercancia', 'error');
            }

            this.dialogAdd = false;
            this.$refs.scrudStatement.refresh();
            this.$refs.scrudStatementRegister.refresh();
            this.items = [];
        },
        rowSelected(event){
            if(!event)return;

            this.items = event;
        },
        async openDetailByItem(item) {
            if (!item) return;
            
            this.loadingDetail = true;
            this.dialogDetail = true;

            try {
                const response = await StatementRegisterService.list(item.StrID, this.$fun.getUserID());
                if (response.status === 200) {
                    this.selectedBatch = response.data;
                }
            } catch (error) {
                this.$fun.alert("Error al cargar el detalle del lote", "error");
                this.dialogDetail = false;
            } finally {
                this.loadingDetail = false;
            }
        },
        async openGoodsByItem(item) {
            if (!item) return;
            
            this.loadingDetail = true;
            this.dialogGoods = true;

            try {
                const response = await StatementRegisterService.list(item.StrID, this.$fun.getUserID());
                if (response.status === 200) {
                    const batch = response.data;
                    this.selectedGoods = {
                        frontera: 'ALGECIRAS',
                        solicitudNum: item.U_SYP_BOOKING,
                        empresa: 'SUNSHINE EXPORT SAC',
                        domicilio: 'CAR.TAMBOGRANDE-LAS LOMAS KM. 1077 (CAR. TAMBOGRANDE-LAS LOMAS KM 1077+179M) PIURA - PIURA - TAMBO GRANDE_',
                        nif: '20329725431',
                        personaResponsable: 'AMERICO LUNA VALDEIGLESIAS',
                        denominacionComercial: 'Mango Fresco',
                        denominacionComercialEN: 'Fresh Mangoes',
                        descripcionAlimento: 'Mango Fresco, variedad Kent',
                        descripcionAlimentoEN: 'Fresh Mangoes, variety Kent',
                        nombreCientifico: 'Mangífera Indica L',
                        StrAdditives: batch.StrAdditives || 0,
                        StrDescription: batch.StrDescription || "Are coated with a polyethylene wax (E 914) branded ECOWAX EXPORT MG.",
                        aditivos: { noContiene: batch.StrAdditives !== 1, contiene: batch.StrAdditives === 1 },
                        aromas: { noContiene: true, contiene: false },
                        enzimas: { noContiene: true, contiene: false },
                        ogms: { noContiene: true, contiene: false },
                        fecha: this.$fun.formatDateView(batch.StrDate),
                        itemsDetail: batch.itemsDetail || []
                    };
                }
            } catch (error) {
                this.$fun.alert("Error al cargar la información alimentaria", "error");
                this.dialogGoods = false;
            } finally {
                this.loadingDetail = false;
            }
        },
        async openDeclarationByItem(item) {
            if (!item) return;
            
            this.loadingDetail = true;
            this.dialogDeclaration = true;

            try {
                const response = await StatementRegisterService.list(item.StrID, this.$fun.getUserID());
                if (response.status === 200) {
                    const batch = response.data;
                    this.selectedDeclaration = {
                        declaracionNumero: `${batch.StrID}-${this.$moment().year()}/AC-TAMBOGRANDE`,
                        fecha: this.$moment(batch.StrDate).locale('es').format('D [de] MMMM [de] YYYY'),
                        atencion: item.CardName,
                        invoiceNumber: item.NumAtCard,
                        ruc: '20329725431',
                        domicilio: 'Car. Tambogrande-Las Lomas Km. 1077+179m, Tambogrande-Piura',
                        representanteCargo: 'Jefe Aseguramiento de la Calidad',
                        representanteNombre: 'Rocco Cifelli',
                        representanteCE: '000640614',
                        fechaFactura: this.$fun.formatDateView(item.U_SYP_FGUIA),
                        plasticosKg: Number(item.U_SYP_PNETO || 0).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }),
                        firmaBase64: batch.StrSignature,
                    };
                }
            } catch (error) {
                this.$fun.alert("Error al cargar la declaración jurada", "error");
                this.dialogDeclaration = false;
            } finally {
                this.loadingDetail = false;
            }
        }
    },
    watch: {
        'filter.Period'(newVal) {
            if (newVal) {
                this.filter.DateBegin = newVal.PdsDateBegin || this.$fun.getDate();
                this.filter.DateEnd = newVal.PdsDateEnd || this.$fun.getDate();
            } else {
                this.filter.DateBegin = this.$fun.getDate();
                this.filter.DateEnd = this.$fun.getDate();
            }
        },
        'filter.Year'() {
            this.filter.Period = {};
        },
        'filter.Exist'(newVal){
            this.items = [];
        }
    }
}

</script>