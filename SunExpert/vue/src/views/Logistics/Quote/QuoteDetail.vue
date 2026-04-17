<template>
  <v-card>
    <s-toolbar
      :label="`Detalle de Cotización ${quote ? quote.QttDocumentNumber || '' : ''}`"
      :save="canEditHeader"
      @save="updateHeader"
      @close="$emit('close')"
      close
    ></s-toolbar>

    <v-card-text class="pt-4">
      <div v-if="loading" class="text-center">
        <v-progress-circular indeterminate color="primary"></v-progress-circular>
        <p>Cargando detalles...</p>
      </div>

      <div v-else-if="quote">
        <!-- Encabezado -->
        <v-row>
          <v-col cols="12" md="6">
            <s-text
              label="Nro. Cotización"
              :value="quote.QttDocumentNumber"
              readonly
              dense
            ></s-text>
          </v-col>
          <v-col cols="12" md="2">
            <s-date 
              label="Fecha Limite" 
              v-model="QuoteDate"
              :readonly="quote.QttStatus !== 1"
              dense
            ></s-date>
          </v-col>
          <v-col cols="12" md="2" class="d-flex align-center">
            <s-text 
              label="Hora Limite" 
              v-model="QuoteTime"
              type="time"
              :readonly="quote.QttStatus !== 1"
              dense
              class="flex-grow-1"
            ></s-text>
          </v-col>
          <v-col cols="12" md="2">
            <s-select-definition 
              :def="1129" 
              label="Moneda"
              v-model="quote.TypeCurrency"
              dense
              readonly
            ></s-select-definition>
          </v-col>
        </v-row>

        <v-divider class="my-3"></v-divider>

        <h3 class="text-subtitle-1 mb-2">Proveedores Cotizados</h3>
        <v-expansion-panels accordion multiple>
          <v-expansion-panel
            v-for="(supplier, index) in quote.Supplier"
            :key="index"
          >
            <v-expansion-panel-header>
              <v-row no-gutters align="center">
                <!-- Nombre del Proveedor -->
                <v-col cols="12" md="3">
                  <div class="d-flex align-center">
                    <v-icon left color="primary">mdi-account</v-icon>
                    <strong>{{ supplier.SupName }}</strong>
                  </div>
                </v-col>
                
                <!-- Días de Entrega -->
                <v-col cols="6" md="2" class="text-center">
                  <div v-if="supplier.QtsDeliveryDays" class="delivery-info">
                    <v-icon small color="blue-grey" class="mr-1">mdi-truck-delivery</v-icon>
                    <span class="text-caption font-weight-medium">
                      {{ supplier.QtsDeliveryDays }} {{ supplier.QtsDeliveryDays === 1 ? 'día' : 'días' }}
                    </span>
                  </div>
                  <span v-else class="text-caption grey--text">Sin especificar</span>
                </v-col>
                
                <!-- Estado -->
                <v-col cols="6" md="2" class="text-center">
                  <div class="d-flex align-center justify-center">
                    <v-chip x-small :color="getStatusColor(supplier.QtsStatus)" dark label>
                      {{ supplier.QtsStatusName }}
                    </v-chip>
                    
                    <!-- Botón Toggle Estado (abrir/Cerrar) -->
                    <v-tooltip bottom v-if="canToggleStatus(supplier)">
                      <template v-slot:activator="{ on, attrs }">
                        <v-btn
                          icon
                          x-small
                          :color="supplier.QtsStatus === 2 ? 'warning' : 'primary'"
                          @click.stop="toggleSupplierStatus(supplier)"
                          v-bind="attrs"
                          v-on="on"
                          class="ml-2"
                        >
                          <v-icon small>
                            {{ supplier.QtsStatus === 2 ? 'mdi-lock-open' : 'mdi-lock' }}
                          </v-icon>
                        </v-btn>
                      </template>
                      <span>{{ supplier.QtsStatus === 2 ? 'Abrir cotización' : 'Cerrar cotización' }}</span>
                    </v-tooltip>
                  </div>
                </v-col>
                
                <!-- Total y Botón de Aprobar -->
                <v-col cols="12" md="5" class="text-right pr-4">
                  <span class="grey--text caption mr-2">Total:</span>
                  <span class="font-weight-bold primary--text mr-3">
                    {{ supplier.TotalAmount | currency(quote.TypeCurrencyName) }}
                  </span>
                  <div v-if="supplier.QtsDiscountPercentage > 0" class="caption red--text mt-n1 hidden-md-and-up">
                    (Desc: {{ supplier.QtsDiscountPercentage | decimals(3) }}%)
                  </div>
                  
                  <v-btn
                    v-if="supplier.QtsStatus === 2 && quote.QttStatus !== 3" 
                    color="success"
                    x-small
                    @click.stop="approveSupplier(supplier)"
                    elevation="0"
                  >
                    Aprobar
                  </v-btn>
                  <v-icon v-if="supplier.QtsStatus === 3" color="success">mdi-check-circle</v-icon>
                </v-col>
              </v-row>
            </v-expansion-panel-header>

            <v-expansion-panel-content>
              <!-- Información del Proveedor: Observación y Días de Entrega -->
              <v-card 
                v-if="supplier.QtsObservation || supplier.QtsDeliveryDays || supplier.QtsDiscountPercentage > 0" 
                outlined 
                class="mb-3 supplier-info-card"
              >
                <v-card-text class="py-2">
                  <v-row dense>
                    <!-- Descuento General -->
                    <v-col cols="12" md="3" v-if="supplier.QtsDiscountPercentage > 0">
                      <div class="d-flex align-center">
                        <v-icon color="red" small class="mr-2">mdi-sale</v-icon>
                        <div>
                          <div class="caption grey--text">Descuento General</div>
                          <div class="font-weight-bold red--text">
                            {{ supplier.QtsDiscountPercentage | decimals(3) }}%
                          </div>
                        </div>
                      </div>
                    </v-col>

                    <!-- Días de Entrega -->
                    <v-col cols="12" md="3" v-if="supplier.QtsDeliveryDays">
                      <div class="d-flex align-center">
                        <v-icon color="primary" small class="mr-2">mdi-truck-delivery</v-icon>
                        <div>
                          <div class="caption grey--text">Tiempo de Entrega</div>
                          <div class="font-weight-bold">
                            {{ supplier.QtsDeliveryDays }} {{ supplier.QtsDeliveryDays === 1 ? 'día' : 'días' }}
                          </div>
                        </div>
                      </div>
                    </v-col>
                    
                    <!-- Observación General -->
                    <v-col cols="12" :md="getObservationCols(supplier)" v-if="supplier.QtsObservation">
                      <div class="d-flex align-start">
                        <v-icon color="orange" small class="mr-2 mt-1">mdi-comment-text</v-icon>
                        <div class="flex-grow-1">
                          <div class="caption grey--text">Observación General</div>
                          <div class="text-body-2">{{ supplier.QtsObservation }}</div>
                        </div>
                      </div>
                    </v-col>
                  </v-row>
                </v-card-text>
              </v-card>

              <v-divider class="mb-3"></v-divider>
              
              <!-- Detalles Normales -->
              <div v-if="supplier.Detail && supplier.Detail.length > 0" class="mb-4">
                  <h4 class="caption text-uppercase grey--text font-weight-bold mb-1">
                    <v-icon x-small left>mdi-format-list-bulleted</v-icon>Items Individuales
                  </h4>
                  <v-data-table
                    :headers="headers"
                    :items="supplier.Detail"
                    dense
                    hide-default-footer
                    class="elevation-0 border-sm"
                    :items-per-page="-1"
                  >
                    <template v-slot:item.QdtQuantity="{ item }">
                      {{ item.QdtQuantity | numberDefault }}
                    </template>
                      <template v-slot:item.QdtUnitPrice="{ item }">
                      {{ item.QdtUnitPrice | currency(quote.TypeCurrencyName) }}
                    </template>
                    <template v-slot:item.QdtDiscountPercentage="{ item }">
                      {{ item.QdtDiscountPercentage | decimals(3) }}%
                    </template>
                      <template v-slot:item.QdtTotal="{ item }">
                      {{ (item.QdtQuantity * item.QdtUnitPrice * (1 - (item.QdtDiscountPercentage || 0) / 100)) | currency(quote.TypeCurrencyName) }}
                    </template>
                  </v-data-table>
              </div>


              <!-- Detalles Agrupados -->
              <div v-if="supplier.DetailGroup && supplier.DetailGroup.length > 0">
                  <div 
                    class="d-flex align-center mb-1 cursor-pointer" 
                    @click="$set(supplier, 'showGrouped', !supplier.showGrouped)"
                    style="cursor: pointer; user-select: none;"
                  >
                        <h4 class="caption text-uppercase grey--text font-weight-bold mr-2">
                            <v-icon x-small left>mdi-package-variant</v-icon>Items Agrupados
                        </h4>
                        <v-icon small>{{ supplier.showGrouped ? 'mdi-chevron-up' : 'mdi-chevron-down' }}</v-icon>
                  </div>
                  
                  <v-expand-transition>
                    <div v-show="supplier.showGrouped">
                        <v-data-table
                        :headers="headersGroup"
                        :items="supplier.DetailGroup"
                        dense
                        hide-default-footer
                        class="elevation-0 border-sm"
                        :items-per-page="-1"
                        >
                        <template v-slot:item.QdtQuantity="{ item }">
                            {{ item.QdtQuantity | numberDefault }}
                        </template>
                            <template v-slot:item.QdgUnitPrice="{ item }">
                            {{ item.QdgUnitPrice | currency(quote.TypeCurrencyName) }}
                        </template>
                        <template v-slot:item.QdgDiscountPercentage="{ item }">
                            {{ item.QdgDiscountPercentage | decimals(3) }}%
                        </template>
                            <template v-slot:item.QdgAmount="{ item }">
                            {{ (item.QdtQuantity * item.QdgUnitPrice * (1 - (item.QdgDiscountPercentage || 0) / 100)) | currency(quote.TypeCurrencyName) }}
                        </template>
                        </v-data-table>
                    </div>
                  </v-expand-transition>
              </div>

            <!-- Totals Footer (Correct Position) -->
            <v-row>
              <v-col cols="12" md="4" offset-md="8">
                <v-simple-table dense>
                  <template v-slot:default>
                    <tbody>
                      <tr>
                        <td class="text-right grey--text">Subtotal:</td>
                        <td class="text-right font-weight-bold">{{ getTotals(supplier).subTotal | currency(quote.TypeCurrencyName) }}</td>
                      </tr>
                      <tr v-if="getTotals(supplier).generalDiscount > 0">
                        <td class="text-right red--text">
                           Descuento General ({{ supplier.QtsDiscountPercentage | decimals(3) }}%):
                        </td>
                        <td class="text-right red--text">-{{ getTotals(supplier).generalDiscount | currency(quote.TypeCurrencyName) }}</td>
                      </tr>
                      <tr>
                        <td class="text-right font-weight-black title">Total:</td>
                        <td class="text-right font-weight-black title primary--text">{{ getTotals(supplier).finalTotal | currency(quote.TypeCurrencyName) }}</td>
                      </tr>
                       <tr v-if="getTotals(supplier).itemDiscount > 0">
                        <td class="text-right caption grey--text font-italic" colspan="2">
                           (Ahorro total en ítems: {{ getTotals(supplier).itemDiscount | currency(quote.TypeCurrencyName) }})
                        </td>
                      </tr>
                    </tbody>
                  </template>
                </v-simple-table>
              </v-col>
            </v-row>
              
              <div v-if="(!supplier.Detail || supplier.Detail.length === 0) && (!supplier.DetailGroup || supplier.DetailGroup.length === 0)" class="text-center grey--text caption py-2">
                Sin items disponibles
              </div>

            </v-expansion-panel-content>
          </v-expansion-panel>
        </v-expansion-panels>
      </div>
       <div v-else class="text-center red--text">
          No se encontró información de la cotización.
      </div>
    </v-card-text>
  </v-card>
</template>

<script>
import _sLgsQuotation from "@/services/Logistics/LgsQuotationService.js";

export default {
  name: "QuoteDetail",
  props: {
    quoteId: {
      type: [Number, String],
      required: true,
    },
  },
    data: () => ({
    loading: false,
    quote: null,
    QuoteDate: null,
    QuoteTime: null,
    headers: [
      { text: "Código", value: "ArtCode" },
      { text: "Descripción", value: "DerDescription" },
      { text: "Cantidad Solicitada", value: "QdtQuantity", align: "end" },
      { text: "Cantidad Cotizada", value: "QdtAmount", align: "end" },
      { text: "Uni. Medida", value: "UnitMeasurement" },
      { text: "Precio U.", value: "QdtUnitPrice", align: "end" },
      { text: "% Descuento", value: "QdtDiscountPercentage", align: "end" },
      { text: "Total", value: "QdtTotal", align: "end" },
      { text: "Centro de Costo", value: "CceName", align: "end" },
      { text: "Linea de Negocio", value: "BslName", align: "end" },
      { text: "Observacion", value: "QdtObservation", align: "end" },
    ],
    headersGroup: [
      { text: "Código", value: "ArtCode" },
      { text: "Descripción", value: "DerDescription" },
      { text: "Cantidad", value: "QdtQuantity", align: "end" },
      { text: "Precio U.", value: "QdgUnitPrice", align: "end" },
      { text: "% Descuento", value: "QdgDiscountPercentage", align: "end" },
      { text: "Total", value: "QdgAmount", align: "end" },
    ],
  }),
  computed: {
    canEditHeader() {
      if (!this.quote) {
        return false;
      }
      // Verificar si algún proveedor ya fue aprobado (QtsStatus === 3)
      if (this.quote.Supplier && this.quote.Supplier.length > 0) {
        const hasApproved = this.quote.Supplier.some(s => s.QtsStatus === 3);
        return !hasApproved; // Solo permitir editar si ninguno ha sido aprobado
      }
      return true;
    }
  },
  watch: {
    quoteId: {
      immediate: true,
      handler(val) {
        if (val) {
          this.loadDetails(val);
        }
      },
    },
  },
  methods: {
    getStatusColor(status) {
        if (status === 3) return 'success';   // Aprobado
        if (status === 2) return 'primary';   // Cotizado
        if (status === 4) return 'error';     // Rechazado
        return 'warning';                     // Por Cotizar / Pendiente
    },
    canToggleStatus(supplier) {
      // Solo permitir toggle para estados 1 y 2
      if (supplier.QtsStatus !== 1 && supplier.QtsStatus !== 2) {
        return false;
      }
      
      // Si está en estado 2 (Cotizado), siempre permitir abrir
      if (supplier.QtsStatus === 2) {
        return true;
      }
      
      // Si está en estado 1 (Por Cotizar), solo permitir cerrar si ya cotizó
      // Validar por QtsDeliveryDays: si no es nulo, ya hizo cotización
      if (supplier.QtsStatus === 1) {
        return supplier.QtsDeliveryDays != null && supplier.QtsDeliveryDays !== '';
      }
      
      return false;
    },
    loadDetails(id) {
      this.loading = true;
      _sLgsQuotation
        .byID({ QttID: id }, this.$fun.getUserID())
        .then((response) => {
          this.quote = response.data;
          
          if (this.quote) {
              if (this.quote.Supplier) {
                this.quote.Supplier.forEach(s => {
                    this.$set(s, 'showGrouped', false);
                });
              }
              if (this.quote.QttDateLimit) {
                  const datePart = this.quote.QttDateLimit.split('T')[0];
                  const timePart = this.quote.QttDateLimit.split('T')[1]; 
                  this.QuoteDate = datePart;
                  // Si timePart existe y tiene formato HH:mm:ss, tomar solo HH:mm
                  this.QuoteTime = timePart ? timePart.substring(0, 5) : '';
              }
          }

          console.log("quote", this.quote);
        })
        .catch((error) => {
          console.error("Error loading quote details:", error);
        })
        .finally(() => {
          this.loading = false;
        });
    },
    updateHeader() {
        if (!this.quote) return;
        
        // Concatenar fecha y hora
        if (this.QuoteDate && this.QuoteTime) {
            this.quote.QttDateLimit = `${this.QuoteDate}T${this.QuoteTime}`;
        } else if (this.QuoteDate) {
             // Si solo hay fecha, asumir fin del día o mantener hora original? 
             // Mejor forzar ambas si se está editando.
             // O asumir 00:00 si no hay hora.
             this.quote.QttDateLimit = `${this.QuoteDate}T00:00:00`;
        }

        this.loading = true;
        _sLgsQuotation.save(this.quote, this.$fun.getUserID())
            .then(res => {
                this.$fun.alert("Fecha actualizada correctamente", "success");
            })
            .catch(err => {
                console.error("Error saving header", err);
                this.$fun.alert("Error al actualizar la fecha", "error");
            })
            .finally(() => this.loading = false);
    },
    getTotals(supplier) {
        let grossTotal = 0;
        let itemDiscount = 0;
        let subTotal = 0;

        const processItem = (item, isGroup) => {
            let qty = item.QdtQuantity || 0;
            let price = isGroup ? (item.QdgUnitPrice || 0) : (item.QdtUnitPrice || 0);
            let discountPerc = isGroup ? (item.QdgDiscountPercentage || 0) : (item.QdtDiscountPercentage || 0);
            
            let gross = qty * price;
            let discAmt = gross * (discountPerc / 100);
            
            grossTotal += gross;
            itemDiscount += discAmt;
            subTotal += (gross - discAmt);
        };

        if (supplier.Detail) {
            supplier.Detail.forEach(item => processItem(item, false));
        }
        // DetailGroup contains same items grouped, so do not sum both.
        // if (supplier.DetailGroup) {
        //     supplier.DetailGroup.forEach(item => processItem(item, true));
        // }

        let generalDiscount = 0;
        if (supplier.QtsDiscountPercentage > 0) {
            generalDiscount = subTotal * (supplier.QtsDiscountPercentage / 100);
        }

        return {
            grossTotal,
            itemDiscount,
            subTotal,
            generalDiscount,
            finalTotal: subTotal - generalDiscount
        };
    },
    toggleSupplierStatus(supplier) {
      const isClosing = supplier.QtsStatus === 1;
      const action = isClosing ? 'cerrar' : 'abrir';
      const newStatus = isClosing ? 2 : 1;
      const newStatusName = isClosing ? 'Cotizado' : 'Por Cotizar';
      
      this.$fun.alert(
        `¿Está seguro de ${action} la cotización de ${supplier.SupName}?`,
        'question'
      ).then(result => {
        if (result.value) {
          supplier.QtsStatus = newStatus;
          supplier.QtsStatusName = newStatusName;
          supplier.UsrUpdateID = this.$fun.getUserID();
          
          // Guardar cambios
          _sLgsQuotation.save(this.quote, this.$fun.getUserID())
            .then((res) => {
              if (res.status === 200) {
                this.$fun.alert(
                  `Cotización ${isClosing ? 'cerrada' : 'reabierta'} correctamente`,
                  'success'
                );
                this.loadDetails(this.quoteId);
              }
            })
            .catch((err) => {
              console.error('Error al cambiar estado', err);
              this.$fun.alert('Ocurrió un error al cambiar el estado', 'error');
            });
        }
      });
    },
    approveSupplier(supplier) {
        this.$fun.alert(`¿Está seguro de APROBAR la cotización de ${supplier.SupName}? Esta acción rechazará a los demás proveedores.`, 'question')
        .then(result => {
             if (result.value) {
                 // 1. Marcar proveedor seleccionado como Aprobado (3)
                 supplier.QtsStatus = 3;
                 supplier.UsrUpdateID = this.$fun.getUserID();
                 
                 // 2. Marcar resto como Rechazado (4), excepto si ya estaban rechazados o cancelados
                 this.quote.Supplier.forEach(s => {
                     if (s.QtsID !== supplier.QtsID) {
                         s.QtsStatus = 4; // Rechazado
                         s.UsrUpdateID = this.$fun.getUserID();
                     }
                 });

                 this.quote.QttStatus = 3;
                 this.quote.UsrUpdateID = this.$fun.getUserID();

                 // 3. Guardar cambios
                   _sLgsQuotation.save(this.quote, this.$fun.getUserID())
                  .then((res) => {
                     if (res.status === 200) {
                        this.$fun.alert("Proveedor aprobado correctamente", "success");
                        // Recargar detalles para asegurar consistencia
                        this.loadDetails(this.quoteId);
                     }
                  })
                  .catch((err) => {
                     console.error("Error al aprobar proveedor", err);
                     this.$fun.alert("Ocurrió un error al aprobar", "error");
                  });
             }
        });
    },
    getObservationCols(supplier) {
        let colsUsed = 0;
        if (supplier.QtsDiscountPercentage > 0) colsUsed += 3;
        if (supplier.QtsDeliveryDays) colsUsed += 3;
        
        const remaining = 12 - colsUsed;
        return remaining > 0 ? remaining : 12;
    }
  },
  filters: {
    numberDefault(value) {
        if(!value) return '0.00';
        return parseFloat(value).toFixed(2);
    },
    currency(value, currencyName) {
         if(!value) value = 0;
         return `${parseFloat(value).toFixed(2)} ${currencyName || ''}`;
    },
    decimals(value, places = 2) {
        if (!value) return parseFloat(0).toFixed(places);
        return parseFloat(value).toFixed(places);
    }
  }
};
</script>

<style scoped>
.supplier-info-card {
  background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
  border-left: 4px solid #4ba2a2 !important;
  transition: all 0.3s ease;
}

.supplier-info-card:hover {
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.delivery-info {
  display: inline-flex;
  align-items: center;
  background: #e3f2fd;
  padding: 4px 8px;
  border-radius: 4px;
}
</style>
