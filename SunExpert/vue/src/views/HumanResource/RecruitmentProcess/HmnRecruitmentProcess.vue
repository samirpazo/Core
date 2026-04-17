<template>
  <div class="rpr-page">
    <div class="rpr-hero">
      <div class="rpr-hero__text">
        <span class="rpr-hero__kicker">Reclutamiento profesional</span>
        <h1 class="rpr-hero__title">Convocatorias activas</h1>
        <p class="rpr-hero__subtitle">
          Apertura desde requerimientos aprobados y control de etapas.
        </p>
      </div>
      <div class="rpr-hero__badge">
        <span>Pipeline RH</span>
      </div>
    </div>

    <v-container class="rpr-container">
      <v-row>
        <v-col cols="12" lg="5">
          <v-card class="rpr-card" outlined>
            <div class="rpr-card__header">
              <div>
                <h3 class="rpr-card__title">Requerimientos aprobados</h3>
                <span class="rpr-card__hint">Tipo profesional (no masivo)</span>
              </div>
              <s-text
                v-model="reqSearch"
                placeholder="Buscar por campana, area o cargo"
                class="rpr-search"
                dense
              />
            </div>
            <v-data-table
              :headers="reqHeaders"
              :items="filteredRequirements"
              :items-per-page="8"
              class="elevation-0 rpr-table"
              dense
              hide-default-footer
            >
              <template v-slot:item.ReqStatusName="{ item }">
                <v-chip
                  x-small
                  :color="statusColor(item.ReqStatus)"
                  text-color="white"
                >
                  {{ item.ReqStatusName }}
                </v-chip>
              </template>
              <template v-slot:item.ReqEstBudget="{ item }">
                {{ $fun.decrypt(item.ReqEstBudget) }}
              </template>
              <template v-slot:item.Aperture="{ item }">
                <v-btn
                  v-show="$fun.isAdmin() && Number(item.ReqStatus) === 5"
                  x-small
                  color="primary"
                  class="rpr-action"
                  @click="openRecruitment(item)"
                  :loading="
                    openingRecruiting && pendingReqToOpen?.ReqID === item.ReqID
                  "
                >
                  Aperturar
                </v-btn>
              </template>
            </v-data-table>
          </v-card>
        </v-col>

        <v-col cols="12" lg="7">
          <v-card class="rpr-card" outlined>
            <s-crud
              ref="rprCrud"
              no-border
              searchInput
              title="Convocatorias profesionales"
              :config="configRpr"
              :add="false"
              :edit="false"
              :remove="false"
              height="calc(70vh - 120px)"
              @rowSelected="onRecruitmentSelected"
            >
              <template v-slot:item.AsgAction="{ item }">
                <v-btn x-small color="success" @click="openDetail(item)">
                  Detalle
                </v-btn>
              </template>
            </s-crud>
          </v-card>
        </v-col>
      </v-row>
    </v-container>

    <v-dialog v-model="detailDialog" max-width="1200" persistent>
      <v-card class="rpr-detail">
        <div class="rpr-detail__header">
          <div>
            <h3>Convocatoria #{{ detail?.RprID }}</h3>
            <p>{{ detail?.CmpName }} · {{ detail?.RequestedPosition }}</p>
          </div>
          <v-btn icon @click="detailDialog = false">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </div>
        <v-card-text class="rpr-detail__body">
          <v-row>
            <v-col cols="12" md="3">
              <div class="rpr-meta">
                <div>
                  <span>Area</span>
                  <strong>{{ detail?.AreName || "-" }}</strong>
                </div>
                <div>
                  <span>Cantidad</span>
                  <strong>{{ detail?.ReqQuantity || "-" }}</strong>
                </div>
                <div>
                  <span>Seleccionados</span>
                  <strong
                    >{{ detail?.SelectedCount || 0 }} /
                    {{ detail?.ReqQuantity || 0 }}</strong
                  >
                </div>
                <div>
                  <span>Vacantes disponibles</span>
                  <strong :style="getVacanciesStyle()">
                    {{
                      Number(detail?.ReqQuantity || 0) -
                      Number(detail?.SelectedCount || 0)
                    }}
                  </strong>
                </div>
                <div>
                  <span>Estado</span>
                  <strong>{{ detail?.RprStatusName || "-" }}</strong>
                </div>
                <div>
                  <span>Candidatos</span>
                  <strong>{{ detail?.TotalCandidates || 0 }}</strong>
                </div>
              </div>
            </v-col>
            <v-col cols="12" md="9">
              <div class="rpr-actions">
                <v-btn small color="primary" @click="openCandidateDialog">
                  Registrar candidato
                </v-btn>
                <v-btn
                  small
                  color="success"
                  @click="openBossApprovalModule"
                  title="Ver candidatos en etapa de entrevista con jefe"
                >
                  <v-icon small class="mr-1">mdi-account-check</v-icon>
                  Aprobaciones
                </v-btn>
                <v-btn
                  small
                  text
                  color="grey"
                  :loading="loadingCandidates"
                  @click="loadCandidates"
                >
                  Refrescar
                </v-btn>
                <v-btn
                  small
                  color="warning"
                  :loading="exportingInterviewResponses"
                  @click="exportInterviewResponsesByRequirement"
                >
                  <v-icon small class="mr-1">mdi-file-excel</v-icon>
                  Exportar respuestas
                </v-btn>
              </div>
              <v-data-table
                :headers="candidateHeaders"
                :items="candidates"
                dense
                class="elevation-0 rpr-table"
                :items-per-page="6"
                hide-default-footer
                :loading="loadingCandidates"
              >
                <template v-slot:item.CurrentStageName="{ item }">
                  <v-chip x-small color="#0f766e" text-color="white">
                    {{ item.CurrentStageName }}
                  </v-chip>
                </template>
                <template v-slot:item.CprStatusName="{ item }">
                  <v-chip
                    x-small
                    :color="statusColor(item.CprStatus)"
                    text-color="white"
                  >
                    {{ item.CprStatusName || "Activo" }}
                  </v-chip>
                </template>
                <template v-slot:item.CprSendNotification="{ item }">
                  <v-chip
                    x-small
                    :color="item.CprSendNotification ? 'success' : 'grey'"
                    text-color="white"
                  >
                    {{ item.CprSendNotification ? "Enviada" : "Pendiente" }}
                  </v-chip>
                </template>
                <template v-slot:item.Action="{ item }">
                  <div class="rpr-table__actions">
                    <v-btn
                      x-small
                      text
                      color="indigo"
                      :disabled="!item.FileKeyCV"
                      @click="openCandidateCVPreview(item)"
                    >
                      Ver CV
                    </v-btn>
                    <v-btn
                      x-small
                      text
                      color="teal"
                      @click="openEditCandidateDialog(item)"
                    >
                      Editar
                    </v-btn>
                    <!-- Botones especiales para jefe en etapa 5 (BossInterview) -->
                    <template
                      v-if="
                        Number(item.CurrentStageID) === 5 && isResponsibleBoss
                      "
                    >
                      <v-btn
                        x-small
                        text
                        color="success"
                        @click="bossApprove(item)"
                      >
                        Aprobar
                      </v-btn>
                      <v-btn
                        x-small
                        text
                        color="error"
                        @click="bossReject(item)"
                      >
                        Rechazar
                      </v-btn>
                      <v-btn
                        x-small
                        text
                        color="warning"
                        @click="bossReturn(item)"
                      >
                        Devolver
                      </v-btn>
                    </template>

                    <!-- Botones normales para otras etapas -->
                    <template v-else>
                      <v-btn
                        v-if="Number(item.CurrentStageID) >= 5"
                        x-small
                        text
                        color="info"
                        @click="viewInterviewResponses(item)"
                      >
                        Ver Respuestas
                      </v-btn>
                      <!-- ✅ En etapa 5, mostrar mensaje si no eres el jefe -->
                      <template
                        v-if="
                          Number(item.CurrentStageID) === 5 &&
                          !isResponsibleBoss &&
                          item.CprStatus === 1
                        "
                      >
                        <v-btn
                          x-small
                          text
                          disabled
                          title="Solo el jefe de área puede aprobar en esta etapa"
                        >
                          Esperando aprobación del jefe
                        </v-btn>
                      </template>
                      <!-- ✅ En otros estadios o si no es etapa 5 -->
                      <template
                        v-else-if="
                          Number(item.CurrentStageID) !== 5 &&
                          item.CprStatus === 1
                        "
                      >
                        <v-btn
                          v-show="!isResponsibleBoss && item.CprStatus < 7"
                          x-small
                          text
                          color="primary"
                          @click="advanceCandidate(item)"
                        >
                          Avanzar
                        </v-btn>
                      </template>
                      <v-btn
                        v-show="
                          Number(item.CurrentStageID) >= 7 &&
                          Number(item.CprStatus) === 1
                        "
                        x-small
                        text
                        color="success"
                        @click="selectCandidate(item)"
                      >
                        Seleccionar
                      </v-btn>
                      <v-btn
                        v-show="
                          !item.CprSendNotification &&
                          Number(item.CprStatus) !== 1
                        "
                        x-small
                        text
                        color="warning"
                        @click="resendCandidateNotification(item)"
                      >
                        Reenviar
                      </v-btn>
                      <v-btn
                        v-show="
                          Number(item.CprStatus) === 1 ||
                          (Number(item.CprStatus) === 0 &&
                            Number(item.CurrentStageID) === 5)
                        "
                        x-small
                        text
                        color="error"
                        @click="rejectCandidate(item)"
                      >
                        Rechazar
                      </v-btn>
                    </template>
                  </div>
                </template>
                <template v-slot:item.Contact="{ item }">
                  <div>
                    <div v-if="item.PpnNumberPhone">
                      <v-icon x-small color="primary">mdi-phone</v-icon>
                      <span>{{ item.PpnNumberPhone }}</span>
                    </div>
                    <div v-if="item.PemEmail">
                      <v-icon x-small color="primary">mdi-email</v-icon>
                      <span>{{ item.PemEmail }}</span>
                    </div>
                  </div>
                </template>
              </v-data-table>
            </v-col>
          </v-row>
        </v-card-text>
      </v-card>
    </v-dialog>

    <v-dialog v-model="welcomeDialog" max-width="960" persistent>
      <v-card>
        <div class="rpr-detail__header">
          <div>
            <h3>
              {{
                welcomePreviewReady
                  ? "Previsualización de Bienvenida"
                  : "Fecha de ingreso"
              }}
            </h3>
            <p>{{ selectedCandidate?.FullName || "" }}</p>
          </div>
          <v-btn
            icon
            @click="closeWelcomeDialog"
            :disabled="sendingWelcomeEmail"
          >
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </div>
        <v-card-text>
          <!-- Paso 1: Fecha de inicio -->
          <div v-if="!welcomePreviewReady">
            <v-text-field
              v-model="welcomeStartDate"
              label="Fecha de inicio"
              type="date"
              outlined
              dense
            />
          </div>

          <!-- Paso 2: Previsualización + Adjuntos -->
          <div v-else>
            <div class="welcome-preview-container">
              <h4 class="mb-3">Vista previa de la imagen de bienvenida:</h4>
              <div class="welcome-preview-box">
                <img
                  v-if="welcomePreviewImageDataUrl"
                  :src="welcomePreviewImageDataUrl"
                  alt="Preview bienvenida"
                  class="welcome-preview-image"
                />
                <div
                  v-else
                  ref="welcomeTemplatePreview"
                  class="welcome-template-preview"
                  v-html="welcomeTemplateHtml"
                ></div>
              </div>
            </div>

            <v-file-input
              v-model="welcomeAdditionalFiles"
              label="Adjuntos adicionales (opcional)"
              multiple
              show-size
              outlined
              dense
              prepend-icon="mdi-paperclip"
              class="mt-4"
            />
          </div>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn
            text
            @click="closeWelcomeDialog"
            :disabled="sendingWelcomeEmail"
            >Cancelar</v-btn
          >
          <v-btn
            v-if="!welcomePreviewReady"
            color="primary"
            :loading="generatingPreview"
            @click="generateWelcomePreview"
          >
            Previsualizar
          </v-btn>
          <v-btn
            v-else
            color="success"
            :loading="sendingWelcomeEmail"
            @click="confirmCandidateSelection"
          >
            {{
              welcomeIsResend ? "Reenviar notificación" : "Confirmar y enviar"
            }}
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Template oculto para captura final -->
    <div class="welcome-template-wrapper">
      <div
        ref="welcomeTemplate"
        class="welcome-template-render"
        v-html="welcomeTemplateHtml"
      ></div>
    </div>

    <!-- Dialog para rechazo de candidato -->
    <v-dialog v-model="rejectionDialog" max-width="960" persistent>
      <v-card>
        <div class="rpr-detail__header">
          <div>
            <h3>
              {{
                rejectionPreviewReady
                  ? "Previsualización de Rechazo"
                  : "Confirmar rechazo"
              }}
            </h3>
            <p>{{ selectedCandidate?.FullName || "" }}</p>
          </div>
          <v-btn
            icon
            @click="closeRejectionDialog"
            :disabled="sendingRejectionEmail"
          >
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </div>
        <v-card-text>
          <!-- Paso 1: Confirmación -->
          <div v-if="!rejectionPreviewReady">
            <p class="mb-4">
              ¿Estás seguro de que deseas rechazar a este candidato? Se enviará
              un correo informando la decisión.
            </p>
          </div>

          <!-- Paso 2: Previsualización -->
          <div v-else>
            <div class="welcome-preview-container">
              <h4 class="mb-3">Vista previa de la imagen de rechazo:</h4>
              <div class="welcome-preview-box">
                <img
                  v-if="rejectionPreviewImageDataUrl"
                  :src="rejectionPreviewImageDataUrl"
                  alt="Preview rechazo"
                  class="welcome-preview-image"
                />
                <div
                  v-else
                  ref="rejectionTemplatePreview"
                  class="rejection-template-preview"
                  v-html="rejectionTemplateHtml"
                ></div>
              </div>
            </div>
          </div>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn
            text
            @click="closeRejectionDialog"
            :disabled="sendingRejectionEmail"
            >Cancelar</v-btn
          >
          <v-btn
            v-if="!rejectionPreviewReady"
            color="warning"
            :loading="generatingRejectionPreview"
            @click="generateRejectionPreview"
          >
            Ver previsualización
          </v-btn>
          <v-btn
            v-else
            color="error"
            :loading="sendingRejectionEmail"
            @click="confirmRejectionSelection"
          >
            Confirmar rechazo y enviar
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Template oculto para captura rejection -->
    <div class="rejection-template-wrapper">
      <div
        ref="rejectionTemplate"
        class="rejection-template-render"
        v-html="rejectionTemplateHtml"
      ></div>
    </div>

    <!-- Dialog para registrar candidato -->
    <v-dialog v-model="candidateDialog" max-width="760" persistent>
      <v-card class="rpr-candidate">
        <div class="rpr-detail__header">
          <div>
            <h3>{{ isEditingCandidate ? "Editar candidato" : "Registrar candidato" }}</h3>
            <p>{{ detail?.RequestedPosition || "" }}</p>
          </div>
          <v-btn icon @click="closeCandidateDialog">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </div>
        <v-card-text>
          <v-row>
            <v-col cols="12" md="6">
              <s-toolbar-person
                v-if="!isEditingCandidate"
                noCamera
                :addBirthDate="true"
                :addTypeSex="true"
                :typeperson="1"
                @returnPerson="onPersonSelected"
              />
              <v-alert v-else dense outlined type="info" class="mb-0">
                En edición no se cambia la persona asociada.
              </v-alert>
            </v-col>
            <!-- v-text para visualizar el nombre del candidato -->
            <v-col cols="12" md="6">
              <s-text
                label="Candidato"
                :value="
                  candidateForm.PrsID
                    ? `${candidateForm.FullName} (${candidateForm.PrsDocumentNumber})`
                    : ''
                "
                disabled
              />
            </v-col>
            <v-col cols="12" md="6">
              <s-select-definition
                :def="1521"
                label="Fuente"
                v-model="candidateForm.SourceID"
              />
            </v-col>
            <v-col cols="12" md="6">
              <s-text
                label="Información Adicional"
                v-model="candidateForm.SourceDetail"
              />
            </v-col>
            <v-col cols="12" md="12">
              <v-row>
                <v-col cols="12" md="5">
                  <s-text
                    label="Teléfono *"
                    v-model="candidateForm.Phone"
                    number
                    :maxlength="9"
                    :counter="9"
                    :rules="[
                      (v) => !!v || 'Campo obligatorio',
                      (v) => (v && v.length === 9) || 'Debe tener 9 dígitos',
                    ]"
                  />
                </v-col>
                <v-col cols="12" md="7">
                  <s-select-definition
                    :def="1111"
                    label="Tipo *"
                    v-model="candidateForm.TypePhone"
                  />
                </v-col>
              </v-row>
            </v-col>
            <v-col cols="12" md="12">
              <v-row>
                <v-col cols="12" md="7">
                  <s-text
                    label="Correo (usuario) *"
                    v-model="candidateForm.EmailUser"
                    type="text"
                    :rules="[
                      (v) => !!v || 'Campo obligatorio',
                      (v) =>
                        /^[a-zA-Z0-9._-]+$/.test(v) ||
                        'Solo letras, números y puntos',
                    ]"
                    hint="Ej: juan.perez"
                  />
                </v-col>
                <v-col cols="12" md="5">
                  <s-select-definition
                    :def="1518"
                    label="Dominio *"
                    v-model="candidateForm.EmailDomain"
                  />
                </v-col>
              </v-row>
            </v-col>
            <v-col cols="12" md="6">
              <div class="d-flex align-center mb-2" v-if="candidateForm.FileKeyCV">
                <v-btn
                  x-small
                  text
                  color="indigo"
                  @click="openCandidateCVPreview(candidateForm)"
                >
                  Ver CV actual
                </v-btn>
                <span class="ml-2 grey--text text--darken-1" style="font-size: 12px;">
                  {{ candidateForm.FileKeyCV }}
                </span>
              </div>
              <s-load
                :label="isEditingCandidate ? 'Reemplazar CV (opcional)' : 'CV'"
                v-model="candidateFile"
                pdf
                clearable
              />
            </v-col>
          </v-row>
        </v-card-text>
        <v-card-actions class="rpr-actions">
          <v-spacer />
          <v-btn text @click="candidateDialog = false">Cancelar</v-btn>
          <v-btn
            color="primary"
            :loading="savingCandidate"
            @click="saveCandidate"
          >
            Guardar
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <v-dialog v-model="candidateCVPreviewDialog" max-width="900px">
      <v-card>
        <v-card-title>
          Vista previa CV
          <v-spacer />
          <v-btn icon @click="closeCandidateCVPreview">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </v-card-title>
        <v-card-text style="min-height: 450px">
          <iframe
            v-if="candidateCVPreviewType === 'pdf' && candidateCVPreviewUrl"
            :src="candidateCVPreviewUrl"
            width="100%"
            height="500"
            style="border: 0"
          />
          <img
            v-else-if="candidateCVPreviewType === 'image' && candidateCVPreviewUrl"
            :src="candidateCVPreviewUrl"
            alt="preview"
            style="max-width: 100%; max-height: 500px"
          />
          <div v-else class="text-center py-10">
            No se puede previsualizar este archivo.
          </div>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn text @click="downloadCandidateCV">Descargar</v-btn>
          <v-btn color="primary" text @click="closeCandidateCVPreview">Cerrar</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Componente para responder preguntas de entrevista -->
    <hmn-interview-responses-form
      v-model="answerQuestionsDialog"
      :questions="interviewQuestions"
      :all-questions="cachedQuestions"
      :rpr-i-d="currentRprID"
      :loading="advancingCandidate"
      @confirm="confirmAdvanceWithAnswers"
      @cancel="onAnswersCancel"
    />

    <!-- Dialog para ver respuestas de entrevista -->
    <v-dialog v-model="responsesDialog" max-width="650">
      <v-card>
        <v-card-title class="headline">
          Respuestas de entrevista preliminar
        </v-card-title>
        <v-card-text>
          <div v-if="loadingResponses" class="text-center py-4">
            <v-progress-circular indeterminate color="primary" />
          </div>
          <div
            v-else-if="interviewResponses.length === 0"
            class="text-center py-4"
          >
            <p class="grey--text">No hay respuestas registradas</p>
          </div>
          <v-simple-table v-else dense>
            <template v-slot:default>
              <thead>
                <tr>
                  <th class="text-left">Pregunta</th>
                  <th class="text-left">Respuesta</th>
                </tr>
              </thead>
              <tbody>
                <tr
                  v-for="response in interviewResponses"
                  :key="response.CirID"
                >
                  <td>
                    <strong>{{ getQuestionText(response.ColumnName) }}</strong>
                  </td>
                  <td>{{ response.Value || "-" }}</td>
                </tr>
              </tbody>
            </template>
          </v-simple-table>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn text @click="responsesDialog = false">Cerrar</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Componente para seleccionar preguntas preliminares -->
    <hmn-questions-selector
      v-model="questionsDialog"
      :loading="openingRecruiting"
      @confirm="confirmRecruitmentOpening"
      @cancel="onQuestionsCancel"
      @questions-loaded="onQuestionsLoaded"
    />

    <!-- Dialog para aprobación de candidatos por jefe de área (Etapa 5) -->
    <v-dialog v-model="bossApprovalDialog" max-width="1400" persistent>
      <hmn-boss-interview-approval
        v-if="detail?.RprID"
        :rpr-i-d="detail.RprID"
        @close="bossApprovalDialog = false"
      />
    </v-dialog>
  </div>
</template>

<script>
import SLoad from "@/components/Utils/SLoad.vue";
import SToolbarPerson from "@/components/Utils/Person/sToolbarPerson.vue";
import HmnQuestionsSelector from "./HmnQuestionsSelector.vue";
import HmnInterviewResponsesForm from "./HmnInterviewResponsesForm.vue";
import HmnBossInterviewApproval from "./HmnBossInterviewApproval.vue";
import HmnRecruitmentProcessService from "@/services/HumanResource/RecruitmentProcess/HmnRecruitmentProcessService";
import HmnCandidateProcessService from "@/services/HumanResource/RecruitmentProcess/HmnCandidateProcessService";
import StaffingRequirementService from "@/services/HumanResource/RecruitmentSelection/HmnStaffingRequirement";
import GenUploadFiles from "@/services/General/GenUploadFiles";
import GenPersonTelephoneService from "@/services/General/GenPersonTelephoneService";
import GenPersonEmailService from "@/services/General/GenPersonEmailService";
import GenEmailService from "@/services/General/GenEmailService";
import { exportVuetifyToExcel } from "@/utils/excelExport";
import html2canvas from "html2canvas";

export default {
  name: "HmnRecruitmentProcessView",
  components: {
    SLoad,
    SToolbarPerson,
    HmnQuestionsSelector,
    HmnInterviewResponsesForm,
    HmnBossInterviewApproval,
  },
  data() {
    return {
      reqSearch: "",
      requirements: [],
      exportingInterviewResponses: false,
      detailDialog: false,
      candidateDialog: false,
      questionsDialog: false,
      answerQuestionsDialog: false,
      responsesDialog: false,
      bossApprovalDialog: false,
      pendingReqToOpen: null,
      pendingAdvance: null,
      selectedCandidate: null,
      advancingCandidate: false,
      openingRecruiting: false,
      welcomeDialog: false,
      sendingWelcomeEmail: false,
      generatingPreview: false,
      welcomePreviewReady: false,
      welcomeStartDate: "",
      welcomeAdditionalFiles: [],
      welcomeIsResend: false,
      welcomeMailData: null,
      welcomeTemplateHtmlRaw: "",
      welcomeTemplateHtml: "",
      welcomePreviewImageDataUrl: "",
      welcomePreviewImageBytes: "",
      welcomePdfAttachments: [],
      welcomeAssetsLoaded: false,
      welcomeBackgroundImageDataUrl: "/static/WelcomeBGTemplate.png",
      welcomeLogoUrl: "/static/logo_sp.png",
      rejectionDialog: false,
      sendingRejectionEmail: false,
      generatingRejectionPreview: false,
      rejectionPreviewReady: false,
      rejectionTemplateHtmlRaw: "",
      rejectionTemplateHtml: "",
      rejectionPreviewImageDataUrl: "",
      rejectionPreviewImageBytes: "",
      rejectionAssetsLoaded: false,
      rejectionBackgroundImageDataUrl: "/static/WelcomeBGTemplate.png",
      rejectionLogoUrl: "/static/logo_sp.png",
      rejectionMailData: null,
      interviewQuestions: [],
      interviewResponses: [],
      loadingResponses: false,
      interviewExportColumns: [
        { value: "PrsDocumentNumber", text: "Documento" },
        { value: "CandidateName", text: "Nombre del Candidato" },
        { value: "Age", text: "Años" },
        { value: "CurrentStageName", text: "Etapa Actual" },
        { value: "CprStatusName", text: "Estado de postulante" },
        { value: "CurrentResidence", text: "Residencia" },
        { value: "ChangeResidence", text: "Cambio de Residencia" },
        { value: "Availability", text: "disponibilidad" },
        { value: "Working", text: "Laborando" },
        { value: "ProminentCompanies", text: "Empresas Destacadas" },
        { value: "Experience", text: "Experiencia (años)" },
        { value: "ReferenceContact", text: "Contacto de Referencia" },
        { value: "ProfessionalProfile", text: "Perfil Profesional" },
        { value: "ExperienceDescription", text: "Descripcion de Experiencia." },
        { value: "CurrentSalary", text: "Salario Actual" },
        { value: "SalaryExpectation", text: "Expectativa salarial" },
      ],
      questionsMap: {}, // ✅ Mapeo de ID pregunta -> descripción
      cachedQuestions: [], // ✅ Cache de DefID 1625
      currentRprID: 0, // ✅ RprID actual para obtener preguntas específicas
      detail: null,
      candidates: [],
      loadingCandidates: false,
      savingCandidate: false,
      isEditingCandidate: false,
      candidateCVPreviewDialog: false,
      candidateCVPreviewUrl: null,
      candidateCVPreviewType: null,
      candidateCVPreviewFileName: null,
      candidateFile: null,
      candidateForm: {
        CprID: 0,
        RprID: 0,
        PrsID: 0,
        PstID: 0,
        PpnID: 0,
        PemID: 0,
        SourceID: null,
        SourceDetail: "",
        FileKeyCV: null,
        Phone: "",
        TypePhone: 1,
        EmailUser: "",
        EmailDomain: 1,
        TypeDomainEmail: 1,
      },
      reqHeaders: this.$fun.isAdmin()
        ? [
            { text: "ID", value: "ReqID", width: 70 },
            { text: "Campana", value: "CmpName" },
            { text: "Area", value: "AreName" },
            { text: "Cargo", value: "PstName" },
            { text: "Estado", value: "ReqStatusName" },
            { text: "Presupuesto", value: "ReqEstBudget", width: 120 },
            { text: "Apertura", value: "Aperture", sortable: false, width: 90 },
          ]
        : [
            { text: "Campana", value: "CmpName" },
            { text: "Area", value: "AreName" },
            { text: "Cargo", value: "PstName" },
            { text: "Estado", value: "ReqStatusName" },
          ],
      candidateHeaders: [
        { text: "Nombre", value: "FullName" },
        { text: "Documento", value: "PrsDocumentNumber", width: 120 },
        { text: "Etapa", value: "CurrentStageName", width: 120 },
        { text: "Estado", value: "CprStatusName", width: 120 },
        { text: "Notif.", value: "CprSendNotification", width: 90 },
        { text: "Contacto", value: "Contact", width: 120 },
        { text: "Acciones", value: "Action", sortable: false, width: 180 },
      ],
      configRpr: {
        model: {
          RprID: "ID",
          OpenDate: "datetime",
          ReqQuantity: "number",
          TotalCandidates: "number",
          SelectedCount: "number",
          AsgAction: "",
        },
        service: HmnRecruitmentProcessService,
        headers: [
          { text: "ID", value: "RprID", width: 70 },
          { text: "Campana", value: "CmpName" },
          { text: "Cargo", value: "RequestedPosition" },
          { text: "Area", value: "AreName" },
          { text: "Estado", value: "RprStatusName" },
          { text: "Candidatos", value: "TotalCandidates" },
          { text: "Seleccionados", value: "SelectedCount" },
          { text: "Acciones", value: "AsgAction", sortable: false, width: 90 },
        ],
      },
    };
  },
  computed: {
    filteredRequirements() {
      const term = this.reqSearch.trim().toLowerCase();
      return this.requirements.filter((item) => {
        if (!term) return true;
        const data = [item.CmpName, item.AreName, item.PstName, item.ReqID]
          .join(" ")
          .toLowerCase();
        return data.includes(term);
      });
    },
    welcomeTemplateBackgroundStyle() {
      if (!this.welcomeBackgroundImageDataUrl) {
        return { background: "#ffffff" };
      }

      return {
        // backgroundImage: `url('${this.welcomeBackgroundImageDataUrl}')`,
        backgroundSize: "cover",
        backgroundPosition: "center bottom",
        backgroundRepeat: "no-repeat",
        backgroundColor: "#ffffff",
      };
    },
    isResponsibleBoss() {
      // Verifica si el usuario actual es el jefe responsable de la convocatoria
      const PstID = this.$fun.getUserInfo().CtrContract?.PstID || 0;

      return this.detail?.PstResponsibleID === PstID;
    },
  },
  created() {
    this.loadRequirements();
  },
  methods: {
    getInterviewExportColumns(rows) {
      const availableColumns = Object.keys(rows?.[0] || {});
      const configuredColumns = Array.isArray(this.interviewExportColumns)
        ? this.interviewExportColumns.filter((column) => column && column.value)
        : [];

      if (!configuredColumns.length) {
        return availableColumns.map((key) => ({ value: key, text: key }));
      }

      return configuredColumns.filter((column) =>
        availableColumns.includes(column.value)
      );
    },
    mapInterviewRowsForExport(rows, columns) {
      return rows.map((row) => {
        const exportRow = {};

        columns.forEach((column) => {
          const headerText = String(column.text || column.value || "").trim();
          if (!headerText) return;
          exportRow[headerText] = row[column.value];
        });

        return exportRow;
      });
    },
    async exportInterviewResponsesByRequirement() {
      if (!this.detail?.ReqID) {
        this.$fun.alert("No se encontró el requerimiento", "warning");
        return;
      }

      this.exportingInterviewResponses = true;
      try {
        const response =
          await HmnRecruitmentProcessService.ExportInterviewByRequirement(
            this.detail.ReqID,
            this.$fun.getUserID()
          );

        const rows = Array.isArray(response?.data) ? response.data : [];
        if (!rows.length) {
          this.$fun.alert("No hay datos para exportar", "warning");
          return;
        }
        
        const columns = this.getInterviewExportColumns(rows);

        if (!columns.length) {
          this.$fun.alert(
            "Las columnas configuradas no existen en la data a exportar",
            "warning"
          );
          return;
        }

        const exportRows = this.mapInterviewRowsForExport(rows, columns);
        const headers = columns.map((column) => ({
          text: column.text,
          value: column.text,
        }));

        await exportVuetifyToExcel(headers, exportRows, {
          title: `Respuestas entrevista - Convocatoria ${this.detail.RprID}`,
          subtitle: `${this.detail?.CmpName || ""} - ${
            this.detail?.RequestedPosition || ""
          }`,
          filename: `Respuestas_Entrevista_Convocatoria_${this.detail.RprID}`,
          color: "B45309",
          minWidth: 10,
          maxWidth: 60,
        });
      } catch (error) {
        this.$fun.alert("No se pudieron exportar las respuestas", "error");
      } finally {
        this.exportingInterviewResponses = false;
      }
    },
    statusColor(status) {
      if (status === 2) return "#0f766e";
      if (status === 0) return "#b91c1c";
      return "#334155";
    },
    getVacanciesStyle() {
      const remaining =
        Number(this.detail?.ReqQuantity || 0) -
        Number(this.detail?.SelectedCount || 0);
      if (remaining <= 0) {
        return "color: #b91c1c; font-weight: bold;"; // Rojo: sin vacantes
      } else if (remaining <= 1) {
        return "color: #ea580c; font-weight: bold;"; // Naranja: última vacante
      }
      return "";
    },
    async loadRequirements() {
      try {
        const response = await StaffingRequirementService.list(
          this.$fun.getUserID()
        );
        if (response.status === 200) {
          this.requirements = response.data.filter((req) => {
            return (
              Number(req.TypeRequirement) !== 2 &&
              [5, 6].includes(Number(req.ReqStatus))
            );
          });
        }
      } catch (error) {
        this.$fun.alert("No se pudieron cargar los requerimientos", "error");
      }
    },
    async openRecruitment(req) {
      if (!this.$fun.isAdmin()) {
        this.$fun.alert(
          "Solo los administradores pueden aperturar convocatorias",
          "warning"
        );
        return;
      }
      this.pendingReqToOpen = req;
      this.questionsDialog = true;
    },
    async confirmRecruitmentOpening(selectedQuestions) {
      this.openingRecruiting = true;
      try {
        const payload = {
          ReqID: this.pendingReqToOpen.ReqID,
          PstResponsibleID: null,
          TemplateJSON: JSON.stringify(selectedQuestions),
        };
        await HmnRecruitmentProcessService.save(payload, this.$fun.getUserID());
        this.$fun.alert("Convocatoria aperturada", "success");
        this.$refs.rprCrud.refresh();
        this.loadRequirements();
        this.questionsDialog = false;
      } catch (error) {
        this.$fun.alert(
          error?.response?.data || "No se pudo aperturar",
          "warning"
        );
      } finally {
        this.openingRecruiting = false;
        this.pendingReqToOpen = null;
      }
    },
    onQuestionsCancel() {
      this.pendingReqToOpen = null;
      this.questionsDialog = false;
    },
    onQuestionsLoaded(questions) {
      // ✅ Guardar el cache de preguntas cuando se carguen
      this.cachedQuestions = questions;
    },
    onRecruitmentSelected(rows) {
      if (rows && rows.length) this.detail = rows[0];
    },
    async openDetail(item) {
      this.detailDialog = true;
      await this.loadDetail(item.RprID);
      await this.loadCandidates();
    },
    async loadDetail(rprID) {
      const response = await HmnRecruitmentProcessService.byID(
        rprID,
        this.$fun.getUserID()
      );
      if (response.status === 200) this.detail = response.data;
    },
    async loadCandidates() {
      if (!this.detail?.RprID) return;
      this.loadingCandidates = true;
      try {
        const response = await HmnRecruitmentProcessService.getCandidates(
          this.detail.RprID,
          this.$fun.getUserID()
        );
        if (response.status === 200) this.candidates = response.data;
        this.detail.TotalCandidates = response.data.length;
        this.detail.SelectedCount = response.data.filter(
          (c) => Number(c.CprStatus) === 2
        ).length;
      } finally {
        this.loadingCandidates = false;
      }
    },
    closeCandidateDialog() {
      this.candidateDialog = false;
      this.isEditingCandidate = false;
      this.candidateFile = null;
    },
    openCandidateDialog() {
      this.isEditingCandidate = false;
      this.candidateForm = {
        CprID: 0,
        RprID: this.detail?.RprID || 0,
        PrsID: 0,
        PstID: this.detail?.ReqPstID || 0,
        PpnID: 0,
        PemID: 0,
        SourceID: null,
        SourceDetail: "",
        FileKeyCV: null,
        Phone: "",
        TypePhone: 1,
        EmailUser: "",
        EmailDomain: 1,
        TypeDomainEmail: 1,
      };
      this.candidateFile = null;
      this.candidateDialog = true;
    },
    openEditCandidateDialog(item) {
      if (!item) return;

      const email = item.PemEmail || "";
      const atIndex = email.indexOf("@");

      this.isEditingCandidate = true;
      this.candidateForm = {
        CprID: item.CprID || 0,
        RprID: item.RprID || this.detail?.RprID || 0,
        PrsID: item.PrsID || 0,
        PstID: item.PstID || this.detail?.ReqPstID || 0,
        PpnID: item.PpnID || 0,
        PemID: item.PemID || 0,
        SourceID: item.SourceID || null,
        SourceDetail: item.SourceDetail || "",
        FileKeyCV: item.FileKeyCV || null,
        Phone: item.PpnNumberPhone || "",
        TypePhone: item.TypePhone || 1,
        EmailUser: atIndex > -1 ? email.substring(0, atIndex) : email,
        EmailDomain: item.TypeDomainEmail || 1,
        TypeDomainEmail: item.TypeDomainEmail || 1,
        FullName: item.FullName || item.CandidateName || "",
        PrsDocumentNumber: item.PrsDocumentNumber || "",
      };

      this.candidateFile = null;
      this.candidateDialog = true;
    },
    openBossApprovalModule() {
      // Navigate to the boss approval SCRUD module with RprID parameter
      this.$router.push({
        name: "HMN_BOSS_APPROVAL",
      });
    },
    onPersonSelected(person) {
      if (!person) return;

      this.candidateForm.PrsID = person.PrsID;
      this.candidateForm.FullName = person.NtpFullName;
      this.candidateForm.PrsDocumentNumber = person.PrsDocumentNumber;
    },
    detectCandidateCVPreviewType(contentType, fallbackName) {
      const ct = (contentType || "").toLowerCase();
      if (ct.startsWith("image/")) return "image";
      if (ct.indexOf("pdf") !== -1) return "pdf";
      if (fallbackName) {
        const lower = fallbackName.toLowerCase();
        if (lower.endsWith(".pdf")) return "pdf";
        if (lower.match(/\.(jpg|jpeg|png|gif|webp|bmp)$/)) return "image";
      }
      return "other";
    },
    async openCandidateCVPreview(item) {
      const fileKey = item?.FileKeyCV;
      if (!fileKey) {
        this.$fun.alert("El candidato no tiene CV adjunto", "warning");
        return;
      }

      try {
        const file = await GenUploadFiles.getFileForPreview(
          "routeCVRecruitment_RRHH",
          fileKey
        );

        if (!file || !file.url) {
          this.$fun.alert("No se pudo cargar el CV", "error");
          return;
        }

        this.candidateCVPreviewUrl = file.url;
        this.candidateCVPreviewType = this.detectCandidateCVPreviewType(file.contentType, fileKey);
        this.candidateCVPreviewFileName = fileKey;
        this.candidateCVPreviewDialog = true;
      } catch (error) {
        this.$fun.alert("No se pudo previsualizar el CV", "error");
      }
    },
    downloadCandidateCV() {
      if (!this.candidateCVPreviewFileName) return;
      GenUploadFiles.getFile("routeCVRecruitment_RRHH", this.candidateCVPreviewFileName);
    },
    closeCandidateCVPreview() {
      if (this.candidateCVPreviewUrl) {
        URL.revokeObjectURL(this.candidateCVPreviewUrl);
      }
      this.candidateCVPreviewDialog = false;
      this.candidateCVPreviewUrl = null;
      this.candidateCVPreviewType = null;
      this.candidateCVPreviewFileName = null;
    },
    async saveCandidate() {
      if (!this.candidateForm.PrsID) {
        this.$fun.alert("Selecciona una persona", "warning");
        return;
      }

      if (!this.candidateForm.Phone || this.candidateForm.Phone.length !== 9) {
        this.$fun.alert("Ingresa un teléfono válido (9 dígitos)", "warning");
        return;
      }

      if (!this.candidateForm.TypePhone) {
        this.$fun.alert("Selecciona un tipo de teléfono", "warning");
        return;
      }

      if (!this.candidateForm.EmailUser) {
        this.$fun.alert("Ingresa el usuario del correo", "warning");
        return;
      }

      if (!this.candidateForm.EmailDomain) {
        this.$fun.alert("Selecciona un dominio de correo", "warning");
        return;
      }

      this.savingCandidate = true;
      try {
        // 1. Subir CV si existe
        if (this.candidateFile) {
          const file = Array.isArray(this.candidateFile)
            ? this.candidateFile[0]
            : this.candidateFile;
          if (file) {
            const fileName = `CV_${this.detail.ReqID}_${this.candidateForm.PrsDocumentNumber}`;
            const upload = await GenUploadFiles.upload(
              file,
              fileName,
              "routeCVRecruitment_RRHH",
              true
            );
            if (upload.status === 200) {
              this.candidateForm.FileKeyCV = upload.data.fileName;
            }
          }
        }
        console.log("Candidate form to save:", this.candidateForm);
        this.candidateForm.SecStatus =1;
        // 2. Guardar candidato
        await HmnCandidateProcessService.save(
          this.candidateForm,
          this.$fun.getUserID()
        );
      } catch (error) {
        console.error("Error guardando candidato:", error);
      }
      try {
        // 3. Guardar teléfono
        const phoneData = {
          PpnID: this.candidateForm.PpnID || 0,
          PrsID: this.candidateForm.PrsID,
          TypePhone: this.candidateForm.TypePhone,
          PpnNumberPhone: this.candidateForm.Phone,
          PpnIsDefault: 1,
          UsrCreateID: this.$fun.getUserID(),
        };
        await GenPersonTelephoneService.save(phoneData, this.$fun.getUserID());
      } catch (error) {
        console.error("Error guardando teléfono:", error);
      }
      try {
        const emailData = {
          PemID: this.candidateForm.PemID || 0,
          PrsID: this.candidateForm.PrsID,
          PemEmail: this.candidateForm.EmailUser,
          PemIsDefault: 1,
          TypeDomainEmail: this.candidateForm.EmailDomain,
          UsrCreateID: this.$fun.getUserID(),
        };
        await GenPersonEmailService.save(emailData, this.$fun.getUserID());
      } catch (error) {
        console.error("Error guardando email:", error);
      }
      this.$fun.alert(
        this.isEditingCandidate
          ? "Candidato actualizado correctamente"
          : "Candidato registrado correctamente",
        "success"
      );
      this.closeCandidateDialog();
      //carga en false de boton
      this.savingCandidate = false;
      this.loadCandidates();
    },
    async advanceCandidate(item) {
      const currentStage = Number(item.CurrentStageID);
      const nextStage = currentStage + 1;

      if (nextStage > 7) {
        this.$fun.alert("El candidato ya está en la última etapa", "info");
        return;
      }

      if (currentStage === 5 && nextStage === 6) {
        if (!this.isResponsibleBoss) {
          this.$fun.alert(
            "Solo el jefe del área responsable puede avanzar a entrevista de área",
            "warning"
          );
          return;
        }
      }

      // Si está avanzando de etapa 4 (Interview) a 5 (BossInterview)
      // Mostrar dialog para responder preguntas
      if (currentStage === 4 && nextStage === 5) {
        this.pendingAdvance = { candidate: item, nextStage };
        this.currentRprID = this.detail.RprID; // ✅ Guardar RprID para cargar preguntas

        // Cargar preguntas configuradas en el TemplateJSON de la convocatoria
        try {
          let templateJSON = this.detail.TemplateJSON;
          if (!templateJSON) {
            this.$fun.alert(
              "No hay preguntas configuradas para esta convocatoria",
              "warning"
            );
            return;
          }

          // Parsear: puede venir como string o double-encoded
          let selectedQuestionIds = templateJSON;
          if (typeof selectedQuestionIds === "string") {
            selectedQuestionIds = JSON.parse(selectedQuestionIds);
          }
          if (typeof selectedQuestionIds === "string") {
            // Si sigue siendo string, parsear nuevamente
            selectedQuestionIds = JSON.parse(selectedQuestionIds);
          }

          // Asegurar que es un array
          if (!Array.isArray(selectedQuestionIds)) {
            throw new Error("No se pudo procesar las preguntas");
          }

          this.interviewQuestions = selectedQuestionIds;
          this.answerQuestionsDialog = true;
        } catch (error) {
          this.$fun.alert(
            "Error al cargar preguntas: " + error.message,
            "warning"
          );
          console.error(
            "Error parsing TemplateJSON:",
            this.detail.TemplateJSON,
            error
          );
        }
      } else {
        // Avance directo sin preguntas
        await HmnCandidateProcessService.advanceStage(
          item.CprID,
          nextStage,
          "",
          this.$fun.getUserID()
        );
        this.loadCandidates();
      }
    },
    async confirmAdvanceWithAnswers(answers) {
      this.advancingCandidate = true;
      try {
        const { candidate, nextStage } = this.pendingAdvance;

        // 1. Avanzar etapa
        await HmnCandidateProcessService.advanceStage(
          candidate.CprID,
          nextStage,
          "",
          this.$fun.getUserID()
        );

        // 2. Guardar respuestas
        const responsesJSON = Object.keys(answers).map((dedValue) => ({
          ColumnName: dedValue,
          Value: answers[dedValue] || "",
        }));

        await HmnCandidateProcessService.saveInterviewResponses(
          candidate.CprID,
          JSON.stringify(responsesJSON),
          this.$fun.getUserID()
        );

        this.$fun.alert("Candidato avanzado y respuestas guardadas", "success");
        this.answerQuestionsDialog = false;
        this.pendingAdvance = null;
        this.loadCandidates();
      } catch (error) {
        this.$fun.alert(
          error?.response?.data || "Error al avanzar candidato",
          "error"
        );
      } finally {
        this.advancingCandidate = false;
      }
    },
    onAnswersCancel() {
      this.answerQuestionsDialog = false;
      this.pendingAdvance = null;
    },
    selectCandidate(item) {
      const reqQty = Number(this.detail?.ReqQuantity || 0);
      const selected = Number(this.detail?.SelectedCount || 0);
      if (reqQty > 0 && selected >= reqQty) {
        this.$fun.alert(
          `Ya se alcanzó el límite de seleccionados (${selected}/${reqQty})`,
          "warning"
        );
        return;
      }
      this.openWelcomeDialog(item, false);
    },
    resendCandidateNotification(item) {
      if (item.CprStatus == 2) {
        this.openWelcomeDialog(item, true);
      } else if (item.CprStatus == 0) {
        this.openRejectionDialog(item);
      } else {
        this.$fun.alert(
          "Solo se pueden reenviar notificaciones a candidatos seleccionados",
          "warning"
        );
      }
    },
    openWelcomeDialog(item, isResend) {
      this.selectedCandidate = item;
      this.welcomeIsResend = isResend;
      this.welcomeStartDate = item?.CprStartDate
        ? new Date(item.CprStartDate).toISOString().slice(0, 10)
        : new Date().toISOString().slice(0, 10);
      this.welcomeAdditionalFiles = [];
      this.welcomePreviewReady = false;
      this.welcomeAssetsLoaded = false;
      this.welcomePreviewImageDataUrl = "";
      this.welcomePreviewImageBytes = "";
      this.welcomeDialog = true;
    },
    closeWelcomeDialog() {
      this.welcomeDialog = false;
      this.welcomePreviewReady = false;
      this.selectedCandidate = null;
      this.welcomeMailData = null;
      this.welcomePreviewImageDataUrl = "";
      this.welcomePreviewImageBytes = "";
    },
    async generateWelcomePreview() {
      if (!this.welcomeStartDate) {
        this.$fun.alert("Ingrese la fecha de inicio", "warning");
        return;
      }

      this.generatingPreview = true;
      try {
        const preparePayload = {
          CprID: this.selectedCandidate.CprID,
          CprStartDate: this.welcomeStartDate,
          Observation: "",
        };

        const preparedResponse =
          await HmnCandidateProcessService.prepareWelcomeEmail(
            preparePayload,
            this.$fun.getUserID()
          );

        this.welcomeMailData = preparedResponse.data;
        await this.ensureWelcomeAssetsLoaded(true);
        this.renderWelcomeTemplate();

        await this.$nextTick();
        const previewImageBytes = await this.buildWelcomeImageBytes();
        this.welcomePreviewImageBytes = previewImageBytes;
        this.welcomePreviewImageDataUrl = `data:image/png;base64,${previewImageBytes}`;
        this.welcomePreviewReady = true;
      } catch (error) {
        this.$fun.alert(
          error?.response?.data || "Error al generar previsualización",
          "error"
        );
      } finally {
        this.generatingPreview = false;
      }
    },
    async blobToBase64(blob) {
      return new Promise((resolve, reject) => {
        const reader = new FileReader();
        reader.onloadend = () => {
          const result = typeof reader.result === "string" ? reader.result : "";
          const base64 = result.includes(",") ? result.split(",")[1] : result;
          resolve(base64 || "");
        };
        reader.onerror = reject;
        reader.readAsDataURL(blob);
      });
    },
    normalizeAttachmentBytes(value) {
      if (!value) return null;
      if (typeof value === "string") return value;

      if (Array.isArray(value)) {
        let binary = "";
        const chunkSize = 0x8000;
        for (let index = 0; index < value.length; index += chunkSize) {
          const chunk = value.slice(index, index + chunkSize);
          binary += String.fromCharCode(...chunk);
        }
        return btoa(binary);
      }

      return null;
    },
    async buildWelcomeImageBytes() {
      await this.$nextTick();
      if (document.fonts?.ready) {
        await Promise.race([
          document.fonts.ready,
          new Promise((resolve) => setTimeout(resolve, 1200)),
        ]);
      }
      const template = this.$refs.welcomeTemplate;
      const canvas = await html2canvas(template, {
        backgroundColor: "#ffffff",
        scale: 2,
      });
      const blob = await new Promise((resolve) =>
        canvas.toBlob(resolve, "image/png")
      );
      if (!blob) throw new Error("No se pudo generar la imagen de bienvenida");
      return this.blobToBase64(blob);
    },
    async ensureWelcomeAssetsLoaded(forceReload = false) {
      if (this.welcomeAssetsLoaded && !forceReload) return;

      const response = await HmnCandidateProcessService.welcomeAssets(
        this.$fun.getUserID()
      );
      this.welcomeTemplateHtmlRaw = response.data?.TemplateHtml || "";
      this.welcomePdfAttachments = Array.isArray(response.data?.Files)
        ? response.data.Files
        : [];
      this.welcomeBackgroundImageDataUrl =
        response.data?.BackgroundImageDataUrl || "";

      this.welcomeAssetsLoaded = true;
    },
    renderWelcomeTemplate() {
      const fullName = this.welcomeMailData?.FullName || "";
      const positionName = this.welcomeMailData?.PositionName || "";
      const startDate = this.welcomeMailData?.StartDateText || "";

      let html = this.welcomeTemplateHtmlRaw || "";

      // Reemplazar placeholders de datos
      html = html.replace(/\{\{\s*fullName\s*\}\}/g, fullName);
      html = html.replace(/\{\{\s*positionName\s*\}\}/g, positionName);
      html = html.replace(/\{\{\s*startDate\s*\}\}/g, startDate);

      // Reemplazar el background en el CSS
      html = html.replace(/\{\{\s*backgroundImageUrl\s*\}\}/g, "");

      // Aislar estilos del template para que no afecten el layout global (footer/sidebar/header)
      let scopedStyle = "";
      const styleMatches = [
        ...html.matchAll(/<style[^>]*>([\s\S]*?)<\/style>/gi),
      ];
      if (styleMatches.length) {
        const rawCss = styleMatches.map((m) => m[1] || "").join("\n");
        const prefixedCss = rawCss.replace(
          /(^|})\s*([^@{}][^{]+)\{/g,
          (full, brace, selectors) => {
            const scopedSelectors = selectors
              .split(",")
              .map((selector) => {
                const s = selector.trim();
                if (!s) return s;
                if (s.startsWith(".welcome-template-render")) return s;
                if (s === "body" || s === "html")
                  return ".welcome-template-render";
                return `.welcome-template-render ${s}`;
              })
              .join(", ");
            return `${brace} ${scopedSelectors} {`;
          }
        );

        scopedStyle = `<style>${prefixedCss}</style>`;
      }

      html = html.replace(/<head[\s\S]*?<\/head>/gi, "");
      html = html.replace(/<style[^>]*>[\s\S]*?<\/style>/gi, "");
      html = html.replace(/<!DOCTYPE[^>]*>/gi, "");
      html = html.replace(/<html[^>]*>/gi, "");
      html = html.replace(/<\/html>/gi, "");
      html = html.replace(/<body[^>]*>/gi, "");
      html = html.replace(/<\/body>/gi, "");

      if (scopedStyle) {
        html = `${scopedStyle}${html}`;
      }

      // Inyectar logo dentro del background
      if (this.welcomeBackgroundImageDataUrl) {
        const logoHtml = `<img src="${this.welcomeLogoUrl}" alt="Sunshine" style="max-width:220px;" crossorigin="anonymous" />`;
        const bgStyle = `background-image:url('${this.welcomeBackgroundImageDataUrl}');width:650px;background-size:cover;background-position:center bottom;background-repeat:no-repeat;`;
        html = html.replace(
          /<div\s+class=["']container["']\s*>/i,
          `<div class="container" style="${bgStyle}"><div style="text-align:center;padding:20px;">${logoHtml}</div>`
        );
      } else {
        const logoHtml = `<div style="text-align:center"><img src="${this.welcomeLogoUrl}" alt="Sunshine" style="max-width:220px;" crossorigin="anonymous" /></div>`;
        if (html.includes("<body>")) {
          html = html.replace("<body>", `<body>${logoHtml}`);
        } else {
          html = `${logoHtml}${html}`;
        }
      }

      this.welcomeTemplateHtml = html;
    },
    async fileToAttachment(file) {
      return {
        attachmentBytes: await this.blobToBase64(file),
        nameFile: file.name,
      };
    },
    async confirmCandidateSelection() {
      console.log("Confirming candidate selection:", {
        candidate: this.selectedCandidate,
        mailData: this.welcomeMailData,
        additionalFiles: this.welcomeAdditionalFiles,
      });
      
      if (!this.welcomeMailData?.EmailTo) {
        this.$fun.alert("El candidato no tiene correo para envío", "warning");
        return;
      }

      this.sendingWelcomeEmail = true;
      try {
        const welcomeImageBytes =
          this.welcomePreviewImageBytes ||
          (await this.buildWelcomeImageBytes());
        const safeName = (this.welcomeMailData.FullName || "Candidato").replace(
          /\s+/g,
          "_"
        );

        const attachments = [
          {
            attachmentBytes: welcomeImageBytes,
            nameFile: `Bienvenida_${safeName}.png`,
            contentId: "AttachmentFile",
          },
        ];

        const additionalFiles = Array.isArray(this.welcomeAdditionalFiles)
          ? this.welcomeAdditionalFiles
          : this.welcomeAdditionalFiles
          ? [this.welcomeAdditionalFiles]
          : [];

        for (const file of additionalFiles) {
          if (!file) continue;
          attachments.push(await this.fileToAttachment(file));
        }

        const mailPayload = {
          emailTo: this.selectedCandidate.PemEmail,
          subject:
            this.welcomeMailData.Subject || "[SE] Bienvenido(a) a Sunshine",
          bodyMail: `
            <p><img src="cid:AttachmentFile" style="max-width: 100%;" /></p>
          `,
          includeDefaultTemplateAttachments: true,
          attachments,
        };

        const enqueueResponse = await GenEmailService.sendEmailWithAttach(
          mailPayload,
          this.$fun.getUserID()
        );

        if (
          enqueueResponse?.status !== 200 ||
          enqueueResponse?.data?.queued !== true
        ) {
          throw new Error("No se pudo encolar el correo en Hangfire");
        }


        await HmnCandidateProcessService.setNotificationSent(
          { CprID: this.selectedCandidate.CprID, CprSendNotification: true },
          this.$fun.getUserID()
        );
        if (!this.welcomeIsResend) {
          await HmnCandidateProcessService.updateStatus(
            this.selectedCandidate.CprID,
            2,
            "",
            this.$fun.getUserID()
          );
        }

        this.$fun.alert(
          this.welcomeIsResend
            ? "Notificación reenviada"
            : "Candidato seleccionado y correo enviado",
          "success"
        );
        this.welcomeDialog = false;
        this.selectedCandidate = null;
        this.welcomeMailData = null;
        this.welcomeAdditionalFiles = [];
        this.welcomeIsResend = false;
        this.loadCandidates();
      } catch (error) {
        this.$fun.alert(
          error?.response?.data || "Error al enviar correo de bienvenida",
          "error"
        );
      } finally {
        this.sendingWelcomeEmail = false;
      }
    },
    rejectCandidate(item) {
      this.openRejectionDialog(item);
    },
    openRejectionDialog(item) {
      this.selectedCandidate = item;
      this.rejectionPreviewReady = false;
      this.rejectionAssetsLoaded = false;
      this.rejectionPreviewImageDataUrl = "";
      this.rejectionPreviewImageBytes = "";
      this.rejectionDialog = true;
    },
    closeRejectionDialog() {
      this.rejectionDialog = false;
      this.rejectionPreviewReady = false;
      this.selectedCandidate = null;
      this.rejectionPreviewImageDataUrl = "";
      this.rejectionPreviewImageBytes = "";
    },
    async generateRejectionPreview() {
      if (!this.selectedCandidate?.CprID) {
        this.$fun.alert("No hay candidato seleccionado", "warning");
        return;
      }

      this.generatingRejectionPreview = true;
      try {
        const prepareResponse =
          await HmnCandidateProcessService.prepareRejectionEmail(
            { CprID: this.selectedCandidate.CprID },
            this.$fun.getUserID()
          );

        if (prepareResponse.status !== 200) {
          throw new Error("No se pudo preparar los datos de rechazo");
        }

        this.rejectionMailData = prepareResponse.data;
        await this.ensureRejectionAssetsLoaded(true);
        this.renderRejectionTemplate();
        await this.$nextTick();

        const rejectionImageBytes = await this.buildRejectionImageBytes();
        this.rejectionPreviewImageBytes = rejectionImageBytes;
        this.rejectionPreviewImageDataUrl = `data:image/png;base64,${rejectionImageBytes}`;
        this.rejectionPreviewReady = true;
      } catch (error) {
        this.$fun.alert(
          error?.response?.data || "Error al generar preview de rechazo",
          "error"
        );
      } finally {
        this.generatingRejectionPreview = false;
      }
    },
    async ensureRejectionAssetsLoaded(forceReload = false) {
      if (this.rejectionAssetsLoaded && !forceReload) return;
      try {
        const response = await HmnCandidateProcessService.getRejectionAssets(
          this.$fun.getUserID()
        );

        if (response.status === 200) {
          this.rejectionTemplateHtmlRaw = response.data.TemplateHtml;
          this.rejectionBackgroundImageDataUrl =
            response.data.BackgroundImageDataUrl;
        }
      } finally {
        this.rejectionAssetsLoaded = true;
      }
    },
    renderRejectionTemplate() {
      let html = this.rejectionTemplateHtmlRaw || "";

      // Replace placeholders
      html = html.replace(
        /\{\{\s*candidateName\s*\}\}/gi,
        this.rejectionMailData?.FullName || ""
      );
      html = html.replace(
        /\{\{\s*fullName\s*\}\}/gi,
        this.rejectionMailData?.FullName || ""
      );
      html = html.replace(
        /\{\{\s*positionName\s*\}\}/gi,
        this.rejectionMailData?.PositionName || ""
      );
      html = html.replace(/\{\{\s*logoUrl\s*\}\}/gi, this.rejectionLogoUrl);
      // Apply background as inline style to ensure same behavior as welcome template.
      html = html.replace(/\{\{\s*backgroundImageUrl\s*\}\}/gi, "");

      // Extract and scope styles
      let scopedStyle = "";
      const styleMatches = [
        ...html.matchAll(/<style[^>]*>([\s\S]*?)<\/style>/gi),
      ];
      if (styleMatches.length) {
        const rawCss = styleMatches.map((m) => m[1] || "").join("\n");
        const prefixedCss = rawCss.replace(
          /(^|})\s*([^@{}][^{]+)\{/g,
          (full, brace, selectors) => {
            const scopedSelectors = selectors
              .split(",")
              .map((selector) => {
                const s = selector.trim();
                if (!s) return s;
                if (s.startsWith(".rejection-template-render")) return s;
                if (s === "body" || s === "html" || s === ":root")
                  return ".rejection-template-render";
                return `.rejection-template-render ${s}`;
              })
              .join(", ");
            return `${brace} ${scopedSelectors} {`;
          }
        );

        scopedStyle = `<style>${prefixedCss}</style>`;
      }

      html = html.replace(/<head[^>]*>[\s\S]*?<\/head>/gi, "");
      html = html.replace(/<style[^>]*>[\s\S]*?<\/style>/gi, "");
      html = html.replace(/<!DOCTYPE[^>]*>/gi, "");
      html = html.replace(/<html[^>]*>/gi, "");
      html = html.replace(/<\/html>/gi, "");
      html = html.replace(/<body[^>]*>/gi, "");
      html = html.replace(/<\/body>/gi, "");

      if (scopedStyle) {
        html = `${scopedStyle}${html}`;
      }

      if (this.rejectionBackgroundImageDataUrl) {
        const bgStyle = `background-image:url('${this.rejectionBackgroundImageDataUrl}');width:650px;background-size:cover;background-position:center bottom;background-repeat:no-repeat;`;
        html = html.replace(
          /<div\s+class=["']container["']\s*>/i,
          `<div class="container" style="${bgStyle}">`
        );
      }

      this.rejectionTemplateHtml = html;
    },
    async buildRejectionImageBytes() {
      const element = document.querySelector(".rejection-template-render");
      if (!element) {
        throw new Error("Elemento rejection-template-render no encontrado");
      }

      if (document.fonts?.ready) {
        await Promise.race([
          document.fonts.ready,
          new Promise((resolve) => setTimeout(resolve, 1200)),
        ]);
      }

      const blob = await html2canvas(element, {
        allowTaint: true,
        useCORS: true,
        backgroundColor: "#ffffff",
      }).then((canvas) => {
        return new Promise((resolve) => {
          canvas.toBlob(resolve);
        });
      });

      return this.blobToBase64(blob);
    },
    async confirmRejectionSelection() {
      if (!this.rejectionMailData?.EmailTo) {
        this.$fun.alert("El candidato no tiene correo para envío", "warning");
        return;
      }

      this.sendingRejectionEmail = true;
      try {
        const rejectionImageBytes =
          this.rejectionPreviewImageBytes ||
          (await this.buildRejectionImageBytes());
        const safeName = (
          this.rejectionMailData.FullName || "Candidato"
        ).replace(/\s+/g, "_");

        const attachments = [
          {
            attachmentBytes: rejectionImageBytes,
            nameFile: `Resultado_${safeName}.png`,
            contentId: "AttachmentFile",
          },
        ];

        const mailPayload = {
          emailTo: this.selectedCandidate.PemEmail,
          subject:
            this.rejectionMailData.Subject ||
            "[SE] Resultado de tu participación",
          bodyMail: `
            <p><img src="cid:AttachmentFile" style="max-width: 100%;" /></p>
          `,
          includeDefaultTemplateAttachments: false,
          attachments,
        };

        const enqueueResponse = await GenEmailService.sendEmailWithAttach(
          mailPayload,
          this.$fun.getUserID()
        );

        if (
          enqueueResponse?.status !== 200 ||
          enqueueResponse?.data?.queued !== true
        ) {
          throw new Error("No se pudo encolar el correo en Hangfire");
        }

        await HmnCandidateProcessService.updateStatus(
          this.selectedCandidate.CprID,
          0,
          "",
          this.$fun.getUserID()
        );
        await HmnCandidateProcessService.setNotificationSent(
          { CprID: this.selectedCandidate.CprID, CprSendNotification: true },
          this.$fun.getUserID()
        );
        this.$fun.alert("Candidato rechazado y correo enviado", "success");
        this.rejectionDialog = false;
        this.selectedCandidate = null;
        this.rejectionMailData = null;
        this.loadCandidates();
      } catch (error) {
        this.$fun.alert(
          error?.response?.data || "Error al enviar correo de rechazo",
          "error"
        );
      } finally {
        this.sendingRejectionEmail = false;
      }
    },
    async viewInterviewResponses(item) {
      this.responsesDialog = true;
      this.loadingResponses = true;
      try {
        if (
          Array.isArray(this.cachedQuestions) &&
          this.cachedQuestions.length > 0
        ) {
          this.questionsMap = {};
          this.cachedQuestions.forEach((q) => {
            this.questionsMap[q.DedValue] = q.DedDescription;
          });
        }

        // ✅ Cargar respuestas del candidato
        const responsesResponse =
          await HmnCandidateProcessService.getInterviewResponses(
            item.CprID,
            this.$fun.getUserID()
          );
        if (responsesResponse.status === 200) {
          this.interviewResponses = responsesResponse.data;
        }
      } catch (error) {
        this.$fun.alert("Error al cargar respuestas", "error");
        console.error("Error:", error);
      } finally {
        this.loadingResponses = false;
      }
    },
    getQuestionText(dedValue) {
      // ✅ Obtener del mapeo cargado desde el servidor
      return this.questionsMap[dedValue] || `Pregunta ${dedValue}`;
    },
    async bossApprove(item) {
      // ✅ Validación: Solo el jefe responsable puede aprobar en etapa 5
      if (!this.isResponsibleBoss) {
        this.$fun.alert(
          "Solo el jefe del área puede aprobar candidatos",
          "error"
        );
        return;
      }

      // Aprobar: Avanzar a etapa 6 (PsychoEval), CprStatus se mantiene en 1
      try {
        await HmnCandidateProcessService.advanceStage(
          item.CprID,
          6, // PsychoEval
          "Aprobado por jefe de área",
          this.$fun.getUserID()
        );
        this.$fun.alert(
          "Candidato aprobado y avanzado a Evaluación Psicológica",
          "success"
        );
        this.loadCandidates();
      } catch (error) {
        this.$fun.alert(
          error?.response?.data || "Error al aprobar candidato",
          "error"
        );
      }
    },
    async bossReject(item) {
      // ✅ Validación: Solo el jefe responsable puede rechazar en etapa 5
      if (!this.isResponsibleBoss) {
        this.$fun.alert(
          "Solo el jefe del área puede rechazar candidatos",
          "error"
        );
        return;
      }

      // Rechazar: CprStatus = 0, se mantiene en etapa 5
      try {
        await HmnCandidateProcessService.updateStatus(
          item.CprID,
          0,
          "Rechazado por jefe de área",
          this.$fun.getUserID()
        );
        this.$fun.alert("Candidato rechazado", "success");
        this.loadCandidates();
      } catch (error) {
        this.$fun.alert(
          error?.response?.data || "Error al rechazar candidato",
          "error"
        );
      }
    },
    async bossReturn(item) {
      // ✅ Validación: Solo el jefe responsable puede devolver en etapa 5
      if (!this.isResponsibleBoss) {
        this.$fun.alert(
          "Solo el jefe del área puede devolver candidatos",
          "error"
        );
        return;
      }

      // Devolver: CprStatus = 1, retrocede a etapa 4 (Interview)
      try {
        await HmnCandidateProcessService.advanceStage(
          item.CprID,
          4, // Interview
          "Devuelto por jefe de área para re-evaluación",
          this.$fun.getUserID()
        );
        this.$fun.alert(
          "Candidato devuelto a Entrevista Preliminar",
          "success"
        );
        this.loadCandidates();
      } catch (error) {
        this.$fun.alert(
          error?.response?.data || "Error al devolver candidato",
          "error"
        );
      }
    },
  },
};
</script>

<style scoped>
@import url("https://fonts.googleapis.com/css2?family=Fraunces:wght@600&family=Manrope:wght@400;600;700&display=swap");

.rpr-page {
  --ink: #1e293b;
  --muted: #64748b;
  --accent: #b45309;
  --accent-soft: #fff7ed;
  --surface: #ffffff;
  --surface-soft: #f8fafc;
  --border: #e2e8f0;
  --shadow-soft: 0 8px 28px rgba(15, 23, 42, 0.07);
  --shadow-card: 0 12px 32px rgba(15, 23, 42, 0.08);
  background: radial-gradient(
      1100px 500px at 0% -10%,
      #ffedd5 0%,
      rgba(255, 237, 213, 0) 60%
    ),
    radial-gradient(
      900px 420px at 100% -5%,
      #dbeafe 0%,
      rgba(219, 234, 254, 0) 58%
    ),
    linear-gradient(180deg, #f8fafc 0%, #f1f5f9 100%);
  min-height: calc(100vh - 75px);
  padding: 28px;
  padding-bottom: 56px;
  font-family: "Manrope", sans-serif;
  color: var(--ink);
  box-sizing: border-box;
}

.rpr-hero {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 14px;
  background: linear-gradient(125deg, #0f172a 0%, #1e293b 55%, #334155 100%);
  color: #f8fafc;
  border-radius: 20px;
  border: 1px solid rgba(255, 255, 255, 0.14);
  box-shadow: var(--shadow-soft);
  padding: 24px 28px;
  margin-bottom: 24px;
}

.rpr-hero__kicker {
  text-transform: uppercase;
  letter-spacing: 0.14em;
  font-size: 0.7rem;
  font-weight: 700;
  color: rgba(248, 250, 252, 0.75);
}

.rpr-hero__title {
  font-family: "Fraunces", serif;
  font-size: clamp(1.5rem, 2.4vw, 2rem);
  line-height: 1.15;
  margin: 8px 0 6px;
}

.rpr-hero__subtitle {
  margin: 0;
  max-width: 560px;
  color: rgba(248, 250, 252, 0.82);
}

.rpr-hero__badge {
  background: rgba(255, 255, 255, 0.12);
  border: 1px solid rgba(255, 255, 255, 0.24);
  backdrop-filter: blur(2px);
  padding: 10px 16px;
  border-radius: 999px;
  font-size: 0.82rem;
  font-weight: 700;
  letter-spacing: 0.04em;
}

.rpr-container {
  max-width: 1400px;
}

.rpr-card {
  border-radius: 18px;
  border: 1px solid var(--border);
  background: var(--surface);
  box-shadow: var(--shadow-soft);
  transition: transform 0.2s ease, box-shadow 0.2s ease;
}

.rpr-card:hover {
  transform: translateY(-1px);
  box-shadow: var(--shadow-card);
}

.rpr-card__header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 12px;
  padding: 18px 20px 10px;
}

.rpr-card__title {
  margin: 0;
  font-size: 1.05rem;
  font-weight: 700;
}

.rpr-card__hint {
  color: var(--muted);
  font-size: 0.8rem;
}

.rpr-search {
  max-width: 260px;
}

.rpr-table {
  padding: 2px 14px 16px;
}

.rpr-action {
  text-transform: none;
}

.rpr-detail {
  border-radius: 20px;
  border: 1px solid var(--border);
  box-shadow: var(--shadow-card);
}

.rpr-detail__header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: linear-gradient(180deg, #ffffff 0%, #f8fafc 100%);
  padding: 18px 22px 12px;
  border-bottom: 1px solid var(--border);
}

.rpr-detail__header h3 {
  margin: 0;
  font-weight: 700;
}

.rpr-detail__header p {
  margin: 4px 0 0;
  color: var(--muted);
}

.rpr-detail__body {
  padding-top: 14px;
}

.rpr-meta {
  display: grid;
  gap: 10px;
  background: linear-gradient(180deg, var(--accent-soft) 0%, #fffaf5 100%);
  border: 1px solid #fed7aa;
  border-radius: 16px;
  padding: 16px;
  font-size: 0.9rem;
}

.rpr-meta span {
  color: var(--muted);
  display: block;
  font-size: 0.72rem;
  text-transform: uppercase;
  letter-spacing: 0.09em;
}

.rpr-meta strong {
  font-size: 1.02rem;
  color: #0f172a;
}

.rpr-actions {
  display: flex;
  flex-wrap: wrap;
  justify-content: flex-end;
  gap: 8px;
  margin-bottom: 14px;
}

.rpr-table__actions {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
}

.rpr-table__actions .v-btn,
.rpr-actions .v-btn,
.rpr-action {
  border-radius: 10px;
  font-weight: 700;
  letter-spacing: 0.01em;
  text-transform: none;
}

.rpr-actions .v-btn:not(.v-btn--text),
.rpr-action.v-btn:not(.v-btn--text) {
  box-shadow: 0 6px 16px rgba(15, 23, 42, 0.12);
}

.rpr-table .v-chip {
  border-radius: 999px;
  font-weight: 700;
}

.rpr-candidate {
  border-radius: 18px;
  border: 1px solid var(--border);
  box-shadow: var(--shadow-soft);
}

.welcome-template-wrapper {
  position: fixed;
  top: -10000px;
  left: -10000px;
  width: 650px;
  background: #ffffff;
}

.welcome-template-render {
  width: 650px;
  min-height: 630px;
  box-sizing: border-box;
  background: #ffffff;
}
.welcome-preview-container {
  margin-bottom: 16px;
}

.welcome-preview-box {
  border: 1px solid var(--border);
  border-radius: 14px;
  padding: 16px;
  background: var(--surface-soft);
  overflow: auto;
  max-height: 500px;
}

.welcome-template-preview {
  width: 650px;
  margin: 0 auto;
  background: #ffffff;
  border-radius: 12px;
  box-shadow: 0 8px 24px rgba(15, 23, 42, 0.14);
}

.welcome-preview-image {
  width: 650px;
  max-width: 100%;
  display: block;
  margin: 0 auto;
  background: #ffffff;
  border-radius: 12px;
  box-shadow: 0 8px 24px rgba(15, 23, 42, 0.14);
}

.rejection-template-wrapper {
  position: fixed;
  top: -10000px;
  left: -10000px;
  width: 650px;
  background: #ffffff;
}

.rejection-template-render {
  width: 650px;
  min-height: 630px;
  box-sizing: border-box;
  background: #ffffff;
}

.rejection-template-preview {
  width: 650px;
  margin: 0 auto;
  background: #ffffff;
  border-radius: 12px;
  box-shadow: 0 8px 24px rgba(15, 23, 42, 0.14);
}

@media (max-width: 960px) {
  .rpr-page {
    padding: 16px;
    padding-bottom: 34px;
  }

  .rpr-hero {
    flex-direction: column;
    align-items: flex-start;
    padding: 18px;
  }

  .rpr-hero__badge {
    align-self: flex-start;
  }

  .rpr-card__header {
    flex-direction: column;
    align-items: flex-start;
  }

  .rpr-search {
    width: 100%;
    max-width: 100%;
  }

  .rpr-actions {
    justify-content: flex-start;
  }
}
</style>