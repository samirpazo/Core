<template>
  <div>
    <v-card>
      <s-crud
        :title="'Consolidado de marcaciones'"
        searchInput
        item-key="Line"
        dense
        fixed-header
        @rowSelected="rowSelected"
        :config="configHoursWorked"
        @getDataRefresh="onDataRefresh"
        :filter="filter"
        :loading="loading"
        ref="SCache"
        :get-row-class="getRowClass"
        height="calc(80vh - 200px)"
      >
        <template v-slot:options>
          <!-- Botón toggle formato horas/decimal -->
          <v-tooltip bottom>
            <template v-slot:activator="{ on }">
              <v-btn
                icon
                v-on="on"
                small
                elevation="0"
                @click="toggleTimeFormat"
                :color="showTimeFormat ? 'blue darken-4' : 'grey darken-1'"
              >
                <v-icon x-small>
                  {{ showTimeFormat ? "mdi-clock-outline" : "mdi-numeric" }}
                </v-icon>
              </v-btn>
            </template>
            <span>{{
              showTimeFormat ? "Mostrar en decimal" : "Mostrar en formato hora"
            }}</span>
          </v-tooltip>
          <!-- ✅ BOTÓN PARA EXPORTAR A EXCEL -->
          <v-tooltip bottom>
            <template v-slot:activator="{ on }">
              <v-btn
                icon
                v-on="on"
                small
                elevation="0"
                @click="reportExcel()"
                :disabled="!items || items.length === 0"
              >
                <v-icon color="green darken-4" x-small> mdi-file-excel </v-icon>
              </v-btn>
            </template>
            <span>Exportar a Excel</span>
          </v-tooltip>
          <!-- ✅ BOTÓN PARA ABRIR MODAL DE HORARIOS -->
          <v-tooltip bottom>
            <template v-slot:activator="{ on }">
              <v-btn
                icon
                v-on="on"
                small
                elevation="0"
                @click="openScheduleDetailModal"
                :disabled="!item || Object.keys(item).length === 0"
              >
                <v-icon color="orange darken-4" x-small> mdi-calendar-edit </v-icon>
              </v-btn>
            </template>
            <span>Editar Horarios</span>
          </v-tooltip>
          <!-- ✅ BOTÓN PARA RECOLECCIÓN SEMANAL -->
          <v-tooltip bottom>
            <template v-slot:activator="{ on }">
              <v-btn
                icon
                v-on="on"
                small
                elevation="0"
                @click="
                  onUpdateCache({
                    WkrID: filter.WkrID,
                  })
                "
                :disabled="filter.WkrID === 0 || !filter.InitDate || !filter.EndDate"
              >
                <v-icon color="purple darken-4" x-small> mdi-timer-sand </v-icon>
              </v-btn>
            </template>
            <span>Recolectar información semanal</span>
          </v-tooltip>
          <!-- BOTÓN PARA VALIDAR FILAS -->
          <v-tooltip bottom>
            <template v-slot:activator="{ on }">
              <v-btn
                icon
                v-on="on"
                small
                elevation="0"
                @click="validateRows()"
                :disabled="filter.WkrID === 0 || !filter.InitDate || !filter.EndDate"
              >
                <v-icon color="red darken-4" x-small> mdi mdi-check-decagram </v-icon>
              </v-btn>
            </template>
            <span>Validar Consolidado</span>
          </v-tooltip>
          <!-- BOTÓN PARA VISUALIZAR DISTRIBUCION -->
          <v-tooltip bottom>
            <template v-slot:activator="{ on }">
              <v-btn
                icon
                v-on="on"
                small
                elevation="0"
                @click="ShowModalDistribution()"
                :disabled="filter.WkrID === 0 || !filter.InitDate || !filter.EndDate"
              >
                <v-icon color="red darken-4" x-small> mdi mdi-table-headers-eye </v-icon>
              </v-btn>
            </template>
            <span>Visualizar Distribucion</span>
          </v-tooltip>
          <!-- ✅ NUEVO BOTÓN PARA PREVISUALIZAR BANCO DE HORAS -->
          <v-tooltip bottom>
            <template v-slot:activator="{ on }">
              <v-btn
                icon
                v-on="on"
                small
                elevation="0"
                @click="showHourBankPreview()"
                :disabled="filter.IsWeekly == 1"
              >
                <v-icon color="blue-grey darken-2" x-small>mdi-bank-check</v-icon>
              </v-btn>
            </template>
            <span>Previsualizar Banco de Horas</span>
          </v-tooltip>
        </template>
        <template v-slot:filter>
          <v-container fluid class="filter-container">
            <v-card-text>
              <v-row dense class="filter-content">
                <!-- Primera fila: Campaña y Planilla -->
                <v-col cols="12" md="6" xl="3">
                  <div class="filter-group">
                    <v-icon class="field-icon" color="primary" size="20"
                      >mdi-briefcase</v-icon
                    >
                    <s-select-campaign-se
                      label="Campaña"
                      v-model="filter.CmpID"
                      clearable
                      outlined
                      dense
                      class="elevated-field"
                    />
                  </div>
                </v-col>

                <v-col cols="12" md="6" xl="3">
                  <div class="filter-group">
                    <v-icon class="field-icon" color="primary" size="20"
                      >mdi-clipboard-list</v-icon
                    >
                    <s-select-definition
                      :def="1060"
                      label="Planilla"
                      v-model="filter.TypePayroll"
                      clearable
                      outlined
                      dense
                      class="elevated-field"
                    />
                  </div>
                </v-col>

                <!-- Segunda fila: Área y Turno -->
                <v-col cols="12" md="6" xl="3">
                  <div class="filter-group">
                    <v-icon class="field-icon" color="primary" size="20"
                      >mdi-domain</v-icon
                    >
                    <s-select-area
                      label="Área"
                      v-model="filter.AreID"
                      outlined
                      dense
                      class="elevated-field"
                    />
                  </div>
                </v-col>

                <v-col cols="12" md="6" xl="3">
                  <div class="filter-group">
                    <v-icon class="field-icon" color="primary" size="20"
                      >mdi-clock-outline</v-icon
                    >
                    <s-select-definition
                      :def="1278"
                      label="Turno"
                      v-model="filter.TypeTurn"
                      clearable
                      outlined
                      dense
                      class="elevated-field"
                    />
                  </div>
                </v-col>

                <!-- Sección de fechas con navegación -->
                <v-col cols="6" sm="12" lg="6" xl="4">
                  <v-divider class="my-3"></v-divider>
                  <div class="date-section">
                    <h4 class="section-title">
                      <v-icon left color="primary">mdi-calendar-range</v-icon>
                      Rango de Fechas
                    </h4>
                    <div class="date-navigation">
                      <v-tooltip bottom>
                        <template v-slot:activator="{ on }">
                          <v-btn
                            icon
                            v-on="on"
                            color="primary"
                            class="nav-btn"
                            @click="skipWeek(-1)"
                          >
                            <v-icon color="orange darken-4" x-small>
                              mdi mdi-skip-backward</v-icon
                            >
                          </v-btn>
                        </template>
                        <span>Semana anterior</span>
                      </v-tooltip>
                      <div class="date-inputs">
                        <s-date
                          label="Fecha Inicio"
                          v-model="filter.InitDate"
                          outlined
                          dense
                          class="date-field"
                        />
                        <v-icon class="date-separator" color="grey"
                          >mdi-arrow-right</v-icon
                        >
                        <s-date
                          label="Fecha Fin"
                          v-model="filter.EndDate"
                          disabled
                          outlined
                          dense
                          class="date-field"
                        />
                      </div>
                      <v-tooltip bottom>
                        <template v-slot:activator="{ on }">
                          <v-btn
                            icon
                            v-on="on"
                            color="primary"
                            class="nav-btn"
                            @click="skipWeek(1)"
                          >
                            <v-icon color="orange darken-4" x-small>
                              mdi mdi-skip-forward</v-icon
                            >
                          </v-btn>
                        </template>
                        <span>Semana siguiente</span>
                      </v-tooltip>
                    </div>
                  </div>
                </v-col>

                <!-- Sección de trabajador -->
                <v-col cols="6" sm="12" lg="6" xl="5">
                  <v-divider class="my-3"></v-divider>
                  <div class="worker-section">
                    <h4 class="section-title">
                      <v-icon left color="primary">mdi-account</v-icon>
                      Información del Trabajador
                    </h4>
                    <!-- NUEVO: Contenedor para layout en una fila en md+ -->
                    <div class="worker-info-row">
                      <!-- Contenedor del input del trabajador -->
                      <div class="worker-input-container">
                        <div class="worker-input">
                          <v-icon class="field-icon" color="primary" size="20"
                            >mdi-card-account-details</v-icon
                          >
                          <s-toolbar-person
                            class="flex-grow-1"
                            noCamera
                            label="Trabajador (DNI)"
                            noEdit
                            v-model="filter.PrsDocumentNumber"
                            @returnPerson="returnPerson($event)"
                            outlined
                            dense
                          />
                          <v-btn
                            v-show="
                              filter.PrsDocumentNumber &&
                              filter.PrsDocumentNumber.length > 0
                            "
                            icon
                            color="error"
                            @click="clearPerson()"
                            class="clear-btn"
                            small
                          >
                            <v-icon small>mdi-close</v-icon>
                          </v-btn>
                        </div>
                      </div>
                      <!-- Contenedor del nombre completo -->
                      <div class="worker-name-container">
                        <div class="worker-name mt-3">
                          <v-icon class="field-icon" color="primary" size="20"
                            >mdi-account-circle</v-icon
                          >
                          <s-text
                            disabled
                            label="Nombre Completo"
                            v-model="NtpFullName"
                            outlined
                            dense
                            class="name-field"
                          />
                        </div>
                      </div>
                    </div>
                  </div>
                </v-col>

                <!-- Botones de acción -->
                <v-col cols="12" lg="3">
                  <div class="action-buttons">
                    <v-btn
                      color="success"
                      @click="Compense"
                      :loading="loading"
                      :disabled="
                        !filter.InitDate ||
                        !filter.EndDate ||
                        !item ||
                        Object.keys(item).length === 0
                      "
                      v-show="filter.IsWeekly != 1"
                      class="action-btn mb-2"
                      elevation="2"
                      small
                    >
                      <v-icon left small>mdi-timer-plus</v-icon>
                      Compensar
                    </v-btn>
                    <v-btn
                      color="warning"
                      @click="calculateHours"
                      :loading="loading"
                      :disabled="
                        !filter.InitDate ||
                        !filter.EndDate ||
                        !item ||
                        Object.keys(item).length === 0
                      "
                      class="action-btn"
                      elevation="2"
                      small
                    >
                      <v-icon left small>mdi-calculator-variant</v-icon>
                      Distribuir
                    </v-btn>
                    <v-btn class="action-btn" @click="showHolidayDialog = true">
                      Asignar feriado masivo
                    </v-btn>
                  </div>
                </v-col>
                <v-col cols="12" md="6" xl="3">
                  <div class="filter-group">
                    <v-checkbox
                      v-model="filter.SearchInconsistence"
                      label="Ver Inconsistencias"
                      class="mt-2"
                      color="primary"
                      @change="onDataRefresh()"
                    />
                  </div>
                </v-col>
              </v-row>
            </v-card-text>
          </v-container>
          <!-- check para marcar -->
        </template>
        <template v-slot:HoursWorked="{ row }">
          <span>
            {{ formatHourValue(row.HoursWorked) }}
          </span>
        </template>
        <template v-slot:HoursRequired="{ row }">
          <div v-if="isTimeColumn('HoursRequired')">
            <span :style="getColorToNumber(row.HoursRequired)">
              {{ formatHourValue(row.HoursRequired) }}</span
            >
          </div>
        </template>
        <template v-slot:HoursHoliday="{ row }">
          <span :style="getColorToNumber(row.HoursHoliday)">
            {{ formatHourValue(row.HoursHoliday) }}
          </span>
        </template>
        <template v-slot:HoursContingency="{ row }">
          <span :style="getColorToNumber(row.HoursContingency)">
            {{ formatHourValue(row.HoursContingency) }}
          </span>
        </template>
        <template v-slot:HoursBreak="{ row }">
          <span>
            {{ formatHourValue(row.HoursBreak) }}
          </span>
        </template>
        <template v-slot:H_NETA="{ row }">
          <span>
            {{ formatHourValue(row.H_NETA) }}
          </span>
        </template>
        <template v-slot:HLAB="{ row }">
          <div style="padding: 8px">
            <v-simple-table dense style="background: transparent">
              <tbody>
                <!-- ✅ LÓGICA PARA DÍA DE DESCANSO (SE MANTIENE) -->
                <tr v-if="!row.HLAB_SddHourBegin && !row.HLAB_SddHourEnd">
                  <td colspan="3" style="text-align: center; padding: 8px">
                    <v-chip color="indigo" text-color="white" small>
                      <v-icon left small>mdi-sleep</v-icon>
                      {{ row.StatusDay }}
                    </v-chip>
                  </td>
                  <td rowspan="1" style="text-align: center; padding: 4px"></td>
                </tr>

                <!-- ✅ LÓGICA PARA DÍA LABORABLE (MODIFICADA) -->
                <tr v-else>
                  <td style="text-align: center; padding: 4px">
                    <v-chip
                      :color="row.HoursHoliday > 0 ? 'orange darken-4' : 'blue darken-4'"
                      text-color="white"
                      x-small
                    >
                      <v-icon left x-small>
                        {{ row.HoursHoliday > 0 ? "mdi-beach" : "mdi-briefcase" }}
                      </v-icon>
                      {{ row.HoursHoliday > 0 ? "Feriado Laborable" : row.StatusDay }}
                    </v-chip>
                  </td>
                  <td style="text-align: center; padding: 4px">
                    <v-chip color="blue" text-color="white" x-small>
                      {{ formatDayHour(row.HLAB_SddHourBegin) }}
                    </v-chip>
                  </td>
                  <td style="text-align: center; padding: 4px">
                    <v-chip color="blue" text-color="white" x-small>
                      {{ formatDayHour(row.HLAB_SddHourEnd) }}
                    </v-chip>
                  </td>
                  <td
                    :rowspan="1 + (row.Details ? row.Details.length : 0)"
                    style="text-align: center; padding: 4px; vertical-align: middle"
                  >
                    <v-tooltip bottom>
                      <template v-slot:activator="{ on }">
                        <v-btn
                          icon
                          small
                          v-on="on"
                          @click="showMarking(row)"
                          :disabled="!row.Details || row.Details.length === 0"
                        >
                          <v-icon color="blue darken-4">mdi-eye</v-icon>
                        </v-btn>
                      </template>
                      <span>Ver detalle de marcaciones</span>
                    </v-tooltip>

                    <v-tooltip bottom>
                      <template v-slot:activator="{ on }">
                        <v-btn icon small v-on="on" @click="SyncDay(row)">
                          <v-icon color="yellow darken-4">mdi-sync</v-icon>
                        </v-btn>
                      </template>
                      <span>Recargar dia</span>
                    </v-tooltip>

                    <!-- este boton debe estar activo siempre y cuando la fila este compensada -->
                    <v-tooltip bottom>
                      <template v-slot:activator="{ on }">
                        <v-btn
                          icon
                          small
                          v-on="on"
                          @click="changeStatusPayd(row)"
                          :disabled="row.Compensate == 0"
                        >
                          <v-icon color="green darken-4">
                            {{
                              row.DayPaid == 0
                                ? "mdi mdi-cash-clock"
                                : "mdi mdi-folder-clock"
                            }}
                          </v-icon>
                        </v-btn>
                      </template>
                      <span>
                        {{ row.DayPaid == 0 ? "Marcar pago" : "Retirar pago" }}
                      </span>
                    </v-tooltip>
                    <!-- boton para marcacr dia como descanso -->
                    <v-tooltip bottom>
                      <template v-slot:activator="{ on }">
                        <v-btn icon small v-on="on" @click="changeStatusRest(row)">
                          <v-icon color="purple darken-4">
                            {{
                              row.IsRestDay == 1 ? "mdi mdi-sleep-off" : "mdi mdi-sleep"
                            }}
                          </v-icon>
                        </v-btn>
                      </template>
                      <span>
                        {{ row.IsRestDay == 1 ? "Marcar laborable" : "Marcar descanso" }}
                      </span>
                    </v-tooltip>
                  </td>
                </tr>

                <!-- ✅ NUEVO: BUCLE PARA MOSTRAR LAS MARCACIONES REALES -->
                <template v-if="row.Details && row.Details.length > 0">
                  <tr
                    v-for="(detail, idx) in row.Details"
                    :key="detail.CacheDetailID ? detail.CacheDetailID + '-' + idx : idx"
                  >
                    <td style="text-align: center; padding: 4px">
                      <!-- El chip de estado SÍ lleva color -->
                      <v-chip
                        :color="
                          getMarkingColor(
                            detail.Reconsidered == 1 ? 'RECONSIDER' : detail.DetailType
                          )
                        "
                        text-color="white"
                        x-small
                      >
                        <v-icon left x-small>{{
                          getMarkingIcon(
                            detail.Reconsidered == 1 ? "RECONSIDER" : detail.DetailType
                          )
                        }}</v-icon>
                        {{
                          detail.Reconsidered == 1 ? "Reconsideración" : detail.DetailType
                        }}
                      </v-chip>
                    </td>
                    <td style="text-align: center; padding: 4px">
                      <!-- Chips de hora - Si es reconsideración, mostrar ambos -->
                      <template v-if="detail.Reconsidered == 1">
                        <!-- Badge anterior tachado -->
                        <v-chip
                          :color="detail.BeginStatus == 'IE' ? 'red' : 'gray'"
                          :text-color="detail.BeginStatus == 'IE' ? 'white' : 'black'"
                          x-small
                          style="
                            text-decoration: line-through red;
                            margin-right: 4px;
                            opacity: 0.8;
                          "
                        >
                          {{
                            detail.BeginDateTime
                              ? formatDayHour(detail.BeginDateTime)
                              : "---"
                          }}
                        </v-chip>
                        <!-- Badge nuevo (sin tooltip en reconsideración) -->
                        <v-chip
                          :color="detail.BeginStatus == 'IE' ? 'red' : 'gray'"
                          :text-color="detail.BeginStatus == 'IE' ? 'white' : 'black'"
                          x-small
                        >
                          {{
                            detail.NewBeginDateTime
                              ? formatDayHour(detail.NewBeginDateTime)
                              : "---"
                          }}
                        </v-chip>
                      </template>
                      <!-- Si no es reconsideración, mostrar normal -->
                      <template v-else>
                        <v-tooltip bottom>
                          <template v-slot:activator="{ on, attrs }">
                            <v-chip
                              v-bind="attrs"
                              v-on="on"
                              :color="
                                getChangeChipColor(
                                  detail.BeginStatus,
                                  row.HLAB_SddHourBegin,
                                  detail.BeginDateTime
                                )
                              "
                              :text-color="
                                getChangeChipTextColor(
                                  detail.BeginStatus,
                                  row.HLAB_SddHourBegin,
                                  detail.BeginDateTime
                                )
                              "
                              x-small
                            >
                              {{
                                detail.BeginDateTime
                                  ? formatDayHour(detail.BeginDateTime)
                                  : "---"
                              }}
                            </v-chip>
                          </template>
                          <span>
                            {{
                              diffInMinutesDisplay(
                                detail.BeginStatus,
                                row.HLAB_SddHourBegin,
                                detail.BeginDateTime
                              )
                            }}
                          </span>
                        </v-tooltip>
                      </template>
                    </td>
                    <td style="text-align: center; padding: 4px">
                      <!-- Chips de hora fin - Si es reconsideración, mostrar ambos -->
                      <template v-if="detail.Reconsidered == 1">
                        <!-- Badge anterior tachado -->
                        <v-chip
                          :color="detail.EndStatus == 'IS' ? 'red' : 'gray'"
                          :text-color="detail.EndStatus == 'IS' ? 'white' : 'black'"
                          x-small
                          style="
                            text-decoration: line-through red;
                            margin-right: 4px;
                            opacity: 0.8;
                          "
                        >
                          {{
                            detail.EndDateTime ? formatDayHour(detail.EndDateTime) : "---"
                          }}
                        </v-chip>
                        <!-- Badge nuevo (sin tooltip en reconsideración) -->
                        <v-chip
                          :color="detail.EndStatus == 'IS' ? 'red' : 'gray'"
                          :text-color="detail.EndStatus == 'IS' ? 'white' : 'black'"
                          x-small
                        >
                          {{
                            detail.NewEndDateTime
                              ? formatDayHour(detail.NewEndDateTime)
                              : "---"
                          }}
                        </v-chip>
                      </template>
                      <!-- Si no es reconsideración, mostrar normal -->
                      <template v-else>
                        <v-tooltip bottom>
                          <template v-slot:activator="{ on, attrs }">
                            <v-chip
                              v-bind="attrs"
                              v-on="on"
                              :color="detail.EndStatus == 'IS' ? 'red' : 'gray'"
                              :text-color="
                                getChangeChipTextColor(
                                  detail.EndStatus,
                                  row.HLAB_SddHourEnd,
                                  detail.EndDateTime
                                )
                              "
                              x-small
                            >
                              {{
                                detail.EndDateTime
                                  ? formatDayHour(detail.EndDateTime)
                                  : "---"
                              }}
                            </v-chip>
                          </template>
                          <span>
                            {{
                              diffInMinutesDisplay(
                                detail.EndStatus,
                                row.HLAB_SddHourEnd,
                                detail.EndDateTime
                              )
                            }}
                          </span>
                        </v-tooltip>
                      </template>
                    </td>
                  </tr>
                </template>
                <!-- Mensaje si no hay marcaciones -->
                <tr v-else>
                  <td colspan="3" style="text-align: center; padding: 4px">
                    <v-chip color="red" text-color="white" x-small>
                      <v-icon left x-small>mdi-alert-circle</v-icon>
                      Sin Marcaciones Registradas
                    </v-chip>
                  </td>
                </tr>
              </tbody>
            </v-simple-table>
          </div>
        </template>
        <template v-slot:additional="{ row }">
          <span :style="getColorToNumber(calculateAdditional(row))">
            {{ formatHourValue(calculateAdditional(row)) }}
          </span>
        </template>
        <template v-slot:HoursExtra="{ row }">
          <span :style="row.HoursExtra">
            {{ formatHourValue(row.HoursExtra) }}
          </span>
        </template>
        <template v-slot:HoursExtra25="{ row }">
          <span :style="row.HoursExtra25">
            {{ formatHourValue(row.HoursExtra25) }}
          </span>
        </template>
        <template v-slot:HoursExtra35="{ row }">
          <span :style="row.HoursExtra35">
            {{ formatHourValue(row.HoursExtra35) }}
          </span>
        </template>
        <template v-slot:HoursExtraNight35="{ row }">
          <span :style="row.HoursExtraNight35">
            {{ formatHourValue(row.HoursExtraNight35) }}
          </span>
        </template>
        <template v-slot:HoursExtraDouble="{ row }">
          <span :style="row.HoursExtraDouble">
            {{ formatHourValue(row.HoursExtraDouble) }}
          </span>
        </template>
        <template v-slot:HoursExtraNightDouble="{ row }">
          <span :style="row.HoursExtraNightDouble">
            {{ formatHourValue(row.HoursExtraNightDouble) }}
          </span>
        </template>
        <template v-slot:HoursExtraNight25="{ row }">
          <span :style="row.HoursExtraNight25">
            {{ formatHourValue(row.HoursExtraNight25) }}
          </span>
        </template>
        <template v-slot:HoursNight="{ row }">
          <span :style="row.HoursNight">
            {{ formatHourValue(row.HoursNight) }}
          </span>
        </template>
        <template v-slot:body.append="{ headers }">
          <tr>
            <td
              v-for="header in headers"
              :key="header.value"
              style="font-weight: bold; text-align: center"
            >
              <template v-if="header.value === 'HoursRequired'">
                <span :style="getColorToNumber(totalRequired)">
                  {{ formatHourValue(totalRequired.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'HoursWorked'">
                <span :style="getColorToNumber(totalHoursWorked)">
                  {{ formatHourValue(totalHoursWorked.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'H_NETA'">
                <span :style="getColorToNumber(totalNeto)">
                  {{ formatHourValue(totalNeto.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'HoursBreak'">
                <span :style="getColorToNumber(totalRef)">
                  {{ formatHourValue(totalRef.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'additional'">
                <span :style="getColorToNumber(totalAdditional)">
                  {{ formatHourValue(totalAdditional.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'HoursHoliday'">
                <span :style="getColorToNumber(totalHoursHoliday)">
                  {{ formatHourValue(totalHoursHoliday.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'HoursExtra'">
                <span :style="getColorToNumber(totalHoursExtra)">
                  {{ formatHourValue(totalHoursExtra.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'HoursExtra25'">
                <span :style="getColorToNumber(totalHoursExtra25)">
                  {{ formatHourValue(totalHoursExtra25.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'HoursExtra35'">
                <span :style="getColorToNumber(totalHoursExtra35)">
                  {{ formatHourValue(totalHoursExtra35.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'HoursExtraDouble'">
                <span :style="getColorToNumber(totalHoursExtraDouble)">
                  {{ formatHourValue(totalHoursExtraDouble.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'HoursNight'">
                <span :style="getColorToNumber(totalHoursNight)">
                  {{ formatHourValue(totalHoursNight.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'HoursExtraNight25'">
                <span :style="getColorToNumber(totalHoursNight25)">
                  {{ formatHourValue(totalHoursNight25.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'HoursExtraNight35'">
                <span :style="getColorToNumber(totalHoursNight35)">
                  {{ formatHourValue(totalHoursNight35.toFixed(2)) }}
                </span>
              </template>
              <template v-if="header.value === 'HoursExtraNightDouble'">
                <span :style="getColorToNumber(totalHoursNightDouble)">
                  {{ formatHourValue(totalHoursNightDouble.toFixed(2)) }}
                </span>
              </template>
              <template v-else> &nbsp; </template>
            </td>
          </tr>
        </template>
      </s-crud>

      <schedule-detail-modal
        v-model="dialogScheduleDetailModal"
        :schedule-data="scheduleDetailData"
        :dialog-name="scheduleDetailDialogName"
        @saved="onScheduleDetailSaved"
        @close="dialogScheduleDetailModal = false"
      />
      <markings-by-date-modal
        v-model="dialogMarking"
        :markings="MarkingsByDate"
        :headers="Markingheaders"
        :schedule-date="item?.ScheduleDate"
        :status-options="statusOptions"
        @open-reconsideration="openReconsiderationModal"
        @save="onSaveMarkings"
      />
      <reconsideration-modal
        v-if="showReconsiderationModal"
        :detail="selectedMarkingDetail"
        :history="reconsiderationHistory"
        :visible.sync="showReconsiderationModal"
        @refresh="onSaveMarkings"
        @close="showReconsiderationModal = false"
      />
      <ErrorDialog
        v-model="showErrorDialog"
        :items="errorItems"
        :title="getErrorDialogTitle()"
        :message="getErrorDialogMessage()"
        @close="showErrorDialog = false"
      />
      <Loader v-if="loading" />

      <!-- ✅ NUEVO MODAL PARA LA PREVISUALIZACIÓN DEL BANCO DE HORAS -->
      <v-dialog v-model="showPreviewDialog" max-width="900px" persistent>
        <v-card>
          <v-card-title class="headline blue-grey darken-4 white--text">
            <v-icon dark left>mdi-bank-check</v-icon>
            Previsualización de Banco de Horas
          </v-card-title>
          <v-card-text class="pa-4">
            <div v-if="previewLoading" class="text-center pa-8">
              <v-progress-circular indeterminate color="primary"></v-progress-circular>
              <p class="mt-4">Calculando previsualización...</p>
            </div>
            <div v-else-if="previewData">
              <!-- Resumen del Trabajador y Período -->
              <v-row>
                <v-col cols="12" md="7">
                  <h3 class="mb-2">
                    Trabajador: <strong>{{ previewData.WkrName }}</strong>
                  </h3>
                  <p class="mb-0">
                    DNI: <strong>{{ previewData.PrsDocumentNumber }}</strong>
                  </p>
                </v-col>
                <v-col cols="12" md="5" class="text-md-right">
                  <p class="mb-0">
                    <!-- Período a procesar: -->
                    <strong>{{ previewData.Period }}</strong>
                  </p>
                </v-col>
              </v-row>
              <v-divider class="my-3"></v-divider>

              <!-- Tabla de Resumen de Saldos -->
              <v-row>
                <v-col cols="12" md="8">
                  <h4 class="mb-2">Detalle de Movimientos a Registrar</h4>
                  <v-data-table
                    :headers="previewDetailHeaders"
                    :items="previewData.Details"
                    dense
                    hide-default-footer
                    class="elevation-1"
                  >
                    <template v-slot:item.TransactionDate="{ item }">
                      {{ $moment(item.TransactionDate).format("DD/MM/YYYY") }}
                    </template>
                    <template v-slot:item.HoursBalance="{ item }">
                      <span :style="getColorToNumber(item.HoursBalance)">
                        {{ formatHourValue(item.HoursBalance) }}
                      </span>
                    </template>
                    <template v-slot:item.Concept="{ item }">
                      <div class="d-flex align-center" style="gap: 8px; min-width: 0">
                        <v-icon
                          small
                          :color="
                            item.TransactionTypeAbr == 'Pagado'
                              ? 'green darken-2'
                              : 'blue darken-2'
                          "
                        >
                          {{
                            item.TransactionTypeAbr == "Pagado"
                              ? "mdi-cash-clock"
                              : "mdi-clock-plus-outline"
                          }}
                        </v-icon>
                        <div style="overflow: hidden">
                          <div
                            class="text-subtitle-2 font-weight-medium"
                            style="
                              white-space: nowrap;
                              overflow: hidden;
                              text-overflow: ellipsis;
                            "
                          >
                            {{ item.Concepto }}
                          </div>
                          <div
                            class="text-caption text-secondary"
                            style="margin-top: 2px"
                          >
                            {{ item.TransactionTypeAbr }}
                          </div>
                        </div>
                      </div>
                    </template>
                    <template v-slot:item.HoursRequired="{ item }">
                      <span :style="getColorToNumber(-5)">
                        {{ formatHourValue(item.HoursRequired) }}
                      </span>
                    </template>
                    <template v-slot:item.HoursHoliday="{ item }">
                      <span :style="getColorToNumber(item.HoursHoliday)">
                        {{ formatHourValue(item.HoursHoliday) }}
                      </span>
                    </template>
                    <template v-slot:item.Horas="{ item }">
                      <span :style="getColorToNumber(item.Horas)">
                        {{ formatHourValue(item.Horas) }}
                      </span>
                    </template>
                  </v-data-table>
                </v-col>
                <v-col cols="12" md="4">
                  <h4 class="mb-2">Proyección de Saldo</h4>
                  <v-simple-table dense class="elevation-1 m-2">
                    <template v-slot:default>
                      <tbody>
                        <tr>
                          <td>Saldo Anterior en Banco</td>
                          <td class="text-right font-weight-bold">
                            {{ formatHourValue(previewData.BalanceAnterior) }}
                          </td>
                        </tr>
                        <tr
                          :class="
                            previewData.TotalSemana >= 0
                              ? 'green--text text--darken-2'
                              : 'red--text text--darken-2'
                          "
                        >
                          <td class="font-weight-medium">Total a Mover esta Semana</td>
                          <td
                            class="text-right font-weight-bold"
                            :style="getColorToNumber(previewData.TotalSemana)"
                          >
                            {{ formatHourValue(previewData.TotalSemana) }}
                          </td>
                        </tr>
                        <tr class="blue-grey lighten-4">
                          <td class="font-weight-bold text-h6">Nuevo Saldo Proyectado</td>
                          <td
                            class="text-right font-weight-bold text-h6"
                            :style="getColorToNumber(previewData.NuevoSaldoProyectado)"
                          >
                            {{ formatHourValue(previewData.NuevoSaldoProyectado) }}
                          </td>
                        </tr>
                      </tbody>
                    </template>
                  </v-simple-table>
                </v-col>
              </v-row>
            </div>
            <div v-else class="text-center pa-8">
              <p>
                No se pudo generar la previsualización o no hay movimientos para este
                período.
              </p>
            </div>
          </v-card-text>
          <v-card-actions>
            <v-spacer></v-spacer>
            <v-btn color="blue darken-1" text @click="showPreviewDialog = false">
              Cerrar
            </v-btn>
          </v-card-actions>
        </v-card>
      </v-dialog>

      <v-dialog v-model="showHolidayDialog" max-width="1200" persistent>
        <v-card elevation="12" class="rounded-xl">
          <v-card-title class="d-flex justify-center align-center">
            <HolidayMassive
              @show-error-items="showErrorItems"
              @close="showHolidayDialog = false"
            />
          </v-card-title>
          <v-card-actions class="d-flex justify-end">
            <v-btn color="primary" @click="showHolidayDialog = false" class="rounded-lg">
              Cerrar
            </v-btn>
          </v-card-actions>
        </v-card>
      </v-dialog>
    </v-card>
  </div>
</template>
<script>
import _sMarkingService from "@/services/HumanResource/HmnMarkingService";
import _sHmnHoursWorkedService from "@/services/HumanResource/HmnHoursWorkedService.js";
import sToolbarPerson from "@/components/Utils/Person/sToolbarPerson";
import _WorkService from "@/services/HumanResource/WorkerService";
import _sDefinition from "@/services/General/DefinitionService.js";
import ScheduleDetailModal from "@/components/HumanResource/ScheduleDetailModal.vue";
import MarkingsByDateModal from "@/components/HumanResource/MarkingsByDateModal.vue";
import InlineHoursEditor from "@/components/HumanResource/InlineHoursEditor.vue";
import InlineScheduleEditor from "@/components/HumanResource/InlineScheduleEditor.vue";
import WeeklyScheduleModal from "@/components/HumanResource/WeeklyScheduleModal.vue";
import sSelectWorker from "../../../components/Utils/Worker/sSelectWorker.vue";
import GenericService from "@/services/General/GenericService";
import ReconsiderationModal from "@/components/HumanResource/ReconsiderationModal.vue";
import ErrorDialog from "@/components/HumanResource/ErrorDialog.vue";
import Loader from "@/components/Layout/Loader.vue";
import HolidayMassive from "@/views/HumanResource/Compensation/HolidayMassive.vue";

export default {
  components: {
    sToolbarPerson,
    ScheduleDetailModal,
    MarkingsByDateModal,
    InlineHoursEditor,
    InlineScheduleEditor,
    WeeklyScheduleModal,
    sSelectWorker,
    sToolbarPerson,
    ReconsiderationModal,
    ErrorDialog,
    Loader,
    HolidayMassive,
  },
  data() {
    return {
      filter: {
        CmpID: null,
        TypePayroll: 0,
        AreID: null,
        TypeTurn: 0,
        WkrID: 0,
        InitDate: null,
        EndDate: null,
        IsWeekly: 1,
        SearchInconsistence: false,
      },
      dialogName: "",
      filterScheduleDetail: {
        SdwID: 0,
        WkrID: 0,
      },
      scheduleDetailData: {
        SdwID: 0,
        WkrID: 0,
      },
      scheduleDetailDialogName: "",
      configHoursWorked: {
        service: _sHmnHoursWorkedService,
        model: {
          CacheID: "ID",
          ScheduleDate: "date",
          WkrName: "string",
          JobTitle: "string",
          WkrAreaName: "string",
          SdwID: "number",
          HLAB: "",
          HREF: "",
          HREF_SddHourBegin: "",
          HREF_SddHourEnd: "",
          HoursRequired: "",
          HoursHoliday: "",
          HoursBreak: "number",
          HoursWorked: "number",
          HoursExtra25: "number",
        },
        headers: [
          { text: "Fecha", value: "ScheduleDate", align: "center" },
          { text: "Trabajador", value: "WkrName", align: "center" },
          { text: "DNI", value: "PrsDocumentNumber", align: "center" },

          { text: "Area", value: "AreName", align: "center" },
          { text: "Horarios", value: "HLAB", align: "center" },
          //{ text: "# Marcaciones", value: "CountM", align: "center" },
          { text: "Horas BRUTAS", value: "HoursWorked", align: "center" },
          { text: "Horas Refrig.", value: "HoursBreak", align: "center" },
          { text: "Horas NETAS", value: "H_NETA", align: "center" },
          { text: "+/-", value: "additional", align: "center" },
          { text: "Feriado/Descanso", value: "HoursHoliday", align: "center" },
          //{ text: "Contingencia", value: "HoursContingency", align: "center" },
          { text: "Horas Ordinarias", value: "HoursRequired", align: "center" },
          { text: "Horas 25%", value: "HoursExtra25", align: "center" },
          { text: "Horas 35%", value: "HoursExtra35", align: "center" },
          { text: "Horas dobles", value: "HoursExtraDouble", align: "center" },
          {
            text: "Horas Noct. 25%",
            value: "HoursExtraNight25",
            align: "center",
          },
          {
            text: "Horas Noct. 35%",
            value: "HoursExtraNight35",
            align: "center",
          },
          {
            text: "Horas Noct. dobles",
            value: "HoursExtraNightDouble",
            align: "center",
          },
          { text: "Horas Nocturnas", value: "HoursNight", align: "center" },
          { text: "Total Horas Extra", value: "HoursExtra", align: "center" },
          // ✅ OPCIONAL: Agregar columna de estado
          { text: "Estado", value: "StatusGeneral", align: "center" },
        ],
        headersExcel: [
          { text: "Fecha", value: "ScheduleDate", type: "date" },
          { text: "DNI", value: "PrsDocumentNumber", type: "string" },
          { text: "Nombre", value: "WkrName", type: "string" },
          { text: "Area", value: "AreName", type: "string" },
          { text: "Horas_Trab", value: "HoursRequired", type: "decimal" },
          { text: "Horas_Extras", value: "HoursExtra", type: "decimal" },
          { text: "H_Extras25", value: "HoursExtra25", type: "decimal" },
          { text: "H_Extras35", value: "HoursExtra35", type: "decimal" },
          { text: "HExtras_Dobles", value: "HoursExtraDouble", type: "decimal" },
          { text: "HTrab_Noct", value: "HoursNight", type: "decimal" },
          { text: "HExtras_Noct25", value: "HoursExtraNight25", type: "decimal" },
          { text: "HExtras_Noct35", value: "HoursExtraNight35", type: "decimal" },
          // { text: "Descanso_Feriado", value: "Descanso_Feriado" },
          // { text: "Tipo_Suspension", value: "Tipo_Suspension" },
          // { text: "H_Permiso", value: "H_Permiso" },
        ],
        loadingText: "Cargando datos...",
      },
      Markingheaders: [
        { text: "Documento", value: "PrsDocumentNumber" },
        { text: "Trabajador", value: "NtpFullName" },
        { text: "Area", value: "AreName" },
        { text: "Hora Marcacion", value: "MrkMarking" },
        { text: "Estado Marcacion", value: "StatusMarkingName" },
        { text: "Estado", value: "MrkStatusMarking" },
      ],
      NtpFullName: "",
      PrsDocumentNumber: "",
      NtpID: 0,
      PrsID: 0,
      WkrID: 0,
      selected: [],
      item: null,
      items: [],
      headers: [],
      loading: false,
      debounceTimer: null,
      textSearch: "",
      opcionesMarcado: [],
      MarkingsByDate: [],
      dialogScheduleDetailModal: false,
      dialogMarking: false,
      statusOptions: [],
      paramsDef: {
        defID: 1527,
        dgrID: 0,
        requestID: this.$fun.getUserID(),
      },
      massUpdateHours: 8.0,
      dialogMassUpdate: false,
      loadingMassUpdate: false,
      showTimeFormat: false, //false decimal / true  formato hora
      timeColumns: [
        "HoursRequired",
        "HoursWorked",
        "HoursBreak",
        "H_NETA",
        "additional",
        "HoursHoliday",
        "HoursExtra",
        "HoursExtra25",
        "HoursExtra35",
        "HoursExtraDouble",
        "HoursNight",
        "HoursExtraNight25",
        "HoursExtraNight35",
        "HoursNightDouble",
      ],
      showReconsiderationModal: false,
      selectedMarkingDetail: null,
      reconsiderationHistory: [],
      showErrorDialog: false,
      errorItems: [],
      errorHeaders: [
        { text: "DNI", value: "DNI" },
        { text: "Trabajador", value: "Trabajador" },
        { text: "Fecha", value: "Dia" },
        { text: "Error", value: "Error", html: true },
      ],
      titleErrorDialog: "Errores de Marcación",
      messageErrorDialog: "Se encontraron errores en las marcaciones del trabajador.",
      showHolidayDialog: false,
      showPreviewDialog: false,
      previewData: null,
      previewLoading: false,
      previewDetailHeaders: [
        { text: "Fecha", value: "TransactionDate", align: "center", sortable: false },
        { text: "Concepto", value: "Concept", align: "center", sortable: false },
        {
          text: "Horas Trabajadas",
          value: "HoursBalance",
          align: "center",
          sortable: false,
        },
        {
          text: "Horas Ordinarias",
          value: "HoursRequired",
          align: "center",
          sortable: false,
        },
        {
          text: "Horas Feriado",
          value: "HoursHoliday",
          align: "center",
          sortable: false,
        },
        { text: "Dif. Horas", value: "Horas", align: "center", sortable: false },
      ],
    };
  },
  async created() {
    const [statusMarking] = await Promise.all([
      _sDefinition.definitiongroup(
        this.paramsDef.defID,
        this.paramsDef.dgrID,
        this.paramsDef.requestID
      ),
    ]);
    this.statusOptions = statusMarking.data.filter(
      (item) => item.DedAbbreviation === "E" || item.DedAbbreviation === "S"
    );
  },
  computed: {
    totalRequired() {
      return this.items.reduce((sum, item) => sum + (item.HoursRequired || 0), 0);
    },
    totalAdditional() {
      return this.items.reduce((sum, item) => sum + this.calculateAdditional(item), 0);
    },
    totalHoursHoliday() {
      return this.items.reduce((sum, item) => sum + (item.HoursHoliday || 0), 0);
    },
    totalRef() {
      return -this.items.reduce((sum, item) => sum + (item.HoursBreak || 0), 0);
    },
    totalNeto() {
      return this.items.reduce((sum, item) => sum + (this.NetHours(item) || 0), 0);
    },
    totalHoursWorked() {
      return this.items.reduce((sum, item) => sum + (item.HoursWorked || 0), 0);
    },
    totalHoursExtra() {
      return this.items.reduce((sum, item) => sum + (item.HoursExtra || 0), 0);
    },
    totalHoursExtra25() {
      return this.items.reduce((sum, item) => sum + (item.HoursExtra25 || 0), 0);
    },
    totalHoursExtra35() {
      return this.items.reduce((sum, item) => sum + (item.HoursExtra35 || 0), 0);
    },
    totalHoursExtraDouble() {
      return this.items.reduce((sum, item) => sum + (item.HoursExtraDouble || 0), 0);
    },
    totalHoursNight() {
      return this.items.reduce((sum, item) => sum + (item.HoursNight || 0), 0);
    },
    totalHoursNight25() {
      return this.items.reduce((sum, item) => sum + (item.HoursExtraNight25 || 0), 0);
    },
    totalHoursNight35() {
      return this.items.reduce((sum, item) => sum + (item.HoursExtraNight35 || 0), 0);
    },
    totalHoursNightDouble() {
      return this.items.reduce((sum, item) => sum + (item.HoursExtraNightDouble || 0), 0);
    },
  },
  watch: {
    "filter.InitDate"(newVal) {
      if (newVal) {
        let selected = this.$moment(newVal, this.$const.FormatDateDB);
        let dayOfWeek = selected.day();
        let monday = selected
          .clone()
          .subtract(dayOfWeek === 0 ? 6 : dayOfWeek - 1, "days");
        let sunday = monday.clone().add(6, "days");

        this.filter.InitDate = monday.format(this.$const.FormatDateDB);
        this.filter.EndDate = sunday.format(this.$const.FormatDateDB);

        this.dateKey++;
      }
    },
  },
  methods: {
    formatDataForExcel(headers, data) {
      const normalizeHeader = (text) => {
        return text
          .normalize("NFD")
          .replace(/[\u0300-\u036f]/g, "")
          .replace(/\s+/g, "_")
          .replace(/[^\w]/g, "")
          .toUpperCase();
      };

      const stripHtml = (html) => {
        if (!html) return "";
        if (typeof html === "string") {
          const tmp = document.createElement("DIV");
          tmp.innerHTML = html;
          return tmp.textContent || tmp.innerText || "";
        }
        return html;
      };

      return data.map((row) => {
        let formattedRow = {};
        headers.forEach((h) => {
          const cleanKey = normalizeHeader(h.text);
          if (h.html) {
            formattedRow[cleanKey] = stripHtml(row[h.value]);
          } else {
            formattedRow[cleanKey] = row[h.value];
          }
        });
        return formattedRow;
      });
    },
    async reportExcel() {
      if (!this.filter.InitDate || !this.filter.EndDate) {
        this.$fun.alert("Debe seleccionar un rango de fechas", "warning");
        return;
      }

      try {
        await _sHmnHoursWorkedService
          .exportToExcel(this.filter, this.$fun.getUserID())
          .then((res) => {
            if (res.status !== 200) {
              throw new Error("Error al exportar a Excel");
            }

            if (this.showTimeFormat == true) {
              this.configHoursWorked.headersExcel = this.configHoursWorked.headersExcel.map(
                (header) => {
                  if (this.timeColumns.includes(header.value)) {
                    return { ...header, type: "time" };
                  }
                  return header;
                }
              );
            } else {
              this.configHoursWorked.headersExcel = this.configHoursWorked.headersExcel.map(
                (header) => {
                  if (this.timeColumns.includes(header.value)) {
                    return { ...header, type: "decimal" };
                  }
                  return header;
                }
              );
            }

            const payload = {
              Data: res.data,
              Headers: this.configHoursWorked.headersExcel,
            };
            GenericService.getConvertExcelWithTypes(payload, this.$fun.getUserID()).then(
              (resp) => {
                this.$fun.downloadFileSH(
                  resp.data,
                  this.$const.TypeFile.EXCEL,
                  `consolidated_marking_${this.filter.InitDate}_to_${this.filter.EndDate}`
                );
              }
            );
          });
      } catch (error) {
        this.$fun.alert("Error al exportar a Excel " + error.message, "error");
      }
    },
    async returnPerson(person) {
      this.loading = true;
      try {
        if (!person || !person.PrsID) {
          this.$fun.alert("Debe seleccionar un trabajador", "warning");
          return;
        }
        this.filter.PrsID = person.PrsID;
        this.filter.PrsDocumentNumber = person.PrsDocumentNumber;
        this.filter.WkrID = person.WkrID;
        this.NtpFullName = person.NtpFullName;
        this.PrsDocumentNumber = person.PrsDocumentNumber;
        this.NtpID = person.NtpID;
        this.PrsID = person.PrsID;

        try {
          const detailResponse = await _WorkService.DetailByNtpID(
            person.NtpID,
            this.$fun.getUserID()
          );
          this.filter.WkrID = detailResponse.data.WkrID || 0;
          this.filter.IsWeekly = detailResponse.data.IsWeekly;
        } catch (error) {
          this.$fun.alert("Error al cargar los datos del trabajador", "error");
        }

        if (this.$refs.SCache && this.$refs.SCache.refresh) {
          this.$refs.SCache.refresh();
        }
      } catch (error) {
        this.$fun.alert("Error al procesar la persona", "error");
      }
      this.loading = false;
    },
    clearPerson() {
      this.filter.PrsID = 0;
      this.filter.PrsDocumentNumber = "";
      this.filter.WkrID = 0;
      this.NtpFullName = "";
      this.PrsDocumentNumber = "";

      if (this.$refs.SCache && this.$refs.SCache.refresh) {
        this.$refs.SCache.refresh();
      }
    },
    async openScheduleDetailModal() {
      if (!this.item || Object.keys(this.item).length === 0) {
        this.$fun.alert("Debe seleccionar un registro", "warning");
        return;
      }

      this.scheduleDetailData = {
        SdwID: this.item.SdwID || 0,
        WkrID: this.item.WkrID || 0,
      };

      this.scheduleDetailDialogName = `Editar Horarios: ${this.item.WkrName}`;

      this.dialogScheduleDetailModal = true;
    },
    onScheduleDetailSaved() {
      this.dialogScheduleDetailModal = false;
      this.$refs.SCache.refresh();
    },
    async openScheduleDetail() {
      if (!this.item || Object.keys(this.item).length === 0) {
        this.$fun.alert("Debe seleccionar un registro", "warning");
        return;
      }

      const selectedDate = this.$moment(this.item.ScheduleDate);
      const dayOfWeek = selectedDate.day();
      const mondayOffset = dayOfWeek === 0 ? 6 : dayOfWeek - 1;
      const monday = selectedDate.clone().subtract(mondayOffset, "days");
      const sunday = monday.clone().add(6, "days");

      const weekStartDate = monday.format(this.$const.FormatDateDB);
      const weekEndDate = sunday.format(this.$const.FormatDateDB);

      this.filter.InitDate = weekStartDate;
      this.filter.EndDate = weekEndDate;

      await this.$nextTick();

      this.dialogScheduleDetail = true;
    },
    getMarkingIcon(detailType) {
      const cleanStatus = detailType ? detailType.trim() : "";
      const iconMap = {
        LABOR: "mdi-account-hard-hat",
        REFRIGERIO: "mdi-coffee",
        RECONSIDER: "mdi mdi-update",
      };
      return iconMap[cleanStatus] || "mdi-clock-outline";
    },
    getMarkingColor(estado) {
      switch (estado) {
        case "LABOR":
          return "green";
        case "REFRIGERIO":
          return "orange";
        case "RECONSIDER":
          return "#2436DB";
        default:
          return "grey";
      }
    },
    onDataRefresh(data) {
      data.forEach((item) => {
        if (item.Details && typeof item.Details === "string") {
          try {
            item.Details = JSON.parse(item.Details).map((detail) => ({
              ...detail,
              BeginDateTime: detail.BeginDateTime,
              EndDateTime: detail.EndDateTime,
              ValidationStatus: item.StatusGeneral == "Validado" ? 2 : 0,
            }));
          } catch (e) {
            item.Details = [];
            this.$fun.alert("Error al procesar los detalles de marcaciones", "error");
          }
        } else if (!item.Details) {
          item.Details = [];
        }
      });
      this.items = data;
    },
    calculateAdditional(item) {
      const difference =
        (item.H_NETA == 0 && item.HoursHoliday > 0 && item.Compensate == 1
          ? item.HoursHoliday
          : item.H_NETA) - item.HoursRequired;
      const roundedDifference = parseFloat(difference.toFixed(2));
      return roundedDifference;
    },
    getColorToNumber(value) {
      if (value > 0) return "color: #388e3c; font-weight: bold;";
      if (value < 0) return "color: #d32f2f; font-weight: bold;";
      return "color: #1976d2; font-weight: bold;";
    },
    NetHours(item) {
      if (item && typeof item.H_NETA !== "undefined") {
        return parseFloat(item.H_NETA);
      }
      if (item && item.HoursWorked && item.HoursBreak) {
        return parseFloat(item.HoursWorked - item.HoursBreak);
      }
      return 0;
    },
    async onSaveMarkings() {
      if (this.dialogMarking && this.item) {
        this.dialogMarking = false;
      }
      this.$refs.SCache.refresh();
    },
    onUpdateCache({ WkrID }) {
      this.$fun
        .alert(
          "Al actualizar los datos del trabajador, se reiniciarán los detalles y las reconsideraciones se perderán. ¿Está seguro de seguir?",
          "question"
        )
        .then(async (resp) => {
          if (!resp.value) return;
          this.loading = true;
          _sHmnHoursWorkedService
            .updateCache(
              WkrID,
              this.filter.InitDate,
              this.filter.EndDate,
              this.$fun.getUserID()
            )
            .finally(() => {
              this.loading = false;
              this.$refs.SCache.refresh();
              this.$fun.alert("Consolidado actualizado correctamente", "success");
            });
        });
    },
    rowSelected(item) {
      if (item && item.length > 0) {
        this.item = item[0];
      } else {
        this.item = null;
      }
    },
    async openScheduleDetail() {
      if (!this.item || Object.keys(this.item).length === 0) {
        this.$fun.alert("Debe seleccionar un registro", "warning");
        return;
      }
      this.dialogName = `Horarios: ${this.item.NtpFullName}`;
      this.filterScheduleDetail = {
        WkrID: this.item.WkrID,
        SdwID: this.item.SdwID,
      };
      this.dialogScheduleDetail = true;
    },
    getDayAbbr(date) {
      const d = new Date(date);
      let jsDay = d.getDay();
      jsDay = jsDay === 0 ? 7 : jsDay;
      const found = this.$const.Days.find((day) => day.value === jsDay);
      return found ? found.abrv : "";
    },
    formatDayHour(date) {
      const abbr = this.getDayAbbr(date);
      const time = new Date(date).toLocaleTimeString([], {
        hour: "2-digit",
        minute: "2-digit",
        hour12: false,
      });
      return `${abbr}-${time}`;
    },
    floatNumber(value) {
      return parseFloat(value).toFixed(2);
    },
    getRowClass(item) {
      if (item.CountE !== item.CountS) {
        return "incomplete-row";
      }
      return "";
    },
    showMarking(item) {
      this.MarkingsByDate = item.Details || [];
      this.item = item;
      this.dialogMarking = true;
    },
    async Compense() {
      try {
        this.$fun
          .alert("¿Está seguro de compensar las horas?", "question")
          .then(async (resp) => {
            if (!resp.value) return;
            await _sHmnHoursWorkedService
              .DistributionCache(
                this.filter,
                1, // 1 para compensar
                this.$fun.getUserID()
              )
              .then((e) => {
                if (Array.isArray(e.data) && e.data.length > 0 && e.data[0].DNI) {
                  this.errorItems = e.data.map((item) => ({
                    ...item,
                    Dia: item.Dia ? this.$moment(item.Dia).format("DD/MM/YYYY") : "",
                  }));
                  this.showErrorDialog = true;
                  return;
                }
                this.$refs.SCache.refresh();
              });
          });
      } catch (error) {
        this.$fun.alert("Error al compensar horas", "error");
      }
    },
    async calculateHours() {
      try {
        this.$fun
          .alert("¿Está seguro de calcular las horas?", "question")
          .then(async (resp) => {
            if (!resp.value) return;
            await _sHmnHoursWorkedService
              .DistributionCache(
                this.filter,
                0, // 0 para calcular
                this.$fun.getUserID()
              )
              .then((e) => {
                if (Array.isArray(e.data) && e.data.length > 0 && e.data[0].DNI) {
                  this.errorItems = e.data.map((item) => ({
                    ...item,
                    Dia: item.Dia ? this.$moment(item.Dia).format("DD/MM/YYYY") : "",
                  }));
                  this.showErrorDialog = true;
                  return;
                }
                this.$refs.SCache.refresh();
              });
          });
      } catch (error) {
        this.$fun.alert("Error al calcular las horas", "error");
      }
    },
    toggleTimeFormat() {
      this.showTimeFormat = !this.showTimeFormat;
      localStorage.setItem("personalMarkings_timeFormat", this.showTimeFormat);
      this.$forceUpdate();
    },
    formatHourValue(value, forceDecimal = false) {
      if (!value && value !== 0) return "0.00";
      const numValue = parseFloat(value);
      if (isNaN(numValue)) return "0.00";
      if (!this.showTimeFormat || forceDecimal) {
        return numValue.toFixed(2);
      }
      const isNegative = numValue < 0;
      const absoluteValue = Math.abs(numValue);
      const totalMinutes = Math.round(absoluteValue * 60);
      const hours = Math.floor(totalMinutes / 60);
      const minutes = totalMinutes % 60;
      const seconds = Math.round((absoluteValue * 3600) % 60);
      const timeFormatted = `${hours
        .toString()
        .padStart(2, "0")}:${minutes
        .toString()
        .padStart(2, "0")}:${seconds.toString().padStart(2, "0")}`;
      return isNegative ? `-${timeFormatted}` : timeFormatted;
    },
    isTimeColumn(columnValue) {
      return this.timeColumns.includes(columnValue);
    },
    async showMarking(item) {
      this.MarkingsByDate = item.Details || [];
      this.item = item;
      this.dialogMarking = true;
    },
    async openReconsiderationModal(detail) {
      this.showReconsiderationModal = false;
      const getDate = (val) => {
        if (!val) return "";
        const d = typeof val === "string" ? new Date(val) : val;
        if (isNaN(d.getTime())) return "";
        return `${d.getFullYear()}-${(d.getMonth() + 1)
          .toString()
          .padStart(2, "0")}-${d.getDate().toString().padStart(2, "0")}`;
      };
      const getTime = (val) => {
        if (!val) return "";
        const d = typeof val === "string" ? new Date(val) : val;
        if (isNaN(d.getTime())) return "";
        return `${d
          .getHours()
          .toString()
          .padStart(2, "0")}:${d.getMinutes().toString().padStart(2, "0")}`;
      };
      this.selectedMarkingDetail = {
        ...detail,
        BeginDate: getDate(detail.BeginDateTime),
        BeginTime: getTime(detail.BeginDateTime),
        EndDate: getDate(detail.EndDateTime),
        EndTime: getTime(detail.EndDateTime),
      };
      this.showReconsiderationModal = true;
      await this.refreshReconsiderationHistory();
    },
    async refreshReconsiderationHistory() {
      if (!this.selectedMarkingDetail) return;
      const res = await _sHmnHoursWorkedService.getReconsiderationHistory(
        this.selectedMarkingDetail.CacheDetailID,
        this.$fun.getUserID()
      );
      this.reconsiderationHistory = res.data || [];
      if (this.$refs.SCache && this.$refs.SCache.refresh) {
        this.$refs.SCache.refresh();
      }
    },
    async validateRows() {
      if (!this.items || this.items.length === 0) {
        this.$fun.alert("No hay datos para validar", "warning");
        return;
      }
      try {
        this.loading = true;
        const response = await _sHmnHoursWorkedService.validateRows(
          this.filter,
          this.$fun.getUserID()
        );
        this.errorItems = response.data || [];
        if (this.errorItems.length > 0) {
          this.errorItems = this.errorItems.map((item) => ({
            ...item,
            Dia: item.Dia ? this.$moment(item.Dia).format("DD/MM/YYYY") : "",
          }));
          this.showErrorDialog = true;
        } else {
          this.$fun.alert("Validacion completa", "success");
          this.$refs.SCache.refresh();
        }
      } catch (error) {
        console.error("Error al validar consolidado:", error);
      } finally {
        this.loading = false;
      }
    },
    async SyncDay(row) {
      this.$fun
        .alert("¿Está seguro de sincronizar el día?", "question")
        .then(async (resp) => {
          if (!resp.value) return;
          try {
            this.loading = true;
            const response = await _sHmnHoursWorkedService.syncDay(
              row.WkrID,
              row.ScheduleDate,
              this.$fun.getUserID()
            );
            this.errorItems = response.data || [];
            if (this.errorItems.length > 0) {
              this.showErrorDialog = true;
            } else {
              this.$fun.alert("Día sincronizado correctamente", "success");
              this.$refs.SCache.refresh();
            }
          } catch (error) {
            console.error("Error al sincronizar el día:", error);
            this.$fun.alert("Error al sincronizar el día", "error");
          } finally {
            this.loading = false;
          }
        });
    },
    async ShowModalDistribution() {
      try {
        this.loading = true;
        const response = await _sHmnHoursWorkedService.showDistribution(
          this.filter,
          this.$fun.getUserID()
        );
        this.errorItems = response.data || [];
        if (this.errorItems.length > 0) {
          this.showErrorDialog = true;
        } else {
          this.$fun.alert("Día sincronizado correctamente", "success");
        }
      } catch (error) {
        this.$fun.alert("Error al sincronizar el día", "error");
      } finally {
        this.loading = false;
      }
      this.dialogMassUpdate = true;
      this.loadingMassUpdate = false;
    },
    // ✅ NUEVO MÉTODO PARA MOSTRAR LA PREVISUALIZACIÓN DEL BANCO DE HORAS
    async showHourBankPreview() {
      if (!this.filter.WkrID || !this.filter.InitDate || !this.filter.EndDate) {
        this.$fun.alert(
          "Debe seleccionar un trabajador y un rango de fechas.",
          "warning"
        );
        return;
      }
      this.previewData = null;
      this.previewLoading = true;
      this.showPreviewDialog = true;
      try {
        const response = await _sHmnHoursWorkedService.showHourBankPreview(
          {
            InitDate: this.filter.InitDate,
            EndDate: this.filter.EndDate,
            WkrID: this.filter.WkrID,
          },
          this.$fun.getUserID()
        );

        if (response.data && response.data.length > 0) {
          const data = response.data[0];
          // Parsear el JSON de detalles que viene del backend
          if (data.Details && typeof data.Details === "string") {
            data.Details = JSON.parse(data.Details);
          } else {
            data.Details = [];
          }
          this.previewData = data;
        } else {
          this.$fun.alert(
            "No se pudo generar la previsualización para este trabajador.",
            "info"
          );
          this.showPreviewDialog = false;
        }
      } catch (error) {
        console.error("Error al obtener la previsualización del banco de horas:", error);
        this.$fun.alert("Error al obtener la previsualización.", "error");
        this.showPreviewDialog = false;
      } finally {
        this.previewLoading = false;
      }
    },
    getErrorDialogTitle() {
      if (!this.errorItems || this.errorItems.length === 0) return "Sin errores";
      if (this.errorItems[0].Error || this.errorItems[0].Dia) {
        return "Errores de Marcación";
      }
      if (this.errorItems[0].Observacion && this.errorItems[0].Estado) {
        return "Resultado de Feriados masivos";
      }
      if (this.errorItems[0].Horas_Trab !== undefined) {
        return "Distribución";
      }
      return "Errores detectados";
    },
    getErrorDialogMessage() {
      if (!this.errorItems || this.errorItems.length === 0)
        return "No se encontraron errores.";
      if (this.errorItems[0].Error || this.errorItems[0].Dia) {
        return "Se encontraron errores en las marcaciones del trabajador.";
      }
      if (this.errorItems[0].Horas_Trab !== undefined) {
        return "distribución de horas.";
      }
      return "Revise los errores detectados en la tabla.";
    },
    skipWeek(skip) {
      const start = this.$moment(this.filter.InitDate, this.$const.FormatDateDB);
      const end = this.$moment(this.filter.EndDate, this.$const.FormatDateDB);
      if (skip > 0) {
        this.filter.InitDate = start.add(7, "days").format(this.$const.FormatDateDB);
        this.filter.EndDate = end.add(7, "days").format(this.$const.FormatDateDB);
      } else {
        this.filter.InitDate = start.subtract(7, "days").format(this.$const.FormatDateDB);
        this.filter.EndDate = end.subtract(7, "days").format(this.$const.FormatDateDB);
      }
      this.dateKey++;
    },
    showErrorItems(errors) {
      this.errorItems = errors.map((item) => ({
        ...item,
        Dia: item.Dia ? this.$moment(item.Dia).format("DD/MM/YYYY") : "",
      }));
      this.showErrorDialog = true;
    },
    async changeStatusPayd(item) {
      const newStatus = item.DayPaid == 0 ? 1 : 0;
      const actionText =
        newStatus == 1 ? "marcar como PAGADO" : "regresar a BANCO DE HORAS";
      const questionText = `¿Está seguro de ${actionText} este día?`;

      this.$fun.alert(questionText, "question").then(async (resp) => {
        if (!resp.value) return;

        this.loading = true; // Activa el loader global
        try {
          // Creamos un objeto para enviar solo lo necesario al servicio
          const payload = {
            CacheID: item.CacheID,
          };

          await _sHmnHoursWorkedService.updateStatusPayd(payload, this.$fun.getUserID());
          item.DayPaid = newStatus;
          this.$refs.SCache.refresh();

          this.$fun.alert("Estado actualizado correctamente", "success");
        } catch (error) {
          // Si el SP devuelve un error (RAISERROR), se captura aquí.
          const errorMessage =
            error.response?.data?.Message || "Ocurrió un error inesperado.";
          this.$fun.alert(errorMessage, "error");
        } finally {
          this.loading = false; // Desactiva el loader
        }
      });
    },
    async changeStatusRest(item) {
      const newStatus = item.DayRestored == 0 ? 1 : 0;
      const actionText = newStatus == 1 ? "marcar como DESCANSO" : "regresar a LABORABLE";
      const questionText = `¿Está seguro de ${actionText} este día?`;

      this.$fun.alert(questionText, "question").then(async (resp) => {
        if (!resp.value) return;

        this.loading = true; // Activa el loader global
        try {
          // Creamos un objeto para enviar solo lo necesario al servicio
          const payload = {
            CacheID: item.CacheID,
          };

          await _sHmnHoursWorkedService.changeStatusRest(payload, this.$fun.getUserID());

          item.DayRestored = newStatus;
          this.$refs.SCache.refresh();

          this.$fun.alert("Estado actualizado correctamente", "success");
        } catch (error) {
          const errorMessage =
            error.response?.data?.Message || "Ocurrió un error inesperado.";
          this.$fun.alert(errorMessage, "error");
        } finally {
          this.loading = false; // Desactiva el loader
        }
      });
    },
    // ---- Helpers para diferencias de reconsideración ----
    parseToDate(val) {
      if (!val) return null;
      const d = typeof val === "string" ? new Date(val) : val;
      return isNaN(d?.getTime?.()) ? null : d;
    },
    diffInMinutesSigned(oldVal, newVal) {
      const a = this.parseToDate(oldVal);
      const b = this.parseToDate(newVal);
      if (!a || !b) return null;
      return Math.round((b.getTime() - a.getTime()) / 60000) ?? 0;
    },
    diffInMinutesAbs(oldVal, newVal) {
      const d = this.diffInMinutesSigned(oldVal, newVal);
      return d == null ? null : Math.abs(d);
    },
    diffInMinutesDisplay(status, oldVal, newVal) {
      const d = this.diffInMinutesSigned(oldVal, newVal);
      console.log("Calculating diffInMinutesDisplay:", { status, oldVal, newVal, d });
      if (status == "E" || status == "E " || status == "S" || status == "S ") {
        const sign = d > 0 ? "+" : d < 0 ? "-" : "";
        return `${sign}${Math.abs(d)} min`;
      }
      return "sin cambio";
    },
    shouldHighlightChange(status, oldVal, newVal, threshold = 15) {
      const m = this.diffInMinutesAbs(oldVal, newVal) ?? 0;
      return status == "E" || status == "E " || status == "S" || status == "S "
        ? m > threshold
        : false;
    },
    getChangeChipColor(status, oldVal, newVal) {
      return this.shouldHighlightChange(status, oldVal, newVal)
        ? "amber darken-2"
        : status === "IE"
        ? "red"
        : "gray";
    },
    getChangeChipTextColor(status, oldVal, newVal) {
      return this.shouldHighlightChange(status, oldVal, newVal)
        ? "black"
        : status === "IE"
        ? "white"
        : "black";
    },
  },
};
</script>
<style scoped>
.filter-container {
  padding: 4px;
  background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
  min-height: 100%;
}

.filter-card {
  border-radius: 16px;
  box-shadow: 0 8px 32px rgba(0, 0, 0, 0.1);
  backdrop-filter: blur(10px);
  border: 1px solid rgba(255, 255, 255, 0.2);
}

.filter-header {
  background: linear-gradient(45deg, #667eea 0%, #764ba2 100%);
  color: white;
  border-radius: 16px 16px 0 0;
  padding: 20px 24px;
}

.filter-title {
  font-size: 1.2rem;
  font-weight: 600;
}

.filter-content {
  padding: 8px 0;
}

.filter-group {
  position: relative;
  display: flex;
  align-items: flex-start;
  gap: 8px;
}

.field-icon {
  margin-top: 24px;
  opacity: 0.7;
}

.elevated-field {
  flex: 1;
  transition: all 0.3s ease;
}

.elevated-field:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.section-title {
  color: #333;
  font-weight: 600;
  margin-bottom: 16px;
  display: flex;
  align-items: center;
}

.date-section {
  background: rgba(255, 255, 255, 0.5);
  padding: 20px;
  border-radius: 12px;
  border: 1px solid rgba(255, 255, 255, 0.3);
}

.date-navigation {
  display: flex;
  align-items: center;
  gap: 16px;
  flex-wrap: wrap;
  justify-content: center;
}

.date-inputs {
  display: flex;
  align-items: center;
  gap: 12px;
  flex-wrap: wrap;
}

.date-field {
  min-width: 160px;
}

.date-separator {
  display: none;
}

.nav-btn {
  background: rgba(255, 255, 255, 0.9);
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.worker-section {
  background: rgba(255, 255, 255, 0.5);
  padding: 20px;
  border-radius: 12px;
  border: 1px solid rgba(255, 255, 255, 0.3);
}

/* NUEVO: Estilos para información del trabajador en una fila en md+ */
.worker-input {
  display: flex;
  align-items: flex-start;
  gap: 8px;
}

.worker-name {
  display: flex;
  align-items: flex-start;
  gap: 8px;
}

/* Para pantallas md y superiores, mostrar en una sola fila */
@media (min-width: 960px) {
  .worker-info-row {
    display: flex;
    align-items: flex-start;
    gap: 16px;
  }

  .worker-input-container {
    flex: 1;
    min-width: 0;
    /* Para permitir que el contenido se ajuste */
  }

  .worker-name-container {
    flex: 1;
    min-width: 0;
    /* Para permitir que el contenido se ajuste */
  }

  .worker-name {
    margin-top: 0 !important;
  }
}

.name-field {
  flex: 1;
}

.clear-btn {
  margin-top: 16px;
  background: rgba(255, 255, 255, 0.9);
  /* NUEVO: Botón más pequeño */
  min-width: 32px !important;
  width: 32px;
  height: 32px;
}

.action-buttons {
  display: flex;
  flex-direction: column;
  gap: 8px;
  height: 100%;
  justify-content: center;
  padding: 20px 0;
}

/* NUEVO: Botones de acción más pequeños */
.action-btn {
  width: 100%;
  height: 44px;
  /* Reducido de 56px a 44px */
  font-weight: 600;
  text-transform: none;
  border-radius: 12px;
  transition: all 0.3s ease;
  font-size: 0.875rem;
  /* Texto ligeramente más pequeño */
}

.action-btn:hover {
  transform: translateY(-2px);
  box-shadow: 0 8px 20px rgba(0, 0, 0, 0.2);
}

/* NUEVO: Iconos de los botones más pequeños */
.action-btn .v-icon {
  font-size: 18px !important;
}

/* Responsive Design */
@media (max-width: 960px) {
  .filter-container {
    padding: 8px;
  }

  .filter-header {
    padding: 16px 20px;
  }

  .filter-title {
    font-size: 1.1rem;
  }

  .date-navigation {
    justify-content: space-between;
  }

  .date-inputs {
    order: 2;
    width: 100%;
    justify-content: center;
    margin-top: 12px;
  }

  .nav-btn {
    order: 1;
  }

  .nav-btn:last-child {
    order: 3;
  }

  /* En pantallas menores a md, mantener el layout vertical para worker */
  .worker-info-row {
    display: block;
  }

  .worker-name {
    margin-top: 12px;
  }
}

@media (max-width: 600px) {
  .filter-card {
    border-radius: 8px;
    margin: 4px;
  }

  .filter-header {
    border-radius: 8px 8px 0 0;
    padding: 12px 16px;
  }

  .filter-title {
    font-size: 1rem;
  }

  .date-section,
  .worker-section {
    padding: 16px;
  }

  .date-inputs {
    flex-direction: column;
    align-items: stretch;
  }

  .date-separator {
    display: block;
    align-self: center;
    transform: rotate(90deg);
    margin: 8px 0;
  }

  .date-field {
    min-width: auto;
    width: 100%;
  }

  .worker-input,
  .worker-name {
    flex-direction: column;
    align-items: stretch;
  }

  .field-icon {
    margin-top: 0;
    margin-bottom: 8px;
  }

  .clear-btn {
    margin-top: 8px;
    align-self: flex-end;
    width: 28px;
    height: 28px;
    min-width: 28px !important;
  }

  .action-buttons {
    padding: 16px 0;
  }

  /* NUEVO: Botones aún más pequeños en mobile */
  .action-btn {
    height: 40px;
    /* Más pequeño en mobile */
    font-size: 0.8rem;
  }

  .action-btn .v-icon {
    font-size: 16px !important;
  }
}

/* Animaciones */
@keyframes slideIn {
  from {
    opacity: 0;
    transform: translateY(20px);
  }

  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.filter-card {
  animation: slideIn 0.5s ease-out;
}

/* Estados de focus mejorados */
.elevated-field:focus-within {
  transform: translateY(-2px);
  box-shadow: 0 6px 16px rgba(102, 126, 234, 0.2);
}

/* Hover effects para mobile */
@media (hover: none) {
  .elevated-field:hover,
  .action-btn:hover {
    transform: none;
  }
}

.incomplete-row {
  background-color: #ffebee !important;
  /* Rojo claro */
  color: #b71c1c !important;
  /* Texto rojo oscuro */
}

/* NUEVO: Estilos para hacer los tooltips de botones más compactos */
.v-tooltip__content {
  font-size: 12px !important;
  padding: 4px 8px !important;
}
</style>
