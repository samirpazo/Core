<template>
  <div class="pub-page">
    <div class="pub-hero">
      <div>
        <span class="pub-hero__kicker">Convocatoria masiva</span>
        <h1 class="pub-hero__title">Postulacion abierta</h1>
        <p class="pub-hero__subtitle">
          Completa tus datos y selecciona los cargos de interes.
        </p>
      </div>
    </div>

    <v-container class="pub-container">
      <v-card class="pub-card" outlined>
        <v-card-text>
          <div v-if="loading" class="pub-loading">
            <v-progress-circular indeterminate color="primary" />
            <p>Cargando convocatoria...</p>
          </div>

          <div v-else>
            <div v-if="!massiveDetail" class="pub-empty">
              Convocatoria no encontrada o vencida.
            </div>

            <div v-else-if="positions.length === 0" class="pub-empty">
              No hay cargos disponibles para esta convocatoria.
            </div>

            <div v-else>
              <div class="pub-info">
                <div>
                  <span>Campana</span>
                  <strong>{{ massiveDetail.CmpName }}</strong>
                </div>
                <div>
                  <span>Estado</span>
                  <strong>{{ massiveDetail.MrcStatusName || "Abierta" }}</strong>
                </div>
              </div>

              <div>
                <h3 class="pub-step-title">Completa tus datos y selecciona hasta 3 cargos</h3>
                <v-row>
                  <v-col cols="12" md="4">
                    <s-text
                      v-model="personData.PrsDocumentNumber"
                      label="DNI*"
                      outlined
                      dense
                      :rules="[v => !!v || 'DNI requerido', v => (v && v.length === 8) || 'DNI debe tener 8 dígitos']"
                    />
                  </v-col>
                  <v-col cols="12" md="4">
                    <s-text
                      v-model="personData.NtpName"
                      label="Nombres*"
                      outlined
                      dense
                      :rules="[v => !!v || 'Nombres requeridos']"
                    />
                  </v-col>
                  <v-col cols="12" md="4">
                    <s-text
                      v-model="personData.NtpPaternalSurname"
                      label="Apellido Paterno*"
                      outlined
                      dense
                      :rules="[v => !!v || 'Apellido paterno requerido']"
                    />
                  </v-col>
                </v-row>
                <v-row>
                  <v-col cols="12" md="4">
                    <s-text
                      v-model="personData.NtpMaternalSurname"
                      label="Apellido Materno*"
                      outlined
                      dense
                      :rules="[v => !!v || 'Apellido materno requerido']"
                    />
                  </v-col>
                  <v-col cols="12" md="4">
                    <s-date
                      v-model="personData.NtpBirthDate"
                      label="Fecha de Nacimiento*"
                      outlined
                      dense
                      :rules="[v => !!v || 'Fecha de nacimiento requerida']"
                    />
                  </v-col>
                  <v-col cols="12" md="4">
                    <s-select
                      v-model="personData.TypeSex"
                      :items="[{value: 1, text: 'Masculino'}, {value: 2, text: 'Femenino'}]"
                      item-text="text"
                      item-value="value"
                      label="Género*"
                      outlined
                      dense
                    />
                  </v-col>
                </v-row>
                <v-row>
                  <v-col cols="12" md="6">
                    <s-text
                      v-model="personData.PpnNumberPhone"
                      label="Teléfono*"
                      outlined
                      dense
                      type="tel"
                      :rules="[v => !!v || 'Teléfono requerido' , v => /^\d{9}$/.test(v) || 'Teléfono debe tener 9 dígitos']"
                    />
                  </v-col>
                  <v-col cols="12" md="6">
                    <s-text
                      v-model="personData.PemEmail"
                      label="Email*"
                      outlined
                      dense
                      type="email"
                      :rules="[v => !!v || 'Email requerido', v => /.+@.+\..+/.test(v) || 'Email inválido']"
                    />
                  </v-col>
                </v-row>
                <v-row>
                  <v-col cols="12">
                    <s-text
                      v-model="personData.PadAddress"
                      label="Dirección*"
                      outlined
                      dense
                      :rules="[v => !!v || 'Dirección requerida']"
                    />
                  </v-col>
                </v-row>
              </div>

              <v-row>
                <v-col cols="12" md="12">
                  <v-select
                    v-model="selectedPositions"
                    :items="selectablePositions"
                    item-text="PstName"
                    item-value="PstID"
                    item-disabled="_disabled"
                    label="Cargos disponibles"
                    multiple
                    outlined
                    dense
                    :disabled="isSubmitted"
                    persistent-hint
                    :hint="`${selectedPositions.length}/3 cargos seleccionados`"
                  />
                </v-col>
              </v-row>

              <div class="pub-actions">
                <v-btn color="primary" :loading="saving" :disabled="isSubmitted" @click="submit">
                  Enviar postulacion
                </v-btn>
              </div>

              <div v-if="isSubmitted" class="pub-person-ok mt-4">
                <strong>✓ Registro enviado</strong>
                <div>Tu postulación ya fue registrada para esta campaña.</div>
              </div>

            </div>
          </div>

          <!-- reCAPTCHA v2 Invisible Widget -->
          <div id="recaptcha-container"></div>
        </v-card-text>
      </v-card>
    </v-container>
  </div>
</template>

<script>
import SText from "@/components/Utils/SText.vue";
import MassiveService from "@/services/HumanResource/RecruitmentMassive/HmnMassiveRecruitmentService";
import PublicRecruitmentService from "@/services/HumanResource/RecruitmentMassive/HmnPublicRecruitmentService";

export default {
  name: "PublicConvocatoria",
  components: {
    SText,
  },
  computed: {
    selectablePositions() {
      return this.positions.map((p) => ({
        ...p,
        _disabled: this.selectedPositions.length >= 3 && !this.selectedPositions.includes(p.PstID),
      }));
    },
  },
  data() {
    const recaptchaSiteKey =
      //isLocalHost
      "6Ld8Z34sAAAAAILBWXKeRpEbJcFZuAFUEmiXvpDw"
      //: (process.env.VUE_APP_RECAPTCHA_SITE_KEY || "");

    return {
      loading: true,
      saving: false,
      
      // reCAPTCHA v2 configuration
      recaptchaSiteKey,
      recaptchaWidgetId: null,
      recaptchaReady: false,
      recaptchaTokenResolver: null,
      recaptchaTokenRejecter: null,
      recaptchaTokenTimeout: null,
      recaptchaTokenPoller: null,
      
      massiveDetail: null,
      isSubmitted: false,
      positions: [],
      selectedPositions: [],
      personData: {
        PrsDocumentNumber: "",
        NtpName: "",
        NtpPaternalSurname: "",
        NtpMaternalSurname: "",
        NtpBirthDate: null,
        TypeSex: 1,
        PpnNumberPhone: "",
        PemEmail: "",
        PadAddress: "",
      },
      form: {
        MrcID: 0,
        PositionIDsJSON: "[]",
      },
    };
  },
  created() {
    this.loadConvocatoria();
  },
  mounted() {
    this.loadRecaptchaScript();
  },
  methods: {
    // ==================== reCAPTCHA METHODS ====================
    
    loadRecaptchaScript() {
      // Cargar script de reCAPTCHA v2 si no está cargado
      if (window.grecaptcha) {
        this.initRecaptcha();
        return;
      }
      
      const script = document.createElement("script");
      script.src = "https://www.google.com/recaptcha/api.js?onload=onRecaptchaLoad&render=explicit";
      script.async = true;
      script.defer = true;
      
      window.onRecaptchaLoad = () => {
        this.initRecaptcha();
      };
      
      document.head.appendChild(script);
    },
    
    initRecaptcha() {
      if (this.recaptchaWidgetId !== null) {
        this.recaptchaReady = true;
        return;
      }

      const placeholderElement = document.getElementById("recaptcha-container");
      if (!placeholderElement) {
        setTimeout(() => this.initRecaptcha(), 120);
        return;
      }

      if (!window.grecaptcha || !window.grecaptcha.render) {
        setTimeout(() => this.initRecaptcha(), 100);
        return;
      }

      if (!this.recaptchaSiteKey) {
        this.$fun.alert("Falta configurar VUE_APP_RECAPTCHA_SITE_KEY para este entorno.", "warning");
        return;
      }
      
      try {
        this.recaptchaWidgetId = window.grecaptcha.render("recaptcha-container", {
          sitekey: this.recaptchaSiteKey,
          size: "invisible",
          callback: (token) => {
            if (this.recaptchaTokenTimeout) {
              clearTimeout(this.recaptchaTokenTimeout);
              this.recaptchaTokenTimeout = null;
            }
            if (this.recaptchaTokenPoller) {
              clearInterval(this.recaptchaTokenPoller);
              this.recaptchaTokenPoller = null;
            }
            if (this.recaptchaTokenResolver) {
              this.recaptchaTokenResolver(token);
              this.recaptchaTokenResolver = null;
              this.recaptchaTokenRejecter = null;
            }
          },
          "error-callback": () => {
            if (this.recaptchaTokenTimeout) {
              clearTimeout(this.recaptchaTokenTimeout);
              this.recaptchaTokenTimeout = null;
            }
            if (this.recaptchaTokenPoller) {
              clearInterval(this.recaptchaTokenPoller);
              this.recaptchaTokenPoller = null;
            }
            if (this.recaptchaTokenRejecter) {
              this.recaptchaTokenRejecter(new Error("Error en reCAPTCHA"));
              this.recaptchaTokenResolver = null;
              this.recaptchaTokenRejecter = null;
            }
          },
          "expired-callback": () => {
            if (this.recaptchaTokenTimeout) {
              clearTimeout(this.recaptchaTokenTimeout);
              this.recaptchaTokenTimeout = null;
            }
            if (this.recaptchaTokenPoller) {
              clearInterval(this.recaptchaTokenPoller);
              this.recaptchaTokenPoller = null;
            }
            if (this.recaptchaTokenRejecter) {
              this.recaptchaTokenRejecter(new Error("reCAPTCHA expirado"));
              this.recaptchaTokenResolver = null;
              this.recaptchaTokenRejecter = null;
            }
          },
        });
        this.recaptchaReady = true;
        console.log("reCAPTCHA inicializado correctamente");
      } catch (error) {
        console.error("Error al inicializar reCAPTCHA:", error);
      }
    },
    
    async getRecaptchaToken() {
      if (!this.recaptchaReady || !window.grecaptcha) {
        this.$fun.alert("reCAPTCHA no está listo. Recarga la página.", "warning");
        return null;
      }
      
      try {
        // Si ya existe token vigente, reutilizarlo.
        const cachedToken = window.grecaptcha.getResponse(this.recaptchaWidgetId);
        if (cachedToken) {
          return cachedToken;
        }

        if (this.recaptchaTokenTimeout) {
          clearTimeout(this.recaptchaTokenTimeout);
          this.recaptchaTokenTimeout = null;
        }

        if (this.recaptchaTokenPoller) {
          clearInterval(this.recaptchaTokenPoller);
          this.recaptchaTokenPoller = null;
        }

        if (this.recaptchaTokenRejecter) {
          this.recaptchaTokenRejecter(new Error("Solicitud reCAPTCHA reemplazada"));
        }

        const tokenPromise = new Promise((resolve, reject) => {
          this.recaptchaTokenResolver = resolve;
          this.recaptchaTokenRejecter = reject;

          // Fallback: en algunos navegadores el callback no retorna, pero getResponse sí contiene token.
          this.recaptchaTokenPoller = setInterval(() => {
            const responseToken = window.grecaptcha.getResponse(this.recaptchaWidgetId);
            if (responseToken) {
              if (this.recaptchaTokenTimeout) {
                clearTimeout(this.recaptchaTokenTimeout);
                this.recaptchaTokenTimeout = null;
              }
              clearInterval(this.recaptchaTokenPoller);
              this.recaptchaTokenPoller = null;

              if (this.recaptchaTokenResolver) {
                this.recaptchaTokenResolver(responseToken);
                this.recaptchaTokenResolver = null;
                this.recaptchaTokenRejecter = null;
              }
            }
          }, 300);

          this.recaptchaTokenTimeout = setTimeout(() => {
            this.recaptchaTokenTimeout = null;
            if (this.recaptchaTokenPoller) {
              clearInterval(this.recaptchaTokenPoller);
              this.recaptchaTokenPoller = null;
            }
            this.recaptchaTokenResolver = null;
            this.recaptchaTokenRejecter = null;
            reject(new Error("Timeout obteniendo token de reCAPTCHA"));
          }, 120000);
        });

        // Ejecutar reCAPTCHA invisible
        window.grecaptcha.execute(this.recaptchaWidgetId);

        return await tokenPromise;
      } catch (error) {
        console.error("Error al obtener token de reCAPTCHA:", error);
        this.$fun.alert("No se pudo validar reCAPTCHA. Verifica bloqueadores/extensiones y vuelve a intentar.", "error");
        return null;
      } finally {
        if (this.recaptchaTokenPoller) {
          clearInterval(this.recaptchaTokenPoller);
          this.recaptchaTokenPoller = null;
        }
      }
    },
    
    // ==================== CORE METHODS ====================
    
    async loadConvocatoria() {
      const uuid = this.$route.params.uuid;
      if (!uuid) return;
      this.loading = true;
      try {
        const response = await MassiveService.byUUID(uuid);
        if (response.status === 200) {
          this.massiveDetail = response.data;
          this.form.MrcID = response.data.MrcID;
          await this.loadCargos(response.data.CmpID);
        }
      } catch (error) {
        this.massiveDetail = null;
      } finally {
        this.loading = false;
      }
    },
    
    async loadCargos(cmpID) {
      const response = await MassiveService.GetAvailablePositions(cmpID);
      if (response.status === 200) this.positions = response.data;
    },
    
    async submit() {
      if (this.isSubmitted) {
        this.$fun.alert("Tu postulación ya fue registrada para esta campaña.", "info");
        return;
      }

      if (!this.personData.PrsDocumentNumber || this.personData.PrsDocumentNumber.length !== 8) {
        this.$fun.alert("DNI debe tener 8 dígitos", "warning");
        return;
      }
      if (!this.personData.NtpName || !this.personData.NtpPaternalSurname || !this.personData.NtpMaternalSurname) {
        this.$fun.alert("Nombres y apellidos son requeridos", "warning");
        return;
      }
      if (!this.personData.NtpBirthDate) {
        this.$fun.alert("Fecha de nacimiento requerida", "warning");
        return;
      }
      if (!this.personData.PpnNumberPhone || !/^\d{9}$/.test(this.personData.PpnNumberPhone)) {
        this.$fun.alert("Teléfono debe tener 9 dígitos", "warning");
        return;
      }
      if (!this.personData.PemEmail || !/.+@.+\..+/.test(this.personData.PemEmail)) {
        this.$fun.alert("Email inválido", "warning");
        return;
      }
      if (!this.personData.PadAddress) {
        this.$fun.alert("Dirección requerida", "warning");
        return;
      }

      const birthDate = new Date(this.personData.NtpBirthDate);
      const today = new Date();
      const age = today.getFullYear() - birthDate.getFullYear();
      if (age < 18 || (age === 18 && today < new Date(birthDate.setFullYear(birthDate.getFullYear() + 18)))) {
        this.$fun.alert("Debes ser mayor de 18 años", "warning");
        return;
      }

      if (!this.selectedPositions.length) {
        this.$fun.alert("Selecciona al menos un cargo", "warning");
        return;
      }
      if (this.selectedPositions.length > 3) {
        this.$fun.alert("Solo puedes seleccionar hasta 3 cargos", "warning");
        return;
      }

      this.saving = true;
      try {
        const recaptchaToken = await this.getRecaptchaToken();
        if (!recaptchaToken) return;
        
        this.form.PositionIDsJSON = JSON.stringify(this.selectedPositions);
        const payload = {
          MrcID: this.form.MrcID,
          PrsDocumentNumber: this.personData.PrsDocumentNumber.trim(),
          NtpName: this.personData.NtpName,
          NtpPaternalSurname: this.personData.NtpPaternalSurname,
          NtpMaternalSurname: this.personData.NtpMaternalSurname,
          NtpBirthDate: this.personData.NtpBirthDate,
          TypeSex: this.personData.TypeSex,
          PpnNumberPhone: this.personData.PpnNumberPhone,
          PemEmail: this.personData.PemEmail,
          PadAddress: this.personData.PadAddress,
          PositionIDsJSON: this.form.PositionIDsJSON,
        };

        await PublicRecruitmentService.publicSave(payload, recaptchaToken);
        this.isSubmitted = true;
        this.$fun.alert("Postulación enviada", "success");
      } catch (error) {    
        console.log("Error al enviar postulación:", error);    
        const message =
          error?.response?.data?.Message ||
          error?.response?.data ||
          error?.message ||
          "No se pudo enviar";
        if (typeof message === "string" && message.includes("Ya existe una postulación")) {
          this.isSubmitted = true;
        }
        this.$fun.alert(message, "warning");
      } finally {
        this.saving = false;
      }
    },
  },
};
</script>

<style scoped>
@import url("https://fonts.googleapis.com/css2?family=Fraunces:wght@600&family=Manrope:wght@400;600;700&display=swap");

.pub-page {
  --ink: #1f2937;
  --muted: #6b7280;
  background: radial-gradient(circle at top left, #fef3c7 0%, #f8fafc 55%, #f1f5f9 100%);
  min-height: 100vh;
  padding: 28px 20px;
  font-family: "Manrope", sans-serif;
  color: var(--ink);
}

.pub-hero {
  background: linear-gradient(120deg, #0f172a, #2d3748);
  color: #f8fafc;
  padding: 22px 26px;
  border-radius: 18px;
  margin-bottom: 18px;
}

.pub-hero__kicker {
  text-transform: uppercase;
  letter-spacing: 0.12em;
  font-size: 0.7rem;
  color: rgba(248, 250, 252, 0.65);
}

.pub-hero__title {
  font-family: "Fraunces", serif;
  font-size: 1.8rem;
  margin: 6px 0 4px;
}

.pub-hero__subtitle {
  margin: 0;
  color: rgba(248, 250, 252, 0.65);
}

.pub-container {
  max-width: 1100px;
}

.pub-card {
  border-radius: 18px;
  border: 1px solid #e2e8f0;
}

.pub-loading {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 10px;
  padding: 24px 0;
}

.pub-empty {
  text-align: center;
  padding: 20px 0;
  color: var(--muted);
}

.pub-info {
  display: grid;
  gap: 10px;
  background: #f1f5f9;
  padding: 14px;
  border-radius: 12px;
  margin-bottom: 16px;
}

.pub-info span {
  display: block;
  font-size: 0.75rem;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  color: var(--muted);
}

.pub-actions {
  display: flex;
  justify-content: flex-end;
  margin-top: 16px;
}

.pub-person-ok {
  width: 100%;
  background: #ecfdf5;
  border: 1px solid #a7f3d0;
  border-radius: 10px;
  padding: 10px 12px;
  color: #065f46;
}

.pub-person-pending {
  width: 100%;
  background: #fff7ed;
  border: 1px solid #fed7aa;
  border-radius: 10px;
  padding: 10px 12px;
  color: #9a3412;
}

.pub-step-title {
  margin-bottom: 16px;
  color: #1f2937;
  font-weight: 600;
  font-size: 1.15rem;
}

#recaptcha-container {
  position: fixed;
  bottom: 20px;
  right: 20px;
  z-index: 9999;
}
</style>
