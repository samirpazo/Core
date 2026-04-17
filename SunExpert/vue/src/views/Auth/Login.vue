<template>
  <v-main wrap class="background">
    <!-- Copos de nieve -->
    <!-- <div v-once>

      <div class="snowflake" v-for="n in 30" :key="n" :style="getSnowflakeStyle()">❆</div>
    </div> -->
    <v-container class="justify-center" fill-height>
      <change-password
        :user="user"
        :userName="UsrName"
        @close="close()"
        v-if="showChangePassword"
      />
      <v-row class="justify-center">
        <v-col xs="12" sm="8" md="6" lg="4">
          <v-card
            light
            class="px-12 py-10"
            style="box-shadow: 0 0px 0px 0 !important"
          >
            <v-card
              color="primary"
              elevation="0"
              dark
              class="py-5 mb-n5"
              style="top: -65px"
            >
              <div
                class="text-center"
                style="font-size: 32px; font-weight: 350"
              >
                <b>Sun</b>Expert
              </div>
            </v-card>
            <v-card-subtitle class="text-center">
              <strong> Ingrese sus Credenciales</strong>
            </v-card-subtitle>
            <v-card-text>
              <s-text
                v-model="UsrName"
                ref="UsrName"
                label="Nombre de Usuario"
                class="px-2"
              >
                <template v-slot:prepend-inner>
                  <v-icon class="py-1">mdi mdi-account</v-icon>
                </template>
              </s-text>
              <s-text
                v-model="UsrPassword"
                :type="visiblePassword ? 'text' : 'password'"
                ref="UsrPassword"
                label="Contraseña"
                class="px-2 mt-2"
                @keyupEnter="validateUser()"
                @click:append="visiblePassword = !visiblePassword"
              >
                <template v-slot:prepend-inner>
                  <v-icon class="py-1">mdi mdi-lock</v-icon>
                </template>
                <template v-slot:append>
                  <v-icon
                    class="py-1"
                    @click="visiblePassword = !visiblePassword"
                    >{{ visiblePassword ? "mdi-eye" : "mdi-eye-off" }}</v-icon
                  >
                </template>
              </s-text>
              <!-- reCAPTCHA v3 es invisible, no requiere renderizado aquí -->
            </v-card-text>
            <v-card-actions class="justify-center">
              <v-btn
                block
                color="primary"
                :loading="validatingUser"
                :disabled="validatingUser"
                @click="validateUser()"
              >
                Iniciar Sesión
              </v-btn>
              <!-- 🎅 🎁 -->
            </v-card-actions>
          </v-card>
        </v-col>
      </v-row>
    </v-container>
  </v-main>
</template>

<script>
import _sAuth from "@/services/AuthService";
import ChangePassword from "@/views/Auth/ChangePassword";

export default {
  components: { ChangePassword },
  data: () => ({
    user: null,
    showChangePassword: false,
    UsrName: "",
    UsrPassword: "",
    visiblePassword: false,
    validatingUser: false,
    recaptchaSiteKey: process.env.VUE_APP_RECAPTCHA_SITE_KEY_V3,
    recaptchaActive: 0, // Cambiar a 0 para desactivar reCAPTCHA en local
  }),
  methods: {
    close() {
      this.showChangePassword = false;
      this.validatingUser = false;
    },
    loadRecaptcha() {
      return new Promise((resolve) => {
        if (
          typeof window.grecaptcha !== "undefined" &&
          window.grecaptcha.execute
        ) {
          resolve();
        } else {
          const script = document.createElement("script");
          script.src = `https://www.google.com/recaptcha/api.js?render=${this.recaptchaSiteKey}`;
          script.onload = resolve;
          document.head.appendChild(script);
        }
      });
    },
    async validateUser() {
      this.validatingUser = true;

      if (this.UsrName.length > 0 && this.UsrPassword.length > 0) {
        try {
          let token = "";
          if (this.recaptchaActive === 1) {
            await this.loadRecaptcha();
            token = await new Promise((resolve) => {
              window.grecaptcha.ready(() => {
                window.grecaptcha
                  .execute(this.recaptchaSiteKey, { action: "login" })
                  .then(resolve);
              });
            });
          }

          let encryptPassword = this.$fun.encrypt(this.UsrPassword);

          _sAuth
            .login(this.UsrName, encryptPassword, token)
            .then((response) => {
              if (response.status == 200) {
                this.user = response.data.user;

                // localStorage.clear();
                const keepKeys = [
                  "recordateFilters",
                  "processInitial",
                  "notFireWorks",
                  "animate5Years",
                  "filterDoll",
                  "managementReportTheme",
                  "vacationControlTheme",
                  "workerHistoryTheme",
                ];
                const preserved = {};
                keepKeys.forEach((key) => {
                  const value = localStorage.getItem(key);
                  if (value !== null) preserved[key] = value;
                });
                localStorage.clear();
                Object.keys(preserved).forEach((key) => {
                  localStorage.setItem(key, preserved[key]);
                });
                localStorage.setItem("token", response.data.token);
                localStorage.setItem("UsrID", response.data.user.UsrID);
                localStorage.setItem("UsrName", response.data.user.UsrName);
                localStorage.setItem(
                  "SignatureBase64",
                  response.data.user.SignatureBase64 || "",
                );
                localStorage.setItem("isIdle", false);
                localStorage.setItem(
                  "TimeToken",
                  response.data.tokenRefresh * 60000 - 60000,
                );
                localStorage.setItem(
                  "TimeTokenCount",
                  response.data.tokenRefresh * 60000 - 60000,
                );

                if (response.data.user.UsrPasswordChange == 0) {
                  this.$router.replace("/");
                } else this.showChangePassword = true;
              }
            })
            .catch((error) => {
              this.validatingUser = false;
            });
        } catch (e) {
          this.validatingUser = false;
          if (this.$fun && this.$fun.alert) {
            this.$fun.alert("Error al validar reCAPTCHA.", "error");
          }
        }
      } else this.validatingUser = false;
    },
    getSnowflakeStyle() {
      const left = Math.random() * 100; // Posición horizontal aleatoria (0% a 100%)
      const duration = 5 + Math.random() * 5; // Tiempo de caída aleatorio (5s a 10s)
      const delay = Math.random() * 4; // Retraso inicial aleatorio (0s a 5s)
      const size = 12 + Math.random() * 10; // Tamaño del copo (15px a 25px)

      return {
        left: `${left}%`, // Posición inicial horizontal
        animationDuration: `${duration}s`, // Duración de la caída
        animationDelay: `${delay}s`, // Retraso inicial
        fontSize: `${size}px`, // Tamaño del copo
      };
    },
  },
  mounted() {
    this.$refs.UsrName.focus();
    // this.UsrName = process.env.BASE_URL_VUE;
  },
};
</script>
<style scoped>
html {
  overflow: hidden;
}

.background {
  height: 100vh;
  width: 100vw;
  background-repeat: no-repeat;
  overflow: hidden;
  /* Evita que los copos se desborden */
  position: relative;
  /* Necesario para que los copos se alineen correctamente */
  /* Indicamos que no se repetira */
  background-size: cover !important;
  /* Encajamos la imagen al 100% del ancho */
  background-attachment: fixed !important;
  background-position: center !important;
  /* Establecemos una posicion fija para la imagen */
  /* background-image: linear-gradient( to top, rgba(0, 0, 0, 0.3), rgba(0, 0, 0, 0)), url("./../assets/SunshineWallpaper.jpg"); */
  background-image: url("../../assets/SunExpertWallpaper.jpg");
}

/* Copos de nieve */
.snowflake {
  position: fixed;
  top: -10px;
  font-size: 24px;
  color: white;
  opacity: 0.8;
  animation: fall-and-sway 5s linear infinite;
  z-index: -1;
  pointer-events: none;
}

.v-main {
  position: relative;
  z-index: 1;
}

@keyframes fall-and-sway {
  0% {
    transform: translateY(-10vh) translateX(0);
    /* Empieza ligeramente fuera de la pantalla y sin desplazamiento horizontal */
  }

  2% {
    transform: translateY(2vh) translateX(4px);
    /* Caída inicial con balanceo hacia la derecha */
  }

  20% {
    transform: translateY(20vh) translateX(8px);
    /* Caída inicial con balanceo hacia la derecha */
  }

  40% {
    transform: translateY(40vh) translateX(-8px);
    /* Balanceo hacia la izquierda */
  }

  60% {
    transform: translateY(60vh) translateX(12px);
    /* Balanceo hacia la derecha */
  }

  80% {
    transform: translateY(80vh) translateX(-12px);
    /* Balanceo hacia la izquierda */
  }

  100% {
    transform: translateY(100vh) translateX(0);
    /* Finaliza en el fondo de la pantalla sin desplazamiento horizontal */
  }
}
</style>
