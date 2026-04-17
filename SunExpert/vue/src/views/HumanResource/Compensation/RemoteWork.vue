<template lang="">
    <v-card>
    <s-crud
      :config="config"
      title="Trabajo Remoto"
      :filter="filter"
      add
      edit
      remove
      @save="save($event)"
      ref="RemoteWork"
    >
      <template #filter>
        <v-container>
          <v-row>
            <v-col cols="12" sm="6" md="4">
              <s-date
                label="Fecha"
                clearable
                v-model="filter.RtwDate"
              />
            </v-col>
          </v-row>
        </v-container>
      </template>

      <template scope="props">
        <v-container>
          <v-row>
            <v-col cols="12" sm="12" md="2">
              <s-toolbar-person
                noCamera
                noEdit
                @returnPerson="returnPerson($event, props.item)"
                v-model="props.item.PrsDocumentNumber"
              />
            </v-col>
            <v-col cols="12" sm="12" md="5">
              <s-text
                ref="textNtpName"
                label="Nombres y Apellidos Completos"
                v-model="props.item.NtpFullName"
                readonly
              />
            </v-col>
            <v-col cols="12" sm="12" md="5">
              <s-select-area
                label="Área"
                v-model="props.item.AreID"
                :text="props.item.AreName"
                ref="selectArea"
              />
            </v-col>
            <v-col cols="12" sm="12" md="3">
              <s-date label="Fecha Inicio*" v-model="props.item.RtwDateBegin" />
            </v-col>
            <v-col cols="12" sm="12" md="3">
              <s-date label="Fecha Fin*" v-model="props.item.RtwDateEnd" />
            </v-col>
            <v-col cols="12" sm="12" md="3">
              <s-text
                type="time"
                v-model="props.item.RtwHourBegin"
                label="Hora Inicio"
                outlined
                dense
                class="mb-2"
              ></s-text>
            </v-col>
            <v-col cols="12" sm="12" md="3">
              <s-text
                type="time"
                v-model="props.item.RtwHourEnd"
                label="Hora Fin"
                outlined
                dense
                class="mb-2"
              ></s-text>
            </v-col>
            <v-col cols="12">
              <s-text label="Descripción*" v-model="props.item.RtwDescription" />
            </v-col>
          </v-row>
        </v-container>
      </template>

      <template v-slot:RtwActions="{ row }">
        <v-btn x-small color="primary" @click="openTasksDialog(row)">
            <v-icon>mdi-eye</v-icon>
        </v-btn>
      </template>
    </s-crud>

    <v-dialog persistent v-if="openDialog" v-model="openDialog" max-width="600px">
      <s-Tasks :item="newData" :approval="approval" @close="close"></s-Tasks>
    </v-dialog>

  </v-card>
</template>
<script>
import SText from "../../../components/Utils/SText.vue";
import _RemoteWorkService from "../../../services/HumanResource/Compensation/HmnRemoteWorkService";
import _WorkService from "../../../services/HumanResource/WorkerService";
import sToolbarPerson from "@/components/Utils/RecursosHm/sToolbarAgreementPerson";
import SSelectArea from "../../../components/Utils/SSelectArea.vue";
import SDate from "@/components/Utils/SDate";
import sTasks from '@/components/Utils/RecursosHm/sTasks.vue';
import ScheduleWorker from "./ScheduleWorker.vue";
export default {
  components: {
    SText,
    SDate,
    sToolbarPerson,
    SSelectArea,
    sTasks
  },
  data() {
    return {
      itemsNumberGuide: [],
      item: {},
      filter: {
        RtwDate: null,
        NtpID: 0
      },
      openDialog: false,
      newData: {},
      approval: false,
      config: {
        service: _RemoteWorkService,
        model: {
          RtwID: "ID",
          RtwDate: "date",
          RtwDescription: "string",
        },
        headers: [
          { text: "ID", value: "RtwID" },
          { text: "Trabajador", value: "NtpFullName" },
          { text: "Area", value: "AreName" },
          { text: "Día", value: "RtwDate" },
          { text: "H. Inicio", value: "RtwHourBegin" },
          { text: "H. Fin", value: "RtwHourEnd" },
          { text: "Descripción", value: "RtwDescription" },
          { text: "Acciones", value: "RtwActions" },
        ],
      },
    };
  },
  mounted() {
    this.filter.NtpID = this.$fun.getUserInfo().NtpID;
  },
  methods: {
    async returnPerson(value, item) {
      if (value != null) {
        item.NtpID = value.NtpID;
        item.NtpFullName = value.NtpFullName;
        item.WkrID = value.WkrID;

        try {
          const detailResponse = await _WorkService.DetailByNtpID(value.NtpID, this.$fun.getUserID());
          
          this.item.WkrID = detailResponse.data.WkrID;
          this.item.AreID = detailResponse.data.AreID;
          this.$refs.selectArea.text = detailResponse.data.AreName;

          const scheduleResponse = await _WorkService.ScheduleByWkrID(this.item.WkrID, this.$fun.getUserID());

          item.RtwHourBegin = scheduleResponse.data.SddHourBegin;
          item.RtwHourEnd = scheduleResponse.data.SddHourEnd;
          
        } catch (error) {
          console.error("Error cargando datos del trabajador:", error);
        }
      }
    },
    EditEvent(item) {
      this.item = { ...item };
      
    },
    // save(item) {
    //   if (item.RtwID == null || item.RtwID == 0) {
    //     item.WkrID = this.item.WkrID;
    //     item.AreID = this.item.AreID;
    //   }
    //   item.UsrCreateID = this.$fun.getUserID();
    //   console.log("item", item);
    //   this.$fun.alert("Seguro de Guardar?", "question")
    //     .then(r => {
    //       if(r.value){
    //         _RemoteWorkService.save(item, this.$fun.getUserID())
    //           .then(resp => {
    //             if(resp.status == 200){
    //                 this.$fun.alert("Se agrego correctamente", "success");
    //                 this.$refs.RemoteWork.refresh();
    //             }
    //           });
    //       }
    //     });
    //   //item.save();
    // },
    save(item) {
      if (item.RtwID == null || item.RtwID == 0) {
        item.WkrID = this.item.WkrID;
        item.AreID = this.item.AreID;
      }

      item.UsrCreateID = this.$fun.getUserID();

      const startDate = new Date(item.RtwDateBegin);
      const endDate = new Date(item.RtwDateEnd);

      console.log("item", item);

      this.$fun.alert("¿Seguro de Guardar?", "question").then(r => {
        if (r.value) {
          const promises = [];

          for (let d = new Date(startDate); d <= endDate; d.setDate(d.getDate() + 1)) {
            const newItem = { ...item };
            newItem.RtwDate = new Date(d);
            newItem.RtwDate = newItem.RtwDate.toISOString().split("T")[0];

            promises.push(
              _RemoteWorkService.save(newItem, this.$fun.getUserID())
            );
          }

          Promise.all(promises).then(responses => {
            const allSuccess = responses.every(resp => resp.status === 200);

            if (allSuccess) {
              this.$fun.alert("Se agregaron correctamente", "success");
              this.$refs.RemoteWork.refresh();
            } else {
              this.$fun.alert("Hubo errores en algunos registros", "warning");
            }
          });
        }
      });
    },
    openTasksDialog(item){
      this.openDialog = true;
      this.newData = {};
      this.approval = true;
      this.newData.RtwID = item.RtwID;
    },
    close() {
      this.openDialog = false;
      this.newData = {};
    }
  },
};
</script>
