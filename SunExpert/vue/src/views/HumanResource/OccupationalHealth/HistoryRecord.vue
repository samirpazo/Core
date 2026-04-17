<template>
  <v-col>
    <s-crud
      @rowSelected="$emit('rowSelected', $event)"
      @doubleClick="$emit('rowSelected', [$event])"
      title="Historias Médicas"
      :filter="filter"
      :config="config"
      ref="crudHistory"
      searchInput
    >
      <template v-slot:filter>
        <div>
          <v-col style="">
            <v-row justify="center">
              <v-col lg="3">
                <s-select-definition
                  label="Según Ficha General"
                  v-model="filter.MevStatus"
                  :def="1044"
                  clearable
                ></s-select-definition>
              </v-col>
              <v-col lg="3">
                <!-- fecha -->
                <s-date
                  v-model="filter.MevDate"
                  clearable
                  label="Fecha de Examen"
                ></s-date>
              </v-col>
            </v-row>
          </v-col>
        </div>
      </template>
      <template v-slot:MevStatus="{ row }">
        <div>
          <v-chip :dark="true" x-small :color="row.MevStatusColor">
            {{ row.MevStatusName }}
          </v-chip>
        </div>
      </template>
    </s-crud>
  </v-col>
</template>

<script>
import s_HistoryRecord from "../../../services/HumanResource/HistoryRecordService";
import medicalQueueSignalrMixin from "@/mixins/medicalQueueSignalrMixin";

export default {
  name: "HistoryRecord",
  components: {},
  mixins: [
    medicalQueueSignalrMixin({
      groupName: "updateMedicalQueue",
      onMessage() {
        this.refreshPagination();
      },
    }),
  ],
  data() {
    return {
      filter: {
        MevStatus: 0,
        MevDate: this.$moment().format("YYYY-MM-DD"),
      },
      config: {
        model: { NtpID: "ID", MevStatus: "", MevDate: "date" },
        headers: [
          // { text: "ID", value: "NtpID" },
          { text: "Doc", value: "PrsDocumentNumber" },
          { text: "Nombre Completo", value: "NtpFullName" },
          { text: "Edad", value: "NtpAge" },
          { text: "Género", value: "TypeSexText" },
          { text: "Telefono", value: "NtpTelephone" },
          { text: "Fecha", value: "MevDate" },
          { text: "H. Atencion", value: "MevTime" },
        ],
        service: s_HistoryRecord,
      },
    };
  },
  methods: {
    refreshPagination() {
      const crud = this.$refs.crudHistory;
      if (!crud) return;

      // Best option for this project: SCrud has `refresh(obj)` which reloads when obj is null
      // and keeps current `filter` and `options` (page, sort, etc.).
      try {
        if (typeof crud.refresh === "function") {
          return crud.refresh(null);
        }
      } catch (e) {
        // ignore
      }

      // Fallbacks (depending on older/newer builds)
      try {
        if (typeof crud.getDataFromApi === "function") return crud.getDataFromApi();
        if (typeof crud.reload === "function") return crud.reload();
        if (typeof crud.getData === "function") return crud.getData();
        if (typeof crud.load === "function") return crud.load();
        if (typeof crud.search === "function") return crud.search();
      } catch (e) {
        // ignore
      }
    },
    getColorMevStatus(status) {
      if (status == 9) return "white";
      if (status == 0) return "red darken-1";
      else if (status == 1) return "green";
      else if (status == 2) return "yellow darken-2";
      else if (status == 3) return "#872B2B";
    },
    getNameStatus(status) {
      if (status == 9) return "PENDIENTE";
      if (status == 0) return "NO APTO";
      else if (status == 1) return "APTO";
      else if (status == 2) return "APTO CON RESTRICCIONES";
      else if (status == 3) return "OBSERVADO";
    },
  },
};
</script>
