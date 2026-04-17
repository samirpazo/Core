<template>
  <div>
      <v-col lg="12">
        <s-crud 
        add 
        edit 
        height="auto"
        :filter="filter"
        remove 
        title="SOLICITUD DE REQUERIMIENTOS" 
        :config="config"    
        @save="save($event)" 
        searchInput 
        @rowSelected="rowSelected($event)" 
        >
          <template v-slot:filter>
            <v-container>
              <v-row>
                <v-col sm="4">
                  <s-text
										label="Descripción Requerimiento"
										v-model="filter.DescriptionRequirement"
									></s-text>
                </v-col>
              </v-row>
            </v-container>
          </template>

          <template scope="props">
            <v-container>
              <v-row justify="center">
                <v-col cols="4" sm="4" md="4">
                  <s-date label="Fecha Solicitud" type="datetime" v-model="props.item.RequestDate" clearable>
                  </s-date>
                </v-col>

                <v-col cols="4" sm="4" md="4">
                  <s-select-definition label="Area Solicitante" :def="1371" v-model="props.item.TypeRequestingArea"
                    clearable>
                  </s-select-definition>
                </v-col>

                <v-col cols="4" sm="4" md="4">
                  <s-toolbar-person 
										noCamera 
										noEdit 
										label="Usuario Solicitante" 
										v-model="props.item.PrsIDRequestingName" 
										@returnPerson="returnPersonRequesting($event, props.item)"
									/>
                </v-col>

              </v-row>
              <v-row justify="start">
                <v-col cols="8" sm="8" md="8">
                  <s-textarea label="Descripción" v-model="props.item.DescriptionRequirement"></s-textarea>
                </v-col>

                <v-col cols="4" sm="4" md="4">
                  <s-textarea label="Observación" v-model="props.item.Observation"></s-textarea>
                </v-col>

              </v-row>

              <v-row justify="center">

                <v-col cols="4" sm="4" md="4">
                  <s-select-task-project
                      noDefault
											full
											return-object
											label="Objetivo"
											clearable
											v-model="props.item.TkpID"
									></s-select-task-project>
                </v-col>

                <v-col cols="4" sm="4" md="4">
                  <s-select-definition label="Sistema Afectado" :def="1604" v-model="props.item.TypeSystemSunshine"
                    clearable></s-select-definition>
                </v-col>

                <v-col cols="4" sm="4" md="4">

                  <s-toolbar-person 
										noCamera 
										noEdit 
										label="Aprobado por" 
										v-model="props.item.PrsIDApprovingName" 
										@returnPerson="returnPersonApproving($event, props.item)"
									/>
                </v-col>

              </v-row>

              <v-row justify="center">

                <v-col cols="4" sm="4" md="4">
                  <s-select-definition label="Prioridad" :def="1392" v-model="props.item.TypeRequirementPriority"
                    clearable></s-select-definition>
                </v-col>

                <v-col cols="4" sm="4" md="4">
                  <s-select-definition label="Estado" :def="1393" v-model="props.item.TypeTaskDevelopers"
                    clearable></s-select-definition>
                </v-col>

                <v-col cols="4" sm="4" md="4">
                  <s-select-definition label="Tipo de solicitud" :def="1620" v-model="props.item.TypeRequest"
                    clearable></s-select-definition>
                </v-col>

              </v-row>

              <v-row justify="center">

                <v-col cols="4" sm="4" md="4">
                  <s-date label="Fecha de Entrega" type="datetime" v-model="props.item.EntryDate" clearable>
                  </s-date>
                </v-col>

                <v-col cols="4" sm="4" md="4">
                  <s-date label="Fecha de Implementacion" type="datetime" v-model="props.item.ImplementationDate"
                    clearable>
                  </s-date>
                </v-col>

                <v-col cols="4" sm="4" md="4">
                  <s-toolbar-person 
										noCamera 
										noEdit 
										label="Responsable TI" 
										v-model="props.item.PrsIDResponsibleName" 
										@returnPerson="returnPersonResponsible($event, props.item)"
									/>
                </v-col>

              </v-row>

              <v-row justify="start">
                <v-col cols="4" sm="4" md="4">
                  <v-row>
                    <v-col lg="10"
                      ><v-file-input
                        label="Anexo 01"
                        v-model="Attach1"
                        hide-details
                    /></v-col>
                    <v-col
                      ><v-btn
                        color="success"
                        class="mt-5"
                        :disabled="false"
                        icon
                        x-small
                        @click="openFile(Attach1)"
                      >
                        <v-icon>mdi-download</v-icon>
                      </v-btn></v-col
                    >
                  </v-row>
                </v-col>           
              </v-row>
         
            </v-container>
          </template>
         		<template v-slot:Attach1="{ row }">
						<!-- {{ row.FilePathName }} -->
						<v-btn v-if="row.Attach1 != null" color="success" class="mt-5" :disabled=false icon x-small @click='openFile(row.Attach1)'> <v-icon>mdi-download</v-icon>  </v-btn>
					</template>

        </s-crud>
      </v-col>
  </div>
</template>


<script>
import _sRequirementsRequestService from '@/services/InformationTechnology/RequirementsRequest.js';
import sTextarea from '../../../components/Utils/sTextarea.vue';
import sUser from "@/views/Security/UserOption/User.vue";
import sSelectAssigned from '../../../components/Utils/SSelectAssigned.vue';
import sToolbarPerson from "@/components/Utils/Person/sToolbarPerson";
import sSelectTaskProject from '../../../components/Utils/SSelectTaskProject.vue';
import _sGeneral from "@/services/HelperService.js";

export default {
  components: { sTextarea, sUser ,sSelectAssigned,sToolbarPerson,sSelectTaskProject},
  props: {
    TkpID: 0,
  },
  data() {
    return {
      selected : {},
      filter: {
      DescriptionRequirement: ""
      },
      config: {
        model: {
          RrID: "ID",
          RequestDate: "datetime",
          EntryDate: "datetime",
          ImplementationDate: "datetime",
          Attach1: "FilePathDownload",
        },
        service: _sRequirementsRequestService,
        headers: [
          { text: "ID", value: "RrID" },
          { text: "Fecha Solicitud", value: "RequestDate" },
          { text: "Area Solicitante", value: "TypeRequestingAreaName" },
          { text: "Usuario Solitante", value: "PrsIDRequestingName" },
          { text: "Aprobado por", value: "PrsIDApprovingName" },
          { text: "Descripción", value: "DescriptionRequirement" },
          { text: "Tipo de proyecto", value: "TkpIDName" },
          { text: "Sistema Afectado", value: "TypeSystemSunshineName" },
          { text: "Tipo de Solicitud", value: "TypeRequestName" },
          { text: "Prioridad", value: "TypeRequirementPriorityName" },
          { text: "Estado", value: "TypeTaskDevelopersName" },
          { text: "Responsable TI", value: "PrsIDResponsibleName" },
          { text: "Fecha de entrega", value: "EntryDate" },
          { text: "Fecha de Implementación", value: "ImplementationDate" },
          { text: "Observación", value: "Observation" },
          {text: "Archivo", value: "Attach1"},
        ],
      }

    };
  },
  methods: {
    save(item) {

      let today = new Date();

      if(!item.DescriptionRequirement){
        this.$fun.alert("Es obligatorio ingresar la descripcion del requemiento", "warning");
        return;
      }

      if(!item.RequestDate){
        this.$fun.alert("Es obligatorio ingresar la fecha de solicitud", "warning");
        return;
      }
      else if(item.RequestDate>today){
        this.$fun.alert("La fecha de solicitud no puede ser superior a la actual", "warning");
        return;
      }

      if(item.EntryDate&&(item.EntryDate<item.RequestDate)){
        this.$fun.alert("La fecha de entrega no puede ser inferior a la fecha de solicitud", "warning");
        return;
      }

      if(item.ImplementationDate&&(item.ImplementationDate<item.EntryDate || item.ImplementationDate<item.RequestDate)){
        this.$fun.alert("La fecha de implementacion no puede ser inferior a la fecha de solicitud o fecha de entrega", "warning");
        return;
      }

      if (item.TkpID)
        item.TkpID=item.TkpID.TkpID
      else
        item.TkpID=null

      item.UsrCreateID = this.$fun.getUserID();
      item.UsrUpdateID = this.$fun.getUserID();
      item.Attach1 = this.Attach1 != null ? this.Attach1.name : "";
      if (item.SecStatus == null) item.SecStatus = 1;

      console.log("item save", item);

      if (this.Attach1 instanceof File) {
         const formData = new FormData();
          formData.append("file", this.Attach1); // nombre claro

          _sGeneral.uploadfile("TicRequirementsRequest", this.$fun.getUserID(), formData, 3)
              .then(response => {
                  if (response.status === 200) {
                      console.log("Archivo subido correctamente");
                  }
              });
      }

      item.save();
    },
    rowSelected(items) {
      if (items.length > 0) {
        		
				this.Attach1 = null;
        const selected = items[0];
        this.selected = selected;

        
        if (selected.Attach1) {
            this.Attach1 = { name: selected.Attach1 };
        } else {
            this.Attach1 = null;
        }
        console.log('imprime anexo')
        console.log(this.Attach1)

      }
    },
    returnPersonRequesting(value, item) {
				item.PrsIDRequesting =value.PrsID;
        item.PrsIDRequestingName=value.NtpFullName;
			},
    returnPersonApproving(value, item) {
				item.PrsIDApproving =value.PrsID;
        item.PrsIDApprovingName=value.NtpFullName;
			},
    returnPersonResponsible(value, item) {
				item.PrsIDResponsible =value.PrsID;
        item.PrsIDResponsibleName=value.NtpFullName;
			},

   openFile(nameFile) {
				_sGeneral.download(nameFile, this.$fun.getUserID()).then((r) => {
					if (r.status === 200) {
						// console.log("Imprime :", r);
						this.$fun.downloadHttp(r);
					}       
				});
			},
  },



}
</script>

<style scoped></style>