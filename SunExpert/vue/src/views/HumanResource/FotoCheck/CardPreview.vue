<template>
  <v-card>
    <v-card-title>
      Previsualización de tarjetas
      <v-spacer></v-spacer>
      <v-btn icon @click="$emit('close')">
        <v-icon>mdi-close</v-icon>
      </v-btn>
    </v-card-title>

    <v-card-text>
      <div class="preview-container">
        <div class="item" v-for="c in cards" :key="c.dni">
          <div class="card-wrapper">
            <img :src="c.front" class="card-img" alt="Fotocheck frontal" />
            <img
              :src="c.back"
              class="card-img"
              alt="Fotocheck reverso"
              style="margin-left: 15px"
            />
          </div>
        </div>
      </div>
    </v-card-text>

    <v-card-actions>
      <v-btn color="success" @click="downloadAll" :loading="downloading">
        <v-icon left>mdi-download</v-icon>
        Descargar Img
      </v-btn>
      <!-- <v-btn color="primary" @click="printCards">
        <v-icon left>mdi-printer</v-icon>
        Imprimir
      </v-btn> -->
      <v-spacer></v-spacer>
      <v-btn color="purple" dark @click="printPhysicalCards" :loading="sending">
        <v-icon left>mdi-printer-3d</v-icon>
        Imprimir
      </v-btn>
      <!-- <v-btn color="info" @click="sendToEndpoint" :loading="sending">
        <v-icon left>mdi-cloud-upload</v-icon>
        Guardar en servidor
      </v-btn> -->
    </v-card-actions>
  </v-card>
</template>

<script>
import _sCardService from "@/services/HumanResource/CardService";

export default {
  props: ["cards"],

  data() {
    return {
      downloading: false,
      sending: false,
    };
  },

  methods: {
    async downloadAll() {
      this.downloading = true;

      for (let c of this.cards) {
        await this.delay(200); // Pequeño delay entre descargas
        const link = document.createElement("a");
        link.href = c.front;
        link.download = `fotocheck_${c.dni}_front.png`;
        link.click();

        if (c.back) {
          await this.delay(200);
          const linkBack = document.createElement("a");
          linkBack.href = c.back;
          linkBack.download = `fotocheck_${c.dni}_back.png`;
          linkBack.click();
        }
      }

      this.downloading = false;
    },

    printCards() {
      const win = window.open("", "_blank");
      let html = `
        <html>
          <head>
            <title>Imprimir Fotochecks</title>
            <style>
              body { 
                margin: 0; 
                padding: 20px; 
                display: flex; 
                flex-wrap: wrap; 
                gap: 20px;
                justify-content: center;
              }
              .card-container {
                page-break-inside: avoid;
                text-align: center;
                display: flex;
                gap: 15px;
              }
              .card-side {
                text-align: center;
              }
              img { 
                width: 300px; 
                height: 500px;
                border-radius: 12px;
                box-shadow: 0 2px 8px rgba(0,0,0,0.1);
              }
              .card-info {
                margin-top: 10px;
                font-family: Arial, sans-serif;
              }
              .label {
                font-size: 11px;
                color: #666;
                margin-bottom: 5px;
                text-transform: uppercase;
              }
            </style>
          </head>
          <body>
      `;

      this.cards.forEach((c) => {
        html += `
          <div class="card-container">
            <div class="card-side">
              <div class="label">Frontal</div>
              <img src="${c.front}" />
            </div>
        `;

        if (c.back) {
          html += `
            <div class="card-side">
              <div class="label">Reverso</div>
              <img src="${c.back}" />
            </div>
          `;
        }

        html += `
            <div class="card-info">
              <strong>${c.data.NtpName} ${c.data.NtpSurName}</strong><br>
              DNI: ${c.dni}
            </div>
          </div>
        `;
      });

      html += `
          </body>
        </html>
      `;

      win.document.write(html);
      win.document.close();

      setTimeout(() => {
        win.print();
      }, 500);
    },

    async sendToEndpoint() {
      this.sending = true;

      try {
        // Convertir imágenes a BMP y preparar datos
        const cardsData = [];

        for (let c of this.cards) {
          const frontBmp = await this.convertToBmp(c.front);
          const backBmp = c.back ? await this.convertToBmp(c.back) : null;

          cardsData.push({
            PrsDocumentNumber: c.dni,
            FrontImage: frontBmp,
            BackImage: backBmp,
          });
        }

        // Enviar al servidor para guardar e imprimir
        const response = await _sCardService.saveResources({
          cards: cardsData,
          userId: this.$fun.getUserID(),
        });

        if (response.status === 200) {
          this.$fun.alert("Fotochecks guardados correctamente", "success");
          this.$emit("uploaded", response.data);
          this.$emit("close");
        }
      } catch (error) {
        console.error("Error enviando fotochecks:", error);
        this.$fun.alert(
          "Error al enviar los fotochecks: " + (error.message || "Error desconocido"),
          "error"
        );
      } finally {
        this.sending = false;
      }
    },

    async convertToBmp(base64Png) {
      return new Promise((resolve) => {
        const img = new Image();
        img.src = base64Png;
        img.onload = () => {
          const canvas = document.createElement("canvas");
          canvas.width = img.width;
          canvas.height = img.height;

          const ctx = canvas.getContext("2d");
          ctx.drawImage(img, 0, 0);

          // Convertir a BMP usando encodeBmp
          const bmpBase64 = this.encodeBmpToBase64(canvas);
          resolve(bmpBase64);
        };
      });
    },

    encodeBmpToBase64(canvas) {
      const w = canvas.width;
      const h = canvas.height;

      const ctx = canvas.getContext("2d");
      const imgData = ctx.getImageData(0, 0, w, h);
      const pixels = imgData.data;

      const rowBytes = Math.floor((24 * w + 31) / 32) * 4;
      const pixelArraySize = rowBytes * h;
      const fileSize = 54 + pixelArraySize;

      const buffer = new ArrayBuffer(fileSize);
      const dv = new DataView(buffer);

      // Header BM
      dv.setUint8(0, "B".charCodeAt(0));
      dv.setUint8(1, "M".charCodeAt(0));
      dv.setUint32(2, fileSize, true);
      dv.setUint32(10, 54, true);

      // Info header
      dv.setUint32(14, 40, true);
      dv.setUint32(18, w, true);
      dv.setUint32(22, -h, true); // Negativo para top-down
      dv.setUint16(26, 1, true);
      dv.setUint16(28, 24, true);

      // Pixel data
      let pos = 54;
      let padding = rowBytes - w * 3;

      for (let i = 0; i < pixels.length; i += 4) {
        dv.setUint8(pos++, pixels[i + 2]); // B
        dv.setUint8(pos++, pixels[i + 1]); // G
        dv.setUint8(pos++, pixels[i]); // R

        if ((i / 4 + 1) % w === 0) {
          for (let p = 0; p < padding; p++) dv.setUint8(pos++, 0);
        }
      }

      // Convertir a Base64
      const uint8Array = new Uint8Array(buffer);
      let binary = "";
      for (let i = 0; i < uint8Array.length; i++) {
        binary += String.fromCharCode(uint8Array[i]);
      }
      return btoa(binary);
    },

    async printPhysicalCards() {
      this.sending = true;

      try {
        // Crear FormData para envío multipart
        const formData = new FormData();

        // Agregar nombre de impresora
        formData.append("PrinterName", "Evolis Primacy 2");

        // Convertir y agregar cada tarjeta
        for (let i = 0; i < this.cards.length; i++) {
          const c = this.cards[i];

          // Convertir imágenes a BMP y crear blobs
          const frontBmp = await this.convertToBmp(c.front);
          const frontBlob = this.base64ToBlob(frontBmp, "image/bmp");

          // Agregar datos del trabajador y imagen frontal
          formData.append(`Cards[${i}].PrsDocumentNumber`, c.dni);
          formData.append(`Cards[${i}].FrontImage`, frontBlob, `${c.dni}_front.bmp`);

          // Agregar imagen trasera si existe
          if (c.back) {
            const backBmp = await this.convertToBmp(c.back);
            const backBlob = this.base64ToBlob(backBmp, "image/bmp");
            formData.append(`Cards[${i}].BackImage`, backBlob, `${c.dni}_back.bmp`);
          }
        }

        // Enviar a impresora física Evolis
        const response = await _sCardService.printPhysical(formData);
        console.log("Response de impresión física:", response);

        if (response.status === 200) {
          this.$fun.alert(
            `${this.cards.length} tarjeta(s) enviadas a la impresora Evolis`,
            "success"
          );
        }
      } catch (error) {
        console.error("Error imprimiendo:", error);
        this.$fun.alert(
          "Error al imprimir: " + (error.message || "Error desconocido"),
          "error"
        );
      } finally {
        this.sending = false;
      }
    },

    delay(ms) {
      return new Promise((resolve) => setTimeout(resolve, ms));
    },

    base64ToBlob(base64, contentType = "") {
      // Convertir Base64 a Blob para FormData
      const byteCharacters = atob(base64);
      const byteArrays = [];

      for (let offset = 0; offset < byteCharacters.length; offset += 512) {
        const slice = byteCharacters.slice(offset, offset + 512);
        const byteNumbers = new Array(slice.length);

        for (let i = 0; i < slice.length; i++) {
          byteNumbers[i] = slice.charCodeAt(i);
        }

        const byteArray = new Uint8Array(byteNumbers);
        byteArrays.push(byteArray);
      }

      return new Blob(byteArrays, { type: contentType });
    },
  },
};
</script>

<style scoped>
.preview-container {
  display: flex;
  flex-wrap: wrap;
  gap: 30px;
  justify-content: center;
  padding: 20px;
}

.item {
  text-align: center;
  display: flex;
  flex-direction: column;
  gap: 10px;
  align-items: center;
}

.card-wrapper {
  position: relative;
  margin-bottom: 10px;
}

.card-img {
  width: 300px;
  height: 500px;
  border-radius: 16px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  transition: transform 0.2s;
}

.card-img:hover {
  transform: scale(1.02);
}

.card-label {
  position: absolute;
  top: 10px;
  right: 10px;
  background: rgba(255, 107, 53, 0.9);
  color: white;
  padding: 4px 12px;
  border-radius: 12px;
  font-size: 10px;
  font-weight: bold;
}

.card-label-back {
  background: rgba(107, 164, 58, 0.9);
}

.worker-info {
  margin-top: 12px;
  padding: 12px;
  background: #f8f9fa;
  border-radius: 8px;
}

.dni {
  font-weight: bold;
  font-size: 15px;
  color: #333;
  margin-bottom: 4px;
}

.sub-info {
  font-size: 12px;
  color: #666;
  margin-top: 2px;
}
</style>
