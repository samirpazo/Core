<template>
  <div class="mrc-page">
    <div class="mrc-hero">
      <div>
        <span class="mrc-hero__kicker">Reclutamiento masivo</span>
        <h1 class="mrc-hero__title">Convocatoria por campana</h1>
        <p class="mrc-hero__subtitle">Un solo enlace por campana, validado por fechas.</p>
      </div>
      <div class="mrc-hero__badge">Masivo</div>
    </div>

    <v-container class="mrc-container">
      <v-card class="mrc-card mrc-card--composer" outlined>
        <div class="mrc-card__header">
          <div>
            <h3>Aperturar convocatoria</h3>
            <span>Campañas con requerimientos masivos aprobados</span>
          </div>
        </div>
        <v-card-text>
          <v-row>
            <v-col cols="12" md="5">
              <s-select-campaign-se
                label="Campaña"
                v-model="massiveForm.CmpID"
                clearable
              />
            </v-col>
            <v-col cols="12" md="5">
              <s-text
                label="Descripción"
                v-model="massiveForm.MrcDescription"
              />
            </v-col>
            <v-col cols="12" md="2" class="d-flex align-end">
              <v-btn
                color="primary"
                :loading="savingMassive"
                block
                @click="createMassive"
              >
                Crear
              </v-btn>
            </v-col>
          </v-row>
        </v-card-text>
      </v-card>

      <v-card v-if="selectedMassive" class="mrc-card mrc-card--selected" outlined>
        <div class="mrc-card__header">
          <div>
            <h3>Convocatoria seleccionada</h3>
            <span>Los postulantes de abajo cambian según la fila elegida</span>
          </div>
        </div>
        <v-card-text>
          <div class="mrc-detail mrc-detail--selected">
            <div>
              <span>Campaña</span>
              <strong>{{ selectedMassive.CmpName }}</strong>
            </div>
            <div>
              <span>Estado</span>
              <strong>{{ selectedMassive.MrcStatusName || "Abierta" }}</strong>
            </div>
            <div>
              <span>UUID</span>
              <strong>{{ selectedMassive.MrcUUID }}</strong>
            </div>
            <div>
              <span>Enlace público</span>
              <a :href="getPublicLink(selectedMassive)" target="_blank">{{ getPublicLink(selectedMassive) }}</a>
            </div>
          </div>
        </v-card-text>
      </v-card>

      <v-card class="mrc-card" outlined>
        <s-crud
          ref="scrudMassive"
          no-border
          search-input
          title="Convocatorias masivas"
          :config="configMassive"
          :add="false"
          :edit="false"
          :remove="false"
          :refreshTable="refreshMassiveTable"
          height="330px"
          @rowSelected="onMassiveSelected"
        >
          <template v-slot:[`item.MrcStatus`]="{ item }">
            <v-chip x-small :color="statusColor(item.MrcStatus)" text-color="white">
              {{ item.MrcStatusName || "Desconocido" }}
            </v-chip>
          </template>
          <template v-slot:[`item.PublicLink`]="{ item }">
            <a :href="getPublicLink(item)" target="_blank">Abrir enlace</a>
          </template>
        </s-crud>
      </v-card>

      <v-card class="mrc-card mrc-card--applicants" outlined>
        <s-crud
          ref="scrudApplicants"
          no-border
          search-input
          title="Postulantes de convocatoria masiva"
          :config="configApplicants"
          :add="false"
          :edit="false"
          :remove="false"
          :rowDefault="false"
          :singleRow="false"
          :showCount="true"
          :filter="filterApplicants"
          :refreshTable="refreshApplicantsTable"
          height="430px"
          @rowSelected="onApplicantsSelected"
        >
          <template v-slot:options>
            <v-btn
              small
              color="success"
              class="mr-2"
              :disabled="!canSendWhatsApp"
              @click="openWhatsAppDialog"
            >
              Enviar WhatsApp ({{ selectedApplicants.length }})
            </v-btn>
          </template>
          <template v-slot:[`item.PmaStatus`]="{ item }">
            <v-chip x-small :color="applicantStatusColor(item.PmaStatus)" text-color="white">
              {{ applicantStatusLabel(item.PmaStatus) }}
            </v-chip>
          </template>
          <template v-slot:[`item.TypeSex`]="{ item }">
            <span>{{ item.TypeSex === 1 ? "Masculino" : item.TypeSex === 2 ? "Femenino" : "-" }}</span>
          </template>
          <template v-slot:[`item.PositionIDsJSON`]="{ item }">
            <span>{{ formatPositionJson(item.PositionIDsJSON) }}</span>
          </template>
        </s-crud>
      </v-card>

      <v-dialog v-model="whatsAppDialog" max-width="820" persistent>
        <v-card>
          <div class="mrc-card__header">
            <div>
              <h3>Enviar plantilla WhatsApp</h3>
              <span>Se enviará a {{ selectedApplicants.length }} postulante(s) seleccionados</span>
            </div>
            <v-btn icon @click="closeWhatsAppDialog" :disabled="sendingWhatsApp">
              <v-icon>mdi-close</v-icon>
            </v-btn>
          </div>
          <v-card-text>
            <v-row>
              <v-col cols="12" md="3">
                <s-text v-model="whatsAppForm.templateName" label="Template" outlined dense />
              </v-col>
              <v-col cols="12" md="3">
                <s-text v-model="whatsAppForm.languageCode" label="Idioma" outlined dense />
              </v-col>
              <v-col cols="12" md="3">
                <s-text v-model="whatsAppForm.dateText" label="Fecha" outlined dense placeholder="31/03/2026" />
              </v-col>
              <v-col cols="12" md="3">
                <s-text v-model="whatsAppForm.timeText" label="Hora" outlined dense placeholder="08:00 am" />
              </v-col>
            </v-row>
            <v-alert type="info" dense outlined>
              Solo se enviará a postulantes con teléfono válido (9 dígitos o con prefijo 51).
            </v-alert>
          </v-card-text>
          <v-card-actions>
            <v-spacer />
            <v-btn text :disabled="sendingWhatsApp" @click="closeWhatsAppDialog">Cancelar</v-btn>
            <v-btn color="success" :loading="sendingWhatsApp" :disabled="!canSendWhatsApp" @click="sendWhatsAppTemplate">
              Enviar plantilla
            </v-btn>
          </v-card-actions>
        </v-card>
      </v-dialog>
    </v-container>
  </div>
</template>

<script>
import SCrud from "@/components/Utils/SCrud.vue";
import SText from "@/components/Utils/SText.vue";
import MassiveService from "@/services/HumanResource/RecruitmentMassive/HmnMassiveRecruitmentService";
import PublicRecruitmentService from "@/services/HumanResource/RecruitmentMassive/HmnPublicRecruitmentService";
import WhatsAppService from "@/services/General/WhatsAppService";

export default {
  name: "HmnMassiveRecruitment",
  components: {
    SCrud,
    SText,
  },
  data() {
    return {
      massiveForm: {
        CmpID: null,
        MrcDescription: "",
      },
      savingMassive: false,
      selectedMassive: null,
      selectedApplicants: [],
      refreshMassiveTable: false,
      refreshApplicantsTable: false,
      whatsAppDialog: false,
      sendingWhatsApp: false,
      whatsAppForm: {
        templateName: "hola_acercate",
        languageCode: "es_PE",
        dateText: "",
        timeText: "",
      },
      filterApplicants: {
        MrcID: 0,
      },
      configMassive: {
        service: MassiveService,
        model: {
          MrcID: "ID",
          SecCreate: "datetime",
          CmpEndDate: "date",
          MrcStatus: "",
          PublicLink: "",
        },
        headers: [
          { text: "ID", value: "MrcID", width: 70, draggable: false, sortable: true },
          { text: "Campaña", value: "CmpName", sortable: true },
          { text: "Descripción", value: "MrcDescription", sortable: true },
          // { text: "UUID", value: "MrcUUID", sortable: false, width: 250 },
          { text: "Estado", value: "MrcStatus", sortable: false, width: 110 },
          { text: "Fin campaña", value: "CmpEndDate", sortable: true, width: 120 },
          { text: "Creación", value: "SecCreate", sortable: true, width: 160 },
          { text: "Enlace", value: "PublicLink", sortable: false, width: 120 },
        ],
      },
      configApplicants: {
        service: PublicRecruitmentService,
        model: {
          PmaID: "ID",
          NtpBirthDate: "date",
          SecCreate: "datetime",
          TypeSex: "",
          PositionIDsJSON: "",
          PmaStatus: "",
        },
        headers: [
          // { text: "ID", value: "PmaID", width: 70, draggable: false, sortable: true },
          { text: "Nombre completo", value: "FullName", sortable: true, width: 240 },
          { text: "Documento", value: "PrsDocumentNumber", sortable: true, width: 120 },
          { text: "F. Nacimiento", value: "NtpBirthDate", sortable: true, width: 120 },
          { text: "Sexo", value: "TypeSex", sortable: false, width: 110 },
          { text: "Teléfono", value: "PpnNumberPhone", sortable: true, width: 130 },
          { text: "Email", value: "PemEmail", sortable: true, width: 220 },
          // { text: "Dirección", value: "PadAddress", sortable: false, width: 240 },
          // { text: "Cargos", value: "PositionIDsJSON", sortable: false, width: 160 },
          { text: "Cargos", value: "AppliedPositions", sortable: false, width: 160 },
          { text: "Estado", value: "PmaStatus", sortable: false, width: 110 },
          { text: "Registro", value: "SecCreate", sortable: true, width: 160 },
        ],
      },
    };
  },
  computed: {
    canSendWhatsApp() {
      return !!this.selectedMassive && this.selectedApplicants.length > 0;
    },
  },
  methods: {
    statusColor(status) {
      if (Number(status) === 1) return "#0f766e";
      if (Number(status) === 2) return "#b45309";
      return "#475569";
    },
    applicantStatusColor(status) {
      if (Number(status) === 2) return "#0f766e";
      return "#475569";
    },
    applicantStatusLabel(status) {
      if (Number(status) === 2) return "Seleccionado";
      return "Registrado";
    },
    getPublicLink(item) {
      if (!item?.MrcUUID) return "";
      return `${window.location.origin}/convocatoria/${item.MrcUUID}`;
    },
    formatPositionJson(value) {
      if (!value) return "-";
      try {
        const parsed = JSON.parse(value);
        if (Array.isArray(parsed)) {
          return parsed.length ? `${parsed.join(", ")}` : "-";
        }
      } catch (error) {
      }
      return value;
    },
    async createMassive() {
      if (!this.massiveForm.CmpID) {
        this.$fun.alert("Selecciona una campaña", "warning");
        return;
      }

      this.savingMassive = true;
      try {
        const response = await MassiveService.save(this.massiveForm, this.$fun.getUserID());
        if (response.status === 200) {
          this.$fun.alert("Convocatoria masiva creada", "success");
          this.massiveForm = {
            CmpID: null,
            MrcDescription: "",
          };
          this.refreshMassiveTable = !this.refreshMassiveTable;
        }
      } catch (error) {
        this.$fun.alert(error?.response?.data.Message || "No se pudo crear", "warning");
      } finally {
        this.savingMassive = false;
      }
    },
    onMassiveSelected(rows) {
      this.selectedMassive = rows && rows.length ? rows[0] : null;
      this.selectedApplicants = [];
      this.filterApplicants = {
        MrcID: this.selectedMassive ? this.selectedMassive.MrcID : 0,
      };
      this.refreshApplicantsTable = !this.refreshApplicantsTable;
    },
    onApplicantsSelected(rows) {
      this.selectedApplicants = Array.isArray(rows) ? rows : [];
    },
    openWhatsAppDialog() {
      if (!this.canSendWhatsApp) {
        this.$fun.alert("Selecciona al menos un postulante", "warning");
        return;
      }

      const now = new Date();
      if (!this.whatsAppForm.dateText) {
        const dd = String(now.getDate()).padStart(2, "0");
        const mm = String(now.getMonth() + 1).padStart(2, "0");
        const yyyy = now.getFullYear();
        this.whatsAppForm.dateText = `${dd}/${mm}/${yyyy}`;
      }
      this.whatsAppDialog = true;
    },
    closeWhatsAppDialog() {
      if (this.sendingWhatsApp) return;
      this.whatsAppDialog = false;
    },
    normalizePhone(rawPhone) {
      if (!rawPhone) return null;
      const digits = String(rawPhone).replace(/\D/g, "");
      if (digits.length === 9) return `51${digits}`;
      if (digits.length === 11 && digits.startsWith("51")) return digits;
      return digits.length >= 10 ? digits : null;
    },
    buildApplicantPositions(item) {
      if (item?.AppliedPositions) return item.AppliedPositions;
      return this.formatPositionJson(item?.PositionIDsJSON);
    },
    async sendWhatsAppTemplate() {
      if (!this.canSendWhatsApp) {
        this.$fun.alert("Selecciona al menos un postulante", "warning");
        return;
      }

      if (!this.whatsAppForm.dateText || !this.whatsAppForm.timeText) {
        this.$fun.alert("Completa fecha y hora", "warning");
        return;
      }

      const applicants = this.selectedApplicants
        .map((item) => ({
          pmaID: item.PmaID || 0,
          mrcID: this.selectedMassive ? this.selectedMassive.MrcID : 0,
          phoneNumber: this.normalizePhone(item.PpnNumberPhone),
          personName: item.FullName || "Postulante",
          positions: this.buildApplicantPositions(item) || "puesto",
        }))
        .filter((item) => !!item.phoneNumber);

      if (!applicants.length) {
        this.$fun.alert("Ningún postulante seleccionado tiene teléfono válido", "warning");
        return;
      }

      this.sendingWhatsApp = true;
      try {
        const payload = {
          templateName: this.whatsAppForm.templateName,
          languageCode: this.whatsAppForm.languageCode,
          dateText: this.whatsAppForm.dateText,
          timeText: this.whatsAppForm.timeText,
          applicants,
        };

        const response = await WhatsAppService.sendTemplateMeta(payload, this.$fun.getUserID());
        const sent = response?.data?.sent || 0;
        const failed = response?.data?.failed || 0;

        this.$fun.alert(`Envío finalizado. Enviados: ${sent}, Fallidos: ${failed}`, failed ? "warning" : "success");

        if (!failed) {
          this.whatsAppDialog = false;
        }
      } catch (error) {
        this.$fun.alert(error?.response?.data || "No se pudo enviar WhatsApp", "error");
      } finally {
        this.sendingWhatsApp = false;
      }
    },
  },
};
</script>

<style scoped>
@import url("https://fonts.googleapis.com/css2?family=Fraunces:wght@600&family=Manrope:wght@400;600;700&display=swap");

.mrc-page {
  --ink: #1f2937;
  --muted: #6b7280;
  --accent: #0f766e;
  --border: #e2e8f0;
  background: radial-gradient(circle at top right, #f4f5f8 0%, #f8fafc 45%, #f2f7f6 100%);
  min-height: 100vh;
  padding: 24px;
  font-family: "Manrope", sans-serif;
  color: var(--ink);
}

.mrc-hero {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: linear-gradient(120deg, #0f172a, #1f2937);
  color: #f8fafc;
  border-radius: 18px;
  padding: 22px 28px;
  margin-bottom: 22px;
}

.mrc-hero__kicker {
  text-transform: uppercase;
  letter-spacing: 0.12em;
  font-size: 0.7rem;
  color: rgba(248, 250, 252, 0.65);
}

.mrc-hero__title {
  font-family: "Fraunces", serif;
  font-size: 1.7rem;
  margin: 6px 0 4px;
}

.mrc-hero__subtitle {
  margin: 0;
  color: rgba(248, 250, 252, 0.65);
}

.mrc-hero__badge {
  background: rgba(15, 118, 110, 0.5);
  padding: 8px 18px;
  border-radius: 999px;
}

.mrc-container {
  max-width: 1400px;
}

.mrc-card {
  border-radius: 16px;
  border: 1px solid var(--border);
  background: #ffffff;
}

.mrc-card__header {
  padding: 16px 20px 6px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 10px;
}

.mrc-card__header span {
  color: var(--muted);
  font-size: 0.85rem;
}

.mrc-card--composer :deep(.v-input__slot) {
  background: #fff;
}

.mrc-detail {
  margin-top: 14px;
  display: grid;
  gap: 10px;
  background: #f0fdf4;
  padding: 12px;
  border-radius: 12px;
  font-size: 0.9rem;
}

.mrc-detail--selected {
  margin-top: 0;
  grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
}

.mrc-detail span {
  color: var(--muted);
  display: block;
  font-size: 0.75rem;
  text-transform: uppercase;
  letter-spacing: 0.08em;
}

.mrc-card--applicants {
  margin-bottom: 24px;
}
</style>
