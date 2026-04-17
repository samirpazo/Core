<template>
	<div>
		<v-stepper v-model="stageTransfer">
			<v-stepper-header>
				<v-stepper-step
					:complete="stageTransfer > 1"
					step="1"
				>
					{{ "Información - " + CttName }}
				</v-stepper-step>
				<v-divider></v-divider>
				<v-stepper-step
					:complete="stageTransfer > 2"
					step="2"
				>
					Mesas
				</v-stepper-step>
			</v-stepper-header>

			<v-stepper-items>
				<v-stepper-content step="1">
					<v-card style="margin-top: -5px;">
						<v-card-subtitle>
							<v-row>
								<v-col>
									{{ "Muñecos en proceso" }}
								</v-col>
								<v-spacer></v-spacer>
								<v-btn
									fab
									x-small
									color="primary"
									@click="stageTransfer = 2"
									v-if="dollTransfer > 0"
								>
									<v-icon>mdi-arrow-right-bold-box-outline</v-icon>
								</v-btn>
							</v-row>
						</v-card-subtitle>
						<v-card-text>
							<v-row align="center">
								<v-col
									v-for="jaba in dolls"
									:key="jaba.DlpID"
									align="center"
								>
									<v-card width="160" height="270">
										<v-card-title>
											<v-row>
												<v-col>
													{{ jaba.DlpID }}
												</v-col>
												<v-spacer></v-spacer>
												<v-radio-group
													v-model="dollTransfer"
													style="margin-top: 5px;
													margin-right: -9px;"
													hide-details
												>
													<v-radio
														:value="jaba.DlpID"
													></v-radio>
												</v-radio-group>
											</v-row>
											
											
										</v-card-title>
										<v-card-subtitle>
											{{  "N° Jabas : "+ jaba.DlpQuantity+ " - " +"N° Pallet" + jaba.NPallet + " - " +  jaba.DlpJuliano + " - " + jaba.TypeSelectionFrozenName + " - " + jaba.TypeFrozenCategoryName}}
										</v-card-subtitle>
										<v-card-text>
											<v-img style="mix-blend-mode: multiply;"
												src="./../../../../public/static/jabamuneco.jpg"
											></v-img>
										</v-card-text>
										<v-chip
											class="ma-2"
											color="red"
											text-color="white"
										>
											{{ jaba.DlpCodBase}}
										</v-chip>
									</v-card>
									
								</v-col>
							</v-row>
						</v-card-text>
						<v-card-actions>
							<v-btn
								color="orange"
								@click="CloseDialogInfoTable()"
								dark
								>
								Cancelar
							</v-btn>
							<v-spacer></v-spacer>
							<v-btn
								color="success"
								@click=" ShowViewDetails()"
								dark
							>
								Ver más
								<v-icon>{{ showMore ? 'mdi-chevron-up' : 'mdi-chevron-down' }}</v-icon>
							</v-btn>
						</v-card-actions>
						<v-expand-transition>
							<div v-show="showMore">
								<v-divider></v-divider>
								<v-card-subtitle>
									{{ "Ultimos 10 Muñecos procesados" }}
								</v-card-subtitle>
								<v-card-text>
									<v-data-table
										dense
										:headers="headerDoll"
										:items="detailsDoll"
										hide-default-footer
									></v-data-table>
								</v-card-text>
							</div>
						</v-expand-transition>
					</v-card>
				</v-stepper-content>

				<v-stepper-content step="2">
					<v-card style="margin-top: -10px;">
						<v-card-text>
							<v-row>
								<v-col>
									<s-text
										label="Cantidad jabas"
										number
										v-model="QuantityJabasTransfer"
										:min="1"
										:max="4"
									></s-text>
								</v-col>
							</v-row>
							<v-row>
								<v-col>
									<s-text
										label="Numero de Base"
										number
										v-model="itemHead.DlpCodBase"
										ref="txtDlpCodBase"
										:min="1"
										v-if="mDlpCodBase"	
									></s-text>
								</v-col>
							</v-row>
							<v-row v-if="ItemSelect == 'Store'">
								<!-- <v-col cols="12">
									<s-select-definition
										label="Estado" 
										:def="1562"
										v-model="itemObservation.DlpStatusObservation"
									></s-select-definition>
								</v-col> -->
								<v-col cols="12">
									<s-select-definition
										label="Tipo de descarte"
										:def="1440"
										v-model="itemObservation.DlpTypeDiscard"
									></s-select-definition>
								</v-col>
							</v-row>
							<v-row>
								<v-col>
									<v-tabs v-model="ItemSelect">
										<v-tab href="#Lines">Líneas</v-tab>
										<v-tab href="#Store">Almacén</v-tab>
										<v-tab href="#SelectGreen" v-if="selectGreen">Selección de Verde</v-tab>
										<v-tab href="#TransferDiscard" v-if="selectDiscard">
											Descarte
										</v-tab>
									</v-tabs>
									<v-tabs-items v-model="ItemSelect">
										<v-tab-item :value="'Lines'">
											<tables-line
												v-if="refreshTabs"
												:filter="filter"
												style="margin-top: 15px;"
												@emitTable="emitTable($event)"
											></tables-line>
										</v-tab-item>
										<v-tab-item :value="'Store'">
											<send-doll
												:DlpTypeDiscard="itemObservation.DlpTypeDiscard"
												v-if="refreshTabs"
												@emitLocation="emitLocation($event)"
												@emitInvalidSelection="clearSelection"
											>
											</send-doll>
										</v-tab-item>
										<!-- <v-tab-item :value="'SelectGreen'">
											<v-container>
												<v-row>
													<v-col cols="12" md="4">
														<s-text label="Peso" decimal :min="0" v-model="itemObservation.DlpWeight"></s-text>
													</v-col>
												</v-row>
											</v-container>
										</v-tab-item> -->
										
										<v-tab-item :value="'TransferDiscard'">
											<v-container>
												<v-row>
													<v-col cols="12">
														<v-card outlined class="pa-3 grey lighten-5">
															<v-card-title class="text-h6 pb-2">
																<v-icon color="info" class="mr-2">mdi-information-outline</v-icon>
																Resumen de la transferencia
															</v-card-title>
															<v-divider class="mb-3"></v-divider>
															<v-row no-gutters>
																<v-col cols="6">
																	<div class="text-subtitle-2 grey--text">Cantidad de jabas:</div>
																	<div class="text-h6 primary--text">{{ QuantityJabasTransfer }}</div>
																</v-col>
																<v-col cols="6">
																	<div class="text-subtitle-2 grey--text">Destino:</div>
																	<div class="text-h6 error--text">Descarte</div>
																</v-col>
															</v-row>
														</v-card>
													</v-col>
												</v-row>
											</v-container>
										</v-tab-item>
									</v-tabs-items>
								</v-col>
							</v-row>
						</v-card-text>
						<v-card-actions>
							<v-btn
								color="orange"
								@click="stageTransfer = 1"
								dark
							>
								<v-icon left>mdi-cancel</v-icon>
								Cancelar
							</v-btn>
							<v-spacer></v-spacer>
							<v-btn
								color="success"
								@click="DollTransferAction()"
							>
								<v-icon left>mdi-check</v-icon>
								Guardar
							</v-btn>
						</v-card-actions>
					</v-card>
				</v-stepper-content>
			</v-stepper-items>
		</v-stepper>
		<!-- <v-card dense outlined>
			<v-card-title>
				<h4>{{ "Información - " + table.CttName }}</h4>
			</v-card-title>
			<v-card-subtitle>
				<v-row>
					<v-col>
						{{ "Muñecos en proceso" }}
					</v-col>
					<v-spacer></v-spacer>
					<v-btn
						fab
						x-small
						color="primary"
						@click="DollTransferAction()"
						v-if="dollTransfer > 0"
					>
						<v-icon>mdi-arrow-right-bold-box-outline</v-icon>
					</v-btn>
				</v-row>
			</v-card-subtitle>
			<v-card-text>
				<v-row align="center">
					<v-col
						v-for="jaba in dolls"
						:key="jaba.DlpID"
						align="center"
					>
						<v-card width="120">
							<v-card-title>
								<v-row>
									<v-col>
										{{ jaba.DlpID }}
									</v-col>
									<v-spacer></v-spacer>
									<v-radio-group
										v-model="dollTransfer"
										style="margin-top: 5px;
										margin-right: -9px;"
										hide-details
									>
										<v-radio
											:value="jaba.DlpID"
										></v-radio>
									</v-radio-group>
								</v-row>
								
								
							</v-card-title>
							<v-card-text>
								<v-img
									src="./../../../../public/static/jabamuneco.jpg"
								></v-img>
							</v-card-text>
						</v-card>
					</v-col>
				</v-row>
			</v-card-text>
			<v-card-actions>
				<v-btn
					color="orange"
					text
					@click="CloseDialogInfoTable()"
				>
					Cancelar
				</v-btn>
			</v-card-actions>
		</v-card>
		<v-card dense outlined>
			<v-card-subtitle>
				{{ "Ultimos 10 Muñecos procesados" }}
			</v-card-subtitle>
			<v-card-text>
				<v-data-table
					dense
					:headers="headerDoll"
					hide-default-footer
				></v-data-table>
			</v-card-text>
		</v-card> -->
	</div>
</template>

<script>
	import _dollTableService from "@/services/FrozenProduction/FrzDollTableService.js";
 	import SendDoll from '../ArmedDoll/SendDollNew.vue';
	import TablesLine from '@/components/FrozenProduction/Aconditionado/TablesLine.vue';
	import _armedDoolService from '@/services/FrozenProduction/ArmedDollService';
	import _sFrzSelectionGreen from "@/services/FrozenProduction/FrzSelectionGreen";
	
	export default {
		// props: {
		// 	table: {
		// 		type: Object,
		// 		default: null
		// 	},
		// },
		props: {
			dolls: {
				type: Array,
				default: null
			},
			CttName: {
				type: String,
				default: ""
			},
			IsTransfer: {
				type: Number,
				default: 1
			},
		    filter: {
				type: Object,
				dafult: null
			},
			CttID: 0,
			mDlpCodBase:{ default :false },
			
		},
		components: {
			TablesLine, SendDoll
		},

		data() {
			return {
				selectGreen: true,
				selectDiscard: false,
				refreshTabs: true,
				stageTransfer: 1,
				showMore: false,
				// dolls: [],
				headerDoll : [
					{text: "ID", value: "DlpID"},
					{text: "N° Pallet", value:"NPallet"},
					{text: "Juliano", value: "DtbJuliano"},
					{text: "Jabas", value: "DlpQuantity"},
					{text: "Categoria", value: "TypeFrozenCategoryName"},
					{text: "Seleccion", value: "TypeSelectionFrozenName"},
					{text: "Periodo", value: "PchID"},
				],
				dollTransfer: 0,
				dollSelectTransfer: {},
				QuantityJabasTransfer: 0,
				tableSelect: {},
				detailsDoll:[],
				itemHead: {},
				itemObservation: {
					// DlpStatusObservation: 1,
					DlpTypeDiscard: 3,
					DlpWeight: 0
				},
				ItemSelect: "tab-Funciones",
				componentKey: 0,
				TypeSend: 0
			}
		},

		watch: {
			stageTransfer() {
				if(this.stageTransfer == 2)
				{
					this.dollSelectTransfer = this.dolls.find(element => element.DlpID == this.dollTransfer);
					if(this.dollSelectTransfer != null)
					{
						this.QuantityJabasTransfer = this.dollSelectTransfer.DlpQuantity;
						this.itemHead.DlpCodBase = this.dollSelectTransfer.DlpCodBase;
					}
				}
			},
			// 'itemObservation.DlpStatusObservation'(){
			// 	if(this.itemObservation.DlpStatusObservation == 2)
			// 	{
			// 		this.itemObservation.DlpTypeDiscard = null
			// 	}
			// },
			ItemSelect(val) {
				console.log('val', val);
				this.resetSelect();
				if(val == "Store"){
					if(this.dolls.length > 0){
						// console.log('this.dolls[0]', this.dolls[0].DlpStatusObservation, this.dolls[0].DlpTypeDiscard);
						// this.itemObservation.DlpStatusObservation = this.dolls[0].DlpStatusObservation || 1;
						this.itemObservation.DlpTypeDiscard = this.dolls[0].DlpTypeDiscard || 3;
					}
				}

				if(val == "SelectGreen"){
					this.TypeSend = 3;
				}
				else if(val == "TransferDiscard"){
					console.log('val SelectDiscard', val);
					this.TypeSend = 4;
				}
			}
		},

		methods: {
			emitTable(table)
			{
				this.tableSelect = table;
				this.TypeSend = 1;//envio lineas
				
			},
			emitLocation(Location){
				this.TypeSend = 2;
				console.log('emitLocation', this.TypeSend, this.dollTransfer);
				this.tableSelect = Location;
				// this.tableSelect.forEach( r => {
				this.dollSelectTransfer.DlpCol = this.tableSelect.item.DedDescription;
				this.dollSelectTransfer.DlpRow = this.tableSelect.item2.DedDescription;
				this.dollSelectTransfer.DlpID = this.dollTransfer;
				// });
				//envio almacen
				
			},
			clearSelection() {
				this.TypeSend = 0;
				this.tableSelect = {};
				this.dollSelectTransfer = {};

				console.log('clearSelection', this.TypeSend);
			},
			resetSelect() {
				this.TypeSend = 0;
				// this.tableSelect = {};
				// this.dollSelectTransfer = {};
				this.itemObservation = {
					// DlpStatusObservation: 1,
					DlpTypeDiscard: 3,
					DlpWeight: 0
				};
				this.refreshTabs = false;
				setTimeout(() => this.refreshTabs = true, 0);
			},

			CloseDialogInfoTable() {
				this.$emit("CloseDialogInfoTable")
			},
			refreshlines() {
				this.$emit("refreshlines");
			},

			async GetDollByTable() {
				try {
					const { data, status } = await _dollTableService.list({
						CttID: this.CttID,
						ClpID: this.filter.ClpID,
						DtbStatus: 2
					}, this.$fun.getUserID());

					if (status === 200) {
						this.detailsDoll = data;
					}
				} catch (error) {
					console.error("Failed to fetch doll details:", error);
				}
			},

			DollTransferAction()
			{
				console.log("this.TypeSend", this.TypeSend);
				if(this.QuantityJabasTransfer == 0 || this.QuantityJabasTransfer == "")
				{
					this.$fun.alert("El numero de jabas debe ser mayor a 0","warning");
					return;
				}

				if(this.TypeSend == 0){
					this.$fun.alert("Debe seleccionar un destino","warning");
					return;
				}

				// if(this.TypeSend == 3){
				// 	if(!this.itemObservation.DlpWeight || this.itemObservation.DlpWeight == 0){
				// 		this.$fun.alert("El peso debe ser mayor a 0","warning");
				// 		return;
				// 	}
				// }

				console.log('this.dolls[0]', this.dolls[0]);

				this.$fun.alert("¿Seguro de transferir?", "question")
				.then(r =>{
					if(r.value)
					{
						console.log(this.TypeSend, this.tableSelect);
						if(this.TypeSend == 1)
						{		
							if(this.itemHead.DlpCodBase == ''){
								this.$fun.alert("Ingrese codigo de base","warning");
								this.$refs.txtDlpCodBase.focus();
								return
							}
							
							// if(this.tableSelect.CttID == undefined )
							// {
							// 	this.$fun.alert("Error no se permite mover,No se ha selecionado una Estación de Trabajo","warning");
							// 	return;
							// }				
							this.stageTransfer = 2;
							Object.assign(this.dollSelectTransfer, this.tableSelect)
							this.dollSelectTransfer.IsTransfer = this.IsTransfer;
							this.dollSelectTransfer.DlpQuantity = this.QuantityJabasTransfer;
							this.dollSelectTransfer.DlpIDTransfer = this.dollSelectTransfer.DlpID;
							this.dollSelectTransfer.CttIDTransfer =  this.CttID //this.dollSelectTransfer.CttID; // this.CttID
							this.dollSelectTransfer.UsrCreateID = this.$fun.getUserID();
							this.dollSelectTransfer.UsrUpdateID = this.$fun.getUserID();
							this.dollSelectTransfer.DtbID = 0;
							this.dollSelectTransfer.ClpIDX = this.tableSelect.ClpID; // this.filter.ClpID; //this.tableSelect.ClpID;
							this.dollSelectTransfer.ClpIDOrigin =this.filter.ClpID;
							this.dollSelectTransfer.DlpCodBase = this.itemHead.DlpCodBase;
							
							console.log("Data que me interesa:",this.dollSelectTransfer);
							//  return
							_dollTableService
							.save(this.dollSelectTransfer, this.$fun.getUserID())
							.then(resp => {
								if(resp.status == 200)
								{
									this.$fun.alert("Transferido Correctamente", "success");
									this.ClearFormTransfer();
									this.CloseDialogInfoTable();

									this.RefreshStore();
									this.refreshlines();
								}
							})
						}
						else if(this.TypeSend == 2){
							
							let processInitialData = localStorage.getItem('processInitialData');
							processInitialData = JSON.parse(processInitialData);

							this.dollSelectTransfer.DlpQuantity = this.QuantityJabasTransfer;
							this.dollSelectTransfer.UsrCreateID = this.$fun.getUserID();
							this.dollSelectTransfer.UsrUpdateID = this.$fun.getUserID();
							// this.dollSelectTransfer.DlpStatusObservation = this.itemObservation.DlpStatusObservation;
							this.dollSelectTransfer.DlpTypeDiscard = this.itemObservation.DlpTypeDiscard;

							this.dollSelectTransfer.TrnID = processInitialData.TrnID;
							this.dollSelectTransfer.TypeCultive = processInitialData.TypeCultive;
							this.dollSelectTransfer.LncID = processInitialData.LncID;
							this.dollSelectTransfer.DeleteRow = 0;

							console.log(this.dollSelectTransfer);
							_armedDoolService.savePosition( this.dollSelectTransfer, this.$fun.getUserID())
							.then((r) => {

								if (r.status == 200) {
									this.$fun.alert("Guardado correctamente", "success");	
									this.ClearFormTransfer();
									this.CloseDialogInfoTable();
									this.RefreshStore();
									this.refreshlines();
								}
							})    
						}
						else if(this.TypeSend == 3){
							let data = this.dolls.length > 0 ? this.dolls[0] : null;
							if(data == null){
								this.$fun.alert("Error, algo salio mal","warning");
								return
							}
							let item = {
								QuantityJaba: data.DlpQuantity,
								WeightJaba: data.AverageWeightJabaN, //this.itemObservation.DlpWeight,
								TrnID: data.TrnID,
								ClpID: data.ClpID,
								TypeCultive: data.TypeCultive,
								FsgTypeDiscart: data.DlpTypeDiscard,
								TypeSelectionFrozen: data.TypeSelectionFrozen,
								TypeFrozenCategory: data.TypeFrozenCategory,
								TypeCrop: data.TypeCrop,
								LncID: data.LncID,
								VrtID: data.VrtID,
								RcfID: data.RcfID,
							};
							_sFrzSelectionGreen.save(item, this.$fun.getUserID())
							.then(resp => {
								if(resp.status == 200)
								{
									this.$fun.alert("Registrado en Selección Verde Correctamente", "success");

									let itemStore = {
										DlpQuantity: this.QuantityJabasTransfer,
										DlpID: data.DlpID,
										UsrCreateID: this.$fun.getUserID(),
										UsrUpdateID: this.$fun.getUserID(),
										DlpCodBase: data.DlpCodBase,
										DlpCol: data.DlpCol,
										DlpRow: data.DlpRow,
										LncID: data.LncID,
										// DlpStatusObservation: data.DlpStatusObservation,
										DlpTypeDiscard: data.DlpTypeDiscard,
										DeleteRow: 1
									}

									_armedDoolService.savePosition( itemStore, this.$fun.getUserID())
									.then((r) => {

										if (r.status == 200) {
											this.$fun.alert("Guardado correctamente", "success");	
											this.ClearFormTransfer();
											this.CloseDialogInfoTable();
											this.RefreshStore();
											this.refreshlines();
										}
									})
								}
							})
						}
						else if(this.TypeSend == 4){
							
							this.dollSelectTransfer.DlpQuantity = this.QuantityJabasTransfer;
							this.dollSelectTransfer.UsrCreateID = this.$fun.getUserID();
							this.dollSelectTransfer.UsrUpdateID = this.$fun.getUserID();
							this.dollSelectTransfer.DeleteRow = 0;
							console.log("this.dollSelectTransfer", this.dollSelectTransfer);

							_armedDoolService.saveDiscard(this.dollSelectTransfer, this.$fun.getUserID())
							.then(resp => {
								if(resp.status == 200)
								{
									this.$fun.alert("Transferido Correctamente", "success");
									this.ClearFormTransfer();
									this.CloseDialogInfoTable();
									this.RefreshStore();
								}
							})
						}
					}
				});
			},

			ClearFormTransfer()
			{
				this.dollSelectTransfer = {};
				this.QuantityJabasTransfer = 0;
				this.dollTransfer = 0;
				this.tableSelect = {};
				this.stageTransfer = 1;
			},

			ShowViewDetails()
			{
				if(this.showMore)
				{
					this.showMore = false;
				}else{
					this.showMore = true;
					this.GetDollByTable();
				}
				
			},
			RefreshStore(){
				this.$emit('RefreshStore');
				
			},


		},

		mounted () {
			// this.GetDollByTable();
			console.log("this.dolls", this.dolls[0]);
			if (this.$route.path === '/produccioncongelados/FrzCtnLinesProcess') {
				this.selectGreen = false;
			}
			if (this.$route.path === '/produccioncongelados/armarmuneco' && this.dolls[0].DlpTypeDiscard == 2) {
				this.selectDiscard = true;
				this.selectGreen = false;
			}
		},
		created()
		{			
			
			
		},
		
	}
</script>