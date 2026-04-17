<template>
  <v-dialog v-model="dialog" max-width="700" persistent>
    <v-card>
      <v-card-title class="headline">
        Responder preguntas de entrevista
      </v-card-title>
      <v-card-text>
        <p class="mb-4">
          Completa las respuestas basadas en la entrevista preliminar con el candidato:
        </p>
        <div v-if="loadingQuestions" class="text-center py-4">
          <v-progress-circular indeterminate color="primary" />
          <p class="mt-2 caption">Cargando preguntas...</p>
        </div>
        <v-form v-else-if="questionsToAnswer.length > 0" ref="answerForm">
          <div 
            v-for="question in questionsToAnswer" 
            :key="question.DedValue"
            class="mb-4"
          >
            <!-- Pregunta de texto -->
            <v-text-field
              v-if="question.DedFormat === 'text'"
              v-model="answers[question.DedValue]"
              :label="getLabel(question)"
              :rules="getValidationRules(question)"
              outlined
              dense
            />

            <!-- Pregunta de número -->
            <v-text-field
              v-else-if="question.DedFormat === 'number'"
              v-model="answers[question.DedValue]"
              :label="getLabel(question)"
              :rules="getValidationRules(question)"
              type="number"
              outlined
              dense
            />

            <!-- Pregunta de checkbox boolean -->
            <v-checkbox
              v-else-if="question.DedFormat === 'boolean[checkbox]'"
              v-model="answers[question.DedValue]"
              :label="getLabel(question)"
              :true-value="'Sí'"
              :false-value="'No'"
              dense
            />

            <!-- Pregunta de definición/select -->
            <s-select-definition
              v-else-if="question.DedFormat === 'def' && question.DedHelper"
              v-model="answers[question.DedValue]"
              :label="getLabel(question)"
              :def="parseInt(question.DedHelper)"
              :rules="getValidationRules(question)"
              outlined
              dense
            />

            <!-- Pregunta de textarea (fallback) -->
            <v-textarea
              v-else
              v-model="answers[question.DedValue]"
              :label="getLabel(question)"
              :rules="getValidationRules(question)"
              outlined
              dense
              rows="2"
            />
          </div>
        </v-form>
        <div v-else class="text-center py-4">
          <p class="grey--text">No hay preguntas configuradas</p>
        </div>
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn text @click="cancel">Cancelar</v-btn>
        <v-btn 
          color="primary" 
          :loading="loading" 
          @click="confirm"
          :disabled="questionsToAnswer.length === 0"
        >
          Confirmar y avanzar
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script>
import HmnRecruitmentProcessService from "@/services/HumanResource/RecruitmentProcess/HmnRecruitmentProcessService";

export default {
  name: "HmnInterviewResponsesForm",
  props: {
    value: {
      type: Boolean,
      default: false
    },
    questions: {
      type: Array,
      default: () => []
    },
    allQuestions: {
      type: Array,
      default: () => []
    },
    rprID: {
      type: Number,
      default: 0
    },
    loading: {
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      answers: {},
      allQuestionsFromDef: [],
      loadingQuestions: false
    };
  },
  computed: {
    dialog: {
      get() {
        return this.value;
      },
      set(val) {
        this.$emit('input', val);
      }
    },
    questionsToAnswer() {
      // Filtra las preguntas basadas en los IDs en this.questions
      if (!Array.isArray(this.questions) || this.questions.length === 0) {
        return [];
      }
      if (!Array.isArray(this.allQuestionsFromDef) || this.allQuestionsFromDef.length === 0) {
        return [];
      }
      return this.allQuestionsFromDef.filter(q => 
        this.questions.includes(q.DedValue)
      );
    }
  },
  watch: {
    dialog(newVal) {
      if (newVal) {
        // ✅ Cargar preguntas del servidor via endpoint
        this.loadQuestionsFromEndpoint();
      }
    }
  },
  methods: {
    loadQuestionsFromEndpoint() {
      // Primero intentar usar el cache del padre
      if (Array.isArray(this.allQuestions) && this.allQuestions.length > 0) {
        this.allQuestionsFromDef = this.allQuestions;
        this.initializeAnswers();
        return;
      }

      // Si no hay cache, cargar del servidor usando RprID
      this.loadingQuestions = true;
      HmnRecruitmentProcessService.getInterviewQuestions(this.rprID, this.$fun.getUserID())
        .then((response) => {
          if (response.status === 200 && Array.isArray(response.data)) {
            this.allQuestionsFromDef = response.data;
            console.log('Preguntas cargadas del servidor:', response.data.length);
            this.initializeAnswers();
          }
        })
        .catch((error) => {
          console.error('Error cargando preguntas:', error);
          this.$fun.alert('Error al cargar las preguntas', 'error');
        })
        .finally(() => {
          this.loadingQuestions = false;
        });
    },
    initializeAnswers() {
      this.answers = {};
      this.questionsToAnswer.forEach(q => {
        const defaultValue = q.DedFormat === 'boolean[checkbox]' ? 'No' : '';
        this.$set(this.answers, q.DedValue, defaultValue);
      });
    },
    getLabel(question) {
      const required = question.DedHelper2 === '1' ? ' *' : '';
      return question.DedDescription + required;
    },
    getValidationRules(question) {
      const rules = [];
      if (question.DedHelper2 === '1') {
        rules.push(v => !!v || 'Campo obligatorio');
      }
      return rules;
    },
    confirm() {
      if (this.$refs.answerForm && !this.$refs.answerForm.validate()) {
        this.$fun.alert("Completa los campos obligatorios", "warning");
        return;
      }
      this.$emit('confirm', this.answers);
    },
    cancel() {
      this.answers = {};
      this.dialog = false;
      this.$emit('cancel');
    }
  }
};
</script>

<style scoped>
.mb-4 {
  margin-bottom: 1rem;
}

.mb-2 {
  margin-bottom: 0.5rem;
}
</style>
