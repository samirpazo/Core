<template>
  <v-card>
    <v-toolbar dense color="primary" height="40" dark label="Nuevo Contrato">
      <h3>Edición del Contrato</h3>
      <v-spacer></v-spacer>
      <div>
        <v-btn
          fab
          class="elevation-0 mr-3"
          small
          color="primary"
          dark
          @click="guardarTotal()"
          ><v-icon>mdi-content-save</v-icon></v-btn
        >
      </div>
      <v-btn
        fab
        class="elevation-0"
        small
        color="primary"
        dark
        @click="close()"
      >
        <v-icon>mdi-close</v-icon>
      </v-btn>
    </v-toolbar>
    <v-row>
      <v-col cols="12" sm="12" lg="12">
        <v-row>
          <v-col cols="12" sm="12" lg="12">
            <!-- Definir las pestañas -->
            <v-tabs v-model="currentTab" centered>
              <!-- <v-tab>Datos Personales</v-tab> -->
              <v-tab  href="#DataLabor"   >Datos Laborales  </v-tab>
              <v-tab  href="#DataInsured" >Datos Asegurados </v-tab>
              <v-tab  href="#DataBancking">Datos Bancarios  </v-tab>
            </v-tabs>

            <!-- Contenido de las pestañas -->
            <keep-alive>
            <v-tabs-items v-model="currentTab">
              <!-- Contenido para la pestaña de "Datos Personales" -->
              <!-- <v-tab-item>
                        <v-card class="pa-4">
                          <v-row justify="center">
                            <v-col md="9" lg="9" sm="12">
                              <v-btn block color="success" @click="openDialog">AddPerson</v-btn>
                            </v-col> -->
              <!-- <v-col md="9" lg="9" sm="12">
                              <s-add-person ref="sAddPerson" :full="true" @search="search" @save="save" :visibleTitle="false" :dataPers="dataPers"   v-model:dni="dni"/>
                            </v-col>
                            <v-col md="3" lg="3" sm="12">
                              <v-img style="border-radius:10px;" height="300" :src="image" />
                              <v-btn color="primary" @click="openCamera" class="mt-4" v-if="image!==null">Tomar Foto</v-btn>
                              <v-btn color="success" @click="capturePhoto" class="mt-4" :disabled="!isCameraActive" v-if="image!==null">Capturar Foto</v-btn>
                              <div>   -->
              <!-- Elemento de video oculto para acceder a la cámara -->
              <!-- <video ref="video" style="width: 100%;" autoplay></video> -->
              <!-- Elemento de canvas para tomar la foto -->
              <!-- <canvas ref="canvas" style="display: none;"></canvas>
                              </div>
                            </v-col>   -->
              <!-- </v-row>
                        </v-card>
                      </v-tab-item> -->
              <!-- Contenido para la pestaña de "Datos Laborales" -->
             
              <v-tab-item :value="'DataLabor'">
                <v-card class="pa-4">
                  <v-row justify="center">
                    <v-col md="12" lg="9" sm="12">
                      <s-data-labor-edit
                        ref="sDataLabor"
                        :full="true"
                        :visibleTitle="false"
                        :datawork="objEdit"
                        :extension="extension"
                        :renovation="renovation"
                        @closeModals="closeModals()"
                      />
                    </v-col>
                  </v-row>
                </v-card>
              </v-tab-item>
              <!-- Contenido para la pestaña de "Datos Asegurados" -->
              <v-tab-item :value="'DataInsured'" v-if="!extension && !renovation">
                <v-card class="pa-4">
                  <v-row justify="center">
                    <v-col md="9" lg="9" sm="12">
                      <s-data-insured-edit
                        ref="sDataAsegurado"
                        :full="true"
                        :visibleTitle="false"
                        :datawork="objEdit"
                      />
                    </v-col>
                  </v-row>
                </v-card>
              </v-tab-item>
              <!-- Contenido para la pestaña de "Datos Bancarios" -->
              <v-tab-item :value="'DataBancking'" v-if="!extension && !renovation">
                <v-card class="pa-4">
                  <v-row justify="center">
                    <v-col md="9" lg="9" sm="12">
                      <s-data-bancking-edit
                        ref="sDataBancarios"
                        :full="true"
                        :visibleTitle="false"
                        :datawork="objEdit"
                      />
                    </v-col>
                  </v-row>
                </v-card>
              </v-tab-item>
            </v-tabs-items>
            </keep-alive>
            <v-card-actions> </v-card-actions>
          </v-col>        
          <v-dialog
            v-if="dialogEditPerson"
            v-model="dialogEditPerson"
            width="80%"
            style=" height:90%;"
          >
            <contract-person-add
              ref="textAddPerson"
              @personSaved="personSaved($event)"
              @toclose="closeDialog()"
            />
          </v-dialog>
        </v-row>
      </v-col>
    </v-row>
  </v-card>
</template>

<script>
import sAddPerson from "@/components/Utils/Person/sAddPerson.vue";
import sDataInsuredEdit from "@/components/Utils/RecursosHm/sDataInsuredEdit";
import sDataBanckingEdit from "@/components/Utils/RecursosHm/sDataBanckingEdit";
import sDataLaborEdit from "@/components/Utils/RecursosHm/sDataLaborEdit";
import _service from "@/services/HelperService";
import _sCttoService from "@/services/HumanResource/HmnContractService.js";
import _sWorkertService from "@/services/HumanResource/WorkerService.js";
import ContractPersonAdd from "@/views/HumanResource/AgreementPersonAdd.vue";
import {  provide } from 'vue'

export default {
  components: {
    sAddPerson,
    sDataLaborEdit,
    sDataInsuredEdit,
    sDataBanckingEdit,
    ContractPersonAdd,
  },
  props: {
    objEdit: { type: Object },
    extension: { type: Boolean , default: false},
    renovation: { type: Boolean , default: false},
  },
  data() {
    return {
      dni: "",
      dnii: "",
      currentTab: "tab-Funciones",
      person: null,
      image: null,
      isCameraActive: false, // Para saber si la cámara está activa
      dataTableTransport: [],
      item: {},
      objLot: {},
      dataWork: {},
      dataPers: {},
      dialogEditPerson: false,
      dates: {  // Declarar como un objeto normal
        AgtAdmissionDate: null,
        AgtEndDate: null
      }
    };
  },

  methods: {
    initialize() {
      if (this.objEdit && typeof this.objEdit === "object") {
      
    //     _sCttoService
    //       .workerPerson(this.objEdit.WkrID, this.$fun.getUserID())
    //       .then((r) => {
    //         if (r.status == 200) {
    //           console.log("dataWork: ", r.data);
    //           this.dataWork = r.data;
    //           // ServicePer.getNaturalPerson(this.item.DNI, this.$fun.getUserID()).then((r) => {
    //           //   if (r.status == 200) {
    //           //     console.log("dataPers: ",r.data);
    //           //     this.dataPers=r.data;
    //           //     console.log("datageneralp: ",this.dataPers);
    //           //     console.log("datageneralw: ",this.dataWork);
    //           //   }
    //           // });
    //         }
    //       });
      }
    },
    search(value) {
      if (value != null) {
        if (value.GenPerson.PrsDocumentNumber.length > 0)
          _service
            .getPhotoWorker(
              value.GenPerson.PrsDocumentNumber,
              this.$fun.getUserID()
            )
            .then((rsp) => {
              const blob = new Blob([rsp.data], { type: "image/jpg" });
              this.dnii = value.GenPerson.PrsDocumentNumber;
              let image = blob;
              var reader = new FileReader();
              reader.readAsDataURL(image);
              reader.onloadend = () => {
                this.image = reader.result;
              };
            });
        else this.image = null;
      } else {
        this.image = null;
      }
    },
    save() {
      this.image = null;
    },
    guardarTotal() {
      //const datosPersonales = this.$refs.sAddPerson.getData();
      const datosLaborales = this.$refs.sDataLabor?.getData();
      const datosAsegurados = this.$refs.sDataAsegurado?.getData();
      const datosBancarios = this.$refs.sDataBancarios?.getData();
      
      if (!datosLaborales ) {//|| datosBancarios === false || datosAsegurados === false) {
        console.log("Falta datos por Completar")
        return;
      }
      //console.log("Datos de OBJEDIT",this.objEdit);

      //console.log("Datos de Datos Laborales",datosLaborales);

      let worker = {
        WkrID       : this.objEdit.WkrID || null, 
        WkrScireID  : this.objEdit.WkrScireID ,
        WkrStatus   : this.objEdit.WkrStatus,
        NtpID       : datosLaborales.NtpID,
        Agreement   : [
          {
            ...datosLaborales,   
            AgtRenovation: this.renovation ? 1 : (datosLaborales.AgtRenovation || 0),         
            AgreementMovemts: [
              {
                ...datosLaborales,
                AmsChildrenQuantity   : datosLaborales.AgtChildrenQuantity,
                TypeAms               : this.renovation ? 1 : (this.extension ? 5 : (datosLaborales.AgtTerminationDate ? 4 : 2)),
                AmsBeginDate          : datosLaborales.AgtBeginDate,
                AmsEndDate            : datosLaborales.AgtEndDate,
                AmsTerminationDate    : datosLaborales.AgtTerminationDate,
                AmsMaximunDay         : datosLaborales.AgtMaximunDay,
                AmsSalary             : datosLaborales.AgtSalary,
                AmsAdmissionDate      : datosLaborales.AgtAdmissionDate,
                AmsStatus             : 1,
                AgtStatus             : datosLaborales.AgtStatus,
                AmsRenovation         : this.renovation ? 1 : (datosLaborales.AgtRenovation || 0),
                AmsStartDateMovement  : datosLaborales.AmsStartDateMovement,
                AmsEndDateMovement    : this.$fun.getYesterday(datosLaborales.AmsStartDateMovement),                
                //SecStatus             : datosLaborales.AgtTerminationDate ? 0 : 1,              
                AmsMonthsProbation    : datosLaborales.AgtMonthsProbation,
                AmsServiceDescription : datosLaborales.AgtServiceDescription,
                UsrCreateID           : this.$fun.getUserID(),               
              }
            ],
           
          },
        ],
        Health      : datosAsegurados ? datosAsegurados.HmnHealth : null,
        Pension     : datosAsegurados ? datosAsegurados.HmnPension :null,
        BankAccount : datosBancarios || null,
        Supervision : datosLaborales.Supervision ? datosLaborales.Supervision : 1,
        Notification: this.objEdit.Notification,
        UsrCreateID : this.objEdit.WkrID  ? this.objEdit.UsrCreateID : this.$fun.getUserID(),
        UsrUpdateID : parseInt(this.$fun.getUserID()),
        SecStatus   : 1,
      };
    
      console.log("Data a Guardar",worker);
      //this.$refs.sDataAsegurado?.saveFile();                   
      this.$fun.alert('Seguro de Guardar?', 'question')
			.then(resp => {
        if(resp.value){
          _sWorkertService
            .save(worker, this.$fun.getUserID())
            .then(
              (x) => {
                //console.log("Data", x);
                if (x.status == 200) {
                  // if(datosAsegurados?.HmnPension?.PsnAttach?.size){
                    this.$refs.sDataAsegurado?.saveFile();                   
                  // }  
                  this.$fun.alert("Registrado Correctamene", "success");
                  this.closeModals();
                }              
              },
              (e) => {
                this.$fun.alert("Ocurrió un error-> " + e.response.data.Message, "error");
              }
            )
            .catch((error) => {
              console.error("Error al guardar el trabajador:", error);
              //this.$fun.alert("Ocurrió un error al registrar", "error");
            });
        }
      })
    },
    openDialog() {
      this.dialogEditPerson = true;
    },
    personSaved(event) {
      console.log("evento", event);
    },
    closeDialog() {
      this.dialogEditPerson = false;      
    },
    close() {
      this.$fun.alertFull('¿Está seguro de Salir?', 'question')
			.then(resp => {
        if(resp.value){
          this.$emit("close");
        }
      });
    },
    closeModals(){
      this.$emit("close");
    },
    cancelar() {},

    // Método para abrir la cámara
    openCamera() {
      navigator.mediaDevices
        .getUserMedia({ video: { width: 640, height: 480 } }) // Resolución baja
        .then((stream) => {
          this.$refs.video.srcObject = stream; // Asignar el stream al elemento <video>
          this.$refs.video.style.display = "block"; // Mostrar el video en la interfaz
          this.$refs.video.play(); // Reproducir video
          this.isCameraActive = true; // Indicar que la cámara está activa
        })
        .catch((err) => {
          console.error("Error al acceder a la cámara: ", err);
          this.isCameraActive = false;
        });
    },

    // Método para capturar la foto desde el video
    capturePhoto() {
      const video = this.$refs.video;
      const canvas = this.$refs.canvas;
      const ctx = canvas.getContext("2d");

      // Asegurarnos que el canvas tiene el mismo tamaño que el video
      canvas.width = video.videoWidth;
      canvas.height = video.videoHeight;

      // Dibujar el fotograma actual del video en el canvas
      ctx.drawImage(video, 0, 0, canvas.width, canvas.height);

      // Convertir la imagen a base64
      const dataUrl = canvas.toDataURL("image/jpeg");

      // Asignar la imagen capturada al estado `image`
      this.image = dataUrl;

      // Detener la cámara
      const stream = video.srcObject;
      const tracks = stream.getTracks();
      tracks.forEach((track) => track.stop());
      video.srcObject = null;
      this.isCameraActive = false;

      // Subir la imagen al servidor
      //this.uploadImage(dataUrl);
    },

    // Subir la imagen capturada al servidor
    uploadImage(imageData) {
      if (imageData != null) {
        // Crear un nuevo objeto FormData
        var formData = new FormData();

        // Convertir la imagen base64 a un Blob para enviar como archivo
        const byteString = atob(imageData.split(",")[1]); // Obtener los bytes de la imagen en base64
        const arrayBuffer = new ArrayBuffer(byteString.length);
        const uintArray = new Uint8Array(arrayBuffer);

        for (let i = 0; i < byteString.length; i++) {
          uintArray[i] = byteString.charCodeAt(i);
        }

        const file = new Blob([arrayBuffer], { type: "image/jpeg" });

        // Añadir el archivo al FormData
        formData.append("file", file, "photo.jpg"); // 'photo.jpg' es el nombre del archivo

        // Ahora envía el FormData al backend
        _service
          .uploadfile(this.dnii, this.$fun.getUserID(), formData, 12)
          .then((resp) => {
            if (resp.status == 200) {
              this.photoSampling = [];
              this.$fun.alert("Cargado correctamente", "success");
              return;
            }
          })
          .catch((error) => {
            console.error("Error al subir la imagen: ", error);
          });
      } else {
        this.$fun.alert("Sin archivo para subir");
      }
    },
  },
  watch:{
    currentTab(){
      console.log(this.currentTab);
    }
  },
  created() {
    if (this.objEdit && typeof this.objEdit === "object") {
      this.item = Object.assign({}, this.objEdit);
    } else {
      this.item = {}; // En caso de que objEdit sea null o undefined
    }
      
    this.initialize();

    // Proporcionar los datos a los hijos
    this.dates.AgtAdmissionDate = this.item.AgtAdmissionDate || null;
    this.dates.AgtEndDate = this.item.AgtEndDate || null;
    provide('contractDates', this.dates);
  },
  
  mounted(){
    
  },
};
</script>
