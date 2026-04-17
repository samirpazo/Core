<template>
  <v-container class="py-6">
    <v-row justify="center">
      <v-col cols="12" md="6">
        <v-card class="pa-4" outlined>
          <h2 class="mb-4">Generar QR por DNI</h2>

          <!-- Input DNI -->
          <s-text
            v-model="dni"
            label="Ingrese DNI"
            prepend-inner-icon="mdi-card-account-details"
            @keyupEnter="consultarBackend"
          />

          <!-- Botón consultar -->
          <v-btn
            color="primary"
            class="mt-3"
            :loading="loading"
            @click="consultarBackend"
          >
            <v-icon left>mdi-magnify</v-icon>
            Consultar y Generar QR
          </v-btn>

          <!-- Resultado -->
          <div v-if="qrData" class="text-center mt-6">
            <!-- Recuadro blanco -->
            <div
              class="qr-box"
              ref="qrBox"
            >
              <qrcode-vue
                :value="qrData"
                :size="250"
                level="Q"
                render-as="svg"
                ref="qrComponent"
              />
            </div>
            <div class="mt-4" style="font-size: 16px; font-weight: bold;">
              {{ this.NtpFullName }}
            </div>

            <div class="container text-center gap-3 mt-6">
              <div class="row">
                <div class="col text-center">
                  <v-btn color="success" outlined @click="downloadSVG">
                    <v-icon left small>mdi-download</v-icon> Descargar SVG
                  </v-btn>
                </div>
                <div class="col text-center">
                  <v-btn color="success" outlined @click="downloadPNG">
                    <v-icon left small>mdi-download</v-icon> Descargar PNG
                  </v-btn>
                </div>
                <div class="col text-center">
                  <v-btn color="info" outlined @click="copiarQR">
                    <v-icon left small>mdi-content-copy</v-icon> Copiar QR
                  </v-btn>
                </div>
                <div class="col text-center">
                  <v-btn color="info" outlined @click="printQR">
                    <v-icon left small>mdi-printer</v-icon> Imprimir QR
                  </v-btn>
                </div>
              </div>
            </div>
          </div>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<script>
import QrcodeVue from "qrcode.vue";
import HmnQRGeneratorService from "@/services/HumanResource/AriSunshine/HmnQRGeneratorService";

export default {
  name: "DniQrGenerator",
  components: { QrcodeVue },
  data() {
    return {
      dni: "",
      qrData: null,
      loading: false,
      text: "",
      NtpFullName: ""
    };
  },
  methods: {
    svgToDataURL(svgElement) {
      const svgString = new XMLSerializer().serializeToString(svgElement);
      const decoded = unescape(encodeURIComponent(svgString));
      const base64 = btoa(decoded);
      return `data:image/svg+xml;base64,${base64}`;
    },
    printQR() {
				console.log('imprimir ', this.qrData);
        // const qrElement = this.$refs.qrComponent?.$el?.querySelector("svg");
				//console.log("printQR", this.selectedWeighed[0], this.RcfGngID);
        var qrContainer = this.$refs.qrComponent?.$el?.querySelector("svg");
        var img = this.svgToDataURL(qrContainer);

				var Pagelink = "about:blank";
				var pwa = window.open(Pagelink, "_new");
				pwa.document.open();
				pwa.document.write(
					"<html><head><scri" +
						"pt>function step1(){\n" +
						"setTimeout('step2()', 2);}\n" +
						"function step2(){window.print();window.close()}\n" +
						"</scri" +
						"pt><style media='print'> table tr td{ padding: 4px; }  @media print  { @page { margin-left: 0.5cm; {} </style></head><body onload='step1()'> \n" +
						"<div style='margin-top:100px '  class='col col-12 justify-center'>",
				);
        
				pwa.document.write("<br><div ><table border='1' style='border-collapse: collapse;'>");

				pwa.document.write("<tr><td colspan='2' style='text-align:center;'><img  width='200px'src='https://www.sunshineperu.com/img/logo.svg'alt='User Image'ref='userImage'/></td></tr>");
				pwa.document.write("<tr><td colspan='2'> ");
				pwa.document.write("<img alt='Scan me!' style='display: block;' src='" + img + "'/>");
				pwa.document.write(" </td></tr>");
				pwa.document.write(
					"<tr><td style='text-align:center;' colspan='2'>" + this.NtpFullName + " </td></tr>",
				);
        
        pwa.document.write("</table></div>");
				pwa.document.write("</div></body></html>");
				pwa.document.close();
			},

    async consultarBackend() {
      console.log("consultarBackend", this.dni);
      if (!this.dni || this.dni.length < 8 || this.dni.trim() == "") return;

      try {
        this.loading = true;

        // Simulación de backend (cambia por tu API real)

        await HmnQRGeneratorService.list({ PrsDocumentNumber: this.dni }, this.$fun.getUserID())
        .then(response => {
          if (response.status == 200) {
            console.log(response.data);
            this.text = response.data.Text || "";
            this.NtpFullName = response.data.NtpFullName || "";
          }
        });

        // Encriptar con tu función global
        this.qrData = this.$fun.encrypt(this.text.trim());
      } catch (err) {
        console.error("Error consultando backend:", err);
      } finally {
        this.loading = false;
      }
    },

    downloadSVG() {
      const qrElement = this.$refs.qrComponent?.$el?.querySelector("svg");
      if (!qrElement) return;

      const svgData = new XMLSerializer().serializeToString(qrElement);
      const svgBlob = new Blob([svgData], { type: "image/svg+xml;charset=utf-8" });

      this.downloadFile(svgBlob, "qr-code.svg");
    },

    downloadPNG() {
      const qrElement = this.$refs.qrComponent?.$el?.querySelector("svg");
      if (!qrElement) return;

      const canvas = document.createElement("canvas");
      const ctx = canvas.getContext("2d");
      const img = new Image();

      const svgData = new XMLSerializer().serializeToString(qrElement);
      const svgBlob = new Blob([svgData], { type: "image/svg+xml;charset=utf-8" });
      const svgUrl = URL.createObjectURL(svgBlob);

      img.onload = () => {
        // fondo blanco con padding
        const padding = 10;
        canvas.width = 250 + padding * 2;
        canvas.height = 250 + padding * 2;

        ctx.fillStyle = "#FFFFFF"; // fondo blanco #FFFFFF
        ctx.fillRect(0, 0, canvas.width, canvas.height);

        ctx.drawImage(img, padding, padding, 250, 250);

        canvas.toBlob((blob) => {
          this.downloadFile(blob, "qr-code.png");
        }, "image/png");

        URL.revokeObjectURL(svgUrl);
      };

      img.src = svgUrl;
    },

    downloadFile(blob, filename) {
      const url = URL.createObjectURL(blob);
      const link = document.createElement("a");
      link.href = url;
      link.download = filename;
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      URL.revokeObjectURL(url);
    },

    copiarQR() {
      const qrElement = this.$refs.qrComponent?.$el?.querySelector("svg");
      if (!qrElement) return;

      const canvas = document.createElement("canvas");
      const ctx = canvas.getContext("2d");
      const img = new Image();

      const svgData = new XMLSerializer().serializeToString(qrElement);
      const svgBlob = new Blob([svgData], { type: "image/svg+xml;charset=utf-8" });
      const svgUrl = URL.createObjectURL(svgBlob);

      img.onload = async () => {
        const padding = 10;
        canvas.width = 250 + padding * 2;
        canvas.height = 250 + padding * 2;

        ctx.fillStyle = "#FFFFFF";
        ctx.fillRect(0, 0, canvas.width, canvas.height);

        ctx.drawImage(img, padding, padding, 250, 250);

        canvas.toBlob(async (blob) => {
          try {
            await navigator.clipboard.write([
              new ClipboardItem({
                "image/png": blob
              })
            ]);
            this.$fun.alert("¡QR copiado al portapapeles!", "success");
          } catch (err) {
            console.error("Error al copiar QR:", err);
            this.$fun.alert("No se pudo copiar el QR 😢", "error");
          }
        }, "image/png");

        URL.revokeObjectURL(svgUrl);
      };

      img.src = svgUrl;
    }
  },
};
</script>

<style scoped>
.qr-box {
  display: inline-block;
  padding: 10px;
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 6px rgba(0, 0, 0, 0.15);
}
</style>