<template>
  <v-card elevation="2" class="mx-auto">
    <v-card-title class="text-h5 font-weight-light">
      <v-icon left color="primary">mdi-file-tree</v-icon>
      Crear Circuito de Firmas
    </v-card-title>
    <v-divider></v-divider>
    <v-card-text class="pt-6">
      <v-row>
        <v-col cols="12" md="6">
          <v-text-field
            v-model="circuitName"
            label="Nombre del Evento / Circuito"
            outlined
            dense
          ></v-text-field>
        </v-col>
        <v-col cols="12" md="6">
          <v-file-input
            v-model="files"
            label="Seleccionar Documentos PDF"
            multiple
            accept=".pdf"
            outlined
            dense
            prepend-icon="mdi-file-pdf-box"
          ></v-file-input>
        </v-col>
      </v-row>

      <div class="text-h6 mb-2">Firmantes (Arrastrar para reordenar)</div>
      
      <v-list two-line class="elevation-1 mb-4">
        <draggable v-model="signers" @end="updateOrder">
          <v-list-item v-for="(signer, index) in signers" :key="signer.id" style="cursor: move; border-bottom: 1px solid #eee;">
            <v-list-item-avatar color="grey lighten-2">
              <span class="black--text">{{ index + 1 }}</span>
            </v-list-item-avatar>
            <v-list-item-content>
              <v-list-item-title>{{ signer.fullName }}</v-list-item-title>
              <v-list-item-subtitle>DNI: {{ signer.dni }}</v-list-item-subtitle>
            </v-list-item-content>
            <v-list-item-action>
              <v-btn icon color="error" @click="removeSigner(index)">
                <v-icon>mdi-delete</v-icon>
              </v-btn>
            </v-list-item-action>
          </v-list-item>
        </draggable>
      </v-list>

      <v-row align="center">
        <v-col cols="12" md="8">
          <s-toolbar-person 
            :addBirthDate="false" 
            :addTypeSex="false" 
            :typeperson="1"
            :searchDefault="false" 
            @returnPerson="addSigner" 
            label="Buscar Firmante"
          />
        </v-col>
      </v-row>

      <v-alert v-if="message" :type="alertType" dense text class="mt-4">
        {{ message }}
      </v-alert>

    </v-card-text>
    <v-card-actions class="px-6 pb-6">
      <v-spacer></v-spacer>
      <v-btn color="primary" @click="createCircuit" :loading="loading" :disabled="signers.length === 0 || files.length === 0 || !circuitName">
        Crear e Iniciar Circuito
      </v-btn>
    </v-card-actions>
  </v-card>
</template>

<script>
import draggable from 'vuedraggable';
import SToolbarPerson from "../../../components/Utils/Person/sToolbarPerson";
import SignatureCircuitService from "../../../services/General/SignatureCircuitService";

export default {
  name: 'SignatureCircuitCreate',
  components: {
    draggable,
    SToolbarPerson
  },
  data() {
    return {
      circuitName: '',
      files: [],
      signers: [],
      message: '',
      alertType: 'info',
      loading: false
    };
  },
  methods: {
    addSigner(person) {
      console.log("Persona seleccionada para firmante:", person);
      
      // Validar que la persona tenga un usuario asociado
      if (!person.UsrID) {
        this.message = "La persona seleccionada no tiene un usuario de sistema asociado (UsrID es nulo).";
        this.alertType = "warning";
        return;
      }

      // Evitar duplicados
      if (this.signers.find(s => s.dni === person.PrsDocumentNumber)) {
        this.message = "El firmante ya está en la lista.";
        this.alertType = "warning";
        return;
      }
      
      this.signers.push({
        id: Date.now(), // ID temporal para v-for key
        userId: person.UsrID, // ID de usuario para el backend
        dni: person.PrsDocumentNumber,
        fullName: person.NtpFullName,
        order: this.signers.length + 1
      });
      this.message = "";
    },
    removeSigner(index) {
      this.signers.splice(index, 1);
      this.updateOrder();
    },
    updateOrder() {
      this.signers.forEach((s, index) => {
        s.order = index + 1;
      });
    },
    async createCircuit() {
      this.loading = true;
      this.message = "";
      try {
        const formData = new FormData();
        formData.append('circuitName', this.circuitName);
        
        // Agregar archivos
        for (let i = 0; i < this.files.length; i++) {
            formData.append('files', this.files[i]);
        }

        // Agregar firmantes (solo IDs ordenados)
        const signerIds = this.signers.map(s => s.userId);
        formData.append('signers', JSON.stringify(signerIds));

        const response = await SignatureCircuitService.create(formData, this.$fun.getUserID());
        
        if (response.data && response.data.success) {
             this.message = `Circuito creado exitosamente (ID: ${response.data.circuitId}). Se ha notificado al primer firmante.`;
             this.alertType = "success";
             // Limpiar formulario
             this.circuitName = "";
             this.files = [];
             this.signers = [];
        } else {
             throw new Error("Error desconocido al crear el circuito.");
        }

      } catch (e) {
        this.message = e.response?.data?.Message || e.message || "Error al crear circuito.";
        this.alertType = "error";
      } finally {
        this.loading = false;
      }
    }
  }
};
</script>
