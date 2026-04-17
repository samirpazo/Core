<template>
  <v-dialog v-model="showDialog" width="1400" persistent>
    <v-card>
      <v-card-title class="primary white--text">
        <v-icon left color="white">mdi-calendar-edit</v-icon>
        Detalle de horario: {{ dialogName }}
        <v-spacer></v-spacer>
        <v-btn icon color="white" @click="closeDialog">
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
                  <v-checkbox
                    v-for="item in days"
                    :key="item.DedValue"
                    :value="item.DedValue"
                    v-model="detail.days"
                    :label="item.DedDescription.substring(0, 3)"
                    class="mr-2 mb-1"
                    dense
                    hide-details
                  />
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
                <!-- <v-chip color="info" small> -->
                <!-- <v-icon left x-small>mdi-information</v-icon>
                  Click en las celdas para editar -->
                <v-chip
                  :color="getShiftColor(detail.TypeTurno)"
                  small
                  dark
                  outlined
                  label
                  @click="toggleShift(detail)"
                  class="shift-chip-menu"
                >
                  {{ getShiftText(detail.TypeTurno) }}
                  <v-icon x-small class="m-1">mdi mdi-arrow-right-bold</v-icon>
                  {{ getShiftText(detail.TypeTurno == 1 ? 2 : 1) }}
                </v-chip>
                <!-- </v-chip> -->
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
                          style="border: 1px solid #fff; font-weight: bold; color: white"
                          :style="{
                            backgroundColor: getTypeColor(type.DedDescription),
                          }"
                        >
                          {{ type.DedDescription }}
                        </th>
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
                          <!-- HORA ENTRADA -->
                          <template>
                            <td
                              :key="'ent-' + day.DedValue + '-' + type.DedValue"
                              class="text-center schedule-cell"
                              style="border: 1px solid #fff; cursor: pointer"
                              :style="getCellStyle(day.DedValue, type.DedValue, 'begin')"
                            >
                              <span v-if="getSchedule(day.DedValue, type.DedValue)">
                                {{
                                  getSchedule(day.DedValue, type.DedValue).SddHourBegin
                                }}
                              </span>
                              <span v-else class="grey--text">---</span>
                            </td>
                          </template>

                          <!-- HORA SALIDA -->
                          <template>
                            <td
                              :key="'sal-' + day.DedValue + '-' + type.DedValue"
                              class="text-center schedule-cell"
                              style="border: 1px solid #fff; cursor: pointer"
                              :style="getCellStyle(day.DedValue, type.DedValue, 'end')"
                            >
                              <span v-if="getSchedule(day.DedValue, type.DedValue)">
                                {{ getSchedule(day.DedValue, type.DedValue).SddHourEnd }}
                              </span>
                              <span v-else class="grey--text">---</span>
                            </td>
                          </template>

                          <!-- ACCIONES -->
                          <template>
                            <td
                              :key="'actions-' + day.DedValue + '-' + type.DedValue"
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
                                <v-btn
                                  @click="
                                    editScheduleCell(day.DedValue, type.DedValue, 'begin')
                                  "
                                  color="primary"
                                  icon
                                  x-small
                                  class="ma-1"
                                  :title="`Editar ${type.DedDescription}`"
                                >
                                  <v-icon x-small>mdi-pencil</v-icon>
                                </v-btn>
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
                              <div v-else class="d-flex justify-center">
                                <v-btn
                                  @click="
                                    addScheduleForDayAndType(day.DedValue, type.DedValue)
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
                          </template>

                          <!-- HORAS LABORALES -->
                          <td
                            v-if="isLaboralType(type)"
                            :key="'hours-' + day.DedValue + '-' + type.DedValue"
                            class="text-center"
                            style="
                              background-color: #fff3e0;
                              border: 1px solid #fff;
                              padding: 4px;
                            "
                          >
                            <v-chip
                              v-if="getSchedule(day.DedValue, type.DedValue)"
                              :color="getLaboralHoursColor(day.DedValue, type.DedValue)"
                              dark
                              :title="`Horas laborales calculadas: ${getLaboralHoursDetail(
                                day.DedValue,
                                type.DedValue
                              )}`"
                            >
                              <!-- <v-icon left x-small>mdi-clock-time-eight</v-icon> -->
                              {{
                                calculateLaboralHoursDisplay(day.DedValue, type.DedValue)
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
                            dark
                            :title="`Calculado desde refrigerio: ${getHREFDetail(
                              day.DedValue
                            )}`"
                          >
                            <!-- <v-icon left x-small>mdi-coffee</v-icon> -->
                            {{ calculateRefreshmentDisplay(day.DedValue) }}
                          </v-chip>
                          <span v-else class="grey--text">---</span>
                        </td>
                      </tr>

                      <!-- FILA DE SUMATORIA -->
                      <tr
                        style="background-color: #f5f5f5; border-top: 3px solid #37474f"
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
                          <template>
                            <td
                              :key="'total-ent-' + type.DedValue"
                              style="background-color: #f0f0f0; border: 1px solid #fff"
                            ></td>
                          </template>
                          <template>
                            <td
                              :key="'total-sal-' + type.DedValue"
                              style="background-color: #f0f0f0; border: 1px solid #fff"
                            ></td>
                          </template>
                          <template>
                            <td
                              :key="'total-actions-' + type.DedValue"
                              style="background-color: #f0f0f0; border: 1px solid #fff"
                            ></td>
                          </template>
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
                              title="Total horas laborales semanales"
                            >
                              <!-- <v-icon left small>mdi-sigma</v-icon> -->
                              {{ calculateTotalLaboralHours() }}
                            </v-chip>
                          </td>
                        </template>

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
                            title="Total minutos de refrigerio semanales"
                          >
                            <!-- <v-icon left small>mdi-sigma</v-icon> -->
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
                <div class="d-flex flex-wrap mb-3">
                  <v-btn
                    v-for="type in getVisibleTypeSchedules()"
                    :key="'quick-' + type.DedValue"
                    :class="[
                      'ma-1',
                      'quick-action-btn',
                      {
                        'quick-action-selected': quickActionType === type.DedValue,
                      },
                    ]"
                    :color="quickActionType === type.DedValue ? 'white' : 'black'"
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
                        :disabled="!quickActionType || !quickTimeBegin || !quickTimeEnd"
                        @click="applyToAllDays"
                        class="quick-apply-btn"
                      >
                        <v-icon left>mdi-content-copy</v-icon>
                        Aplicar a Todos los Días
                      </v-btn>
                    </div>

                    <div class="mt-3">
                      <v-chip small :color="getSelectedTypeColor()" class="white--text">
                        <v-icon left x-small>mdi-preview-outline</v-icon>
                        Preview: {{ getSelectedTypeName() }} | {{ quickTimeBegin }} -
                        {{ quickTimeEnd }}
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
</template>

<script>
import _sHmnScheduleWorkerDetailService from "@/services/HumanResource/Compensation/HmnScheduleWorkerDetailService";
import _sDefinition from "@/services/General/DefinitionService.js";
import _sChangeShiftMassService from "@/services/HumanResource/ChangeShiftMass";

export default {
  name: "ScheduleDetailModal",
  props: {
    value: {
      type: Boolean,
      default: false,
    },
    scheduleData: {
      type: Object,
      required: true,
    },
    dialogName: {
      type: String,
      default: "Nuevo",
    },
  },
  data() {
    return {
      isLoading: false,
      selectAll: false,
      days: [],
      detail: {
        SddType: 1,
        SddMin: 45,
        SddHourBegin: null,
        SddHourEnd: null,
        TypeTurno: 1,
        days: [],
      },
      itemsScheduled: [],
      typeSchedules: [],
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
      quickActionType: null,
      quickTimeBegin: null,
      quickTimeEnd: null,
      changes: 0,
    };
  },
  computed: {
    showDialog: {
      get() {
        return this.value;
      },
      set(value) {
        this.$emit("input", value);
      },
    },
    hrefTypeValue() {
      const hrefType = this.typeSchedules.find((type) => {
        const desc = type.DedDescription?.toLowerCase() || "";
        return (
          desc.includes("href") ||
          (desc.includes("refrigerio") && !desc.includes("intervalo"))
        );
      });
      return hrefType ? hrefType.DedValue : 4;
    },
    calculatedSddMin() {
      if (!this.detail.SddHourBegin || !this.detail.SddHourEnd) {
        return this.detail.SddMin || 45;
      }

      const beginTime = this.timeToMinutes(this.detail.SddHourBegin);
      let endTime = this.timeToMinutes(this.detail.SddHourEnd);

      if (beginTime > endTime) {
        endTime += 1440;
      }

      const diffMinutes = endTime - beginTime;
      const refrigerioTypes = [3];

      if (refrigerioTypes.includes(this.detail.SddType)) {
        return diffMinutes;
      }

      return this.detail.SddMin || 45;
    },
  },
  methods: {
    getShiftText(ShiftValue) {
      const Shifts = {
        1: "Día",
        2: "Noche",
      };
      return Shifts[ShiftValue] || "Sin turno";
    },
    getShiftColor(ShiftValue) {
      const colors = {
        1: "blue",
        2: "purple",
      };
      return colors[ShiftValue] || "grey";
    },
    toggleShift(row) {
      console.log("Toggle shift for row:", row);
      const current = row.TypeTurno;
      const newShift = current === 1 ? 2 : 1;

      const shiftToAssign = current === null || current === 0 ? 1 : newShift;

      this.updateShift(this.scheduleData.SdwID, shiftToAssign);
    },
    updateShift(SdwID, newShift) {
      //console.log("Actualizando turno:", this.scheduleData, SdwID, newShift);

      const updateData = {
        SdwID: SdwID,
        TypeTurnoEdit: newShift,
        UsrUpdateID: this.$fun.getUserID(),
      };

      _sChangeShiftMassService
        .save(updateData, this.$fun.getUserID())
        .then((response) => {
          if (response.status === 200) {
            this.detail.TypeTurno = newShift;
            this.changes++;
          }
        })
        .finally(() => {
          this.$fun.alert("Turno actualizado exitosamente", "success");
          //this.$emit("saved", { WkrID: this.scheduleData.WkrID });
        });
      // .catch((error) => {
      //   console.error("Error actualizando turno:", error);
      //   this.$fun.alert("Error al actualizar el turno", "error");
      // });
    },
    closeDialog() {
      this.showDialog = false;
      this.$emit("close");
      if (this.changes > 0) {
        this.changes = 0;
        this.$emit("saved", { WkrID: this.scheduleData.WkrID });
      }
    },
    timeToMinutes(timeString) {
      if (!timeString) return 0;
      const [hours, minutes] = timeString.split(":").map(Number);
      return hours * 60 + minutes;
    },
    minutesToTime(minutes) {
      //formato hh:mm
      const hours = Math.floor(minutes / 60);
      const mins = minutes % 60;
      return `${String(hours).padStart(2, "0")}:${String(mins).padStart(2, "0")}`;
    },
    toggleSelectAll() {
      if (this.selectAll) {
        this.detail.days = this.days.map((item) => item.DedValue);
      } else {
        this.detail.days = [];
      }
    },
    clearInputs() {
      this.detail.SddType = 1;
      this.detail.SddMin = 45;
      this.detail.SddHourBegin = null;
      this.detail.SddHourEnd = null;
      this.detail.days = [];
      this.selectAll = false;
    },
    validateInputs() {
      if (!this.detail.SddHourBegin || !this.detail.SddHourEnd) {
        this.$fun.alert("Debe seleccionar una hora de inicio y fin.", "warning");
        return false;
      }

      if (this.detail.SddMin < 0) {
        this.$fun.alert("El tiempo de refrigerio no puede ser menor a 0.", "warning");
        return false;
      }

      const beginTime = this.timeToMinutes(this.detail.SddHourBegin);
      const endTime = this.timeToMinutes(this.detail.SddHourEnd);

      if (beginTime > endTime && !this.isRefrigerioType) {
        const confirmNocturno = confirm("¿Es un horario nocturno que cruza medianoche?");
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
            SdwID: this.scheduleData.SdwID,
            SddDate: dayValue,
            SddType: this.detail.SddType,
            SddHourBegin: this.detail.SddHourBegin,
            SddHourEnd: this.detail.SddHourEnd,
            SddMin: this.detail.SddMin,
            SecStatus: 1,
            UsrCreateID: this.$fun.getUserID(),
          };

          return _sHmnScheduleWorkerDetailService
            .save(scheduleWorkerDetail, this.$fun.getUserID())
            .then((response) => {
              if (response.status !== 200) {
                throw new Error("Error al guardar el horario");
              }
              this.changes++;
            });
        });

        await Promise.all(savePromises);
        await this.refreshData();
        //this.$emit("saved", { WkrID: this.scheduleData.WkrID });
        this.clearInputs();
        this.$fun.alert("Horarios guardados exitosamente", "success");
      } catch (error) {
        this.$fun.alert(error.message || "Error al guardar horarios", "error");
      } finally {
        this.isLoading = false;
      }
    },
    async refreshData() {
      try {
        const response = await _sHmnScheduleWorkerDetailService.list(
          this.scheduleData.SdwID
        );
        this.itemsScheduled = response.data || [];
        this.$emit("update:itemsScheduled", this.itemsScheduled);
      } catch (error) {
        console.error("Error al recargar datos:", error);
        this.itemsScheduled = [];
      }
    },
    getVisibleTypeSchedules() {
      return this.typeSchedules.filter((type) => {
        return this.itemsScheduled.some((schedule) => schedule.SddType === type.DedValue);
      });
    },
    getSchedule(dayValue, typeValue) {
      return (
        this.itemsScheduled.find(
          (s) => s.SddDate === dayValue && s.SddType === typeValue
        ) || null
      );
    },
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
    getTypeColor(typeDescription) {
      const type = typeDescription.toLowerCase();
      if (type.includes("ilab") || type.includes("intervalo laboral")) {
        return "#2196F3";
      } else if (type.includes("hlab") || type.includes("horario laboral")) {
        return "#FF9800";
      } else if (
        type.includes("iref") ||
        (type.includes("intervalo") && type.includes("refrigerio"))
      ) {
        return "#9C27B0";
      } else if (type.includes("href") || type.includes("refrigerio")) {
        return "#4CAF50";
      }
      return "#607D8B";
    },
    getLaboralHours(dayValue, typeValue) {
      const schedule = this.getSchedule(dayValue, typeValue);
      if (!schedule) return 0;

      const beginTime = this.timeToMinutes(schedule.SddHourBegin);
      let endTime = this.timeToMinutes(schedule.SddHourEnd);

      if (schedule.SddHourBegin === schedule.SddHourEnd) return 0;
      if (beginTime > endTime) endTime += 1440;

      return endTime - beginTime;
    },
    calculateLaboralHoursDisplay(dayValue, typeValue) {
      const minutes = this.getLaboralHours(dayValue, typeValue);
      return this.minutesToTime(minutes);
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
      const wholeHours = Math.floor(hours);
      const minutes = Math.round((hours - wholeHours) * 60);

      let horasStr = wholeHours > 0 ? `${wholeHours}h` : "";
      let minutosStr = minutes > 0 ? ` ${minutes}m` : "";

      return `${schedule.SddHourBegin} - ${schedule.SddHourEnd} = ${horasStr}${minutosStr}`;
    },
    hasRefreshmentSchedules() {
      return this.itemsScheduled.some(
        (schedule) => schedule.SddType === this.hrefTypeValue
      );
    },
    getRefreshmentMinutes(dayValue) {
      const hrefSchedule = this.itemsScheduled.find(
        (schedule) =>
          schedule.SddDate === dayValue && schedule.SddType === this.hrefTypeValue
      );

      if (!hrefSchedule || hrefSchedule.SddHourBegin === hrefSchedule.SddHourEnd)
        return 0;

      const beginTime = this.timeToMinutes(hrefSchedule.SddHourBegin);
      let endTime = this.timeToMinutes(hrefSchedule.SddHourEnd);

      if (beginTime > endTime) endTime += 1440;
      return endTime - beginTime;
    },
    calculateRefreshmentDisplay(dayValue) {
      const minutes = this.getRefreshmentMinutes(dayValue);
      if (minutes === 0) return "0 min";
      return this.minutesToTime(minutes);
    },
    selectQuickActionType(typeValue) {
      this.quickActionType = typeValue;
      if (this.quickTimeBegin || this.quickTimeEnd) {
        this.quickTimeBegin = null;
        this.quickTimeEnd = null;
      }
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
      }
      return {
        backgroundColor: `${baseColor}20`,
        color: baseColor,
        border: `2px solid ${baseColor}60`,
        fontWeight: "500",
      };
    },
    getSelectedTypeColor() {
      if (!this.quickActionType) return "primary";
      const selectedType = this.typeSchedules.find(
        (t) => t.DedValue === this.quickActionType
      );
      return selectedType ? this.getTypeColor(selectedType.DedDescription) : "primary";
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
      }
      return "mdi-clock";
    },
    applyToAllDays() {
      if (!this.quickActionType || !this.quickTimeBegin || !this.quickTimeEnd) return;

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

            setTimeout(() => {
              this.quickActionType = null;
              this.quickTimeBegin = null;
              this.quickTimeEnd = null;
            }, 1000);
          }
        });
    },
    isLaboralType(type) {
      const desc = type.DedDescription.toLowerCase();
      return desc.includes("hlab") || desc.includes("horario laboral");
    },
    getColspanForType(type) {
      return this.isLaboralType(type) ? 4 : 3;
    },
    calculateTotalLaboralHours() {
      let totalHours = 0;
      const laboralType = this.typeSchedules.find((type) => this.isLaboralType(type));
      if (!laboralType) return "0h";

      this.days.forEach((day) => {
        const schedule = this.getSchedule(day.DedValue, laboralType.DedValue);
        if (schedule) {
          totalHours += this.getLaboralHours(day.DedValue, laboralType.DedValue);
        }
      });
      return this.minutesToTime(totalHours);
    },
    calculateTotalRefreshment() {
      let totalMinutes = 0;
      this.days.forEach((day) => {
        totalMinutes += this.getRefreshmentMinutes(day.DedValue);
      });

      if (totalMinutes === 0) return "0 min";
      return this.minutesToTime(totalMinutes);
    },
    editScheduleCell(dayValue, typeValue, timeType) {
      const schedule = this.getSchedule(dayValue, typeValue);
      this.detail = {
        ...schedule,
        SddID: schedule ? schedule.SddID : 0,
        SddType: typeValue,
        SddHourBegin: schedule ? schedule.SddHourBegin : null,
        SddHourEnd: schedule ? schedule.SddHourEnd : null,
        SddMin: schedule ? schedule.SddMin : 45,
        days: [dayValue],
      };
      this.selectAll = false;
    },
    addScheduleForDayAndType(dayValue, typeValue) {
      this.detail = {
        SddID: 0,
        SddType: typeValue,
        SddHourBegin: "08:00",
        SddHourEnd: "17:00",
        SddMin: 45,
        days: [dayValue],
      };
      this.selectAll = false;
    },
    async deleteSingleSchedule(schedule) {
      const typeName =
        this.typeSchedules.find((t) => t.DedValue === schedule.SddType)?.DedDescription ||
        "horario";
      const dayName =
        this.days.find((d) => d.DedValue === schedule.SddDate)?.DedDescription || "día";

      const resp = await this.$fun.alert(
        `¿Eliminar ${typeName} del ${dayName}?`,
        "question"
      );
      if (resp.value) {
        this.isLoading = true;
        try {
          await _sHmnScheduleWorkerDetailService.save(
            { ...schedule, SecStatus: 0 },
            this.$fun.getUserID()
          );
          await this.refreshData();
          //this.$emit("saved", { WkrID: this.scheduleData.WkrID });
          this.$fun.alert("Horario eliminado correctamente", "success");
        } catch (error) {
          console.error("Error al eliminar:", error);
          this.$fun.alert("Error al eliminar el horario", "error");
        } finally {
          this.isLoading = false;
        }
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
        (schedule) => schedule.SddDate === dayValue && schedule.SddType === hrefTypeValue
      );

      if (!hrefSchedule) return "Sin horario HREF configurado";

      const minutes = this.getRefreshmentMinutes(dayValue);
      return `HREF: ${hrefSchedule.SddHourBegin} - ${hrefSchedule.SddHourEnd} = ${minutes} min`;
    },
    getHrefTypeValue() {
      return 4; // Directamente tipo "Refrigerio"
    },
  },
  async created() {
    try {
      const [daysResponse, typesResponse] = await Promise.all([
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
      ]);

      this.days = daysResponse.data;
      this.typeSchedules = typesResponse.data;
    } catch (error) {
      this.$fun.alert("No se pudieron cargar los datos.");
    }
  },
  watch: {
    value(newVal) {
      if (newVal) {
        this.refreshData();
      }
    },
  },
};
</script>

<style scoped>
.schedule-cell {
  transition: all 0.2s ease;
  min-height: 40px;
  vertical-align: middle;
}

.schedule-cell:hover {
  background-color: rgba(33, 150, 243, 0.1) !important;
  transform: scale(1.02);
}

.v-chip.v-size--x-small {
  font-size: 9px !important;
  height: 18px !important;
}

.actions-cell {
  min-width: 80px !important;
  max-width: 80px !important;
}

.actions-cell .v-btn {
  margin: 1px !important;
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

.quick-action-selected {
  animation: selectedGlow 2s ease-in-out infinite;
  z-index: 3;
}

@keyframes selectedGlow {
  0%,
  100% {
    box-shadow: 0 0 15px rgba(76, 175, 80, 0.4);
  }
  50% {
    box-shadow: 0 0 25px rgba(76, 175, 80, 0.7);
  }
}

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

.quick-time-field {
  transition: all 0.3s ease;
}

.quick-time-field:focus-within {
  transform: scale(1.02);
}

.quick-apply-btn {
  transition: all 0.3s ease !important;
  font-weight: bold !important;
}

.quick-apply-btn:hover {
  transform: translateY(-2px) !important;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.2) !important;
}

@media (max-width: 768px) {
  .quick-action-btn {
    margin: 2px !important;
    font-size: 11px !important;
  }

  .quick-form-container {
    padding: 12px;
  }
}
</style>
