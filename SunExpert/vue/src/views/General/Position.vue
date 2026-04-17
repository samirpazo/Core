<template>
  <div>
    <!-- Diálogo de carga masiva de cargos -->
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
              label="Cargos - Carga Masiva"
              color="#2955c8"
              close
              @close="showOpenMasiveImport = false"
            />
            <v-card>
              <v-col>
                <v-row>
                  <v-col>
                    <s-import-excel
                      :headers="ExcelHeaders"
                      @loaded="saveMassive($event)"
                    />
                  </v-col>
                </v-row>
              </v-col>
            </v-card>
          </v-col>
        </v-row>
      </v-container>
    </v-dialog>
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
    <v-dialog
      style=""
      v-model="dialogOrg"
      v-if="dialogOrg"
      persistent
      width="615"
      hide-overlay
      :height="windowHeight * 0.9 + 'px'"
    >
      <v-card style="overflow: hidden !important">
        <v-toolbar dark style="z-index: 9999" elevation="3" dense color="primary">
          <v-toolbar-title dark> Organigrama Sunshine </v-toolbar-title>
          <v-spacer></v-spacer>
          <v-toolbar-items> </v-toolbar-items>
        </v-toolbar>
        <v-col id="imgcol">
          <div id="img">
            <org
              @printImg="pdf()"
              :managerNameView="false"
              :level="0"
              :parent="selected"
              :report="true"
            ></org>
          </div>
        </v-col>
      </v-card>
    </v-dialog>

    <v-container class="pt-0 pb-0">
      <v-row>
        <v-col lg="12" class="pb-1">
          <s-crud
            searchInput
            :filter="filterPosition"
            no-border
            pdf
            excel
            @pdf="reportPdf($event)"
            @rowSelected="rowSelected($event)"
            title="Cargos"
            :config="this.config"
            @save="save($event)"
            :add="isAdmin"
            edit
            :remove="isAdmin"
            ref="scrudPositions"
            height="calc(80vh - 200px)"
          >
            <template v-slot:options>
              <v-tooltip bottom>
                <template v-slot:activator="{ on }">
                  <v-btn v-on="on" text black @click="openMasiveImport()" small>
                    <v-icon>mdi-plus-circle-multiple-outline</v-icon>
                  </v-btn>
                </template>
                <span>Registro Masivo</span>
              </v-tooltip>
            </template>
            <template v-slot:filter>
              <div>
                <v-col>
                  <v-row justify="center">
                    <v-col md="2" sm="12" class="m">
                      <s-select
                        label="Filtro Fijos"
                        v-model="filterPosition.PstIsPermanent"
                        :items="itemsPermanent"
                      />
                    </v-col>
                    <v-col md="3" sm="12" class="s-">
                      <!--v-if="isAdmin"-->
                      <s-select-area
                        label="Filtro por Área"
                        v-model="filterPosition.AreID"
                      >
                      </s-select-area>
                      <!--<s-select-area-allow 
                        v-else
                        v-model="filterPosition.AreID" 
                        :clearable="false"
                        
                      />-->
                    </v-col>
                    <v-col md="2" sm="12" class="s-com">
                      <s-select-definition
                        no-default
                        label="Filtro Críticos"
                        clearable
                        v-model="filterPosition.PstIsBascCritic"
                        :def="1150"
                      />
                    </v-col>
                    <v-col md="2" sm="12" class="s-com">
                      <s-select-definition
                        no-default
                        label="Estado"
                        clearable
                        v-model="filterPosition.PstObservation"
                        :def="1397"
                      />
                    </v-col>
                    <!-- hacer un checbox con 1 para verdadero -->
                    <v-col md="2" sm="12" class="s-com">
                      <s-select-definition
                        no-default
                        label="Estado de Cargo"
                        v-model="filterPosition.PstStatus"
                        :def="1117"
                      ></s-select-definition>
                    </v-col>
                  </v-row>
                </v-col>
              </div>
            </template>

            <template scope="props">
              <v-container v-if="props.item != null">
                <v-row>
                  <v-col cols="12" sm="12" md="6" lg="4" class="s-col-form">
                    <s-text
                      autofocus
                      v-model="props.item.PstName"
                      label="Nombre"
                      :disabled="!isAdmin"
                    ></s-text>
                  </v-col>
                  <v-col cols="12" sm="12" md="6" lg="4" class="s-col-form">
                    <s-text
                      v-model="props.item.PstAbbreviation"
                      label="Abreviatura"
                      :disabled="!isAdmin"
                    ></s-text>
                  </v-col>
                  <v-col cols="12" sm="12" md="6" lg="4" class="s-col-form">
                    <s-select-position
                      clearable
                      v-model="props.item.PstParentID"
                      label="Jefe Inmediato"
                      :text="props.item.PstParentName"
                      :disabled="!isAdmin"
                    >
                    </s-select-position>
                  </v-col>
                  <v-col cols="12" sm="12" md="2" lg="1" class="s-col-form">
                    <s-text
                      v-model="props.item.PstCodeSunat"
                      label="Código Sunat"
                    ></s-text>
                  </v-col>
                  <v-col cols="12" sm="12" md="4" lg="2" class="s-col-form">
                    <s-select-definition
                      v-model="props.item.PstFunctionalGroup"
                      :def="1517"
                      label="Grupo Funcional"
                      :add="$fun.isAdmin()"
                    ></s-select-definition>
                  </v-col>
                  <v-col cols="12" sm="12" md="4" lg="2" class="s-col-form">
                    <s-select-definition
                      v-model="props.item.TypePosition"
                      :def="1039"
                      :dgr="4"
                      label="Tipo de Cargo"
                    ></s-select-definition>
                  </v-col>
                  <v-col cols="12" sm="12" md="4" lg="3" class="s-col-form">
                    <s-select-area
                      v-model="props.item.AreID"
                      :text="props.item.Area"
                      label="Área"
                    ></s-select-area>
                  </v-col>
                  <!-- jerarquia de organigrama-->
                  <!-- <v-col cols="12" sm="12" md="4" lg="3" class="s-col-form">
                    <s-select-definition
                      label="Linea de organigrama"
                      v-model="props.item.TypeOrgLevel"
                      :def="1519"
                      :disabled="!isAdmin"
                      :add="$fun.isAdmin()"
                    ></s-select-definition>
                  </v-col> -->
                  <v-col cols="12" sm="6" md="2" lg="2" class="s-col-form">
                    <s-switch
                      v-model="props.item.PstIsConfidence"
                      label="P. Confianza"
                      :true-value="true"
                      :false-value="false"
                      :disabled="!isAdmin"
                    ></s-switch>
                                      </v-col>
                  <v-col cols="12" sm="6" md="2" lg="2" class="s-col-form">
                    <s-switch
                      v-model="props.item.PstIsAuditable"
                      label="Fizcalizado"
                      :true-value="true"
                      :false-value="false"
                      :disabled="!isAdmin"
                    ></s-switch>
                  </v-col>
                  
                  <v-col cols="12" sm="12" md="6" lg="4" class="s-col-form">
                    <!-- <s-select
                      v-model="props.item.LbrID"
                      hide-details
                      dense
                      item-value="LbrID"
                      label="Régimen Laboral"
                      outlined
                      item-text="LaborRegimeText"
                      :items="itemsRegime"
                      :disabled="!isAdmin"
                      :add="$fun.isAdmin()"
                    ></s-select> -->
                    <s-select-definition
                      :def="1481"
                      label="Régimen laboral"
                      v-model="props.item.TypeLaborRegime"
                      :disabled="!isAdmin"
                      ref="LbrIDRef"
                      :add="$fun.isAdmin()"
                    />
                  </v-col>
                  <!-- GRUPO OCUPACIONAL Produccion = 1557-->
                  <!-- <v-col cols="12" sm="12" md="3" lg="2" class="s-col-form">
                    <s-select-definition
                      v-model="props.item.TypeOccupationalGroup"
                      :def="1557"
                      :disabled="!isAdmin"
                      :add="$fun.isAdmin()"
                    ></s-select-definition>
                  </v-col> -->
                  <!-- jerarquia de cargo  Produccion = 1556-->
                  <!-- <v-col cols="12" sm="12" md="3" lg="2" class="s-col-form">
                    <s-select-definition
                      v-model="props.item.TypeHierarchicalLevel"
                      :def="1556"
                      :disabled="!isAdmin"
                      :add="$fun.isAdmin()"
                    ></s-select-definition>
                  </v-col> -->
                  <v-col cols="12" sm="12" md="6" lg="4" class="s-col-form">
                    <s-select
                      label="Nivel Jerárquico"
                      v-model="props.item.HlvID"
                      :items="List_hierarchicalLevel"
                      @input="onSelectHlv(props.item, $event)"
                    ></s-select>
                  </v-col>
                                    <v-col cols="12" sm="12" md="6" lg="4" class="s-col-form">
                    <s-select
                      label="Grupo Ocupacional"
                      v-model="props.item.OgrID"
                      :items="List_occupationalGroup"
                      @input="onSelectOgr(props.item, $event)"
                      :disabled="true"
                    ></s-select>
                  </v-col>
                </v-row>
                <v-row>
                  <v-col cols="12" lg="12" class="s-col-form">
                    <s-textarea
                      label="Objetivo"
                      v-model="props.item.PstObjective"
                    ></s-textarea>
                  </v-col>
                  <v-col cols="12" sm="12" md="4" lg="2" class="s-col-form">
                    <s-select-definition
                      v-model="props.item.PstStatus"
                      :def="1117"
                      label="Estado de Cargo"
                      :disabled="!isAdmin"
                    ></s-select-definition>
                  </v-col>
                  <v-col cols="12" sm="12" md="4" lg="3" class="s-col-form">
                    <s-select-definition
                      :def="1150"
                      v-model="props.item.PstIsBascCritic"
                      add
                      label="Nivel Criticidad - Cadena de Suministro"
                    ></s-select-definition>
                  </v-col>
                  <v-col cols="12" sm="12" md="4" lg="2" class="s-col-form">
                    <s-select-definition
                      :def="1150"
                      v-model="props.item.PstIsBascCriticSST"
                      add
                      label="Criticidad SST"
                    ></s-select-definition>
                  </v-col>
                  <v-col cols="12" sm="12" md="3" lg="2" class="s-col-form">
                    <s-switch
                      v-model="props.item.PstIsPermanent"
                      label="Cargo Fijo"
                      :disabled="!isAdmin"
                    ></s-switch>
                  </v-col>
                  <v-col cols="12" sm="12" md="3" lg="2" class="s-col-form">
                    <s-switch
                      v-model="props.item.PstMedical"
                      label="Personal Medico"
                      :disabled="!isAdmin"
                    ></s-switch>
                  </v-col>
                </v-row>
              </v-container>
            </template>

            <template v-slot:StatusPosition="{ row }">
              <v-chip
                style="margin: 0px"
                x-small
                :color="row.PstStatus == 1 ? 'success' : 'error'"
              >
                {{ row.PstStatus == 1 ? "Activo" : "Baja" }}
              </v-chip>
            </template>

            <template v-slot:PstIsPermanent="{ row }">
              <v-simple-checkbox
                hide-details=""
                disabled=""
                style="margin: 0px; padding: 0px"
                :value="row.PstIsPermanent == 1 ? true : false"
              >
              </v-simple-checkbox>
            </template>

            <template v-slot:PstIsBascCritic="{ row }">
              <v-chip
                x-small
                :color="
                  row.PstIsBascCritic == 1 || row.PstIsBascCritic == 0
                    ? 'white'
                    : row.PstIsBascCritic == 2
                    ? 'primary'
                    : row.PstIsBascCritic == 3
                    ? 'warning'
                    : 'error'
                "
                style="margin: 0px"
                >{{ row.PstIsBascCritic == 0 ? "No Definido" : row.PstIsBascCriticName }}
              </v-chip>
            </template>
            <template v-slot:PstIsBascCriticSST="{ row }">
              <v-chip
                x-small
                :color="
                  row.PstIsBascCriticSST == 1 || row.PstIsBascCriticSST == 0
                    ? 'white'
                    : row.PstIsBascCriticSST == 2
                    ? 'primary'
                    : row.PstIsBascCriticSST == 3
                    ? 'warning'
                    : 'error'
                "
                style="margin: 0px"
                >{{
                  row.PstIsBascCriticSST == 0 ? "No Definido" : row.PstIsBascCriticSSTName
                }}
              </v-chip>
            </template>

            <template v-slot:PstObservationAmount="{ row }">
              <v-chip
                x-small
                :color="row.PstObservationAmount > 0 ? 'warning' : 'success'"
                style="margin: 0px"
                >{{
                  row.PstObservationAmount == 0
                    ? "Sin Observaciones"
                    : row.PstObservationsName
                }}
              </v-chip>
            </template>
          </s-crud>
        </v-col>
      </v-row>
      <v-row>
        <v-col lg="12" class="pt-0">
          <position-detail
            v-if="parentID != 0"
            :parentID="parentID"
            @refresh="refreshDataTable()"
            style="padding-top: 0px; padding-bottom: 0px"
          ></position-detail>
        </v-col>
      </v-row>
    </v-container>
  </div>
</template>

<script>
import Org from "@/components/Org/Org";
import html2canvas from "html2canvas";
import PositionDetail from "./PositionDetail";
import Service from "./../../services/General/PositionService";
import Loader from "@/components/Layout/Loader.vue";
import ErrorDialog from "@/components/HumanResource/ErrorDialog.vue";
import _sOccupationalGroupService from "@/services/HumanResource/OrganizationalStructure/HmnOccupationalGroupService.js";
import _sHierarchicalLevelService from "@/services/HumanResource/OrganizationalStructure/HmnHierarchicalLevelService.js";

export default {
  name: "Position",
  components: { PositionDetail, Org, Loader, ErrorDialog },
  mounted() {
    this.filterPosition.UsrID = this.$fun.getUserID();
    this.filterPosition.IsAdmin = this.isAdmin ? 1 : 0;

    //this.item.LbrID = 1;
  },
  data: () => ({
    filterPosition: {
      AreID: null,
      PstIsBascCritic: null,
      PstIsPermanent: 1,
      PstStatus: 1,
      UsrID: null,
      IsAdmin: null,
    },
    itemsRegime: [],
    itemsCritic: [
      { text: "CRÍTICOS", value: 1 },
      { text: "NO CRÍTICOS", value: 0 },
      { text: "TODOS", value: 3 },
    ],
    itemsStatus: [
      { text: "Solo Activos", value: 1 },
      { text: "Baja ", value: 2 },
      // {text:'TODOS',value:3}
    ],
    itemsPermanent: [
      { text: "FIJOS", value: 1 },
      { text: "VARIABLES", value: 0 },
      // {text:'TODOS',value:3}
    ],
    dialogOrg: false,
    selected: [],
    config: {
      model: {
        PstName: "string",
        PstAbbreviation: "string",
        TypePosition: "number",
        PstCodeSunat: "number",
        PstObjective: "string",
        PstIsBascCritic: "boolean",
        PstIsBascCriticSST: "boolean",
        PstMedical: "boolean",
        AreID: "number",
        PstIsPermanent: "boolean",
        PstDeparment: "number",
        PstStatus: "number",
        UsrCreateID: "number",
        PstID: "ID",
        SecStatus: "boolean",
        PstObservationAmount: 0,
        PstObservationsName: "",
        StatusPosition: "",
      },
      title: "Cargos",
      service: Service,
      headers: [
        { text: "ID", value: "PstID" },
        { text: "Cargo", value: "PstName" },
        // { text: 'SUNAT', value: 'PstCodeSunat' },
        { text: "SUB-AREA", value: "SubAreName" },
        { text: "AREA", value: "AreName" },
        { text: "DEPARTAMENTO", value: "DepartmentName" },
        { text: "Jefe Inmediato", value: "PstParentName", width: 220 },
        { text: "Nivel Criticidad", value: "PstIsBascCritic" },
        { text: "Criticidad SST", value: "PstIsBascCriticSST" },
        { text: "Estado", value: "StatusPosition" },
        { text: "Observación", value: "PstObservationAmount" },
      ],
    },
    List_occupationalGroup: [],
    listOgrKey: 0,
    List_hierarchicalLevel: [],
    listHlvKey: 0,
    parentID: 0,
    isAdmin: false,
    // Carga masiva
    showOpenMasiveImport: false,
    ExcelHeaders: [
      { column: "ID", value: "PstID", text: "ID" },
      { column: "CODIGO_SCIRE", value: "PstScireID", text: "CODIGO_SCIRE" },
      { column: "CODIGO_SUNAT", value: "PstCodeSunat", text: "CODIGO_SUNAT" },
      { column: "CARGO", value: "PstName", text: "CARGO" },
      { column: "ABREVIATURA", value: "PstAbbreviation", text: "ABREVIATURA" },
      { column: "TIPO_CARGO", value: "TypePositionName", text: "TIPO_CARGO" },
      { column: "AREA", value: "AreID", text: "AREA" },
      { column: "JEFE_INMEDIATO", value: "PstParentID", text: "JEFE_INMEDIATO" },
      { column: "CRITICIDAD_SUMINISTRO", value: "PstIsBascCriticName", text: "CRITICIDAD_SUMINISTRO" },
      { column: "CRITICIDAD_SST", value: "PstIsBascCriticSSTName", text: "CRITICIDAD_SST" },
      { column: "ES_FIJO", value: "IsPermanent", text: "ES_FIJO" },
      { column: "PERSONAL_MEDICO", value: "IsMedical", text: "PERSONAL_MEDICO" },
      { column: "TIPO_REGIMEN", value: "LaborRegimeText", text: "TIPO_REGIMEN" },
      { column: "ESTADO", value: "StatusName", text: "ESTADO" },
      {
        column: "NIVEL_ORGANIGRAMA",
        value: "OrgLevelValue",
        text: "NIVEL_ORGANIGRAMA",
      },
      {
        column: "JERARQUIA_CARGO",
        value: "HlvCode",
        text: "JERARQUIA_CARGO",
      },
      {
        column: "ES_CONFIANZA",
        value: "IsConfidence",
        text: "ES_CONFIANZA",
      },
      {
        column: "ES_FISCALIZADO",
        value: "IsAuditable",
        text: "ES_FISCALIZADO",
      },
    ],
    isLoading: false,
    progressCounter: 0,
    progressTotal: 0,
    errors: [],
    showErrorDialog: false,
    errorHeaders: [
      { text: "Fila", value: "PstID" },
      { text: "Campo", value: "PstName" },
      { text: "Error", value: "ErrorMsg" },
    ],
    windowHeight: window.innerHeight,
  }),
  methods: {
    handleResize() {
      this.windowHeight = window.innerHeight;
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
          PstID: item.PstID,
          SecStatus: 1,
          PstIsPermanent: item.IsPermanent == 'SI' ? 1 : 0,
          PstMedical: item.IsMedical == 'SI' ? 1 : 0,
          PstIsAuditable: item.IsAuditable == 'SI' ? true : false,
          PstIsConfidence: item.IsConfidence == 'SI' ? true : false,
        };

        try {
          // Cambia Service.savePositionMassive por tu método real
          const response = await Service.savePositionMassive(
            newItem,
            this.$fun.getUserID()
          );

          if (Array.isArray(response.data) && response.data.length > 0) {
            for (const res of response.data) {
              res.PstID = this.progressCounter + 2;
              // console.log("Error en fila:", res);
              this.errors.push(res);
            }
          }
        } catch (error) {
          this.errors.push({
            PstName: newItem.PstName || newItem.ID,
            ErrorMsg: error?.message || error,
          });
        } finally {
          this.progressCounter++;
        }
      }
      if (this.errors.length > 0) {
        this.showErrorDialog = true;
      }
      this.refreshDataTable();
      this.isLoading = false;
      this.showOpenMasiveImport = false;
    },
    refreshDataTable() {
      this.$refs.scrudPositions.refresh();
    },

    reportPdf(item) {
      if (item != null) {
        this.selected = item;
        this.dialogOrg = true;
      }
    },

    exportImg() {
      setTimeout(() => {
        html2canvas(document.getElementById("org")).then((canvas) => {
          let enlace = document.createElement("a");
          enlace.download = "Organigrama-SunshineExport.png";
          enlace.href = canvas.toDataURL();
          //  enlace.ImageData();
          enlace.click();
        });
      }, 4000);
    },

    pdf() {
      //console.log("ddddddddd");
      setTimeout(() => {
        this.$nextTick().then(() => {
          html2canvas(document.getElementById("org")).then((canvas) => {
            canvas.toBlob((blob) => {
              this.dialogOrg = false;

              Service.PDF(this.selected.PstID, blob).then((r) => {
                this.$fun.downloadFile(
                  r.data,
                  this.$const.TypeFile.PDF,
                  this.selected.PstName
                );
              });
            });
          });
        });
      }, 500);
    },

    save(item) {
      if (item.PstName.trim().length <= 0) {
        this.$fun.alert("Complete Nombre de Cargo", "warning");
        return;
      }
      if (item.TypePosition == 0) {
        this.$fun.alert("Seleccione Tipo de cargo", "warning");
        return;
      }
      if (item.AreID == 0) {
        this.$fun.alert("Seleccione Área", "warning");
        return;
      }
      item.PstName = item.PstName.toUpperCase();
      item.PstAbbreviation = item.PstAbbreviation.toUpperCase();
      // Validar que se encuentre el régimen laboral
      const laborRegime = this.$refs.LbrIDRef.items.find(
        (x) => x.DedValue == item.TypeLaborRegime
      );
      if (!laborRegime) {
        this.$fun.alert("Seleccione un régimen laboral válido", "warning");
        return;
      }
      item.LbrID = laborRegime.DedHelper;
      item.save();
    },

    rowSelected(rows) {
      //console.log(rows);
      if (rows.length > 0) {
        this.parentID = rows[0].PstID;
      }
    },
    async refresfhOcupationalGroup() {
      try {
        const resp = await _sOccupationalGroupService.list(this.$fun.getUserID());
        const arr = resp?.data || resp || [];
        this.List_occupationalGroup = arr.map((o) => ({
          ...o,
          text: o.OgrName,
          value: o.OgrID,
        }));
        this.listOgrKey++; // fuerza rerender del s-select
      } catch (e) {
        console.error("Error list grupos", e);
      }
    },
    onSelectOgr(row, val) {
      const found = this.List_occupationalGroup.find((x) => x.value === val);
      if (found) row.OgrCode = found.OgrCode || found.text;
    },
    async refresfhOcupationalGroup() {
      try {
        const resp = await _sOccupationalGroupService.list(this.$fun.getUserID());
        const arr = resp?.data || resp || [];
        this.List_occupationalGroup = arr.map((o) => ({
          ...o,
          text: o.OgrCode,
          value: o.OgrID,
        }));
        this.listOgrKey++; // fuerza rerender del s-select
      } catch (e) {
        console.error("Error list grupos", e);
      }
    },
    async refresfhHierarchicalLevel() {
      try {
        const resp = await _sHierarchicalLevelService.list(this.$fun.getUserID());
        const arr = resp?.data || resp || [];
        this.List_hierarchicalLevel = arr.map((o) => ({
          ...o,
          text: o.HlvName,
          value: o.HlvID,
        }));
        this.listHlvKey++; // fuerza rerender del s-select
      } catch (e) {
        console.error("Error list niveles jerárquicos", e);
      }
    },
    onSelectHlv(row, val) {      
      const found = this.List_hierarchicalLevel.find((x) => x.value === val);
      if (found) row.HlvName = found.HlvName || found.text;
      //buscar el grupo ocupacional asociado al nivel jerárquico
      if (found && found.OgrID) {
        row.OgrID = found.OgrID;
        this.onSelectOgr(row, found.OgrID);
      } else {
        row.OgrID = null;
        row.OgrCode = "";
      }
    },
  },
  watch: {
    selected() {
      //console.log(this.selected);
    },
  },
  created() {
    Service.laborRegimeList().then((r) => {
      //console.log(r.data);
      this.itemsRegime = r.data;
    });
    this.isAdmin = this.$fun.getSecurity().IsLevelAdmin;
    console.log(this.isAdmin);
  },
  async mounted() {
    window.addEventListener('resize', this.handleResize);
    await this.refresfhOcupationalGroup();
    await this.refresfhHierarchicalLevel();
  },
  beforeDestroy() {
    window.removeEventListener('resize', this.handleResize);
  },
};
</script>

<style></style>