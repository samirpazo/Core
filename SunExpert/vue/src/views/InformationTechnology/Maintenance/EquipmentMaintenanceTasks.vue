<template>
    <div>
        <v-container>
            <v-row>
                <v-col lg="12" class="pt-2 pb-1">
                    <s-crud title="Mantenimientos TI" height="450px" searchInput :config="config"
                        :filter="filterEquipmentMaintenance" no-full :showGroupBy="false" :rowDefault="false"
                        @doubleClick="openModalMainScrud($event)" ref="scrudMainMaintenance">

                        <!-- Props -->
                        <template scope="props">
                            <v-row justify="center"
                                style="padding: 15px; justify-content: center; align-items: center;">

                            </v-row>
                        </template>

                        <!-- Filter -->
                        <template v-slot:filter>
                            <v-container>
                                <v-row justify="center" class="s-col-form">
                                    <v-col lg="3">
                                        <s-date label="Fecha Inicio" clearable
                                            v-model="filterEquipmentMaintenance.DateStart"></s-date>
                                    </v-col>
                                    <v-col lg="3">
                                        <s-date label="Fecha Fin" clearable
                                            v-model="filterEquipmentMaintenance.DateEnd"></s-date>
                                    </v-col>
                                    <v-col lg="3">
                                        <s-select-definition label="Estado Mantenimiento" :def="1629"
                                            v-model="filterEquipmentMaintenance.StatusMaintenance" clearable />
                                    </v-col>
                                </v-row>
                            </v-container>
                        </template>

                        <!-- Columnas personalizadas -->
                        <template v-slot:NameStatusMaintenanceByEquipment="{ row }">
                            <v-chip style="margin:0px" x-small dark
                                :color="row.ReleasedByManager ? '#4C8D50' : getColorStatusMaintenance(getVisualStatus(row)).color">
                                {{ row.ReleasedByManager ? 'EQUIPO LIBERADO' :
                                    getColorStatusMaintenance(getVisualStatus(row)).text }}
                            </v-chip>
                        </template>
                        <template v-slot:actionsMainScrud="{ row }">
                            <div style="display: flex; gap: 8px; padding: 6px">
                                <!-- PENDIENTE -->
                                <v-tooltip bottom v-if="[1, 7].includes(getLogicStatus(row))">
                                    <template v-slot:activator="{ on }">
                                        <v-btn v-on="on" x-small color="success" @click="updateStatus(row, 2)">
                                            <v-icon>mdi-play-circle</v-icon>
                                        </v-btn>
                                    </template>
                                    <span>Iniciar mantenimiento</span>
                                </v-tooltip>

                                <!-- EN PROCESO / FINALIZADO -->
                                <v-tooltip bottom v-else-if="[2, 3].includes(getLogicStatus(row))">
                                    <template v-slot:activator="{ on }">
                                        <v-btn v-on="on" x-small color="dark" @click="openModalMainScrud(row)">
                                            <v-icon>mdi-eye</v-icon>
                                        </v-btn>
                                    </template>
                                    <span>{{ getLogicStatus(row) === 2 ? 'Continuar mantenimiento' : 'Ver detalle'
                                    }}</span>
                                </v-tooltip>

                                <!-- VENCIDO -->
                                <v-tooltip bottom v-else-if="getLogicStatus(row) === 4">
                                    <template v-slot:activator="{ on }">
                                        <v-btn v-on="on" x-small color="error" disabled>
                                            <v-icon>mdi-lock</v-icon>
                                        </v-btn>
                                    </template>
                                    <span>Mantenimiento vencido</span>
                                </v-tooltip>

                                <!-- VER REPORTE -->
                                <v-tooltip bottom v-if="canViewGeneratedReport(row)">
                                    <template v-slot:activator="{ on }">
                                        <v-btn v-on="on" x-small color="primary" @click="openReportModal(row)">
                                            <v-icon>mdi-file-document-outline</v-icon>
                                        </v-btn>
                                    </template>
                                    <span>Ver reporte</span>
                                </v-tooltip>

                                <!-- SOLICITAR REPROGRAMACIÓN DE MANTENIMIENTO -->
                                <v-tooltip bottom v-if="canShowReprogramButton(row)">
                                    <template v-slot:activator="{ on }">
                                        <v-btn v-on="on" x-small
                                            :color="getRowStatus(row) === 5 ? 'primary' : 'warning'"
                                            @click="openModalReprogram(row)">
                                            <v-icon>
                                                {{ getRowStatus(row) === 5 ? 'mdi-pencil' : 'mdi-calendar-refresh' }}
                                            </v-icon>
                                        </v-btn>
                                    </template>
                                    <span>
                                        {{ getRowStatus(row) === 5
                                            ? 'Actualizar reprogramación'
                                            : 'Solicitar reprogramación'
                                        }}
                                    </span>
                                </v-tooltip>
                            </div>
                        </template>
                    </s-crud>

                    <!-- Modal: Firma -->
                    <v-dialog v-model="modalSignature" v-if="modalSignature" max-width="800px" persistent>
                        <v-card>
                            <s-toolbar :label="activeSignatureLabel || 'Firma'" dark color="#8e8f91" close
                                @close="closeSignatureModal"></s-toolbar>

                            <v-container>
                                <v-row>
                                    <v-col>
                                        <s-signature-pad ref="signaturePadReport" style="height: 400px;"
                                            @save-signature="handleSignatureSave" />
                                    </v-col>
                                </v-row>
                            </v-container>
                        </v-card>
                    </v-dialog>

                    <!-- Modal: Ver Detalles del mantenimiento seleccionado -->
                    <v-dialog persistent v-model="modalDetailsMaintenance">
                        <!-- HEADER -->
                        <v-toolbar color="primary" dark style="position: sticky; top: 0; z-index: 1;">
                            <v-toolbar-title>DETALLES DEL MANTENIMIENTO</v-toolbar-title>
                            <v-spacer></v-spacer>
                            <v-chip :color="getColorStatusMaintenance(getVisualStatus(equipmentSelected)).color" dark>
                                {{ getColorStatusMaintenance(getVisualStatus(equipmentSelected)).text }}
                            </v-chip>
                            <v-btn icon @click="closeMaintenanceModal">
                                <v-icon>mdi-close</v-icon>
                            </v-btn>
                        </v-toolbar>

                        <v-card style="padding: 15px; text-align: center;">
                            <div class="d-flex justify-end mb-3">
                                <v-chip small :color="reportMode === 'view' ? 'success' : 'warning'" dark>
                                    {{ reportMode === 'view' ? 'REPORTE GENERADO' : 'MODO EDICIÓN' }}
                                </v-chip>
                            </div>
                            <!-- DETALLE -->
                            <v-card style="padding: 10px;">
                                <div class="mb-3 header-actions d-flex align-center justify-space-between"
                                    style="background-color: #666666; color: #FFF; padding: 10px;">
                                    <span>INFORMACIÓN DEL EQUIPO</span>
                                    <div>
                                        <v-btn v-if="isEditableMaintenance()" color="success" class="mr-2"
                                            @click="updateInfoEquipment(equipmentSelected)">
                                            Actualizar Datos del Equipo
                                        </v-btn>
                                        <v-btn v-if="!showComponents" color="info" @click="() => showComponents = true">
                                            Mostrar Componentes
                                        </v-btn>
                                        <v-btn v-if="showComponents" color="info" @click="() => showComponents = false">
                                            Ocultar Componentes
                                        </v-btn>
                                    </div>
                                </div>
                                <v-row cols="12" style="padding: 7px;">
                                    <v-col cols="12" class="s-col-form" md="3">
                                        <s-select-definition :def="1530" label="Equipo" disabled
                                            v-model="EditInfo.TypeEquipmentMaintenance" searchable />
                                    </v-col>
                                    <v-col cols="12" class="s-col-form" md="3">
                                        <s-select-definition :def="1531" label="Tipo Asignación" disabled
                                            v-model="EditInfo.CgeTypeAssigns" />
                                    </v-col>
                                    <v-col cols="12" class="s-col-form" md="3">
                                        <s-select-definition :def="1533" label="Marca" :disabled="inputDisabled()"
                                            v-model="EditInfo.CgeBrand" searchable />
                                    </v-col>
                                    <v-col cols="12" class="s-col-form" md="3">
                                        <s-select-definition :def="1540" label="Modelo" :disabled="inputDisabled()"
                                            v-model="EditInfo.CgeModel" :searchable="true" />
                                    </v-col>
                                </v-row>
                                <v-row cols="12" style="padding: 7px;">
                                    <v-col cols="12" class="s-col-form" md="3">
                                        <s-text disabled label="Serie" v-model="EditInfo.CgeSerie" />
                                    </v-col>
                                    <v-col cols="12" class="s-col-form" md="3">
                                        <s-date label="Fecha Adquisición" :disabled="inputDisabled()"
                                            v-model="EditInfo.CgeDate" />
                                    </v-col>
                                    <v-col cols="12" class="s-col-form" md="3">
                                        <s-select-definition :def="1583" label="Tipo Tenencia"
                                            :disabled="inputDisabled()" v-model="EditInfo.CgeTypeTenure" />
                                    </v-col>
                                    <v-col cols="12" class="s-col-form" md="3">
                                        <s-text label="Hostname" v-model="EditInfo.CgeHostname"
                                            :disabled="inputDisabled()" />
                                    </v-col>
                                </v-row>
                                <v-row cols="12" style="padding: 7px;">
                                    <v-col cols="12" class="s-col-form" md="3">
                                        <s-text label="AnyDesk" ref="CgeAnydesk" v-model="EditInfo.CgeAnydesk"
                                            :disabled="inputDisabled()" typeText="number" type="text" />
                                    </v-col>
                                    <v-col cols="12" class="s-col-form" md="2">
                                        <v-switch label="Asignable" v-model="EditInfo.CgeAssigns" dense hide-details
                                            :disabled="inputDisabled()" />
                                    </v-col>
                                </v-row>
                            </v-card>

                            <v-divider class="my-4 mt-5" v-if="showComponents"></v-divider>

                            <v-card style="padding: 15px;" v-if="showComponents">
                                <!-- CARACTERÍSTICAS Y ACCESORIOS -->
                                <v-row>
                                    <v-col cols="12" md="6">
                                        <s-crud :config="configCharacteristics" title="CARACTERÍSTICAS"
                                            :filter="filterCharacteristicsOrAccessory" :add="isEditableMaintenance()"
                                            :edit="isEditableMaintenance()" :remove="isEditableMaintenance()"
                                            searchInput @save="saveCharacteristics($event)" ref="scrudCharacteristics"
                                            colorToolbar="#666666">
                                            <template v-slot="props">
                                                <v-container>
                                                    <v-row>
                                                        <v-col cols="12" class="s-col-form" md="6">
                                                            <s-select-definition :def="1532" :dgr="CgeIDGroup"
                                                                label="Nombre" v-model="props.item.EctCharacteristics"
                                                                :add="$fun.isAdmin()" />
                                                        </v-col>
                                                        <v-col cols="12" class="s-col-form" md="6">
                                                            <s-text label="Valor"
                                                                v-model="props.item.EctValueCharacteristics" />
                                                        </v-col>
                                                        <v-col cols="12" class="s-col-form" md="12">
                                                            <s-date v-model="props.item.EctDate"
                                                                label="Fecha Adquisición" />
                                                        </v-col>
                                                    </v-row>
                                                </v-container>
                                            </template>
                                        </s-crud>
                                    </v-col>
                                    <v-col cols="12" md="6">
                                        <v-card class="rounded-xl">
                                            <div class="modern-header">
                                                <div class="header-content">
                                                    <div class="header-left">
                                                        <h2 class="header-title" style="font-size: 12px">
                                                            ACCESORIOS VINCULADOS
                                                        </h2>
                                                    </div>
                                                    <div class="header-actions">
                                                        <v-btn v-if="isEditableMaintenance()" color="primary" fab small
                                                            class="" @click="showAddAccessory = true, EayID = null">
                                                            <v-icon color="white" size="2px">mdi-plus</v-icon>
                                                        </v-btn>
                                                    </div>
                                                </div>
                                            </div>

                                            <v-col cols="12" md="8" v-if="showAddAccessory">
                                                <div class="d-flex align-end justify-end">
                                                    <div class="flex-grow-1 mr-2">
                                                        <s-select :clearable="true" :autocomplete="true"
                                                            label="Accesorios disponibles"
                                                            :items="itemsAccesoryAvailables"
                                                            item-text="EayAccessoryFullName" item-value="EayID"
                                                            placeholder="Seleccionar Accesorio" :slotTmp="true"
                                                            v-model="EayID" id="EayID" ref="EayID">
                                                            <template #item="{ item }">
                                                                <div
                                                                    style="display:flex; flex-direction:column;width: 100%;">
                                                                    <div
                                                                        class="font-weight-medium text-uppercase text-body-2">
                                                                        {{ item.EayAccessoryFullName }}
                                                                    </div>
                                                                </div>
                                                            </template>
                                                        </s-select>
                                                    </div>
                                                    <div class="header-actions">
                                                        <v-btn class="" fab color="primary" x-small dark elevation="2"
                                                            @click="saveAsignacionAccesory">
                                                            <v-icon color="white">mdi-content-save</v-icon>
                                                        </v-btn>
                                                        <v-btn class="" fab color="error" x-small dark elevation="2"
                                                            @click="showAddAccessory = false">
                                                            <v-icon color="white">mdi-close</v-icon>
                                                        </v-btn>
                                                    </div>
                                                </div>
                                            </v-col>

                                            <v-card class="pb-4 col-12" flat>
                                                <v-data-table :headers="headersAccesoryHistory"
                                                    :items="itemsAccesoryHistory" dense class="custom-table"
                                                    item-key="EayID">
                                                    <template v-slot:item.EayAccessoryName="{ item }">
                                                        {{ item.EayAccessoryName }}
                                                        <template v-if="item.EayObservation">
                                                            <h5 class="text-caption">{{ item.EayObservation }}</h5>
                                                        </template>
                                                    </template>

                                                    <template v-slot:item.EayState="{ item }">
                                                        <v-chip x-small outlined
                                                            :color="[1, 2].includes(item.EayState) ? 'success' : 'error'"
                                                            class="pa-2 rounded-xl pl-2 pr-2">
                                                            {{ item.EayStateName }}
                                                        </v-chip>
                                                    </template>

                                                    <template v-slot:item.EayOptions="{ item }">
                                                        <v-tooltip
                                                            v-if="item.EayStatus == null && isEditableMaintenance()"
                                                            bottom>
                                                            <template v-slot:activator="{ on, attrs }">
                                                                <v-btn color="error" fab x-small dark elevation="2"
                                                                    @click="removeAsignacionAccesory(item)"
                                                                    v-bind="attrs" v-on="on">
                                                                    <v-icon>mdi-attachment-remove</v-icon>
                                                                </v-btn>
                                                            </template>
                                                            <span>Liberar</span>
                                                        </v-tooltip>

                                                        <v-chip v-else x-small outlined
                                                            :color="[1, 2].includes(item.EayStatus) ? 'success' : 'error'"
                                                            class="pa-2 rounded-xl pl-2 pr-2">
                                                            {{ item.EayStatusDevolutionName }}
                                                        </v-chip>
                                                    </template>
                                                </v-data-table>
                                            </v-card>
                                        </v-card>
                                    </v-col>
                                </v-row>
                            </v-card>

                            <v-divider class="my-4 mt-5"></v-divider>

                            <!-- HEADER -->
                            <v-toolbar color="primary" dark>
                                <v-toolbar-title style="text-align: center; width: 100%;">INFORME DE SOPORTE
                                    TÉCNICO</v-toolbar-title>
                            </v-toolbar>

                            <div
                                style="background-color: #FFFFFF; padding: 15px; margin: 10px 0; position: sticky; top: 64px; z-index: 1; box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);">
                                <strong>Progreso del mantenimiento</strong>
                                <v-progress-linear :value="barProgress" height="20" class="mt-2" color="blue">
                                    <strong>{{ barProgress }}%</strong>
                                </v-progress-linear>
                            </div>

                            <!-- CAMPOS PARA RELLENAR DEL MANTENIMIENTO -->
                            <v-card class="pa-4" outlined>
                                <!-- DATOS GENERALES -->
                                <h3 class="mb-2">DATOS GENERALES</h3>
                                <v-row>
                                    <v-col cols="12" md="6">
                                        <s-text disabled label="Gerencia" v-model="report.Gerencia" />
                                    </v-col>
                                    <v-col cols="12" md="6">
                                        <s-text disabled label="Área" v-model="report.Area" />
                                    </v-col>

                                    <v-col cols="12" md="6">
                                        <s-text disabled label="DNI" v-model="report.AssignedDNI" />
                                    </v-col>
                                    <v-col cols="12" md="6">
                                        <s-text disabled label="Usuario" v-model="report.Usuario" />
                                    </v-col>
                                    <v-col cols="12" md="6">
                                        <s-text disabled label="Cargo" v-model="report.Cargo" />
                                    </v-col>

                                    <v-col cols="12" md="6">
                                        <s-date disabled label="Fecha de atención" v-model="report.FechaAtencion" />
                                    </v-col>
                                </v-row>

                                <v-divider class="my-4"></v-divider>

                                <!-- DATOS DEL EQUIPO -->
                                <h3 class="mb-2">DATOS DEL EQUIPO</h3>

                                <v-row>
                                    <v-col cols="12" md="2">
                                        <s-text disabled label="Clase" v-model="report.Clase" />
                                    </v-col>
                                    <v-col cols="12" md="2">
                                        <s-text disabled label="Modalidad" v-model="report.Modalidad" />
                                    </v-col>
                                    <v-col cols="12" md="2">
                                        <s-text disabled label="Marca" v-model="report.Marca" />
                                    </v-col>
                                    <v-col cols="12" md="2">
                                        <s-text disabled label="Modelo" v-model="report.Modelo" />
                                    </v-col>
                                    <v-col cols="12" md="2">
                                        <s-text disabled label="Serie" v-model="report.Serie" />
                                    </v-col>
                                    <v-col cols="12" md="2">
                                        <s-date disabled label="F. Adquisición" v-model="report.FechaAdquisicion" />
                                    </v-col>
                                </v-row>

                                <v-divider class="my-4"></v-divider>

                                <!-- CARACTERÍSTICAS -->
                                <h3 class="mb-2">CARACTERÍSTICAS DEL EQUIPO</h3>

                                <v-row>
                                    <v-col cols="12" md="6">
                                        <v-card outlined class="pa-3 fill-height">
                                            <h4 class="mb-3">Procesador</h4>

                                            <v-row>
                                                <v-col cols="12" md="6">
                                                    <s-text label="Fabricante" v-model="report.Procesador.Fabricante"
                                                        :disabled="inputDisabled()" />
                                                </v-col>

                                                <v-col cols="12" md="6">
                                                    <s-text label="Tipo" v-model="report.Procesador.Tipo"
                                                        :disabled="inputDisabled()" />
                                                </v-col>

                                                <v-col cols="12" md="6">
                                                    <s-text label="Generación" v-model="report.Procesador.Generacion"
                                                        :disabled="inputDisabled()" />
                                                </v-col>

                                                <v-col cols="12" md="6">
                                                    <s-text label="Velocidad (GHz)"
                                                        v-model="report.Procesador.Velocidad"
                                                        :disabled="inputDisabled()" />
                                                </v-col>
                                            </v-row>

                                            <v-row class="mt-2">
                                                <v-col cols="12">
                                                    <s-textarea label="Observación" :rows="2"
                                                        v-model="report.Procesador.Observacion"
                                                        :disabled="inputDisabled()" />
                                                </v-col>
                                            </v-row>
                                        </v-card>
                                    </v-col>

                                    <v-col cols="12" md="6">
                                        <v-card outlined class="pa-3">
                                            <div class="d-flex justify-space-between align-center mb-2">
                                                <h4>Memoria RAM</h4>

                                                <v-btn v-if="canEditReport()" small color="primary" @click="addRamItem">
                                                    <v-icon small>mdi-plus</v-icon>
                                                </v-btn>
                                            </div>

                                            <v-data-table :headers="headersRAM" :items="report.RAM || []" dense
                                                class="elevation-1" item-key="id" hide-default-footer>
                                                <template v-slot:item.Software="{ item }">
                                                    <s-text placeholder="Google Chrome" v-model="item.Software"
                                                        :disabled="inputDisabled()" />
                                                </template>

                                                <template v-slot:item.Minimo="{ item }">
                                                    <s-text placeholder="100 MB" v-model="item.Minimo"
                                                        :disabled="inputDisabled()" />
                                                </template>

                                                <template v-slot:item.Recomendado="{ item }">
                                                    <s-text placeholder="4 GB" v-model="item.Recomendado"
                                                        :disabled="inputDisabled()" @blur="updateRamGap(item)" />
                                                </template>

                                                <template v-slot:item.Instalado="{ item }">
                                                    <s-text placeholder="16 GB" v-model="item.Instalado"
                                                        :disabled="inputDisabled()" @blur="updateRamGap(item)" />
                                                </template>

                                                <template v-slot:item.Brecha="{ item }">
                                                    <v-chip small dark :color="getRamGapColor(item.Brecha)">
                                                        {{ item.Brecha || 'Sin validar' }}
                                                    </v-chip>
                                                </template>

                                                <template v-slot:item.actions="{ item }">
                                                    <v-btn v-if="canEditReport()" icon small color="error"
                                                        @click="removeRamItem(item)">
                                                        <v-icon small>mdi-delete</v-icon>
                                                    </v-btn>
                                                </template>
                                            </v-data-table>
                                            <h5 class="mt-3">Observación</h5>
                                            <s-textarea v-model="report.RAMNota" :disabled="inputDisabled()" :rows="2"
                                                placeholder="Observaciones generales sobre la memoria RAM..." />
                                        </v-card>
                                    </v-col>
                                </v-row>

                                <v-divider class="my-4"></v-divider>

                                <h3 class="mb-2">ALMACENAMIENTO</h3>

                                <v-card outlined class="pa-3">
                                    <div class="d-flex justify-space-between align-center mb-2">
                                        <h4>Unidades de almacenamiento</h4>

                                        <v-btn v-if="canEditReport()" small color="primary" @click="addStorageItem">
                                            <v-icon small>mdi-plus</v-icon>
                                        </v-btn>
                                    </div>

                                    <v-data-table :headers="headersAlmacenamiento" :items="report.Almacenamiento" dense
                                        class="elevation-1" item-key="id">
                                        <!-- Tipo -->
                                        <template v-slot:item.Tipo="{ item }">
                                            <s-text v-model="item.Tipo" :disabled="inputDisabled()" />
                                        </template>

                                        <!-- Instalado -->
                                        <template v-slot:item.Instalado="{ item }">
                                            <s-text v-model="item.Instalado" :disabled="inputDisabled()"
                                                @blur="updateStoragePercentage(item)" />
                                        </template>

                                        <!-- Usado -->
                                        <template v-slot:item.Usado="{ item }">
                                            <s-text v-model="item.Usado" :disabled="inputDisabled()"
                                                @blur="updateStoragePercentage(item)" />
                                        </template>

                                        <!-- Porcentaje -->
                                        <template v-slot:item.Porcentaje="{ item }">
                                            <v-chip small dark :color="getStoragePercentageColor(item.Porcentaje)">
                                                {{ item.Porcentaje ? `${item.Porcentaje}%` : 'Sin calcular' }}
                                            </v-chip>
                                        </template>

                                        <!-- Acciones -->
                                        <template v-slot:item.actions="{ item }">
                                            <v-btn v-if="canEditReport()" icon small color="error"
                                                @click="removeStorageItem(item)">
                                                <v-icon small>mdi-delete</v-icon>
                                            </v-btn>
                                        </template>
                                    </v-data-table>

                                    <h5 class="mt-3">Observación</h5>
                                    <s-textarea v-model="report.AlmacenamientoNota" :disabled="inputDisabled()"
                                        :rows="2" placeholder="Observaciones generales sobre el almacenamiento..." />
                                </v-card>

                                <v-divider class="my-4"></v-divider>

                                <!-- DIAGNÓSTICO Y SOLUCIÓN -->
                                <v-card outlined class="pa-4 mt-4">
                                    <h3 class="mb-3">DATOS DEL REPORTE</h3>

                                    <!-- Falla -->
                                    <s-textarea label="Falla Reportada" v-model="report.FallaReportada"
                                        :disabled="inputDisabled()" :rows="2" />

                                    <v-row class="mt-2">
                                        <v-col cols="12" md="6">
                                            <s-text disabled label="Reportado por" v-model="report.Usuario" />
                                        </v-col>

                                        <v-col cols="6" md="3">
                                            <s-date disabled label="Fecha" v-model="report.FechaReporte" />
                                        </v-col>

                                        <v-col cols="6" md="3">
                                            <v-text-field disabled :value="formatHour(report.HoraReporte)" label="Hora"
                                                prepend-icon="mdi-clock-time-four-outline" readonly />
                                        </v-col>
                                    </v-row>

                                    <!-- Tipo de falla -->
                                    <v-row class="mt-2">
                                        <v-col cols="12">
                                            <span class="font-weight-bold">Tipo de Falla:</span>
                                            <v-radio-group v-model="report.TipoFalla" row :disabled="inputDisabled()">
                                                <v-radio label="Continua" value="Continua"></v-radio>
                                                <v-radio label="Ocasional" value="Ocasional"></v-radio>
                                            </v-radio-group>
                                        </v-col>
                                    </v-row>

                                    <v-divider class="my-4"></v-divider>

                                    <!-- Diagnóstico -->
                                    <h3 class="mb-2">DATOS DE DIAGNÓSTICO</h3>

                                    <v-row>
                                        <v-col cols="12">
                                            <span class="font-weight-bold">Problema Encontrado:</span>
                                            <v-radio-group v-model="report.CategoriaProblema" row
                                                :disabled="inputDisabled()">
                                                <v-radio label="Hardware" value="Hardware" />
                                                <v-radio label="Software" value="Software" />
                                                <v-radio label="Comunicaciones" value="Comunicaciones" />
                                                <v-radio label="Energía" value="Energia" />
                                                <v-radio label="Otros" value="Otros" />
                                            </v-radio-group>
                                        </v-col>

                                        <v-col cols="12">
                                            <s-textarea label="Detalle del problema" v-model="report.ProblemaEncontrado"
                                                :disabled="inputDisabled()" :rows="2"
                                                placeholder="Describa el problema identificado en el equipo, incluyendo síntomas, causas posibles y comportamiento observado..." />
                                        </v-col>
                                    </v-row>

                                    <v-divider class="my-4"></v-divider>

                                    <!-- Acciones -->
                                    <h3 class="mb-2">ACCIONES TOMADAS</h3>

                                    <s-textarea v-model="report.AccionesTomadas" :disabled="inputDisabled()" :rows="3"
                                        placeholder="Describa las acciones realizadas durante el mantenimiento: limpieza, reparación, instalación, configuración o cambios aplicados al equipo..." />

                                    <v-divider class="my-4"></v-divider>

                                    <!-- Observaciones -->
                                    <h3 class="mb-2">OBSERVACIONES</h3>

                                    <s-textarea v-model="report.ObservacionesFinales" :disabled="inputDisabled()"
                                        :rows="3"
                                        placeholder="Detalles adicionales del mantenimiento, comportamiento del equipo, incidencias o notas relevantes no incluidas anteriormente..." />

                                    <v-divider class="my-4"></v-divider>

                                    <!-- Recomendaciones -->
                                    <h3 class="mb-2">RECOMENDACIONES</h3>

                                    <s-textarea v-model="report.Recomendaciones" :disabled="inputDisabled()" :rows="3"
                                        placeholder="Ingrese recomendaciones para el usuario o el equipo..." />

                                    <v-divider class="my-4"></v-divider>

                                    <!-- Firmas -->
                                    <v-row class="mt-5 text-center">
                                        <v-col v-for="signer in signaturePeople" :key="signer.imageField" cols="12"
                                            md="4">
                                            <div class="firma-box firma-box--clickable"
                                                :class="{ 'firma-box--readonly': inputDisabled() }"
                                                @click="openSignatureModal(signer)">
                                                <img v-if="report[signer.imageField]" :src="report[signer.imageField]"
                                                    :alt="signer.label" class="firma-img" />

                                                <span v-else class="firma-placeholder">
                                                    {{ inputDisabled() ? 'Sin firma' : 'Presione aquí para firmar' }}
                                                </span>
                                            </div>

                                            <strong>{{ report[signer.nameField] || '-' }}</strong>
                                            <br />
                                            <small>{{ signer.role }}</small>
                                        </v-col>
                                    </v-row>

                                </v-card>

                            </v-card>

                            <!-- ACCIONES -->
                            <v-card-actions>
                                <v-spacer></v-spacer>
                                <v-btn v-if="canEditReport()" color="success" @click="saveReportDraft">
                                    Guardar avance
                                </v-btn>

                                <v-btn v-if="canEditReport()" color="error" @click="saveReportMaintenance">
                                    Generar reporte
                                </v-btn>
                            </v-card-actions>

                        </v-card>
                    </v-dialog>

                    <!-- Modal: Ver Reporte -->
                    <v-dialog v-model="modalReport" max-width="1180" scrollable>
                        <v-card class="report-dialog-pro">
                            <div class="report-dialog-pro__toolbar">
                                <div class="report-dialog-pro__toolbar-left">
                                    <div class="report-dialog-pro__eyebrow">Documento técnico</div>
                                    <div class="report-dialog-pro__title">Reporte de mantenimiento</div>
                                </div>

                                <v-btn icon dark @click="modalReport = false">
                                    <v-icon>mdi-close</v-icon>
                                </v-btn>
                            </div>

                            <v-card-text class="report-dialog-pro__content pa-0" v-if="reportSelected">
                                <div class="report-document">
                                    <!-- Encabezado principal -->
                                    <section class="report-document__hero">
                                        <div class="report-document__hero-main">
                                            <div class="report-document__hero-kicker">Resumen ejecutivo</div>
                                            <h2 class="report-document__hero-title">
                                                Informe de mantenimiento preventivo / correctivo
                                            </h2>
                                            <p class="report-document__hero-subtitle">
                                                Documento consolidado con información registrada por soporte técnico,
                                                detalle del equipo, diagnóstico, acciones ejecutadas y validación de
                                                firmas.
                                            </p>
                                        </div>

                                        <div class="report-document__hero-side">
                                            <div class="report-meta-card">
                                                <span class="report-meta-card__label">Fecha reporte</span>
                                                <span class="report-meta-card__value">
                                                    {{ formatOnlyDate(reportSelected.ReportDate) }}
                                                </span>
                                            </div>

                                            <div class="report-meta-card">
                                                <span class="report-meta-card__label">Hora reporte</span>
                                                <span class="report-meta-card__value">
                                                    {{ formatOnlyTime(reportSelected.ReportTime) }}
                                                </span>
                                            </div>
                                        </div>
                                    </section>

                                    <!-- Resumen -->
                                    <section class="report-block">
                                        <div class="report-block__header">
                                            <div>
                                                <div class="report-block__title">Resumen del servicio</div>
                                                <div class="report-block__subtitle">
                                                    Información principal del mantenimiento ejecutado
                                                </div>
                                            </div>
                                        </div>

                                        <div class="report-summary-grid">
                                            <div v-for="(item, index) in reportInfo" :key="index"
                                                class="report-summary-card">
                                                <div class="report-summary-card__label">
                                                    {{ item.label }}
                                                </div>
                                                <div class="report-summary-card__value">
                                                    {{ formatDisplayValue(item.value) }}
                                                </div>
                                            </div>
                                        </div>
                                    </section>

                                    <!-- Secciones de cabecera -->
                                    <section v-for="(section, sIndex) in reportHeaderSections"
                                        :key="'section-' + sIndex" class="report-block">
                                        <div class="report-block__header">
                                            <div>
                                                <div class="report-block__title">
                                                    {{ section.title }}
                                                </div>
                                                <div class="report-block__subtitle">
                                                    Información estructurada del reporte técnico
                                                </div>
                                            </div>
                                        </div>

                                        <div class="report-fields-grid">
                                            <div v-for="(item, iIndex) in section.items"
                                                :key="'item-' + sIndex + '-' + iIndex" class="report-field-card">
                                                <div class="report-field-card__label">
                                                    {{ item.label }}
                                                </div>
                                                <div class="report-field-card__value">
                                                    {{ formatDisplayValue(item.value) }}
                                                </div>
                                            </div>
                                        </div>
                                    </section>

                                    <!-- Detalle narrativo -->
                                    <section class="report-block" v-if="reportLongTextSections.length">
                                        <div class="report-block__header">
                                            <div>
                                                <div class="report-block__title">Detalle descriptivo</div>
                                                <div class="report-block__subtitle">
                                                    Campos extensos registrados por soporte
                                                </div>
                                            </div>
                                        </div>

                                        <div class="report-text-list">
                                            <div v-for="(item, index) in reportLongTextSections" :key="'long-' + index"
                                                class="report-text-card">
                                                <div class="report-text-card__label">
                                                    {{ item.label }}
                                                </div>
                                                <div class="report-text-card__value">
                                                    {{ item.value }}
                                                </div>
                                            </div>
                                        </div>
                                    </section>

                                    <!-- RAM -->
                                    <section class="report-block">
                                        <div class="report-block__header">
                                            <div>
                                                <div class="report-block__title">Memoria RAM</div>
                                                <div class="report-block__subtitle">
                                                    Detalle técnico de compatibilidad y capacidad
                                                </div>
                                            </div>

                                            <v-chip small outlined color="primary">
                                                {{ reportRAMs.length }} registro(s)
                                            </v-chip>
                                        </div>

                                        <div class="report-table-wrap" v-if="reportRAMs.length">
                                            <table class="report-table-pro">
                                                <thead>
                                                    <tr>
                                                        <th>Software</th>
                                                        <th>Req. mínimo</th>
                                                        <th>Req. recomendado</th>
                                                        <th>Instalado</th>
                                                        <th>Brecha</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <tr v-for="(ram, index) in reportRAMs" :key="'ram-' + index">
                                                        <td>{{ formatDisplayValue(ram.SoftwareName) }}</td>
                                                        <td>{{ formatDisplayValue(ram.MinimumRequirement) }}</td>
                                                        <td>{{ formatDisplayValue(ram.RecommendedRequirement) }}</td>
                                                        <td>{{ formatDisplayValue(ram.InstalledCapacity) }}</td>
                                                        <td>
                                                            <v-chip small dark label :color="getRamGapColor(ram.Gap)">
                                                                {{ ram.Gap || '—' }}
                                                            </v-chip>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </div>

                                        <div v-else class="report-empty-pro">
                                            No hay registros de memoria RAM.
                                        </div>

                                        <div class="report-note-pro" v-if="reportSelected.RAMNote">
                                            <div class="report-note-pro__label">Observación RAM</div>
                                            <div class="report-note-pro__value">
                                                {{ reportSelected.RAMNote }}
                                            </div>
                                        </div>
                                    </section>

                                    <!-- Almacenamiento -->
                                    <section class="report-block">
                                        <div class="report-block__header">
                                            <div>
                                                <div class="report-block__title">Almacenamiento</div>
                                                <div class="report-block__subtitle">
                                                    Capacidad instalada y nivel de uso
                                                </div>
                                            </div>

                                            <v-chip small outlined color="primary">
                                                {{ reportStorages.length }} registro(s)
                                            </v-chip>
                                        </div>

                                        <div class="report-table-wrap" v-if="reportStorages.length">
                                            <table class="report-table-pro">
                                                <thead>
                                                    <tr>
                                                        <th>Tipo</th>
                                                        <th>Capacidad instalada</th>
                                                        <th>Capacidad utilizada</th>
                                                        <th>Porcentaje de uso</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <tr v-for="(storage, index) in reportStorages"
                                                        :key="'storage-' + index">
                                                        <td>{{ formatDisplayValue(storage.StorageType) }}</td>
                                                        <td>{{ formatDisplayValue(storage.InstalledCapacity) }}</td>
                                                        <td>{{ formatDisplayValue(storage.UsedCapacity) }}</td>
                                                        <td>
                                                            <v-chip small dark label
                                                                :color="getStoragePercentageColor(storage.UsagePercentage)">
                                                                {{ formatStoragePercentage(storage.UsagePercentage) }}
                                                            </v-chip>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </div>

                                        <div v-else class="report-empty-pro">
                                            No hay registros de almacenamiento.
                                        </div>

                                        <div class="report-note-pro" v-if="reportSelected.StorageNote">
                                            <div class="report-note-pro__label">Observación almacenamiento</div>
                                            <div class="report-note-pro__value">
                                                {{ reportSelected.StorageNote }}
                                            </div>
                                        </div>
                                    </section>

                                    <!-- Firmas -->
                                    <section class="report-block">
                                        <div class="report-block__header">
                                            <div>
                                                <div class="report-block__title">Firmas y conformidad</div>
                                                <div class="report-block__subtitle">
                                                    Validación del reporte por los responsables definidos
                                                </div>
                                            </div>
                                        </div>

                                        <div class="report-signatures-grid">
                                            <div class="report-signature-card">
                                                <div class="report-signature-card__box">
                                                    <img v-if="reportSelected.ReportedBySignature"
                                                        :src="reportSelected.ReportedBySignature" alt="Firma Soporte TI"
                                                        class="report-signature-card__img" />
                                                    <span v-else class="report-signature-card__placeholder">
                                                        Sin firma
                                                    </span>
                                                </div>

                                                <div class="report-signature-card__name">
                                                    {{ reportSelected.ReportedBy || '—' }}
                                                </div>
                                                <div class="report-signature-card__role">
                                                    SOPORTE DE TI
                                                </div>
                                                <div class="report-signature-card__line"></div>
                                            </div>

                                            <div class="report-signature-card">
                                                <div class="report-signature-card__box">
                                                    <img v-if="reportSelected.InfrastructureAnalystSignature"
                                                        :src="reportSelected.InfrastructureAnalystSignature"
                                                        alt="Firma Analista de Infraestructura"
                                                        class="report-signature-card__img" />
                                                    <span v-else class="report-signature-card__placeholder">
                                                        Sin firma
                                                    </span>
                                                </div>

                                                <div class="report-signature-card__name">
                                                    {{ reportSelected.InfrastructureAnalystName || '—' }}
                                                </div>
                                                <div class="report-signature-card__role">
                                                    ANALISTA DE INFRAESTRUCTURA
                                                </div>
                                                <div class="report-signature-card__line"></div>
                                            </div>

                                            <div class="report-signature-card">
                                                <div class="report-signature-card__box">
                                                    <img v-if="reportSelected.ITCoordinatorSignature"
                                                        :src="reportSelected.ITCoordinatorSignature"
                                                        alt="Firma Coordinador TI" class="report-signature-card__img" />
                                                    <span v-else class="report-signature-card__placeholder">
                                                        Sin firma
                                                    </span>
                                                </div>

                                                <div class="report-signature-card__name">
                                                    {{ reportSelected.ITCoordinatorName || '—' }}
                                                </div>
                                                <div class="report-signature-card__role">
                                                    COORDINADOR DE TI
                                                </div>
                                                <div class="report-signature-card__line"></div>
                                            </div>
                                        </div>
                                    </section>
                                </div>
                            </v-card-text>

                            <v-card-text v-else class="pa-6">
                                No hay información para mostrar.
                            </v-card-text>
                        </v-card>
                    </v-dialog>

                    <v-dialog persistent v-model="dialogUnassignament" v-if="dialogUnassignament" max-width="400px">
                        <v-card class="rounded-xl">
                            <div class="modern-header">
                                <div class="header-content">
                                    <div class="header-left">
                                        <v-icon class="header-icon" size="28" color="white">mdi-link-off</v-icon>
                                        <h2 class="header-title" style="text-transform: uppercase;font-size: 1.2rem">
                                            Devolución de Accesorio
                                        </h2>
                                    </div>
                                    <div class="header-actions">
                                        <v-btn icon large class="close-btn" @click="dialogUnassignament = false">
                                            <v-icon color="white">mdi-close</v-icon>
                                        </v-btn>
                                    </div>
                                </div>
                            </div>

                            <v-col>
                                <v-row>
                                    <v-col cols="12" class="s-col-form">
                                        <s-select-definition :def="1593" :add="$fun.isAdmin()" label="Estado Devolución"
                                            clearable v-model="formAccDevolution.EayStateDevolution" />
                                    </v-col>
                                    <v-col cols="12">
                                        <s-textarea label="Observación" v-model="formAccDevolution.AahObservation"
                                            :rows="1" />
                                    </v-col>
                                </v-row>
                                <v-row justify="end" align="center">
                                    <v-card-actions>
                                        <v-btn class="rounded-lg" color="primary"
                                            @click="saveDevolutionAccessory">Desvincular</v-btn>
                                    </v-card-actions>
                                </v-row>
                            </v-col>
                        </v-card>
                    </v-dialog>

                    <!-- Modal: Solicitar reprogramación -->
                    <v-dialog v-model="modalReprogram" persistent max-width="760">
                        <v-card class="rounded-xl overflow-hidden">
                            <v-toolbar :color="reprogramMode === 'edit' ? 'primary' : 'warning'" dark>
                                <v-toolbar-title>
                                    {{ reprogramMode === 'edit'
                                        ? 'ACTUALIZAR REPROGRAMACIÓN DE MANTENIMIENTO'
                                        : 'SOLICITAR REPROGRAMACIÓN DE MANTENIMIENTO' }}
                                </v-toolbar-title>

                                <v-spacer></v-spacer>

                                <v-chip small dark
                                    :color="reprogramMode === 'edit' ? 'blue darken-2' : 'orange darken-2'"
                                    class="mr-3">
                                    {{ reprogramMode === 'edit' ? 'MODO EDICIÓN' : 'NUEVA SOLICITUD' }}
                                </v-chip>

                                <v-btn icon @click="closeModalReprogram">
                                    <v-icon>mdi-close</v-icon>
                                </v-btn>
                            </v-toolbar>

                            <v-card-text class="pt-5 pb-2">
                                <v-sheet outlined rounded class="pa-4 mb-4" color="grey lighten-5">
                                    <v-row dense>
                                        <v-col cols="12" md="3">
                                            <s-text label="ID detalle" :value="reprogramForm.EmdID" disabled />
                                        </v-col>

                                        <v-col cols="12" md="4">
                                            <s-text label="Equipo / Serie" :value="reprogramForm.CgeSerie" disabled />
                                        </v-col>

                                        <v-col cols="12" md="5">
                                            <s-text label="Estado actual" :value="reprogramForm.NameStatusMaintenance"
                                                disabled />
                                        </v-col>

                                        <v-col cols="12" md="4">
                                            <s-date label="Fecha programada anterior"
                                                v-model="reprogramForm.PreviousScheduledDate" disabled />
                                        </v-col>
                                    </v-row>
                                </v-sheet>

                                <v-row>
                                    <v-col cols="12" md="4">
                                        <s-date label="Nueva fecha de reprogramación"
                                            v-model="reprogramForm.ReprogrammedDate" />
                                        <v-alert dense outlined type="info" class="mt-2" style="font-size: 12px;">
                                            Solo se permiten fechas entre
                                            <strong>{{ $moment(reprogramForm.MaintenanceDateStart).format("DD/MM/YYYY")
                                            }}</strong>
                                            y
                                            <strong>{{ $moment(reprogramForm.MaintenanceDateEnd).format("DD/MM/YYYY")
                                            }}</strong>.
                                        </v-alert>
                                    </v-col>

                                    <v-col cols="12" md="4">
                                        <s-select-definition :def="1630" label="Motivo de reprogramación"
                                            v-model="reprogramForm.ReasonReprogramType" clearable />
                                    </v-col>

                                    <v-col cols="12" md="4">
                                        <v-chip class="mt-7" dark
                                            :color="reprogramMode === 'edit' ? 'primary' : 'warning'">
                                            {{
                                                reprogramMode === 'edit'
                                                    ? 'Editando solicitud pendiente'
                                                    : 'Nueva solicitud pendiente'
                                            }}
                                        </v-chip>
                                    </v-col>

                                    <v-col cols="12">
                                        <s-textarea label="Detalle de reprogramación"
                                            v-model="reprogramForm.ReasonReprogramDetail" :rows="4"
                                            placeholder="Explique por qué no se pudo realizar el mantenimiento y por qué solicita o actualiza una nueva fecha..." />
                                    </v-col>
                                </v-row>

                                <v-alert dense outlined :type="reprogramMode === 'edit' ? 'warning' : 'info'"
                                    class="mt-2">
                                    {{ reprogramMode === 'edit' ?
                                        'Solo podrá modificar la nueva fecha, el motivo y el detalle de la reprogramación.'
                                        : 'La solicitud será enviada al encargado para su aprobación o rechazo.'
                                    }}
                                </v-alert>
                            </v-card-text>

                            <v-card-actions class="px-6 pb-5">
                                <v-spacer></v-spacer>
                                <v-btn text @click="closeModalReprogram">
                                    Cancelar
                                </v-btn>

                                <v-btn :color="reprogramMode === 'edit' ? 'primary' : 'warning'" dark
                                    :loading="loadingReprogram" @click="saveReprogram">
                                    <v-icon left>
                                        {{ reprogramMode === 'edit' ? 'mdi-content-save-edit' : 'mdi-content-save' }}
                                    </v-icon>
                                    {{
                                        reprogramMode === 'edit'
                                            ? 'Actualizar reprogramación'
                                            : 'Solicitar reprogramación'
                                    }}
                                </v-btn>
                            </v-card-actions>
                        </v-card>
                    </v-dialog>

                </v-col>
            </v-row>
        </v-container>
    </div>
</template>

<style>
.header-title {
    flex: 1;
}

.modern-header {
    background: linear-gradient(135deg, #606060 0%, #525c64 100%);
    padding: 0px 12px;
    color: white;
    box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
}

.header-content {
    display: flex;
    justify-content: space-between;
    align-items: center;
}

.header-left {
    display: flex;
    align-items: center;
    gap: 16px;
}

.header-icon {
    background: rgba(255, 255, 255, 0.2);
    padding: 4px;
    border-radius: 12px;
    backdrop-filter: blur(10px);
}

.header-actions {
    display: flex;
    align-items: end;
    gap: 8px;
}

.firma-box {
    height: 60px;
    border-bottom: 1px solid #000;
    margin-bottom: 5px;
}

.report-section {
    border-radius: 14px;
    border: 1px solid #e6e8ec;
    overflow: hidden;
    background: #fff;
}

.report-section__header {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    gap: 12px;
    padding: 18px 20px 14px;
    border-bottom: 1px solid #eef1f4;
    background: #fafbfc;
}

.report-section__title {
    font-size: 16px;
    font-weight: 700;
    color: #1f2937;
    line-height: 1.2;
}

.report-section__subtitle {
    font-size: 12px;
    color: #6b7280;
    margin-top: 4px;
}

.report-item {
    padding: 16px;
    margin-bottom: 14px;
    border: 1px solid #edf0f2;
    background: #fcfcfd;
}

.report-item:last-child {
    margin-bottom: 0;
}

.report-item__top {
    margin-bottom: 10px;
}

.report-item__title {
    font-size: 14px;
    font-weight: 700;
    color: #111827;
}

.report-field {
    display: flex;
    flex-direction: column;
    padding: 8px 0;
}

.report-field__label {
    font-size: 12px;
    font-weight: 600;
    color: #6b7280;
    margin-bottom: 4px;
}

.report-field__value {
    font-size: 14px;
    color: #1f2937;
    word-break: break-word;
}

.report-empty {
    padding: 8px 0;
    color: #6b7280;
    font-size: 14px;
}

.firma-box {
    height: 70px;
    border-bottom: 1px solid #000;
    margin-bottom: 5px;
    display: flex;
    align-items: center;
    justify-content: center;
    overflow: hidden;
}

.firma-box--clickable {
    cursor: pointer;
    border: 1px dashed #bdbdbd;
    border-bottom: 1px solid #000;
    border-radius: 6px 6px 0 0;
    background: #fafafa;
    transition: all 0.2s ease;
}

.firma-box--clickable:hover {
    background: #f3f7ff;
    border-color: #1976d2;
}

.firma-box--readonly {
    cursor: default;
}

.firma-img {
    max-width: 100%;
    max-height: 100%;
    object-fit: contain;
    padding: 6px;
}

.firma-placeholder {
    font-size: 12px;
    color: #757575;
    padding: 0 8px;
    text-align: center;
}

.report-dialog-pro {
    border-radius: 24px !important;
    overflow: hidden;
    background: #dde5ef;
}
.report-dialog-pro__toolbar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 16px;
    padding: 18px 22px;
    background: linear-gradient(135deg, #0f172a 0%, #1d4ed8 100%);
    color: #fff;
}
.report-dialog-pro__toolbar-left {
    min-width: 0;
}
.report-dialog-pro__eyebrow {
    font-size: 11px;
    text-transform: uppercase;
    letter-spacing: 0.08em;
    opacity: 0.85;
}
.report-dialog-pro__title {
    margin-top: 4px;
    font-size: 24px;
    font-weight: 800;
    line-height: 1.2;
}
.report-dialog-pro__content {
    background: #dde5ef;
}

.report-document {
    width: 100%;
    max-width: 1080px;
    margin: 0 auto;
    padding: 24px;
    background: #eef3f8;
}

.report-document__hero,
.report-block {
    background: #ffffff;
    border: 1px solid #dfe7f0;
    border-radius: 22px;
    box-shadow: 0 12px 30px rgba(15, 23, 42, 0.06);
}

.report-document__hero {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    gap: 18px;
    padding: 28px;
    margin-bottom: 20px;
}

.report-document__hero-main {
    flex: 1;
    min-width: 0;
}

.report-document__hero-kicker {
    font-size: 12px;
    font-weight: 800;
    text-transform: uppercase;
    letter-spacing: 0.08em;
    color: #2563eb;
}

.report-document__hero-title {
    margin: 10px 0 0;
    font-size: 30px;
    font-weight: 800;
    line-height: 1.15;
    color: #0f172a;
}

.report-document__hero-subtitle {
    margin: 12px 0 0;
    font-size: 14px;
    line-height: 1.7;
    color: #64748b;
    max-width: 760px;
}

.report-document__hero-side {
    min-width: 220px;
    display: grid;
    gap: 10px;
}

.report-meta-card {
    padding: 14px 16px;
    border-radius: 16px;
    border: 1px solid #dbe4ef;
    background: #f8fbff;
}

.report-meta-card__label {
    display: block;
    font-size: 11px;
    font-weight: 800;
    text-transform: uppercase;
    color: #64748b;
    margin-bottom: 5px;
}

.report-meta-card__value {
    display: block;
    font-size: 15px;
    font-weight: 700;
    color: #0f172a;
}

.report-block {
    margin-bottom: 20px;
}

.report-block__header {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    gap: 12px;
    padding: 20px 22px 16px;
    border-bottom: 1px solid #e8eef5;
    background: linear-gradient(180deg, #fbfdff 0%, #f7faff 100%);
    border-radius: 22px 22px 0 0;
}

.report-block__title {
    font-size: 18px;
    font-weight: 800;
    color: #0f172a;
    line-height: 1.2;
}

.report-block__subtitle {
    margin-top: 4px;
    font-size: 12px;
    color: #6b7280;
}

.report-summary-grid {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 16px;
    padding: 22px;
}

.report-summary-card {
    border: 1px solid #e4ebf4;
    border-radius: 18px;
    background: #fbfdff;
    padding: 16px 18px;
}

.report-summary-card__label {
    font-size: 12px;
    font-weight: 700;
    color: #64748b;
    margin-bottom: 8px;
}

.report-summary-card__value {
    font-size: 18px;
    font-weight: 700;
    line-height: 1.5;
    color: #0f172a;
}

.report-fields-grid {
    display: grid;
    grid-template-columns: repeat(3, minmax(0, 1fr));
    gap: 16px;
    padding: 22px;
}

.report-field-card {
    border: 1px solid #e4ebf4;
    border-radius: 16px;
    background: #fcfdff;
    padding: 15px 16px;
    min-height: 86px;
}

.report-field-card__label {
    font-size: 12px;
    font-weight: 800;
    color: #64748b;
    margin-bottom: 7px;
}

.report-field-card__value {
    font-size: 14px;
    line-height: 1.65;
    color: #0f172a;
    word-break: break-word;
}

.report-text-list {
    display: grid;
    gap: 14px;
    padding: 22px;
}

.report-text-card {
    border: 1px solid #e4ebf4;
    border-radius: 16px;
    background: #fbfdff;
    padding: 16px 18px;
}

.report-text-card__label {
    font-size: 12px;
    font-weight: 800;
    color: #64748b;
    margin-bottom: 8px;
}

.report-text-card__value {
    font-size: 14px;
    line-height: 1.8;
    color: #0f172a;
    white-space: pre-line;
}

.report-table-wrap {
    padding: 22px 22px 12px;
}

.report-table-pro {
    width: 100%;
    border-collapse: separate;
    border-spacing: 0;
    border: 1px solid #e3ebf4;
    border-radius: 18px;
    overflow: hidden;
    background: #fff;
}

.report-table-pro thead th {
    padding: 14px 16px;
    background: #f6f9fd;
    color: #475569;
    font-size: 12px;
    font-weight: 800;
    text-transform: uppercase;
    letter-spacing: 0.04em;
    text-align: left;
    border-bottom: 1px solid #e3ebf4;
}

.report-table-pro tbody td {
    padding: 15px 16px;
    border-bottom: 1px solid #edf2f7;
    font-size: 14px;
    color: #0f172a;
    vertical-align: middle;
}

.report-table-pro tbody tr:last-child td {
    border-bottom: none;
}

.report-empty-pro {
    padding: 18px 22px 10px;
    color: #6b7280;
    font-size: 14px;
}

.report-note-pro {
    margin: 10px 22px 22px;
    padding: 16px 18px;
    border-radius: 16px;
    background: #f8fbff;
    border: 1px solid #e4ebf4;
}

.report-note-pro__label {
    font-size: 12px;
    font-weight: 800;
    color: #64748b;
    margin-bottom: 6px;
}

.report-note-pro__value {
    font-size: 14px;
    line-height: 1.7;
    color: #0f172a;
    white-space: pre-line;
}

.report-signatures-grid {
    display: grid;
    grid-template-columns: repeat(3, minmax(0, 1fr));
    gap: 16px;
    padding: 22px;
}

.report-signature-card {
    border: 1px solid #e4ebf4;
    border-radius: 18px;
    background: linear-gradient(180deg, #ffffff 0%, #fbfdff 100%);
    padding: 16px;
    text-align: center;
}

.report-signature-card__box {
    height: 100px;
    border: 1px dashed #cbd5e1;
    border-radius: 14px;
    background: #f8fafc;
    display: flex;
    align-items: center;
    justify-content: center;
    overflow: hidden;
    padding: 8px;
}

.report-signature-card__img {
    max-width: 100%;
    max-height: 100%;
    object-fit: contain;
}

.report-signature-card__placeholder {
    font-size: 13px;
    font-weight: 600;
    color: #64748b;
}

.report-signature-card__name {
    margin-top: 12px;
    font-size: 14px;
    font-weight: 800;
    color: #0f172a;
}

.report-signature-card__role {
    margin-top: 4px;
    font-size: 12px;
    color: #64748b;
    text-transform: uppercase;
    letter-spacing: 0.04em;
}

.report-signature-card__line {
    margin-top: 12px;
    border-bottom: 1px solid #0f172a;
}

@media (max-width: 1100px) {
    .report-fields-grid,
    .report-signatures-grid,
    .report-summary-grid {
        grid-template-columns: 1fr;
    }

    .report-document__hero {
        flex-direction: column;
    }

    .report-document__hero-side {
        width: 100%;
        grid-template-columns: repeat(2, minmax(0, 1fr));
    }
}

@media (max-width: 768px) {
    .report-document {
        padding: 14px;
    }

    .report-document__hero,
    .report-block__header,
    .report-summary-grid,
    .report-fields-grid,
    .report-text-list,
    .report-table-wrap,
    .report-signatures-grid {
        padding-left: 16px;
        padding-right: 16px;
    }

    .report-document__hero-title {
        font-size: 24px;
    }

    .report-document__hero-side {
        grid-template-columns: 1fr;
    }
}

@media (max-width: 960px) {
    .followup-card__grid {
        grid-template-columns: 1fr;
    }
}
</style>

<script>
import _sAssignedEquipments from "@/services/InformationTechnology/EquipmentMaintenanceTasksService";
import _TicEquipmentCharacteristic from "@/services/InformationTechnology/EquimentCharacteristicService";
import _TicEquimentAccessoryService from "../../../services/InformationTechnology/EquimentAccessoryService";
import _TicEquipment from "@/services/InformationTechnology/TicEquipmentService";

export default {
    data() {
        return {
            CgeIDGroup: 0,
            showAddAccessory: false,
            dialogUnassignament: false,
            showComponents: false,
            itemsAccesoryHistory: [],
            formAccDevolution: {},
            modalReport: false,
            reportSelected: null,
            modalDetailsMaintenance: false,
            equipmentSelected: null,
            EayID: null,
            menuHora: false,
            reportMode: 'edit',
            modalReprogram: false,
            reprogramMode: "create", // create | edit
            loadingReprogram: false,
            reprogramForm: this.getDefaultReprogramForm(),
            loadingReport: false,
            modalSignature: false,
            activeSignatureField: null,
            activeSignatureLabel: "",
            report: {
                Procesador: {},
                RAM: [],
                Almacenamiento: [],
                ReportedBySignature: null,
                InfrastructureAnalystSignature: null,
                ITCoordinatorSignature: null
            },
            EditInfo: {
                TypeEquipmentMaintenance: null,
                CgeTypeAssigns: null,
                CgeBrand: null,
                CgeModel: null,
                CgeSerie: null,
                CgeDate: null,
                CgeTypeTenure: null,
                CgeHostname: null,
                CgeAnydesk: null,
                CgeAssigns: null,
            },

            filterEquipmentMaintenance: { DateStart: null, DateEnd: null, StatusMaintenance: null, UsrID: null },
            config: {
                model: {
                    EmdID: "ID",
                    CgeSerie: "string",
                    MaintenanceDate: "date",
                    NameTypeEquipmentMaintenance: "string",
                    NameTypeMaintenance: "string",
                    NameStatusMaintenanceByEquipment: "string"
                },
                service: _sAssignedEquipments,
                headers: [
                    { text: "ID", value: "EmdID", width: 60 },
                    { text: "Serie", value: "CgeSerie", width: 150 },
                    { text: "Fecha Mantenimiento", value: "MaintenanceDate", width: 150 },
                    { text: "Tipo de equipo", value: "NameTypeEquipmentMaintenance", width: 120 },
                    { text: "Tipo Mantenimiento", value: "NameTypeMaintenance", width: 200 },
                    { text: "Estado", value: "NameStatusMaintenanceByEquipment", width: 100 },
                    { text: "Acciones", value: "actionsMainScrud" },
                ]
            },

            filterCharacteristicsOrAccessory: { CgeID: "", },
            configCharacteristics: {
                service: _TicEquipmentCharacteristic,
                model: {
                    EctID: "ID",
                    EctDate: "date",
                },
                headers: [
                    { text: "Nombre", value: "EctCharacteristicsName" },
                    { text: "Valor", value: "EctValueCharacteristics" },
                    { text: "Fecha Adquisición", value: "EctDate" },
                ],
            },

            headersAccesoryHistory: [
                { text: "ID", value: "EayID", sortable: false, width: "40" },
                { text: "Nombre", value: "EayAccessoryName", sortable: false },
                { text: "Marca", value: "EayBrandName", width: 120, sortable: false },
                { text: "Modelo", value: "EayModelName", width: 120, sortable: false },
                { text: "Serie", value: "EaySerie", width: 120, sortable: false },
                { text: "Estado", value: "EayState", width: 70, align: "center", sortable: false },
                { text: "Liberar", value: "EayOptions", width: "70", align: "center", sortable: false },
            ],
            headersRAM: [
                { text: "Software", value: "Software" },
                { text: "Mínimo", value: "Minimo" },
                { text: "Recomendado", value: "Recomendado" },
                { text: "Instalado", value: "Instalado" },
                { text: "Brecha", value: "Brecha" },
                { text: "Acciones", value: "actions", sortable: false }
            ],
            headersAlmacenamiento: [
                { text: "Tipo Unidad", value: "Tipo" },
                { text: "Instalado (GB)", value: "Instalado" },
                { text: "Usado (GB)", value: "Usado" },
                { text: "Uso (%)", value: "Porcentaje" },
                { text: "Acciones", value: "actions", sortable: false }
            ],
        }
    },
    methods: {
        getColorStatusMaintenance(value) {
            const normalized = String(value ?? "").trim().toUpperCase();

            switch (normalized) {
                case "1":
                case "PENDIENTE":
                    return { text: "PENDIENTE", color: "warning" };

                case "2":
                case "EN PROCESO":
                    return { text: "EN PROCESO", color: "blue" };

                case "3":
                case "FINALIZADO":
                    return { text: "FINALIZADO", color: "success" };

                case "4":
                case "VENCIDO":
                    return { text: "VENCIDO", color: "error" };

                case "5":
                case "SOLICITUD PENDIENTE":
                    return { text: "SOLICITUD PENDIENTE", color: "deep-orange" };

                case "6":
                case "SOLICITUD RECHAZADA":
                    return { text: "SOLICITUD RECHAZADA", color: "grey darken-1" };

                case "7":
                case "REPROGRAMACIÓN APROBADA":
                    return { text: "REPROGRAMACIÓN APROBADA", color: "teal" };

                default:
                    return { text: value || "-", color: "grey" };
            }
        },

        getDataEquipmentInModal(item) {
            const assigned = this.resolveAssignedData(item);

            this.filterCharacteristicsOrAccessory.CgeID = item.CgeID;
            this.EditInfo.TypeEquipmentMaintenance = item.TypeEquipmentMaintenance;
            this.EditInfo.CgeTypeAssigns = item.CgeTypeAssigns;
            this.EditInfo.CgeBrand = item.CgeBrand;
            this.EditInfo.CgeModel = item.CgeModel;
            this.EditInfo.CgeSerie = item.CgeSerie;
            this.EditInfo.CgeDate = item.CgeDate;
            this.EditInfo.CgeTypeTenure = item.CgeTypeTenure;
            this.EditInfo.CgeHostname = item.CgeHostname;
            this.EditInfo.CgeAnydesk = item.CgeAnydesk;
            this.EditInfo.CgeAssigns = item.CgeAssigns;

            this.report.CgeID = assigned.cgeId;
            this.report.AssignamentID = assigned.assignamentId;
            this.report.AssignamentStatus = assigned.assignamentStatus;
            this.report.AssignamentDateFrom = assigned.assignamentDateFrom;
            this.report.AssignedUserName = assigned.assignedUserName;
            this.report.AssignedDNI = assigned.assignedDNI;
            this.report.AssignedArea = assigned.assignedArea;
            this.report.AssignedJobTitle = assigned.assignedJobTitle;
            this.report.AssignedManagement = assigned.assignedManagement;

            // SOLO datos reales del asignado
            this.report.Usuario = assigned.assignedUserName;
            this.report.Gerencia = assigned.assignedManagement || assigned.assignedJobTitle;
            this.report.Area = assigned.assignedArea;
            this.report.Cargo = assigned.assignedJobTitle;

            this.report.FechaAtencion = item.MaintenanceDate || item.DateStart || null;
            this.report.Clase = item.NameTypeEquipmentMaintenance || '';
            this.report.Modalidad = item.NameCgeTypeAssigns || '';
            this.report.Serie = item.CgeSerie || '';
            this.report.Marca = item.NameCgeBrand || '';
            this.report.Modelo = item.NameCgeModel || '';
            this.report.FechaAdquisicion = item.CgeDate || null;

            this.setSignatureNames(item);
        },
        async openModalMainScrud(item) {
            if (this.getLogicStatus(item) === 4) {
                this.$fun.alert("El mantenimiento está vencido y ya no puede editarse.", "warning");
                return;
            }

            if (!this.canOpenMaintenance(item)) {
                this.$fun.alert("Debe iniciar el mantenimiento antes de ingresar al detalle.", "warning");
                return;
            }

            this.equipmentSelected = item;
            this.modalDetailsMaintenance = true;
            this.showComponents = false;

            this.report = this.buildDefaultReport();

            this.getDataEquipmentInModal(item);
            this.AsgAccessory(item);

            this.$nextTick(() => {
                if (this.$refs.scrudCharacteristics) {
                    this.$refs.scrudCharacteristics.refresh();
                }
            });

            if (this.hasCreatedReport(item)) {
                this.reportMode = "view";
                await this.loadSavedReport(item);
                return;
            }

            this.reportMode = "edit";

            if (!Array.isArray(this.report.RAM) || !this.report.RAM.length) {
                this.addRamItem();
            }

            if (!Array.isArray(this.report.Almacenamiento) || !this.report.Almacenamiento.length) {
                this.addStorageItem();
            }

            if (this.getLogicStatus(item) === 2) {
                this.loadReportDraft(item);
            }

            this.setAutoReportDateTime();
        },
        updateStatus(item, newStatus) {
            if (!item) {
                this.$fun.alert("Al parecer hubo un error al recuperar el ID del equipo seleccionado.", "warning");
                return;
            }

            let mensaje = `¿Estás seguro de ${newStatus == 2 ? 'iniciar' : 'finalizar'} este mantenimiento?`;

            this.$fun.alert(mensaje, "question")
                .then(r => {
                    if (r.value) {
                        _sAssignedEquipments.updateStatus({ EmdID: item.EmdID, NewStatus: newStatus }, this.$fun.getUserID())
                            .then(result => {
                                if (result.data) {
                                    switch (newStatus) {
                                        case 2:
                                            this.$fun.alert("Mantenimiento iniciado.", "success");
                                            break;
                                        case 3:
                                            this.clearReportDraft(item);
                                            this.$fun.alert("Mantenimiento finalizado.", "success");
                                            break;
                                        default:
                                            break;
                                    }
                                    if (this.modalDetailsMaintenance) {
                                        this.modalDetailsMaintenance = false;
                                    }
                                    this.$refs.scrudMainMaintenance.refresh();
                                    this.openModalMainScrud(item);
                                }
                            })
                            .catch(err => { return; })
                    }
                })
        },
        AsgCharacteristics(row) {
            this.filterCharacteristicsOrAccessory.CgeID = row.CgeID;
            this.CgeIDGroup = row.DedHelper2 ? parseInt(row.DedHelper2) : 0;
            this.dialogCharacteristics = true;
        },
        AsgAccessory(row) {
            this.showAddAccessory = false;
            this.filterCharacteristicsOrAccessory.CgeID = row.CgeID;
            this.loadDevicesHistoryAccesory(() => {
                this.listAccessoriesAvailables(() => this.dialogAccessory = true)
            })
        },
        loadDevicesHistoryAccesory(callback = () => { }) {
            const CgeID = this.filterCharacteristicsOrAccessory.CgeID;
            _TicEquimentAccessoryService.listDevicesHistory({ CgeID, OnlyAsigned: 1 }, this.$fun.getUserID()).then(resp => {
                this.itemsAccesoryHistory = resp.status == 200 ? resp.data : [];
                callback();
            })
        },
        saveOrUpdateHistoryAccesory(history, callback = () => { }) {
            _TicEquimentAccessoryService.SaveHistoryAccessory(history, this.$fun.getUserID()).then((response) => {
                if (response.status == 200) {
                    this.$fun.alert(history.EayStatus == null ? "Accesorio asignado al equipo" : "Accesorio liberado del equipo", "success");
                    this.loadDevicesHistoryAccesory(callback)
                    this.listAccessoriesAvailables();
                }
            });
        },
        listAccessoriesAvailables(callback = () => { }) {
            const params = { EayAccessory: null, Search: "" }
            _TicEquimentAccessoryService.list(params, this.$fun.getUserID()).then(resp => {
                this.itemsAccesoryAvailables = resp.status == 200 ? resp.data.map(item => ({
                    ...item,
                    EayAccessoryFullName: `${item.EayAccessoryName} ${item.EayObservation} ${item.EayBrandName} ${item.EayModelName} ${item.EaySerie}`
                })) : [];
                callback();
            })
        },
        saveAsignacionAccesory() {
            if (this.filterCharacteristicsOrAccessory.CgeID == undefined || this.filterCharacteristicsOrAccessory.CgeID == null || this.filterCharacteristicsOrAccessory.CgeID == "") {
                this.$fun.alert("Seleccione un equipo", "info");
                return;
            }
            if (this.EayID == null || this.EayID == "") {
                this.$fun.alert("Seleccione una accesorio disponible", "info");
                return;
            }

            this.$fun.alert("Asignar Accesorio al equipo seleccionado ?", "question").then((res) => {
                if (res.value) {
                    const history = {
                        AahcID: 0,
                        EayID: this.EayID,
                        CgeID: this.filterCharacteristicsOrAccessory.CgeID,
                        AahObservation: null,
                        EayStatus: null,
                        DateDevolution: null,
                        SecStatus: 1,
                        UsrCreateID: this.$fun.getUserID()
                    }
                    this.saveOrUpdateHistoryAccesory([history], () => this.EayID = null)
                }
            })
        },
        removeAsignacionAccesory(item) {
            this.formAccDevolution = { ...item };
            this.dialogUnassignament = true;
        },
        saveDevolutionAccessory() {
            if (!this.formAccDevolution.EayStateDevolution > 0) {
                this.$fun.alert("Debe seleccionar un estado de devolución", "info");
                return;
            }

            const history = {
                AahcID: this.formAccDevolution.AahcID,
                EayID: this.formAccDevolution.EayID,
                CgeID: this.formAccDevolution.CgeID,
                EayStatus: this.formAccDevolution.EayStateDevolution,
                AahObservation: this.formAccDevolution.AahObservation,
                DateDevolution: new Date(),
                SecStatus: 1,
                UsrCreateID: this.$fun.getUserID()
            }

            this.$fun.alert("Liberar Accesorio del equipo ?", "question").then((res) => {
                if (res.value) {
                    this.saveOrUpdateHistoryAccesory([history], () => {
                        this.formAccDevolution.EayStatusAssignament = 0;
                        this.formAccDevolution.EayState = null;
                        this.dialogUnassignament = false;
                    })
                }
            })
        },
        saveCharacteristics(item) {
            if (item.EctValueCharacteristics == "") {
                this.$fun.alert("Ingresar valor de la característica", "warning");
                return;
            }
            item.UsrCreateID = this.$fun.getUserID();
            item.CgeID = this.filterCharacteristicsOrAccessory.CgeID;
            item.save();
        },
        updateInfoEquipment(item) {
            const equipment = {
                CgeID: this.filterCharacteristicsOrAccessory.CgeID,
                CgeTypeEquipment: this.EditInfo.TypeEquipmentMaintenance,
                CgeTypeAssigns: this.EditInfo.CgeTypeAssigns,
                CgeBrand: this.EditInfo.CgeBrand,
                CgeModel: this.EditInfo.CgeModel,
                CgeSerie: this.EditInfo.CgeSerie ? this.$fun.trimFull(this.EditInfo.CgeSerie.toString(), true) : "",
                CgeAssigns: this.EditInfo.CgeAssigns ? 1 : 0,
                CgeDate: this.EditInfo.CgeDate,
                CgeStatus: item.CgeStatus,
                CgeIDAnt: item.CgeIDAnt,
                SecStatus: item.SecStatus,
                UsrCreateID: item.UsrCreateID,
                CgeTypeTenure: this.EditInfo.CgeTypeTenure,
                // TdtID: null,
                CgeHostname: this.EditInfo.CgeHostname,
                CgeAnydesk: this.EditInfo.CgeAnydesk,
                UsrUpdateID: this.$fun.getUserID(),
                SecUpdate: new Date(),
            };
            _TicEquipment.save(equipment, this.$fun.getUserID())
                .then(result => {
                    if (result.status) {
                        this.$fun.alert("Se actualizaron los datos con éxito.", "success");
                        this.$refs.scrudMainMaintenance.refresh();
                    }
                })
        },
        addRamItem() {
            this.report.RAM.push({
                id: Date.now(),
                Software: '',
                Minimo: '',
                Recomendado: '',
                Instalado: '',
                Brecha: ''
            });
        },

        removeRamItem(item) {
            this.report.RAM = this.report.RAM.filter(x => x.id !== item.id);
        },
        parseMemoryToMB(value) {
            if (value === null || value === undefined) return null;

            const raw = String(value)
                .trim()
                .toUpperCase()
                .replace(',', '.');

            if (!raw) return null;

            const match = raw.match(/^(\d+(?:\.\d+)?)\s*(MB|GB|TB)$/);

            if (!match) return null;

            const amount = parseFloat(match[1]);
            const unit = match[2];

            if (Number.isNaN(amount) || amount < 0) return null;

            const factors = {
                MB: 1,
                GB: 1024,
                TB: 1024 * 1024
            };

            return amount * factors[unit];
        },

        isValidMemory(value) {
            return this.parseMemoryToMB(value) !== null;
        },

        calculateRamGap(item) {
            const recomendado = this.parseMemoryToMB(item.Recomendado);
            const instalado = this.parseMemoryToMB(item.Instalado);

            if (recomendado === null || instalado === null) return '';

            return instalado < recomendado ? 'Extender RAM' : 'OK';
        },

        updateRamGap(item) {
            item.Brecha = this.calculateRamGap(item);
        },

        syncAllRamGaps() {
            (this.report.RAM || []).forEach(item => {
                item.Brecha = this.calculateRamGap(item);
            });
        },
        addStorageItem() {
            this.report.Almacenamiento.push({
                id: Date.now(),
                Tipo: '',
                Instalado: '',
                Usado: '',
                Porcentaje: ''
            });
        },

        removeStorageItem(item) {
            this.report.Almacenamiento = this.report.Almacenamiento.filter(x => x.id !== item.id);
        },
        parseStorageNumber(value) {
            if (value === null || value === undefined) return null;

            const raw = String(value)
                .trim()
                .replace(',', '.');

            if (!raw) return null;

            const match = raw.match(/^\d+(\.\d+)?$/);
            if (!match) return null;

            const number = parseFloat(raw);

            if (Number.isNaN(number) || number < 0) return null;

            return number;
        },

        isValidStorageNumber(value) {
            return this.parseStorageNumber(value) !== null;
        },

        calculateStoragePercentage(item) {
            const instalado = this.parseStorageNumber(item.Instalado);
            const usado = this.parseStorageNumber(item.Usado);

            if (instalado === null || usado === null) return '';
            if (instalado <= 0) return '';
            if (usado > instalado) return '';

            const percentage = (usado / instalado) * 100;

            return percentage.toFixed(2);
        },

        updateStoragePercentage(item) {
            item.Porcentaje = this.calculateStoragePercentage(item);
        },

        syncAllStoragePercentages() {
            (this.report.Almacenamiento || []).forEach(item => {
                item.Porcentaje = this.calculateStoragePercentage(item);
            });
        },
        isFilled(value) {
            return value !== null && value !== undefined && value !== '';
        },
        countFields(obj = {}, ignoreKeys = []) {
            let total = 0;
            let filled = 0;

            Object.keys(obj).forEach(key => {
                if (ignoreKeys.includes(key)) return;

                total++;

                if (this.isFilled(obj[key])) {
                    filled++;
                }
            });

            return { total, filled };
        },

        countArrayFields(arr = [], fields = []) {
            let total = 0;
            let filled = 0;

            arr.forEach(item => {
                fields.forEach(field => {
                    total++;

                    if (this.isFilled(item[field])) {
                        filled++;
                    }
                });
            });

            return { total, filled };
        },
        buildMaintenanceReportPayload() {
            const now = new Date();
            const userId = this.$fun.getUserID();

            return {
                // Identificadores
                RptID: this.report.RptID || 0,
                EmdID: this.equipmentSelected?.EmdID,

                // Información del usuario y área de mantenimiento
                Management: this.report.Gerencia || this.report.Cargo || null,
                AreaName: this.report.Area || null,
                UserName: this.report.Usuario || null,
                JobTitle: this.report.Cargo || null,
                ServiceDate: this.report.FechaAtencion || null,

                // Información del equipo
                EquipmentClass: this.report.Clase || null,
                Modality: this.report.Modalidad || null,
                Brand: this.report.Marca || null,
                ModelEquipment: this.report.Modelo || null,
                SerialNumber: this.report.Serie || null,
                AcquisitionDate: this.report.FechaAdquisicion || null,

                // Procesador
                ProcessorManufacturer: this.report.Procesador?.Fabricante || null,
                ProcessorType: this.report.Procesador?.Tipo || null,
                ProcessorGeneration: this.report.Procesador?.Generacion || null,
                ProcessorSpeed: this.report.Procesador?.Velocidad || null,
                ProcessorObservation: this.report.Procesador?.Observacion || null,

                // Notas
                RAMNote: this.report.RAMNota || null,
                StorageNote: this.report.AlmacenamientoNota || null,

                // Recomendaciones
                Recommendations: this.report.Recomendaciones || null,

                // Información del reporte
                ReportedFailure: this.report.FallaReportada || null,
                FailureType: this.report.TipoFalla || null,
                ReportDate: this.report.FechaReporte || null,
                ReportTime: this.report.HoraReporte || null,
                ReportedBy: this.report.ReportadoPor || null,
                InfrastructureAnalystName: this.report.InfrastructureAnalystName || '',
                ITCoordinatorName: this.report.ITCoordinatorName || '',

                // Firmas
                ReportedBySignature: this.report.ReportedBySignature || null,
                InfrastructureAnalystSignature: this.report.InfrastructureAnalystSignature || null,
                ITCoordinatorSignature: this.report.ITCoordinatorSignature || null,

                // Datos adicionales para análisis y reportes futuros
                ProblemFound: this.report.ProblemaEncontrado || null,
                ProblemCategory: this.report.CategoriaProblema || null,
                ActionsTaken: this.report.AccionesTomadas || null,
                FinalObservations: this.report.ObservacionesFinales || null,

                // Nuevos campos
                CgeID: this.report.CgeID ?? this.equipmentSelected?.CgeID ?? null,
                AssignamentID: this.report.AssignamentID ?? null,
                AssignamentStatus: this.report.AssignamentStatus ?? null,
                AssignamentDateFrom: this.report.AssignamentDateFrom || null,
                AssignedUserName: this.report.AssignedUserName || this.report.Usuario || null,
                AssignedDNI: this.report.AssignedDNI || null,
                AssignedArea: this.report.AssignedArea || this.report.Area || null,
                AssignedJobTitle: this.report.AssignedJobTitle || this.report.Cargo || null,
                AssignedManagement: this.report.AssignedManagement || this.report.AssignedJobTitle || this.report.Cargo || null,

                // Campos de control
                SecStatus: 1,
                UsrCreateID: userId,
                SecCreate: now,
                UsrUpdateID: null,
                SecUpdate: null,

                // Detalles de RAM y Almacenamiento
                TicEquipmentMaintenanceReportRAMs: (this.report.RAM || []).map(item => ({
                    RamID: 0,
                    SoftwareName: item.Software || null,
                    MinimumRequirement: item.Minimo || null,
                    RecommendedRequirement: item.Recomendado || null,
                    InstalledCapacity: item.Instalado || null,
                    Gap: this.calculateRamGap(item) || null,
                    SecStatus: 1,
                    UsrCreateID: userId,
                    SecCreate: now,
                    UsrUpdateID: null,
                    SecUpdate: null
                })),

                // Almacenamiento
                TicEquipmentMaintenanceReportStorages: (this.report.Almacenamiento || []).map(item => ({
                    RstID: 0,
                    StorageType: item.Tipo || null,
                    InstalledCapacity: item.Instalado || null,
                    UsedCapacity: item.Usado || null,
                    UsagePercentage: this.calculateStoragePercentage(item) || null,
                    SecStatus: 1,
                    UsrCreateID: userId,
                    SecCreate: now,
                    UsrUpdateID: null,
                    SecUpdate: null
                }))
            };
        },
        async saveReportMaintenance() {
            if (!this.equipmentSelected?.EmdID) {
                this.$fun.alert("No se encontró el detalle del mantenimiento.", "warning");
                return;
            }

            this.setAutoReportDateTime();
            this.syncAllRamGaps();
            this.syncAllStoragePercentages();

            if (!this.validateReportFields()) return;

            const confirmation = await this.$fun.alert("¿Estás seguro de generar el reporte y finalizar este mantenimiento?", "question");

            if (!confirmation.value) return;

            const payload = this.buildMaintenanceReportPayload();

            try {
                const result = await _sAssignedEquipments.saveReportMaintenance(payload, this.$fun.getUserID());

                if (result?.status === 200 || result?.data) {
                    this.clearReportDraft(this.equipmentSelected);
                    this.modalDetailsMaintenance = false;
                    this.$fun.alert("Reporte registrado y mantenimiento finalizado.", "success");
                    this.$refs.scrudMainMaintenance.refresh();
                }
            } catch (error) {
                this.$fun.alert(
                    error?.response?.data?.Message ||
                    error?.response?.data?.message ||
                    error?.response?.data ||
                    "Ocurrió un error al guardar el reporte.",
                    "error"
                )
            }
        },

        validateReportFields() {
            const r = this.report;
            const errors = [];

            const requiredFields = [
                { key: "Gerencia", label: "Gerencia" },
                { key: "Area", label: "Área" },
                { key: "Usuario", label: "Usuario" },
                { key: "Cargo", label: "Cargo" },
                { key: "FechaAtencion", label: "Fecha de atención" },
                { key: "Clase", label: "Clase" },
                { key: "Modalidad", label: "Modalidad" },
                { key: "Marca", label: "Marca" },
                { key: "Modelo", label: "Modelo" },
                { key: "Serie", label: "Serie" },
                { key: "FechaAdquisicion", label: "Fecha de adquisición" },
                { key: "FallaReportada", label: "Falla reportada" },
                { key: "TipoFalla", label: "Tipo de falla" },
                { key: "ReportadoPor", label: "Reportado por" },
                { key: "FechaReporte", label: "Fecha de reporte" },
                { key: "HoraReporte", label: "Hora de reporte" },
                { key: "ProblemaEncontrado", label: "Detalle del problema" },
                { key: "CategoriaProblema", label: "Categoría del problema" },
                { key: "AccionesTomadas", label: "Acciones tomadas" },
                { key: "ObservacionesFinales", label: "Observaciones finales" },
                { key: "Recomendaciones", label: "Recomendaciones" },
            ];

            requiredFields.forEach(field => {
                if (!this.isFilled(r[field.key])) {
                    errors.push(`- ${field.label}`);
                }
            });

            // Procesador
            const requiredProcessorFields = [
                { key: "Fabricante", label: "Procesador - Fabricante" },
                { key: "Tipo", label: "Procesador - Tipo" },
                { key: "Generacion", label: "Procesador - Generación" },
                { key: "Velocidad", label: "Procesador - Velocidad" },
                { key: "Observacion", label: "Procesador - Observación" },
            ];

            requiredProcessorFields.forEach(field => {
                if (!this.isFilled(r.Procesador[field.key])) {
                    errors.push(`- ${field.label}`);
                }
            });

            // RAM
            if (!r.RAM.length) {
                errors.push("- Debe registrar al menos una fila en Memoria RAM");
            } else {
                r.RAM.forEach((item, index) => {
                    if (!this.isFilled(item.Software)) {
                        errors.push(`- RAM fila ${index + 1}: Software`);
                    }

                    if (!this.isFilled(item.Minimo)) {
                        errors.push(`- RAM fila ${index + 1}: Mínimo`);
                    }

                    if (!this.isFilled(item.Recomendado)) {
                        errors.push(`- RAM fila ${index + 1}: Recomendado`);
                    } else if (!this.isValidMemory(item.Recomendado)) {
                        errors.push(`- RAM fila ${index + 1}: Recomendado inválido. Use 512 MB, 1 GB, 4 GB`);
                    }

                    if (!this.isFilled(item.Instalado)) {
                        errors.push(`- RAM fila ${index + 1}: Instalado`);
                    } else if (!this.isValidMemory(item.Instalado)) {
                        errors.push(`- RAM fila ${index + 1}: Instalado inválido. Use 512 MB, 1 GB, 16 GB`);
                    }

                    if (this.isValidMemory(item.Recomendado) && this.isValidMemory(item.Instalado)) {
                        item.Brecha = this.calculateRamGap(item);
                    } else {
                        item.Brecha = '';
                    }
                });
            }
            if (!this.isFilled(r.RAMNota)) {
                errors.push("- Observación de Memoria RAM");
            }

            // Almacenamiento
            if (!r.Almacenamiento.length) {
                errors.push("- Debe registrar al menos una fila en Almacenamiento");
            } else {
                r.Almacenamiento.forEach((item, index) => {
                    if (!this.isFilled(item.Tipo)) {
                        errors.push(`- Almacenamiento fila ${index + 1}: Tipo`);
                    }

                    if (!this.isFilled(item.Instalado)) {
                        errors.push(`- Almacenamiento fila ${index + 1}: Instalado`);
                    } else if (!this.isValidStorageNumber(item.Instalado)) {
                        errors.push(`- Almacenamiento fila ${index + 1}: Instalado inválido. Use valores como 256, 512, 1024`);
                    } else if (this.parseStorageNumber(item.Instalado) <= 0) {
                        errors.push(`- Almacenamiento fila ${index + 1}: Instalado debe ser mayor a 0`);
                    }

                    if (!this.isFilled(item.Usado)) {
                        errors.push(`- Almacenamiento fila ${index + 1}: Usado`);
                    } else if (!this.isValidStorageNumber(item.Usado)) {
                        errors.push(`- Almacenamiento fila ${index + 1}: Usado inválido. Use valores como 92, 120.5`);
                    }

                    const instalado = this.parseStorageNumber(item.Instalado);
                    const usado = this.parseStorageNumber(item.Usado);

                    if (instalado !== null && usado !== null && usado > instalado) {
                        errors.push(`- Almacenamiento fila ${index + 1}: Usado no puede ser mayor que Instalado`);
                    }

                    if (
                        this.isValidStorageNumber(item.Instalado) &&
                        this.isValidStorageNumber(item.Usado) &&
                        this.parseStorageNumber(item.Instalado) > 0 &&
                        this.parseStorageNumber(item.Usado) <= this.parseStorageNumber(item.Instalado)
                    ) {
                        item.Porcentaje = this.calculateStoragePercentage(item);
                    } else {
                        item.Porcentaje = '';
                    }
                });
            }

            if (!this.isFilled(r.AlmacenamientoNota)) {
                errors.push("- Observación de Almacenamiento");
            }

            if (errors.length) {
                this.$fun.alert(
                    `Complete los campos obligatorios antes de generar el reporte:\n\n${errors.join("\n")}`,
                    "warning"
                );
                return false;
            }

            return true;
        },
        buildDefaultReport() {
            return {
                RptID: 0,

                Gerencia: '',
                Area: '',
                Usuario: '',
                Cargo: '',
                FechaAtencion: null,

                Clase: '',
                Modalidad: '',
                Marca: '',
                Modelo: '',
                Serie: '',
                FechaAdquisicion: null,

                CgeID: null,
                AssignamentID: null,
                AssignamentStatus: null,
                AssignamentDateFrom: null,
                AssignedUserName: '',
                AssignedDNI: '',
                AssignedArea: '',
                AssignedJobTitle: '',
                AssignedManagement: '',

                Procesador: {
                    Fabricante: '',
                    Tipo: '',
                    Generacion: '',
                    Velocidad: '',
                    Observacion: ''
                },

                RAM: [],
                RAMNota: '',

                Almacenamiento: [],
                AlmacenamientoNota: '',

                Recomendaciones: '',

                FallaReportada: '',
                TipoFalla: '',
                FechaReporte: null,
                HoraReporte: null,
                ReportadoPor: '',
                InfrastructureAnalystName: '',
                ITCoordinatorName: '',

                ProblemaEncontrado: '',
                CategoriaProblema: '',
                AccionesTomadas: '',
                ObservacionesFinales: '',
                ReportedBySignature: null,
                InfrastructureAnalystSignature: null,
                ITCoordinatorSignature: null,
            };
        },
        getReportDraftKey(item = null) {
            const target = item || this.equipmentSelected;

            if (!target || !target.EmdID) return null;

            return `maintenance_report_draft_${target.EmdID}`;
        },

        getEditableDraftData() {
            return {
                Procesador: { ...this.report.Procesador },
                RAM: Array.isArray(this.report.RAM) ? [...this.report.RAM] : [],
                RAMNota: this.report.RAMNota,

                Almacenamiento: Array.isArray(this.report.Almacenamiento)
                    ? [...this.report.Almacenamiento]
                    : [],
                AlmacenamientoNota: this.report.AlmacenamientoNota,

                Recomendaciones: this.report.Recomendaciones,

                FallaReportada: this.report.FallaReportada,
                TipoFalla: this.report.TipoFalla,
                FechaReporte: this.report.FechaReporte,
                HoraReporte: this.report.HoraReporte,

                ProblemaEncontrado: this.report.ProblemaEncontrado,
                CategoriaProblema: this.report.CategoriaProblema,
                AccionesTomadas: this.report.AccionesTomadas,
                ObservacionesFinales: this.report.ObservacionesFinales,

                // Firmas (no se guardan en el draft, pero se incluyen para mantener la estructura del reporte)
                ReportedBySignature: this.report.ReportedBySignature,
                InfrastructureAnalystSignature: this.report.InfrastructureAnalystSignature,
                ITCoordinatorSignature: this.report.ITCoordinatorSignature,
            };
        },

        saveReportDraft() {
            if (this.equipmentSelected?.StatusMaintenance !== 2) return;

            const key = this.getReportDraftKey();

            if (!key) {
                this.$fun.alert("No se pudo identificar el mantenimiento para guardar el avance.", "warning");
                return;
            }

            const payload = {
                EmdID: this.equipmentSelected?.EmdID,
                savedAt: new Date().toISOString(),
                report: this.getEditableDraftData(),
            };

            localStorage.setItem(key, JSON.stringify(payload));
            this.$fun.alert("Avance guardado localmente.", "success");
        },

        loadReportDraft(item = null) {
            const target = item || this.equipmentSelected;

            if (Number(target?.StatusMaintenance) !== 2) return;

            const key = this.getReportDraftKey(target);
            if (!key) return;

            const draftRaw = localStorage.getItem(key);
            if (!draftRaw) return;

            try {
                const draft = JSON.parse(draftRaw);

                if (!draft || !draft.report) return;

                const draftReport = draft.report;

                this.report = {
                    ...this.report,
                    ...draftReport,
                    Procesador: {
                        ...this.report.Procesador,
                        ...(draftReport.Procesador || {})
                    },
                    RAM: Array.isArray(draftReport.RAM) ? draftReport.RAM : [],
                    Almacenamiento: Array.isArray(draftReport.Almacenamiento)
                        ? draftReport.Almacenamiento
                        : [],
                };

                this.$fun.alert("Se cargó el avance guardado de este mantenimiento.", "info");
            } catch (error) {
                console.error("Error al cargar borrador del reporte:", error);
            }
        },

        clearReportDraft(item = null) {
            const key = this.getReportDraftKey(item);

            if (!key) return;

            localStorage.removeItem(key);
        },
        closeMaintenanceModal() {
            if (Number(this.equipmentSelected?.StatusMaintenance) === 2) {
                this.saveReportDraft();
            }

            this.modalDetailsMaintenance = false;
        },
        canOpenMaintenance(item) {
            return [2, 3].includes(this.getLogicStatus(item));
        },
        isEditableMaintenance(item = this.equipmentSelected) {
            return this.getLogicStatus(item) === 2;
        },
        hasCreatedReport(item = this.equipmentSelected) {
            return !!(item?.HasReportCreated || item?.RptID);
        },
        canEditReport(item = this.equipmentSelected) {
            return this.isEditableMaintenance(item) && !this.hasCreatedReport(item);
        },
        isReportReadOnly(item = this.equipmentSelected) {
            return this.hasCreatedReport(item);
        },
        async loadSavedReport(item = this.equipmentSelected) {
            if (!item?.EmdID) return;

            this.loadingReport = true;

            const result = await _sAssignedEquipments.getReportByID(item.EmdID, this.$fun.getUserID());

            try {

                const apiReport = result?.data || {};
                const mappedReport = this.mapMaintenanceReportToForm(apiReport);

                this.report = {
                    ...this.report,
                    ...mappedReport,
                    ReportadoPor:
                        mappedReport.ReportadoPor ||
                        this.report.ReportadoPor ||
                        item?.FullNameSupport ||
                        '',
                    InfrastructureAnalystName:
                        mappedReport.InfrastructureAnalystName ||
                        this.report.InfrastructureAnalystName ||
                        item?.InfrastructureAnalystName ||
                        '',
                    ITCoordinatorName:
                        mappedReport.ITCoordinatorName ||
                        this.report.ITCoordinatorName ||
                        item?.ITCoordinatorName ||
                        '',
                };
            } catch (error) {
                this.$fun.alert(
                    "No se pudo cargar el reporte generado de este mantenimiento.",
                    "error"
                );
            } finally {
                this.loadingReport = false;
            }
        },
        mapMaintenanceReportToForm(apiReport = {}) {
            const ramList =
                apiReport.TicEquipmentMaintenanceReportRAMs ||
                apiReport.RAMs ||
                [];

            const storageList =
                apiReport.TicEquipmentMaintenanceReportStorages ||
                apiReport.Storages ||
                [];

            return {
                ...this.buildDefaultReport(),

                RptID: apiReport.RptID || 0,

                // Nuevos campos
                CgeID: apiReport.CgeID ?? null,
                AssignamentID: apiReport.AssignamentID ?? null,
                AssignamentStatus: apiReport.AssignamentStatus ?? null,
                AssignamentDateFrom: apiReport.AssignamentDateFrom || null,
                AssignedUserName: apiReport.AssignedUserName || '',
                AssignedDNI: apiReport.AssignedDNI || '',
                AssignedArea: apiReport.AssignedArea || '',
                AssignedJobTitle: apiReport.AssignedJobTitle || '',
                AssignedManagement: apiReport.AssignedManagement || '',

                // Datos visibles: prioriza los nuevos campos guardados
                Gerencia: apiReport.AssignedManagement || apiReport.AssignedJobTitle || apiReport.Management || apiReport.JobTitle || '',
                Area: apiReport.AssignedArea || apiReport.AreaName || '',
                Usuario: apiReport.AssignedUserName || apiReport.UserName || '',
                Cargo: apiReport.AssignedJobTitle || apiReport.JobTitle || '',
                FechaAtencion: apiReport.ServiceDate || apiReport.DateStart || null,

                Clase: apiReport.EquipmentClass || '',
                Modalidad: apiReport.Modality || '',
                Marca: apiReport.Brand || '',
                Modelo: apiReport.ModelEquipment || '',
                Serie: apiReport.SerialNumber || '',
                FechaAdquisicion: apiReport.AcquisitionDate || null,

                Procesador: {
                    Fabricante: apiReport.ProcessorManufacturer || '',
                    Tipo: apiReport.ProcessorType || '',
                    Generacion: apiReport.ProcessorGeneration || '',
                    Velocidad: apiReport.ProcessorSpeed || '',
                    Observacion: apiReport.ProcessorObservation || '',
                },

                RAM: Array.isArray(ramList)
                    ? ramList.map((item, index) => ({
                        id: item.RamID || index + 1,
                        Software: item.SoftwareName || '',
                        Minimo: item.MinimumRequirement || '',
                        Recomendado: item.RecommendedRequirement || '',
                        Instalado: item.InstalledCapacity || '',
                        Brecha: item.Gap || '',
                    }))
                    : [],

                RAMNota: apiReport.RAMNote || '',

                Almacenamiento: Array.isArray(storageList)
                    ? storageList.map((item, index) => ({
                        id: item.RstID || index + 1,
                        Tipo: item.StorageType || '',
                        Instalado: item.InstalledCapacity || '',
                        Usado: item.UsedCapacity || '',
                        Porcentaje: item.UsagePercentage || '',
                    }))
                    : [],

                // Notas y recomendaciones
                AlmacenamientoNota: apiReport.StorageNote || '',
                Recomendaciones: apiReport.Recommendations || '',

                // Información del reporte
                FallaReportada: apiReport.ReportedFailure || '',
                TipoFalla: apiReport.FailureType || '',
                FechaReporte: apiReport.ReportDate || null,
                HoraReporte: apiReport.ReportTime || null,
                ReportadoPor: apiReport.ReportedBy || this.equipmentSelected?.FullNameSupport || '',
                InfrastructureAnalystName: apiReport.InfrastructureAnalystName || this.equipmentSelected?.InfrastructureAnalystName || '',
                ITCoordinatorName: apiReport.ITCoordinatorName || this.equipmentSelected?.ITCoordinatorName || '',

                // Firmas
                ReportedBySignature: apiReport.ReportedBySignature || null,
                InfrastructureAnalystSignature: apiReport.InfrastructureAnalystSignature || null,
                ITCoordinatorSignature: apiReport.ITCoordinatorSignature || null,

                // Datos adicionales para análisis y reportes futuros
                ProblemaEncontrado: apiReport.ProblemFound || '',
                CategoriaProblema: apiReport.ProblemCategory || '',
                AccionesTomadas: apiReport.ActionsTaken || '',
                ObservacionesFinales: apiReport.FinalObservations || '',
            };
        },
        inputDisabled() {
            return this.reportMode === 'view';
        },
        getRamGapColor(value) {
            switch (value) {
                case 'OK':
                    return 'success';
                case 'Extender RAM':
                    return 'warning';
                default:
                    return 'grey';
            }
        },
        formatHour(value) {
            if (!value) return '';

            const raw = String(value).trim();

            // Acepta HH:mm o HH:mm:ss
            const match = raw.match(/^(\d{2}):(\d{2})(?::\d{2})?$/);
            if (match) {
                return `${match[1]}:${match[2]}`;
            }

            return raw;
        },

        setAutoReportDateTime() {
            const now = new Date();

            if (!this.report.FechaReporte) {
                this.report.FechaReporte = now.toISOString().slice(0, 10);
            }

            if (!this.report.HoraReporte) {
                this.report.HoraReporte = now.toTimeString().slice(0, 5);
            }
        },
        resolveAssignedData(item = {}) {
            return {
                cgeId: item.CgeID ?? null,
                assignamentId: item.AssignamentID ?? item.EanID ?? null,
                assignamentStatus: item.AssignamentStatus ?? item.EanStatus ?? null,
                assignamentDateFrom: item.AssignamentDateFrom || item.EanDateFrom || null,

                assignedUserName:
                    item.AssignedUserName ||
                    item.NtpFullName ||
                    '',

                assignedDNI:
                    item.AssignedDNI ||
                    item.PrsDocumentNumber ||
                    '',

                assignedArea:
                    item.AssignedArea ||
                    '',

                assignedJobTitle:
                    item.AssignedJobTitle ||
                    '',

                assignedManagement:
                    item.AssignedManagement ||
                    item.AssignedJobTitle ||
                    '',

                reportedBy:
                    item.FullNameSupport ||
                    item.ReportedBy ||
                    ''
            };
        },
        setSignatureNames(source = {}) {
            this.report.ReportadoPor =
                source.FullNameSupport ||
                source.ReportedBy ||
                this.report.ReportadoPor ||
                this.equipmentSelected?.FullNameSupport ||
                '';

            this.report.InfrastructureAnalystName =
                source.InfrastructureAnalystName ||
                this.report.InfrastructureAnalystName ||
                this.equipmentSelected?.InfrastructureAnalystName ||
                '';

            this.report.ITCoordinatorName =
                source.ITCoordinatorName ||
                this.report.ITCoordinatorName ||
                this.equipmentSelected?.ITCoordinatorName ||
                '';
        },
        canViewGeneratedReport(row) {
            return Number(row?.StatusMaintenance) === 3 && this.hasCreatedReport(row);
        },

        async openReportModal(row) {
            try {
                const { data } = await _sAssignedEquipments.getReportByID(
                    row.EmdID,
                    this.$fun.getUserID()
                );

                this.reportSelected = Array.isArray(data) ? data[0] || null : data || null;

                if (!this.reportSelected) {
                    this.$fun.alert("No se encontró información del reporte.", "warning");
                    return;
                }

                this.modalReport = true;
            } catch (error) {
                this.$fun.alert("No se pudo obtener el reporte del equipo.", "error");
            }
        },
        parseReportList(value) {
            if (Array.isArray(value)) return value;
            if (!value) return [];

            try {
                return typeof value === "string" ? JSON.parse(value) : [];
            } catch {
                return [];
            }
        },

        formatOnlyDate(value) {
            if (!value) return "—";
            return String(value).split("T")[0];
        },

        formatDisplayValue(value) {
            if (value === null || value === undefined || value === "") return "—";
            return value;
        },

        formatOnlyTime(value) {
            if (!value) return "—";

            if (typeof value === "string") {
                return value.length >= 5 ? value.slice(0, 5) : value;
            }

            return String(value);
        },

        getAssignamentStatusText(value) {
            const status = Number(value);

            switch (status) {
                case 1: return "Activo";
                case 2: return "Finalizado";
                case 3: return "Liberado";
                case 4: return "Anulado";
                default: return this.formatDisplayValue(value);
            }
        },
        normalizePercentageValue(value) {
            if (value === null || value === undefined || value === '') return NaN;

            const cleaned = String(value)
                .replace('%', '')
                .replace(',', '.')
                .trim();

            return parseFloat(cleaned);
        },

        getStoragePercentageColor(value) {
            const percentage = this.normalizePercentageValue(value);

            if (Number.isNaN(percentage)) return 'grey';
            if (percentage >= 0 && percentage <= 50) return 'success';
            if (percentage > 50 && percentage <= 80) return 'warning';
            if (percentage > 80 && percentage <= 100) return 'error';

            return 'grey';
        },

        formatStoragePercentage(value) {
            const percentage = this.normalizePercentageValue(value);

            if (Number.isNaN(percentage)) return '—';

            return `${percentage}%`;
        },
        async openModalReprogram(row) {
            if (!row) {
                this.$fun.alert("No se pudo obtener la información del mantenimiento.", "warning");
                return;
            }

            const baseForm = {
                ...this.getDefaultReprogramForm(),
                MdrID: 0,
                EmdID: row.EmdID,
                StatusReprogram: 5,
                SolicitedDate: new Date(),
                SolicitedByUserID: this.$fun.getUserID(),
                ApprovedDate: null,
                ApprovedByUserID: null,
                ReasonReprogramType: 0,
                ReasonReprogramDetail: "",
                PreviousScheduledDate: row.MaintenanceDateByDetail || row.MaintenanceDate,
                ReprogrammedDate: null,
                IsCurrent: 1,
                ReasonRejection: "-",
                SecStatus: 1,
                UsrCreateID: this.$fun.getUserID(),
                SecCreate: new Date(),
                UsrUpdateID: null,
                SecUpdate: null,
                Operation: null,
                CgeSerie: row.CgeSerie || "",
                NameStatusMaintenance: this.getColorStatusMaintenance(row.StatusMaintenance).text,
                NameStatusReprogram: "",
                MaintenanceDateStart: row.MaintenanceDateStart,
                MaintenanceDateEnd: row.MaintenanceDateEnd
            };

            if (this.getLogicStatus(row) === 4) {
                this.reprogramMode = "create";
                this.reprogramForm = baseForm;
                this.modalReprogram = true;
                return;
            }

            if (this.getLogicStatus(row) === 5) {
                this.reprogramMode = "edit";
                this.loadingReprogram = true;

                try {
                    const result = await _sAssignedEquipments.getCurrentReprogramByEmdID(
                        row.EmdID,
                        this.$fun.getUserID()
                    );

                    const current = Array.isArray(result?.data) ? result.data[0] : result?.data;

                    if (!current) {
                        this.$fun.alert("No se encontró la reprogramación pendiente para editar.", "warning");
                        return;
                    }

                    this.reprogramForm = {
                        ...baseForm,
                        MdrID: current.MdrID || 0,
                        SolicitedDate: current.SolicitedDate || baseForm.SolicitedDate,
                        SolicitedByUserID: current.SolicitedByUserID || baseForm.SolicitedByUserID,
                        ApprovedDate: current.ApprovedDate || null,
                        ApprovedByUserID: current.ApprovedByUserID || null,
                        ReasonReprogramType: current.ReasonReprogramType || 0,
                        ReasonReprogramDetail: current.ReasonReprogramDetail || "",
                        PreviousScheduledDate: current.PreviousScheduledDate || baseForm.PreviousScheduledDate,
                        ReprogrammedDate: current.ReprogrammedDate || null,
                        IsCurrent: current.IsCurrent ?? 1,
                        ReasonRejection: current.ReasonRejection || "",
                        SecStatus: current.SecStatus ?? 1,
                        UsrCreateID: current.UsrCreateID || baseForm.UsrCreateID,
                        SecCreate: current.SecCreate || baseForm.SecCreate,
                        UsrUpdateID: this.$fun.getUserID(),
                        SecUpdate: new Date(),
                        Operation: "U",
                        NameStatusReprogram: current.NameStatusReprogram || "SOLICITUD PENDIENTE"
                    };

                    this.modalReprogram = true;
                } catch (error) {
                    this.$fun.alert("No se pudo cargar la reprogramación pendiente.", "error");
                } finally {
                    this.loadingReprogram = false;
                }
            }
        },

        closeModalReprogram() {
            this.modalReprogram = false;
            this.reprogramMode = "create";
            this.loadingReprogram = false;
            this.reprogramForm = this.getDefaultReprogramForm();
        },

        async saveReprogram() {
            if (!this.reprogramForm.EmdID) {
                this.$fun.alert("No se encontró el mantenimiento seleccionado.", "warning");
                return;
            }

            if (!this.reprogramForm.ReprogrammedDate) {
                this.$fun.alert("Debe ingresar la fecha de reprogramación.", "warning");
                return;
            }

            if (!this.reprogramForm.ReasonReprogramType) {
                this.$fun.alert("Debe seleccionar un motivo de reprogramación.", "warning");
                return;
            }

            if (!this.reprogramForm.ReasonReprogramDetail || !this.reprogramForm.ReasonReprogramDetail.trim()) {
                this.$fun.alert("Debe ingresar el detalle de la reprogramación.", "warning");
                return;
            }

            if (
                this.reprogramForm.PreviousScheduledDate &&
                new Date(this.reprogramForm.ReprogrammedDate) <= new Date(this.reprogramForm.PreviousScheduledDate)
            ) {
                this.$fun.alert("La nueva fecha debe ser mayor a la fecha programada anterior.", "warning");
                return;
            }

            const isEdit = Number(this.reprogramForm.MdrID || 0) > 0;

            const confirm = await this.$fun.alert(
                isEdit
                    ? "¿Desea actualizar esta solicitud de reprogramación?"
                    : "¿Desea solicitar la reprogramación de este mantenimiento?",
                "question"
            );

            if (!confirm.value) return;

            const newDate = this.$moment(this.reprogramForm.ReprogrammedDate).format("YYYY-MM-DD")
            const start = this.$moment(this.reprogramForm.MaintenanceDateStart).format("YYYY-MM-DD")
            const end = this.$moment(this.reprogramForm.MaintenanceDateEnd).format("YYYY-MM-DD")

            if (newDate < start || newDate > end) {
                this.$fun.alert(
                    `La fecha seleccionada está fuera del rango permitido del grupo (${this.$moment(start).format("DD/MM/YYYY")} - ${this.$moment(end).format("DD/MM/YYYY")}).`,
                    "warning"
                )
                return
            }

            const payload = this.buildReprogramPayload(
                isEdit ? "U" : null,
                {
                    StatusReprogram: 5,
                    ApprovedDate: null,
                    ApprovedByUserID: null,
                    ReasonRejection: isEdit ? "" : "-"
                }
            );

            this.loadingReprogram = true;

            try {
                const result = await _sAssignedEquipments.saveReprogramMaintenance(
                    payload,
                    this.$fun.getUserID()
                );

                if (result?.status === 200 || result?.data) {
                    this.$fun.alert(
                        isEdit
                            ? "La reprogramación fue actualizada correctamente."
                            : "La solicitud de reprogramación fue enviada correctamente.",
                        "success"
                    );

                    this.closeModalReprogram();
                    this.$refs.scrudMainMaintenance.refresh();
                }
            } catch (error) {
                this.$fun.alert(
                    error?.response?.data?.Message ||
                    error?.response?.data?.message ||
                    error?.response?.data ||
                    "No se pudo guardar la reprogramación.",
                    "warning"
                );
            } finally {
                this.loadingReprogram = false;
            }
        },
        getDefaultReprogramForm() {
            return {
                MdrID: 0,
                EmdID: 0,
                StatusReprogram: 5,
                SolicitedDate: null,
                SolicitedByUserID: null,
                ApprovedDate: null,
                ApprovedByUserID: null,
                ReasonReprogramType: 0,
                ReasonReprogramDetail: "",
                PreviousScheduledDate: null,
                ReprogrammedDate: null,
                IsCurrent: 1,
                ReasonRejection: "",
                SecStatus: 1,
                UsrCreateID: null,
                SecCreate: null,
                UsrUpdateID: null,
                SecUpdate: null,
                Operation: null,

                // visual
                CgeSerie: "",
                NameStatusMaintenance: "",
                NameStatusReprogram: "",

                MaintenanceDateStart: null,
                MaintenanceDateEnd: null,
            };
        },
        buildReprogramPayload(operation = null, extra = {}) {
            const now = new Date();
            const userId = this.$fun.getUserID();

            const form = {
                ...this.reprogramForm,
                ...extra
            };

            const isInsert = Number(form.MdrID || 0) === 0;

            const payload = {
                MdrID: Number(form.MdrID || 0),
                EmdID: Number(form.EmdID || 0),
                StatusReprogram: Number(form.StatusReprogram || 5),

                SolicitedDate: form.SolicitedDate || now,
                SolicitedByUserID: Number(form.SolicitedByUserID || userId),

                ApprovedDate: form.ApprovedDate || null,
                ApprovedByUserID: form.ApprovedByUserID
                    ? Number(form.ApprovedByUserID)
                    : null,

                ReasonReprogramType: Number(form.ReasonReprogramType || 0),
                ReasonReprogramDetail: (form.ReasonReprogramDetail || "").trim(),

                PreviousScheduledDate: form.PreviousScheduledDate || null,
                ReprogrammedDate: form.ReprogrammedDate || null,

                IsCurrent: form.IsCurrent ?? 1,
                ReasonRejection: form.ReasonRejection || "",
                SecStatus: form.SecStatus ?? 1,

                UsrCreateID: Number(form.UsrCreateID || userId),
                SecCreate: form.SecCreate || now,

                UsrUpdateID: form.UsrUpdateID ? Number(form.UsrUpdateID) : null,
                SecUpdate: form.SecUpdate || null
            };

            if (!isInsert) {
                payload.Operation = operation;
            }

            return payload;
        },
        getRowStatus(row) {
            return Number(row?.StatusMaintenanceView ?? row?.StatusMaintenance ?? 0);
        },
        canShowReprogramButton(row) {
            const status = this.getRowStatus(row);
            const hasReprogramRecord = Number(row?.CurrentMdrID ?? 0) > 0;
            const wasReleasedByManager =
                row?.ReleasedByManager === 1 ||
                row?.ReleasedByManager === true ||
                row?.ReleasedByManager === "1";

            if (wasReleasedByManager) return false;

            if (status === 5) return true;
            if (status === 4 && !hasReprogramRecord) return true;

            return false;
        },
        getLogicStatus(row) {
            return Number(row?.StatusMaintenance ?? 0);
        },
        getVisualStatus(row) {
            return Number(row?.StatusMaintenanceView ?? row?.StatusMaintenance ?? 0);
        },
        openSignatureModal(signer) {
            if (this.inputDisabled()) return;

            this.activeSignatureField = signer.imageField;
            this.activeSignatureLabel = signer.label;
            this.modalSignature = true;
        },

        closeSignatureModal() {
            this.modalSignature = false;
            this.activeSignatureField = null;
            this.activeSignatureLabel = "";
        },

        handleSignatureSave(image) {
            if (!this.activeSignatureField) return;

            this.$set(this.report, this.activeSignatureField, image);
            this.closeSignatureModal();
        },
    },
    computed: {
        barProgress() {
            let total = 0;
            let filled = 0;

            const r = this.report;

            let proc = this.countFields(r.Procesador);
            total += proc.total;
            filled += proc.filled;

            let ram = this.countArrayFields(r.RAM, [
                "Software",
                "Minimo",
                "Recomendado",
                "Instalado",
                "Brecha"
            ]);
            total += ram.total;
            filled += ram.filled;

            total++;
            if (this.isFilled(r.RAMNota)) filled++;

            let storage = this.countArrayFields(r.Almacenamiento, [
                "Tipo",
                "Instalado",
                "Usado",
                "Porcentaje"
            ]);
            total += storage.total;
            filled += storage.filled;

            total++;
            if (this.isFilled(r.AlmacenamientoNota)) filled++;

            const simpleFields = [
                "FallaReportada",
                "TipoFalla",
                "ProblemaEncontrado",
                "CategoriaProblema",
                "AccionesTomadas",
                "ObservacionesFinales",
                "Recomendaciones"
            ];

            simpleFields.forEach(field => {
                total++;
                if (this.isFilled(r[field])) filled++;
            });

            const disabledFields = [
                "Gerencia",
                "Area",
                "Usuario",
                "Cargo",
                "FechaAtencion",
                "Clase",
                "Modalidad",
                "Marca",
                "Modelo",
                "Serie",
                "FechaAdquisicion",
                "ReportadoPor",
                "FechaReporte",
                "HoraReporte"
            ];

            total += disabledFields.length;
            filled += disabledFields.length;

            if (total === 0) return 0;

            return Math.round((filled / total) * 100);
        },
        reportInfo() {
            const r = this.reportSelected || {};

            const duration = (() => {
                if (!r.DateStart || !r.DateEnd) return "—";

                const diff = new Date(r.DateEnd) - new Date(r.DateStart);
                if (isNaN(diff) || diff < 0) return "—";

                const h = String(Math.floor(diff / 3600000)).padStart(2, "0");
                const m = String(Math.floor((diff % 3600000) / 60000)).padStart(2, "0");
                const s = String(Math.floor((diff % 60000) / 1000)).padStart(2, "0");

                return `${h}:${m}:${s}`;
            })();

            return [
                { label: "Duración del mantenimiento", value: duration },
                { label: "Soporte Técnico", value: r.ReportedBy || "—" }
            ];
        },
        reportRAMs() {
            return this.parseReportList(this.reportSelected?.TicEquipmentMaintenanceReportRAMs);
        },
        reportStorages() {
            return this.parseReportList(this.reportSelected?.TicEquipmentMaintenanceReportStorages);
        },
        reportHeaderSections() {
            const r = this.reportSelected || {};

            return [
                {
                    title: "Datos generales",
                    items: [
                        { label: "Reporte ID", value: r.RptID },
                        { label: "Detalle mantenimiento ID", value: r.EmdID },
                        { label: "Gerencia", value: r.Management },
                        { label: "Área", value: r.AreaName },
                        { label: "Usuario", value: r.UserName },
                        { label: "Cargo", value: r.JobTitle },
                        { label: "Fecha de atención", value: this.formatOnlyDate(r.ServiceDate) },
                    ]
                },
                {
                    title: "Datos del equipo",
                    items: [
                        { label: "Clase de equipo", value: r.EquipmentClass },
                        { label: "Modalidad", value: r.Modality },
                        { label: "Marca", value: r.Brand },
                        { label: "Modelo", value: r.ModelEquipment },
                        { label: "Serie", value: r.SerialNumber },
                        { label: "Fecha de adquisición", value: this.formatOnlyDate(r.AcquisitionDate) },
                    ]
                },
                {
                    title: "Procesador",
                    items: [
                        { label: "Fabricante", value: r.ProcessorManufacturer },
                        { label: "Tipo", value: r.ProcessorType },
                        { label: "Generación", value: r.ProcessorGeneration },
                        { label: "Velocidad", value: r.ProcessorSpeed },
                        { label: "Observación", value: r.ProcessorObservation },
                    ]
                },
                {
                    title: "Reporte y diagnóstico",
                    items: [
                        { label: "Falla reportada", value: r.ReportedFailure },
                        { label: "Tipo de falla", value: r.FailureType },
                        { label: "Reportado por", value: r.AssignedUserName },
                        { label: "Fecha de reporte", value: this.formatOnlyDate(r.ReportDate) },
                        { label: "Hora de reporte", value: this.formatOnlyTime(r.ReportTime) },
                        { label: "Problema encontrado", value: r.ProblemFound },
                        { label: "Categoría del problema", value: r.ProblemCategory },
                        { label: "Acciones tomadas", value: r.ActionsTaken },
                        { label: "Observaciones finales", value: r.FinalObservations },
                        { label: "Recomendaciones", value: r.Recommendations },
                        { label: "Obs. RAM", value: r.RAMNote },
                        { label: "Obs. Almacenamiento", value: r.StorageNote },
                    ]
                },
                {
                    title: "Asignación",
                    items: [
                        { label: "ID asignación", value: r.AssignamentID },
                        { label: "Estado asignación", value: this.getAssignamentStatusText(r.AssignamentStatus) },
                        { label: "Fecha desde", value: this.formatOnlyDate(r.AssignamentDateFrom) },
                        { label: "Usuario asignado", value: r.AssignedUserName },
                        { label: "DNI asignado", value: r.AssignedDNI },
                        { label: "Área asignada", value: r.AssignedArea },
                        { label: "Cargo asignado", value: r.AssignedJobTitle },
                        { label: "Gerencia asignada", value: r.AssignedManagement },
                    ]
                }
            ];
        },
        reportLongTextSections() {
            const r = this.reportSelected || {};

            return [
                { label: "Problema encontrado", value: r.ProblemFound },
                { label: "Categoría del problema", value: r.ProblemCategory },
                { label: "Acciones tomadas", value: r.ActionsTaken },
                { label: "Observaciones finales", value: r.FinalObservations },
                { label: "Recomendaciones", value: r.Recommendations },
                { label: "Observación de RAM", value: r.RAMNote },
                { label: "Observación de almacenamiento", value: r.StorageNote },
            ].filter(item => item.value !== null && item.value !== undefined && item.value !== "");
        },
        signaturePeople() {
            return [
                {
                    nameField: "ReportadoPor",
                    imageField: "ReportedBySignature",
                    role: "SOPORTE DE TI",
                    label: "Firma de Soporte TI"
                },
                {
                    nameField: "InfrastructureAnalystName",
                    imageField: "InfrastructureAnalystSignature",
                    role: "ANALISTA DE INFRAESTRUCTURA",
                    label: "Firma de Analista de Infraestructura"
                },
                {
                    nameField: "ITCoordinatorName",
                    imageField: "ITCoordinatorSignature",
                    role: "COORDINADOR DE TI",
                    label: "Firma de Coordinador de TI"
                }
            ];
        },
    },
    watch: {
        modalSignature(newValue) {
            if (newValue) {
                this.$nextTick(() => {
                    this.$refs.signaturePadReport?.resizeCanvas();
                });
            }
        }
    },
    mounted() {
        this.report = this.buildDefaultReport();
        // this.filterEquipmentMaintenance.UsrID = this.$fun.getUserID();

        this.filterEquipmentMaintenance.UsrID = 345;
    }
}
</script>
