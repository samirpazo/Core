<template>
  <div class="d-flex align-center flex-column">
    <v-card>
      <!-- Toolbar superior -->
      <s-toolbar
        label="Requerimiento de Personal - Formato PDF"
        dark
        :color="'#04abc5'"
        close
        @close="$emit('close')"
        class="mb-4"
      />

      <v-card-title style="font-size: small">
        <v-row>
          <v-col align="right">
            <!-- Impresión rápida directa -->
            <v-btn
              fab
              style="margin-right: 10px"
              x-small
              color="success"
              @click="printDirectly()"
              title="Imprimir directamente"
            >
              <v-icon medium>mdi-printer-check</v-icon>
            </v-btn>
            <!-- Descargar/Imprimir PDF -->
            <!-- <v-btn
              fab
              style="margin-right: 10px"
              x-small
              color="warning"
              @click="downloadPdf(1)"
              title="Descargar PDF"
            >
              <v-icon medium>mdi-file-pdf-box</v-icon>
            </v-btn> -->
          </v-col>
        </v-row>
      </v-card-title>

      <!-- Generador de PDF -->
      <vue-html2pdf
        :show-layout="true"
        :float-layout="false"
        :enable-download="false"
        :preview-modal="false"
        :filename="pdfFileName"
        :paginate-elements-by-height="60"
        :pdf-quality="2"
        pdf-format="a4"
        pdf-orientation="portrait"
        pdf-content-width="725px"
        :manual-pagination="true"
        :margin="0.0"
        :htmlToPdfOptions="htmlToPdfOptions"
        @beforeDownload="beforeDownload($event)"
        @progress="onProgress($event)"
        ref="html2Pdf"
      >
        <section slot="pdf-content" style="margin: 0">
          <div class="formato-container">
            <div class="formato-requerimiento">
              <div class="page">
                <!-- ENCABEZADO -->
                <table class="header-table">
                  <tr>
                    <td
                      style="
                        width: 25%;
                        vertical-align: middle;
                        text-align: left;
                        border: none;
                        padding: 10px;
                      "
                    >
                      <img
                        src="/static/logo_sp.png"
                        alt="Logo Sunshine"
                        style="width: 120px; height: auto"
                      />
                    </td>
                    <td
                      style="
                        width: 45%;
                        text-align: center;
                        vertical-align: middle;
                        border: none;
                      "
                    >
                      <div class="title">REQUERIMIENTO DE PERSONAL</div>
                      <!-- <div style="font-size: 9pt; margin-top: 4px;">Formato de Solicitud de Personal</div> -->
                    </td>
                    <td style="width: 30%; text-align: left; vertical-align: middle; border: none; padding: 8px; font-size: 8pt;">
                      <document-header-control
                        param-name="PdfHmnStaffingRequirement"
                        :default-data="defaultHeaderData"
                      />
                      <div style="font-size: 8pt;"><strong>PÁGINAS:</strong> 01 de 01</div>
                    </td>
                  </tr>
                </table>

                <!-- INFORMACIÓN DEL REQUERIMIENTO -->
                <v-divider style="margin: 8px 0"></v-divider>

                <table class="data-table">
                  <tr>
                    <td
                      colspan="4"
                      style="
                        background-color: #333;
                        color: white;
                        font-weight: bold;
                      "
                    >
                      <strong>INFORMACIÓN DEL REQUERIMIENTO</strong>
                    </td>
                  </tr>
                  <tr>
                    <td style="width: 25%; font-weight: bold">
                      <strong>Fecha de Tramite</strong>
                    </td>
                    <td style="width: 25%">
                      {{ $fun.formatDateView(requirement.SecCreate) }}
                    </td>
                    <td style="width: 25%; font-weight: bold">
                      <strong>Nº de Personal Requerido:</strong>
                    </td>
                    <td style="width: 25%">{{ requirement.ReqQuantity }}</td>
                  </tr>
                  <tr>
                    <td style="font-weight: bold">
                      <strong>Área:</strong>
                    </td>
                    <td>{{ requirement.AreName }}</td>
                    <td style="font-weight: bold">
                      <strong>Centro de Costo:</strong>
                    </td>
                    <td>{{ requirement.CceName }}</td>
                  </tr>
                  <tr>
                    <td colspan="1" style="font-weight: bold">
                      <strong>Nombre del Cargo:</strong>
                    </td>
                    <td colspan="3">{{ requirement.PstName }}</td>
                  </tr>
                  <tr>
                    <td style="font-weight: bold">
                      <strong>Motivo de Requerimiento:</strong>
                    </td>
                    <td colspan="3">
                      {{ requirement.TypeMotiveRequirementName }}
                    </td>
                  </tr>
                  <tr>
                    <td style="font-weight: bold">
                      <strong>Vigencia de Contrato:</strong>
                    </td>
                    <td colspan="3">
                      {{ $fun.formatDateView(requirement.ReqEndContract) }}
                    </td>
                  </tr>
                  <tr>
                    <td style="font-weight: bold">
                      <strong>Jefe Inmediato:</strong>
                    </td>
                    <td colspan="3">{{ requirement.PstParentName }}</td>
                  </tr>
                  <tr>
                    <td style="font-weight: bold; vertical-align: top">
                      <strong>Consideraciones del Perfil:</strong>
                    </td>
                    <td colspan="3">
                      <div v-html="formatPositionProfile(profileData)"></div>
                    </td>
                  </tr>
                  <tr v-show="$fun.isAdmin()">
                    <td
                      colspan="4"
                      style="
                        background-color: #333;
                        color: white;
                        font-weight: bold;
                      "
                    >
                      <strong>INFORMACIÓN POR RRHH</strong>
                    </td>
                  </tr>
                  <tr v-show="$fun.isAdmin()">
                    <td style="font-weight: bold">
                      <strong>Remuneración Básica:</strong>
                    </td>
                    <td colspan="3">
                      {{ formatCurrency($fun.decrypt(requirement.ReqEstBudget)) }}
                    </td>
                  </tr>
                  <tr v-show="$fun.isAdmin()">
                    <td style="font-weight: bold">
                      <strong>Régimen Laboral:</strong>
                    </td>
                    <td colspan="3">{{ requirement.TypeLaborRegimeName }}</td>
                  </tr>
                </table>

                <!-- FIRMAS Y SELLOS -->
                <div style="margin-top: 20px">
                  <p
                    style="
                      font-weight: bold;
                      text-align: center;
                      font-size: 10px;
                      margin-bottom: 12px;
                    "
                  >
                    FIRMAS DE APROBACIÓN
                  </p>

                  <table style="width: 100%; border-collapse: collapse">
                    <tr
                      v-for="(row, rowIndex) in approvedListChunked"
                      :key="`row-${rowIndex}`"
                    >
                      <td
                        v-for="(approval, index) in row"
                        :key="index"
                        style="
                          text-align: center;
                          vertical-align: top;
                          padding: 12px;
                          border-top: 1px solid #ddd;
                          width: 33.33%;
                        "
                      >
                        <img
                          v-if="approverSignatures[approval.PrsName]"
                          :src="approverSignatures[approval.PrsName]"
                          style="
                            max-width: 140px;
                            max-height: 60px;
                            border-bottom: 2px solid #333;
                            margin-bottom: 4px;
                          "
                        />
                        <div
                          v-else
                          style="
                            max-width: 140px;
                            height: 60px;
                            border-bottom: 2px solid #333;
                            margin-bottom: 4px;
                          "
                        ></div>

                        <!-- Datos de quién firmó -->
                        <div
                          style="
                            font-size: 8pt;
                            margin-top: 4px;
                            font-weight: bold;
                          "
                        >
                          {{ approval.PrsName }}
                        </div>
                        <div style="font-size: 7pt; color: #666">
                          {{ approval.PstName }}
                        </div>
                        <div
                          v-if="approval.RapApprovalDT"
                          style="
                            font-size: 7pt;
                            color: #333;
                            margin-top: 4px;
                            font-weight: 500;
                          "
                        >
                          Firmado:
                          {{ $fun.formatDateTimeView(approval.RapApprovalDT) }}
                        </div>
                      </td>
                    </tr>
                  </table>
                </div>

                <!-- PIE DE PÁGINA -->
                <div
                  style="
                    margin-top: 20px;
                    text-align: center;
                    font-size: 7pt;
                    color: #999;
                    border-top: 1px solid #ddd;
                    padding-top: 8px;
                  "
                >
                  <p>
                    Documento generado automáticamente el {{ currentDateTime }}
                  </p>
                  <p>
                    Este documento es de carácter confidencial y está reservado
                    solo para uso interno
                  </p>
                </div>
              </div>
            </div>
          </div>
        </section>
      </vue-html2pdf>
    </v-card>

    <!-- Overlay de progreso -->
    <v-overlay :value="uploading" opacity="0.3">
      <v-card class="pa-4" outlined>
        <v-progress-circular
          indeterminate
          color="primary"
        ></v-progress-circular>
        <p class="mt-3">Generando PDF... {{ progress }}%</p>
      </v-card>
    </v-overlay>
  </div>
</template>

<script>
import VueHtml2pdf from "vue-html2pdf";
import GenUploadFiles from "@/services/General/GenUploadFiles";
import DocumentHeaderControl from "@/components/Utils/DocumentHeaderControl.vue";
import _sStaffingRequirement from "@/services/HumanResource/RecruitmentSelection/HmnStaffingRequirement.js";
import _sApproval from "@/services/HumanResource/RecruitmentSelection/HmnRequirementApprovalService.js";
import _sGenPositionProfile from "@/services/General/GenPositionProfileService.js";

export default {
  name: "PdfHmnStaffingRequirement",
  components: {
    VueHtml2pdf,
    DocumentHeaderControl,
  },
  props: {
    reqId: {
      type: Number,
      required: true,
    },
  },
  data() {
    return {
      requirement: {},
      profileData: null,
      approvalList: [],
      approverSignatures: {}, // { 'NOMBRE': base64 } - mismo patrón que PdfClinicalHistory
      uploading: false,
      progress: 0,
      defaultHeaderData: {
        codigo: "SIG-ES-RH-FR-001",
        version: "04",
        fechaCreacion: "",
        ultimaRevision: "",
      },
      htmlToPdfOptions: {
        margin: 0,
        filename: "Requerimiento_Personal.pdf",
        image: { type: "jpeg", quality: 0.98 },
        html2canvas: { scale: 2, useCORS: true },
        jsPDF: { orientation: "portrait", unit: "mm", format: "a4" },
      },
    };
  },
  computed: {
    pdfFileName() {
      const doc = this.requirement?.ReqID || "Requerimiento";
      return `Requerimiento_${doc}.pdf`;
    },
    currentDate() {
      return new Date().toLocaleDateString("es-SV");
    },
    currentDateTime() {
      return new Date().toLocaleString("es-SV");
    },
    approvedList() {
      // Solo mostrar los que fueron aprobados (RapStatus = 4)
      return (this.approvalList || []).filter((a) => a.RapStatus === 4);
    },
    approvedListChunked() {
      // Dividir el array en grupos de 3 para mostrar máximo 3 firmas por fila
      const list = this.approvedList;
      const chunks = [];
      for (let i = 0; i < list.length; i += 3) {
        chunks.push(list.slice(i, i + 3));
      }
      return chunks;
    },
  },
  methods: {
    loadRequirement() {
      _sStaffingRequirement
        .byID(this.reqId, this.$fun.getUserID())
        .then((r) => {
          if (r.data) {
            this.requirement = r.data;
            this.loadProfileData(r.data.ReqPstID);
          }
        })
        .catch(() => {
          this.$fun.alert("Error al cargar el requerimiento", "error");
        });
    },
    loadProfileData(pstId) {
      if (!pstId) {
        this.profileData = null;
        return;
      }

      _sGenPositionProfile
        .getPositionProfileAll(pstId, this.$fun.getUserID())
        .then((r) => {
          this.profileData = r.data || null;
        })
        .catch(() => {
          this.profileData = null;
        });
    },
    loadApprovals() {
      _sApproval
        .byReqID(this.reqId, this.$fun.getUserID())
        .then((r) => {
          console.log("PdfHmnStaffingRequirement - Approvals loaded:", r.data);

          this.approvalList = r.data || [];
          // Cargar las firmas de los aprobadores
          this.loadSignatures();
        })
        .catch(() => {
          this.approvalList = [];
        });
    },
    async loadSignatures() {
      // Cargar las firmas de cada aprobador aprobado
      this.approverSignatures = {};

      // Filtrar solo por RapStatus = 4 (no depender de RapApprovalDT)
      const approvedApprovals = (this.approvalList || []).filter(
        (a) => a.RapStatus === 4
      );
      console.log("Approved approvals after filter:", approvedApprovals);

      for (const approval of approvedApprovals) {
        if (approval.PrsName) {
          try {
            const base64 = await GenUploadFiles.getFile(
              "routeSignatures",
              approval.PrsName,
              true
            );
            // Usar this.$set() para asegurar reactividad
            this.$set(this.approverSignatures, approval.PrsName, base64);
            console.log(`Firma cargada para ${approval.PrsName}`);
          } catch (error) {
            this.$fun.alert(
              `No se pudo cargar la firma de ${approval.PrsName}`,
              "warning"
            );
            console.warn(
              `No se encontró firma para ${approval.PrsName}:`,
              error
            );
          }
        }
      }
    },
    printDirectly() {
      // Imprimir directamente el contenido del formato de requerimiento
      const printContent = this.$el.querySelector(".formato-container");
      if (!printContent) {
        console.error("No se encontró el contenido a imprimir");
        return;
      }

      const printableClone = printContent.cloneNode(true);

      const printWindow = window.open("", "", "height=800,width=1200");
      printWindow.document.write(
        "<html><head><title>Requerimiento de Personal</title>"
      );
      printWindow.document.write(`
        <style>
          * { margin: 0; padding: 0; box-sizing: border-box; }
          body { font-family: Arial, sans-serif; }
          .formato-container { background-color: #fff; padding: 8px; }
          .formato-requerimiento { font-family: Arial, sans-serif; font-size: 9pt; }
          .page { padding: 12px; margin-bottom: 10px; background: white; page-break-after: always; }
          .page:last-child { page-break-after: auto; }
          .header-table, .data-table { width: 100%; border-collapse: collapse; margin-top: 2px; }
          .header-table td, .data-table td { border: 1px solid black; padding: 6px; vertical-align: top; font-size: 9pt; }
          .title { font-size: 12pt; font-weight: bold; text-align: center; margin: 2px 0; line-height: 1.2; }
          img { max-width: 100%; height: auto; }
          @media print {
            .formato-container { background-color: #fff; padding: 0; }
            .page { border: none; box-shadow: none; margin: 0; padding: 10px; width: 100%; page-break-after: always; }
            .page:last-child { page-break-after: auto; }
          }
        </style>
      `);
      printWindow.document.write("</head><body>");
      printWindow.document.write(printableClone.innerHTML);
      printWindow.document.write("</body></html>");
      printWindow.document.close();

      // Esperar a que se cargue el contenido antes de imprimir
      setTimeout(() => {
        printWindow.focus();
        printWindow.print();
        printWindow.close();
      }, 500);
    },
    downloadPdf(mode) {
      this.uploading = true;
      this.progress = 0;
      this.$nextTick(() => {
        this.$refs.html2Pdf.generatePdf();
      });
    },
    onProgress(p) {
      this.progress = p;
    },
    async beforeDownload({ html2pdf, options, pdfContent }) {
      // Permitir descarga y luego limpiar el estado
      setTimeout(() => {
        this.uploading = false;
        this.progress = 0;
      }, 1000);
      return true;
    },
    formatCurrency(value) {
      if (!value) return "PEN 0.00";
      return new Intl.NumberFormat("es-SV", {
        style: "currency",
        currency: "PEN",
      }).format(value);
    },
    formatDate(date) {
      if (!date) return "-";
      const d = new Date(date);
      return d.toLocaleDateString("es-SV");
    },
    formatDateTime(date) {
      if (!date) return "-";
      const d = new Date(date);
      const dateStr = d.toLocaleDateString("es-SV");
      const timeStr = d.toLocaleTimeString("es-SV", {
        hour: "2-digit",
        minute: "2-digit",
      });
      return `${dateStr} ${timeStr}`;
    },
    formatPositionProfile(profileData) {
      // Retorna un HTML formateado con los datos del perfil ocupacional
      // Validaciones iniciales
      if (!profileData) return "";

      const hasMinMax = profileData.MinMax && profileData.MinMax.length > 0;
      const hasTechnical =
        profileData.TechnicalSkills && profileData.TechnicalSkills.length > 0;
      const hasTools = profileData.Tools && profileData.Tools.length > 0;
      const hasExperience =
        profileData.Experience && profileData.Experience.length > 0;

      if (!hasMinMax && !hasTechnical && !hasTools && !hasExperience) {
        return "";
      }

      let html =
        '<div style="margin-top: 12px; padding: 10px; background-color: #f5f5f5; border-radius: 4px;">';

      // Sección: Formación Académica (tabla)
      if (hasMinMax) {
        html += `
  <div>
    <strong style="font-size:10pt;">Formación Académica</strong>

    <table style="
        width:100%;
        border-collapse:collapse;
        margin-top:6px;
        font-size:9pt;
        background:#fff;
    ">
      <thead>
        <tr style="background:#e6e6e6;">
          <th style="border:1px solid #999;padding:4px;text-align:left;">Tipo</th>
          <th style="border:1px solid #999;padding:4px;text-align:left;">Mínimo</th>
          <th style="border:1px solid #999;padding:4px;text-align:left;">Máximo</th>
        </tr>
      </thead>
      <tbody>
  `;

        profileData.MinMax.forEach((item) => {
          const typeText =
            (item.TypeProfileText || "").trim() || "Sin especificar";
          const minText = (item.Min || "").toString().trim();
          const maxText = (item.Max || "").toString().trim();

          html += `
      <tr>
        <td style="border:1px solid #999;padding:4px;font-weight:600;">
          ${typeText}
        </td>
        <td style="border:1px solid #999;padding:4px;">
          ${minText || "-"}
        </td>
        <td style="border:1px solid #999;padding:4px;">
          ${maxText || "-"}
        </td>
      </tr>
    `;
        });

        html += `
      </tbody>
    </table>
  </div>
  `;
      }

      // Sección: Conocimientos Complementarios
      if (hasTechnical) {
        html += `
  <div>
    <strong style="font-size:10pt;">Conocimientos Complementarios</strong>

    <table style="width:100%;border-collapse:collapse;font-size:9pt;background:#fff;">
      <thead>
        <tr style="background:#e6e6e6;">
          <th style="border:1px solid #999;padding:4px;width:25%;">Tipo</th>
          <th style="border:1px solid #999;padding:4px;">Descripción</th>
          <th style="border:1px solid #999;padding:4px;width:60px;text-align:center;">Básico</th>
          <th style="border:1px solid #999;padding:4px;width:80px;text-align:center;">Intermedio</th>
          <th style="border:1px solid #999;padding:4px;width:80px;text-align:center;">Avanzado</th>
        </tr>
      </thead>
      <tbody>
  `;

        // Agrupar por tipo
        const grouped = {};
        profileData.TechnicalSkills.forEach((skill) => {
          const type = (skill.TypeProfileText || "OTROS").trim();

          if (!grouped[type]) {
            grouped[type] = [];
          }

          grouped[type].push(skill);
        });

        // Renderizar grupos
        Object.keys(grouped).forEach((type) => {
          const skills = grouped[type];
          const rowspan = skills.length;

          skills.forEach((skill, index) => {
            const desc = (skill.PprDescription || "").trim();

            const basic = skill.Basic ? "P" : "";
            const intermediate = skill.Intermediate ? "P" : "";
            const advanced = skill.Advanced ? "P" : "";

            html += `<tr>`;

            // Solo en la primera fila del grupo
            if (index === 0) {
              html += `
          <td rowspan="${rowspan}" 
              style="border:1px solid #999;padding:4px;font-weight:600;vertical-align:middle;">
            ${type}
          </td>
        `;
            }

            html += `
        <td style="border:1px solid #999;padding:4px;">
          ${desc}
        </td>

        <td style="border:1px solid #999;text-align:center;">
          ${basic}
        </td>

        <td style="border:1px solid #999;text-align:center;">
          ${intermediate}
        </td>

        <td style="border:1px solid #999;text-align:center;">
          ${advanced}
        </td>
      `;

            html += `</tr>`;
          });
        });

        html += `
      </tbody>
    </table>
  </div>
  `;
      }
      // Sección: Competencias
      if (profileData.Tools && profileData.Tools.length > 0) {
        
        html += `
  <div>
    <strong style="font-size:10pt;">Competencias</strong>

    <table style="width:100%;border-collapse:collapse;font-size:9pt;background:#fff;">
      <thead>
        <tr style="background:#e6e6e6;">
          <th style="border:1px solid #999;padding:4px;width:25%;">Tipo</th>
          <th style="border:1px solid #999;padding:4px;">Competencia</th>
          <th style="border:1px solid #999;padding:4px;width:40px;text-align:center;">1</th>
          <th style="border:1px solid #999;padding:4px;width:40px;text-align:center;">2</th>
          <th style="border:1px solid #999;padding:4px;width:40px;text-align:center;">3</th>
          <th style="border:1px solid #999;padding:4px;width:40px;text-align:center;">4</th>
        </tr>
      </thead>
      <tbody>
  `;

        const grouped = {};

        profileData.Tools.forEach((c) => {
          const type = (c.TypeProfileText || "OTROS").trim();

          if (!grouped[type]) {
            grouped[type] = [];
          }

          grouped[type].push(c);
        });

        Object.keys(grouped).forEach((type) => {
          const items = grouped[type];
          const rowspan = items.length;

          items.forEach((c, index) => {
            const desc = (c.PprDescription || "").trim();

            const v1 = c.Value1 ? "P" : "";
            const v2 = c.Value2 ? "P" : "";
            const v3 = c.Value3 ? "P" : "";
            const v4 = c.Value4 ? "P" : "";

            html += `<tr>`;

            if (index === 0) {
              html += `
        <td rowspan="${rowspan}"
            style="border:1px solid #999;padding:4px;font-weight:600;vertical-align:middle;">
          ${type}
        </td>
        `;
            }

            html += `
        <td style="border:1px solid #999;padding:4px;">
          ${desc}
        </td>

        <td style="border:1px solid #999;text-align:center;">${v1}</td>
        <td style="border:1px solid #999;text-align:center;">${v2}</td>
        <td style="border:1px solid #999;text-align:center;">${v3}</td>
        <td style="border:1px solid #999;text-align:center;">${v4}</td>
      `;

            html += `</tr>`;
          });
        });

        html += `
      </tbody>
    </table>
  </div>
  `;
      }

      // Sección: Experiencia
      if (hasExperience) {
        html += `
          <div>
            <strong style="font-size:10pt;">Experiencia</strong>

            <table style="width:100%;border-collapse:collapse;font-size:9pt;background:#fff;">
              <thead>
                <tr style="background:#e6e6e6;">
                  <th style="border:1px solid #999;padding:4px;">Detalle de la experiencia</th>
                  <th style="border:1px solid #999;padding:4px;width:150px;text-align:center;">
                    Tiempo en años
                  </th>
                </tr>
              </thead>
              <tbody>
          `;

        profileData.Experience.forEach((exp) => {
          const desc = (exp.PprDescription || "").trim();
          const time = (exp.TimeDescription || "").trim();

          html += `
            <tr>
              <td style="border:1px solid #999;padding:4px;">
                ${desc}
              </td>

              <td style="border:1px solid #999;text-align:center;">
                ${time}
              </td>
            </tr>
          `;
        });

        html += `
          </tbody>
        </table>
      </div>
      `;
      }

      html += "</div>";
      return html;
    },
  },
  created() {
    this.loadRequirement();
    this.loadApprovals();
  },
};
</script>

<style scoped>
.formato-container {
  background-color: #fff;
  padding: 8px;
}

.formato-requerimiento {
  font-family: Arial, sans-serif;
  font-size: 9pt;
  position: relative;
}

.page {
  padding: 12px;
  margin-bottom: 10px;
  box-shadow: 2px 2px 5px rgba(0, 0, 0, 0.1);
  background: white;
  position: relative;
  page-break-after: always;
  break-after: page;
}

.header-table,
.data-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 2px;
}

.header-table td,
.data-table td {
  border: 1px solid black;
  padding: 6px;
  vertical-align: top;
  font-size: 9pt;
}

.title {
  font-size: 12pt;
  font-weight: bold;
  text-align: center;
  margin: 2px 0;
  line-height: 1.2;
}

@media print {
  .formato-container {
    background-color: #fff;
    padding: 0;
  }

  .page {
    border: none;
    box-shadow: none;
    margin: 0;
    padding: 10px;
    width: 100%;
    page-break-after: always;
    break-after: page;
  }

  .page:last-of-type {
    page-break-after: auto;
    break-after: auto;
  }
}
</style>
