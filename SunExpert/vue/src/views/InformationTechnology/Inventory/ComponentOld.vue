<template>
  <v-container>
    <v-row>
      <v-col>
        <s-crud edit :filter="filter" :config="config" searchInput add remove title="Componentes" @save="save($event)" excel sortable>
          
          <!-- <template v-slot:filter>
            <v-container>
              <v-row>
                <v-col>
                  <s-select-definition
                    label="estado"
                    :def="1179"
                    v-model="filter.CptStatus"
                  ></s-select-definition>
                </v-col>
              </v-row>
            </v-container>
          </template> -->

          <template scope="props">
            <v-container>
              <!-- <div> -->
                <v-row justify="center"
                  ><v-col lg="10"> <v-label>Componentes</v-label></v-col></v-row
                >

                <v-row justify="center">
                  <v-col cols="6" lg="2" class="s-col-form">
                    <s-select-definition 
                      label="Componente"
                      v-model="props.item.TypeComponent"  
                      :def="1311"
                      @change="changeComponent(props.item.TypeComponent)"
                    />
                  </v-col>
                  <v-col cols="6" lg="2" class="s-col-form">
                    <s-select
                      label="Marca"
                      :items="listBrand"
                      item-text="TypeBrandName"
                      item-value="TypeBrand"
                      v-model="props.item.TypeBrand"
                    ></s-select>
                  </v-col>
                  <!-- <v-col cols="6" lg="2" class="s-col-form">
                    <s-select-definition
                      :def="1164"
                      :dgr="props.item.objcomponent.DedHelper == '0' ? 0 : parseInt(props.item.objcomponent.DedHelper, 10)"
                      add
                      label="Marca"
                      v-model="props.item.TypeBrand"
                    />
                  </v-col> -->
                  <v-col cols="4" lg="2" class="s-col-form">
                    <s-text label="Modelo" v-model="props.item.CptModel" />
                  </v-col>
                  <v-col cols="5" lg="2" class="s-col-form">
                    <s-text label="Serie" v-model="props.item.CptSerie" />
                  </v-col>
                  <v-col cols="3" lg="2" class="s-col-form">
                    <!-- <s-select-definition :def="1166" label="Color" v-model="props.item.TypeColor" /> -->
                  </v-col>
                </v-row>
                <v-row justify="center">
                  <v-col lg="2" cols="3" class="s-col-form">
                    <s-text label="Velocidad (GHz)" decimal v-model="props.item.CptSppedy" />
                  </v-col>
                  <v-col cols="3" lg="2" class="s-col-form">
                    <s-text label="Memoria (MB)" decimal v-model="props.item.CptMemory" />
                  </v-col>
                  <v-col cols="2" lg="2" class="s-col-form">
                    <s-text label="Capacidad (TB)" decimal v-model="props.item.CptCapacity" />
                  </v-col>
                  <v-col lg="2" cols="2" class="s-col-form">
                    <s-text label="Version" v-model="props.item.CptVersion" />
                  </v-col>
                  <v-col lg="2" cols="2" class="s-col-form">
                    <s-text label="Controlador" v-model="props.item.CptController" />
                  </v-col>
                </v-row>
                <v-row justify="center">
                  <v-col cols="5" lg="7" class="s-col-form">
                    <s-text label="Comentario" v-model="props.item.CptObservation" />
                  </v-col>
                  <v-col cols="3" lg="1" class="s-col-form">
                    <s-text label="Cantidad" number v-model="props.item.CptQuantity" />
                  </v-col>
                  <v-col cols="4" lg="2" class="s-col-form">
                    <!-- <s-select-definition :def="1179" label="Estado de Equipo" v-model="props.item.CptStatus" /> -->
                  </v-col>
                </v-row>
                <v-row justify="center"
                  ><v-col lg="6"> <v-label>Precio / Documentos</v-label></v-col>
                  <v-col lg="4" cols="6" class="s-col-form">
                    <s-switch label="Datos de Compra" v-model="props.item.Status" />
                  </v-col>
                </v-row>
                <v-row justify="center" v-if="props.item.Status">
                  <s-purchase></s-purchase>
                </v-row>
              <!-- </div> -->
            </v-container>
          </template>

          <template v-slot:CptStatus="{ row }">
            <v-chip x-small :color="row.CptStatus == 1 ? 'success' : 'error'">{{ row.CptStatus == 1 ? "Activo" : "Baja" }}</v-chip>
          </template>

          <template v-slot:CptInUse="{ row }">
            <v-btn
              v-if="row.CptInUse == 0"
              x-small 
              color="success"
              readonly
            >
              <i class="fas fa-desktop"></i>
            </v-btn>
            <v-btn
              v-else
              x-small
              color="warning"
              @click="openDialogAssignament(row)"
            >
              <i class="fas fa-user-lock"></i>
            </v-btn>
          </template>
        </s-crud>
      </v-col>
    </v-row>

  <!--   <v-dialog
      v-model="dialogAssignament"
      width="500"
    >
      <v-card dense>
        <s-toolbar
					label="Datos del usuario"
					color="#E0F7F2"
					close
					@close="closeDialogAssignment()"
				></s-toolbar>
        <v-container>
          <v-row>
            <v-col class="s-col-form">
              <s-text
                label="Usuario"
                v-model="worker.NtpFullName"
              ></s-text>
            </v-col>
            <v-col class="s-col-form">
              <s-text
                label="Cargo"
                v-model="worker.NtpPositionName"
              ></s-text>
            </v-col>
          </v-row>
          <v-row>
            <v-col>
              <s-text
                label="Area"
                v-model="worker.NtpAreaName"
              ></s-text>
            </v-col>
          </v-row>
        </v-container>
      </v-card>
    </v-dialog> -->
  </v-container>
  
</template>
<script>
import _service from "@/services/InformationTechnology/ComponentService";
import _serviceBrandComponent from "@/services/InformationTechnology/BrandComponentService";
import _sAssigDetail from '@/services/InformationTechnology/EquipmentAssignamentDetailService';

import SPurchase from "@/views/General/Acquisition/Acquisition";
import SLicense from "./License";

export default {
  components: { SLicense, SPurchase},
  data() {
    return {
      worker : {},
      dialogAssignament : false,
      listBrand: [],
      filter: {},
      drg: 2,
      config: {
        model: {
          CptID: "ID",
          TinDateDelivery: "date",
          TinDateReturn: "date",
          CptStatus: "",
          objcomponent: { DedHelper: 0 },
          CptCapacity: "",
          CptInUse : ""
        },
        headers: [
          { text: "ID", value: "CptID" },
          { text: "Tipo", value: "TypeComponentName" },
          { text: "Marca", value: "TypeBrandName" },
          { text: "Modelo", value: "CptModel" },
          { text: "Serie", value: "CptSerie" },
          { text: "Color", value: "TypeColorName" },
          { text: "Velocidad", value: "CptSppedy" },
          { text: "Capacidad", value: "CptCapacity" },
          { text: "Memoria", value: "CptMemory" },
          /* { text: "Tipo  Adquisición", value: "TypeAcquisitionName" }, */
          /* { text: "Proveedor", value: "SupName", width: 350 },
          { text: "Ord Compra", value: "TinOrderPurchase" },
          { text: "Factura", value: "TinInvoicePurchase" },
          { text: "Guía", value: "TinReferralGuide" },
          { text: "Fecha", value: "TinDateDelivery" },
          { text: "Fecha devolución", value: "TinDateReturn" },
          { text: "Precio", value: "TinPrice" }, */
          { text: "Estado", value: "CptStatus" },
          { text: "Estado", value: "CptInUse" },
          { text: "Observación", value: "TinObservation" },
        ],
        service: _service,
      },
      TypeBrandTwo : {},
      items: [],
      currentItem: "tab-Componentes",
      items: ["Componentes", "Licencias"],

    };
  },
  created() {
    this.TypeBrandTwo  
  },
  methods: {
    openDialogAssignament(component)
    {
      let fil = {
        CptID : component.CptID
      }
      _sAssigDetail
      .list(fil, this.$fun.getUserID())
      .then(resp => {
        if(resp.status == 200)
        {
          console.log(resp.data);
          if(resp.data.length > 0)
          {
            this.worker.NtpFullName = resp.data[0].NtpFullName;
            this.worker.NtpPositionName = resp.data[0].NtpPositionName;
            this.worker.NtpAreaName = resp.data[0].NtpAreaName;
            this.dialogAssignament = true;
          }
        }
      })
    },

    closeDialogAssignment()
    {
      this.dialogAssignament = false;
    },

    changeComponent(TypeComponentValue)
    {
      
      let filter = {
        TypeComponent : TypeComponentValue,
        Search : ''
      }

      _serviceBrandComponent
      .list(filter, this.$fun.getUserID())
      .then(resp => {
        if(resp.status == 200)
        {
          this.listBrand = resp.data;
          console.log('this.listBrand ', this.listBrand);
        }
      })
    },

    save(item) {

      // console.log(item.TypeComponent);
      // console.log('',item.TypeBrand);

      console.log('datos de la definicion componente',item.objcomponent)
      console.log('datos a guardar', item);


      // return;

      item.TypeComponent = item.objcomponent.DedValue;
      if (!item.CptSppedy) item.CptSppedy = 0;
      if (!item.CptCapacity) item.CptCapacity = 0;
      if (!item.TinPrice) item.TinPrice = 0;
      if (!item.CptMemory) item.CptMemory = 0;
      if (!item.CptQuantity) item.CptQuantity = 1;
      if (this.validationForm());
      item.save();
    },

    validationForm() {
      return true;
    },
  },
};
</script>
