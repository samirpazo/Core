<template>
  <div>
    <v-row>
      <v-col>
        <s-crud
          :single-row="false"
          add
          addNoFunction
          @add="addWorker()"
          searchInput
          @rowSelected="selectedWorker($event)"
          ref="gridWorker"
          title="Trabajadores"
          :config="config"
          :filter="filterWorker"
          @doubleClick="assignWorker($event)"
        >
          <template v-slot:filter>
            <v-container>
              <v-row justify="center"
                ><v-col lg="6">
                  <s-select-area
                    v-model="filterWorker.AreID"
                    label="Área" /></v-col
              ></v-row>
            </v-container>
          </template>
        </s-crud>
      </v-col>
      <!-- </v-row>
    <v-row> -->
      <v-col v-if="isWorkerSelected">
        <s-crud
          :single-row="true"
          searchInput
          ref="gridScheduleWorker"
          add
          edit
          remove
          @save="save($event)"
          title="Horario de trabajo"
          :config="configScheduleWorker"
          :filter="filterScheduleWorker"
        >
          <template v-slot:filter>
            <v-container>
              <v-row>
                <v-col>
                  <s-date
                    label="Fecha inicio"
                    type="date"
                    v-model="filterScheduleWorker.SdwDateIni"
                    clearable
                  ></s-date>
                </v-col>
                <v-col>
                  <s-date
                    label="Fecha fin"
                    type="date"
                    clearable
                    v-model="filterScheduleWorker.SdwDateEnd"
                  ></s-date>
                </v-col>
              </v-row>
            </v-container>
          </template>
          <template v-slot="props">
            <v-container>
              <v-row>
                <v-col>
                  <s-select
                    label="Horario"
                    :items="scheduleWorker"
                    autocomplete
                    clearable
                    item-text="SdsSchedule"
                    item-value="SdsID"
                    v-model="props.item.SdsID"
                  ></s-select>
                </v-col>
                <v-col>
                  <s-date
                    label="Fecha inicio"
                    type="date"
                    v-model="props.item.SdwDateIni"
                  ></s-date>
                </v-col>
              </v-row>
              <v-row>
                <v-col>
                  <v-checkbox
                    style="padding: 0; margin: 0"
                    :clearable="true"
                    @click="isUndefined = !isUndefined"
                    v-model="props.item.SdwUndefined"
                    label="Indefinido"
                  />
                </v-col>
                <v-col
                  v-if="
                    (!isUndefined && props.item.SdwUndefined != 1) ||
                    (isUndefined && props.item.SdwUndefined != 1)
                  "
                >
                  <s-date
                    label="Fecha fin"
                    type="date"
                    v-model="props.item.SdwDateEnd"
                  ></s-date>
                </v-col>
                <v-col>
                  <s-select-definition :def="1278" label="Turno" v-model="props.item.TypeTurno"/>
                </v-col>
              </v-row>
            </v-container>
          </template>
          <template v-slot:SdwDateEnd="{ row }">
            <div v-if="row.SdwUndefined == ''">
              {{ $fun.formatDateView(row.SdwDateEnd) }}
            </div>
            <div v-else>
              <v-icon>mdi-infinity</v-icon>
            </div>
          </template>
          <template v-slot:SecStatus="{ row }">
            <v-chip
              x-small
              :color="
                isDateInRange(row.SdwDateIni, row.SdwDateEnd)
                  ? 'success'
                  : 'error'
              "
            >
              {{
                isDateInRange(row.SdwDateIni, row.SdwDateEnd)
                  ? "Activo"
                  : "Inactivo"
              }}
            </v-chip>
          </template>
          <template v-slot:actions="{ row }">
            <div key="row.SdwID">
              <v-btn
                color="error"
                x-small
                @click="dialogScheduleDetailOpen(row)"
                block
              >
                <v-icon small>mdi-alarm-plus</v-icon>
              </v-btn>
            </div>
          </template>
        </s-crud>
      </v-col>
    </v-row>
    <v-row v-if="itemsCard.length > 0">
      <v-col cols="6">
        <v-card>
          <s-toolbar
            label="Trabajadores asignados"
            :remove="this.itemsCard.length > 0"
            :search="false"
            @removed="removeEvent($event)"
          >
            <v-tooltip bottom="">
              <template v-slot:activator="{ on }">
                <v-btn
                  v-on="on"
                  text
                  black
                  @click="generateMassiveSchedule()"
                  small
                >
                  <v-icon>mdi-wrench-clock</v-icon>
                </v-btn>
              </template>
              <span>Guardar Horarios Masivos</span>
            </v-tooltip>
          </s-toolbar>
          <v-data-table
            dense
            @click:row="rowClick"
            selectable-key="isSelectable"
            v-model="selected"
            :headers="configSelected.headers"
            item-key="PrsDocumentNumber"
            :items="itemsCard"
          >
          </v-data-table>
        </v-card>
      </v-col>
    </v-row>
    <v-dialog v-model="openSchedule" max-width="85%" persistent>
      <v-card style="padding: 20px">
        <v-row style="padding: 10px" dense>
          <v-col cols="12" sm="3">
            <s-select
              label="Horario"
              :items="schedules"
              autocomplete
              clearable
              item-text="SdsSchedule"
              item-value="SdsID"
              v-model="modalItem.SdsID"
            ></s-select>
          </v-col>
          <v-col cols="12" sm="3">
            <s-date
              label="Fecha inicio"
              type="date"
              v-model="modalItem.SdwDateIni"
              clearable
            ></s-date>
          </v-col>
          <v-col cols="12" sm="3">
            <v-checkbox
              style="padding: 0; margin: 0"
              :clearable="true"
              @click="isUndefined = !isUndefined"
              v-model="modalItem.SdwUndefined"
              label="Indefinido"
            />
          </v-col>
          <v-col cols="12" sm="3" v-if="isUndefined">
            <s-date
              label="Fecha fin"
              type="date"
              clearable
              v-model="modalItem.SdwDateEnd"
            ></s-date>
          </v-col>
        </v-row>
        <v-row>
          <v-col class="d-flex justify-end">
            <v-btn @click="saveMassiveSchedule()" color="primary" class="mr-2">
              Guardar
            </v-btn>
            <v-btn @click="openSchedule = false" color="error">
              Cancelar
            </v-btn>
          </v-col>
        </v-row>
      </v-card>
    </v-dialog>
    <v-dialog
      v-if="dialogScheduleDetailModal"
      v-model="dialogScheduleDetailModal"
      width="1400"
      persistent
    >
      <v-card>
        <v-card-title class="primary white--text">
          <v-icon left color="white">mdi-calendar-edit</v-icon>
          Detalle de horario: {{ dialogName }}
          <v-spacer></v-spacer>
          <v-btn icon color="white" @click="dialogScheduleDetailModal = false">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </v-card-title>

        <v-card-text style="padding: 20px">
          <!-- FORMULARIO DE EDICIÓN RÁPIDA (ARRIBA) -->
          <v-container>
            <v-row class="align-center">
              <v-col cols="12" sm="3" md="2">
                <s-select-definition
                  v-model="detail.SddType"
                  :def="1525"
                  label="Tipo"
                  outlined
                  dense
                  class="mb-2"
                ></s-select-definition>
              </v-col>

              <v-col cols="6" sm="2" md="2">
                <s-text
                  type="time"
                  v-model="detail.SddHourBegin"
                  label="Hora Inicio"
                  outlined
                  dense
                  class="mb-2"
                ></s-text>
              </v-col>

              <v-col cols="6" sm="2" md="2">
                <s-text
                  type="time"
                  v-model="detail.SddHourEnd"
                  label="Hora Final"
                  outlined
                  dense
                  class="mb-2"
                ></s-text>
              </v-col>

              <v-col cols="12" sm="3" md="4">
                <v-card outlined class="pa-2">
                  <div class="d-flex flex-wrap">
                    <v-checkbox
                      v-model="selectAll"
                      label="Todos"
                      @change="toggleSelectAll"
                      class="mr-2 mb-1"
                      dense
                      hide-details
                    ></v-checkbox>
                    <template v-for="item in days">
                      <v-checkbox
                        :value="item.DedValue"
                        v-model="detail.days"
                        :label="item.DedDescription.substring(0, 3)"
                        :key="item.DedValue"
                        class="mr-2 mb-1"
                        dense
                        hide-details
                      />
                    </template>
                  </div>
                </v-card>
              </v-col>

              <v-col cols="12" sm="2" md="2">
                <v-btn
                  color="primary"
                  @click="saveDetails"
                  :loading="isLoading"
                  block
                  small
                >
                  <v-icon left small>mdi-content-save</v-icon>
                  Guardar
                </v-btn>
              </v-col>
            </v-row>
          </v-container>

          <v-divider class="my-3"></v-divider>

          <!-- TABLA ÚNICA INTEGRADA -->
          <v-row>
            <v-col cols="12">
              <v-card outlined>
                <v-card-title class="py-2">
                  <v-icon left>mdi-calendar-clock</v-icon>
                  Horarios del Trabajador
                  <v-spacer></v-spacer>
                  <v-chip color="info" small>
                    <v-icon left x-small>mdi-information</v-icon>
                    Click en las celdas para editar
                  </v-chip>
                </v-card-title>
                <v-card-text class="pa-0">
                  <v-simple-table dense>
                    <template v-slot:default>
                      <thead>
                        <!-- FILA 1: Encabezados principales -->
                        <tr>
                          <th
                            rowspan="2"
                            class="text-center"
                            style="
                              width: 80px;
                              background-color: #37474f;
                              color: white;
                              border: 1px solid #fff;
                            "
                          >
                            <strong>Día</strong>
                          </th>
                          <th
                            v-for="type in getVisibleTypeSchedules()"
                            :key="'header-' + type.DedValue"
                            :colspan="getColspanForType(type)"
                            class="text-center"
                            style="
                              border: 1px solid #fff;
                              font-weight: bold;
                              color: white;
                            "
                            :style="{
                              backgroundColor: getTypeColor(
                                type.DedDescription
                              ),
                            }"
                          >
                            {{ type.DedDescription }}
                          </th>

                          <!-- COLUMNA MIN REF - SOLO SI HAY HORARIOS DE REFRIGERIO -->
                          <th
                            v-if="hasRefreshmentSchedules()"
                            rowspan="2"
                            class="text-center"
                            style="
                              width: 120px;
                              background-color: #4caf50;
                              color: white;
                              border: 1px solid #fff;
                            "
                          >
                            <v-icon small color="white">mdi-coffee</v-icon>
                            Min Ref.
                          </th>
                        </tr>

                        <!-- FILA 2: Sub-encabezados -->
                        <tr>
                          <template v-for="type in getVisibleTypeSchedules()">
                            <!-- ... sub-headers existentes ... -->
                          </template>
                        </tr>
                      </thead>

                      <tbody>
                        <tr v-for="day in days" :key="'row-' + day.DedValue">
                          <!-- COLUMNA DÍA -->
                          <td
                            class="text-center"
                            style="
                              background-color: #37474f;
                              color: white;
                              font-weight: bold;
                              border: 1px solid #fff;
                            "
                          >
                            {{ day.DedDescription }}
                          </td>

                          <!-- COLUMNAS POR TIPO DE HORARIO -->
                          <template v-for="type in getVisibleTypeSchedules()">
                            <!-- HORA ENTRADA - SIN BOTONES -->
                            <td
                              :key="'ent-' + day.DedValue + '-' + type.DedValue"
                              class="text-center schedule-cell"
                              style="border: 1px solid #fff; cursor: pointer"
                              :style="
                                getCellStyle(
                                  day.DedValue,
                                  type.DedValue,
                                  'begin'
                                )
                              "
                            >
                              <span
                                v-if="getSchedule(day.DedValue, type.DedValue)"
                              >
                                {{
                                  getSchedule(day.DedValue, type.DedValue)
                                    .SddHourBegin
                                }}
                              </span>
                              <span v-else class="grey--text">
                                <!-- <v-icon x-small color="grey">mdi-plus</v-icon> -->
                                ---
                              </span>
                            </td>

                            <!-- HORA SALIDA - SIN BOTONES -->
                            <td
                              :key="'sal-' + day.DedValue + '-' + type.DedValue"
                              class="text-center schedule-cell"
                              style="border: 1px solid #fff; cursor: pointer"
                              :style="
                                getCellStyle(day.DedValue, type.DedValue, 'end')
                              "
                            >
                              <span
                                v-if="getSchedule(day.DedValue, type.DedValue)"
                              >
                                {{
                                  getSchedule(day.DedValue, type.DedValue)
                                    .SddHourEnd
                                }}
                              </span>
                              <span v-else class="grey--text">
                                <!-- <v-icon x-small color="grey">mdi-plus</v-icon> -->
                                ---
                              </span>
                            </td>

                            <!-- NUEVA COLUMNA: ACCIONES -->
                            <td
                              :key="
                                'actions-' + day.DedValue + '-' + type.DedValue
                              "
                              class="text-center actions-cell"
                              style="
                                border: 1px solid #fff;
                                background-color: #fafafa;
                                padding: 2px;
                                width: 80px;
                              "
                            >
                              <div
                                v-if="getSchedule(day.DedValue, type.DedValue)"
                                class="d-flex justify-center"
                              >
                                <!-- BOTÓN EDITAR -->
                                <v-btn
                                  @click="
                                    editScheduleCell(
                                      day.DedValue,
                                      type.DedValue,
                                      'begin'
                                    )
                                  "
                                  color="primary"
                                  icon
                                  x-small
                                  class="ma-1"
                                  :title="`Editar ${type.DedDescription}`"
                                >
                                  <v-icon x-small>mdi-pencil</v-icon>
                                </v-btn>

                                <!-- BOTÓN ELIMINAR -->
                                <v-btn
                                  @click="
                                    deleteSingleSchedule(
                                      getSchedule(day.DedValue, type.DedValue)
                                    )
                                  "
                                  color="error"
                                  icon
                                  x-small
                                  class="ma-1"
                                  :title="`Eliminar ${type.DedDescription}`"
                                >
                                  <v-icon x-small>mdi-delete</v-icon>
                                </v-btn>
                              </div>

                              <!-- BOTÓN AGREGAR (cuando no hay horario) -->
                              <div v-else class="d-flex justify-center">
                                <v-btn
                                  @click="
                                    addScheduleForDayAndType(
                                      day.DedValue,
                                      type.DedValue
                                    )
                                  "
                                  icon
                                  x-small
                                  class="ma-1"
                                  :title="`Agregar ${type.DedDescription}`"
                                >
                                  <v-icon x-small>mdi-plus</v-icon>
                                </v-btn>
                              </div>
                            </td>

                            <!-- COLUMNA HORAS LABORALES (solo para HLAB) -->
                            <td
                              v-if="isLaboralType(type)"
                              :key="
                                'hours-' + day.DedValue + '-' + type.DedValue
                              "
                              class="text-center"
                              style="
                                background-color: #fff3e0;
                                border: 1px solid #fff;
                                padding: 4px;
                              "
                            >
                              <v-chip
                                v-if="getSchedule(day.DedValue, type.DedValue)"
                                :color="
                                  getLaboralHoursColor(
                                    day.DedValue,
                                    type.DedValue
                                  )
                                "
                                x-small
                                :title="`Horas laborales calculadas: ${getLaboralHoursDetail(
                                  day.DedValue,
                                  type.DedValue
                                )}`"
                              >
                                <v-icon left x-small
                                  >mdi-clock-time-eight</v-icon
                                >
                                {{
                                  calculateLaboralHoursDisplay(
                                    day.DedValue,
                                    type.DedValue
                                  )
                                }}
                              </v-chip>
                              <span v-else class="grey--text">---</span>
                            </td>
                          </template>

                          <!-- COLUMNA MIN REF. -->
                          <td
                            v-if="hasRefreshmentSchedules()"
                            class="text-center"
                            style="
                              background-color: #e8f5e8;
                              border: 1px solid #fff;
                              padding: 4px;
                            "
                          >
                            <v-chip
                              v-if="getRefreshmentMinutes(day.DedValue) > 0"
                              :color="getRefreshmentColor(day.DedValue)"
                              x-small
                              :title="`Calculado desde refrigerio: ${getHREFDetail(
                                day.DedValue
                              )}`"
                            >
                              <v-icon left x-small>mdi-coffee</v-icon>
                              {{ calculateRefreshmentDisplay(day.DedValue) }}
                            </v-chip>
                            <span v-else class="grey--text">---</span>
                          </td>
                        </tr>

                        <!-- FILA DE SUMATORIA -->
                        <tr
                          style="
                            background-color: #f5f5f5;
                            border-top: 3px solid #37474f;
                          "
                        >
                          <td
                            class="text-center"
                            style="
                              background-color: #37474f;
                              color: white;
                              font-weight: bold;
                              border: 1px solid #fff;
                              font-size: 12px;
                            "
                          >
                            <v-icon small color="white">mdi-sigma</v-icon>
                            TOTAL
                          </td>

                          <template v-for="type in getVisibleTypeSchedules()">
                            <!-- COLUMNAS VACÍAS PARA ENTRADA/SALIDA -->
                            <td
                              :key="'total-ent-' + type.DedValue"
                              style="
                                background-color: #f0f0f0;
                                border: 1px solid #fff;
                              "
                            ></td>
                            <td
                              :key="'total-sal-' + type.DedValue"
                              style="
                                background-color: #f0f0f0;
                                border: 1px solid #fff;
                              "
                            ></td>

                            <!-- COLUMNA VACÍA PARA ACCIONES -->
                            <td
                              :key="'total-actions-' + type.DedValue"
                              style="
                                background-color: #f0f0f0;
                                border: 1px solid #fff;
                              "
                            ></td>

                            <!-- SUMATORIA DE HORAS LABORALES -->
                            <td
                              v-if="isLaboralType(type)"
                              :key="'total-hours-' + type.DedValue"
                              class="text-center"
                              style="
                                background-color: #ff9800;
                                color: white;
                                font-weight: bold;
                                border: 1px solid #fff;
                                font-size: 11px;
                              "
                            >
                              <v-chip
                                color="orange"
                                dark
                                small
                                :title="`Total horas laborales semanales`"
                              >
                                <v-icon left small>mdi-sigma</v-icon>
                                {{ calculateTotalLaboralHours() }}
                              </v-chip>
                            </td>
                          </template>

                          <!-- SUMATORIA MIN REF. -->
                          <td
                            v-if="hasRefreshmentSchedules()"
                            class="text-center"
                            style="
                              background-color: #4caf50;
                              color: white;
                              font-weight: bold;
                              border: 1px solid #fff;
                              font-size: 11px;
                            "
                          >
                            <v-chip
                              color="green"
                              dark
                              small
                              title="Total minutos de refrigerio semanales"
                            >
                              <v-icon left small>mdi-sigma</v-icon>
                              {{ calculateTotalRefreshment() }}
                            </v-chip>
                          </td>
                        </tr>
                      </tbody>
                    </template>
                  </v-simple-table>
                </v-card-text>
              </v-card>
            </v-col>
          </v-row>

          <!-- BOTONES DE ACCIÓN RÁPIDA -->
          <v-row class="mt-3">
            <v-col cols="12">
              <v-card outlined>
                <v-card-title class="py-2">
                  <v-icon left>mdi-lightning-bolt</v-icon>
                  Acciones Rápidas
                </v-card-title>
                <v-card-text class="pa-3">
                  <!-- BOTONES CON EFECTOS VISUALES -->
                  <div class="d-flex flex-wrap mb-3">
                    <v-btn
                      v-for="type in typeSchedules"
                      :key="'quick-' + type.DedValue"
                      :class="[
                        'ma-1',
                        'quick-action-btn',
                        {
                          'quick-action-selected':
                            quickActionType === type.DedValue,
                        },
                      ]"
                      :color="
                        quickActionType === type.DedValue ? 'white' : 'black'
                      "
                      :style="getQuickActionStyle(type)"
                      @click="selectQuickActionType(type.DedValue)"
                      small
                      outlined
                    >
                      <v-icon
                        left
                        x-small
                        :color="
                          quickActionType === type.DedValue
                            ? getTypeColor(type.DedDescription)
                            : 'black'
                        "
                      >
                        {{ getTypeIcon(type.DedDescription) }}
                      </v-icon>
                      {{ type.DedDescription }}
                    </v-btn>
                  </div>

                  <!-- CAMPOS DE TIEMPO CON ANIMACIÓN -->
                  <v-expand-transition>
                    <div v-if="quickActionType" class="quick-form-container">
                      <v-divider class="mb-3"></v-divider>
                      <div class="d-flex align-center">
                        <v-text-field
                          v-model="quickTimeBegin"
                          type="time"
                          label="Hora Inicio"
                          outlined
                          dense
                          class="mr-2 quick-time-field"
                          style="max-width: 150px"
                          :color="getSelectedTypeColor()"
                        ></v-text-field>
                        <v-text-field
                          v-model="quickTimeEnd"
                          type="time"
                          label="Hora Final"
                          outlined
                          dense
                          class="mr-2 quick-time-field"
                          style="max-width: 150px"
                          :color="getSelectedTypeColor()"
                        ></v-text-field>
                        <v-btn
                          :color="getSelectedTypeColor()"
                          :disabled="
                            !quickActionType || !quickTimeBegin || !quickTimeEnd
                          "
                          @click="applyToAllDays"
                          class="quick-apply-btn"
                        >
                          <v-icon left>mdi-content-copy</v-icon>
                          Aplicar a Todos los Días
                        </v-btn>
                      </div>

                      <!-- PREVIEW DE APLICACIÓN -->
                      <div class="mt-3">
                        <v-chip
                          small
                          :color="getSelectedTypeColor()"
                          class="white--text"
                        >
                          <v-icon left x-small>mdi-preview-outline</v-icon>
                          Preview: {{ getSelectedTypeName() }} |
                          {{ quickTimeBegin }} - {{ quickTimeEnd }}
                        </v-chip>
                      </div>
                    </div>
                  </v-expand-transition>
                </v-card-text>
              </v-card>
            </v-col>
          </v-row>
        </v-card-text>
      </v-card>
    </v-dialog>
    <schedule-detail-modal
      v-model="dialogScheduleDetail"
      :schedule-data="filterScheduleDetail"
      :dialog-name="dialogName"
      @saved="$refs.gridScheduleWorker.refresh()"
      @update:itemsScheduled="itemsScheduled = $event"
      @close="dialogScheduleDetail = false"
    />
  </div>
</template>

<script>
import _sHmnScheduleWorkerService from "../../../services/HumanResource/Compensation/HmnScheduleWorkerService";
import _sHmnScheduleWorkerDetailService from "../../../services/HumanResource/Compensation/HmnScheduleWorkerDetailService";
import _sHmnWorkerService from "../../../services/HumanResource/WorkerService";
import _sHmnScheduleService from "../../../services/HumanResource/Schedules";
import _sDefinition from "@/services/General/DefinitionService.js";
import SCrud from "../../../components/Utils/SCrud.vue";
import ScheduleDetailModal from '@/components/HumanResource/ScheduleDetailModal.vue';

export default {
  components: { SCrud, ScheduleDetailModal },
  data() {
    return {
      paramsDef: {
        defID: 1524,
        dgrID: 0,
        requestID: this.$fun.getUserID(),
      },
      paramsDefScheduleType: {
        defID: 1525,
        dgrID: 0,
        requestID: this.$fun.getUserID(),
      },
      scheduleWorker: [],
      schedules: [],
      filterWorker: { AreID: 0 },
      selectionBefore: [],
      itemsCard: [],
      selected: [],
      openSchedule: false,
      dialogScheduleDetail: false,
      dialogName: "",
      selectAll: false,
      days: [],
      detail: {
        SddType: 1,
        SddMin: 45,
        SddHourBegin: null,
        SddHourEnd: null,
        days: [],
      },
      itemsScheduled: [],
      newSchedules: {},
      typeSchedules: [],
      configScheduleDetail: {
        service: _sHmnScheduleWorkerDetailService,
        model: {
          SwdID: "ID",
          SdwDateIni: "date",
          SdwDateEnd: "date",
          SdsID: "int",
          SecStatus: "boolean",
        },
        headers: [
          { text: "Dia", value: "SddDateName", sortable: false },
          { text: "Hora inicio", value: "SddHourBegin", sortable: false },
          { text: "Hora final", value: "SddHourEnd", sortable: false },
          {
            text: "Tipo de horario",
            value: "SddTypeName",
            sortable: true,
          },
          { text: "Refrigerio", value: "SddMin", sortable: true },
          {
            text: "Accion",
            value: "AsgActionScheduled",
            sortable: false,
            with: "40px",
          },
        ],
        AsgActionScheduled: "",
      },
      filterScheduleDetail: {
        SdwID: 0,
      },
      row: {},
      modalItem: {
        SdwDateIni: null,
        SdwDateEnd: null,
        SdwUndefined: 0,
        SdsID: 0,
      },
      filterScheduleWorker: {
        SdsID: 0,
        SdwDateIni: null,
        SdwDateEnd: null,
      },
      isUndefined: true,
      isLoading: false,
      isWorkerSelected: false,
      config: {
        service: _sHmnWorkerService,
        model: {
          PrsDocumentNumber: "ID",
        },
        headers: [
          { text: "DNI", value: "PrsDocumentNumber", sortable: false },
          { text: "Empleado", value: "WkrName", sortable: true },
          { text: "Área", value: "AreName", sortable: true },
        ],
      },
      configSelected: {
        headers: [
          //{ text: "ID", value: "WkrID", sortable: true },
          { text: "Documento", value: "PrsDocumentNumber", sortable: false },
          { text: "Trabajador", value: "WkrName", sortable: true },
          { text: "Área", value: "AreName", sortable: true },
        ],
      },
      configScheduleWorker: {
        service: _sHmnScheduleWorkerService,
        model: {
          SdwID: "ID",
          SdwDateIni: "date",
          SdwDateEnd: "date",
          SdsID: "int",
          SecStatus: "boolean",
          actions: "",
        },
        headers: [
          { text: "Fecha inicio", value: "SdwDateIni", sortable: false },
          { text: "Fecha final", value: "SdwDateEnd", sortable: false },
          { text: "Horario", value: "SdsName", sortable: false },
          {
            text: "Tipo de horario",
            value: "SdsTypeScheduleName",
            sortable: true,
          },
          { text: "Estado", value: "SecStatus", sortable: true },
          { text: "Acción", value: "actions", sortable: false },
        ],
      },
      loading: false,
      quickActionType: null,
      quickTimeBegin: null,
      quickTimeEnd: null,
      dialogScheduleDetailModal: false,
    };
  },
  computed: {
    hrefTypeValue() {
      // Buscar cualquier tipo que sea HREF específicamente
      const hrefType = this.typeSchedules.find((type) => {
        const desc = type.DedDescription?.toLowerCase() || "";
        return (
          desc.includes("href") ||
          (desc.includes("refrigerio") && !desc.includes("intervalo"))
        );
      });

      //console.log("💡 Computed hrefTypeValue:", hrefType);
      return hrefType ? hrefType.DedValue : 4;
    },
    calculatedSddMin() {
      if (!this.detail.SddHourBegin || !this.detail.SddHourEnd) {
        return this.detail.SddMin || 45; // Valor por defecto
      }

      const beginTime = this.timeToMinutes(this.detail.SddHourBegin);
      let endTime = this.timeToMinutes(this.detail.SddHourEnd);

      // Si hora inicio > hora fin, agregar un día (1440 minutos)
      if (beginTime > endTime) {
        endTime += 1440; // Agregar 24 horas en minutos
      }

      const diffMinutes = endTime - beginTime;

      // Solo para tipos de refrigerio (ajusta los IDs según tu definición)
      const refrigerioTypes = [3]; // Ejemplo: IREF=2, HREF=3
      if (refrigerioTypes.includes(this.detail.SddType)) {
        return diffMinutes;
      }

      return this.detail.SddMin || 45;
    },
    refrigerioTypes() {
      // Obtener dinámicamente desde typeSchedules
      return this.typeSchedules
        .filter(
          (type) =>
            type.DedDescription.toLowerCase().includes("ref") ||
            type.DedDescription.toLowerCase().includes("refrigerio")
        )
        .map((type) => type.DedValue);
    },
    // Computed para saber si es tipo refrigerio
    isRefrigerioType() {
      const refrigerioTypes = [2, 3]; // Ajusta según tus IDs de definición
      return refrigerioTypes.includes(this.detail.SddType);
    },
  },
  methods: {
    getCellStyle(dayValue, typeValue, timeType) {
      const schedule = this.getSchedule(dayValue, typeValue);

      if (schedule) {
        return {
          backgroundColor: "rgba(255,255,255,0.95)",
          fontWeight: "500",
        };
      } else {
        return {
          backgroundColor: "rgba(240,240,240,0.5)",
          fontStyle: "italic",
        };
      }
    },

    editScheduleCell(dayValue, typeValue, timeType) {
      const schedule = this.getSchedule(dayValue, typeValue);

      if (schedule) {
        // Editar existente
        this.detail = {
          ...schedule,
          days: [dayValue],
          SddType: typeValue,
        };
      } else {
        // Crear nuevo
        this.detail = {
          SddID: 0,
          SddType: typeValue,
          SddHourBegin: timeType === "begin" ? "08:00" : null,
          SddHourEnd: timeType === "end" ? "17:00" : null,
          SddMin: 45,
          days: [dayValue],
        };
      }

      this.selectAll = false;

      // Enfocar en el campo correcto
      this.$nextTick(() => {
        const timeField = timeType === "begin" ? "SddHourBegin" : "SddHourEnd";
        // Aquí podrías agregar lógica para enfocar en el campo específico
      });
    },

    applyToAllDays() {
      if (!this.quickActionType || !this.quickTimeBegin || !this.quickTimeEnd)
        return;

      const selectedTypeName = this.getSelectedTypeName();

      this.$fun
        .alert(
          `¿Aplicar horario ${selectedTypeName} (${this.quickTimeBegin} - ${this.quickTimeEnd}) a todos los días?`,
          "question"
        )
        .then((resp) => {
          if (resp.value) {
            this.detail = {
              SddID: 0,
              SddType: this.quickActionType,
              SddHourBegin: this.quickTimeBegin,
              SddHourEnd: this.quickTimeEnd,
              SddMin: 45,
              days: this.days.map((d) => d.DedValue),
            };

            this.selectAll = true;
            this.saveDetails();

            // Limpiar después de guardar
            setTimeout(() => {
              this.quickActionType = null;
              this.quickTimeBegin = null;
              this.quickTimeEnd = null;
            }, 1000);
          }
        });
    },
    getSchedule(dayValue, typeValue) {
      return (
        this.itemsScheduled.find(
          (s) => s.SddDate === dayValue && s.SddType === typeValue
        ) || null
      );
    },

    // NUEVOS MÉTODOS PARA LA COLUMNA MIN REF.
    timeToMinutes(timeString) {
      if (!timeString) return 0;
      const [hours, minutes] = timeString.split(":").map(Number);
      return hours * 60 + minutes;
    },
    calculateTotalRefreshment() {
      if (!this.hasRefreshmentSchedules()) return "0 min";

      let totalMinutes = 0;

      this.days.forEach((day) => {
        totalMinutes += this.getRefreshmentMinutes(day.DedValue);
      });

      if (totalMinutes === 0) return "0 min";

      if (totalMinutes < 60) {
        return `${totalMinutes} min`;
      } else {
        const hours = Math.floor(totalMinutes / 60);
        const remainingMinutes = totalMinutes % 60;
        return remainingMinutes > 0
          ? `${hours}h ${remainingMinutes}m`
          : `${hours}h`;
      }
    },
    getRefreshmentMinutes(dayValue) {
      const hrefTypeValue = 4; // Directamente tipo "Refrigerio"

      const hrefSchedule = this.itemsScheduled.find(
        (schedule) =>
          schedule.SddDate === dayValue && schedule.SddType === hrefTypeValue
      );

      if (!hrefSchedule) return 0;

      const beginTime = this.timeToMinutes(hrefSchedule.SddHourBegin);
      let endTime = this.timeToMinutes(hrefSchedule.SddHourEnd);

      if (hrefSchedule.SddHourBegin === hrefSchedule.SddHourEnd) return 0;

      if (beginTime > endTime) {
        endTime += 1440;
      }

      return endTime - beginTime;
    },

    calculateRefreshmentDisplay(dayValue) {
      const minutes = this.getRefreshmentMinutes(dayValue);

      if (minutes === 0) return "0 min";

      if (minutes < 60) {
        return `${minutes} min`;
      } else {
        const hours = Math.floor(minutes / 60);
        const remainingMinutes = minutes % 60;
        return remainingMinutes > 0
          ? `${hours}h ${remainingMinutes}m`
          : `${hours}h`;
      }
    },

    getRefreshmentColor(dayValue) {
      const minutes = this.getRefreshmentMinutes(dayValue);
      if (minutes === 0) return "grey";
      if (minutes > 120) return "orange"; // Más de 2h
      if (minutes >= 60) return "blue"; // Entre 1-2h
      return "success"; // Menos de 1h
    },

    getHREFDetail(dayValue) {
      const hrefTypeValue = this.getHrefTypeValue();

      const hrefSchedule = this.itemsScheduled.find(
        (schedule) =>
          schedule.SddDate === dayValue && schedule.SddType === hrefTypeValue
      );

      if (!hrefSchedule) return "Sin horario HREF configurado";

      const minutes = this.getRefreshmentMinutes(dayValue);
      return `HREF: ${hrefSchedule.SddHourBegin} - ${hrefSchedule.SddHourEnd} = ${minutes} min`;
    },

    getTypeColor(typeDescription) {
      const type = typeDescription.toLowerCase();

      if (type.includes("ilab") || type.includes("intervalo laboral")) {
        return "#2196F3"; // Azul
      } else if (type.includes("hlab") || type.includes("horario laboral")) {
        return "#FF9800"; // Naranja
      } else if (
        type.includes("iref") ||
        (type.includes("intervalo") && type.includes("refrigerio"))
      ) {
        return "#9C27B0"; // Púrpura
      } else if (type.includes("href") || type.includes("refrigerio")) {
        return "#4CAF50"; // Verde
      } else {
        return "#607D8B"; // Gris azulado (por defecto)
      }
    },

    addScheduleForDayAndType(dayValue, typeValue) {
      this.detail.days = [dayValue];
      this.detail.SddType = typeValue;
      this.detail.SddHourBegin = null;
      this.detail.SddHourEnd = null;
      this.detail.SddMin = 45;

      // Enfocar en el primer campo para facilitar edición
      this.$nextTick(() => {
        if (this.$refs.TypeName) {
          this.$refs.TypeName.focus();
        }
      });
    },

    addWorker() {
      this.selectionBefore.forEach((element) => {
        if (this.itemsCard.find((x) => x == element) == null)
          this.itemsCard.push(element);
      });
    },

    selectedWorker(items) {
      this.selectionBefore = items;
    },

    removeEvent() {
      if (this.selected.length == 1) {
        this.itemsCard = this.itemsCard.filter((x) => x != this.selected[0]);
      }
    },

    rowClick: function (item) {
      this.selected = [item];
      this.row = Object.assign({}, item);
    },

    generateMassiveSchedule() {
      this.openSchedule = true;
    },

    saveMassiveSchedule() {
      this.$fun.alert("Seguro de guardar?", "question").then((resp) => {
        if (resp.value) {
          this.itemsCard.forEach((element) => {
            const event = {
              WkrID: element.WkrID,
              SdwDateIni: this.modalItem.SdwDateIni,
              SdwDateEnd: this.modalItem.SdwDateEnd,
              SdwUndefined: this.modalItem.SdwUndefined ? 1 : 0,
              SecStatus: 1,
              SdsID: this.modalItem.SdsID,
              UsrCreateID: this.$fun.getUserID(),
            };
            _sHmnScheduleWorkerService
              .save(event, this.$fun.getUserID())
              .then((s) => {
                this.$refs.gridScheduleWorker.refresh();
              })
              .finally(() => {
                this.openSchedule = false;
                this.itemsCard = [];
              });
          });
          this.$fun.alert("Proceso terminado", "success");
          this.openSchedule = false;
          this.$refs.gridScheduleWorker.refresh();
        }
      });
    },

    isDateInRange(startDateStr, endDateStr) {
      const today = new Date();
      today.setHours(0, 0, 0, 0);

      const start = this.parseLocalDate(startDateStr);
      start.setHours(0, 0, 0, 0);

      let end = null;
      if (endDateStr && endDateStr.trim() !== "") {
        end = this.parseLocalDate(endDateStr);
        end.setHours(0, 0, 0, 0);
      }

      if (!start) return false;

      if (!end) {
        return today >= start;
      }
      return today >= start && today <= end;
    },

    parseLocalDate(dateStr) {
      const [year, month, day] = dateStr.split("-");
      return new Date(Number(year), Number(month) - 1, Number(day));
    },

    assignWorker(worker) {
      this.isWorkerSelected = true;
      this.filterScheduleWorker.WkrID = worker.WkrID;
      _sHmnScheduleService.list().then((response) => {
        this.scheduleWorker = response.data;
        this.$refs.gridScheduleWorker.refresh();
      });
    },

    save(event) {
      this.$fun.alert("Seguro de guardar?", "question").then((resp) => {
        if (resp.value) {
          event.WkrID = this.filterScheduleWorker.WkrID;
          event.UsrCreateID = this.$fun.getUserID();
          event.SdwUndefined = event.SdwUndefined ? 1 : 0;
          event.SecStatus = 1;
          this.isLoading = true;
          _sHmnScheduleWorkerService
            .save(event, this.$fun.getUserID())
            .then(() => {
              this.isLoading = false;
              this.$fun.alert("Guardado exisosamente", "success");
              this.$refs.gridScheduleWorker.refresh();
            });
        } else {
          this.isLoading = false;
        }
      });
    },

    clearInputs() {
      this.detail.SddType = 1;
      this.detail.SddMin = 45;
      this.detail.SddHourBegin = null;
      this.detail.SddHourEnd = null;
      this.detail.days = [];
      this.selectAll = false;
    },

    toggleSelectAll() {
      if (this.selectAll) {
        this.detail.days = this.days.map((item) => item.DedValue);
      } else {
        this.detail.days = [];
      }
    },
    getVisibleTypeSchedules() {
      return this.typeSchedules.filter((type) => {
        return this.itemsScheduled.some(
          (schedule) => schedule.SddType === type.DedValue
        );
      });
    },

    dialogScheduleDetailOpen(event) {
      _sHmnScheduleWorkerDetailService.list(event.SdwID).then((response) => {
        this.dialogScheduleDetail = true;
        this.dialogName = event.WkrName || "Nuevo";
        this.filterScheduleDetail.SdwID = event.SdwID;
        this.itemsScheduled = response.data;
        this.clearInputs();
      });
    },

    hasRefreshmentSchedules() {
      const hrefTypeValue = 4; // Directamente tipo "Refrigerio"

      const hasRefreshment = this.itemsScheduled.some(
        (schedule) => schedule.SddType === hrefTypeValue
      );

      //console.log("🔍 ¿Hay horarios tipo 4 (Refrigerio)?", hasRefreshment);
      return hasRefreshment;
    },
    // Actualizar SddMin automáticamente
    updateSddMin() {
      if (this.isRefrigerioType) {
        this.detail.SddMin = this.calculatedSddMin;
      }
    },
    async refreshScheduleData() {
      try {
        const response = await _sHmnScheduleWorkerDetailService.list(
          this.filterScheduleDetail.SdwID
        );

        // Forzar reactividad completa
        this.$set(this, "itemsScheduled", response.data || []);

        // Forzar re-renderizado del componente
        this.$forceUpdate();
      } catch (error) {
        console.error("Error al recargar datos:", error);
        this.itemsScheduled = [];
      }
    },
    deleteSingleSchedule(schedule) {
      const typeName =
        this.typeSchedules.find((t) => t.DedValue === schedule.SddType)
          ?.DedDescription || "horario";
      const dayName =
        this.days.find((d) => d.DedValue === schedule.SddDate)
          ?.DedDescription || "día";

      this.$fun
        .alert(`¿Eliminar ${typeName} del ${dayName}?`, "question")
        .then((resp) => {
          if (resp.value) {
            this.isLoading = true;

            // Cambiar status a 0 (soft delete)
            const scheduleToDelete = {
              ...schedule,
              SecStatus: 0,
            };

            _sHmnScheduleWorkerDetailService
              .save(scheduleToDelete, this.$fun.getUserID())
              .then((response) => {
                if (response.status === 200) {
                  // SOLUCIÓN: Recargar datos completos del servidor
                  this.refreshScheduleData();

                  this.$fun.alert("Horario eliminado correctamente", "success");
                } else {
                  this.$fun.alert("No se pudo eliminar el horario", "error");
                }
              })
              .catch((error) => {
                console.error("Error al eliminar:", error);
                this.$fun.alert("Error al eliminar el horario", "error");
              })
              .finally(() => {
                this.isLoading = false;
              });
          }
        });
    },

    validateInputs() {
      if (!this.detail.SddHourBegin || !this.detail.SddHourEnd) {
        this.$fun.alert(
          "Debe seleccionar una hora de inicio y fin.",
          "warning"
        );
        return false;
      }

      if (this.detail.SddMin < 0) {
        this.$fun.alert(
          "El tiempo de refrigerio no puede ser menor a 0.",
          "warning"
        );
        return false;
      }

      // Validación para horarios nocturnos
      const beginTime = this.timeToMinutes(this.detail.SddHourBegin);
      const endTime = this.timeToMinutes(this.detail.SddHourEnd);
      console.log("🔍 Validando horarios:", {
        beginTime,
        endTime,
        isRefrigerio: this.isRefrigerioType,
      });

      if (beginTime > endTime && !this.isRefrigerioType) {
        // Para horarios no de refrigerio, confirmar si es nocturno
        const confirmNocturno = confirm(
          "¿Es un horario nocturno que cruza medianoche?"
        );
        if (!confirmNocturno) {
          this.$fun.alert(
            "La hora de fin debe ser mayor a la hora de inicio para horarios diurnos.",
            "warning"
          );
          return false;
        }
      }

      return true;
    },
    async saveDetails() {
      if (!this.validateInputs()) return;
      this.isLoading = true;

      try {
        const savePromises = this.detail.days.map((dayValue) => {
          const scheduleWorkerDetail = {
            SddID: this.detail.SddID || 0,
            SdwID: this.filterScheduleDetail.SdwID,
            SddDate: dayValue,
            SddType: this.detail.SddType,
            SddHourBegin: this.detail.SddHourBegin,
            SddHourEnd: this.detail.SddHourEnd,
            SddMin: this.detail.SddMin,
            SecStatus: 1,
            UsrCreateID: this.$fun.getUserID(),
          };

          return _sHmnScheduleWorkerDetailService.save(
            scheduleWorkerDetail,
            this.$fun.getUserID()
          );
        });

        await Promise.all(savePromises);

        // Recargar datos del servidor
        await this.refreshScheduleData();

        this.clearInputs();
        this.$fun.alert("Horarios guardados exitosamente", "success");
      } /* catch (error) {
        this.$fun.alert(error.message || "Error al guardar horarios", "error");
      } */ finally {
        this.isLoading = false;
      }
    },

    selectQuickActionType(typeValue) {
      this.quickActionType = typeValue;

      // Limpiar campos si cambia el tipo
      if (this.quickTimeBegin || this.quickTimeEnd) {
        this.quickTimeBegin = null;
        this.quickTimeEnd = null;
      }

      // Efecto de vibración suave
      this.$nextTick(() => {
        const selectedBtn = document.querySelector(".quick-action-selected");
        if (selectedBtn) {
          selectedBtn.classList.add("btn-pulse");
          setTimeout(() => {
            selectedBtn.classList.remove("btn-pulse");
          }, 600);
        }
      });
    },

    getQuickActionStyle(type) {
      const baseColor = this.getTypeColor(type.DedDescription);
      const isSelected = this.quickActionType === type.DedValue;

      if (isSelected) {
        return {
          backgroundColor: baseColor,
          color: "white",
          border: `3px solid ${baseColor}`,
          boxShadow: `0 0 15px ${baseColor}40`,
          transform: "scale(1.05)",
          fontWeight: "bold",
        };
      } else {
        return {
          backgroundColor: `${baseColor}20`,
          color: baseColor,
          border: `2px solid ${baseColor}60`,
          fontWeight: "500",
        };
      }
    },

    getSelectedTypeColor() {
      if (!this.quickActionType) return "primary";

      const selectedType = this.typeSchedules.find(
        (t) => t.DedValue === this.quickActionType
      );
      return selectedType
        ? this.getTypeColor(selectedType.DedDescription)
        : "primary";
    },

    getSelectedTypeName() {
      if (!this.quickActionType) return "";

      const selectedType = this.typeSchedules.find(
        (t) => t.DedValue === this.quickActionType
      );
      return selectedType ? selectedType.DedDescription : "";
    },

    getTypeIcon(typeDescription) {
      const type = typeDescription.toLowerCase();

      if (type.includes("ilab") || type.includes("intervalo laboral")) {
        return "mdi-clock-outline";
      } else if (type.includes("hlab") || type.includes("horario laboral")) {
        return "mdi-briefcase-clock";
      } else if (
        type.includes("iref") ||
        (type.includes("intervalo") && type.includes("refrigerio"))
      ) {
        return "mdi-pause-circle-outline";
      } else if (type.includes("href") || type.includes("refrigerio")) {
        return "mdi-coffee";
      } else {
        return "mdi-clock";
      }
    },
    isLaboralType(type) {
      const desc = type.DedDescription.toLowerCase();
      return desc.includes("hlab") || desc.includes("horario laboral");
    },

    getColspanForType(type) {
      // Entrada + Salida + Acciones = 3
      // + Horas Laborales si es HLAB = 4
      return this.isLaboralType(type) ? 4 : 3;
    },
    getLaboralHours(dayValue, typeValue) {
      const schedule = this.getSchedule(dayValue, typeValue);
      if (!schedule) return 0;

      const beginTime = this.timeToMinutes(schedule.SddHourBegin);
      let endTime = this.timeToMinutes(schedule.SddHourEnd);

      // Si las horas son iguales, asumir 0 horas
      if (schedule.SddHourBegin === schedule.SddHourEnd) return 0;

      // Si hora inicio > hora fin, agregar 24 horas
      if (beginTime > endTime) {
        endTime += 1440;
      }

      return Math.round(((endTime - beginTime) / 60) * 100) / 100; // Redondear a 2 decimales
    },

    calculateLaboralHoursDisplay(dayValue, typeValue) {
      const hours = this.getLaboralHours(dayValue, typeValue);

      if (hours === 0) return "0h";

      const wholeHours = Math.floor(hours);
      const minutes = Math.round((hours - wholeHours) * 60);

      if (minutes === 0) {
        return `${wholeHours}h`;
      } else {
        return `${wholeHours}h ${minutes}m`;
      }
    },

    getLaboralHoursColor(dayValue, typeValue) {
      const hours = this.getLaboralHours(dayValue, typeValue);

      if (hours === 0) return "grey";
      if (hours < 4) return "red"; // Menos de 4h
      if (hours < 8) return "orange"; // Entre 4-8h
      if (hours === 8) return "green"; // Exactamente 8h
      if (hours > 8 && hours <= 10) return "blue"; // Entre 8-10h
      return "purple"; // Más de 10h
    },

    getLaboralHoursDetail(dayValue, typeValue) {
      const schedule = this.getSchedule(dayValue, typeValue);
      if (!schedule) return "Sin horario laboral configurado";

      const hours = this.getLaboralHours(dayValue, typeValue);
      return `${schedule.SddHourBegin} - ${schedule.SddHourEnd} = ${hours} horas`;
    },

    calculateTotalLaboralHours() {
      let totalHours = 0;

      const laboralType = this.typeSchedules.find((type) =>
        this.isLaboralType(type)
      );
      if (!laboralType) return "0h";

      // Solo contar horarios activos (que están en itemsScheduled)
      this.days.forEach((day) => {
        const schedule = this.getSchedule(day.DedValue, laboralType.DedValue);
        if (schedule) {
          // Solo si existe y tiene status 1
          totalHours += this.getLaboralHours(
            day.DedValue,
            laboralType.DedValue
          );
        }
      });

      const wholeHours = Math.floor(totalHours);
      const minutes = Math.round((totalHours - wholeHours) * 60);

      if (minutes === 0) {
        return `${wholeHours}h`;
      } else {
        return `${wholeHours}h ${minutes}m`;
      }
    },

    getHrefTypeValue() {
      return 4; // Directamente tipo "Refrigerio"
    },
  },
  props: {
    item: {
      SdwDateIni: null,
      SdwDateEnd: null,
      SdwUndefined: 0,
      SdsID: 0,
    },
  },
  watch: {
    "detail.SddHourBegin"() {
      this.updateSddMin();
    },

    "detail.SddHourEnd"() {
      this.updateSddMin();
    },

    "detail.SddType"() {
      this.updateSddMin();
    },
    itemsScheduled: {
      handler(newVal, oldVal) {
        // Forzar re-renderizado cuando cambian los horarios
        this.$nextTick(() => {
          this.$forceUpdate();
        });
      },
      deep: true,
    },
  },
  mounted() {
    this.days.forEach((day) => {
      this.typeSchedules.forEach((type) => {
        this.$set(this.newSchedules, `${day.DedValue}-${type.DedValue}`, {
          SddHourBegin: "00:00",
          SddHourEnd: "00:00",
          SddMin: "45",
        });
      });
    });
    /* },
  created() { */
    _sHmnScheduleService.list().then((response) => {
      this.schedules = response.data;
    });
    Promise.all([
      _sDefinition.definitiongroup(
        this.paramsDef.defID,
        this.paramsDef.dgrID,
        this.paramsDef.requestID
      ),
      _sDefinition.definitiongroup(
        this.paramsDefScheduleType.defID,
        this.paramsDefScheduleType.dgrID,
        this.paramsDefScheduleType.requestID
      ),
    ])
      .then(([daysResponse, typesResponse]) => {
        this.days = daysResponse.data;
        this.typeSchedules = typesResponse.data;

        // Initialize newSchedules
        this.days.forEach((day) => {
          this.typeSchedules.forEach((type) => {
            this.$set(this.newSchedules, `${day.DedValue}-${type.DedValue}`, {
              SddHourBegin: "00:00",
              SddHourEnd: "00:00",
              SddMin: "45",
            });
          });
        });
      })
      .catch(() => {
        this.$fun.alert("No se pudieron cargar los datos.");
      });
  },
};
</script>
<style scoped>
/* Estilo para celdas editables */
.schedule-cell {
  transition: all 0.2s ease;
  min-height: 40px;
  vertical-align: middle;
}

.schedule-cell:hover {
  background-color: rgba(33, 150, 243, 0.1) !important;
  transform: scale(1.02);
}

.schedule-cell .edit-icon {
  position: absolute;
  top: 2px;
  right: 2px;
  opacity: 0;
  transition: opacity 0.2s ease;
}

.schedule-cell:hover .edit-icon {
  opacity: 1;
}

/* Estilo para tabla */
.v-simple-table table {
  border-collapse: separate !important;
  border-spacing: 1px !important;
}

.v-simple-table th,
.v-simple-table td {
  padding: 6px !important;
  font-size: 11px !important;
}

/* Chips compactos */
.v-chip.v-size--x-small {
  font-size: 9px !important;
  height: 18px !important;
}
.quick-action-btn {
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1) !important;
  position: relative;
  overflow: hidden;
}

.quick-action-btn:hover {
  transform: scale(1.02) !important;
  z-index: 2;
}

/* Botón seleccionado */
.quick-action-selected {
  animation: selectedGlow 2s ease-in-out infinite;
  z-index: 3;
}

/* Animación de brillo para botón seleccionado */
@keyframes selectedGlow {
  0%,
  100% {
    box-shadow: 0 0 15px rgba(76, 175, 80, 0.4);
  }
  50% {
    box-shadow: 0 0 25px rgba(76, 175, 80, 0.7);
  }
}

/* Efecto de pulso al seleccionar */
.btn-pulse {
  animation: pulse 0.6s ease-out;
}

@keyframes pulse {
  0% {
    transform: scale(1.05);
  }
  50% {
    transform: scale(1.15);
  }
  100% {
    transform: scale(1.05);
  }
}

/* Contenedor del formulario con animación */
.quick-form-container {
  background: linear-gradient(145deg, #f8f9fa 0%, #e9ecef 100%);
  border-radius: 8px;
  padding: 16px;
  border: 2px solid #e9ecef;
  position: relative;
}

.quick-form-container::before {
  content: "";
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  height: 3px;
  background: linear-gradient(90deg, #2196f3, #ff9800, #9c27b0, #4caf50);
  border-radius: 8px 8px 0 0;
}

/* Campos de tiempo con efectos */
.quick-time-field {
  transition: all 0.3s ease;
}

.quick-time-field:focus-within {
  transform: scale(1.02);
}

/* Botón de aplicar con hover mejorado */
.quick-apply-btn {
  transition: all 0.3s ease !important;
  font-weight: bold !important;
}

.quick-apply-btn:hover {
  transform: translateY(-2px) !important;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.2) !important;
}

/* Animación de entrada para los campos */
.v-enter-active,
.v-leave-active {
  transition: all 0.4s cubic-bezier(0.4, 0, 0.2, 1);
}

.v-enter,
.v-leave-to {
  opacity: 0;
  transform: translateY(-20px);
}

/* Responsive */
@media (max-width: 768px) {
  .quick-action-btn {
    margin: 2px !important;
    font-size: 11px !important;
  }

  .quick-form-container {
    padding: 12px;
  }
}
.laboral-hours-column {
  background-color: #fff3e0 !important;
}

/* Fila de totales */
.total-row {
  background: linear-gradient(145deg, #f8f9fa 0%, #e9ecef 100%) !important;
  border-top: 3px solid #37474f !important;
}

/* Chips de horas con diferentes colores */
.v-chip.v-chip--x-small.hours-chip {
  font-weight: bold !important;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.2) !important;
}
.cell-content {
  position: relative;
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 32px;
  padding: 2px;
}

.time-text {
  cursor: pointer;
  font-weight: 500;
  flex: 1;
  text-align: center;
  padding: 2px;
  border-radius: 3px;
  transition: background-color 0.2s ease;
}

.time-text:hover {
  background-color: rgba(33, 150, 243, 0.1);
}

.empty-cell {
  min-height: 32px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.add-text {
  cursor: pointer;
  font-style: italic;
  transition: color 0.2s ease;
}

.add-text:hover {
  color: #2196f3 !important;
}

/* Botón eliminar X */
.delete-btn {
  position: absolute !important;
  top: 0px !important;
  right: 0px !important;
  width: 16px !important;
  height: 16px !important;
  opacity: 0;
  transition: opacity 0.2s ease;
  z-index: 2;
}

.cell-content:hover .delete-btn {
  opacity: 1;
}

.delete-btn:hover {
  transform: scale(1.1);
}

/* Ícono editar */
.edit-icon {
  position: absolute;
  bottom: 0px;
  right: 0px;
  opacity: 0;
  transition: opacity 0.2s ease;
  cursor: pointer;
}

.cell-content:hover .edit-icon {
  opacity: 0.7;
}

.edit-icon:hover {
  opacity: 1 !important;
}

/* Ajustar espaciado en celdas */
.schedule-cell {
  transition: all 0.2s ease;
  min-height: 36px;
}

.schedule-cell:hover {
  background-color: rgba(33, 150, 243, 0.05) !important;
}
.actions-cell {
  min-width: 80px !important;
  max-width: 80px !important;
}

.actions-cell .v-btn {
  margin: 1px !important;
}

/* Hover effects para celdas de horario */
.schedule-cell {
  transition: all 0.2s ease;
  min-height: 32px;
}

.schedule-cell:hover {
  background-color: rgba(33, 150, 243, 0.1) !important;
  cursor: pointer;
}

/* Responsive adjustments */
@media (max-width: 1200px) {
  .actions-cell {
    min-width: 60px !important;
    max-width: 60px !important;
  }

  .actions-cell .v-btn {
    width: 20px !important;
    height: 20px !important;
  }
}
</style>
