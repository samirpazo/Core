<template>
  <div>
    <!-- Header Section -->
    <v-card class="gradient-primary" flat>
      <v-card-title class="pa-3">
        <div class="header-content">
          <div class="header-left">
            <v-avatar size="32" color="white" class="mr-4">
              <v-icon color="dark" size="24">mdi-receipt-text</v-icon>
            </v-avatar>
            <div>
              <h1 class="text-h4 font-weight-bold white--text mb-1">
                Gestión de Vehículos
              </h1>
            </div>
          </div>
          <v-text-field v-model="filter.searchText" placeholder="Buscar vehículos..." prepend-inner-icon="mdi-magnify"
            outlined dense hide-details class="search-field-header" clearable dark color="white"
            @click:clear="filter.searchText = ''">
          </v-text-field>
        </div>
      </v-card-title>
    </v-card>

    <s-crud title="" ref="gridVehicle" edit add :filter="filter" add-no-function noSearch sortable remove excel
      :config="config" @rowSelected="rowSelected($event)" @add="add()" @edit="edit()" @save="saveVeh($event)">

      <!-- Filters Section -->
      <template v-slot:filter>
        <v-col class="" cols="12">
          <v-row>
            <v-col lg="4" md="6" sm="12" cols="12" style="display: relative;">
              <s-select-carriers autocomplete v-model="filter.SpcID" label="Transportista" @change="changecarrier"
                itemValue="SpcID" clearable :filterType="1" />
            </v-col>
          </v-row>
        </v-col>
      </template>

      <template v-slot:VehEnsuredEnd="{ row }">
        <v-chip dark x-small :color="colorEnsuredr(row)" style="font-size:12px;">
          {{ formatDateView(row.VehEnsuredEnd) || "Pendiente" }}
        </v-chip>
      </template>
      <template v-slot:VehPolicyEnd="{ row }">
        <v-chip dark x-small :color="colorPolicy(row)" style="font-size:12px;">
          {{ formatDateView(row.VehPolicyEnd) || "Pendiente" }}
        </v-chip>
      </template>
      <template v-slot:VehTechnicalReviewEnd="{ row }">
        <v-chip dark x-small :color="colorTechnicalReview(row)" style="font-size:12px;">
          {{ formatDateView(row.VehTechnicalReviewEnd) || "Pendiente" }}
        </v-chip>
      </template>
      <template v-slot:VehGpsEnd="{ row }">
        <v-chip dark x-small :color="colorGPS(row)" style="font-size:12px;">
          {{ formatDateView(row.VehGpsEnd) || "Pendiente" }}
        </v-chip>
      </template>
    </s-crud>

    <v-dialog max-width="1200" v-model="dialog" persistent>
      <vehicle-edit :typeArea="typeArea" :areID="areID" @save="save()" @close="dialog = false" v-model="vehID" />
    </v-dialog>
  </div>
</template>

<script>
import _sVehicle from "@/services/Management/VehicleService";
import vehicleEdit from "@/views/Management/Vehicle/VehicleEdit";
import SSelectCarriers from "../../../components/Utils/SSelectCarriers.vue";

export default {
  components: { vehicleEdit, SSelectCarriers },
  props: {
    typeArea: { type: Number, default: 1 }
  },
  data: () => ({
    areID: null,
    filter: {
      TypeArea: 1,
      SpcID: null,
      searchText: ''
    },
    config: {
      service: _sVehicle,
      model: {
        VehID: "ID",
        TypeVehicle: "int",
        VehPlate: "string",
        VehMotor: "string",
        VehSerie: "string",
        VehEnsuredEnd: "date",
        VehPolicyEnd: "date",
        VehTechnicalReviewEnd: "date",
        VehGpsEnd: "date",
        VehMileage: 0,
        VehStatus: 1,
      },
      headers: [

        {
          text: "Vehículo",
          value: "TypeVehicleText",
          sortable: true,
        },
        {
          text: "Tipo",
          value: "TypeVehicleNameDef",
          width: "100"
        },
        {
          text: "Placa",
          value: "VehPlate",
          width: "100"
        },
        {
          text: "Ruc",
          value: "SpcDocument",
        },
        {
          text: "Razon Social",
          value: "SpcCompanyName",
          width: 200
        },
        {
          text: "Marca",
          value: "TypeBrandText",

          sortable: true,
        },
        {
          text: "Color",
          value: "TypeColorText",
          align: "center",
        },
        {
          text: "KM",
          value: "VehMileage",
          align: "center",
        },
        {
          text: "Constancia de Inscripción N°",
          value: "RegistrationConstancy",
          align: "end",
          width: 120
        },
        {
          text: "SOAT",
          value: "VehEnsuredEnd",
        },
        {
          text: "Póliza",
          value: "VehPolicyEnd",
        },
        {
          text: "Rev Tca",
          value: "VehTechnicalReviewEnd",
        },

        {
          text: "GPS",
          value: "VehGpsEnd",
        },

        {
          text: "Estado",
          value: "VehStatusText",
          align: "center",
          sortable: true,
        },
      ],
    },
    selected: {},
    verificationDay: "",
    dialog: false,
    vehID: 0,
  }),
  created() {
    //this.filter.AreID= this.$fun.getUserInfo().CtrContract.AreID;

    if (this.typeArea == 2) {
      this.config.headers.splice(0, 1, {
        text: "Tipo Veh.",
        value: "TypeVehicleBrandName",
        width: 60
      });
    }

    this.filter.TypeArea = this.typeArea

    this.verificationDay = this.moment()
      .add(15, "days")
      .format(this.$const.FormatDateMoment);
  },
  methods: {
    formatDateView(value) {
      return this.$fun.formatDateView(value);
    },
    rowSelected(item) {
      this.selected = item;
      // console.log(" this.selected", this.selected)

    },
    add() {
      this.dialog = true;
      console.log(this.dialog);
      // this.vehID = 0;
    },
    edit() {
      this.vehID = this.selected.length > 0 ? this.selected[0].VehID : 0;
      this.dialog = true;
    },
    save() {
      this.$refs.gridVehicle.refresh();
    },
    colorEnsuredr(item) {
      let color = "grey";
      if (item.VehEnsuredEnd != "" && item.VehEnsuredEnd != null) {
        if (this.verificationDay >= item.VehEnsuredEnd) color = "warning";
        else color = "success";
      }

      return color;
    },
    colorPolicy(item) {
      let color = "grey";
      if (item.VehPolicyEnd != "" && item.VehPolicyEnd != null) {
        if (this.verificationDay >= item.VehPolicyEnd) color = "warning";
        else color = "success";
      }

      return color;
    },
    colorTechnicalReview(item) {
      let color = "grey";
      if (item.VehTechnicalReviewEnd != "" && item.VehTechnicalReviewEnd != null) {
        if (this.verificationDay >= item.VehTechnicalReviewEnd) color = "warning";
        else color = "success";
      }

      return color;
    },
    colorGPS(item) {
      let color = "grey";
      if (item.VehGpsEnd != "" && item.VehGpsEnd != null) {
        if (this.verificationDay >= item.VehGpsEnd) color = "warning";
        else color = "success";
      }

      return color;
    },
    changecarrier: function (value) {
      this.filter.SpcID = value;
    }
  },
  computed: {},
};
</script>

<style scoped>
.gradient-primary {
  /* background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); */
  /* background: linear-gradient(135deg, #f4c297 0%, #b75500 100%) */
  background: linear-gradient(135deg, #a4a4a4 29%, #322d38 100%);
}

.header-content {
  display: flex;
  gap: 8px;
  justify-content: space-between;
  align-items: center;
  width: 100%;
}

.header-left {
  display: flex;
  gap: 8px;
  align-items: center;
  flex: 1 1 0%;
}

.search-field-header {
  padding: 8px;
  align-items: center !important;
  background-color: rgba(255, 255, 255, 0.15);
  border-radius: 1rem;
  max-width: 250px;
}

.search-field-header>>>.v-input__slot {
  background-color: rgba(255, 255, 255, 0.15) !important;
}

/* @media (max-width:980px) { */
@media (max-width:768px) {
  .header-content {
    flex-direction: column;
  }

  .search-field-header {
    width: 100%;
    max-width: 80%;
  }
}
</style>
