<template>
    <div>
        <v-container>
            <v-row>
                <v-col lg="12" class="pt-2 pb-1">
                    <s-crud title="Programa Mantenimientos TI" height="auto" searchInput add
                        :edit="TotalMaintenancesScrud !== 0 && MaintenanceSelected != null && canEditMaintenance()"
                        ref="scrudMaintenanceGeneral" :config="config" @addEvent="AddEventClick"
                        :filter="filterEquipmentMaintenance" no-full :showGroupBy="false" @EditEvent="EditEvent($event)"
                        :rowDefault="false" @rowSelected="rowMaintenanceSelected($event)"
                        @getFullData="SetTotalMaintenancesScrud($event)">

                        <template v-slot:options>
                            <v-tooltip bottom>
                                <template v-slot:activator="{ on }">
                                    <span v-on="on">
                                        <v-btn text black @click="deleteScrud" small
                                            :disabled="!canEditMaintenance() || deleting">
                                            <v-icon>v-icon notranslate mdi mdi-minus-circle-outline theme--dark
                                                default--text</v-icon>
                                        </v-btn>
                                    </span>
                                </template>
                                <span>
                                    {{ canEditMaintenance()
                                        ? 'Eliminar'
                                        : 'Solo se puede eliminar un mantenimiento pendiente'
                                    }}
                                </span>
                            </v-tooltip>
                        </template>

                        <template scope="props">
                            <v-row justify="center"
                                style="padding: 15px; justify-content: center; align-items: center;">
                                <v-col cols="12" md="3" lg="3" class="StyleCalendary">
                                    <div
                                        style="display:flex; justify-content:space-between; align-items:center; font-weight:bold;">
                                        <v-btn icon small @click="prevMonth">
                                            <v-icon small>mdi-chevron-left</v-icon>
                                        </v-btn>

                                        <span>{{ monthName }} {{ currentYear }}</span>

                                        <v-btn icon small @click="nextMonth">
                                            <v-icon small>mdi-chevron-right</v-icon>
                                        </v-btn>
                                    </div>

                                    <div
                                        style="display: grid; grid-template-columns: repeat(7,1fr); text-align: center; font-size: 12px; font-weight: bold;">
                                        <div v-for="d in weekDays" :key="d">{{ d }}</div>
                                    </div>

                                    <div
                                        style="display:grid; grid-template-columns:repeat(7,1fr); gap:4px; margin-top:4px;">
                                        <div v-for="day in calendarDays" :key="day.key" @click="selectDay(day)"
                                            :style="getDayStyle(day)">
                                            {{ day.number }}
                                        </div>
                                    </div>
                                </v-col>

                                <v-col cols="12" md="8" lg="8" v-if="!rangeStart || !rangeEnd">
                                    <div class="StyleTextInitial">
                                        <h3>Seleccione un rango de fechas.</h3>
                                        <span v-if="rangeStart && !rangeEnd">Ahora seleccione la fecha fin.</span>
                                    </div>
                                </v-col>

                                <v-col cols="12" md="8" lg="8" v-else class="StyleContainerFrame">
                                    <button v-for="date in rangeDates" :key="date.getTime()" class="mr-2 ButtonSoport"
                                        :class="{ ButtonSoportActive: DaySelectedInModal === date.getDate() && dialog }"
                                        @click="openModal(date)">
                                        {{ `Día: ${date.getDate()} - ${isEdit ? 'Editar soporte' : 'Asignar soporte'}`
                                        }}
                                    </button>
                                </v-col>
                            </v-row>
                        </template>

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
                                        <s-select-definition label="Estado Mantenimiento General"
                                            :def="DEF_IDS.GENERAL_MAINTENANCE_STATUS"
                                            v-model="filterEquipmentMaintenance.StatusMaintenanceGeneral" clearable />
                                    </v-col>
                                </v-row>
                            </v-container>
                        </template>

                        <template v-slot:StatusMaintenanceGeneral="{ row }">
                            <v-chip style="margin:0px" x-small
                                :color="getColorStatusMaintenanceGeneral(row.StatusMaintenanceGeneral)">
                                {{ getTextStatusMaintenanceGeneral(row.StatusMaintenanceGeneral) }}
                            </v-chip>
                        </template>

                        <template v-slot:actionsMainScrud="{ row }">
                            <div style="display: flex; gap: 8px; padding: 6px">
                                <v-tooltip bottom>
                                    <template v-slot:activator="{ on }">
                                        <v-btn v-on="on" x-small color="dark" @click="asignEquip(row)">
                                            <v-icon
                                                :color="row.AssignmentCount > 0 ? 'success' : 'dark'">mdi-format-list-bulleted-type</v-icon>
                                        </v-btn>
                                    </template>
                                    <span>Seguimiento</span>
                                </v-tooltip>
                            </div>
                        </template>
                    </s-crud>

                    <!-- Modal: Asignación de Equipo -->
                    <v-dialog persistent v-model="dialog" max-width="1600" content-class="assignment-dialog-wrap">
                        <v-card class="assignment-dialog">
                            <div class="assignment-dialog__toolbar" style="padding: 10px;">
                                <s-toolbar :color="isEdit ? '#119921' : 'primary'" dark close @close="close" save
                                    @save="save" :label="GetTitleModal" />
                            </div>

                            <div class="assignment-dialog__hero">
                                <div class="assignment-dialog__hero-copy">
                                    <div class="assignment-dialog__eyebrow">MANTENIMIENTO TI</div>
                                    <div class="assignment-dialog__hero-title">
                                        {{ isEdit ? 'Edición de asignación' : 'Asignación de equipo' }}
                                    </div>
                                    <div class="assignment-dialog__hero-subtitle">
                                        Seleccionar responsables, equipos y revisar la asignación. Podrás agregar más equipos al mantenimiento, pero no eliminar los que ya están registrados.
                                    </div>
                                </div>

                                <div class="assignment-dialog__hero-chips">
                                    <v-chip small outlined :color="isEdit ? 'success' : 'primary'">
                                        {{ isEdit ? 'Modo edición' : 'Nuevo registro' }}
                                    </v-chip>

                                    <v-chip small outlined color="grey darken-1" v-if="selectedDate">
                                        {{ selectedDate.getDate() }} de {{ monthName }} {{ selectedDate.getFullYear() }}
                                    </v-chip>

                                    <v-chip small outlined color="primary" v-if="!isEdit">
                                        {{ EquipmentsSelected.length }} equipo(s)
                                    </v-chip>

                                    <v-chip small outlined color="success" v-if="!isEdit">
                                        {{ SupportsSelected.length }} soporte(s)
                                    </v-chip>

                                    <v-chip small outlined color="success" v-else>
                                        {{ newEquipmentsInEditCount }} nuevo(s)
                                    </v-chip>
                                </div>
                            </div>

                            <v-container fluid class="assignment-dialog__content">
                                <v-row dense class="assignment-dialog__filters">
                                    <v-col cols="12" md="6" lg="3">
                                        <div class="assignment-field-card">
                                            <div class="assignment-field-card__label">Tipo de mantenimiento</div>
                                            <s-select-definition :def="DEF_IDS.TYPE_MAINTENANCE"
                                                label="Tipo de mantenimiento" v-model="TypeMaintenance" clearable
                                                :disabled="isEdit" />
                                        </div>
                                    </v-col>

                                    <v-col cols="12" md="6" lg="3">
                                        <div class="assignment-field-card">
                                            <div class="assignment-field-card__label">Tipo de equipo</div>
                                            <s-select-definition :def="DEF_IDS.TYPE_EQUIPMENT" label="Tipo de equipo"
                                                v-model="TypeEquipmentMaintenance" clearable :disabled="isEdit" />
                                        </div>
                                    </v-col>

                                    <v-col cols="12" md="12" lg="6" v-if="isEdit">
                                        <div class="assignment-support-banner">
                                            <div class="assignment-support-banner__label">Responsable asignado</div>
                                            <div class="assignment-support-banner__name">
                                                {{ FullNameSupport || '—' }}
                                            </div>
                                            <div class="assignment-support-banner__text">
                                                El soporte permanece fijo durante la edición del mantenimiento.
                                            </div>
                                        </div>
                                    </v-col>
                                </v-row>

                                <v-row v-if="!isEdit" dense class="assignment-dialog__grid">
                                    <v-col v-if="!TypeMaintenance || !TypeEquipmentMaintenance" cols="12">
                                        <div class="assignment-empty-state">
                                            <v-icon size="40" color="primary">mdi-monitor-dashboard</v-icon>
                                            <h3>Configura la asignación</h3>
                                            <p>
                                                Selecciona un tipo de mantenimiento y un tipo de equipo para habilitar
                                                los paneles
                                                de trabajo.
                                            </p>
                                        </div>
                                    </v-col>

                                    <template v-else>
                                        <v-col cols="12" md="3" lg="3">
                                            <v-card class="assignment-panel" flat>
                                                <div class="assignment-panel__header">
                                                    <div>
                                                        <div class="assignment-panel__title">Personal de Soporte TI
                                                        </div>
                                                        <div class="assignment-panel__subtitle">
                                                            Selecciona los responsables que atenderán el mantenimiento. Si selecciona más de 1 soporte, se distribuirá la cantidad de equipos de forma equitativa.
                                                        </div>
                                                    </div>

                                                    <v-chip small outlined color="primary">
                                                        {{ SupportsSelected.length }}
                                                    </v-chip>
                                                </div>

                                                <div class="assignment-panel__body assignment-panel__body--table">
                                                    <v-data-table :headers="configSoport.headers" :items="Supports"
                                                        show-select item-key="NtpID" height="423px"
                                                        :footer-props="footerProps" v-model="SupportsSelected"
                                                        :items-per-page="DEFAULT_PAGE_SIZE"
                                                        no-data-text="No se encontraron registros"
                                                        loading-text="Cargando datos..." :loading="loadingSupports"
                                                        class="assignment-table" />
                                                </div>
                                            </v-card>
                                        </v-col>

                                        <v-col cols="12" md="7" lg="7">
                                            <v-card class="assignment-panel assignment-panel--crud" flat>
                                                <div class="assignment-panel__header">
                                                    <div>
                                                        <div class="assignment-panel__title">Catálogo de equipos</div>
                                                        <div class="assignment-panel__subtitle">
                                                            Explora, filtra y agrega los equipos disponibles.
                                                        </div>
                                                    </div>

                                                    <v-chip small outlined color="primary">
                                                        {{ TypeEquipmentMaintenance || '—' }}
                                                    </v-chip>
                                                </div>

                                                <div class="assignment-panel__body assignment-panel__body--crud">
                                                    <s-crud :key="equipmentCrudKey" :config="configEquipmentComputed"
                                                        searchInput title="Equipos TI" :filter="filterEquipment"
                                                        :single-row="false" ref="scrudEquipments" height="350px"
                                                        :rowDefault="false" @rowSelected="getEquipmentsSelected"
                                                        @getFullData="syncEquipmentPageData" colorToolbar="primary">
                                                        <template v-slot:filter>
                                                            <v-container>
                                                                <v-row justify="center" class="s-col-form">
                                                                    <v-col cols="12" sm="4" md="4" lg="4">
                                                                        <s-select-definition
                                                                            :def="DEF_IDS.TYPE_EQUIPMENT"
                                                                            label="Tipo Equipo"
                                                                            v-model="filterEquipment.CgeTypeEquipment"
                                                                            clearable hide-details disabled />
                                                                    </v-col>
                                                                    <v-col cols="12" sm="4" md="4" lg="4">
                                                                        <s-select-area label="Area"
                                                                            v-model="filterEquipment.AreID" clearable
                                                                            hide-details />
                                                                    </v-col>
                                                                    <v-col cols="12" sm="4" md="4" lg="4">
                                                                        <s-select-definition
                                                                            :def="DEF_IDS.EQUIPMENT_STATUS"
                                                                            label="Estado"
                                                                            v-model="filterEquipment.CgeStatus"
                                                                            clearable hide-details />
                                                                    </v-col>
                                                                </v-row>
                                                            </v-container>
                                                        </template>

                                                        <template v-slot:CgeStatusName="{ row }">
                                                            <v-tooltip top v-if="row.CgeStatus == 2 && (row.NtpFullName || row.AreName || row.EanZoneName)">
                                                                <template v-slot:activator="{ on }">
                                                                    <v-chip small v-on="on" class="pl-2 pr-2"
                                                                        :color="getEquipmentStatusColor(row.CgeStatus)">
                                                                        {{ row.CgeStatusName }}
                                                                        <v-icon>mdi-information-outline</v-icon>
                                                                    </v-chip>
                                                                </template>
                                                                <span
                                                                    style="display: flex;flex-direction: column;align-items: center;justify-content: center;">
                                                                    {{ row.NtpFullName ? row.NtpFullName : row.AreName ?
                                                                        row.AreName : row.EanZoneName }}
                                                                    <br />
                                                                    <span style="font-size: 10px">
                                                                        {{ row.NtpFullName ? row.AreName : '' }}
                                                                    </span>
                                                                </span>
                                                            </v-tooltip>

                                                            <v-chip v-else class="pl-2 pr-2" small
                                                                :color="getEquipmentStatusColor(row.CgeStatus)">
                                                                {{ row.CgeStatusName }}
                                                            </v-chip>
                                                        </template>

                                                        <template v-slot:SelectedForCreate="{ row }">
                                                            <v-chip x-small
                                                                :color="isCreateEquipmentSelected(row.CgeID) ? 'success' : 'grey'">
                                                                {{ isCreateEquipmentSelected(row.CgeID) ? 'En lista' :
                                                                    '—' }}
                                                            </v-chip>
                                                        </template>
                                                    </s-crud>
                                                </div>
                                            </v-card>
                                        </v-col>

                                        <v-col cols="12" md="2" lg="2">
                                            <v-card class="assignment-panel" flat>
                                                <div class="assignment-panel__header">
                                                    <div>
                                                        <div class="assignment-panel__title">Equipos seleccionados</div>
                                                        <div class="assignment-panel__subtitle">
                                                            Resumen de los equipos que serán agregados al mantenimiento.
                                                        </div>
                                                    </div>

                                                    <v-chip small outlined color="success">
                                                        {{ EquipmentsSelected.length }}
                                                    </v-chip>
                                                </div>

                                                <div class="assignment-panel__body assignment-panel__body--table">
                                                    <v-data-table :headers="configCreateSelectedEquipments.headers"
                                                        :items="EquipmentsSelected" item-key="CgeID" height="423px"
                                                        :footer-props="footerProps" :items-per-page="DEFAULT_PAGE_SIZE"
                                                        no-data-text="No se encontraron registros"
                                                        loading-text="Cargando datos..." class="assignment-table">
                                                        <template v-slot:item.remove="{ item }">
                                                            <v-btn x-small color="error"
                                                                style="min-width: 15px !important;"
                                                                @click="removeCreateSelectedEquipment(item)">
                                                                <v-icon style="font-size: 12px;">fas fa-times</v-icon>
                                                            </v-btn>
                                                        </template>
                                                    </v-data-table>
                                                </div>
                                            </v-card>
                                        </v-col>
                                    </template>
                                </v-row>

                                <v-row v-else dense class="assignment-dialog__grid">
                                    <v-col cols="12" md="4" lg="4">
                                        <v-card class="assignment-panel" flat>
                                            <div class="assignment-panel__header">
                                                <div>
                                                    <div class="assignment-panel__title">Equipos asignados</div>
                                                    <div class="assignment-panel__subtitle">
                                                        Vista del detalle actual y elementos recién agregados.
                                                    </div>
                                                </div>

                                                <v-chip small outlined color="success">
                                                    {{ equipmentsVisible.length }}
                                                </v-chip>
                                            </div>

                                            <div class="assignment-panel__body assignment-panel__body--table">
                                                <v-data-table :headers="configEquipmentsEdition.headers" height="423px"
                                                    :footer-props="{ showCurrentPage: true, showFirstLastPage: true }"
                                                    :items="equipmentsVisible" item-key="CgeID" :items-per-page="25"
                                                    no-data-text="No se encontraron registros"
                                                    loading-text="Cargando datos." class="assignment-table">
                                                    <template v-slot:[`item.delete`]="{ item }">
                                                        <v-btn v-if="item.can_delete"
                                                            @click="funDeleteEquipmentsSelected(item)" x-small
                                                            color="error" dark style="min-width: 28px !important;">
                                                            <v-icon small>mdi-close</v-icon>
                                                        </v-btn>
                                                    </template>

                                                    <template v-slot:[`item.status_view`]="{ item }">
                                                        <v-chip v-if="item.status_view" x-small label
                                                            :color="item.status_color" text-color="white">
                                                            {{ item.status_view }}
                                                        </v-chip>

                                                        <span v-else>-</span>
                                                    </template>
                                                </v-data-table>
                                            </div>
                                        </v-card>
                                    </v-col>

                                    <v-col cols="12" md="8" lg="8">
                                        <v-card class="assignment-panel assignment-panel--crud" flat>
                                            <div class="assignment-panel__header">
                                                <div>
                                                    <div class="assignment-panel__title">Catálogo de equipos</div>
                                                    <div class="assignment-panel__subtitle">
                                                        Agrega nuevos equipos compatibles a la lista actual.
                                                    </div>
                                                </div>

                                                <v-chip small outlined color="success">
                                                    {{ TypeEquipmentMaintenance || '—' }}
                                                </v-chip>
                                            </div>

                                            <div class="assignment-panel__body assignment-panel__body--crud">
                                                <s-crud :key="equipmentCrudKey" :config="configEquipmentComputed"
                                                    searchInput title="Equipos TI" :filter="filterEquipment"
                                                    :single-row="false" ref="scrudEquipments" height="350px"
                                                    :rowDefault="false" @rowSelected="getEquipmentsSelected"
                                                    @getFullData="syncEquipmentPageData" colorToolbar="#119921">
                                                    <template v-slot:filter>
                                                        <v-container>
                                                            <v-row justify="center" class="s-col-form">
                                                                <v-col cols="12" sm="4" md="4" lg="4">
                                                                    <s-select-definition :def="DEF_IDS.TYPE_EQUIPMENT"
                                                                        label="Tipo Equipo"
                                                                        v-model="filterEquipment.CgeTypeEquipment"
                                                                        clearable hide-details disabled />
                                                                </v-col>
                                                                <v-col cols="12" sm="4" md="4" lg="4">
                                                                    <s-select-area label="Area"
                                                                        v-model="filterEquipment.AreID" clearable
                                                                        hide-details />
                                                                </v-col>
                                                                <v-col cols="12" sm="4" md="4" lg="4">
                                                                    <s-select-definition :def="DEF_IDS.EQUIPMENT_STATUS"
                                                                        label="Estado"
                                                                        v-model="filterEquipment.CgeStatus" clearable
                                                                        hide-details />
                                                                </v-col>
                                                            </v-row>
                                                        </v-container>
                                                    </template>

                                                    <template v-slot:CgeStatusName="{ row }">
                                                        <v-tooltip top
                                                            v-if="row.CgeStatus == 2 && (row.NtpFullName || row.AreName || row.EanZoneName)">
                                                            <template v-slot:activator="{ on }">
                                                                <v-chip small v-on="on" class="pl-2 pr-2"
                                                                    :color="getEquipmentStatusColor(row.CgeStatus)">
                                                                    {{ row.CgeStatusName }}
                                                                    <v-icon>mdi-information-outline</v-icon>
                                                                </v-chip>
                                                            </template>
                                                            <span
                                                                style="display: flex;flex-direction: column;align-items: center;justify-content: center;">
                                                                {{ row.NtpFullName ? row.NtpFullName : row.AreName ?
                                                                    row.AreName : row.EanZoneName }}
                                                                <br />
                                                                <span style="font-size: 10px">
                                                                    {{ row.NtpFullName ? row.AreName : '' }}
                                                                </span>
                                                            </span>
                                                        </v-tooltip>

                                                        <v-chip v-else class="pl-2 pr-2" small
                                                            :color="getEquipmentStatusColor(row.CgeStatus)">
                                                            {{ row.CgeStatusName }}
                                                        </v-chip>
                                                    </template>

                                                    <template v-slot:InEditList="{ row }">
                                                        <v-chip x-small
                                                            :color="isEquipmentInEditList(row.CgeID) ? 'success' : 'grey'">
                                                            {{ isEquipmentInEditList(row.CgeID) ? 'En lista' : '—' }}
                                                        </v-chip>
                                                    </template>
                                                </s-crud>
                                            </div>
                                        </v-card>
                                    </v-col>
                                </v-row>
                            </v-container>
                        </v-card>
                    </v-dialog>

                    <!-- Modal: Seguimiento de Mantenimiento -->
                    <v-dialog persistent v-model="modalFollowUp" max-width="950">
                        <v-card>
                            <s-toolbar color="grey" dark close @close="modalFollowUp = false"
                                label="Detalles del mantenimiento" style="position: sticky; top: 0; z-index: 1;">
                            </s-toolbar>

                            <v-container>
                                <v-row>
                                    <v-col v-for="equipment in FollowUpEquipments" :key="equipment.CgeID" cols="12"
                                        md="6">
                                        <v-card outlined class="followup-card">
                                            <div class="followup-card__accent"></div>

                                            <v-card-title class="followup-card__header">
                                                <div class="followup-card__title-wrap">
                                                    <div class="followup-card__title">
                                                        {{ equipment.NameTypeEquipmentMaintenance }}
                                                    </div>
                                                    <div class="followup-card__subtitle">
                                                        Serie: {{ equipment.CgeSerie }}
                                                    </div>
                                                </div>

                                                <v-chip small dark class="followup-card__status"
                                                    :color="getColorStatusMaintenanceByEquipment(equipment.StatusMaintenanceByEquipment)">
                                                    {{
                                                        getTextStatusMaintenanceByEquipment(equipment.StatusMaintenanceByEquipment)
                                                    }}
                                                </v-chip>
                                            </v-card-title>

                                            <v-card-text class="followup-card__body">
                                                <div class="followup-card__grid">
                                                    <div class="followup-card__meta">
                                                        <span class="followup-card__label">Hostname</span>
                                                        <span class="followup-card__value">
                                                            {{ equipment.CgeHostname || '—' }}
                                                        </span>
                                                    </div>

                                                    <div class="followup-card__meta">
                                                        <span class="followup-card__label">Registra reporte</span>
                                                        <span class="followup-card__value">
                                                            {{ equipment.HasReportCreated ? 'Registra' : 'No registra'
                                                            }}
                                                        </span>
                                                    </div>
                                                </div>

                                                <div class="followup-card__progress">
                                                    <div class="followup-card__progress-head">
                                                        <span class="followup-card__label">Progreso de
                                                            mantenimiento</span>
                                                        <span class="followup-card__percent">
                                                            {{ getAnimatedProgressByEquipment(equipment) }}%
                                                        </span>
                                                    </div>

                                                    <v-progress-linear
                                                        :value="getAnimatedProgressByEquipment(equipment)" height="8"
                                                        rounded color="blue" class="followup-card__progress-bar" />
                                                </div>
                                            </v-card-text>

                                            <v-card-actions class="followup-card__actions">
                                                <v-chip style="margin:0px" x-small dark
                                                    v-if="equipment.ReleasedByManager" color="#4C8D50">
                                                    EQUIPO LIBERADO
                                                </v-chip>

                                                <v-btn v-if="canReleaseEquipment(equipment)" small outlined
                                                    color="error" :loading="releasingEquipmentId === equipment.EmdID"
                                                    @click="releaseEquipment(equipment)">
                                                    <v-icon left small>mdi-link-off</v-icon>
                                                    LIBERAR EQUIPO
                                                </v-btn>

                                                <v-btn v-if="canReviewReprogram(equipment)" small color="deep-orange"
                                                    @click="openReprogramDecisionModal(equipment)">
                                                    <v-icon left small>mdi-clipboard-check-outline</v-icon>
                                                    REVISAR SOLICITUD DE REPROGRAMACIÓN
                                                </v-btn>

                                                <v-btn v-if="canViewReport(equipment)" small color="primary"
                                                    @click="viewReport(equipment)">
                                                    <v-icon left small>mdi-file-document-outline</v-icon>
                                                    VER REPORTE
                                                </v-btn>
                                            </v-card-actions>
                                        </v-card>
                                    </v-col>
                                </v-row>
                            </v-container>
                        </v-card>
                    </v-dialog>

                    <!-- Modal: Reporte -->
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
                                            <!-- Soporte TI -->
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

                                            <!-- Analista de Infraestructura -->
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

                                            <!-- Coordinador TI -->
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

                    <!-- Modal: Revisión de Solicitud de Reprogramación -->
                    <v-dialog v-model="modalReprogramDecision" persistent max-width="820">
                        <v-card class="rounded-xl overflow-hidden">
                            <v-toolbar color="deep-orange" dark>
                                <v-toolbar-title>REVISAR SOLICITUD DE REPROGRAMACIÓN</v-toolbar-title>
                                <v-spacer></v-spacer>
                                <v-btn icon @click="closeReprogramDecisionModal">
                                    <v-icon>mdi-close</v-icon>
                                </v-btn>
                            </v-toolbar>

                            <v-card-text class="pt-5">
                                <v-sheet outlined rounded class="pa-4 mb-4" color="grey lighten-5">
                                    <v-row dense>
                                        <v-col cols="12" md="3">
                                            <s-text label="ID detalle" :value="reprogramDecisionForm.EmdID" disabled />
                                        </v-col>

                                        <v-col cols="12" md="4">
                                            <s-text label="Serie" :value="reprogramDecisionForm.CgeSerie" disabled />
                                        </v-col>

                                        <v-col cols="12" md="5">
                                            <s-text label="Estado actual"
                                                :value="reprogramDecisionForm.NameStatusMaintenance" disabled />
                                        </v-col>

                                        <v-col cols="12" md="4">
                                            <s-date label="Fecha anterior"
                                                v-model="reprogramDecisionForm.PreviousScheduledDate" disabled />
                                        </v-col>

                                        <v-col cols="12" md="4">
                                            <s-date label="Nueva fecha solicitada"
                                                v-model="reprogramDecisionForm.ReprogrammedDate" disabled />
                                        </v-col>

                                        <v-col cols="12" md="4">
                                            <s-text label="Motivo"
                                                :value="reprogramDecisionForm.NameReasonReprogramType" disabled />
                                        </v-col>

                                        <v-col cols="12" md="6">
                                            <s-text label="Solicitado por"
                                                :value="reprogramDecisionForm.SolicitedByUserName" disabled />
                                        </v-col>

                                        <v-col cols="12" md="6">
                                            <s-date label="Fecha solicitud"
                                                v-model="reprogramDecisionForm.SolicitedDate" disabled />
                                        </v-col>

                                        <v-col cols="12">
                                            <s-textarea label="Detalle de la solicitud"
                                                :value="reprogramDecisionForm.ReasonReprogramDetail" :rows="4"
                                                disabled />
                                        </v-col>

                                        <v-col cols="12">
                                            <s-textarea label="Observación de rechazo"
                                                v-model="reprogramDecisionForm.RejectObservation" :rows="3"
                                                placeholder="Ingrese una observación si va a rechazar la solicitud." />
                                        </v-col>
                                    </v-row>
                                </v-sheet>
                            </v-card-text>

                            <v-card-actions class="px-6 pb-5">
                                <v-spacer></v-spacer>

                                <v-btn text @click="closeReprogramDecisionModal">
                                    Cancelar
                                </v-btn>

                                <v-btn color="error" dark :loading="loadingDecisionReprogram"
                                    @click="rejectReprogramRequest">
                                    <v-icon left>mdi-close-circle-outline</v-icon>
                                    Rechazar
                                </v-btn>

                                <v-btn color="success" dark :loading="loadingDecisionReprogram"
                                    @click="approveReprogramRequest">
                                    <v-icon left>mdi-check-circle-outline</v-icon>
                                    Aprobar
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
:root {
    --color1: #0275E0;
    --color2: #EEEEEE;
    --color3: #0275E0;
    --color4: #222222;
}

.StyleCalendary {
    border: 1px solid #BBBBBB;
    background-color: #EEEEEE;
    border-radius: 5px;
    min-width: 280px;
    max-width: 300px;
}

.StyleTextInitial {
    border: 1px solid #555555;
    background-color: #EEEEEE;
    border-radius: 5px;
    color: #555555;
    padding: 15px;
}

.StyleContainerFrame {
    display: flex;
    justify-content: space-evenly;
    align-items: center;
    flex-wrap: wrap;
    overflow: auto;
    max-height: 250px;
}

div .mr-2.ButtonSoport {
    width: 175px;
    height: 40px;
    padding: 5px;
    margin: 5px;
    text-align: center;
    border-radius: 7px;
    justify-content: center;
    justify-items: center;
    font-weight: bold;
    font-size: 12px;
    cursor: pointer;
    background-color: var(--color1);
    border: 2px solid var(--color3);
    color: var(--color2);
    transition: background-color .3s ease, color .3s ease;
    user-select: none;
}

div .mr-2.ButtonSoport:hover {
    background-color: transparent;
    color: var(--color1);
    border: 2px solid var(--color3);
}

div .mr-2.ButtonSoport:active {
    background-color: var(--color4);
    color: var(--color2);
    border: none;
}

div .mr-2.ButtonSoportActive {
    background-color: var(--color4);
    color: var(--color2);
    border: none;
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

.followup-card {
    position: relative;
    border-radius: 16px !important;
    overflow: hidden;
    border: 1px solid #e7ebf3 !important;
    box-shadow: 0 8px 24px rgba(15, 23, 42, 0.06);
    transition: transform 0.25s ease, box-shadow 0.25s ease;
    background: #ffffff;
}

.followup-card:hover {
    transform: translateY(-4px);
    box-shadow: 0 16px 30px rgba(15, 23, 42, 0.12);
}

.followup-card__accent {
    height: 4px;
    background: linear-gradient(90deg, #2563eb 0%, #60a5fa 100%);
}

.followup-card__header {
    padding: 14px 16px 8px !important;
    align-items: flex-start;
    gap: 12px;
}

.followup-card__title-wrap {
    min-width: 0;
}

.followup-card__title {
    font-size: 15px;
    font-weight: 700;
    color: #1f2937;
    line-height: 1.2;
}

.followup-card__subtitle {
    margin-top: 4px;
    font-size: 12px;
    color: #6b7280;
}

.followup-card__status {
    margin-left: 12px;
}

.followup-card__body {
    padding: 0 16px 12px !important;
}

.followup-card__grid {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 12px;
    margin-bottom: 12px;
}

.followup-card__meta {
    background: #f8fafc;
    border: 1px solid #e9eef5;
    border-radius: 12px;
    padding: 10px 12px;
    min-height: 62px;
    display: flex;
    flex-direction: column;
    justify-content: center;
}

.followup-card__label {
    font-size: 11px;
    font-weight: 700;
    color: #475569;
    text-transform: uppercase;
    letter-spacing: 0.03em;
}

.followup-card__value {
    margin-top: 4px;
    font-size: 14px;
    color: #111827;
    word-break: break-word;
}

.followup-card__progress {
    padding: 2px 2px 0;
}

.followup-card__progress-head {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 12px;
    margin-bottom: 6px;
}

.followup-card__percent {
    font-size: 13px;
    font-weight: 700;
    color: #2563eb;
}

.followup-card__progress-bar {
    border-radius: 999px;
    overflow: hidden;
}

.followup-card__actions {
    padding: 8px 16px 16px !important;
    display: flex;
    justify-content: flex-end;
    flex-wrap: wrap;
    gap: 8px;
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

.assignment-dialog-wrap {
    border-radius: 12px;
}

.assignment-dialog {
    border-radius: 12px !important;
    overflow: hidden;
    padding: 0 !important;
    background: linear-gradient(180deg, #f6faff 0%, #eef3f8 100%);
    box-shadow: 0 28px 60px rgba(15, 23, 42, 0.18);
}

.assignment-dialog__toolbar {
    position: sticky;
    top: 0;
    z-index: 3;
}

.assignment-dialog__hero {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    gap: 18px;
    padding: 22px 26px 18px;
    background: linear-gradient(135deg, rgba(2, 117, 224, 0.10) 0%, rgba(17, 153, 33, 0.05) 100%);
    border-bottom: 1px solid #dfe7f1;
}

.assignment-dialog__hero-copy {
    min-width: 0;
    flex: 1;
}

.assignment-dialog__eyebrow {
    font-size: 11px;
    font-weight: 800;
    letter-spacing: 0.08em;
    color: #0275E0;
    text-transform: uppercase;
}

.assignment-dialog__hero-title {
    margin-top: 6px;
    font-size: 26px;
    font-weight: 800;
    line-height: 1.2;
    color: #0f172a;
}

.assignment-dialog__hero-subtitle {
    margin-top: 8px;
    max-width: 760px;
    font-size: 14px;
    line-height: 1.7;
    color: #5b6b7f;
}

.assignment-dialog__hero-chips {
    display: flex;
    flex-wrap: wrap;
    justify-content: flex-end;
    gap: 8px;
    max-width: 420px;
}

.assignment-dialog__content {
    padding: 22px 22px 26px !important;
}

.assignment-dialog__filters {
    margin-bottom: 8px;
}

.assignment-field-card,
.assignment-support-banner {
    height: 100%;
    padding: 18px;
    border-radius: 20px;
    background: #ffffff;
    border: 1px solid #dfe7f1;
    box-shadow: 0 10px 24px rgba(15, 23, 42, 0.05);
}

.assignment-field-card__label,
.assignment-support-banner__label {
    margin-bottom: 12px;
    font-size: 12px;
    font-weight: 800;
    text-transform: uppercase;
    letter-spacing: 0.04em;
    color: #64748b;
}

.assignment-support-banner {
    display: flex;
    flex-direction: column;
    justify-content: center;
    min-height: 100%;
    background: linear-gradient(135deg, rgba(17, 153, 33, 0.08) 0%, rgba(17, 153, 33, 0.02) 100%);
}

.assignment-support-banner__name {
    font-size: 24px;
    font-weight: 800;
    color: #14532d;
    line-height: 1.25;
}

.assignment-support-banner__text {
    margin-top: 6px;
    font-size: 13px;
    line-height: 1.6;
    color: #537060;
}

.assignment-dialog__grid {
    margin-top: 4px;
}

.assignment-panel {
    height: 100%;
    display: flex;
    flex-direction: column;
    border-radius: 22px !important;
    overflow: hidden;
    border: 1px solid #dfe7f1 !important;
    background: #ffffff !important;
    box-shadow: 0 14px 28px rgba(15, 23, 42, 0.06);
}

.assignment-panel__header {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    gap: 14px;
    padding: 18px 18px 14px;
    border-bottom: 1px solid #edf2f7;
    background: linear-gradient(180deg, #fbfdff 0%, #f7fbff 100%);
}

.assignment-panel__title {
    font-size: 15px;
    font-weight: 800;
    line-height: 1.25;
    color: #0f172a;
}

.assignment-panel__subtitle {
    margin-top: 4px;
    font-size: 12px;
    line-height: 1.55;
    color: #64748b;
}

.assignment-panel__body {
    flex: 1;
}

.assignment-panel__body--table {
    padding: 0;
}

.assignment-panel__body--crud {
    padding: 12px;
}

.assignment-empty-state {
    min-height: 260px;
    padding: 36px 24px;
    border-radius: 22px;
    border: 1px dashed #bfd8f5;
    background: linear-gradient(180deg, #ffffff 0%, #f7fbff 100%);
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    text-align: center;
    box-shadow: 0 10px 24px rgba(15, 23, 42, 0.04);
}

.assignment-empty-state h3 {
    margin: 14px 0 8px;
    font-size: 22px;
    font-weight: 800;
    color: #0f172a;
}

.assignment-empty-state p {
    max-width: 560px;
    margin: 0;
    font-size: 14px;
    line-height: 1.7;
    color: #64748b;
}

.assignment-table {
    background: transparent !important;
}

.assignment-dialog .v-data-table {
    background: transparent !important;
}

.assignment-dialog .v-data-table>.v-data-table__wrapper>table>thead>tr>th {
    background: #f8fbff;
    color: #475569;
    font-size: 12px;
    font-weight: 800;
    text-transform: uppercase;
    letter-spacing: 0.03em;
    border-bottom: 1px solid #e5edf6 !important;
}

.assignment-dialog .v-data-table>.v-data-table__wrapper>table>tbody>tr {
    transition: background-color 0.2s ease, transform 0.2s ease;
}

.assignment-dialog .v-data-table>.v-data-table__wrapper>table>tbody>tr:hover {
    background: #f8fbff !important;
}

.assignment-dialog .v-data-table>.v-data-table__wrapper>table>tbody>tr>td {
    border-bottom: 1px solid #eef3f8 !important;
}

.assignment-dialog .v-chip {
    font-weight: 700;
}

.assignment-dialog .s-col-form {
    padding: 10px 6px;
}

.assignment-dialog .StyleTextInitial {
    border: 1px dashed #bfd8f5;
    background: linear-gradient(180deg, #ffffff 0%, #f7fbff 100%);
    border-radius: 20px;
    color: #4b5b70;
    padding: 24px;
    width: 100%;
    max-width: 640px;
    text-align: center;
    margin: 0 auto;
}

.assignment-dialog .StyleTextInitial h3 {
    margin-bottom: 8px;
    font-size: 22px;
    font-weight: 800;
    color: #0f172a;
}

.assignment-dialog .v-input__slot {
    border-radius: 14px !important;
}

.assignment-dialog .v-toolbar {
    box-shadow: none !important;
}

.assignment-dialog .theme--light.v-data-table {
    border-radius: 0 0 20px 20px;
}

@media (max-width: 1264px) {
    .assignment-dialog__hero {
        flex-direction: column;
    }

    .assignment-dialog__hero-chips {
        justify-content: flex-start;
        max-width: none;
    }
}

@media (max-width: 960px) {
    .assignment-dialog__content {
        padding: 16px !important;
    }

    .assignment-dialog__hero {
        padding: 18px 18px 14px;
    }

    .assignment-dialog__hero-title {
        font-size: 22px;
    }

    .assignment-support-banner__name {
        font-size: 20px;
    }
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

import _sEquipmentMaintenanceTI from "@/services/InformationTechnology/EquipmentMaintenanceService";
import _sAssignedEquipments from "@/services/InformationTechnology/EquipmentMaintenanceTasksService";
import _sTicEquipment from "@/services/InformationTechnology/TicEquipmentService";

const STATUS_META = {
    1: { text: "PENDIENTE", color: "warning", progress: 0 },
    2: { text: "EN PROCESO", color: "blue", progress: 50 },
    3: { text: "FINALIZADO", color: "success", progress: 100 },
    4: { text: "VENCIDO", color: "error", progress: 0 },
    5: { text: "SOLICITUD PENDIENTE", color: "deep-orange", progress: 0 },
    6: { text: "SOLICITUD RECHAZADA", color: "grey darken-1", progress: 0 },
    7: { text: "REPROGRAMACIÓN APROBADA", color: "teal", progress: 0 },
};

const DETAIL_STATUS_META = {
    1: { text: "PENDIENTE", color: "warning", progress: 0 },
    2: { text: "EN PROCESO", color: "blue", progress: 50 },
    3: { text: "FINALIZADO", color: "success", progress: 100 },
    4: { text: "VENCIDO", color: "error", progress: 0 },
    5: { text: "SOLICITUD PENDIENTE", color: "deep-orange", progress: 0 },
    6: { text: "SOLICITUD RECHAZADA", color: "grey darken-1", progress: 0 },
    7: { text: "REPROGRAMACIÓN APROBADA", color: "teal", progress: 0 },
};

const DEF_IDS = {
    TYPE_MAINTENANCE: 1156,
    TYPE_EQUIPMENT: 1530,
    EQUIPMENT_STATUS: 1541,
    GENERAL_MAINTENANCE_STATUS: 1629,
};

const DEFAULT_PAGE_SIZE = 25;

export default {
    data: () => ({
        DEF_IDS,
        DEFAULT_PAGE_SIZE,
        footerProps: { showCurrentPage: true, showFirstLastPage: true },

        rangeStart: null,
        rangeEnd: null,
        selectedDate: null,
        DaySelectedInModal: null,
        isEdit: false,
        saving: false,
        loadingSupports: false,
        loadingEdit: false,
        deleting: false,
        equipmentCrudKey: 0,
        TotalMaintenancesScrud: 0,
        FollowUpMaintenanceSelected: null,
        releasingEquipmentId: null,

        animatedEquipmentProgress: {},
        followUpAnimationFrame: null,

        currentYear: new Date().getFullYear(),
        currentMonth: new Date().getMonth(),

        weekDays: ["D", "L", "M", "Mi", "J", "V", "S"],
        months: [
            "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
            "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
        ],

        dialog: false,
        modalFollowUp: false,
        modalReport: false,
        reportSelected: null,
        FollowUpEquipments: [],
        MaintenanceSelected: null,
        MaintenanceDetailsSelected: null,
        EquipmentsSelected: [],
        EquipmentPageIds: [],
        EquipmentIdsInEditList: [],
        Supports: [],
        SupportsSelected: [],
        FullNameSupport: null,
        TypeMaintenance: null,
        TypeEquipmentMaintenance: null,
        TemporaryIDForDetails: -1,

        modalReprogramDecision: false,
        loadingDecisionReprogram: false,
        reprogramDecisionForm: {
            MdrID: 0,
            EmdID: 0,
            StatusReprogram: 5,

            SolicitedDate: null,
            SolicitedByUserID: null,

            ApprovedDate: null,
            ApprovedByUserID: null,

            ReasonReprogramType: 0,
            NameReasonReprogramType: "",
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
            SolicitedByUserName: "",
            NameStatusReprogram: "",
            RejectObservation: ""
        },

        filterEquipmentMaintenance: { DateStart: null, DateEnd: null, StatusMaintenanceGeneral: null },
        config: {
            model: {
                TemID: "ID",
                FullNameSupport: "string",
                SecCreate: "date",
                MaintenanceDate: "date",
                StatusMaintenanceGeneral: "string"
            },
            service: _sEquipmentMaintenanceTI,
            headers: [
                { text: "ID", value: "TemID", width: 60 },
                { text: "Nombre Soporte", value: "FullNameSupport" },
                { text: "Fecha Mantenimiento", value: "MaintenanceDate", width: 150 },
                { text: "Tipo de equipo", value: "TypeEquipmentMaintenance", width: 120 },
                { text: "Estado General", value: "StatusMaintenanceGeneral", width: 120 },
                { text: "Acciones", value: "actionsMainScrud" },
            ]
        },

        configSoport: {
            model: {
                NtpID: "ID",
                FullNameSoport: "FullNameSoport"
            },
            headers: [
                { text: "ID", value: "NtpID", width: 60 },
                { text: "Nombre Soporte", value: "FullNameSoport" }
            ]
        },

        configEquipmentsEdition: {
            model: {
                CgeID: "ID",
                CgeSerie: "string",
                status_view: "string"
            },
            headers: [
                { text: "ID", value: "CgeID", width: 60, sortable: true },
                { text: "Serie", value: "CgeSerie", align: "center", sortable: true },
                { text: "Estado", value: "status_view", width: 150, align: "center", sortable: false },
                { text: "Acciones", value: "delete", width: 70, sortable: false }
            ]
        },

        configCreateSelectedEquipments: {
            headers: [
                { text: "ID", value: "CgeID", width: 60, sortable: true },
                // { text: "Equipo", value: "CgeTypeEquipmentName", sortable: true },
                { text: "Serie", value: "CgeSerie", sortable: true },
                { text: "Acciones", value: "remove", width: 70, sortable: false }
            ]
        },

        filterEquipment: { CgeTypeEquipment: null, AreID: null, CgeStatus: null },
        configEquipment: {
            model: {
                CgeID: "ID",
                CgeStatusName: "string"
            },
            service: _sTicEquipment,
            headers: [
                { text: "ID", value: "CgeID", width: 60, sortable: true },
                { text: "Nombre del Equipo", value: "CgeTypeEquipmentName", width: 120, sortable: true },
                { text: "Serie", value: "CgeSerie", align: "center", sortable: true },
                { text: "Área", value: "AreName", align: "center", sortable: true },
                { text: "Estado", value: "CgeStatusName", width: 80, align: "center", sortable: true },
            ]
        }
    }),
    computed: {
        monthName() {
            return this.months[this.currentMonth];
        },
        calendarDays() {
            const firstDay = new Date(this.currentYear, this.currentMonth, 1).getDay();
            const totalDays = new Date(this.currentYear, this.currentMonth + 1, 0).getDate();
            const days = [];

            for (let i = 0; i < firstDay; i++) {
                days.push({ number: "", key: `empty-${i}` });
            }

            for (let i = 1; i <= totalDays; i++) {
                const date = new Date(this.currentYear, this.currentMonth, i);
                days.push({
                    number: i,
                    date,
                    key: `${this.currentYear}-${this.currentMonth}-${i}`
                });
            }

            return days;
        },
        GetTitleModal() {
            if (!this.selectedDate) return "";

            if (this.isEdit) {
                return `Editar mantenimiento para la fecha: ${this.selectedDate.getDate()} de ${this.monthName} ${this.selectedDate.getFullYear()}`;
            }

            return `Registro de mantenimiento de Equipos TI para la fecha: ${this.selectedDate.getDate()} de ${this.monthName} ${this.selectedDate.getFullYear()}`;
        },
        rangeDates() {
            if (!this.rangeStart || !this.rangeEnd) return [];

            const dates = [];
            const current = this.normalizeDate(this.rangeStart);
            const end = this.normalizeDate(this.rangeEnd);

            while (current <= end) {
                dates.push(new Date(current));
                current.setDate(current.getDate() + 1);
            }

            return dates;
        },
        equipmentsVisible() {
            const details =
                this.MaintenanceDetailsSelected?.TicEquipmentMaintenances?.[0]?.TicEquipmentMaintenanceDetails ?? [];

            return details.map(item => {
                const normalizedStatus = Number(
                    item.StatusMaintenanceByEquipment ??
                    item.StatusMaintenanceView ??
                    item.StatusMaintenance ??
                    1
                );

                const rawStatusName = String(
                    item.NameStatusMaintenanceByEquipment ||
                    item.NameStatusMaintenance ||
                    ""
                ).trim().toUpperCase();

                const isNew =
                    item.IsNew === true ||
                    Number(item.EmdID) < 0 ||
                    rawStatusName === "NUEVO";

                const finalStatusName = isNew
                    ? "NUEVO"
                    : (rawStatusName || this.getTextEquipmentEditStatus(normalizedStatus, ""));

                return {
                    ...item,
                    StatusMaintenanceByEquipment: normalizedStatus,
                    NameStatusMaintenanceByEquipment: finalStatusName,
                    IsNew: isNew,

                    // nuevos campos directos para la tabla
                    status_view: finalStatusName,
                    status_color: this.getColorEquipmentEditStatus(normalizedStatus, finalStatusName),
                    can_delete: isNew
                };
            });
        },
        configEquipmentComputed() {
            const headers = [
                { text: "ID", value: "CgeID", width: 60, sortable: true },
                { text: "Nombre del Equipo", value: "CgeTypeEquipmentName", width: 140, sortable: true },
                { text: "Serie", value: "CgeSerie", align: "center", sortable: true }
            ];

            if (this.isEdit) {
                headers.push({ text: "Lista", value: "InEditList", width: 90, align: "center", sortable: false });
            } else {
                headers.push({ text: "Selección", value: "SelectedForCreate", width: 100, align: "center", sortable: false });
            }

            headers.push(
                { text: "Área", value: "AreName", align: "center", sortable: true },
                { text: "Estado", value: "CgeStatusName", width: 90, align: "center", sortable: true }
            );

            return {
                ...this.configEquipment,
                headers
            };
        },
        newEquipmentsInEditCount() {
            return this.equipmentsVisible.filter(item => item.IsNew || item.EmdID < 0).length;
        },
        reportRAMs() {
            return this.parseReportList(this.reportSelected?.TicEquipmentMaintenanceReportRAMs);
        },
        reportStorages() {
            return this.parseReportList(this.reportSelected?.TicEquipmentMaintenanceReportStorages);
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
                { label: "Falla reportada", value: r.ReportedFailure },
                { label: "Problema encontrado", value: r.ProblemFound },
                { label: "Acciones tomadas", value: r.ActionsTaken },
                { label: "Observaciones finales", value: r.FinalObservations },
                { label: "Recomendaciones", value: r.Recommendations },
                { label: "Observación RAM", value: r.RAMNote },
                { label: "Observación almacenamiento", value: r.StorageNote },
                { label: "Observación procesador", value: r.ProcessorObservation },
            ].filter(x => x.value);
        },
    },
    watch: {
        TypeMaintenance(newVal, oldVal) {
            if (this.isEdit) return;

            if (oldVal !== undefined && newVal !== oldVal) {
                this.resetEquipmentSelection();
                this.reloadEquipmentCrud();
            }
        },
        TypeEquipmentMaintenance(newVal, oldVal) {
            this.filterEquipment.CgeTypeEquipment = newVal || null;

            if (this.isEdit) return;

            if (oldVal !== undefined && newVal !== oldVal) {
                this.resetEquipmentSelection();
                this.reloadEquipmentCrud();
            }
        },
        modalFollowUp(newValue) {
            if (!newValue) {
                this.stopFollowUpProgressAnimation();
                this.animatedEquipmentProgress = {};
            }
        },
    },
    beforeDestroy() {
        this.stopFollowUpProgressAnimation();
    },
    methods: {
        getUserId() {
            return parseInt(this.$fun.getUserID());
        },
        getStatusMeta(status) {
            return STATUS_META[status] || { text: "Desconocido", color: "grey", progress: 0 };
        },
        getEquipmentStatusColor(status) {
            switch (status) {
                case 1: return "success";
                case 2: return "yellow";
                case 3: return "error";
                case 5: return "blue";
                default: return "white";
            }
        },
        getColorStatusMaintenanceGeneral(status) {
            return this.getStatusMeta(status).color;
        },
        getTextStatusMaintenanceGeneral(status) {
            return this.getStatusMeta(status).text;
        },
        getProgress(status) {
            return this.getStatusMeta(status).progress;
        },
        prevMonth() {
            if (this.currentMonth === 0) {
                this.currentMonth = 11;
                this.currentYear--;
                return;
            }
            this.currentMonth--;
        },
        nextMonth() {
            if (this.currentMonth === 11) {
                this.currentMonth = 0;
                this.currentYear++;
                return;
            }
            this.currentMonth++;
        },
        normalizeDate(value) {
            if (!value) return null;

            if (value instanceof Date) {
                return new Date(value.getFullYear(), value.getMonth(), value.getDate());
            }

            if (typeof value === "string") {
                const clean = value.split("T")[0];
                const parts = clean.split("-").map(Number);
                if (parts.length === 3 && parts.every(Number.isFinite)) {
                    return new Date(parts[0], parts[1] - 1, parts[2]);
                }
            }

            const date = new Date(value);
            return new Date(date.getFullYear(), date.getMonth(), date.getDate());
        },
        formatDateTime(value) {
            const date = new Date(value);
            const pad = number => String(number).padStart(2, "0");
            return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())} ${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`;
        },
        selectDay(day) {
            if (this.isEdit || !day?.date) return;

            const dateCurrent = this.normalizeDate(new Date());
            const dateSelected = this.normalizeDate(day.date);

            if (dateSelected < dateCurrent) {
                this.$fun.alert("El rango de fechas es a partir del día actual hacía adelante.", "warning");
                return;
            }

            if (!this.rangeStart) {
                this.rangeStart = dateSelected;
                this.rangeEnd = null;
                return;
            }

            if (this.rangeStart && !this.rangeEnd) {
                const start = this.normalizeDate(this.rangeStart);

                if (dateSelected < start) {
                    this.rangeEnd = start;
                    this.rangeStart = dateSelected;
                } else {
                    this.rangeEnd = dateSelected;
                }
                return;
            }

            this.rangeStart = dateSelected;
            this.rangeEnd = null;
        },
        getDayStyle(day) {
            if (!day?.date) return { padding: "6px", textAlign: "center" };

            const today = this.normalizeDate(new Date());
            const currentDay = this.normalizeDate(day.date);
            const start = this.rangeStart ? this.normalizeDate(this.rangeStart) : null;
            const end = this.rangeEnd ? this.normalizeDate(this.rangeEnd) : null;

            const isPast = currentDay < today;
            const isStart = start && currentDay.getTime() === start.getTime();
            const isEnd = end && currentDay.getTime() === end.getTime();
            const isInRange = start && end && currentDay.getTime() > start.getTime() && currentDay.getTime() < end.getTime();
            const isSelectedEditDay = start && currentDay.getTime() === start.getTime();

            if (this.isEdit && !isSelectedEditDay) {
                return {
                    padding: "6px",
                    textAlign: "center",
                    cursor: "not-allowed",
                    borderRadius: "6px",
                    backgroundColor: "#CCCCCC",
                    color: "#888888"
                };
            }

            return {
                padding: "6px",
                textAlign: "center",
                cursor: isPast ? "not-allowed" : "pointer",
                borderRadius: "6px",
                backgroundColor: isPast
                    ? "#777777"
                    : (isStart || isEnd)
                        ? "#1976D2"
                        : isInRange
                            ? "#90CAF9"
                            : "#f5f5f5",
                color: isPast
                    ? "#BBBBBB"
                    : (isStart || isEnd)
                        ? "white"
                        : "black"
            };
        },
        generateTempId() {
            return this.TemporaryIDForDetails--;
        },
        getAuditCreate() {
            return {
                SecStatus: 1,
                UsrCreateID: this.getUserId(),
                SecCreate: new Date(),
                UsrUpdateID: null,
                SecUpdate: null
            };
        },
        getAuditUpdate() {
            return {
                UsrUpdateID: this.getUserId(),
                SecUpdate: new Date()
            };
        },
        reloadEquipmentCrud() {
            this.equipmentCrudKey += 1;
        },
        resetEquipmentSelection() {
            this.EquipmentsSelected = [];
            this.EquipmentPageIds = [];
        },
        resetFormState() {
            this.rangeStart = null;
            this.rangeEnd = null;
            this.selectedDate = null;
            this.DaySelectedInModal = null;
            this.isEdit = false;
            this.dialog = false;
            this.loadingEdit = false;
            this.MaintenanceSelected = null;
            this.MaintenanceDetailsSelected = null;
            this.resetEquipmentSelection();
            this.SupportsSelected = [];
            this.FullNameSupport = null;
            this.TypeMaintenance = null;
            this.TypeEquipmentMaintenance = null;
            this.TemporaryIDForDetails = -1;
            this.filterEquipment.CgeTypeEquipment = null;
            this.filterEquipment.AreID = null;
            this.filterEquipment.CgeStatus = null;
            this.currentYear = new Date().getFullYear();
            this.currentMonth = new Date().getMonth();
            this.EquipmentIdsInEditList = [];
            this.reloadEquipmentCrud();
        },
        close() {
            this.resetFormState();
            this.$refs.scrudEquipments?.refresh?.();
            this.resetMainScrud();
        },
        resetMainScrud() {
            this.$refs.scrudMaintenanceGeneral?.refresh?.();
            this.$refs.scrudMaintenanceGeneral?.$refs?.toolbar?.showForm(false, false);
        },
        syncEditEquipmentIds() {
            const details = this.equipmentsVisible;
            this.EquipmentIdsInEditList = details.map(item => item.CgeID);
        },
        isEquipmentInEditList(cgeId) {
            return this.EquipmentIdsInEditList.includes(cgeId);
        },
        isCreateEquipmentSelected(cgeId) {
            return this.EquipmentsSelected.some(item => item.CgeID === cgeId);
        },
        syncEditEquipmentsSelected() {
            const details = this.equipmentsVisible;

            this.EquipmentsSelected = details.map(item => ({
                CgeID: item.CgeID,
                CgeStatus: item.CgeStatus,
                SecStatus: item.SecStatus,
                StatusMaintenanceByEquipment: item.StatusMaintenanceByEquipment,
                NameStatusMaintenanceByEquipment: item.status_view,
                IsNew: item.can_delete,
                EmdID: item.EmdID
            }));

            this.syncEditEquipmentIds();
        },
        canSelectEquipments(showAlert = false) {
            if (!this.TypeMaintenance) {
                if (showAlert) {
                    this.$fun.alert("Primero debe seleccionar el tipo de mantenimiento.", "warning");
                }
                return false;
            }

            if (!this.TypeEquipmentMaintenance) {
                if (showAlert) {
                    this.$fun.alert("Primero debe seleccionar el tipo de equipo.", "warning");
                }
                return false;
            }

            return true;
        },
        extractRowsFromScrud(payload) {
            if (Array.isArray(payload)) return payload;
            if (Array.isArray(payload?.data)) return payload.data;
            if (Array.isArray(payload?.rows)) return payload.rows;
            if (Array.isArray(payload?.items)) return payload.items;
            if (Array.isArray(payload?.data?.data)) return payload.data.data;
            return [];
        },
        syncEquipmentPageData(payload) {
            const rows = this.extractRowsFromScrud(payload);
            this.EquipmentPageIds = rows.map(row => row.CgeID);
        },
        sanitizeCreateSelection(selected = []) {
            let typeErrorShown = false;
            let statusErrorShown = false;
            const valid = [];

            for (const eq of selected) {
                if (eq.CgeTypeEquipment !== this.TypeEquipmentMaintenance) {
                    if (!typeErrorShown) {
                        this.$fun.alert("Solo puede seleccionar equipos del tipo elegido en 'Tipo de equipo'.", "warning");
                        typeErrorShown = true;
                    }
                    continue;
                }

                if (eq.CgeStatus == 5) {
                    if (!statusErrorShown) {
                        this.$fun.alert("Hay equipos seleccionados que ya se encuentran en mantenimiento.", "warning");
                        statusErrorShown = true;
                    }
                    continue;
                }

                valid.push(eq);
            }

            return valid;
        },
        mergeCreateSelection(selectedOnCurrentPage) {
            const currentPageIds = new Set(this.EquipmentPageIds);
            const selectedFromOtherPages = this.EquipmentsSelected.filter(eq => !currentPageIds.has(eq.CgeID));
            const merged = [...selectedFromOtherPages, ...selectedOnCurrentPage];
            const seen = new Set();

            this.EquipmentsSelected = merged.filter(eq => {
                if (seen.has(eq.CgeID)) return false;
                seen.add(eq.CgeID);
                return true;
            });
        },
        getEquipmentsSelected(event) {
            const selected = Array.isArray(event) ? event : [];

            if (!this.canSelectEquipments(false)) {
                this.resetEquipmentSelection();
                return;
            }

            if (!this.isEdit) {
                const validSelectedOnCurrentPage = this.sanitizeCreateSelection(selected);
                this.mergeCreateSelection(validSelectedOnCurrentPage);
                return;
            }

            const maintenance = this.MaintenanceDetailsSelected?.TicEquipmentMaintenances?.[0];
            if (!maintenance) return;

            const currentDetails = Array.isArray(maintenance.TicEquipmentMaintenanceDetails)
                ? [...maintenance.TicEquipmentMaintenanceDetails]
                : [];

            const currentIds = new Set(currentDetails.map(item => item.CgeID));

            const newEquipments = selected
                .filter(eq => !currentIds.has(eq.CgeID))
                .filter(eq => {
                    if (eq.CgeStatus == 5) {
                        this.$fun.alert("Este equipo ya se encuentra en mantenimiento.", "warning");
                        return false;
                    }

                    if (eq.CgeTypeEquipment !== this.TypeEquipmentMaintenance) {
                        this.$fun.alert("Este equipo no pertenece a la misma categoría que a los de la lista.", "warning");
                        return false;
                    }

                    return true;
                })
                .map(eq => ({
                    ...eq,
                    TemID: maintenance.TemID,
                    StatusMaintenance: 1,
                    StatusMaintenanceByEquipment: 1,
                    NameStatusMaintenanceByEquipment: "NUEVO",
                    EmdID: this.generateTempId(),
                    IsNew: true
                }));

            if (!newEquipments.length) return;

            const updatedDetails = [...currentDetails, ...newEquipments].map(equipment => {
                const normalizedStatus = Number(
                    equipment.StatusMaintenanceByEquipment ??
                    equipment.StatusMaintenanceView ??
                    equipment.StatusMaintenance ??
                    1
                );

                const rawStatusName = String(
                    equipment.NameStatusMaintenanceByEquipment ||
                    equipment.NameStatusMaintenance ||
                    ""
                ).trim().toUpperCase();

                const isNew =
                    equipment.IsNew === true ||
                    Number(equipment.EmdID) < 0 ||
                    rawStatusName === "NUEVO";

                const finalStatusName = isNew
                    ? "NUEVO"
                    : (rawStatusName || this.getTextEquipmentEditStatus(normalizedStatus, ""));

                return {
                    ...equipment,
                    StatusMaintenanceByEquipment: normalizedStatus,
                    NameStatusMaintenanceByEquipment: finalStatusName,
                    IsNew: isNew
                };
            });

            this.$set(maintenance, "TicEquipmentMaintenanceDetails", updatedDetails);

            this.syncEditEquipmentsSelected();
            this.syncEditEquipmentIds();
            this.$forceUpdate();

            this.$fun.alert("Equipo agregado a la lista.", "success");
        },
        removeCreateSelectedEquipment(itemEquipment) {
            if (this.isEdit) return;
            this.EquipmentsSelected = this.EquipmentsSelected.filter(item => item.CgeID !== itemEquipment.CgeID);
            this.reloadEquipmentCrud();
        },
        getValidationMessage() {
            if (this.isEdit) {
                const validation = this.getEditValidation();
                if (!validation.valid) return validation.message;
                if (!this.newEquipmentsInEditCount) return "Agregue al menos un equipo nuevo.";
                return null;
            }

            if (!this.rangeStart || !this.rangeEnd) return "Seleccione un rango de fechas.";
            if (!this.selectedDate) return "Seleccione un día para registrar el mantenimiento.";

            const selectedDate = this.normalizeDate(this.selectedDate);
            const rangeStart = this.normalizeDate(this.rangeStart);
            const rangeEnd = this.normalizeDate(this.rangeEnd);

            if (selectedDate < rangeStart || selectedDate > rangeEnd) {
                return "La fecha del mantenimiento debe estar dentro del rango seleccionado.";
            }

            if (!this.TypeMaintenance) return "Seleccione el tipo de mantenimiento.";
            if (!this.TypeEquipmentMaintenance) return "Seleccione el tipo de equipo.";
            if (!this.SupportsSelected?.length) return "Seleccione al menos un soporte técnico.";
            if (!this.EquipmentsSelected?.length) return "Seleccione al menos un equipo.";
            if (this.SupportsSelected.length > this.EquipmentsSelected.length) {
                return "No puede asignar más soportes que equipos.";
            }

            return null;
        },
        rowMaintenanceSelected(row) {
            if (!row?.length) {
                this.MaintenanceSelected = null;
                return;
            }
            this.MaintenanceSelected = row[0];
        },
        async ensureSupportsLoaded() {
            if (this.Supports.length) return;

            try {
                this.loadingSupports = true;
                const resp = await _sEquipmentMaintenanceTI.listGetSupportStaff({ FullNameSoport: "" }, this.$fun.getUserID());
                if (resp.status === 200) {
                    this.Supports = resp.data || [];
                }
            } finally {
                this.loadingSupports = false;
            }
        },
        mapMaintenanceDetails(equipments) {
            const first = equipments[0];

            return {
                EmgID: first.EmgID,
                MaintenanceDateStart: first.MaintenanceDateStart,
                MaintenanceDateEnd: first.MaintenanceDateEnd,
                SecStatus: first.SecStatus,
                UsrCreateID: first.UsrCreateID,
                SecCreate: first.SecCreate,
                UsrUpdateID: null,
                SecUpdate: null,
                TicEquipmentMaintenances: [{
                    TemID: first.TemID,
                    TypeMaintenance: first.TypeMaintenance,
                    NtpID: first.NtpID,
                    NameSupportNtpID: first.NameSupportNtpID,
                    EmgID: first.EmgID,
                    MaintenanceDate: first.MaintenanceDate,
                    TypeEquipmentMaintenance: first.TypeEquipmentMaintenance,
                    StatusMaintenanceGeneral: first.StatusMaintenanceGeneral,
                    SecStatus: first.SecStatus,
                    UsrCreateID: first.UsrCreateID,
                    SecCreate: first.SecCreate,
                    UsrUpdateID: this.getUserId(),
                    SecUpdate: new Date(),
                    TicEquipmentMaintenanceDetails: equipments.map(equipment => ({
                        ...equipment,
                        SecStatus: equipment.SecStatus ?? 1,
                        StatusMaintenance: equipment.StatusMaintenance ?? 1,
                        StatusMaintenanceByEquipment: Number(equipment.StatusMaintenanceByEquipment ?? 1),
                        NameStatusMaintenanceByEquipment: String(
                            equipment.NameStatusMaintenanceByEquipment || "PENDIENTE"
                        ).trim().toUpperCase(),
                        HasReportCreated: equipment.HasReportCreated || 0,
                        ReleasedByManager: equipment.ReleasedByManager || 0,
                        IsNew: equipment.IsNew === true || Number(equipment.EmdID) < 0
                    }))
                }]
            };
        },
        async EditEvent(event) {
            const selectedItem = event?.[0] || this.MaintenanceSelected;
            const validation = this.getEditValidation(selectedItem);

            if (!validation.valid) {
                this.$fun.alert(validation.message, "warning");
                return;
            }

            try {
                this.loadingEdit = true;
                this.isEdit = true;

                const selectedDate = this.normalizeDate(selectedItem.MaintenanceDate);
                this.rangeStart = selectedDate;
                this.rangeEnd = selectedDate;
                this.currentYear = selectedDate.getFullYear();
                this.currentMonth = selectedDate.getMonth();

                const dataMaintenanceDetails = await _sEquipmentMaintenanceTI.getMaintenanceByID(selectedItem.TemID, this.$fun.getUserID());
                if (dataMaintenanceDetails.status !== 200 || !dataMaintenanceDetails.data?.length) {
                    throw new Error("No se pudo obtener el detalle del mantenimiento.");
                }

                this.MaintenanceDetailsSelected = this.mapMaintenanceDetails(dataMaintenanceDetails.data);
                await this.openModal(this.MaintenanceDetailsSelected.TicEquipmentMaintenances[0].MaintenanceDate);
            } catch (error) {
                this.$fun.alert("No se pudo cargar el detalle del mantenimiento.", "error");
                this.isEdit = false;
            } finally {
                this.loadingEdit = false;
            }
        },
        openModalFollowUp(dataMaintenance) {
            const selectedGeneralStatus = Number(
                this.FollowUpMaintenanceSelected?.StatusMaintenanceGeneral ?? 0
            );

            this.FollowUpEquipments = (Array.isArray(dataMaintenance) ? dataMaintenance : []).map(item => {
                const status = Number(
                    item.StatusMaintenanceByEquipment ??
                    item.StatusMaintenance ??
                    0
                );

                return {
                    ...item,
                    StatusMaintenanceByEquipment: status,
                    NameStatusMaintenanceByEquipment: this.getTextStatusMaintenanceByEquipment(status),
                    StatusMaintenanceGeneral: selectedGeneralStatus || Number(item.StatusMaintenanceGeneral ?? 0),

                    HasReportCreated:
                        item.HasReportCreated === 1 ||
                        item.HasReportCreated === "1" ||
                        item.HasReportCreated === true ||
                        item.HasReportCreated === "true",

                    ReleasedByManager:
                        item.ReleasedByManager === 1 ||
                        item.ReleasedByManager === "1" ||
                        item.ReleasedByManager === true ||
                        item.ReleasedByManager === "true"
                };
            });

            this.resetFollowUpProgress();
            this.modalFollowUp = true;

            this.$nextTick(() => {
                this.animateFollowUpProgress();
            });
        },
        async openModal(date) {
            this.dialog = true;
            this.selectedDate = this.normalizeDate(date);
            this.DaySelectedInModal = this.selectedDate.getDate();

            await this.ensureSupportsLoaded();

            if (this.isEdit) {
                const maintenance = this.MaintenanceDetailsSelected?.TicEquipmentMaintenances?.[0];
                if (!maintenance) return;

                this.TypeMaintenance = maintenance.TypeMaintenance;
                this.TypeEquipmentMaintenance = maintenance.TypeEquipmentMaintenance;
                this.filterEquipment.CgeTypeEquipment = maintenance.TypeEquipmentMaintenance;
                this.FullNameSupport = maintenance.NameSupportNtpID;
                this.SupportsSelected = [{ NtpID: maintenance.NtpID }];
                this.syncEditEquipmentsSelected();
                this.reloadEquipmentCrud();
                return;
            }

            this.filterEquipment.CgeTypeEquipment = this.TypeEquipmentMaintenance || null;
        },
        funDeleteEquipmentsSelected(itemEquipment) {
            if (!this.isEdit) return;

            if (!this.isNewEquipmentInEdit(itemEquipment)) {
                this.$fun.alert("Solo puede quitar equipos nuevos agregados en esta edición.", "warning");
                return;
            }

            const maintenance = this.MaintenanceDetailsSelected?.TicEquipmentMaintenances?.[0];
            if (!maintenance) return;

            maintenance.TicEquipmentMaintenanceDetails =
                maintenance.TicEquipmentMaintenanceDetails.filter(
                    item => item.CgeID !== itemEquipment.CgeID
                );

            this.syncEditEquipmentsSelected();
        },
        AddEventClick() {
            this.resetFormState();
        },
        SetTotalMaintenancesScrud(event) {
            this.TotalMaintenancesScrud = parseInt(event?.recordsTotal || 0);
        },
        buildEditPayload() {
            const maintenance = this.MaintenanceDetailsSelected?.TicEquipmentMaintenances?.[0];
            if (!maintenance) return null;

            return {
                ...this.MaintenanceDetailsSelected,
                ...this.getAuditUpdate(),
                TicEquipmentMaintenances: [
                    {
                        ...maintenance,
                        ...this.getAuditUpdate(),
                        TicEquipmentMaintenanceDetails: maintenance.TicEquipmentMaintenanceDetails
                            .filter(item => item.IsNew || item.EmdID < 0)
                    }
                ]
            };
        },
        buildCreatePayload() {
            if (!this.EquipmentsSelected?.length || !this.SupportsSelected?.length) return null;

            const base = Math.floor(this.EquipmentsSelected.length / this.SupportsSelected.length);
            let remainder = this.EquipmentsSelected.length % this.SupportsSelected.length;
            let index = 0;

            const maintenances = this.SupportsSelected.map(support => {
                const amount = base + (remainder-- > 0 ? 1 : 0);
                const details = [];

                for (let i = 0; i < amount; i++) {
                    const equipment = this.EquipmentsSelected[index++];
                    if (!equipment) break;

                    details.push({
                        EmdID: 0,
                        TemID: 0,
                        CgeID: equipment.CgeID,
                        StatusMaintenance: 1,
                        HasReportCreated: 0,
                        ReleasedByManager: equipment?.ReleasedByManager || 0,
                        ...this.getAuditCreate()
                    });
                }

                return {
                    TemID: 0,
                    TypeMaintenance: this.TypeMaintenance,
                    NtpID: support.NtpID,
                    EmgID: 0,
                    MaintenanceDate: this.selectedDate,
                    TypeEquipmentMaintenance: this.TypeEquipmentMaintenance,
                    StatusMaintenanceGeneral: 1,
                    ...this.getAuditCreate(),
                    TicEquipmentMaintenanceDetails: details
                };
            });

            return {
                EmgID: 0,
                MaintenanceDateStart: this.formatDateTime(this.rangeStart),
                MaintenanceDateEnd: this.formatDateTime(this.rangeEnd),
                ...this.getAuditCreate(),
                TicEquipmentMaintenances: maintenances
            };
        },
        async save() {
            const error = this.getValidationMessage();
            if (error) {
                this.$fun.alert(error, "warning");
                return;
            }

            const dataSendToServer = this.isEdit ? this.buildEditPayload() : this.buildCreatePayload();
            if (!dataSendToServer) {
                this.$fun.alert("No se pudo preparar la información del mantenimiento.", "warning");
                return;
            }

            try {
                this.saving = true;
                const result = await _sEquipmentMaintenanceTI.save(dataSendToServer, this.$fun.getUserID());
                if (result.status === 200) {
                    this.$fun.alert(this.isEdit ? "Mantenimiento actualizado." : "Mantenimiento registrado.", "success");
                    this.close();
                } else {
                    this.$fun.alert(result.Message, "warning");
                }
            } catch (error) {
                const message =
                    error?.response?.data?.Message ||
                    error?.response?.data?.message ||
                    error?.message ||
                    "Ocurrió un error al guardar el mantenimiento.";

                this.$fun.alert(message, "warning");
            } finally {
                this.saving = false;
            }
        },
        async deleteScrud() {
            if (!this.MaintenanceSelected?.TemID) {
                this.$fun.alert("Seleccione un mantenimiento para eliminarlo.", "warning");
                return;
            }

            if (!this.canEditMaintenance()) {
                this.$fun.alert("Solo se puede eliminar un mantenimiento en estado pendiente.", "warning");
                return;
            }

            const resultQuestion = await this.$fun.alert("¿Seguro que quiere eliminar este mantenimiento?", "question");
            if (!resultQuestion?.value) return;

            try {
                this.deleting = true;
                const result = await _sEquipmentMaintenanceTI.deleteMaintenanceByID(this.MaintenanceSelected.TemID, this.$fun.getUserID());
                if (result.status === 200) {
                    this.$fun.alert("Mantenimiento eliminado.", "success");
                    this.resetMainScrud();
                    this.$refs.scrudEquipments?.refresh?.();
                    this.MaintenanceSelected = null;
                }
            } catch (error) {
                this.$fun.alert("No se pudo eliminar el mantenimiento.", "error");
            } finally {
                this.deleting = false;
            }
        },
        async asignEquip(item) {
            try {
                this.FollowUpMaintenanceSelected = item;

                const dataMaintenanceDetails = await _sEquipmentMaintenanceTI.getMaintenanceByID(
                    item.TemID,
                    this.$fun.getUserID()
                );

                if (dataMaintenanceDetails.status === 200) {
                    this.openModalFollowUp(dataMaintenanceDetails.data);
                }
            } catch (error) {
                this.$fun.alert("No se pudo obtener el detalle del mantenimiento.", "error");
            }
        },
        canEditMaintenance(item = this.MaintenanceSelected) {
            return this.getEditValidation(item).valid;
        },
        getEditValidation(item = this.MaintenanceSelected) {
            if (!item) {
                return {
                    valid: false,
                    message: "Seleccione un mantenimiento para editarlo."
                };
            }

            switch (item?.StatusMaintenanceGeneral) {
                case 1:
                    return { valid: true, message: "" };
                case 2:
                    return {
                        valid: false,
                        message: "No se puede editar porque el soporte ya inició el mantenimiento."
                    };
                case 3:
                    return {
                        valid: false,
                        message: "No se puede editar porque el mantenimiento ya fue finalizado."
                    };
                case 4:
                    return {
                        valid: false,
                        message: "No se puede editar porque el mantenimiento está vencido."
                    };
                case 5:
                    return {
                        valid: false,
                        message: "No se puede editar porque el mantenimiento está inconcluso o en reprogramación."
                    };
                case 6:
                    return {
                        valid: false,
                        message: "No se puede editar porque el mantenimiento tiene una solicitud rechazada."
                    };
                case 7:
                    return {
                        valid: false,
                        message: "No se puede editar porque el mantenimiento tiene una reprogramación aprobada."
                    };
                default:
                    return {
                        valid: false,
                        message: "El estado del mantenimiento no es válido para edición."
                    };
            }
        },
        canViewReport(equipment) {
            const status = Number(
                equipment?.StatusMaintenanceByEquipment ?? equipment?.StatusMaintenanceGeneral
            );

            const hasReport =
                equipment?.HasReportCreated === 1 ||
                equipment?.HasReportCreated === "1" ||
                equipment?.HasReportCreated === true ||
                equipment?.HasReportCreated === "true";

            return status === 3 && hasReport;
        },
        async viewReport(equipment) {
            try {
                const { data } = await _sAssignedEquipments.getReportByID(
                    equipment.EmdID,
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
        formatReportLabel(key) {
            return key.replace(/([A-Z])/g, " $1").trim();
        },
        formatReportValue(key, value) {
            if (value === null || value === undefined || value === "") return "—";

            if (typeof value === "string" && key.toLowerCase().includes("date")) {
                return value.split("T")[0];
            }

            return value;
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
        canDeleteEquipment(item) {
            return this.isNewEquipmentInEdit(item);
        },

        getColorEquipmentEditStatus(status, name) {
            const normalizedStatus = Number(status);
            const normalizedName = String(name || "").trim().toUpperCase();

            if (normalizedName === "NUEVO") return "info";

            switch (normalizedStatus) {
                case 1: return "warning";
                case 2: return "primary";
                case 3: return "success";
                case 4: return "error";
                case 5: return "deep-orange";
                case 6: return "grey darken-1";
                case 7: return "teal";
                default:
                    switch (normalizedName) {
                        case "PENDIENTE": return "warning";
                        case "EN PROCESO": return "primary";
                        case "FINALIZADO": return "success";
                        case "VENCIDO": return "error";
                        case "MANT. INCONCLUSO":
                        case "MANT INCONCLUSO":
                        case "INCONCLUSO":
                            return "deep-orange";
                        default:
                            return "grey";
                    }
            }
        },

        getTextEquipmentEditStatus(status, name) {
            const normalizedStatus = Number(status);
            const normalizedName = String(name || "").trim().toUpperCase();

            if (normalizedName) return normalizedName;

            switch (normalizedStatus) {
                case 1: return "PENDIENTE";
                case 2: return "EN PROCESO";
                case 3: return "FINALIZADO";
                case 4: return "VENCIDO";
                case 5: return "MANT. INCONCLUSO";
                case 6: return "SOLICITUD RECHAZADA";
                case 7: return "REPROGRAMACIÓN APROBADA";
                default: return "-";
            }
        },
        getRamGapColor(value) {
            const gap = String(value || '').trim().toUpperCase();

            if (!gap) return 'grey';
            if (gap === 'OK') return 'success';

            return 'error';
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
        canReleaseEquipment(equipment) {
            if (equipment?.EmdID === 25) {
                console.log("Evaluando si se puede liberar el equipo:", equipment);
            }
            const equipmentStatus = this.normalizeMaintenanceStatus(
                equipment?.StatusMaintenanceByEquipment,
                equipment?.NameStatusMaintenanceByEquipment
            );

            const hasReport = !!equipment?.HasReportCreated;
            const wasReleasedByManager = !!equipment?.ReleasedByManager;

            return equipmentStatus === 4 && !hasReport && !wasReleasedByManager;
        },

        async reloadFollowUpModal() {
            if (!this.FollowUpMaintenanceSelected?.TemID) return;

            const dataMaintenanceDetails = await _sEquipmentMaintenanceTI.getMaintenanceByID(
                this.FollowUpMaintenanceSelected.TemID,
                this.$fun.getUserID()
            );

            if (dataMaintenanceDetails.status === 200) {
                this.openModalFollowUp(dataMaintenanceDetails.data);
            }
        },

        async releaseEquipment(equipment) {
            if (!equipment?.EmdID) {
                this.$fun.alert("No se encontró el identificador del detalle del mantenimiento.", "warning");
                return;
            }

            const question = await this.$fun.alert(
                "¿Desea liberar este equipo? El detalle quedará como vencido.",
                "question"
            );

            if (!question?.value) return;

            try {
                this.releasingEquipmentId = equipment.EmdID;

                const result = await _sAssignedEquipments.updateStatus({ EmdID: equipment.EmdID, NewStatus: 4 }, this.$fun.getUserID());

                if (result.status === 200) {
                    this.$fun.alert("Equipo liberado correctamente.", "success");

                    await this.reloadFollowUpModal();
                    this.$refs.scrudMaintenanceGeneral?.refresh?.();
                } else {
                    this.$fun.alert(result?.Message || "No se pudo liberar el equipo.", "warning");
                }
            } catch (error) {
                const message =
                    error?.response?.data?.Message ||
                    error?.response?.data?.message ||
                    error?.message ||
                    "Ocurrió un error al liberar el equipo.";

                this.$fun.alert(message, "warning");
            } finally {
                this.releasingEquipmentId = null;
            }
        },
        normalizeMaintenanceStatus(status, name = "") {
            const numeric = Number(status);

            if ([1, 2, 3, 4, 5, 6, 7].includes(numeric)) return numeric;

            const text = String(name || status || "").trim().toUpperCase();

            if (text === "PENDIENTE") return 1;
            if (text === "EN PROCESO") return 2;
            if (text === "FINALIZADO") return 3;
            if (text === "VENCIDO") return 4;
            if (text === "SOLICITUD PENDIENTE" || text === "INCONCLUSO" || text === "MANT. INCONCLUSO" || text === "MANT INCONCLUSO") return 5;
            if (text === "SOLICITUD RECHAZADA") return 6;
            if (text === "REPROGRAMACIÓN APROBADA" || text === "SOLICITUD APROBADA" || text === "REPROGRAMADA APROBADA") return 7;

            return 0;
        },
        formatDisplayValue(value) {
            if (value === null || value === undefined || value === "") return "—";
            return value;
        },

        formatOnlyTime(value) {
            if (!value) return "—";

            // Si viene como "16:21:00"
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
        canReviewReprogram(equipment) {
            const equipmentStatus = this.normalizeMaintenanceStatus(
                equipment?.StatusMaintenanceByEquipment,
                equipment?.NameStatusMaintenanceByEquipment
            );

            return equipmentStatus === 5;
        },

        async openReprogramDecisionModal(equipment) {
            try {
                const resp = await _sAssignedEquipments.getCurrentReprogramByEmdID(
                    equipment.EmdID,
                    this.$fun.getUserID()
                );

                const current = Array.isArray(resp?.data) ? resp.data[0] : resp?.data;

                if (!current) {
                    this.$fun.alert("No se encontró una solicitud pendiente para este equipo.", "warning");
                    return;
                }

                this.reprogramDecisionForm = {
                    MdrID: Number(current.MdrID || 0),
                    EmdID: Number(current.EmdID || 0),
                    StatusReprogram: Number(current.StatusReprogram || 5),

                    SolicitedDate: current.SolicitedDate || null,
                    SolicitedByUserID: current.SolicitedByUserID || null,

                    ApprovedDate: current.ApprovedDate || null,
                    ApprovedByUserID: current.ApprovedByUserID || null,

                    ReasonReprogramType: Number(current.ReasonReprogramType || 0),
                    NameReasonReprogramType: current.NameReasonReprogramType || "",
                    ReasonReprogramDetail: current.ReasonReprogramDetail || "",

                    PreviousScheduledDate: current.PreviousScheduledDate || null,
                    ReprogrammedDate: current.ReprogrammedDate || null,

                    IsCurrent: current.IsCurrent ?? 1,
                    ReasonRejection: current.ReasonRejection || "",
                    SecStatus: current.SecStatus ?? 1,
                    UsrCreateID: current.UsrCreateID || null,
                    SecCreate: current.SecCreate || null,
                    UsrUpdateID: current.UsrUpdateID || null,
                    SecUpdate: current.SecUpdate || null,

                    Operation: null,

                    CgeSerie: current.CgeSerie || equipment.CgeSerie || "",
                    NameStatusMaintenance:
                        current.NameStatusMaintenance ||
                        equipment.NameStatusMaintenanceByEquipment ||
                        "",
                    SolicitedByUserName: current.SolicitedByUserName || "",
                    NameStatusReprogram: current.NameStatusReprogram || "",
                    RejectObservation: ""
                };

                this.modalReprogramDecision = true;
            } catch (error) {
                this.$fun.alert("No se pudo cargar la solicitud de reprogramación.", "error");
            }
        },

        closeReprogramDecisionModal() {
            this.modalReprogramDecision = false;
            this.loadingDecisionReprogram = false;

            this.reprogramDecisionForm = {
                MdrID: 0,
                EmdID: 0,
                StatusReprogram: 5,

                SolicitedDate: null,
                SolicitedByUserID: null,

                ApprovedDate: null,
                ApprovedByUserID: null,

                ReasonReprogramType: 0,
                NameReasonReprogramType: "",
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

                CgeSerie: "",
                NameStatusMaintenance: "",
                SolicitedByUserName: "",
                NameStatusReprogram: "",
                RejectObservation: ""
            };
        },

        async approveReprogramRequest() {
            const confirm = await this.$fun.alert(
                "¿Desea aprobar esta solicitud de reprogramación?",
                "question"
            );
            if (!confirm?.value) return;

            try {
                this.loadingDecisionReprogram = true;

                const payload = this.buildReprogramDecisionPayload("A");

                const result = await _sAssignedEquipments.saveReprogramMaintenance(
                    payload,
                    this.$fun.getUserID()
                );

                if (result?.status === 200 || result?.data) {
                    this.$fun.alert("Solicitud aprobada correctamente.", "success");
                    this.closeReprogramDecisionModal();
                    await this.reloadFollowUpModal();
                    this.$refs.scrudMaintenanceGeneral?.refresh?.();
                } else {
                    this.$fun.alert(result?.Message || "No se pudo aprobar la solicitud.", "warning");
                }
            } catch (error) {
                this.$fun.alert(
                    error?.response?.data?.Message ||
                    error?.response?.data?.message ||
                    error?.message ||
                    "Ocurrió un error al aprobar la solicitud.",
                    "warning"
                );
            } finally {
                this.loadingDecisionReprogram = false;
            }
        },

        async rejectReprogramRequest() {
            if (!this.reprogramDecisionForm.RejectObservation?.trim()) {
                this.$fun.alert("Debe ingresar una observación para rechazar la solicitud.", "warning");
                return;
            }

            const confirm = await this.$fun.alert(
                "¿Desea rechazar esta solicitud de reprogramación?",
                "question"
            );
            if (!confirm?.value) return;

            try {
                this.loadingDecisionReprogram = true;

                const payload = this.buildReprogramDecisionPayload("R");

                const result = await _sAssignedEquipments.saveReprogramMaintenance(
                    payload,
                    this.$fun.getUserID()
                );

                if (result?.status === 200 || result?.data) {
                    this.$fun.alert("Solicitud rechazada correctamente.", "success");
                    this.closeReprogramDecisionModal();
                    await this.reloadFollowUpModal();
                    this.$refs.scrudMaintenanceGeneral?.refresh?.();
                } else {
                    this.$fun.alert(result?.Message || "No se pudo rechazar la solicitud.", "warning");
                }
            } catch (error) {
                this.$fun.alert(
                    error?.response?.data?.Message ||
                    error?.response?.data?.message ||
                    error?.message ||
                    "Ocurrió un error al rechazar la solicitud.",
                    "warning"
                );
            } finally {
                this.loadingDecisionReprogram = false;
            }
        },
        getColorStatusReprogram(value) {
            const normalized = String(value ?? "").trim().toUpperCase();

            switch (normalized) {
                case "5":
                case "SOLICITUD PENDIENTE":
                    return { text: "SOLICITUD PENDIENTE", color: "deep-orange" };

                case "6":
                case "SOLICITUD RECHAZADA":
                    return { text: "SOLICITUD RECHAZADA", color: "error darken-2" };

                case "7":
                case "REPROGRAMADA APROBADA":
                case "SOLICITUD APROBADA":
                    return { text: "REPROGRAMADA APROBADA", color: "success darken-1" };

                default:
                    return { text: value || "-", color: "grey" };
            }
        },
        buildReprogramDecisionPayload(operation) {
            const now = new Date();
            const userId = this.$fun.getUserID();
            const form = this.reprogramDecisionForm;

            return {
                MdrID: Number(form.MdrID || 0),
                EmdID: Number(form.EmdID || 0),

                StatusReprogram: operation === "A" ? 7 : 6,

                SolicitedDate: form.SolicitedDate || now,
                SolicitedByUserID: Number(form.SolicitedByUserID || userId),

                ApprovedDate: now,
                ApprovedByUserID: userId,

                ReasonReprogramType: Number(form.ReasonReprogramType || 0),
                ReasonReprogramDetail: (form.ReasonReprogramDetail || "").trim(),

                PreviousScheduledDate: form.PreviousScheduledDate || null,
                ReprogrammedDate: form.ReprogrammedDate || null,

                IsCurrent: form.IsCurrent ?? 1,
                ReasonRejection:
                    operation === "R"
                        ? (form.RejectObservation || "").trim()
                        : "APROBADA SIN OBSERVACIÓN",

                SecStatus: form.SecStatus ?? 1,

                UsrCreateID: Number(form.UsrCreateID || userId),
                SecCreate: form.SecCreate || now,

                UsrUpdateID: userId,
                SecUpdate: now,

                Operation: operation
            };
        },
        getDetailStatusMeta(status) {
            return DETAIL_STATUS_META[Number(status)] || { text: "Desconocido", color: "grey", progress: 0 };
        },
        getColorStatusMaintenanceByEquipment(status) {
            return this.getDetailStatusMeta(status).color;
        },
        getTextStatusMaintenanceByEquipment(status) {
            return this.getDetailStatusMeta(status).text;
        },
        getProgressByEquipment(status) {
            return this.getDetailStatusMeta(status).progress;
        },

        getFollowUpProgressKey(equipment) {
            return `${equipment?.EmdID || 0}-${equipment?.CgeID || 0}`;
        },

        getAnimatedProgressByEquipment(equipment) {
            const key = this.getFollowUpProgressKey(equipment);
            return this.animatedEquipmentProgress[key] ?? 0;
        },

        stopFollowUpProgressAnimation() {
            if (this.followUpAnimationFrame) {
                cancelAnimationFrame(this.followUpAnimationFrame);
                this.followUpAnimationFrame = null;
            }
        },

        resetFollowUpProgress() {
            const values = {};

            (this.FollowUpEquipments || []).forEach(equipment => {
                values[this.getFollowUpProgressKey(equipment)] = 0;
            });

            this.animatedEquipmentProgress = values;
        },

        animateFollowUpProgress(duration = 900) {
            this.stopFollowUpProgressAnimation();

            const equipments = Array.isArray(this.FollowUpEquipments)
                ? this.FollowUpEquipments
                : [];

            if (!equipments.length) {
                this.animatedEquipmentProgress = {};
                return;
            }

            const targets = {};
            equipments.forEach(equipment => {
                const key = this.getFollowUpProgressKey(equipment);
                targets[key] = this.getProgressByEquipment(equipment.StatusMaintenanceByEquipment);
            });

            this.resetFollowUpProgress();

            const start = performance.now();
            const easeOutCubic = t => 1 - Math.pow(1 - t, 3);

            const step = now => {
                const progress = Math.min((now - start) / duration, 1);
                const eased = easeOutCubic(progress);
                const currentValues = {};

                Object.keys(targets).forEach(key => {
                    currentValues[key] = Math.round(targets[key] * eased);
                });

                this.animatedEquipmentProgress = currentValues;

                if (progress < 1) {
                    this.followUpAnimationFrame = requestAnimationFrame(step);
                } else {
                    this.animatedEquipmentProgress = { ...targets };
                    this.followUpAnimationFrame = null;
                }
            };

            this.followUpAnimationFrame = requestAnimationFrame(step);
        },
        getEditItemStatus(item) {
            return Number(
                item?.StatusMaintenanceByEquipment ??
                item?.StatusMaintenanceView ??
                item?.StatusMaintenance ??
                1
            );
        },

        isNewEquipmentInEdit(item) {
            const statusName = String(
                item?.NameStatusMaintenanceByEquipment ||
                item?.NameStatusMaintenance ||
                ""
            ).trim().toUpperCase();

            return !!(
                item?.IsNew === true ||
                Number(item?.EmdID) < 0 ||
                statusName === "NUEVO"
            );
        },

        getEditItemStatusName(item) {
            if (this.isNewEquipmentInEdit(item)) return "NUEVO";

            const statusName = String(
                item?.NameStatusMaintenanceByEquipment ||
                item?.NameStatusMaintenance ||
                ""
            ).trim().toUpperCase();

            return statusName || this.getTextEquipmentEditStatus(this.getEditItemStatus(item), "");
        },
    }
};
</script>
