<template>
  <v-dialog
    v-model="internalValue"
    max-width="700"
    transition="dialog-bottom-transition"
    persistent
  >
    <v-card class="reprogram-modal rounded-xl overflow-hidden">
      <!-- HEADER PREMIUM -->
      <v-toolbar flat dark class="reprogram-header">
        <v-icon class="mr-3">mdi-calendar-clock</v-icon>
        <v-toolbar-title class="font-weight-bold">
          GESTIÓN DE REPROGRAMACIÓN
          <span class="text-caption ml-2 grey--text text--lighten-1"
            >Solicitud de nueva fecha</span
          >
        </v-toolbar-title>
        <v-spacer></v-spacer>
        <v-btn icon @click="close">
          <v-icon>mdi-close</v-icon>
        </v-btn>
      </v-toolbar>

      <v-card-text class="pa-6 reprogram-content">
        <!-- ESTADO Y EQUIPO -->
        <div class="d-flex align-center justify-space-between mb-6">
          <div>
            <div class="text-overline grey--text">Equipo Seleccionado</div>
            <div class="text-h6 font-weight-black primary--text">
              {{ equipmentData?.CgeSerie || "---" }}
            </div>
            <div class="text-caption grey--text">
              {{ equipmentData?.CgeTypeEquipmentName || "Equipo" }}
            </div>
          </div>
          <v-chip
            :color="mode === 'edit' ? 'primary' : 'warning'"
            dark
            label
            class="font-weight-bold elevation-2"
          >
            {{
              mode === "edit"
                ? "EDITANDO SOLICITUD PENDIENTE"
                : "NUEVA SOLICITUD"
            }}
          </v-chip>
        </div>

        <v-divider class="mb-6"></v-divider>

        <v-row dense>
          <!-- FECHAS -->
          <v-col cols="12" md="6">
            <s-date
              disabled
              label="Fecha Programada Original"
              v-model="form.PreviousScheduledDate"
              prepend-inner-icon="mdi-calendar-remove"
            />
          </v-col>
          <v-col cols="12" md="6">
            <s-date
              label="Nueva Fecha Mantenimiento"
              v-model="form.ReprogrammedDate"
              @input="validateDates"
              :min="allowedMinDate"
              :max="allowedMaxDate"
              clearable
            />
          </v-col>

          <!-- MOTIVO -->
          <v-col cols="12">
            <s-select-definition
              label="Motivo de Reprogramación"
              :def="1630"
              v-model="form.ReasonReprogramType"
              icon="mdi-format-list-bulleted"
            />
          </v-col>

          <!-- DETALLE -->
          <v-col cols="12">
            <s-textarea
              label="Justificación Detallada"
              v-model="form.ReasonReprogramDetail"
              placeholder="Explique el motivo por el cual no se pudo realizar en la fecha original..."
              :rows="4"
              counter
              maxlength="500"
            />
          </v-col>
        </v-row>

        <!-- INFORMACIÓN DE SEGURIDAD -->
        <v-alert
          dense
          outlined
          type="info"
          class="mt-4 rounded-lg"
          border="left"
        >
          <div class="text-caption">
            {{
              mode === "edit"
                ? "Solo puede modificar la fecha, el motivo y el detalle de su solicitud pendiente."
                : "Su solicitud será enviada al área encargada para su posterior aprobación o rechazo."
            }}
          </div>
          <div v-if="dateRangeText" class="text-caption font-weight-bold mt-1">
            <v-icon x-small color="info">mdi-information</v-icon> Rango del
            grupo: {{ dateRangeText }}
          </div>
        </v-alert>
      </v-card-text>

      <v-divider></v-divider>

      <v-card-actions class="pa-4 bg-light">
        <v-btn text @click="close" large>Cancelar</v-btn>
        <v-spacer></v-spacer>
        <v-btn
          :color="mode === 'edit' ? 'primary' : 'warning'"
          dark
          large
          elevation="4"
          @click="save"
          :loading="loading"
        >
          <v-icon left>{{
            mode === "edit" ? "mdi-update" : "mdi-send"
          }}</v-icon>
          {{ mode === "edit" ? "Actualizar Solicitud" : "Enviar Solicitud" }}
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script>
import _sAssignedEquipments from "@/services/InformationTechnology/EquipmentMaintenanceTasksService";

export default {
  name: "MaintenanceReprogramModal",
  props: {
    value: { type: Boolean, default: false },
    equipmentData: { type: Object, default: () => ({}) },
  },
  data() {
    return {
      internalValue: this.value,
      loading: false,
      mode: "create", // create | edit
      form: this.getDefaultForm(),
    };
  },
  watch: {
    value(val) {
      this.internalValue = val;
      if (val) this.init();
    },
    internalValue(val) {
      this.$emit("input", val);
    },
  },
  computed: {
    allowedMinDate() {
      let min = new Date().toISOString().slice(0, 10);

      if (this.equipmentData?.MaintenanceDateStart) {
        const start = this.$moment(
          this.equipmentData.MaintenanceDateStart,
        ).format("YYYY-MM-DD");
        if (start > min) min = start;
      }

      if (this.form.PreviousScheduledDate) {
        const prev = this.$moment(this.form.PreviousScheduledDate).format(
          "YYYY-MM-DD",
        );
        if (prev >= min) {
          // Debe ser estrictamente mayor a la fecha anterior programada (opcional, pero sugerido en validación original)
          const nextDay = new Date(prev);
          nextDay.setDate(nextDay.getDate() + 1);
          min = nextDay.toISOString().slice(0, 10);
        }
      }

      return min;
    },
    allowedMaxDate() {
      if (this.equipmentData?.MaintenanceDateEnd) {
        return this.$moment(this.equipmentData.MaintenanceDateEnd).format(
          "YYYY-MM-DD",
        );
      }
      return undefined;
    },
    dateRangeText() {
      if (
        !this.equipmentData?.MaintenanceDateStart ||
        !this.equipmentData?.MaintenanceDateEnd
      )
        return "";
      const start = this.$moment(
        this.equipmentData.MaintenanceDateStart,
      ).format("DD/MM/YYYY");
      const end = this.$moment(this.equipmentData.MaintenanceDateEnd).format(
        "DD/MM/YYYY",
      );
      return `${start} - ${end}`;
    },
  },
  methods: {
    getDefaultForm() {
      return {
        MdrID: 0,
        EmdID: 0,
        StatusReprogram: 5,
        ReasonReprogramType: null,
        ReasonReprogramDetail: "",
        PreviousScheduledDate: "",
        ReprogrammedDate: "",
        SolicitedDate: "",
        SolicitedByUserID: null,
        IsCurrent: 1,
        SecStatus: 1,
      };
    },
    async init() {
      const row = this.equipmentData;
      if (!row) return;

      const emdId = row.EmdID || row.ID;
      this.mode = row.StatusMaintenance === 5 ? "edit" : "create";

      this.form = Object.assign(this.getDefaultForm(), {
        EmdID: emdId,
        PreviousScheduledDate:
          row.MaintenanceDate || row.MaintenanceDateByDetail || "",
        SolicitedDate: new Date(),
        SolicitedByUserID: this.$fun.getUserID(),
      });

      if (this.mode === "edit") {
        this.loading = true;
        try {
          const result = await _sAssignedEquipments.getCurrentReprogramByEmdID(
            emdId,
            this.$fun.getUserID(),
          );
          const current = Array.isArray(result?.data)
            ? result.data[0]
            : result?.data;

          if (current) {
            this.form = {
              ...this.form,
              MdrID: current.MdrID || 0,
              ReasonReprogramType: current.ReasonReprogramType || null,
              ReasonReprogramDetail: current.ReasonReprogramDetail || "",
              ReprogrammedDate: current.ReprogrammedDate || "",
              SolicitedDate: current.SolicitedDate || this.form.SolicitedDate,
              SolicitedByUserID:
                current.SolicitedByUserID || this.form.SolicitedByUserID,
            };
          }
        } catch (error) {
          this.$fun.alert(
            "No se pudo cargar la información de la reprogramación.",
            "error",
          );
        } finally {
          this.loading = false;
        }
      }
    },
    validateDates() {
      if (!this.form.ReprogrammedDate) return true;

      const newDate = this.$moment(this.form.ReprogrammedDate).format(
        "YYYY-MM-DD",
      );
      const prevDate = this.form.PreviousScheduledDate
        ? this.$moment(this.form.PreviousScheduledDate).format("YYYY-MM-DD")
        : null;

      if (prevDate && newDate <= prevDate) {
        this.$fun.alert(
          "La nueva fecha debe ser posterior a la fecha programada original.",
          "warning",
        );
        this.form.ReprogrammedDate = "";
        return false;
      }

      // Validar rango del grupo
      if (
        this.equipmentData.MaintenanceDateStart &&
        this.equipmentData.MaintenanceDateEnd
      ) {
        const start = this.$moment(
          this.equipmentData.MaintenanceDateStart,
        ).format("YYYY-MM-DD");
        const end = this.$moment(this.equipmentData.MaintenanceDateEnd).format(
          "YYYY-MM-DD",
        );

        if (newDate < start || newDate > end) {
          this.$fun.alert(
            `La fecha está fuera del rango permitido para este grupo (${this.$moment(
              start,
            ).format("DD/MM/YYYY")} - ${this.$moment(end).format(
              "DD/MM/YYYY",
            )}).`,
            "warning",
          );
          this.form.ReprogrammedDate = "";
          return false;
        }
      }
      return true;
    },
    async save() {
      if (
        !this.form.ReprogrammedDate ||
        !this.form.ReasonReprogramType ||
        !this.form.ReasonReprogramDetail?.trim()
      ) {
        this.$fun.alert(
          "Por favor complete todos los campos obligatorios.",
          "warning",
        );
        return;
      }

      const confirm = await this.$fun.alert(
        this.mode === "edit"
          ? "¿Desea actualizar su solicitud?"
          : "¿Desea enviar esta solicitud de reprogramación?",
        "question",
      );

      if (!confirm.value) return;

      this.loading = true;
      try {
        const payload = {
          ...this.form,
          StatusReprogram: 1,
          ReprogrammedDate: this.$moment(this.form.ReprogrammedDate).format(
            "YYYY-MM-DD",
          ),
          UsrCreateID: this.$fun.getUserID(),
          UsrUpdateID: this.$fun.getUserID(),
        };

        const result = await _sAssignedEquipments.saveReprogramMaintenance(
          payload,
          this.$fun.getUserID(),
        );

        if (result?.status === 200 || result?.data) {
          this.$fun.alert("Solicitud procesada correctamente.", "success");
          this.$emit("saved");
          this.close();
        }
      } catch (error) {
        this.$fun.alert("Error al guardar la reprogramación.", "error");
      } finally {
        this.loading = false;
      }
    },
    close() {
      this.internalValue = false;
    },
  },
};
</script>

<style scoped>
.reprogram-header {
  background: linear-gradient(135deg, #475569 0%, #1e293b 100%) !important;
  border-bottom: 2px solid #f59e0b !important;
}

.bg-light {
  background: #f8fafc !important;
}

.reprogram-content {
  background: white;
}
</style>
