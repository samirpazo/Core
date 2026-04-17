<template>
  <v-container fluid class="rfc-root">
    <v-row>
      <!-- LEFT: Selector Panel -->
      <v-col cols="12" lg="12">
        <div class="panel-card">
          <div class="panel-header">
            <v-icon color="white" size="20" class="mr-2">mdi-magnify</v-icon>
            <span>Seleccionar Requerimiento</span>
          </div>
          <div class="panel-filters pa-3">
            <v-row dense>
              <v-col lg="3" cols="6" class="s-col-form">
                <s-date v-model="filterRequirement.BeginDate" label="Fecha Inicio" dense outlined hide-details />
              </v-col>
              <v-col lg="3" cols="6" class="s-col-form">
                <s-date v-model="filterRequirement.EndDate" label="Fecha Fin" dense outlined hide-details />
              </v-col>
              <v-col lg="3" cols="6" class="s-col-form">
                <s-select-area v-model="filterRequirement.AreID" label="Área" dense outlined hide-details />
              </v-col>
              <v-col lg="3" cols="6" class="s-col-form">
                <s-select-definition label="Tipo Req." :def="1126" v-model="filterRequirement.TypeRequirement" dense
                  outlined hide-details />
              </v-col>
            </v-row>
          </div>
          <s-crud :filter="filterRequirement" :config="configUser" search-input @save="save($event)"
            @rowSelected="rowSelected($event)" class="rfc-crud" height="250">
            <template v-slot:RqStatusName="{ row }">
              <v-chip x-small
                :color="row.ReqStatus == 1 ? 'success' : row.ReqStatus == 3 ? 'error' : row.ReqStatus == 4 ? 'info' : row.ReqStatus == 5 ? 'warning' : ''">
                {{ row.RqStatusName }}
              </v-chip>
            </template>
          </s-crud>
        </div>
      </v-col>

      <!-- RIGHT: Tracking Flow -->
      <v-col cols="12" lg="12">

        <!-- HEADER Banner -->
        <div class="flow-banner mb-4" v-if="numberRequirement">
          <div class="flow-banner-inner">
            <div class="flow-banner-icon">
              <v-icon color="white" size="32">mdi-file-document-check-outline</v-icon>
            </div>
            <div>
              <div class="flow-banner-label">Flujo de Requerimiento</div>
              <div class="flow-banner-number">{{ numberRequirement }}</div>
            </div>
            <v-spacer />
            <div class="flow-stage-pills">
              <div class="stage-pill" :class="{ active: itemsDetail.length > 0 }">
                <v-icon size="14">mdi-file-outline</v-icon> Requerimiento
              </div>
              <div class="stage-arrow">›</div>
              <div class="stage-pill" :class="{ active: itemsOrderDetail.length > 0 }">
                <v-icon size="14">mdi-cart-outline</v-icon> Orden
              </div>
              <div class="stage-arrow">›</div>
              <div class="stage-pill" :class="{ active: itemsOpoOrderFirst.length > 0 }">
                <v-icon size="14">mdi-package-variant</v-icon> Pedido
              </div>
              <div class="stage-arrow">›</div>
              <div class="stage-pill" :class="{ active: itemsBillFirst.length > 0 }">
                <v-icon size="14">mdi-receipt-text-outline</v-icon> Factura
              </div>
            </div>
          </div>
        </div>

        <!-- Empty State -->
        <div class="empty-state" v-if="!numberRequirement">
          <v-icon size="64" color="#c8d8e8">mdi-file-search-outline</v-icon>
          <div class="empty-title">Selecciona un requerimiento</div>
          <div class="empty-sub">El flujo de seguimiento aparecerá aquí</div>
        </div>

        <!-- STAGE 1: Detalle del Requerimiento -->
        <div class="flow-stage" v-if="numberRequirement">
          <div class="stage-header stage-req">
            <div class="stage-number">1</div>
            <v-icon color="white" size="18" class="mr-2">mdi-file-document-outline</v-icon>
            <span>Detalle del Requerimiento</span>
            <v-chip x-small class="ml-3 stage-count-chip" v-if="itemsDetail.length > 0">
              {{ itemsDetail.length }} ítems
            </v-chip>
          </div>

          <div class="stage-body">
            <div v-for="item in itemsDetail" :key="item.DerID" class="req-item-card"
              :class="{ 'req-item-selected': itemsDetailSelect.includes(item) }" @click="rowClick(item)">
              <div class="req-item-left">
                <div class="req-item-id">#{{ item.DerID }}</div>
                <div class="req-item-status-dot" :style="{ background: derStatusColor(item.DerStatus) }"></div>
              </div>
              <div class="req-item-body">
                <div class="req-item-desc">{{ item.DerDescription }}</div>
                <div class="req-item-meta">
                  <span class="meta-tag"><v-icon size="11">mdi-layers-outline</v-icon> {{ item.BslName }}</span>
                  <span class="meta-tag"><v-icon size="11">mdi-office-building-outline</v-icon> {{ item.CceName
                  }}</span>
                  <span class="meta-tag" v-if="item.OrdDate"><v-icon size="11">mdi-calendar</v-icon> {{
                    $fun.formatDateView(item.OrdDate) }}</span>
                </div>
              </div>
              <div class="req-item-right">
                <div class="req-item-qty">{{ item.DerQuantity }} <small>{{ item.UnitMeasurement }}</small></div>
                <div class="req-item-actions">
                  <v-btn v-if="item.OrdID > 0" x-small depressed :color="item.DerStatus == 9 ? 'error' : '#04abc5'" dark
                    class="status-btn" @click.stop="click($event, { item })">
                    {{ item.DerStatusName }}
                  </v-btn>
                  <v-chip v-else x-small
                    :color="item.DerStatus == 1 ? 'success' : item.DerStatus == 9 ? 'error' : item.DerStatus == 2 ? 'info' : 'warning'"
                    dark class="status-chip">
                    {{ item.DerStatusName }}
                  </v-chip>
                  <div class="sap-badge" v-if="item.DocNumSap">
                    <v-icon size="10">mdi-barcode</v-icon> {{ item.DocNumSap }}
                  </div>
                </div>
              </div>
            </div>
            <div class="stage-empty" v-if="!itemsDetail.length">
              <v-icon size="20" color="#aaa">mdi-inbox-outline</v-icon> Sin ítems de detalle
            </div>
          </div>
        </div>

        <!-- Flow Connector -->
        <div class="flow-connector" v-if="numberRequirement && itemsOrderDetail.length > 0">
          <div class="connector-line"></div>
          <div class="connector-dot"><v-icon size="14" color="white">mdi-chevron-down</v-icon></div>
          <div class="connector-line"></div>
        </div>

        <!-- STAGE 2: Orden de Compra -->
        <div class="flow-stage" v-if="numberRequirement && itemsOrderDetail.length > 0">
          <div class="stage-header stage-ord">
            <div class="stage-number">2</div>
            <v-icon color="white" size="18" class="mr-2">mdi-cart-check</v-icon>
            <span>Orden de Compra</span>
            <v-chip x-small class="ml-3 stage-count-chip" v-if="numberOrder">
              N° {{ numberOrder }}
            </v-chip>
          </div>
          <div class="stage-body">
            <div class="order-grid">
              <div class="order-card" v-for="ord in itemsOrderDetail" :key="ord.OrdID">
                <div class="order-card-row">
                  <div class="order-card-field">
                    <div class="ocf-label">N° Orden</div>
                    <div class="ocf-value primary-val">{{ ord.OrdDocumentNumber }}</div>
                  </div>
                  <div class="order-card-field">
                    <div class="ocf-label">Atención</div>
                    <div class="ocf-value">{{ ord.OrdDateS }}</div>
                  </div>
                  <div class="order-card-field">
                    <div class="ocf-label">Proveedor</div>
                    <div class="ocf-value">{{ ord.SupName }}</div>
                  </div>
                  <div class="order-card-field">
                    <div class="ocf-label">Período SAP</div>
                    <div class="ocf-value">{{ ord.DocEntry }}</div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Flow Connector -->
        <div class="flow-connector" v-if="numberRequirement && itemsOpoOrderFirst.length > 0">
          <div class="connector-line"></div>
          <div class="connector-dot"><v-icon size="14" color="white">mdi-chevron-down</v-icon></div>
          <div class="connector-line"></div>
        </div>

        <!-- STAGE 3: Pedido SAP -->
        <div class="flow-stage" v-if="numberRequirement && itemsOpoOrderFirst.length > 0">
          <div class="stage-header stage-opo">
            <div class="stage-number">3</div>
            <v-icon color="white" size="18" class="mr-2">mdi-package-variant-closed</v-icon>
            <span>Pedido SAP</span>
            <v-chip x-small class="ml-3 stage-count-chip" v-if="numberOrderOpo > 0">
              N° {{ numberOrderOpo }}
            </v-chip>
          </div>
          <div class="stage-body">
            <div class="order-grid">
              <div class="order-card" v-for="opo in itemsOpoOrderFirst" :key="opo.DocEntry">
                <div class="order-card-row">
                  <div class="order-card-field">
                    <div class="ocf-label">N° Pedido</div>
                    <div class="ocf-value primary-val">{{ opo.DocNum }}</div>
                  </div>
                  <div class="order-card-field">
                    <div class="ocf-label">F. Contable</div>
                    <div class="ocf-value">{{ opo.accountingDate }}</div>
                  </div>
                  <div class="order-card-field">
                    <div class="ocf-label">Proveedor</div>
                    <div class="ocf-value">{{ opo.CardName }}</div>
                  </div>
                  <div class="order-card-field">
                    <div class="ocf-label">Estado</div>
                    <div class="ocf-value">
                      <v-chip x-small :color="opo.StatusC == 'Activo' ? 'success' : 'error'" dark>
                        {{ opo.StatusC }}
                      </v-chip>
                    </div>
                  </div>
                  <div class="order-card-field">
                    <div class="ocf-label">Acciones</div>
                    <div class="ocf-value">
                      <v-btn x-small depressed color="#04abc5" dark @click="orderView(opo.OrdID)">
                        <v-icon x-small left>far fa-eye</v-icon> Ver Detalle
                      </v-btn>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Flow Connector -->
        <div class="flow-connector" v-if="numberRequirement && itemsBillFirst.length > 0">
          <div class="connector-line"></div>
          <div class="connector-dot"><v-icon size="14" color="white">mdi-chevron-down</v-icon></div>
          <div class="connector-line"></div>
        </div>

        <!-- STAGE 4: Factura -->
        <div class="flow-stage" v-if="numberRequirement && itemsBillFirst.length > 0">
          <div class="stage-header stage-bill">
            <div class="stage-number">4</div>
            <v-icon color="white" size="18" class="mr-2">mdi-receipt-text</v-icon>
            <span>Factura</span>
            <v-chip x-small class="ml-3 stage-count-chip" v-if="NumBill">
              N° {{ NumBill }}
            </v-chip>
          </div>
          <div class="stage-body">
            <div class="order-grid">
              <div class="order-card" v-for="bill in itemsBillFirst" :key="bill.DocEntry">
                <div class="order-card-row">
                  <div class="order-card-field">
                    <div class="ocf-label">N° Factura</div>
                    <div class="ocf-value primary-val">{{ bill.NumBill }}</div>
                  </div>
                  <div class="order-card-field">
                    <div class="ocf-label">Proveedor</div>
                    <div class="ocf-value">{{ bill.Supplier }}</div>
                  </div>
                  <div class="order-card-field">
                    <div class="ocf-label">Estado</div>
                    <div class="ocf-value">
                      <v-chip x-small :color="bill.StatusBill == 'Vigente' ? 'success' : 'error'" dark
                        v-if="bill.StatusBill !== 'Vigente'">
                        {{ bill.StatusBill }}
                      </v-chip>
                      <v-btn x-small depressed :color="bill.StatusBill == 'Vigente' ? 'success' : 'error'" dark
                        @click="diagramView(bill)" v-else>
                        <v-icon x-small left>far fa-eye</v-icon> {{ bill.StatusBill }}
                      </v-btn>
                    </div>
                  </div>
                  <div class="order-card-field">
                    <div class="ocf-label">Acciones</div>
                    <div class="ocf-value">
                      <v-btn x-small depressed color="#04abc5" dark @click="billView(bill.OrdID)">
                        <v-icon x-small left>far fa-eye</v-icon> Ver Factura
                      </v-btn>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

      </v-col>
    </v-row>

    <!-- DIALOGS (unchanged functionality) -->
    <v-dialog v-model="dialogApproval" v-if="dialogApproval" width="850px">
      <ApprovalLevelsDocument :DocEntry="DocEntry" :TypeObject="hasOrdID ? 2 : 1" @close="dialogApproval = false" />
    </v-dialog>

    <v-dialog v-model="dialogOrder" max-width="1100px">
      <v-card class="rounded-xl">
        <div class="modern-header">
          <div class="header-content">
            <div class="header-left">
              <v-icon class="header-icon" size="28" color="white">mdi-equal-box</v-icon>
              <h2 class="header-title" style="text-transform: uppercase; font-size: 1.2rem">
                Detalle del Pedido N° {{ numberOrderOpo && numberOrderOpo }}
              </h2>
            </div>
            <div class="header-actions">
              <v-btn icon large class="close-btn" @click="dialogOrder = false">
                <v-icon color="white">mdi-close</v-icon>
              </v-btn>
            </div>
          </div>
        </div>
        <v-container fluid>
          <v-card class="rounded-xl overflow-hidden">
            <v-simple-table class="table-bordered">
              <tbody>
                <tr v-for="(value, key) in orderDetails" :key="key">
                  <td class="pa-2">{{ getFieldName(key) }}</td>
                  <td class="pa-2">{{ value }}</td>
                </tr>
              </tbody>
            </v-simple-table>
          </v-card>
          <v-card class="rounded-xl mt-5 overflow-hidden">
            <v-simple-table class="table-bordered">
              <template v-slot:default>
                <thead>
                  <tr style="color: white;">
                    <th>Producto</th>
                    <th>Centro de Costo</th>
                    <th>Linea de Negocio</th>
                    <th style="text-align: center;">Cantidad</th>
                    <th style="width: 100px;text-align: center;">Precio Compra</th>
                    <th style="width: 100px;text-align: center;">Sub Total</th>
                    <th style="width: 100px;text-align: center;">IGV</th>
                    <th style="width: 100px;text-align: center;">Total</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="(item, index) in itemsOpoOrderDet" :key="index"
                    :class="{ 'row-highlight': selectedDesc && item.Dscription && item.Dscription.toLowerCase().trim().includes(selectedDesc) }">
                    <td>{{ item.Dscription }}</td>
                    <td>{{ item.CENTERCOST }}</td>
                    <td>{{ item.BUSINESSLINE }}</td>
                    <td style="text-align: center;">{{ item.Quantity ? item.Quantity : Math.round(item.LineSubTotal /
                      item.PriceWithIGV) }}</td>
                    <td style="text-align: center;">{{ formatMoney(item.PriceWithIGV, item.DocCur) }}</td>
                    <td style="text-align: center;">{{ formatMoney(item.LineTotal, item.DocCur) }}</td>
                    <td style="text-align: center;">{{ formatMoney(item.LineIGV, item.DocCur) }}</td>
                    <td style="text-align: center;">{{ formatMoney(item.LineSubTotal, item.DocCur) }}</td>
                  </tr>
                  <tr v-for="(item, index) in itemsOpoOrderDet" class="font-semibold" :key="'sub-' + index">
                    <td v-if="index == itemsOpoOrderDet.length - 1" colspan="6"
                      style="font-size: 0.8rem !important;font-weight: bold !important;text-align: right !important;">
                      SUBTOTAL :</td>
                    <td v-if="index == itemsOpoOrderDet.length - 1" class="py-1" colspan="2"
                      style="font-size: 1.25rem !important;font-weight: bold !important;text-align: right !important;">
                      {{ formatMoney(item.SubTotal, item.DocCur) }}</td>
                  </tr>
                  <tr v-for="(item, index) in itemsOpoOrderDet" class="font-semibold" :key="'igv-' + index">
                    <td v-if="index == itemsOpoOrderDet.length - 1" colspan="6"
                      style="font-size: 0.8rem !important;font-weight: bold !important;text-align: right !important;">
                      IGV :</td>
                    <td v-if="index == itemsOpoOrderDet.length - 1" class="py-1" colspan="2"
                      style="font-size: 1.25rem !important;font-weight: bold !important;text-align: right !important;">
                      {{ formatMoney(item.IGV, item.DocCur) }}</td>
                  </tr>
                  <tr v-for="(item, index) in itemsOpoOrderDet" class="font-semibold" :key="'tot-' + index">
                    <td v-if="index == itemsOpoOrderDet.length - 1" colspan="6"
                      style="font-size: 0.8rem !important;font-weight: bold !important;text-align: right !important;">
                      TOTAL :</td>
                    <td v-if="index == itemsOpoOrderDet.length - 1" class="py-1" colspan="2"
                      style="font-size: 1.25rem !important;font-weight: bold !important;text-align: right !important;">
                      {{ formatMoney(item.Total, item.DocCur) }}</td>
                  </tr>
                </tbody>
              </template>
            </v-simple-table>
          </v-card>
        </v-container>
      </v-card>
    </v-dialog>

    <v-dialog v-model="dialogBill" max-width="1200px">
      <v-card class="rounded-xl">
        <div class="modern-header">
          <div class="header-content">
            <div class="header-left">
              <v-icon class="header-icon" size="28" color="white">mdi-equal-box</v-icon>
              <h2 class="header-title" style="text-transform: uppercase; font-size: 1.2rem">
                Detalle de Factura N° {{ NumBill && NumBill }}
              </h2>
            </div>
            <div class="header-actions">
              <v-btn icon large class="close-btn" @click="dialogBill = false">
                <v-icon color="white">mdi-close</v-icon>
              </v-btn>
            </div>
          </div>
        </div>
        <v-container fluid>
          <v-card class="rounded-xl overflow-hidden">
            <v-simple-table class="table-bordered">
              <thead>
                <tr style="color: white;">
                  <th style="width: 80px;">Cod. Artículo</th>
                  <th>Descripción</th>
                  <th>Centro de Costo</th>
                  <th>Linea de Negocio</th>
                  <th style="text-align: center;">Cantidad</th>
                  <th style="width: 100px;text-align: center;">Precio Compra</th>
                  <th style="width: 100px;text-align: center;">SubTotal</th>
                  <th style="width: 100px;text-align: center;">IGV</th>
                  <th style="width: 100px;text-align: center;">Total</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="(item, index) in itemsBill" :key="index"
                  :class="{ 'row-highlight': selectedDesc && item.Description && item.Description.toLowerCase().trim().includes(selectedDesc) }">
                  <td>{{ item.CodArticle }}</td>
                  <td>{{ item.Description }}</td>
                  <td>{{ item.CENTERCOST }}</td>
                  <td>{{ item.BUSINESSLINE }}</td>
                  <td class="text-center">{{ item.RequestedQuantity ? item.RequestedQuantity :
                    Math.round(item.LineSubTotal
                      / item.PriceWithIGV) }}</td>
                  <td>{{ formatMoney(item.PriceWithIGV, item.DocCur) }}</td>
                  <td>{{ formatMoney(item.LineTotal, item.DocCur) }}</td>
                  <td>{{ formatMoney(item.LineIGV, item.DocCur) }}</td>
                  <td>{{ formatMoney(item.LineSubTotal, item.DocCur) }}</td>
                </tr>
              </tbody>
            </v-simple-table>
          </v-card>
        </v-container>
      </v-card>
    </v-dialog>

    <v-dialog v-model="showDialogDiagram" max-width="850px">
      <v-card class="rounded-xl">
        <div class="modern-header">
          <div class="header-content">
            <div class="header-left">
              <v-icon class="header-icon" size="28" color="white">mdi-timeline-check-outline</v-icon>
              <h2 class="header-title" style="text-transform: uppercase; font-size: 1.2rem">
                Estado de Factura N° {{ NumBill && NumBill }}
              </h2>
            </div>
            <div class="header-actions">
              <v-btn icon large class="close-btn" @click="showDialogDiagram = false">
                <v-icon color="white">mdi-close</v-icon>
              </v-btn>
            </div>
          </div>
        </div>
        <v-container fluid>
          <div id="diagramContainer" style="width: 100%; height: auto;"></div>
        </v-container>
      </v-card>
    </v-dialog>

  </v-container>
</template>

<script>
import _sRequirementFChart from "../../../services/Logistics/RequirementFlowChartService";
import _sRequirementDetail from "../../../services/Logistics/RequirementDetailService";
import ApprovalLevelsDocument from "@/views/Security/Circuit/Levels/ApprovalLevelsDocument";
import * as d3 from 'd3';

export default {
  name: 'RequirementFlowChart',
  components: { ApprovalLevelsDocument },
  data: () => ({
    filterRequirement: { TypeRequirement: 1, BeginDate: null, EndDate: null, AreID: 0 },
    dialogBill: false,
    showDialogDiagram: false,
    itemsUsers: [],
    itemsPermit: [],
    orderDetails: {},
    item: null,
    numberRequirement: '',
    numberOrder: '',
    numberOrderOpo: 0,
    selectedPermit: [],
    showDialogCopy: false,
    usersCopy: [],
    userSelected: {},
    searchText: '',
    itemsDetail: [],
    itemsOrderDetail: [],
    itemsOpoOrderDet: [],
    itemsOpoOrderFirst: [],
    itemsBillFirst: [],
    itemsBill: [],
    ServiceEdit: false,
    itemsDetailSelect: [],
    itemsOrderDSelect: [],
    itemsOpoOrderDSel: [],
    hasOrdID: false,
    dialogApproval: false,
    selectedReqItem: null,
    NumBill: '',
    fieldNames: {
      CodSupplier: 'Código del Proveedor',
      CardName: 'Nombre del Proveedor',
      RucClient: 'RUC del Proveedor',
      AddressClient: 'Direc. Proveedor',
      DateReq: 'Fecha Requerimiento',
      DocDate: 'Fecha Contable',
      DateDelivery: 'Fecha de Entrega',
      NameCur: 'Moneda',
      Comments: 'Comentario',
    },
    DocEntry: null,
    dialogOrder: false,
    OrdID: null,
    configUser: {
      model: { ReqID: "ID", RqStatusName: "" },
      headers: [
        { text: "ID", value: "ReqID" },
        { text: "N° Requerimiento", value: "ReqDocumentNumber" },
        { text: "Área", value: "AreName" },
        { text: "Creación", value: "CreationDate" },
      ],
      service: _sRequirementFChart,
    },
    headersDetail: [
      { text: "ID", value: "DerID", sortable: false },
      { text: "Descripción", value: "DerDescription", sortable: false },
      { text: "Cantidad", value: "DerQuantity", sortable: false },
      { text: "Atención", value: "OrdDate", sortable: false },
      { text: "Linea de Negocio", value: "BslName", sortable: false },
      { text: "Centro de Costo", value: "CceName", sortable: false },
      { text: "Estado", value: "DerStatusName", sortable: false },
      { text: "N° Pedido", value: "DocNumSap", sortable: false },
    ],
    headersOrders: [
      { text: "ID", value: "OrdID", sortable: false },
      { text: "N° Orden", value: "OrdDocumentNumber", sortable: false },
      { text: "Atención", value: "OrdDateS", sortable: false },
      { text: "Proveedor", value: "SupName", sortable: false },
      { text: "Periodo", value: "DocEntry", sortable: false },
    ],
    headersOpoOrders: [
      { text: "ID", value: "DocEntry", sortable: false },
      { text: "N° Pedido", value: "DocNum", sortable: false },
      { text: "F.Contable", value: "accountingDate", sortable: false },
      { text: "Proveedor", value: "CardName", sortable: false },
      { text: "Ver Pedido", value: "link", sortable: false },
      { text: "Estado", value: "StatusCancel", sortable: false },
    ],
    headersBill: [
      { text: "ID", value: "DocEntry", sortable: false },
      { text: "N° Factura", value: "NumBill", sortable: false },
      { text: "Proveedor", value: "Supplier", sortable: false },
      { text: "Ver Factura", value: "bView", sortable: false },
      { text: "Estado", value: "StatuBill", sortable: false },
    ],
  }),
  computed: {
    selectedDesc() {
      return this.selectedReqItem ? (this.selectedReqItem.DerDescription || '').toLowerCase().trim() : '';
    },
  },
  methods: {
    derStatusColor(status) {
      const map = { 1: '#4caf50', 2: '#2196f3', 7: '#ff9800', 9: '#f44336' };
      return map[status] || '#bbb';
    },
    rowClicked(item) {
      if (!item.DocEntry) return;
      _sRequirementFChart.OporDetailByDocEntry({ DocEntry: item.DocEntry }, this.$fun.getUserID()).then((r) => {
        this.itemsOpoOrderDet = r.data;
        this.itemsOpoOrderFirst = Array.isArray(r.data) && r.data.length > 0 ? [r.data[0]] : [];
      });
    },
    rowClick(item) {
      this.selectedReqItem = item;
      if (!item.OrdID) { this.numberOrder = ''; return; }
      const sameOrdIDItems = this.itemsDetail.filter(i => i.OrdID === item.OrdID);
      if (!sameOrdIDItems.every(i => this.itemsDetailSelect.includes(i))) {
        this.itemsDetailSelect = sameOrdIDItems;
      } else {
        this.itemsDetailSelect = [];
      }
      _sRequirementFChart.OrderdetalleByOpor({ OrdID: item.OrdID }, this.$fun.getUserID()).then((r) => {
        if (r.data.length > 0) {
          this.itemsOrderDetail = r.data;
          this.numberOrder = this.itemsOrderDetail[0].OrdDocumentNumber;
          this.numberOrderOpo = this.itemsOrderDetail[0].OrdDocNum;
        } else {
          this.numberOrder = ''; this.numberOrderOpo = 0;
        }
        if (this.itemsOrderDetail[0].DocEntry > 0) {
          _sRequirementFChart.OporDetailByDocEntry({ DocEntry: this.itemsOrderDetail[0].DocEntry }, this.$fun.getUserID()).then((x) => {
            if (x.data.length > 0) {
              this.itemsOpoOrderDet = x.data;
              this.itemsOpoOrderFirst = Array.isArray(x.data) && x.data.length > 0 ? [x.data[0]] : [];
            }
            if (this.itemsOpoOrderFirst[0] && this.itemsOpoOrderFirst[0].DocNum > 0) {
              _sRequirementFChart.LgsBillDetail_FlujoByDocNum({ DocNum: this.itemsOpoOrderFirst[0].DocNum }, this.$fun.getUserID()).then((n) => {
                if (n.data.length > 0) {
                  this.itemsBill = n.data;
                  this.itemsBillFirst = Array.isArray(n.data) && n.data.length > 0 ? [n.data[0]] : [];
                  this.NumBill = this.itemsBillFirst[0].NumBill;
                } else { this.NumBill = ''; }
              });
            }
          });
        }
      });
    },
    diagramView(item) {
      d3.select("#diagramContainer").selectAll("*").remove();
      let datPay = item.DatePay == null ? 'Sin fecha de pago' : this.$fun.formatDateView(item.DatePay);
      let datAproval = item.DateApproval == null ? 'Sin fecha de aprobación' : this.$fun.formatDateView(item.DateApproval);
      let datDocument = item.DocumentDate == null ? 'Sin fecha de documento' : this.$fun.formatDateView(item.DocumentDate);
      const diagramData = [
        { label: "Fecha de Aprobación", value: datAproval },
        { label: "Fecha de Documento", value: datDocument },
        { label: "Fecha de Pago", value: datPay },
        { label: "Estado de Pago", value: item.StatusPay },
      ];
      const width = 800; const height = 220;
      const margin = { top: 45, right: 20, bottom: 20, left: 20 };
      this.$nextTick(() => {
        this.showDialogDiagram = true;
        setTimeout(() => {
          const svg = d3.select("#diagramContainer").append("svg").attr("width", width).attr("height", height).append("g").attr("transform", `translate(${margin.left},${margin.top})`);
          svg.append("text").attr("x", width / 2 - margin.left).attr("y", -20).attr("text-anchor", "middle").attr("font-size", "20px").attr("font-weight", "bold").attr("fill", "#333").text("Estado de Pago de Factura");
          const rectWidth = 150; const xScale = d3.scaleBand().domain(diagramData.map((d, i) => i)).range([0, width - margin.left - margin.right]).padding(0.1);
          svg.selectAll("rect.title").data(diagramData).enter().append("rect").attr("x", (d, i) => xScale(i)).attr("y", 10).attr("width", rectWidth).attr("height", 30).attr("rx", 15).attr("ry", 15).attr("fill", "#04abc5");
          svg.selectAll("text.title").data(diagramData).enter().append("text").attr("x", (d, i) => xScale(i) + rectWidth / 2).attr("y", 25).attr("dy", ".35em").attr("text-anchor", "middle").attr("fill", "white").text(d => d.label);
          svg.selectAll("rect.value").data(diagramData).enter().append("rect").attr("x", (d, i) => xScale(i)).attr("y", 60).attr("width", rectWidth).attr("height", 50).attr("rx", 15).attr("ry", 15).attr("fill", "#eafa92");
          svg.selectAll("text.value").data(diagramData).enter().append("text").attr("x", (d, i) => xScale(i) + rectWidth / 2).attr("y", 90).attr("dy", ".35em").attr("text-anchor", "middle").attr("fill", "black").text(d => d.value);
          svg.selectAll("line").data(diagramData.slice(0, -1)).enter().append("line").attr("x1", (d, i) => xScale(i) + rectWidth).attr("y1", 85).attr("x2", (d, i) => xScale(i + 1)).attr("y2", 85).attr("stroke", "#000").attr("stroke-width", 2).attr("marker-end", "url(#arrow)");
          svg.append("defs").append("marker").attr("id", "arrow").attr("viewBox", "0 0 10 10").attr("refX", 5).attr("refY", 5).attr("markerWidth", 4).attr("markerHeight", 4).attr("orient", "auto").append("path").attr("d", "M 0 0 L 10 5 L 0 10 Z").attr("fill", "#000");
          this.showDialogDiagram = true;
        }, 100);
      });
    },
    orderView(item) {
      this.OrdID = item;
      this.dialogOrder = true;
      const order = this.itemsOpoOrderDet[0];
      this.orderDetails = {};
      Object.keys(this.fieldNames).forEach(field => {
        if (order.hasOwnProperty(field)) {
          if (["DateReq", "DocDate", "DateDelivery"].includes(field)) {
            this.orderDetails[field] = this.$fun.formatDateTimeView(order[field]);
          } else { this.orderDetails[field] = order[field]; }
        }
      });
    },
    billView(item) { this.dialogBill = true; },
    getFieldName(field) { return this.fieldNames[field] || field; },
    click(e, { item }) {
      if (item.OrdID != null) { this.hasOrdID = item.OrdID; this.dialogApproval = true; this.DocEntry = item.OrdID; }
      else { this.hasOrdID = null; this.dialogApproval = true; this.DocEntry = item.ReqID; }
    },
    rowSelected(event) {
      this.item = event;
      if (event != null && event.length > 0) {
        if (event[0].ReqID != null) this.numberRequirement = event[0].ReqDocumentNumber;
        _sRequirementDetail.detail({ ReqID: event[0].ReqID }, this.$fun.getUserID()).then((r) => {
          this.itemsDetail = r.data;
          this.numberOrder = ''; this.numberOrderOpo = 0; this.NumBill = '';
          this.itemsOrderDetail = []; this.itemsOpoOrderFirst = []; this.itemsBillFirst = [];
          this.selectedReqItem = null;
        });
      }
    },
    formatMoney(value, DocCur) {
      if (value === null || value === undefined || value === '') return '0.000';
      return new Intl.NumberFormat(DocCur == 'S/' ? 'es-PE' : 'en-US', {
        style: 'currency', currency: DocCur == 'S/' ? 'PEN' : 'USD', minimumFractionDigits: 2, maximumFractionDigits: 2
      }).format(value).replace(/,/g, ', ');
    }
  }
}
</script>

<style scoped>
/* ─── Root ─────────────────────────────────────── */
.rfc-root {
  min-height: 100vh;
  font-family: 'Segoe UI', system-ui, sans-serif;
}

/* ─── Left Panel ────────────────────────────────── */
.panel-card {
  background: white;
  border-radius: 16px;
  box-shadow: 0 2px 16px rgba(4, 171, 197, 0.10);
  overflow: hidden;
}

.panel-header {
  background: linear-gradient(135deg, #04abc5 0%, #027a8f 100%);
  color: white;
  font-weight: 700;
  font-size: 0.85rem;
  letter-spacing: 0.04em;
  text-transform: uppercase;
  padding: 12px 16px;
  display: flex;
  align-items: center;
}

.panel-filters {
  border-bottom: 1px solid #e8f4f7;
  background: #f7fcfd;
}

/* ─── Empty State ───────────────────────────────── */
.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 64px 24px;
  text-align: center;
}

.empty-title {
  font-size: 1.15rem;
  font-weight: 700;
  color: #5a7a8a;
  margin-top: 16px;
}

.empty-sub {
  font-size: 0.85rem;
  color: #94aab8;
  margin-top: 4px;
}

/* ─── Flow Banner ───────────────────────────────── */
.flow-banner {
  background: linear-gradient(135deg, #04abc5 0%, #027a8f 100%);
  border-radius: 16px;
  padding: 2px;
  box-shadow: 0 4px 20px rgba(4, 171, 197, 0.25);
}

.flow-banner-inner {
  background: linear-gradient(135deg, #04abc5 0%, #037f97 100%);
  border-radius: 14px;
  padding: 16px 20px;
  display: flex;
  align-items: center;
  gap: 16px;
  flex-wrap: wrap;
}

.flow-banner-icon {
  width: 52px;
  height: 52px;
  background: rgba(255, 255, 255, 0.18);
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.flow-banner-label {
  font-size: 0.72rem;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  color: rgba(255, 255, 255, 0.75);
  font-weight: 600;
}

.flow-banner-number {
  font-size: 1.4rem;
  font-weight: 800;
  color: white;
  letter-spacing: -0.01em;
}

.flow-stage-pills {
  display: flex;
  align-items: center;
  gap: 6px;
  flex-wrap: wrap;
}

.stage-pill {
  background: rgba(255, 255, 255, 0.15);
  border: 1.5px solid rgba(255, 255, 255, 0.25);
  border-radius: 20px;
  padding: 4px 12px;
  font-size: 0.72rem;
  font-weight: 600;
  color: rgba(255, 255, 255, 0.65);
  display: flex;
  align-items: center;
  gap: 4px;
  transition: all 0.2s;
}

.stage-pill.active {
  background: rgba(255, 255, 255, 0.28);
  border-color: rgba(255, 255, 255, 0.7);
  color: white;
}

.stage-arrow {
  font-size: 1.1rem;
  color: rgba(255, 255, 255, 0.45);
  font-weight: 300;
}

/* ─── Flow Connector ────────────────────────────── */
.flow-connector {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0;
  margin: 4px 0;
}

.connector-line {
  width: 2px;
  height: 14px;
  background: linear-gradient(to bottom, #04abc5, #b0e0ea);
}

.connector-dot {
  width: 26px;
  height: 26px;
  background: linear-gradient(135deg, #04abc5, #027a8f);
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  box-shadow: 0 2px 8px rgba(4, 171, 197, 0.4);
}

/* ─── Flow Stage ────────────────────────────────── */
.flow-stage {
  background: white;
  border-radius: 16px;
  box-shadow: 0 2px 16px rgba(0, 0, 0, 0.07);
  overflow: hidden;
  margin-bottom: 4px;
  border: 1.5px solid #e8f4f7;
  animation: slideIn 0.3s ease;
}

@keyframes slideIn {
  from {
    opacity: 0;
    transform: translateY(8px);
  }

  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.stage-header {
  display: flex;
  align-items: center;
  padding: 11px 18px;
  font-size: 0.82rem;
  font-weight: 700;
  letter-spacing: 0.04em;
  text-transform: uppercase;
  color: white;
}

.stage-req {
  background: linear-gradient(90deg, #04abc5 0%, #039bb3 100%);
}

.stage-ord {
  background: linear-gradient(90deg, #1976d2 0%, #1565c0 100%);
}

.stage-opo {
  background: linear-gradient(90deg, #7b1fa2 0%, #6a1698 100%);
}

.stage-bill {
  background: linear-gradient(90deg, #e65100 0%, #bf360c 100%);
}

.stage-number {
  width: 22px;
  height: 22px;
  background: rgba(255, 255, 255, 0.22);
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 0.75rem;
  font-weight: 800;
  margin-right: 10px;
  flex-shrink: 0;
}

.stage-count-chip {
  background: rgba(255, 255, 255, 0.22) !important;
  color: white !important;
  font-weight: 700;
}

.stage-body {
  padding: 12px 14px;
  max-height: 300px;
  overflow-y: auto;
}

.stage-empty {
  text-align: center;
  color: #aaa;
  padding: 20px;
  font-size: 0.82rem;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 6px;
}

/* ─── Requirement Item Cards ────────────────────── */
.req-item-card {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 10px 12px;
  border-radius: 10px;
  border: 1.5px solid #eaf4f7;
  margin-bottom: 6px;
  cursor: pointer;
  transition: all 0.18s ease;
  background: #fafeff;
}

.req-item-card:hover {
  border-color: #04abc5;
  box-shadow: 0 2px 12px rgba(4, 171, 197, 0.15);
  background: #f0fbfd;
}

.req-item-card.req-item-selected {
  border-color: #04abc5;
  background: #e7f9fc;
  box-shadow: 0 0 0 2px rgba(4, 171, 197, 0.2);
}

.req-item-left {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 6px;
  min-width: 36px;
}

.req-item-id {
  font-size: 0.7rem;
  color: #94aab8;
  font-weight: 600;
}

.req-item-status-dot {
  width: 10px;
  height: 10px;
  border-radius: 50%;
  box-shadow: 0 0 0 3px rgba(0, 0, 0, 0.06);
}

.req-item-body {
  flex: 1;
  min-width: 0;
}

.req-item-desc {
  font-size: 0.87rem;
  font-weight: 600;
  color: #1e3a46;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.req-item-meta {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
  margin-top: 3px;
}

.meta-tag {
  font-size: 0.7rem;
  color: #7a9aaa;
  display: flex;
  align-items: center;
  gap: 3px;
}

.req-item-right {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 4px;
  flex-shrink: 0;
}

.req-item-qty {
  font-size: 0.95rem;
  font-weight: 700;
  color: #04abc5;
}

.req-item-qty small {
  font-size: 0.68rem;
  color: #94aab8;
  font-weight: 400;
}

.req-item-actions {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 3px;
}

.status-btn {
  font-size: 0.68rem !important;
  letter-spacing: 0.02em;
}

.status-chip {
  font-size: 0.68rem !important;
}

.sap-badge {
  font-size: 0.65rem;
  color: #7a9aaa;
  background: #f0f6f8;
  border-radius: 4px;
  padding: 1px 5px;
  display: flex;
  align-items: center;
  gap: 2px;
}

/* ─── Order Info Cards ──────────────────────────── */
.order-grid {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.order-card {
  background: #fafeff;
  border: 1.5px solid #e4f4f8;
  border-radius: 10px;
  padding: 12px 16px;
}

.order-card-row {
  display: flex;
  flex-wrap: wrap;
  gap: 16px;
}

.order-card-field {
  min-width: 120px;
}

.ocf-label {
  font-size: 0.66rem;
  text-transform: uppercase;
  letter-spacing: 0.06em;
  color: #94aab8;
  font-weight: 600;
  margin-bottom: 2px;
}

.ocf-value {
  font-size: 0.85rem;
  font-weight: 600;
  color: #1e3a46;
}

.ocf-value.primary-val {
  color: #04abc5;
  font-size: 1rem;
}

/* ─── Dialog Styles (kept from original) ───────── */
.table-bordered tr:nth-child(even) {
  background-color: #f9f9f9;
}

.table-bordered td {
  font-weight: normal;
}

.table-bordered th {
  font-weight: bold;
  background-color: #f9f9f9;
}

.table-bordered thead th {
  background-color: #04abc5 !important;
  font-weight: bold !important;
  color: white !important;
}

.modern-header {
  background: linear-gradient(135deg, #04abc5 0%, #027a8f 100%);
  padding: 8px;
  color: white;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
}

.header-icon {
  background: rgba(255, 255, 255, 0.2);
  padding: 8px;
  border-radius: 12px;
  backdrop-filter: blur(10px);
}

.header-content {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.header-left {
  width: 100%;
  display: flex;
  gap: 8px;
  align-items: center;
  flex: 1 1 0%;
}

/* ─── Row Highlight (matching selected req item) ── */
.row-highlight {
  background: linear-gradient(90deg, #fffbe6 0%, #fff9d6 100%) !important;
  border-left: 4px solid #f4c711 !important;
  position: relative;
}

.row-highlight td:first-child::before {
  content: '★';
  color: #f4c711;
  font-size: 0.75rem;
  margin-right: 4px;
  vertical-align: middle;
}

.row-highlight td {
  font-weight: 600 !important;
  color: #5a3e00 !important;
}

.header-title,
.header-text {
  flex: 1;
}
</style>