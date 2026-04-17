<template>
	<div>
		<v-card >
			<!-- <v-col cols="12" >

				<v-row>
					<v-col cols="12" class="s-col-form">
						<v-btn color="green" block dark @click="save()">
						Guardar Muestreo
						</v-btn>
					</v-col>
				</v-row>

				<v-row>
					<v-col cols="4" class="s-col-form">
						<s-text
							v-model="lotProduction.RcfID"
							disabled
							label="N° de lote"
						></s-text>
					</v-col>
					<v-col cols="4" class="s-col-form">
						<s-text
							v-model="BrxNumberJabas"
							label="N° de jabas"
							number
							:min="min"
						></s-text>
					</v-col>
					<v-col cols="4" class="s-col-form">
						<s-text
							v-model="LdbWeight"
							label="Peso"
							decimal
						></s-text>
					</v-col>
				</v-row>
				
				<v-row>
					<v-col cols="4" class="s-col-form">
						<s-text
							v-model="LdbMatureDiscart"
							label="Descarte Maduro"
							decimal
						></s-text>
					</v-col>
					<v-col cols="4" class="s-col-form">
						<s-text
							v-model="LdbOverweight"
							label="Sobrepeso"
							decimal
						></s-text>
					</v-col>
					<v-col cols="4" class="s-col-form">
						<s-text
							v-model="LdbColor"
							label="Color"
							decimal
						></s-text>
					</v-col>
				</v-row>

				<v-row>
					<v-col cols="12">
						<v-card outlined>
							<v-container>
								<v-row>
									<s-toolbar
										add
										dark
										label="Grados Brix"
										color="blue"
										@add="addBrix()"
									></s-toolbar>
								</v-row>
								<v-row>
									<v-col cols="6" class="s-col-form">
										<s-select-definition
											label="Seleccione el calibre"
											:def="1266"
											return-object
											ref="selecCaliberBrix"
											v-model="objCaliberBrix"
										></s-select-definition>
									</v-col>
									<v-col cols="6" class="s-col-form">
										<s-text
											v-model="BrxValue"
											ref="focusBrixValue"
											label="Valor Brix"
											number
											:min="min"
											@keyupEnter="addBrix()"
										></s-text>
									</v-col>
								</v-row>
								<v-row>
									<v-col cols="12" class="s-col-form">
										<v-data-table
											:headers="headersBrix"
											:items="itemsBrix"
											class="pl-0"
										>
											<template v-slot:item.Actions="{ item }">
												<v-btn
													@click="clickDeleteBrix(item)"
													x-small
													elevation="0"
													block
													color="error"
												>
													<v-icon style="font-size: 16px !important">
														mdi-minus-circle-outline
														</v-icon>
													</v-btn>
											</template>
										</v-data-table>
									</v-col>
								</v-row>
							</v-container>
						</v-card>
					</v-col>
				</v-row>

				<v-row>
					<v-col cols="12">
						<v-card outlined>
							<v-container>
								<v-row>
									<s-toolbar
										add
										dark
										label="Color"
										color="blue"
										@add="addColor()"
									></s-toolbar>
								</v-row>
								<v-row>
									<v-col cols="4" class="s-col-form">
										<s-select-definition
											label="Seleccione el calibre"
											:def="1266"
											v-model="objCaliberColor"
											ref="selecCaliberColor"
											return-object
										></s-select-definition>
									</v-col>
									<v-col cols="4" class="s-col-form">
										<s-select
											:items="itemColorVariety"
											item-text="BxcColorDescription"
											item-value="BxcColorHexadecimal"
											return-object
											v-model="objColor"
											autocomplete
											label="Seleccione el color"
											@input="inputColor($event)"
											@keyupEnter="addColor()"
										></s-select>
									</v-col>
									<v-col cols="4" class="s-col-form">
										<v-chip
											x-small
											:color="'#' + HexadecimalColor"
											style="
												width: 100px;
												height: 47px;
												width: 50px;
												-moz-border-radius: 50%;
												-webkit-border-radius: 50%;
												border-radius: 50%;
											"
										></v-chip>
									</v-col>
								</v-row>
								<v-row>
									<v-col cols="12">
										<v-data-table
											:headers="headersColor"
											:items="itemsColor"
											class="pl-0"
										>
											<template v-slot:item.Actions="{ item }">
												<v-btn
													@click="clickDeleteColor(item)"
													x-small
													elevation="0"
													block
													color="error"
												>
													<v-icon style="font-size: 16px !important">
														mdi-minus-circle-outline
														</v-icon>
													</v-btn>
											</template>
										</v-data-table>
									</v-col>
								</v-row>
							</v-container>
						</v-card>
					</v-col>
				</v-row>

			</v-col> -->

			<v-col>
				<v-row justify="center">
					<v-col cols="2">
						<s-text
							v-model="lotProduction.RcfID"
							disabled
							label="Número de lote"
						></s-text>
					</v-col>
					<v-col cols="2">
						<s-text
							v-model="BrxNumberJabas"
							label="Número de jabas"
							number
							ref="numberjabas"
							:min="min"
						></s-text>
					</v-col>
					<v-col cols="2">
						<s-text
							v-model="LdbWeight"
							label="Peso Descarte"
							ref="LdbWeight"
							decimal
						></s-text>
					</v-col>
					<v-col cols="6">
						<v-btn color="green lighten-1" block dark class="ma-2" @click="save()">
						Guardar Muestreo
						</v-btn>
					</v-col>
					
				</v-row>

				<v-row justify="center">
					<v-col cols="2">
						<s-text
							v-model="LdbMatureDiscart"
							label="Descarte Maduro"
							ref="LdbMatureDiscart"
							decimal
						></s-text>
					</v-col>
					<v-col cols="2">
						<s-text
							v-model="LdbOverweight"
							label="Sobrepeso"
							ref="LdbOverweight"
							decimal
						></s-text>
					</v-col>
					<v-col cols="2">
						<s-text
							v-model="LdbColor"
							label="Color1"
							ref="LdbColor"
							decimal
						></s-text>
					</v-col>
					<v-col cols="2">
						<s-select-definition
							:def="1286"
							:text="TypeSamplingUnit"
							label="Unidad"
							v-model="TypeSamplingUnit"
						></s-select-definition>
					</v-col>
					<v-col cols="2">
						<s-text
							v-model="LdbWeightLot"
							label="Cantidad Muestra"
							number
							:min="min"
							ref="LdbWeightLot"
						></s-text>
					</v-col>
					<v-col cols="2">
						<s-text
							v-model="LdbSampleQuantity"
							label="Peso Lote"
							ref="LdbSampleQuantity"
							decimal
						></s-text>
					</v-col>
					
				</v-row>

				<v-row>
					<v-col cols="6">
						<v-card outlined>
							<v-container>
								<v-row>
									<s-toolbar
										add
										dark
										label="Grados Brix"
										color="blue"
										@add="addBrix()"
									></s-toolbar>
								</v-row>
								<v-row>
									<v-col cols="6">
										<s-select-definition
											label="Seleccione el calibre"
											:def="1266"
											return-object
											@input="inputSelectCaliberBrix($event)"
											ref="selecCaliberBrix"
											v-model="objCaliberBrix"
										></s-select-definition>
									</v-col>
									<v-col cols="6">
										<s-text
											v-model="BrxValue"
											ref="focusBrixValue"
											label="Valor Brix"
											decimal
											:min="min"
											@keyupEnter="addBrix()"
										></s-text>
									</v-col>
								</v-row>
								<v-row>
									<v-col cols="12">
										<v-data-table
											:headers="headersBrix"
											:items="itemsBrix"
											class="pl-0"
										>
											<template v-slot:item.Actions="{ item }">
												<v-btn
													@click="clickDeleteBrix(item)"
													x-small
													elevation="0"
													block
													color="error"
												>
													<v-icon style="font-size: 16px !important">
														mdi-minus-circle-outline
														</v-icon>
													</v-btn>
											</template>
										</v-data-table>
									</v-col>
								</v-row>
							</v-container>
						</v-card>
					</v-col>

					<v-col cols="6">
						<v-card outlined>
							<v-container>
								<v-row>
									<s-toolbar
										add
										dark
										label="Color"
										color="blue"
										@add="addColor()"
									></s-toolbar>
								</v-row>
								<v-row>
									<v-col cols="4">
										<s-select-definition
											label="Seleccione el calibre"
											:def="1266"
											v-model="objCaliberColor"
											ref="selecCaliberColor"
											return-object
										></s-select-definition>
									</v-col>
									<v-col cols="4">
										<s-select
											:items="itemColorVariety"
											item-text="BxcColorDescription"
											item-value="BxcColorHexadecimal"
											return-object
											v-model="objColor"
											autocomplete
											label="Seleccione el color"
											@input="inputColor($event)"
											@keyupEnter="addColor()"
										></s-select>
									</v-col>
									<v-col cols="4">
										<v-chip
											x-small
											:color="'#' + HexadecimalColor"
											style="
												width: 100px;
												height: 50px;
												width: 50px;
												-moz-border-radius: 50%;
												-webkit-border-radius: 50%;
												border-radius: 50%;
											"
										></v-chip>
									</v-col>
								</v-row>
								<v-row>
									<v-col cols="12">
										<v-data-table
											:headers="headersColor"
											:items="itemsColor"
											class="pl-0"
										>
											<template v-slot:item.Actions="{ item }">
												<v-btn
													@click="clickDeleteColor(item)"
													x-small
													elevation="0"
													block
													color="error"
												>
													<v-icon style="font-size: 16px !important">
														mdi-minus-circle-outline
														</v-icon>
													</v-btn>
											</template>
										</v-data-table>
									</v-col>
								</v-row>
							</v-container>
						</v-card>
					</v-col>
				</v-row>
			</v-col>

		</v-card>
	</div>
</template>

<script>
import _sLotDiscartBrixService from "@/services/FreshProduction/PrfLotDiscartBrixService";
import _sBrixFreshService from "@/services/FreshProduction/BrixFreshService";
import SSelectDefinition from '../../../components/Utils/SSelectDefinition.vue';

	export default {
  components: { SSelectDefinition },
		props: {
			lotProduction: null
		},

		data() {
			return {
				LdbSampleQuantity: "",
				LdbWeightLot: 0,
				isEdition: false,
				itemsBrixDelete: [],
				itemsColorDelete: [],
				LdbID: 0,
				TypeSamplingUnit: "",
				objUnit: {},
				LdbMatureDiscart: "",
				LdbOverweight: "",
				LdbColor: "",
				min: 0,
				LdbWeight: "",
				itemsColor: [],
				objCaliberColor: {},
				objColor: {},
				HexadecimalColor: "",
				itemColorVariety: [],
				objCaliberBrix: {},
				itemsBrix: [],
				BrxNumberJabas: 0,
				BrxValue: "",
				headersBrix: [
					{ text: "Calibre", value: "TypeCaliberText"},
					{ text: "Brix", value: "LbdBrixValue" },
					{ text: "Acciones", value: "Actions" },
				],
				headersColor: [
					{ text: "Calibre", value: "TypeCaliberText", width: 20 },
					{ text: "Color", value: "BxcColorDescription", width: 20 },
					{ text: "Acciones", value: "Actions", width: 20 },
				],
			}
		},

		methods: {
			inputSelectCaliberBrix(value)
			{
				if(value.DedValue != undefined){
					this.$refs.focusBrixValue.focus();
				}
			},

			addBrix() {

				if(this.objCaliberBrix.DedValue == undefined){
					this.$fun.alert("Seleccione Calibre", "warning");
					return;
				}

				if(this.BrxValue == 0 || this.BrxValue == ""){
					this.$fun.alert("Ingrese valor Brix", "warning");
					return;
				}

				let objBrix = {
					Line: this.itemsBrix.length+1,
					LdbID: this.LdbID,
					TypeCaliber: this.objCaliberBrix.DedValue,
					TypeCaliberText: this.objCaliberBrix.DedDescription,
					LbdBrixValue: this.BrxValue,
					SecStatus : 1,
					UsrCreateID : this.$fun.getUserID(),
					SecCreate: new Date(),
					UsrUpdateID : this.$fun.getUserID(),
					SecUpdate: new Date(),
				}

				var exist = false;
				this.itemsBrix.forEach((element) => {
					if(element.TypeCaliber == this.objCaliberBrix.DedValue){
						this.$fun.alert("Calibre ya registrado", "warning");
						exist = true;
					}
				});

				if(!exist){
					this.itemsBrix.push(objBrix);
				}


				
				this.$refs.selecCaliberBrix.focus();
				
			},

			clickDeleteBrix(item) {
				this.itemsBrix = this.itemsBrix.filter(x => x.TypeCaliber != item.TypeCaliber);

				if(this.isEdition){
					item.SecStatus = 0;
					this.itemsBrixDelete.push(item);
					console.log(this.itemsBrixDelete);
				}
			},

			save()
			{
				if(this.BrxNumberJabas == 0){
					this.$fun.alert("Ingrese número de Jabas", "warning");
					this.$refs.numberjabas.focus();
					return;
				}

				if(this.LdbWeight == 0){
					this.$fun.alert("Ingrese Peso", "warning");
					this.$refs.LdbWeight.focus();
					return;
				}

				if(this.LdbMatureDiscart == 0){
					this.$fun.alert("Ingrese descarte maduro", "warning");
					this.$refs.LdbMatureDiscart.focus();
					return;
				}

				if(this.LdbOverweight == 0){
					this.$fun.alert("Ingrese Sobrepeso", "warning");
					this.$refs.LdbOverweight.focus();
					return;
				}

				if(this.LdbColor == 0){
					this.$fun.alert("Ingrese Color1", "warning");
					this.$refs.LdbColor.focus();
					return;
				}

				if(this.LdbWeightLot == 0){
					this.$fun.alert("Ingrese Peso de lote", "warning");
					this.$refs.LdbWeightLot.focus();
					return;
				}

				if(this.LdbSampleQuantity == 0){
					this.$fun.alert("Ingrese Cantidad de la muestra", "warning");
					this.$refs.LdbSampleQuantity.focus();
					return;
				}

				if(this.itemsBrix.length == 0){
					this.$fun.alert("Ingrese grados Brix", "warning");
					this.$refs.selecCaliberBrix.focus();
					return;
				}

				if(this.itemsColor.length == 0){
					this.$fun.alert("Ingrese colores", "warning");
					return;
				}

				if(this.isEdition){
					this.itemsBrix = [
						...this.itemsBrix,
						...this.itemsBrixDelete
					]
					
					this.itemsColor = [
						...this.itemsColor,
						...this.itemsColorDelete
					]
					

				}

				let ldb = {
					LdbID: this.LdbID,
					RcfID : this.lotProduction.RcfID,
					LdbNumberJabas : this.BrxNumberJabas,
					LdbWeight: this.LdbWeight,
					LdbMatureDiscart: this.LdbMatureDiscart,
					LdbOverweight: this.LdbOverweight,
					LdbColor: this.LdbColor,
					TypeSamplingUnit: this.TypeSamplingUnit,
					LdbWeightLot: this.LdbWeightLot,
					LdbSampleQuantity: this.LdbSampleQuantity,
					SecStatus : 1,
					UsrCreateID : this.$fun.getUserID(),
					UsrUpdateID : this.$fun.getUserID(),
					PrfLotDiscartBrixDetails: this.itemsBrix,
					PrfLotDiscartBrixColors: this.itemsColor
				}
				
				_sLotDiscartBrixService.save(ldb, this.$fun.getUserID())
				.then((resp) => {
					if(resp.status == 200){
						this.$fun.alert("Guardado Correctamente", "success");
						this.$emit("closeModal");
					}
				})
			},

			getColorVariety() {
				_sBrixFreshService.getColorForVariety(this.lotProduction.VrtID, this.$fun.getUserID())
				.then((r) => {
					this.itemColorVariety = r.data;
				});
			},

			inputColor(item) {
				if(item != undefined)
				{
					this.HexadecimalColor = item.BxcColorHexadecimal;
				}
			},

			addColor()
			{
				if(this.objCaliberColor.DedValue == undefined){
					this.$fun.alert("Seleccione Calibre", "warning");
					return;
				}
				if(this.objColor.BxcID == undefined){
					this.$fun.alert("Seleccione Color", "warning");
					return;
				}
				let obj = {
					Line: this.itemsColor.length+1,
					LdbID: this.LdbID,
					BxcID: this.objColor.BxcID,
					BxcColorDescription: this.objColor.BxcColorDescription,
					TypeCaliber: this.objCaliberColor.DedValue,
					TypeCaliberText: this.objCaliberColor.DedDescription,
					SecStatus : 1,
					UsrCreateID : this.$fun.getUserID(),
					SecCreate: new Date(),
					UsrUpdateID : this.$fun.getUserID(),
					SecUpdate: new Date(),
				}

				var exist = false;
				this.itemsColor.forEach((element) => {
					if(element.TypeCaliber == this.objCaliberColor.DedValue){
						this.$fun.alert("Calibre ya registrado", "warning");
						exist = true;
					}
				});

				if(!exist){
					this.itemsColor.push(obj);

					this.objCaliberColor = null;
					this.objColor = null;
					this.HexadecimalColor = "EEEE";
				}

				
				this.$refs.selecCaliberColor.focus();
			},

			clickDeleteColor(item) {
				this.itemsColor = this.itemsColor.filter(
					(x) => x.TypeCaliber != item.TypeCaliber
				);

				if(this.isEdition){
					item.SecStatus = 0;
					this.itemsColorDelete.push(item);
				}
			},
		},

		created () {
			this.getColorVariety();
		},

		mounted () {
			_sLotDiscartBrixService.list(this.lotProduction.RcfID, this.$fun.getUserID())
			.then(resp => {
				if(resp.status == 200){
					console.log('data ', resp.data);
					if(resp.data != null){
						this.isEdition = true;
						let data = resp.data;
						this.LdbID = data.LdbID;
						this.BrxNumberJabas = data.LdbNumberJabas;
						this.LdbWeight = data.LdbWeight;
						this.LdbMatureDiscart = data.LdbMatureDiscart;
						this.LdbOverweight = data.LdbOverweight;
						this.LdbColor = data.LdbColor;
						this.TypeSamplingUnit = data.TypeSamplingUnit;

						data.PrfLotDiscartBrixDetails.forEach(element => {
							element.UsrUpdateID = this.$fun.getUserID();
						});

						this.itemsBrix = data.PrfLotDiscartBrixDetails;

						data.PrfLotDiscartBrixColors.forEach(element => {
							element.UsrUpdateID = this.$fun.getUserID();
						});

						this.itemsColor = data.PrfLotDiscartBrixColors;
					}
				}
			});
		},
	}
</script>