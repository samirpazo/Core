<template>
	<div>
		<v-card class="rounded-xl elevation-2 overflow-hidden border-light mb-4">
			<!-- ── Cabecera Seccional ── -->
			<!-- ── Cabecera Premium Optimizada ── -->
			<!-- <div class="header-premium-dark py-5 px-6 d-flex align-center flex-wrap">
				<div class="d-flex align-center">
					<div class="icon-box mr-4 elevation-3">
						<v-icon color="white">mdi-calculator-variant</v-icon>
					</div>
					<div>
						<h2 class="text-h5 font-weight-black white--text mb-0 tracking-tight">Cálculo de Pagos</h2>
						<p class="caption white--text text--lighten-3 mb-0 opacity-80">
							Procesamiento de registros para liquidación semanal de transporte
						</p>
					</div>
				</div>

				<v-spacer></v-spacer>

				<div class="d-flex align-center flex-wrap gap-2">
					<v-btn color="primary" light dark depressed
						class="font-weight-black px-5 mr-1 rounded-lg action-btn" @click="calculatePayment()"
						:disabled="selected.length === 0">
						<v-icon left size="18">mdi-calculator</v-icon> Calcular Pagos
					</v-btn>

					<div class="search-box-static rounded-lg px-3 py-0 d-flex align-center mr-3"
						style="max-width: 180px;">
						<v-icon small color="white" class="mr-2 opacity-60">mdi-magnify</v-icon>
						<v-text-field v-model="filter.Search" placeholder="Filtrar placa..." hide-details dense flat
							solo background-color="transparent" dark class="body-2 header-search-field"
							@keyup.enter="refreshGrid()"></v-text-field>
					</div>
				</div>
			</div> -->

			<div class="pa-0 bg-slate-50">
				<s-crud ref="gridTransportPayment" :filter="filter" :config="config" addNoFunction search-input
					title="Programación" @rowSelected="rowSelected($event)" no-full height="55vh" :single-row="false"
					:groupBy="'Plate'" :rowDefault="false" click-row-no-select show-count
					class="modern-grid-light rounded-lg no-border-radius-top">

					<template v-slot:options>
						<v-tooltip bottom>
							<template v-slot:activator="{ on }">
								<v-btn text small v-on="on" @click="calculatePayment()"
									:disabled="selected.length === 0">
									<v-icon style="font-size:18px;">mdi-calculator-variant</v-icon>
								</v-btn>
							</template>
							<span>Calcular Pagos Transportistas</span>
						</v-tooltip>
					</template>

					<template v-slot:filter>
						<div class="px-4 pb-3">
							<v-row dense class="align-center">
								<v-col lg="2" md="3" cols="6">
									<s-date label="Fecha Inicio" v-model="filter.cDateInitial" outlined dense
										hide-details />
								</v-col>
								<v-col lg="2" md="3" cols="6">
									<s-date label="Fecha Fin" v-model="filter.cDateFin" outlined dense hide-details />
								</v-col>

								<v-col lg="2" md="4" cols="12">
									<s-select label="Año" :items="years" outlined hide-details dense
										v-model="filter.PymYear"></s-select>
								</v-col>
								<v-col lg="2" md="4" cols="12">
									<s-periods label="Periodo Semana" v-model="PymWeek" :year="filter.PymYear" :type="1"
										return-object @input="changeWeek"></s-periods>
								</v-col>

								<v-col lg="2" md="3" cols="6">
									<s-select-definition label="Localidad" :def="1253"
										v-model="filter.TypeZonLocationID" outlined dense clearable
										hide-details></s-select-definition>
								</v-col>
								<v-col lg="2" md="3" cols="6">
									<s-select-generic label="Zona" itemtext="ZonName" itemvalue="ZonID" id="ZonName"
										full autocomplete outlined dense clearable no-default :config="configZon"
										v-model="filter.ZonID" hide-details />
								</v-col>
								<v-col lg="2" md="3" cols="6">
									<s-select-definition label="Cultivo" :def="1173" v-model="filter.TypeCultive"
										clearable />
								</v-col>
								<v-col lg="2" md="3" cols="6">
									<s-select-definition label="Destino" :def="1175" v-model="filter.TypeDestination"
										clearable />
								</v-col>
							</v-row>
						</div>
					</template>


					<!-- Selección Condicional -->
					<template v-slot:item.data-table-select="{ item, isSelected, select }">
						<div v-if="!item.PymID || item.PymID == 0" class="d-flex justify-center">
							<v-simple-checkbox :value="isSelected" color="primary" @input="select($event)">
							</v-simple-checkbox>
						</div>
						<div v-else class="d-flex justify-center flex-column align-center p-1">
							<v-icon x-small color="dark">mdi-list-status</v-icon>
						</div>
					</template>

					<!-- Formato de Placa -->
					<template v-slot:item.Plate="{ item }">
						<v-chip label small color="blue-grey lighten-5"
							class="blue-grey--text text--darken-3 font-weight-black">
							<v-icon left x-small>mdi-car-side</v-icon>
							{{ item.Plate }}
						</v-chip>
					</template>


					<!-- Formato de Marca -->
					<template v-slot:item.TypeVehicleBrand="{ item }">
						<v-chip class="px-2" x-small label
							:color="item.TypeVehicleBrand == 1 ? 'indigo lighten-5' : item.TypeVehicleBrand == 2 ? 'teal lighten-5' : 'purple lighten-5'"
							:class="item.TypeVehicleBrand == 1 ? 'indigo--text' : item.TypeVehicleBrand == 2 ? 'teal--text' : 'purple--text'">
							{{ item.TypeVehicleBrandName }}
						</v-chip>
					</template>

					<!-- Jabas con estilo -->
					<template v-slot:item.ActualCrates="{ item }">
						<v-chip x-small color="grey lighten-4" class="font-weight-black">
							{{ item.ActualCrates || 0 }}
						</v-chip>
					</template>

					<!-- <template v-slot:item.Zone="{ item }">
						{{ item.Locality }} <br>
						{{ item.Zone }}
					</template> -->
				</s-crud>
			</div>
		</v-card>

		<AlertSunshine :dialog="loadingCalculate" :text="textLoading" />

		<!-- ══════════════════════════════════════════════════════════
			 MODAL: RESUMEN Y CONFIGURACIÓN DE PRECIOS
		══════════════════════════════════════════════════════════ -->
		<v-dialog v-model="dialogCalculate" persistent max-width="1600" scrollable>
			<v-card class="rounded-xl" elevation="0">
				<!-- ── Header ── -->
				<v-card-title class="payment-modal-header pa-0">
					<div class="header-content px-6 py-4">
						<div class="d-flex align-center">
							<v-icon color="white" size="28" class="mr-3">mdi-calculator-variant</v-icon>
							<div>
								<div class="modal-title">Cálculo de Pago de Transporte</div>
								<div class="modal-subtitle">
									{{ groupedItems.length }} grupo(s) · {{ selected.length }} registro(s)
								</div>
							</div>
						</div>
						<v-btn icon dark @click="closeDialog()">
							<v-icon>mdi-close</v-icon>
						</v-btn>
					</div>
				</v-card-title>

				<!-- ── Barra de Filtro ── -->
				<div class="px-4 py-2 d-flex align-center"
					style="gap:12px; background:#f8fafc; border-bottom:1px solid #e2e8f0;">
					<v-icon color="grey darken-1" size="18">mdi-magnify</v-icon>
					<v-text-field v-model="filterGroup" placeholder="Filtrar por localidad, zona o placa..." dense
						hide-details clearable outlined style="max-width:380px;" class="caption" />
					<!-- <span v-if="filterGroup" class="caption grey--text">
						{{ filteredGroups.length }} de {{ groupedItems.length }} grupo(s)
					</span> -->
				</div>

				<!-- ── Cuerpo: Tabla Unificada de Detalles ── -->
				<v-card-text class="modal-body pa-0 pt-2">
					<div class="col-12 py-0">
						<v-card class="record-card rounded-xl mb-4" outlined elevation="1">
							<v-card-text class="pa-0">
								<div class="detail-table-clean">
									<v-simple-table dense fixed-header height="60vh">
										<thead>
											<tr>
												<th class="caption font-weight-bold">TIPO</th>
												<th class="caption font-weight-bold">FECHA</th>
												<th class="caption font-weight-bold">CULTIVO</th>
												<th class="caption font-weight-bold">DESTINO</th>
												<th class="caption font-weight-bold">PLACA</th>
												<th class="caption font-weight-bold">VEHÍCULO</th>
												<th class="caption font-weight-bold text-center"
													style="max-width: 120px;">
													CAPACIDAD</th>
												<th class="caption font-weight-bold text-center"
													style="min-width: 150px;">
													LOCALIDAD</th>
												<th class="caption font-weight-bold text-center"
													style="min-width: 150px;">ZONA
												</th>
												<th class="caption font-weight-bold text-center">KM</th>
												<th class="caption font-weight-bold text-center">CONT. DIST.</th>
												<th class="caption font-weight-bold text-center"
													style="min-width: 110px;">GUÍA
												</th>
												<th class="caption font-weight-bold text-center">J. PROG</th>
												<th class="caption font-weight-bold text-center">J. REAL</th>
												<th class="caption font-weight-bold text-center">RANGO COSTO</th>
												<th class="caption font-weight-bold text-center purple--text">
													VUELT. TRASB.</th>
												<th class="caption font-weight-bold text-center"
													style="max-width: 90px;">
													J. EXTRA</th>
												<!-- <th class="caption font-weight-bold text-center"
													style="max-width: 90px;">FRUTA
												</th>
												<th class="caption font-weight-bold text-center"
													style="max-width: 90px;">
													MATERIAL</th> -->
												<!-- <th class="caption font-weight-bold text-center purple--text"
													style="max-width: 110px;">TRASBORDO</th> -->
												<th class="caption font-weight-bold text-center">COSTO</th>
												<th class="caption font-weight-bold text-center"
													style="max-width: 90px;">S/.
													EXTRA</th>
												<th class="caption font-weight-bold text-center">TOTAL</th>
											</tr>
										</thead>
										<tbody>
											<!-- <template v-for="(group, gIdx) in filteredGroups"> -->
											<!-- Controles del grupo integrados en la tabla -->
											<!-- <tr class="grey lighten-4">
													<td colspan="23" class="px-4 py-2"
														style="border-bottom: 2px solid #e2e8f0; border-top: 2px solid #cbd5e1; box-shadow: inset 0 2px 4px 0 rgba(0,0,0,0.02);">
														<div class="d-flex align-center flex-wrap" style="gap: 16px;">
															<div class="d-flex align-center flex-grow-1"
																style="gap: 10px;">
																<div style="width: 95px;" v-if="group.hasFruit">
																	<v-text-field v-model.number="group._priceFruta"
																		prefix="S/" label="P. Fruta" dense hide-details
																		outlined class="custom-input-dense bg-white"
																		type="number"></v-text-field>
																</div>
																<div style="width: 95px;" v-if="group.hasMaterials">
																	<v-text-field v-model.number="group._priceMaterial"
																		prefix="S/" label="P. Mat" dense hide-details
																		outlined class="custom-input-dense bg-white"
																		type="number"></v-text-field>
																</div>
																<div style="width: 95px;" v-if="group.hasFruit">
																	<v-text-field v-model.number="group._priceAditional"
																		prefix="S/" label="P. Adic." dense hide-details
																		outlined class="custom-input-dense bg-white"
																		type="number"></v-text-field>
																</div>
																<div style="width: 95px;"
																	v-if="group.Transshipments && group.Transshipments.length > 0">
																	<v-text-field
																		v-model.number="group._priceTransshipment"
																		prefix="S/" label="P. Trasb." dense hide-details
																		outlined class="custom-input-dense bg-white"
																		type="number"></v-text-field>
																</div>
																<div style="width: 65px;">
																	<v-text-field v-model.number="group._rounds"
																		label="Vueltas" dense hide-details outlined
																		class="custom-input-dense bg-white"
																		type="number"></v-text-field>
																</div>
															</div>
														</div>
													</td>
												</tr> -->

											<!-- FRUTA Y MATERIAL -->
											<tr v-for="(group, gIdx) in filteredGroups" :key="group.key">
												<td style="max-width: 110px;">
													<v-chip x-small label :color="`${group.Color} lighten-5`"
														:class="`${group.Color}--text text--darken-3`"
														class="font-weight-black border text-uppercase pa-2">
														{{ group.TypeTransportName }}
													</v-chip>
												</td>
												<td class="caption font-weight-bold text-no-wrap">{{
													$fun.formatDateView(group.ScheduleDate) }}</td>
												<td class="caption font-weight-black">{{ group.Crop }}</td>
												<td class="caption">{{ group.Destination }}</td>
												<td class="caption font-weight-black">{{ group.Plate }}</td>
												<td class="caption white-space: nowrap;">
													{{ group.TypeVehicleBrandName }}

													<v-chip
														v-if="!getVehicleBrandLocation(group._selectedLocaleID, group.TypeTransport).includes(group.TypeVehicleBrand)"
														x-small label class="font-weight-black white--text border px-1"
														color="red">
														VEHÍCULO NO CONFIGURADO
													</v-chip>
												</td>
												<td class="caption text-center" style="white-space: nowrap;">{{
													group.CapacityMin }}-{{ group.CapacityMax }}</td>
												<td class="caption text-center pa-1">
													<s-select-definition :def="1253" :value="group._selectedLocaleID"
														@input="onLocaleManualChange($event, group)"
														placeholder="Localidad Pago" label=" " dense class="caption"
														hide-details></s-select-definition>

													<v-chip x-small label color="grey lighten-3"
														class="font-weight-black border px-1 mt-1">
														{{ group.Locality }}
													</v-chip>
												</td>
												<td class="caption text-center pa-1">
													<s-select :items="group._zonesGroup" autocomplete
														item-text="ZonName" item-value="ZonID" label=" "
														:value="group._selectedZonID" return-object
														@change="onZoneManualChange($event, group)"
														placeholder="Zona Pago" dense class="caption" hide-details />

													<v-chip x-small label color="grey lighten-3"
														class="font-weight-black border px-1 mt-1">
														{{ group.Zone }}
													</v-chip>
												</td>
												<td class="caption text-center font-weight-bold green--text">
													{{ group.ZoneKM || 0 }}</td>
												<td class="caption text-center font-weight-bold grey--text">{{
													group.DistanceCounter || 0 }}</td>
												<td class="caption text-center">{{ group.ReferralGuide }}</td>
												<td class="caption text-center">{{ group.totalCrateQuantity || 0 }}</td>

												<!-- 14. J. REAL -->
												<td
													class="caption text-center font-weight-black teal--text text--darken-3">
													{{ group.totalActualCrates || 0 }}
												</td>
												<td class="caption text-center font-weight-bold success--text">
													{{ group.CostRange || 0 }}</td>
												<!-- 15. V. TRASBORDO (Rowspan por grupo) -->
												<td class="caption text-center font-weight-black purple--text">
													{{ (group.Transshipments ? group.Transshipments.length : 0) ||
														0 }}
												</td>

												<!-- 16. J. EXTRA -->
												<td class="caption text-center font-weight-bold" :class="{
													'red--text': group.totalExtraCrates > 0,
													'grey--text': group.totalExtraCrates == 0
												}">
													{{ (group.totalExtraCrates || 0).toFixed(0) }}
												</td>
												<!-- 18. FRUTA -->
												<!-- <td
														class="caption text-center font-weight-black teal--text text--darken-4 yellow lighten-5">
														{{ formatoMonedaPE(subtotalFruta(group)) }}
													</td> -->
												<!-- 19. MATERIAL -->
												<!-- <td
														class="caption text-center font-weight-black teal--text text--darken-4 teal lighten-5">
														{{ formatoMonedaPE(subtotalMaterial(group)) }}
													</td> -->

												<!-- 20. TRASBORDO (Rowspan por grupo) -->
												<!-- <td
													class="caption text-center font-weight-black purple--text purple lighten-5">
													{{ formatoMonedaPE(subtotalTransshipment(group)) }}
												</td> -->
												<!-- 21. TOTAL Grupo (Rowspan en la primera fila) -->
												<td class="caption text-center font-weight-black blue--text blue lighten-5"
													style="border-left: 1px solid #e2e8f0; vertical-align: middle;min-width: 100px;">
													{{ formatoMonedaPE(getCostoItem(group)) }}
												</td>
												<!-- 17. S/. EXTRA -->
												<td style="min-width: 90px;"
													class="caption text-center font-weight-bold"
													:class="group.totalExtraCrates > 0 ? 'blue--text' : ''">
													{{ formatoMonedaPE(group.totalExtraCrates * group._priceAditional)
													}}
												</td>
												<td class="caption text-center font-weight-black success--text success lighten-5"
													style="border-left: 1px solid #e2e8f0; vertical-align: middle;min-width: 100px;">
													{{ formatoMonedaPE(getCostoItem(group, true)) }}
												</td>
											</tr>
											<!-- </template> -->
										</tbody>
									</v-simple-table>
								</div>
							</v-card-text>
						</v-card>
					</div>
				</v-card-text>

				<v-divider></v-divider>

				<!-- ── Acciones ── -->
				<v-card-actions class="pa-2 px-4 payment-modal-actions">
					<v-row no-gutters align="center" class="fill-width">
						<v-col cols="12" md="auto" class="mb-2 mb-md-0">
							<div class="summary-bar-compact">
								<div class="d-flex flex-wrap align-center gap-4">
									<div class="summary-item">
										<div class="summary-label">GRUPOS</div>
										<div class="summary-value primary--text">
											{{ filteredGroups.length }}
											<span class="summary-label">de {{ groupedItems.length }} grupo(s)</span>
										</div>
									</div>
									<v-divider vertical class="mx-3 d-none d-sm-flex" style="height:24px"></v-divider>
									<div class="summary-item">
										<div class="summary-label">J. REAL</div>
										<div class="summary-value indigo--text">{{ totalActualCrates }}</div>
									</div>
									<v-divider vertical class="mx-3 d-none d-sm-flex" style="height:24px"></v-divider>
									<div class="summary-item">
										<div class="summary-label">TOTAL (S/.)</div>
										<div class="summary-value green--text font-weight-black">
											{{ formatoMonedaPE(totalPrice) }}
										</div>
									</div>
								</div>
							</div>
						</v-col>
						<v-spacer class="d-none d-md-flex"></v-spacer>
						<v-col cols="12" md="auto" class="text-right">
							<v-btn color="error" @click="closeDialog()" class="mr-2 rounded-lg white--text">
								<v-icon left>mdi-close</v-icon> Cancelar
							</v-btn>
							<v-btn color="primary" depressed :loading="saving" @click="confirmSave()"
								class="rounded-lg">
								<v-icon left>mdi-content-save</v-icon> Guardar Pago
							</v-btn>
						</v-col>
					</v-row>
				</v-card-actions>
			</v-card>
		</v-dialog>
	</div>
</template>

<script>
import _sTransportPaymentService from "../../../services/Technicalassistance/TransportPaymentService";
import _sReceptionTransfer from "../../../services/Technicalassistance/ReceptionTransferService";
import SSelectTransport from "@/components/HarvestSchedule/SSelectTransport";
import SSelectVariety from "@/components/HarvestSchedule/SSelectVariety.vue";
import _sTransportPriceService from "@/services/Technicalassistance/TransportPriceService";
import _sTasGroupZonService from "../../../services/Technicalassistance/TasGroupZonService";
import _sTransportPaymentRecordService from "../../../services/Technicalassistance/TransportPaymentRecordService";
import SPeriods from "../../../components/Utils/SPeriods.vue";
import _sReferral from "@/services/Logistics/LgsReferralGuideService.js";


export default {
	components: { SSelectVariety, SSelectTransport, SPeriods },
	data: () => ({
		filter: {
			PymWeek: null,
			PymYear: null,
			cDateInitial: null,
			cDateFin: null,
			TypeZonLocationID: null,
			ZonID: null,
			TypeCultive: null,
			TypeDestination: null,
			Search: '',
		},
		PymWeek: null,
		week: [],
		itemsWeek: [],
		selected: [],
		allItemsPagination: [],
		allTransportPrices: [],
		pricesByLocality: [],
		ZonesGroup: [],
		dialogCalculate: false,
		loadingCalculate: false,
		textLoading: "Calculando...",
		groupedItems: [],
		filterGroup: '',
		saving: false,
		config: {
			service: _sTransportPaymentService,
			model: {
				ScheduleDetailID: "ID",
				ScheduleDate: "date",
			},
			headers: [
				// { text: "ID Recep.", value: "ScheduleDetailID" },
				// { text: "Nro. Programación Cosecha", value: "HarvestScheduleNumber" },
				{ text: "Fecha", value: "ScheduleDate" },
				{ text: "Semana", value: "NumberWeek", align: "center" },
				{ text: "RUC", value: "RUC" },
				{ text: "Razón Social", value: "BusinessName", width: 150 },
				{ text: "Tipo Servicio", value: "ServiceType" },
				{ text: "Procedencia", value: "Origin", width: 100 },
				{ text: "Empacadora", value: "Packer" },
				{ text: "Certificaciones", value: "Certifications" },
				{ text: "Cultivo", value: "Crop" },
				{ text: "Tipo Cultivo", value: "CropType" },
				{ text: "Variedad", value: "Variety" },
				{ text: "Localidad", value: "Locality" },
				{ text: "Zona", value: "Zone" },
				{ text: "Planta Procesadora", value: "ProcessingPlant" },
				{ text: "Destino", value: "Destination" },
				{ text: "Jabas Programadas", value: "CrateQuantity", align: "center" },
				{ text: "Jabas Reales", value: "ActualCrates", align: "center" },
				// { text: "Cosechadores", value: "Harvesters", align: "center" },
				{ text: "Placa", value: "Plate" },
				{ text: "Tipo Vehiculo", value: "TypeVehicleBrand" },
				{ text: "Guía Cosecha", value: "HarvestGuide", width: 120 },
				{ text: "Guía Remisión", value: "ReferralGuide", width: 120 },
				{ text: "Estado", value: "Status" },
				{ text: "Cultivo", value: "Crop" },
				{ text: "Capacidad", value: "Capacity" },
				// { text: "Lote Producción", value: "ProductionLot" },
				{ text: "Kg/Jaba", value: "KgPerCrate" },
				{ text: "Observaciones", value: "Observations" },
				{ text: "Placa Materiales", value: "MaterialsPlate" },
				{ text: "Guía Transportista", value: "CarrierGuide" },
				{ text: "Guía Materiales", value: "MaterialsGuide", width: 120 },
				{ text: "ID Detalle Programación", value: "ScheduleDetailID" },
				// { text: "Peso Bruto", value: "GrossWeight" },
				// { text: "Peso Neto", value: "NetWeight" },
				// { text: "Peso Guía", value: "GuideWeight" },
				// { text: "Intake (Kg.)", value: "IntakeKg" },
				// { text: "Total Kg. Pagados", value: "TotalPaidKg" },
			],
		}
	}),
	computed: {
		totalCrates() {
			return this.groupedItems.reduce((acc, g) => acc + (g.totalCrateQuantity || 0), 0);
		},
		totalActualCrates() {
			const q = (this.filterGroup || '').trim().toLowerCase();
			if (!q) {
				return this.groupedItems.filter(g => ![3, 4].includes(g.TypeTransport)).reduce((acc, g) => acc + (g.totalActualCrates || 0), 0);
			}
			return this.filteredGroups.filter(g => ![3, 4].includes(g.TypeTransport)).reduce((acc, g) => acc + (g.totalActualCrates || 0), 0);
		},
		totalPrice() {
			const q = (this.filterGroup || '').trim().toLowerCase();
			if (!q) {
				return this.groupedItems.reduce((acc, g) => acc + this.getCostoItem(g, true), 0);
			}
			return this.filteredGroups.reduce((acc, g) => acc + this.getCostoItem(g, true), 0);
		},
		filteredGroups() {
			const q = (this.filterGroup || '').trim().toLowerCase();
			if (!q) return this.groupedItems;
			return this.groupedItems.filter(g => {
				const locality = (g.Locality || '').toLowerCase();
				const zone = (g._selectedZonName || g.Zone || '').toLowerCase();
				const plate = (g.Plate || '').toLowerCase();
				return locality.includes(q) || zone.includes(q) || plate.includes(q);
			});
		},
	},
	methods: {
		rowSelected(items) {
			const onlyPayable = items.filter(x => !x.PymID || x.PymID === 0);
			this.selected = [...onlyPayable];

			// Sincronizar con el grid interno para que no se "pinten" los registros con Pago (PymID != null)
			if (items.length !== onlyPayable.length && this.$refs.gridTransportPayment) {
				this.$refs.gridTransportPayment.selected = [...onlyPayable];
			}
		},
		async calculatePayment() {
			if (this.selected.length == 0) {
				this.$fun.alert("No existen registros seleccionados", "warning");
				return;
			}
			this.textLoading = "Calculando..."
			this.loadingCalculate = true;
			try {
				const zonesCache = {};
				const uniqueLocales = [...new Set(this.selected.map(g => g.TypeZonLocationID).filter(Boolean))].map(Number);

				await Promise.all(uniqueLocales.map(async (locId) => {
					const parameters = { TypeZon: locId };
					try {
						const response = await _sTasGroupZonService.GetZonesByGroup(parameters, this.$fun.getUserID());
						zonesCache[locId] = response.status == 200 ? response.data : [];
					} catch (e) {
						zonesCache[locId] = [];
					}
				}));

				const HvsIDs = [...this.selected.map(x => Number(x.HarvestScheduleNumber)), 6462]; //6462
				const paramsPage = {
					filter: { HvsIDs: HvsIDs.join(",") },
					draw: 1, start: 0, length: -1,
					order: [{ dir: "asc", column: "" }],
					searchText: "",
				}

				// Pendiente refactorizar trasbordos por placa del vehiculo en backend
				const resultTrsbd = await _sReceptionTransfer.pagination(paramsPage, this.$fun.getUserID());
				const transshipments = resultTrsbd.status == 200 ? resultTrsbd.data?.data : [];
				// console.log({ transshipments })

				await this.getPaginationAsList();

				const plateToIDMap = {};
				this.allItemsPagination.forEach(x => {
					if (x.Plate && x.PlateID) plateToIDMap[x.Plate] = x.PlateID;
				});

				const map = {};
				const getGroup = (item, plateID, plateStr, TypeVehicleBrand, TypeVehicleBrandName, capacityMin, capacityMax, transshipments, typeTransport, typeTransportName, color = 'brown') => {
					const dateStr = this.$fun.formatDateView(item.ScheduleDate);
					const key = `${dateStr}_${plateID}_${item.ZoneID || ''}_${item.TypeZonLocationID || ''}_${typeTransport || ''}`;
					if (!map[key]) {
						map[key] = {
							key, Plate: plateStr, PlateID: plateID, MaterialsPlate: item.MaterialsPlate,
							ScheduleDate: item.ScheduleDate, HarvestScheduleNumber: item.HarvestScheduleNumber,
							ScheduleDetailID: item.ScheduleDetailID, NumberWeek: item.NumberWeek,
							TypeVehicleBrand: TypeVehicleBrand,
							TypeVehicleBrandName: TypeVehicleBrandName,
							CapacityMin: capacityMin, CapacityMax: capacityMax,
							BusinessName: item.BusinessName, RUC: item.RUC,
							Zone: item.Zone, ZoneID: item.ZoneID,
							Locality: item.Locality, TypeZonLocationID: item.TypeZonLocationID,
							ZoneKM: 0, ZoneDistanceKM: item.ZoneKM,
							totalActualCrates: 0, totalExtraCrates: 0, totalCrateQuantity: 0, TrcJabasHarvestedAditional: 0,
							hasMaterials: false, hasFruit: false,
							Destination: item.Destination, DestinationID: item.DestinationID,
							ReferralGuide: item.ReferralGuide,
							// hasTransshipment: false,
							// hasTransshipment: transshipments.length > 0,
							//  detailsMaterial: [], allDetails: [],
							// _priceFruta: 0, _priceMaterial: 0, _priceTransshipment: 0
							// _noteFruta: '', _noteMaterial: '', _noteTransshipment: '',
							// priceFruta: null, priceMaterial: null,
							_subTotalAmount: 0, _totalAmount: 0, _totalExtraAmount: 0, _price: 0, _priceAditional: 0, price: null,
							_rounds: 1, details: [], _note: '',
							TypeCultive: item.TypeCultive, Crop: item.Crop, Packer: item.Packer,
							DistanceCounter: 0,
							Transshipments: transshipments,
							TypeTransport: typeTransport, TypeTransportName: typeTransportName, Color: color,
							_selectedLocaleID: item.TypeZonLocationID ? Number(item.TypeZonLocationID) : null,
							_selectedZonID: item.ZoneID ? Number(item.ZoneID) : null,
							_selectedZonName: item.Zone,
							_triggerPriceUpdate: false,
							_zonesGroup: zonesCache[item.TypeZonLocationID] || [],
							Empaca: item.Packer,
						};
					}
					return map[key];
				};

				for (const item of this.selected) {
					const DistanceCounterItem = item.ZoneKM > 35 ? 1 : 0;
					// const transfersShipments = [...transshipments];
					const transfersShipments = transshipments.filter(x => this.$fun.formatDateView("2026/02/05") == this.$fun.formatDateView(item.ScheduleDate) && x.VehPlate == item.Plate);

					if (item.Plate) {
						const g = getGroup(item, item.PlateID, item.Plate, item.TypeVehicleBrand, item.TypeVehicleBrandName, item.CapacityMin, item.CapacityMax, [], 1, 'FRUTA', 'success');
						if (!g.details.some(x => x.ScheduleDetailID === item.ScheduleDetailID)) {
							g.details.push({ ...item, DistanceCounterItem });
						}
					}
					if (item.MaterialsPlate) {
						const mID = plateToIDMap[item.MaterialsPlate] || item.MaterialsPlate;
						const g = getGroup(item, mID, item.MaterialsPlate, item.MaterialsPlateBrand, item.MaterialsPlateBrandName, item.MaterialsPlateMin, item.MaterialsPlateMax, [], 2, 'MATERIAL', 'orange');
						if (!g.details.some(x => x.ScheduleDetailID === item.ScheduleDetailID)) {
							g.details.push({ ...item, DistanceCounterItem });
						}
					}

					if (transfersShipments.length > 0) {
						const g = getGroup(item, item.PlateID, item.Plate, item.TypeVehicleBrand, item.TypeVehicleBrandName, item.CapacityMin, item.CapacityMax, transfersShipments, 4, 'TRASBORDO', 'purple');
						if (!g.details.some(x => x.ScheduleDetailID === item.ScheduleDetailID)) {
							g.details.push({ ...item, DistanceCounterItem });
						}
					}
				}

				Object.values(map).forEach(group => {
					const materialsFullSet = this.allItemsPagination.filter(x =>
						x.MaterialsPlate == group.Plate &&
						this.$fun.formatDateView(x.ScheduleDate) == this.$fun.formatDateView(group.ScheduleDate) &&
						(x.ZoneID || '') == (group.ZoneID || '') &&
						(x.TypeZonLocationID || '') == (group.TypeZonLocationID || '')
					);

					materialsFullSet.forEach(em => {
						if (!group.details.some(x => x.ScheduleDetailID === em.ScheduleDetailID)) {
							group.details.push({ ...em });
						}
					});

					if (![3, 4].includes(group.TypeTransport)) {
						group.hasMaterials = Object.values(map).filter(x => x.Plate == group.Plate && x.TypeTransport == 2 && this.$fun.formatDateView(x.ScheduleDate) == this.$fun.formatDateView(group.ScheduleDate)).length > 0;
						group.hasFruit = Object.values(map).filter(x => x.Plate == group.Plate && x.TypeTransport == 1 && this.$fun.formatDateView(x.ScheduleDate) == this.$fun.formatDateView(group.ScheduleDate)).length > 0;
					}
					group.totalActualCrates = group.details.reduce((acc, d) => this.sumTotalJabasTransport(acc, d), 0);//Reales
					group.totalCrateQuantity = group.details.reduce((acc, d) => acc + (d.CrateQuantity || 0), 0); //Programadas
					group.totalMaterialJavas = group.details.reduce((acc, m) => this.sumTotalJabasTransport(acc, m), 0);
				});

				this.groupedItems = Object.values(map);

				for (const group of this.groupedItems) {
					await this.updatePriceForGroup(group);
				}

				this.groupedItems.forEach(g => { g._triggerPriceUpdate = true; });
				console.log(JSON.parse(JSON.stringify({ groupedItems: this.groupedItems })));
				this.dialogCalculate = true;
			} finally {
				this.loadingCalculate = false;
			}
		},
		closeDialog() {
			this.dialogCalculate = false;
			this.groupedItems = [];
		},
		async getPriceTransport(params) {
			try {
				// console.log({ params }) //PLATE : D0Q740 SEM 08
				const response = await _sTransportPriceService.getPriceTransport(params, this.$fun.getUserID());
				// console.log({ response })
				return response.status == 200 ? response.data : null;
			} catch (error) {
				return null;
			}
		},
		sumTotalJabasTransport(suma = 0, item) {
			const fechaCorte = new Date(2021, 10, 2);
			const fechaRegistro = new Date(item.ScheduleDate);
			return suma + ((fechaRegistro >= fechaCorte) ? (item.ActualCrates || 0) : (item.CrateQuantity || 0));
		},
		getCostoItem(group, isTotal = false) {
			if (group.price == undefined || group.price == null) return 0;
			const divisor = (group.hasFruit && group.hasMaterials) ? 2 : 1;
			const type = group.price ? group.price.TypeCalculate : '';
			let total = ['zona_vehiculo_km', 'fijo_zona', 'fijo_vehiculo', 'trasbordo'].includes(type) ? group._price : (group._price * group.totalActualCrates);
			let totalExtras = 0;
			if (group.TypeTransport == 1 && isTotal) {
				totalExtras = group.totalExtraCrates * group._priceAditional;
			}
			return ((total * group._rounds) / divisor) + totalExtras;
		},
		getCostoMaterialItem(group) {
			const item = this.groupedItems.find(x => x.Plate == group.MaterialsPlate && x.TypeTransport == 2 && x.ScheduleDate == group.ScheduleDate);
			console.log({ item })
			if (!item) return 0;
			return this.getCostoItem(item);
		},
		subtotalGrupo(group) {
			return (group.totalExtraCrates * group._priceAditional);
		},
		async onLocaleManualChange(val, group) {
			if (!group._triggerPriceUpdate) return;
			const locId = val && typeof val === 'object' ? (val.DefID || val.Value) : val;
			if (!locId || locId === group._selectedLocaleID) return;
			this.$set(group, '_selectedLocaleID', Number(locId));
			this.$set(group, '_selectedZonID', null);
			this.$set(group, '_selectedZonName', "SELECCIONAR ZONA");
			try {
				const response = await _sTasGroupZonService.GetZonesByGroup({ TypeZon: group._selectedLocaleID }, this.$fun.getUserID());
				this.$set(group, '_zonesGroup', response.status == 200 ? response.data : []);
				await this.updatePriceForGroup(group);
			} catch (e) { this.$set(group, '_zonesGroup', []); }
		},
		async onZoneManualChange(item, group) {
			if (!group._triggerPriceUpdate) return;
			if (!item || (item.ZonID === group._selectedZonID)) return;
			this.$set(group, '_selectedZonID', Number(item.ZonID));
			this.$set(group, '_selectedZonName', item.ZonName);
			this.$set(group, 'ZoneDistanceKM', item.ZonDistance);
			this.$set(group, 'ZoneKM', 0);
			const DistanceCounterItem = item.ZonDistance > 35 ? 1 : 0;
			group.details = group.details.map(x => ({ ...x, DistanceCounterItem }));
			// group.details = group.details.map(x => ({ ...x, DistanceCounterItem }));
			await this.updatePriceForGroup(group);
		},
		async updatePriceForGroup(group) {
			group.DistanceCounter = this.calcularContadorDistancia(group);
			group.ZoneKM = this.calcularZoneKMGroup(group);
			const baseParams = {
				LocalityID: group._selectedLocaleID, ScheduleDate: group.ScheduleDate,
				ZoneID: group._selectedZonID, ZoneName: group._selectedZonName,
				PlateID: group.PlateID, PlateVehicle: group.Plate,
				TypeVehicleBrand: group.TypeVehicleBrand, TypeCultive: group.TypeCultive,
				Crop: group.Crop, ZoneKM: group.ZoneKM > 36 ? 36 : group.ZoneKM,
				Javas: group.totalActualCrates, Packer: group.Packer,
				CapMin: group.CapacityMin, CapMax: group.CapacityMax, Empaca: group.Empaca,
				TypeTransport: (group.hasMaterials && group.hasFruit) ? 1 : group.TypeTransport,
			};

			if (group.TypeTransport == 4) {
				baseParams.Javas = group.Transshipments.length > 3 ? 3 : group.Transshipments.length;
			}

			const res = await this.getPriceTransport(baseParams);
			if (group.TypeTransport == 4) {
				console.log({ group, baseParams, res });
			}
			if (res && res.Price) {
				group.price = res;
				group._price = res.Price;
				group._priceAditional = res?.PriceAditional || 0;
				group._subTotalAmount = this.getCostoItem(group);
				group._totalAmount = this.getCostoItem(group, true);
			}
			// group._priceFruta = res?.Price || 0;
			// if (group.hasMaterials) {
			// 	group._priceMaterial = res?.Price || 0;
			// 	group._noteMaterial = res ? `Precio BD: ${res.TypeCalculate}` : '';
			// }
			const isTambogrande = group._selectedLocaleID == 1;
			const costRange = res?.CostRange || 0;
			group.CostRange = costRange;
			group.totalExtraCrates = (isTambogrande && group.TypeTransport == 1 && !group.Packer && group.totalActualCrates > costRange) ? (group.totalActualCrates - costRange) : 0;
			group._totalExtraAmount = (group.totalExtraCrates || 0) * (group._priceAditional || 0);
			// Distribuir extras proporcionalmente entre los detalles de fruta (usando allDetails para reactividad en la tabla)
			// if (group.totalExtraCrates > 0 && group.totalActualCrates > 0) {
			// 	(group.allDetails || []).forEach(d => {
			// 		if (!d.isMaterialRole) {
			// 			this.$set(d, 'TrcJabasHarvestedAditional', (group.totalExtraCrates * (d.ActualCrates || 0) / group.totalActualCrates));
			// 		}
			// 	});
			// } else {
			// 	(group.allDetails || []).forEach(d => {
			// 		if (!d.isMaterialRole) {
			// 			this.$set(d, 'TrcJabasHarvestedAditional', 0);
			// 		}
			// 	});
			// }
		},
		calcularContadorDistancia(group) {
			if (group.TypeZonLocationID == 1) {
				return group.details.reduce((acc, p) => acc + (p.DistanceCounterItem || 0), 0);
			}
			return 0;
		},
		calcularZoneKMGroup(group) {
			if (group._selectedLocaleID == 1) return group.DistanceCounter > 0 ? 36 : 35;
			return null;
		},
		async getPaginationAsList() {
			const params = {
				filter: { ...this.filter }, draw: 1, start: 0, length: -1,
				order: [{ dir: "asc", column: "" }], searchText: "",
			};
			const response = await _sTransportPaymentService.pagination(params, this.$fun.getUserID());
			this.allItemsPagination = response.status == 200 ? response.data?.data : [];
		},
		formatoMonedaPE(valor) {
			return new Intl.NumberFormat('es-PE', {
				style: 'currency',
				currency: 'PEN',
				minimumFractionDigits: 2,
				maximumFractionDigits: 2
			}).format(valor);
		},
		async confirmSave() {
			// Validar que todos los grupos tengan un total configurado (> 0)
			const groupsWithZeroTotal = this.groupedItems.filter(g => this.getCostoItem(g, true) <= 0);
			if (groupsWithZeroTotal.length > 0) {
				const plates = [...new Set(groupsWithZeroTotal.map(g => g.Plate))].join(', ');
				this.$fun.alert(`PRECIOS NO ENCONTRADOS PARA CULTIVO ${groupsWithZeroTotal[0].Crop}, VEHÍCULOS CON PLACA (${plates}) NO CONTIENEN MONTOS VÁLIDOS.`, "warning");
				return;
			}

			this.$fun.alert("¿Seguro de Guardar Pago?", "question").then(async (val) => {
				if (val.value) {
					this.textLoading = "Guardando...";
					this.loadingCalculate = true;

					const paymentRecords = [];
					const currentUserID = this.$fun.getUserID();

					console.log(JSON.parse(JSON.stringify(this.groupedItems)));
					this.groupedItems.forEach(group => {
						// Extraer año de la fecha del grupo (ScheduleDate)
						const groupMoment = this.$moment(group.ScheduleDate);
						const groupYear = groupMoment.year();

						// Construcción de nota personalizada según requerimiento
						const semStr = `SEM${String(group.NumberWeek).padStart(2, '0')}`;
						const rangeStr = `${groupMoment.clone().startOf('isoWeek').format('DD')} AL ${groupMoment.clone().endOf('isoWeek').format('DD-MM-YYYY')}`;
						const typeInfo = group.hasFruit ? (group.hasMaterials ? "TRASL.DE MAT.COSECHA" : "TRASL.DE MAT.COSECHA") : "TRASL.DE MAT.COSECHA";
						const baseNote = `${semStr}/${typeInfo}/${'EXPORTACION'}/${rangeStr}/${group.Locality || ''}/${group.Plate}`.toUpperCase();

						const fruitRecordsCount = group.details.length > 0 ? group.details.length : 1;

						let totalItemBase = this.getCostoItem(group); // this.subtotalGroupFruta(group);
						let totalFrutaBase = 0;
						let totalMaterialBase = this.getCostoMaterialItem(group); // this.subtotalGroupMaterial(group);
						let totalExtraBase = 0;
						let transshipmentAmount = 0;

						if (group.hasFruit) {
							totalFrutaBase = totalItemBase;
						}

						// if (group.hasMaterials) {
						// totalMaterialBase = this.getCostoMaterialItem(group);
						// }

						if (group.totalExtraCrates > 0) {
							totalExtraBase = group.totalExtraCrates * group._priceAditional;
						}
						if (group.hasTransshipment) {
							transshipmentAmount = totalItemBase;
						}

						// 1. REGISTROS DE FRUTA (Como entidades independientes)
						group.details.forEach((item, idx) => {

							const shareFrutaUnit = (totalFrutaBase / fruitRecordsCount);
							let shareMaterialInFruit = totalMaterialBase > 0 ? totalMaterialBase / fruitRecordsCount : 0;
							const shareExtraUnit = group.totalExtraCrates > 0 ? totalExtraBase / fruitRecordsCount : 0;

							// Integración del TRASBORDO en el primer registro del grupo
							const transshipmentRounds = (group.hasTransshipment) ? group.Transshipments.length : 0;
							if (transshipmentRounds > 0) {
								transshipmentAmount = totalItemBase / transshipmentRounds;
							}

							// console.log({ totalFrutaBase, totalMaterialBase, totalExtraBase, shareFrutaUnit, shareMaterialInFruit, shareExtraUnit })

							paymentRecords.push({
								PymID: 0,
								RcsGngID: Number(item.ScheduleDetailID),
								HvsID: Number(item.HarvestScheduleNumber),
								ScheduleDate: group.ScheduleDate,
								VehID: group.PlateID,
								VehPlate: group.Plate,
								PymWeek: group.NumberWeek,
								PymYear: groupYear,
								PymTypeTransport: 0,
								PymLocalityID: group._selectedLocaleID || item.TypeZonLocationID,
								PymZoneID: group._selectedZonID || item.ZoneID,
								PymZoneName: group._selectedZonName,
								PymZoneKM: group.ZoneKM,
								PymDestinationID: item.DestinationID,
								PymUnitPriceFruta: shareFrutaUnit,
								PymUnitPriceMaterial: shareMaterialInFruit,
								PymUnitExtraAmount: shareExtraUnit,
								PymExtraJabas: group.totalExtraCrates > 0 ? group.totalExtraCrates / fruitRecordsCount : 0,
								PymRounds: group._rounds || 1,
								PymTransshipmentRounds: transshipmentRounds,
								PymTransshipmentAmount: transshipmentAmount,
								PymSubTotal: this.getCostoItem(group),
								PymTotalPaid: shareFrutaUnit + shareExtraUnit + shareMaterialInFruit + transshipmentAmount,
								PymTypeBaler: group?.PackerID || null,
								PymState: 1,
								PymNotes: baseNote + (transshipmentRounds > 0 ? ' + TRASBORDO' : ''),
								PymReferralGuide: item.ReferralGuide,
								UsrCreateID: currentUserID,
								SecStatus: 1,
							});
						});

						// 2. REGISTROS DE MATERIAL (Solo si el viaje fue exclusivamente de materiales)
						// if (!group.hasFruit) {
						// 	group.details.forEach((item, idx) => {
						// 		const shareMaterialUnit = group.details.length > 0 ? (totalMaterialBase / group.details.length) : 0;

						// 		// Si no hubo fruta, el trasbordo se vincula al registro de material
						// 		const transshipmentRounds = (idx === 0 && group.hasTransshipment) ? group.Transshipments.length : 0;
						// 		const transshipmentAmount = (idx === 0) ? 0 : 0;

						// 		paymentRecords.push({
						// 			PymID: 0,
						// 			RcsGngID: Number(item.ScheduleDetailID),
						// 			HvsID: Number(item.HarvestScheduleNumber),
						// 			ScheduleDate: group.ScheduleDate,
						// 			VehID: group.PlateID,
						// 			VehPlate: group.Plate,
						// 			PymWeek: group.NumberWeek,
						// 			PymYear: groupYear,
						// 			PymTypeTransport: 0,
						// 			PymLocalityID: group._selectedLocaleID || item.TypeZonLocationID,
						// 			PymZoneID: group._selectedZonID || item.ZoneID,
						// 			PymZoneName: group._selectedZonName,
						// 			PymZoneKM: group.ZoneKM,
						// 			PymDestinationID: item.DestinationID,
						// 			PymUnitPriceFruta: 0,
						// 			PymUnitPriceMaterial: shareMaterialUnit,
						// 			PymUnitExtraAmount: 0,
						// 			PymExtraJabas: 0,
						// 			PymRounds: group._rounds || 1,
						// 			PymTransshipmentRounds: transshipmentRounds,
						// 			PymTransshipmentAmount: transshipmentAmount,
						// 			PymSubTotal: this.getCostoItem(group),
						// 			PymTotalPaid: shareMaterialUnit + transshipmentAmount,
						// 			PymTypeBaler: group?.PackerID || null,
						// 			PymState: 1,
						// 			PymNotes: baseNote + (transshipmentRounds > 0 ? ' + TRASBORDO' : ''),
						// 			PymReferralGuide: item.ReferralGuide,
						// 			SecStatus: 1,
						// 			UsrCreateID: currentUserID,
						// 		});
						// 	});
						// }
					});

					// 1. Obtener series únicas — sin duplicados, sin nulos
					const uniqueSeries = [...new Set(
						paymentRecords.map(r => r.PymReferralGuide).filter(Boolean)
					)];

					// 2. Lanzar TODAS las peticiones únicas en paralelo
					//    Promise.allSettled nunca lanza — captura errores por petición
					const settled = await Promise.allSettled(
						uniqueSeries.map(async (serie) => {
							try {
								const res = await _sTransportPaymentRecordService.savePDFGuia(serie, currentUserID);
								const data = res.status == 200
									? res.data
									: { success: false, message: 'Error HTTP', fileName: null };
								return { serie, data };
							} catch (error) {
								return { serie, data: { success: false, message: error.message, fileName: null } };
							}
						})
					);

					// 3. Construir el cache Map con los resultados
					const anexosPDFs = new Map();
					settled.forEach(result => {
						if (result.status === 'fulfilled') {
							anexosPDFs.set(result.value.serie, result.value.data);
						}
					});

					// 4. Asignar PymFilename a cada registro desde el cache
					paymentRecords.forEach(record => {
						const serie = record.PymReferralGuide;
						if (!serie) return;
						const respCache = anexosPDFs.get(serie);
						if (respCache && respCache.success == true) {
							record.PymFilename = respCache.fileName;
						}
					});

					// Depuración final del array de objetos independientes
					console.log(paymentRecords);
					_sTransportPaymentRecordService.saveMassive(paymentRecords, currentUserID).then(res => {
						if (res.status == 200) {
							this.$fun.alert(`Se han generado ${paymentRecords.length} registros independientes para el pago de transportistas.`, "success");
							this.dialogCalculate = false;
							this.$refs.gridTransportPayment.refresh();
							this.selected = [];
						}
						this.loadingCalculate = false;
					}).catch(error => {
						this.loadingCalculate = false;
						console.log("error", error)
					})
				}
			});
		},
		refreshGrid() {
			this.$refs.gridTransportPayment.getDataFromApi();
		},
		async getAllTransportPrices() {
			const params = {
				filter: {},
				draw: 1,
				start: 0,
				length: -1,
				order: [{ dir: "asc", column: "" }],
				searchText: "",
			};
			try {
				const response = await _sTransportPriceService.pagination(params, this.$fun.getUserID());
				this.allTransportPrices = response.status === 200 ? response.data?.data : [];
				// console.log("allTransportPrices", this.allTransportPrices)
			} catch (error) {
				console.error("Error al obtener precios de transporte:", error);
				this.allTransportPrices = [];
			}
		},
		getVehicleBrandLocation(LocaleID, TypeTransport) {
			const filtered = this.allTransportPrices.filter(p => p.LocaleID == LocaleID);
			const uniqueTypeVehicles = [...new Set(filtered.map(p => p.TypeVehicle).filter(v => v != null && v !== undefined))];
			// console.log({ uniqueTypeVehicles, LocaleID, TypeTransport })
			return uniqueTypeVehicles;
		},
		changeWeek(value) {
			// console.log("changeWeek", value);
		},
		restartFilter() {
			this.week = [];
			this.filter.cDateInitial = this.$moment().format("YYYY-MM-DD");
			this.filter.cDateFin = this.$moment().format("YYYY-MM-DD");
		},
		async savePDFGuias(seriesGuide) {
			if (seriesGuide.length == 0) return;
			try {
				const response = await _sTransportPaymentRecordService.savePDFGuias(seriesGuide, this.$fun.getUserID())
				console.log("r", response)
			} catch (error) {
				console.log("error", error)
				if (Object.keys(error).length > 0) {
					this.$fun.alert(error.response.data.message, "error");
				} else {
					this.$fun.alert("Error al descargar las guías", error.message);
				}
			}

			// if (blob.status == 200) {
			// 	const url = window.URL.createObjectURL(new Blob([blob.data]));
			// 	const link = document.createElement('a');
			// 	link.href = url;
			// 	const prefix = params.Format == 6 ? 'R-' : '';
			// 	link.setAttribute('download', `${prefix}${params.RegSerie}-${params.RegNumber}.${params.RegFileExtencion}`);
			// 	document.body.appendChild(link);
			// 	link.click();
			// 	link.remove();
			// }
		},
	},
	created() {
		this.getAllTransportPrices();
		this.configZon = {
			url: _sTransportPriceService.GetZon(),
			title: this.label,
			params: { search: "", requestID: this.$fun.getUserID() },
		};

		for (let i = 1; i <= 53; i++) {
			this.itemsWeek.push({
				text: i,
				value: i,
			});
		}

		this.years = this.$fun.getTop5LastYears();
		this.filter.PymYear = this.$moment().year();
		this.restartFilter();
		console.log(this.filter)
	},
	watch: {
		PymWeek(value) {
			this.filter.cDateInitial = value ? value.PdsDateBegin : null;
			this.filter.cDateFin = value ? value.PdsDateEnd : null;
			this.filter.PymWeek = value ? value.PdsNum : null;
			console.log(this.filter)
		},
		"filter.PymYear"() {
			this.week = [];
			this.PymWeek = null;
			this.filter.PymWeek = null;
			this.restartFilter();
		},
	},
};
</script>

<style scoped>
@keyframes pulse-soft {
	0% {
		box-shadow: 0 0 0 0 rgba(76, 175, 80, 0.4);
	}

	70% {
		box-shadow: 0 0 0 10px rgba(76, 175, 80, 0);
	}

	100% {
		box-shadow: 0 0 0 0 rgba(76, 175, 80, 0);
	}
}

.search-box-static {
	background: rgba(255, 255, 255, 0.1);
	border: 1px solid rgba(255, 255, 255, 0.2);
	width: 280px;
}

.header-search-field {
	height: 32px;
}

.action-btn {
	height: 36px !important;
	text-transform: none !important;
	letter-spacing: 0.2px;
}


.opacity-60 {
	opacity: 0.6;
}

.gap-3 {
	gap: 12px;
}

.header-premium-dark {
	background: linear-gradient(135deg, #263238 0%, #455a64 100%);
	border-bottom: 4px solid #4db6ac;
}


.icon-box {
	background: rgba(255, 255, 255, 0.1);
	padding: 10px;
	border-radius: 12px;
	backdrop-filter: blur(4px);
}

.tracking-tight {
	letter-spacing: -0.025em;
}

.opacity-80 {
	opacity: 0.8;
}

.custom-filter-input {
	background: white !important;
}

.pulse-animation {
	animation: pulse-soft 2s infinite;
}

.modern-grid-light {
	border: 1px solid #e2e8f0 !important;
	background-color: white !important;
}

.no-border-radius-top {
	border-top-left-radius: 0 !important;
	border-top-right-radius: 0 !important;
}

.bg-slate-50 {
	background-color: #f8fafc;
}

.border-light {
	border: 1px solid #edf2f7 !important;
}

.payment-modal-header {
	background: linear-gradient(135deg, #1e293b 0%, #334155 100%);
}

.header-content {
	display: flex;
	align-items: center;
	justify-content: space-between;
	width: 100%;
}

.modal-title {
	font-size: 1.25rem;
	font-weight: 800;
	color: white;
	letter-spacing: -0.02em;
}

.modal-subtitle {
	font-size: 0.8rem;
	color: rgba(255, 255, 255, 0.7);
	margin-top: 1px;
}

.modal-body {
	background: #f1f5f9;
	max-height: 70vh;
	overflow-y: auto;
}

.record-card {
	border: 1px solid #e2e8f0 !important;
	background: white;
	transition: all 0.2s ease;
	overflow: hidden;
}

.record-card:hover {
	box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1), 0 4px 6px -2px rgba(0, 0, 0, 0.05) !important;
	border-color: #cbd5e1 !important;
}

.detail-table-clean {
	background: #fff;
	border: 1px solid #f1f5f9;
	border-radius: 8px;
	overflow: hidden;
}

::v-deep .v-data-table th {
	background: #f8fafc !important;
	height: 44px !important;
	font-size: 0.65rem !important;
	color: #64748b !important;
	text-transform: uppercase;
	font-weight: 800;
	border-bottom: 2px solid #e2e8f0 !important;
}

::v-deep .v-data-table td {
	height: 48px !important;
	font-size: 0.85rem !important;
}

.summary-bar-compact {
	background: #f8fafc;
	padding: 6px 12px;
	border-radius: 16px;
	border: 1px solid #e2e8f0;
	box-shadow: inset 0 2px 4px rgba(0, 0, 0, 0.02);
}

.summary-item {
	display: flex;
	flex-direction: column;
	min-width: 80px;
}

.summary-label {
	font-size: 0.7rem;
	font-weight: 800;
	color: #94a3b8;
	text-transform: uppercase;
	letter-spacing: 0.05em;
}

.summary-value {
	font-size: 1.35rem;
	font-weight: 900;
}

.fill-width {
	width: 100%;
}

.border {
	border: 1px solid #e2e8f0 !important;
}

.bg-white {
	background-color: white !important;
}

.gap-4 {
	gap: 16px;
}
</style>
