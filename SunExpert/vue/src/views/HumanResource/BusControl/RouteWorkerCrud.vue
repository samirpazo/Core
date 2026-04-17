<template>
  <v-card>
    <v-row>
      <v-col>
        <s-crud
          :config="config"
          title="Trabajadores por Ruta/Paradero"
          :filter="filter"
          :rowDefault="false"
          searchInput
          ref="scrudRouteWorker"
        >
          <template v-slot:filter>
            <v-container>
              <v-row>
                <v-col cols="12" sm="6">
                  <s-select
                    v-model="filter.BscID"
                    :items="busOptions"
                    item-text="BusRoute"
                    item-value="BscID"
                    label="Bus"
                    @change="onBusChange"
                  />
                </v-col>
              </v-row>
            </v-container>
          </template>
        </s-crud>
      </v-col>
    </v-row>
  </v-card>
</template>

<script>
import ServiceAssignBus from "@/services/HumanResource/HmnAssignBusPersonService";
import ServiceMonitoring from "@/services/Management/MonitoringBusService";

export default {
  data() {
    return {
      config: {
        service: ServiceAssignBus,
        model: {
          AbpID: "ID",
          BusName: "string",
          PrsDocumentNumber: "string",
          FullName: "string",
          AreName: "string",
          TypeSituationName: "string",
          TypeSexName: "string"
        },
        headers: [
          { text: "ID", value: "AbpID" },
          { text: "Bus", value: "BusName" },
          { text: "DNI", value: "PrsDocumentNumber" },
          { text: "Apellidos y Nombres", value: "FullName" },
          { text: "Area", value: "AreName" },
          { text: "Fijo / Variable", value: "TypeSituationName" },
          { text: "Gender", value: "TypeSexName" }
        ]
      },
      filter: {
        BscID: null
      },
      busOptions: []
    };
  },
  methods: {
    onBusChange() {
      this.$refs.scrudRouteWorker.refresh();
    }
  },
  created() {
    ServiceMonitoring.list(this.$fun.getUserID())
      .then((r) => {
        this.busOptions = r.data.map(element => ({
          ...element,
          BusRoute: element.BscCompany + ' - ' + (element.TypeRouteName || '')
        }));
      });
  }
};
</script>
