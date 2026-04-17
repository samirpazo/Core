<template>
  <div>
    <v-col>
      <s-crud
        add
        edit
        height="auto"
        :filter="filter"
        remove
        @doubleClick="dobleClick"
        title="Áreas"
        excel
        @save="save($event)"
        :config="config"
        ref="SAreasCrud"
        searchInput
      >
        <template v-slot:filter>
          <v-col>
            <v-row justify="center">
              <v-col lg="3"
                ><s-select-definition
                  clearable
                  v-model="filter.TypeArea"
                  :def="1119"
                  label="Tipo de Área"
                >
                </s-select-definition
              ></v-col>
            </v-row>
          </v-col>
        </template>
        <template v-slot:options>
          <v-tooltip bottom="">
            <template v-slot:activator="{ on }">
              <v-btn v-on="on" text black @click="openMasiveImport()" small>
                <v-icon>mdi-plus-circle-multiple-outline</v-icon>
              </v-btn>
            </template>
            <span>Registro Masivo</span>
          </v-tooltip>
        </template>
        <template scope="props">
          <v-col>
            <v-row>
              <v-col cols="6" md="3" lg="4" class="s-col-form">
                <s-text v-model="props.item.AreName" label="Nombre de área">
                </s-text>
              </v-col>
              <v-col cols="6" md="3" lg="4" class="s-col-form">
                <s-text
                  v-model="props.item.AreAbbreviation"
                  label="Abreviación"
                >
                </s-text>
              </v-col>
              <v-col cols="12" md="3" lg="4" class="s-col-form">
                <s-select-area
                  clearable
                  :typeArea="props.item.TypeArea"
                  :text="props.item.AreParentName"
                  v-model="props.item.AreParentID"
                  label="Área Superior"
                >
                </s-select-area>
              </v-col>
              <v-col lg="2" class="s-col-form">
                <s-select-area-scire
                  clearable
                  v-model="props.item.IdScire"
                  label="Área SCire"
                  :text="props.item.IdScireName"
                >
                </s-select-area-scire>
              </v-col>
              <v-col lg="2" class="s-col-form"
                ><s-text
                  label="Siglas"
                  v-model="props.item.AreAcronym"
                  :maxlength="4"
                  :showCounter="true"
                  :rules="[
                    //value => !!value || 'aaa',
                    (value) =>
                      (value && value.length <= 4) ||
                      'La Sigla tiene maximo 4 caracteres',
                  ]"
                ></s-text
              ></v-col>
              <v-col class="s-col-form" lg="2">
                <s-select-definition
                  v-model="props.item.TypeArea"
                  label="Tipo de área"
                  :def="1119"
                >
                </s-select-definition>
              </v-col>
              <v-col v-if="props.item.TypeArea === 1" lg="3" class="s-col-form">
                <s-select-position
                  clearable
                  :text="props.item.ManagerName"
                  v-model="props.item.PstManagerID"
                  label="Gerencia"
                >
                </s-select-position>
              </v-col>
              <v-col v-else lg="3" class="s-col-form">
                <s-select-position
                  clearable
                  v-model="props.item.PstBossID"
                  label="Jefatura"
                  :text="props.item.BossName"
                >
                </s-select-position>
              </v-col>
              <v-col class="s-col-form">
                <s-select-position
                  clearable
                  v-model="props.item.PstResponsibleID"
                  label="Responsable de área"
                  :text="props.item.ResponsibleName"
                >
                </s-select-position>
              </v-col>
            </v-row>
          </v-col>
        </template>
      </s-crud>

      <v-dialog
        v-if="showOpenMasiveImport"
        v-model="showOpenMasiveImport"
        persistent
        max-width="1024px"
      >
        <v-container>
          <v-row>
            <v-col>
              <s-toolbar
                no-border
                dark
                label="Reporte de Horas - Carga Masiva"
                color="#2955c8"
                close
                @close="showOpenMasiveImport = false"
              >
              </s-toolbar>

              <v-card>
                <v-col>
                  <v-row>
                    <v-col>
                      <s-import-excel
                        :headers="ExcelHeaders"
                        @loaded="saveMassive($event)"
                      ></s-import-excel>
                    </v-col>
                  </v-row>
                </v-col>
              </v-card>
            </v-col>
          </v-row>
        </v-container>
      </v-dialog>
    </v-col>
    <Loader
      v-if="isLoading"
      :counter="true"
      :item="progressCounter"
      :total="progressTotal"
    />
    <ErrorDialog
      v-model="showErrorDialog"
      :title="'Errores en la carga masiva'"
      :message="'Se encontraron los siguientes errores:'"
      :items="errors"
      :headers="errorHeaders"
    />
  </div>
</template>

<script>
import _sArea from "../../services/General/AreaService.js";
import Loader from "@/components/Layout/Loader.vue";
import ErrorDialog from "@/components/HumanResource/ErrorDialog.vue";

export default {
  name: "Area",
  components: {
    Loader,
    ErrorDialog,
  },
  props: {},
  data: () => ({
    filter: { TypeArea: 0, AreID: 0 },
    config: {
      model: {
        AreID: "ID",
        PstManagerID: "number",
        PstBossID: "number",
        PstResponsibleID: "number",
      },
      service: _sArea,
      headers: [
        { text: "ID", value: "AreID", sortable: false, width: 10 },
        { text: "Área", value: "AreName", sortable: false },
        { text: "Abreviación", value: "AreAbbreviation", sortable: false },
        { text: "Tipo Area", value: "TypeAreName", sortable: false },
        { text: "Area Padre", value: "AreParentName", sortable: false },
        { text: "Siglas", value: "AreAcronym", sortable: false },
        {
          text: "Responsable de Área",
          value: "ResponsibleName",
          sortable: false,
        },
        { text: "Id Scire", value: "IdScire", sortable: false },
      ],
    },
    showOpenMasiveImport: false,
    ExcelHeaders: [
      { column: "ID", value: "AreID", text: "ID" },
      { column: "IDScire", value: "IdScire", text: "IDScire" },
      { column: "Area", value: "AreName", text: "Area" },
      { column: "NombreAbrev", value: "AreAbbreviation", text: "NombreAbrev" },
      { column: "Tipo_Area", value: "TypeAreName", text: "Tipo_Area" },
      { column: "Abreviatura", value: "AreAcronym", text: "Abreviatura" },
      { column: "Gerencia_ID", value: "PstManagerID", text: "Gerencia_ID" },
      { column: "Jefatura_ID", value: "PstBossID", text: "Jefatura_ID" },
      { column: "AreaJefe_ID", value: "AreParentID", text: "AreaJefe_ID" },
      { column: "Responsable_ID", value: "PstResponsibleID", text: "Responsable de area" },
    ],
    isLoading: false,
    progressCounter: 0,
    progressTotal: 0,
    errors: [],
    showErrorDialog: false,
    errorHeaders: [
      { text: "Campo", value: "AreName" },
      { text: "Error", value: "ErrorMsg" },
    ],
  }),
  methods: {
    async save(item) {
      if (!item.AreName || item.AreName.length < 3) {
        this.$fun.alert("Complete Nombre de Área", "warning");
        return;
      }
      if (!item.AreAcronym || item.AreAcronym.length < 2) {
        this.$fun.alert("Complete siglas de Área", "warning");
        return;
      }
      if (item.save) {
        await item.save();
      }
    },
    dobleClick(item) {
      this.$emit("dblClick", item);
    },
    openMasiveImport() {
      this.showOpenMasiveImport = true;
    },
    async saveMassive(data) {
      this.isLoading = true;
      this.errors = [];
      this.progressCounter = 0;
      this.progressTotal = data.length;
      for (const item of data) {
        const newItem = {
          ...item,
          Secstatus: 1,
        };
        try {
          const response = await _sArea.saveAreaMassive(
            newItem,
            this.$fun.getUserID()
          );
          if (Array.isArray(response.data) && response.data.length > 0) {
            for (const res of response.data) {
              this.errors.push(res);
            }
          }
        } catch (error) {
          this.errors.push({
            AreName: newItem.AreName || newItem.ID,
            ErrorMsg: error?.message || error,
          });
        } finally {
          this.progressCounter++;
          //refresh crud
            this.$refs.SAreasCrud.refresh();
        }
      }
      if (this.errors.length > 0) {
        this.showErrorDialog = true;
      }
      this.isLoading = false;
      this.showOpenMasiveImport = false;
    },
  },
  created() {},
  watch: {
    "$props.item.TypeArea": function (newVal) {
      // Limpiar los campos de posición cuando cambia el tipo de área
      if (newVal === 1) {
        this.$props.item.PstBossID = null;
        this.$props.item.BossName = null;
      } else if (newVal === 2) {
        this.$props.item.PstManagerID = null;
        this.$props.item.ManagerName = null;
      }
    },
  },
};
</script>
