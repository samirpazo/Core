<template>
  <v-dialog v-model="show" persistent max-width="1200" @input="onDialogChange" fullscreen>
    <v-card>
      <v-card-title>
        <span class="headline">{{ title }}</span>
        <v-spacer></v-spacer>
        <v-btn icon @click="cancel()">
          <v-icon>mdi-close</v-icon>
        </v-btn>
      </v-card-title>
      
      <v-divider></v-divider>
      
      <v-card-text>
        <v-container fluid>
          <v-row>
            <!-- Columna izquierda: Calendario -->
            <v-col cols="12" md="4">
              <v-card outlined class="pa-3">
                <h3 class="mb-3">
                  <v-icon color="primary" class="mr-2">mdi-calendar-range</v-icon>
                  Seleccionar rango de fechas
                </h3>
                <p class="text-caption mb-3">
                  Haz clic en la fecha de inicio y luego en la fecha de fin para seleccionar el rango
                </p>
                
                <div class="d-flex justify-center">
                  <v-date-picker
                    v-model="selectedDates"
                    range
                    color="primary"
                    :reactive="true"
                    :show-current="true"
                    
                    locale="es"
                    class="elevation-0"
                    @input="generateDateList"
                    width="100%"
                  ></v-date-picker>
                </div>
                
                <!-- Información del rango seleccionado -->
                <div v-if="selectedDates && selectedDates.length === 2" class="mt-3">
                  <v-card color="primary" dark class="pa-3">
                    <div class="d-flex justify-space-between align-center">
                      <div>
                        <v-icon class="mr-2">mdi-calendar-check</v-icon>
                        <strong>Rango seleccionado:</strong>
                      </div>
                      <v-chip color="white" text-color="primary" small>
                        {{ dateList.length }} días
                      </v-chip>
                    </div>
                    <div class="mt-2">
                      <strong>Desde:</strong> {{ formatDate(selectedDates[0]) }} 
                      <strong class="ml-4">Hasta:</strong> {{ formatDate(selectedDates[1]) }}
                    </div>
                  </v-card>
                </div>
              </v-card>
            </v-col>

            <!-- Columna derecha: Configuración -->
            <v-col cols="12" md="8">
              <!-- Configuración global -->
              <v-card outlined class="mb-4" v-if="dateList.length > 0">
                <v-card-title class="pb-2">
                  <v-icon color="orange" class="mr-2">mdi-cog</v-icon>
                  Configuración global
                </v-card-title>
                <v-card-text>
                  <!-- <v-alert
                    type="info"
                    outlined
                    dense
                    class="mb-3"
                  >
                    <v-icon slot="prepend">mdi-information</v-icon>
                    Configura las horas que se aplicarán a todas las fechas del rango. Puedes personalizarlas individualmente después.
                  </v-alert> -->
                  
                  <v-row>
                    <v-col cols="12" md="4">
                      <s-text
                        label="Hora Entrada Global"
                        type="time"
                        v-model="globalConfig.entryTime"
                        clearable
                        prepend-icon="mdi-clock-in"
                        hint="Opcional"
                      ></s-text>
                    </v-col>
                    <v-col cols="12" md="4">
                      <s-text
                        label="Hora Salida Global"
                        type="time"
                        v-model="globalConfig.exitTime"
                        clearable
                        prepend-icon="mdi-clock-out"
                        hint="Opcional"
                      ></s-text>
                    </v-col>
                    <v-col cols="12" md="4">
                      <v-switch
                        v-model="globalConfig.isNightShift"
                        label="Turno nocturno"
                        color="purple"
                        class="mt-0"
                        hint="La salida es al día siguiente"
                        persistent-hint
                      ></v-switch>
                    </v-col>
                  </v-row>
                  
                  <v-row>
                    <v-col cols="12">
                      <v-btn 
                        color="primary" 
                        @click="applyGlobalConfig"
                        :disabled="!globalConfig.entryTime && !globalConfig.exitTime"
                        block
                        elevation="2"
                      >
                        <v-icon left>mdi-content-copy</v-icon>
                        Aplicar a todas las fechas
                      </v-btn>
                    </v-col>
                  </v-row>
                  
                  <!-- Ejemplo de turno nocturno -->
                  <v-alert
                    v-if="globalConfig.isNightShift"
                    type="warning"
                    outlined
                    dense
                    class="mt-3"
                  >
                    <v-icon slot="prepend">mdi-moon-waning-crescent</v-icon>
                    <strong>Turno nocturno activado:</strong> La hora de salida se aplicará al día siguiente de cada fecha seleccionada.
                    <br>
                    <small>Ejemplo: Entrada Lunes 19:00 → Salida Martes 07:00</small>
                  </v-alert>
                </v-card-text>
              </v-card>

              <!-- Lista de fechas generadas -->
              <v-card outlined v-if="dateList.length > 0">
                <v-card-title class="pb-2">
                  <v-icon color="green" class="mr-2">mdi-calendar-edit</v-icon>
                  Configuración detallada por fecha
                  <v-spacer></v-spacer>
                  <v-btn 
                    @click="expandAll" 
                    text 
                    small 
                    color="primary"
                    class="mr-2"
                  >
                    <v-icon left small>mdi-arrow-expand-all</v-icon>
                    Expandir todo
                  </v-btn>
                  <v-btn 
                    @click="collapseAll" 
                    text 
                    small 
                    color="primary"
                  >
                    <v-icon left small>mdi-arrow-collapse-all</v-icon>
                    Contraer todo
                  </v-btn>
                </v-card-title>
                
                <v-card-text>
                  <p class="text-caption mb-3">
                    Personaliza las horas de entrada y salida para cada fecha. Ambos campos son opcionales.
                  </p>
                  
                  <div style="max-height: 400px; overflow-y: auto;" class="custom-scroll">
                    <v-expansion-panels v-model="expandedPanels" multiple>
                      <v-expansion-panel 
                        v-for="(dateItem, index) in dateList" 
                        :key="index"
                        class="mb-2"
                      >
                        <v-expansion-panel-header>
                          <div class="d-flex justify-space-between align-center w-100">
                            <div class="d-flex align-center">
                              <v-avatar 
                                :color="getDateColor(dateItem.date)" 
                                size="30" 
                                class="mr-3"
                              >
                                <span class="white--text caption font-weight-bold">
                                  {{ getDayNumber(dateItem.date) }}
                                </span>
                              </v-avatar>
                              <div>
                                <div class="font-weight-medium">
                                  {{ formatDate(dateItem.date) }}
                                </div>
                                <div class="text-caption text--secondary">
                                  {{ getDayName(dateItem.date) }}
                                </div>
                              </div>
                            </div>
                            <div class="mr-4">
                              <v-chip 
                                v-if="dateItem.entryTime" 
                                small 
                                color="success" 
                                text-color="white"
                                class="mr-1"
                              >
                                <v-icon left small>mdi-clock-in</v-icon>
                                {{ dateItem.entryTime }}
                              </v-chip>
                              <v-chip 
                                v-if="dateItem.exitTime" 
                                small 
                                :color="dateItem.isNightShift ? 'purple' : 'info'" 
                                text-color="white"
                                class="mr-1"
                              >
                                <v-icon left small>{{ dateItem.isNightShift ? 'mdi-moon-waning-crescent' : 'mdi-clock-out' }}</v-icon>
                                {{ dateItem.exitTime }}
                                <span v-if="dateItem.isNightShift" class="ml-1">+1</span>
                              </v-chip>
                              <v-chip 
                                v-if="!dateItem.entryTime && !dateItem.exitTime" 
                                small 
                                color="grey"
                                outlined
                              >
                                <v-icon left small>mdi-clock-alert-outline</v-icon>
                                Sin configurar
                              </v-chip>
                            </div>
                          </div>
                        </v-expansion-panel-header>
                        
                        <v-expansion-panel-content>
                          <v-card flat color="grey lighten-5" class="pa-3">
                            <v-row>
                              <v-col cols="12" md="4">
                                <s-text
                                  :label="`Hora Entrada`"
                                  type="time"
                                  v-model="dateItem.entryTime"
                                  clearable
                                  prepend-icon="mdi-clock-in"
                                  hint="Opcional: Hora de entrada"
                                  outlined
                                ></s-text>
                              </v-col>
                              <v-col cols="12" md="4">
                                <s-text
                                  :label="`Hora Salida`"
                                  type="time"
                                  v-model="dateItem.exitTime"
                                  clearable
                                  prepend-icon="mdi-clock-out"
                                  hint="Opcional: Hora de salida"
                                  outlined
                                ></s-text>
                              </v-col>
                              <v-col cols="12" md="4">
                                <v-switch
                                  v-model="dateItem.isNightShift"
                                  label="Turno nocturno"
                                  color="purple"
                                  class="mt-0"
                                  hint="Salida al día siguiente"
                                  persistent-hint
                                ></v-switch>
                              </v-col>
                              <v-col cols="12" v-if="dateItem.isNightShift && dateItem.entryTime && dateItem.exitTime">
                                <v-alert
                                  type="info"
                                  dense
                                  outlined
                                  class="mb-0"
                                >
                                  <v-icon slot="prepend" small>mdi-information</v-icon>
                                  <strong>Turno nocturno:</strong> 
                                  Entrada {{ formatDate(dateItem.date) }} {{ dateItem.entryTime }} → 
                                  Salida {{ formatDate(getNextDay(dateItem.date)) }} {{ dateItem.exitTime }}
                                </v-alert>
                              </v-col>
                              <v-col cols="12">
                                <div class="d-flex justify-end">
                                  <v-btn 
                                    @click="clearDateConfig(dateItem)" 
                                    text 
                                    small 
                                    color="error"
                                  >
                                    <v-icon left small>mdi-delete</v-icon>
                                    Limpiar configuración
                                  </v-btn>
                                </div>
                              </v-col>
                            </v-row>
                          </v-card>
                        </v-expansion-panel-content>
                      </v-expansion-panel>
                    </v-expansion-panels>
                  </div>
                </v-card-text>
              </v-card>

              <!-- Resumen final -->
              <v-card color="blue-grey darken-1" dark class="pa-4 mt-4" v-if="dateList.length > 0">
                <h4 class="mb-3">
                  <v-icon class="mr-2">mdi-clipboard-list</v-icon>
                  Resumen de configuración
                </h4>
                <v-row>
                  <v-col cols="12" md="3">
                    <div class="text-center">
                      <div class="display-1 font-weight-bold">{{ workers.length }}</div>
                      <div class="caption">{{ workerLabel }}</div>
                    </div>
                  </v-col>
                  <v-col cols="12" md="3">
                    <div class="text-center">
                      <div class="display-1 font-weight-bold">{{ dateList.length }}</div>
                      <div class="caption">Días totales</div>
                    </div>
                  </v-col>
                  <v-col cols="12" md="3">
                    <div class="text-center">
                      <div class="display-1 font-weight-bold text-success">{{ getConfiguredDaysCount() }}</div>
                      <div class="caption">Días configurados</div>
                    </div>
                  </v-col>
                  <v-col cols="12" md="3">
                    <div class="text-center">
                      <div class="display-1 font-weight-bold text-purple">{{ getNightShiftsCount() }}</div>
                      <div class="caption">Turnos nocturnos</div>
                    </div>
                  </v-col>
                </v-row>
              </v-card>
            </v-col>
          </v-row>
        </v-container>
      </v-card-text>

      <v-divider></v-divider>
      <v-card-actions class="pa-4">
        <v-spacer></v-spacer>
        <v-btn 
          text 
          @click="cancel()"
          class="mr-2"
        >
          <v-icon left>mdi-cancel</v-icon>
          {{ cancelText }}
        </v-btn>
        <v-btn 
          color="primary" 
          @click="save()"
          :disabled="dateList.length === 0 || workers.length === 0"
          :loading="loading"
          elevation="2"
        >
          <v-icon left>mdi-content-save</v-icon>
          <span v-if="loading">{{ loadingText }}</span>
          <span v-else>{{ saveText }} ({{ dateList.length }} días)</span>
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script>
import { DateTime } from 'luxon';
export default {
  name: 'MassiveAttendance',
  props: {
    value: {
      type: Boolean,
      default: false
    },
    workers: {
      type: Array,
      default: () => []
    },
    title: {
      type: String,
      default: 'Asignar asistencia masiva'
    },
    workerLabel: {
      type: String,
      default: 'Trabajadores'
    },
    saveText: {
      type: String,
      default: 'Guardar Asistencia'
    },
    cancelText: {
      type: String,
      default: 'Cancelar'
    },
    loadingText: {
      type: String,
      default: 'Guardando...'
    },
    minDate: {
      type: String,
      default: () => new Date().toISOString().substr(0, 10)
    },
    loading: {
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      selectedDates: [],
      dateList: [],
      expandedPanels: [],
      globalConfig: {
        entryTime: null,
        exitTime: null,
        isNightShift: false
      }
    };
  },
  computed: {
    show: {
      get() {
        return this.value;
      },
      set(value) {
        this.$emit('input', value);
      }
    }
  },
  watch: {
    value(newVal) {
      if (!newVal) {
        this.resetData();
      }
    }
  },
  methods: {
    onDialogChange(value) {
      this.show = value;
    },

    generateDateList() {
      if (!this.selectedDates || this.selectedDates.length !== 2) {
        this.dateList = [];
        return;
      }
      console.log('Generating date list for:', this.selectedDates);
      const startDate = new Date(this.selectedDates[0]);
      const endDate = new Date(this.selectedDates[1]);
      
      const start = startDate <= endDate ? startDate : endDate;
      const end = startDate <= endDate ? endDate : startDate;
      
      this.dateList = [];
      
      const currentDate = new Date(start);
      while (currentDate <= end) {
        this.dateList.push({
          date: new Date(currentDate).toISOString().substr(0, 10),
          entryTime: null,
          exitTime: null,
          isNightShift: false
        });
        currentDate.setDate(currentDate.getDate() + 1);
      }
      console.log('Generated date list:', this.dateList);
      
      this.expandedPanels = []; //this.dateList.slice(0, 3).map((_, index) => index);
    },

    applyGlobalConfig() {
      if (!this.globalConfig.entryTime && !this.globalConfig.exitTime) return;
      
      this.dateList.forEach(dateItem => {
        if (this.globalConfig.entryTime) {
          dateItem.entryTime = this.globalConfig.entryTime;
        }
        if (this.globalConfig.exitTime) {
          dateItem.exitTime = this.globalConfig.exitTime;
        }
        dateItem.isNightShift = this.globalConfig.isNightShift;
      });
      
      this.$emit('global-config-applied', {
        entryTime: this.globalConfig.entryTime,
        exitTime: this.globalConfig.exitTime,
        isNightShift: this.globalConfig.isNightShift,
        affectedDates: this.dateList.length
      });
    },

    formatDate(dateString) {
      const date = DateTime.fromISO(dateString, { zone: 'utc' }); // O usa 'America/Lima' si es más preciso
      return date.setLocale('es').toLocaleString({
        weekday: 'long',
        day: 'numeric',
        month: 'long',
        year: 'numeric',
      });
    },

    getDayName(dateString) {
      const date = DateTime.fromISO(dateString, { zone: 'utc' });
      return date.setLocale('es').toFormat('cccc'); // 'cccc' => nombre del día largo (ej. lunes)
    },

    getDayNumber(dateString) {
      const date = DateTime.fromISO(dateString, { zone: 'utc' });
      return date.day; // Número del día del mes
    },

    getDateColor(dateString) {
      const date = new Date(dateString);
      const dayOfWeek = date.getDay();
      
      const colors = [
        'red', 'blue', 'green', 'orange', 'purple', 'indigo', 'teal'
      ];
      
      return colors[dayOfWeek];
    },

    getNextDay(dateString) {
      const date = new Date(dateString);
      date.setDate(date.getDate() + 1);
      return date.toISOString().substr(0, 10);
    },

    clearDateConfig(dateItem) {
      dateItem.entryTime = null;
      dateItem.exitTime = null;
      dateItem.isNightShift = false;
    },

    getConfiguredDaysCount() {
      return this.dateList.filter(item => item.entryTime || item.exitTime).length;
    },

    getNightShiftsCount() {
      return this.dateList.filter(item => item.isNightShift && (item.entryTime || item.exitTime)).length;
    },

    expandAll() {
      this.expandedPanels = this.dateList.map((_, index) => index);
    },

    collapseAll() {
      this.expandedPanels = [];
    },

    async save() {
      if (this.dateList.length === 0) {
        this.$emit('validation-error', {
          type: 'no-dates',
          message: 'Por favor selecciona un rango de fechas'
        });
        return;
      }

      if (this.workers.length === 0) {
        this.$emit('validation-error', {
          type: 'no-workers',
          message: 'Por favor selecciona al menos un trabajador'
        });
        return;
      }

      const configuredDays = this.getConfiguredDaysCount();
      if (configuredDays === 0) {
        this.$emit('confirmation-required', {
          type: 'no-config',
          message: 'No has configurado horarios para ningún día.',
          callback: this.proceedWithSave
        });
        return;
      }

      this.proceedWithSave();
    },

    proceedWithSave() {
      const attendanceData = {
        workers: this.workers,
        dateConfigurations: this.dateList
          .filter(item => item.entryTime || item.exitTime)
          .map(item => {
            const baseData = {
              date: item.date,
              entryTime: item.entryTime,
              exitTime: item.exitTime,
              isNightShift: item.isNightShift,
              entryDateTime: item.entryTime ? `${item.date} ${item.entryTime}:00` : null,
              exitDateTime: null
            };

            // Para turnos nocturnos, la fecha de salida es el día siguiente
            if (item.exitTime) {
              if (item.isNightShift) {
                const nextDay = this.getNextDay(item.date);
                baseData.exitDateTime = `${nextDay} ${item.exitTime}:00`;
                baseData.exitDate = nextDay;
              } else {
                baseData.exitDateTime = `${item.date} ${item.exitTime}:00`;
                baseData.exitDate = item.date;
              }
            }

            return baseData;
          }),
        summary: {
          totalDays: this.dateList.length,
          configuredDays: this.getConfiguredDaysCount(),
          nightShifts: this.getNightShiftsCount(),
          totalWorkers: this.workers.length,
          dateRange: {
            start: this.selectedDates[0],
            end: this.selectedDates[1]
          }
        }
      };

      this.$emit('save', attendanceData);
    },

    cancel() {
      this.$emit('cancel');
      this.resetData();
      this.show = false;
    },

    resetData() {
      this.selectedDates = [];
      this.dateList = [];
      this.expandedPanels = [];
      this.globalConfig = {
        entryTime: null,
        exitTime: null,
        isNightShift: false
      };
    }
  }
};
</script>

<style scoped>
.custom-scroll {
  scrollbar-width: thin;
  scrollbar-color: #1976d2 #f5f5f5;
}

.custom-scroll::-webkit-scrollbar {
  width: 6px;
}

.custom-scroll::-webkit-scrollbar-track {
  background: #f5f5f5;
  border-radius: 3px;
}

.custom-scroll::-webkit-scrollbar-thumb {
  background: #1976d2;
  border-radius: 3px;
}

.custom-scroll::-webkit-scrollbar-thumb:hover {
  background: #1565c0;
}
</style>