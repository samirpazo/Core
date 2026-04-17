<template>
	<div>
		<s-crud :config="config" :filter="filter" edit remove add @save="save($event)" search-input
			@addEvent="addEvent()" title="Configuración de Precios" @rowSelected="rowSelected($event)" ref="crudprice"
			height="540px">

			<template v-slot:filter>
				<v-container fluid>
					<v-row justify="start">
						<v-col cols="12" lg="3" md="4" sm="12">
							<s-select-definition label="Localidad" :def="1253" v-model="filter.LocalityID"
								clearable></s-select-definition>
						</v-col>
						<v-col cols="12" lg="3" md="4" sm="12">
							<s-select-definition v-model="filter.TypeTransport" label="Tipo Transporte" :def="1229"
								clearable></s-select-definition>
						</v-col>
					</v-row>
				</v-container>
			</template>

			<template slot-scope="props">
				<v-container fluid class="">
					<v-row dense>
						<v-col cols="12" lg="3" md="4" sm="12">
							<s-select-definition v-model="form.TypeTransport" label="Tipo de carga" :def="1229">
							</s-select-definition>
						</v-col>

						<v-col cols="12" lg="3" md="4" sm="12">
							<s-select-definition label="Localidad" :def="1253"
								v-model="form.LocaleID"></s-select-definition>
						</v-col>
						<v-col cols="12" lg="3" md="4" sm="12">
							<s-select label="Tipo de cálculo de precio" :items="TypeCalculates" item-text="text"
								item-value="value" v-model="form.TypeCalculate" />
						</v-col>

						<v-col cols="12" lg="3" md="4" sm="12" v-if="form.TypeCalculate == 'fijo_zona'">
							<s-select label="Zona Fija" :items="ZonesGroup" autocomplete item-text="ZonName"
								item-value="ZonID" v-model="form.ZonID" clearable />
						</v-col>

						<v-col cols="12" lg="3" md="4" sm="12"
							v-if="!['jaba_escalonado', 'fijo_zona', 'trasbordo'].includes(form.TypeCalculate)">
							<s-select-definition :def="1198" v-model="form.TypeVehicle" label="Tipo de vehículo"
								clearable />
						</v-col>

						<v-col cols="12" lg="3" md="4" sm="12"
							v-if="form.TypeTransport == 1 && !['jaba_escalonado'].includes(form.TypeCalculate)">
							<s-select-definition v-model="form.TypeCultive" label="Tipo de cultivo" :def="1173"
								clearable>
							</s-select-definition>
						</v-col>

						<v-col cols="12" lg="3" md="4" sm="12"
							v-if="['zona_vehiculo_km', 'personalizado_empaca'].includes(form.TypeCalculate)">
							<s-text label="Aplicar KM" v-model="form.Km" type="number"></s-text>
						</v-col>

						<v-col cols="12" lg="3" md="4" sm="12"
							v-if="['jaba_escalonado', 'trasbordo', 'personalizado_empaca'].includes(form.TypeCalculate)">
							<s-text label="Rango | Capacidad" v-model="form.Capacity" type="number"></s-text>
						</v-col>

						<v-col cols="12" lg="3" md="3">
							<s-text label="Precio" v-model="form.Price" type="decimal" step="0.01" :min="0.00"></s-text>
						</v-col>
						<template v-if="[1].includes(form.TypeTransport)">
							<v-col cols="12" lg="3" md="3">
								<s-text label="Precio Adicional" v-model="form.PriceAditional" type="decimal"
									step="0.01" :min="0.00"></s-text>
							</v-col>
						</template>

						<v-col cols="12" lg="3" md="4" sm="12"
							v-if="!['personalizado_empaca'].includes(form.TypeCalculate)">
							<v-switch label="Precio Válido para antes del (04 NOV 2024)" v-model="form.IsOldPrice"
								hide-details class="mt-0" :true-value="1" :false-value="0"></v-switch>
						</v-col>

						<v-col cols="12" lg="3" md="4" sm="12" v-if="form.TypeCalculate == 'personalizado_empaca'">
							<s-text label="Empaca" v-model="form.Empaca" type="text"></s-text>
						</v-col>
					</v-row>
				</v-container>
			</template>


			<template v-slot:item.Options="{ item }">
				<v-btn icon color="primary" @click="openRateModal(item)">
					<v-icon>mdi-cogs</v-icon>
				</v-btn>
			</template>

			<template v-slot:item.TypeTransportName="{ item }">
				{{ item.TypeTransportName }}
				<span class="font-weight-semibold" v-if="item.TypeTransport == 1">{{ item.TypeCultiveName }}</span>
				<v-chip v-if="item.IsOldPrice == 1" outlined x-small label color="error" dark>
					Antiguo
				</v-chip>
			</template>
			<template v-slot:item.TypeCalculate="{ item }">
				{{ getTypeCalculate(item.TypeCalculate)?.text }}
			</template>
		</s-crud>

		<!-- <v-card-text class="pa-2">
			<s-crud :config="configRate" :filter="filterRate" edit remove add @save="saveRate($event)" title="Tarifas"
				@addEvent="addEventRate()" @rowSelected="rowSelectedRate($event)" ref="crudpricerate">
				<template slot-scope="props">
					<v-container fluid>
						<v-row dense>
							<template v-if="!['FIJO'].includes(getTypeCalculate(form.TypeCalculate)?.code)">
								<v-col cols="12" lg="3" md="3">
									<s-text label="Valor Inicial" v-model="formRate.InitialValue" type="decimal"
										:min="0"></s-text>
								</v-col>
								<v-col cols="12" lg="3" md="3">
									<s-text label="Valor Final" v-model="formRate.EndValue" type="decimal"></s-text>
								</v-col>
							</template>
							<v-col cols="12" lg="3" md="3">
								<s-text label="Precio" v-model="formRate.Price" type="decimal" step="0.01"
									:min="0.00"></s-text>
							</v-col>
							<v-col cols="12" lg="3" md="3">
								<s-text label="Precio Adicional" v-model="formRate.PriceAditional" type="decimal"
									step="0.01" :min="0.00"></s-text>
							</v-col>
						</v-row>
					</v-container>
				</template>

				<template v-slot:item.InitialValue="{ item }">
					<template v-if="!['FIJO'].includes(item.Code)">
						{{ item.InitialValue }} {{ item.Code }}
					</template>
				</template>
				<template v-slot:item.EndValue="{ item }">
					<template v-if="!['FIJO'].includes(item.Code)">
						{{ item.EndValue }} {{ item.Code }}
					</template>
				</template>
			</s-crud>
		</v-card-text> -->
	</div>
</template>
<script>

import _sTransportPriceService from "../../../services/Technicalassistance/TransportPriceService";
import _sTasGroupZonService from "../../../services/Technicalassistance/TasGroupZonService";
import _sTransportPriceRateService from "../../../services/Technicalassistance/TransportPriceRateService";

export default {
	components: {},
	data: () => ({
		checkRoute: true,
		objRoute: {},
		selected: {},
		filter: {
			// Search: "",
			LocalityID: 0,
			TypeTransport: 0
		},
		config: {
			service: _sTransportPriceService,
			model: {
				TcpID: "ID",
				Options: ""
			},
			headers: [
				{ text: "Local de Precio", value: "LocaleName", },
				{ text: "Transporte", value: "TypeTransportName", width: 120, align: 'left' },
				{ text: "Vehículo", value: "TypeVehicleName", width: 120, align: 'center' },
				{ text: "Tipo Calculo", value: "TypeCalculate", width: 160, align: 'left' },
				{ text: "Zona Aplicada", value: "ZoneName", width: 120, align: 'center' },
				{ text: "Distancia Km", value: "Km", width: 120, align: 'center' },
				{ text: "Rango Cantidad", value: "Capacity", width: 150, align: 'center' },
				{ text: "Precio", value: "Price", width: 70, align: 'center' },
				{ text: "Precio Adicional", value: "PriceAditional", width: 100, align: 'center' },
				{ text: "Empaca", value: "Empaca", width: 80, align: 'center' },
			],
		},
		applySameLocale: true,
		dialogRate: false,
		filterRate: {
			TcpID: 0,
			// Search: ""
		},
		configRate: {
			service: _sTransportPriceRateService,
			model: {
				TrrID: "ID",
				TcpID: "int",
				InitialValue: "int",
				EndValue: "int",
				Code: "Code",
				Price: "decimal",
				PriceAditional: "decimal",
			},
			headers: [
				{ text: "Rango Inicio", value: "InitialValue" },
				{ text: "Rango Final", value: "EndValue" },
				{ text: "Medida Rango", value: "Code", align: 'center' },
				{ text: "Precio", value: "Price", align: 'center' },
				{ text: "Precio Adicional", value: "PriceAditional", align: 'center' },
			],
		},
		formRate: {
			TrrID: 0,
			TcpID: 0,
			InitialValue: 0,
			EndValue: 0,
			Code: "",
			Price: 0.0,
			PriceAditional: 0.0,
			SecStatus: 1,
			UsrCreateID: null
		},
		form: {
			TcpID: 0,
			TypeTransport: null,
			LocaleID: null,
			ZonID: null,
			TypeCalculate: null,
			TypeVehicle: null,
			TypeCultive: null,
			IsOldPrice: 0,
			Km: null,
			Capacity: null,
			Empaca: null,
			Price: 0.0,
			PriceAditional: 0.0,
			SecStatus: 1,
			UsrCreateID: null//this.$fun.getUserID(),
		},
		ZonesGroup: [],
		TypeCalculates: [
			{ value: 'zona_vehiculo_km', text: "PRECIO POR KILÓMETROS DE ZONA VEHÍCULO", code: "KM" },
			{ value: 'fijo_vehiculo', text: "PRECIO FIJO POR VEHÍCULO", code: "VEHICULO_FIJO" },
			{ value: 'fijo_zona', text: "PRECIO FIJO POR ZONA", code: "ZONA_FIJO" },
			{ value: 'jaba_escalonado', text: "PRECIO POR JABA ESCALONADO", code: "JABA" },
			{ value: 'trasbordo', text: "PRECIO POR NÚMERO DE VUELTAS", code: "TRABORDO" },
			{ value: 'personalizado_empaca', text: "PRECIO PERSONALIZADO POR EMPACA", code: "EMPACA" },
		]
	}),
	watch: {
		"form.TypeCalculate": {
			handler(val) {
				this.form.ZonID = null;
				if (val == 'fijo_zona') {
					this.getZonesGroup();
				} else {
					this.ZonesGroup = [];
				}
			}
		},
		"form.LocaleID": {
			handler(val) {
				this.form.ZonID = null;
				if (this.form.TypeCalculate == 'fijo_zona') {
					this.getZonesGroup();
				} else {
					this.ZonesGroup = [];
				}
			}
		}
	},
	methods: {
		addEvent() {
			this.reset();
		},
		addEventRate() {
			this.resetRate();
		},
		rowSelected(item) {
			if (item.length > 0) {
				this.selected = { ...item[0] };
				this.form = { ...item[0] };
				this.filterRate.TcpID = this.form.TcpID;
			}
		},
		rowSelectedRate(item) {
			if (item.length > 0) {
				this.formRate = { ...item[0] };
			}
		},
		save() {

			if (this.form.TypeTransport == null) {
				this.$fun.alert("Seleccione tipo de transporte", "warning")
				return;
			}

			// if ([1, 2].includes(this.form.TypeTransport)) {
			if (this.form.LocaleID == null) {
				this.$fun.alert("Seleccione Localidad aplicar precios", "warning")
				return;
			}

			if (this.form.TypeCalculate == null) {
				this.$fun.alert("Seleccione tipo de calculo", "warning")
				return;
			}

			if (this.form.TypeCalculate == 'fijo_zona' && this.form.ZonID == null) {
				this.$fun.alert("Seleccione zona aplicar precio", "warning")
				return;
			}

			if (['fijo_vehiculo', 'personalizado_empaca'].includes(this.form.TypeCalculate) && this.form.TypeVehicle == null) {
				this.$fun.alert("Seleccione tipo de vehiculo", "warning")
				return;
			}

			if (this.form.TypeTransport == 1 && (!['jaba_escalonado'].includes(this.form.TypeCalculate)) && this.form.TypeCultive == null) {
				this.$fun.alert("Seleccione tipo de cultivo", "warning")
				return;
			}

			if (['jaba_escalonado', 'trasbordo', 'personalizado_empaca'].includes(this.form.TypeCalculate) && this.form.Capacity == null) {
				this.$fun.alert("Ingrese rango de capacidad", "warning")
				return;
			}

			if (['zona_vehiculo_km', 'personalizado_empaca'].includes(this.form.TypeCalculate) && this.form.Km == null) {
				this.$fun.alert("Ingrese kilometros de distancia", "warning")
				return;
			}

			if (this.form.Price <= 0) {
				this.$fun.alert("Ingrese precio válido", "warning")
				return;
			}

			if (this.form.PriceAditional < 0) {
				this.$fun.alert("Ingrese precio adicional", "warning")
				return;
			}

			if (['personalizado_empaca'].includes(this.form.TypeCalculate) && this.form.Empaca == null) {
				this.$fun.alert("Ingrese descripción de empaca", "warning")
				return;
			}

			if (['zona_vehiculo_km', 'personalizado_empaca'].includes(this.form.TypeCalculate) && this.form.Km <= 0) {
				this.$fun.alert("Ingresar la distancia de Kilometros del precio", "warning")
				return;
			}

			if (!['zona_vehiculo_km', 'personalizado_empaca'].includes(this.form.TypeCalculate)) {
				this.form.Km = null;
			}

			if (!['jaba_escalonado', 'trasbordo', 'personalizado_empaca'].includes(this.form.TypeCalculate)) {
				this.form.Capacity = null;
			}

			if (!['personalizado_empaca'].includes(this.form.TypeCalculate)) {
				this.form.Empaca = null;
			}

			if (['jaba_escalonado', 'fijo_zona', 'trasbordo'].includes(this.form.TypeCalculate)) {
				this.form.TypeVehicle = null;
			}

			if (!['personalizado_empaca'].includes(this.form.TypeCalculate)) {
				this.form.Empaca = null;
			}

			if (!['zona_vehiculo_km', 'personalizado_empaca'].includes(this.form.TypeCalculate)) {
				this.form.Km = null;
			}

			this.form.SecStatus = 1;
			this.form.UsrCreateID = this.$fun.getUserID();
			this.form.Code = [
				this.form.TypeTransport,
				this.form.LocaleID,
				this.form.Km,
				this.form.Capacity,
				this.form.TypeVehicle
			].filter(v => v != null && v != undefined && v != "").join("");


			if (['FIJO'].includes(this.getTypeCalculate(this.form.TypeCalculate)?.code) && this.form.TcpID <= 0) {
				if (this.form.Price == "" || this.form.Price <= 0) {
					this.$fun.alert("Ingrese precio", "warning")
					return;
				}
				if (Number(this.form.PriceAditional) < 0) {
					this.$fun.alert("Ingrese precio adicional", "warning")
					return;
				}

				// this.form.ConfigurationPriceRate = [
				// 	{
				// 		TrrID: 0,
				// 		TcpID: this.form.TcpID,
				// 		InitialValue: 0,
				// 		EndValue: 0,
				// 		Code: this.getTypeCalculate(this.form.TypeCalculate)?.code,
				// 		Price: this.form.Price,
				// 		PriceAditional: Number(this.form.PriceAditional),
				// 		SecStatus: 1,
				// 		UsrCreateID: this.$fun.getUserID()
				// 	}
				// ];
			}

			console.log(this.form);
			_sTransportPriceService.save(this.form, this.$fun.getUserID()).then((response) => {
				if (response.status == 200) {
					this.$refs.crudprice.refresh();
					this.$fun.alert("Precio guardado correctamente", "success")
					this.reset();
				}
			}).catch(error => console.log({ error }));
		},
		getZonesGroup() {
			const parameters = { TypeZon: this.form.LocaleID }
			_sTasGroupZonService.GetZonesByGroup(parameters, this.$fun.getUserID()).then((response) => {
				this.ZonesGroup = response.status == 200 ? response.data : [];
			});
		},
		openRateModal(item) {
			this.form = { ...item };
			this.filterRate.TcpID = item.TcpID;
			this.dialogRate = true;
		},
		saveRate() {
			// 'precio_fijo_vehiculo', 'precio_fijo_zona'
			if (['por_km', 'por_jaba_escalonado', 'por_vuelta'].includes(this.form.TypeCalculate)) {
				if (this.formRate.InitialValue < 0) {
					this.$fun.alert("Valor inicial debe de mayor o igual a 0", "warning")
					return;
				}
				if (this.formRate.EndValue <= 0) {
					this.$fun.alert("Valor final debe de mayor a 0", "warning")
					return;
				}
				if (this.formRate.EndValue < this.formRate.InitialValue) {
					this.$fun.alert("Valor final debe de ser mayor al valor inicial", "warning")
					return;
				}
			}

			if (this.formRate.Price <= 0) {
				this.$fun.alert("Precio debe de mayor a 0", "warning")
				return;
			}
			if (this.formRate.PriceAditional < 0) {
				this.$fun.alert("Precio adicional debe de mayor a 0", "warning")
				return;
			}

			this.formRate.TcpID = this.form.TcpID;
			this.formRate.UsrCreateID = this.$fun.getUserID();
			console.log(this.form);
			this.formRate.Code = this.getTypeCalculate(this.form.TypeCalculate).code;

			_sTransportPriceRateService.save(this.formRate, this.$fun.getUserID()).then((response) => {
				this.$refs.crudpricerate.refresh();
				this.$fun.alert("Tarifa guardada correctamente", "success");
				this.resetRate();
			});
		},
		reset() {
			this.applySameLocale = true;
			this.form = {
				TcpID: 0,
				TypeTransport: null,
				LocaleID: null,
				ZonID: null,
				TypeCalculate: null,
				TypeVehicle: null,
				TypeCultive: null,
				IsOldPrice: 0,
				Empaca: null,
				Price: 0.0,
				PriceAditional: 0.0,
				SecStatus: 1,
				UsrCreateID: this.$fun.getUserID()
			}
		},
		resetRate() {
			this.formRate = {
				TrrID: 0,
				TcpID: this.form.TcpID,
				InitialValue: 0,
				EndValue: 0,
				Code: this.getTypeCalculate(this.form.TypeCalculate)?.code,
				Price: 0.0,
				PriceAditional: 0.0,
				SecStatus: 1,
				UsrCreateID: null
			}
		},
		getTypeCalculate(value) {
			return this.TypeCalculates.find((item) => item.value == value);
		}
	},
	created() {
		this.configZon = {
			url: _sTransportPriceService.GetZon(),
			title: this.label,
			params: { search: "", requestID: this.$fun.getUserID() },
		};
	},
};
</script>