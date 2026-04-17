<template>
	<v-card >
		<!--radio row-->
		<s-select-definition
			:def="1403"
			@getDataInitial="getDataReasonTransfer($event)" 			
			hidden
		></s-select-definition>
		<s-select-definition
			:def="1406"
			@getDataInitial="getDataTypeArrivalPoint($event)"
			hidden
		></s-select-definition>
		<s-select-definition
			:def="1407"
			@getDataInitial="getDataTypeTransport($event)"
			hidden
		></s-select-definition>

		<s-toolbar
			label="Guía de remisión"
			:save="referralGuide.RegState != 2 && referralGuide.RegState != 3 && referralGuide.RegState != 5 && referralGuide.RegState != 7"
			@save="save()"
			close
			@close="closeDialogReferral()"
			color="#E0F7F2"
		></s-toolbar>

		<v-card :disabled="referralGuide.RegState == 2 || referralGuide.RegState == 3 || referralGuide.RegState == 5 || referralGuide.RegState == 7">
			<v-col>
				
				<!-- destinatario y detalles -->
				<v-row>
					<v-col lg="3" sm="12" xs="12">
						<v-card dense outlined style="padding-bottom : 10px">
							<v-card-title style="margin-top : -10px">
								<h5>Destinatario</h5>
							</v-card-title>
							<v-card-text>
								<v-row>
									<v-col  class="s-col-form">
										<s-select-definition
											v-model="objSerie"
											return-object
											:dgr="groupGuide"
											label="Serie"
											:def="1413"
										></s-select-definition>
									</v-col>
								</v-row>
								<v-row>
									<v-col class="s-col-form">
										<s-select-definition
											label="Tipo Documento"
											:def="1036"
											:readonly="typeGuide == 2 || typeGuide == 3"
											v-model="referralGuide.TypeDocumentDestination"
										></s-select-definition>
									</v-col>
								</v-row>
								<v-row>
									<v-col class="s-col-form">
										<s-text
											label="N° Doc."
											number
											@keyupEnter="searchSunat($event, 1)"
											v-model="referralGuide.RegDocumentNumberDestination"
										></s-text>
									</v-col>
								</v-row>
								<v-row>
									<v-col class="s-col-form">
										<s-text
											label="Nombre/Razón Social"
											v-model="supplierDestination.SunName"
										></s-text>
										<v-label style="color : red" class="mt-2">
											<h5>{{ supplierDestination.SunState }}</h5>
										</v-label>
									</v-col>
								</v-row>
								<v-row>
									<v-col class="s-col-form">
										<s-text
											label="Punto Llegada"
											v-model="supplierDestination.SunAddress"
										></s-text>
									</v-col>
								</v-row>
							</v-card-text>
						</v-card>
					</v-col>
					<v-col lg="9" sm="12" xs="12">
						<v-card dense outlined>
							<v-card-title style="margin-top : -10px">
								<h5>Detalles</h5>
							</v-card-title>
							<v-card-text>
								<v-row>
									<v-col lg="2" md="12" sm="12" xs="12"  class="s-col-form">
										<s-select
											label="Tipo"
											:items="itemsTypeDetail"
											v-model="referralGuideItem.TypeDetail"
										></s-select>
									</v-col>
									<v-col lg="10" md="12" sm="12" xs="12" class="s-col-form">
										<s-textarea
											v-if="referralGuideItem.TypeDetail == 2"
											label="Descripción"
											v-model="referralGuideItem.RgdDescription"
										></s-textarea>
										<s-article
											v-if="referralGuideItem.TypeDetail == 1"
											label="Artículo"
											return-object
											@input="inputArticle($event)"
											v-model="referralGuideItem.RgdDescription"
										></s-article>
									</v-col>
									<v-col cols="1" class="s-col-form">
										<v-btn
											:disabled="typeGuide == 4"
											color="success"
											fab
											small
											@click="addReferralGuideItems()"
										>
											<v-icon> mdi-plus </v-icon>
										</v-btn>
									</v-col>
								</v-row>
								<v-row>
									<v-col class="s-col-form">
										<s-select-definition
											label="Unidad de Medida"
											:def="1206"
											clearable
											return-object
											v-model="objUnitMeasurement"
										></s-select-definition>
									</v-col>
									<v-col class="s-col-form">
										<s-text
											label="Cantidad"
											decimal
											v-model="referralGuideItem.RgdQuantity"
										></s-text>
									</v-col>
									<v-col class="s-col-form">
										<s-text
											label="Total"
											decimal
											v-model="referralGuideItem.RgdTotal"
										></s-text>
									</v-col>
								</v-row>
								<v-row>
									<v-col>
										<v-data-table
											dense
											:headers="headerDetailArticle"
											:items="referralGuideItems"
										>
											<template v-slot:item.action="{ item }">
												<v-btn
													:disabled="typeGuide == 2 || typeGuide == 3 || typeGuide == 4"
													color="error"
													x-small
													@click="deleteDetail(item)"
												>
													<v-icon x-small>fas fa-trash-alt</v-icon>
												</v-btn>
												<v-btn
													:disabled="typeGuide == 2 || typeGuide == 3"
													color="warning"
													x-small
													@click="editItemDetail(item)"
												>
													<v-icon x-small>mdi-pencil</v-icon>
												</v-btn>
											</template>
										</v-data-table>
									</v-col>
								</v-row>
							</v-card-text>
						</v-card>
					</v-col>
				</v-row>
				
				<!-- datos generales -->
				<v-row>
					<v-col>
						<v-card dense outlined style="margin-top : -15px">
							<v-card-title style="margin-top : -10px">
								<h5>Datos generales de la carga</h5>
							</v-card-title>
							<v-card-text>
								<v-row>
									<v-col lg="3" md="12" sm="12" xs="12">
										<s-date
											label="Fecha de Emision"
											v-model="referralGuide.RegDate"
										></s-date>
									</v-col>
									<v-col lg="3" sm="12" xs="12">
										<s-select-definition
											label="Unidad de medida de la carga"
											:def="1206"
											add
											v-model="referralGuide.TypeUnitMeasurement"
										></s-select-definition>
									</v-col>
									<v-col lg="3" sm="12" xs="12">
										<s-text
											label="Peso Bruto de la carga"
											decimal
											v-model="referralGuide.RegGrossWeightCargo"
										></s-text>
									</v-col>
									<v-col lg="3" sm="12" xs="12">
										<s-text
											label="Peso Neto de la carga"
											decimal
											v-model="referralGuide.RegNetWeightCargo"
										></s-text>
									</v-col>
								</v-row>
							</v-card-text>
						</v-card>
					</v-col>
				</v-row>
				
				<!-- punto de partida y llegada -->
				<v-row>
					<v-col cols="6">
						<v-card dense outlined style="margin-top : -15px">
							<v-card-title style="margin-top : -10px">
								<h5>Punto de llegada</h5>
								<v-spacer vertical></v-spacer>
								<v-btn
									x-small
									fab
									color="warning"
									@click="editArrivalPointEvent()"
								>
									<v-icon>mdi-lead-pencil</v-icon>
								</v-btn>
							</v-card-title>
							<v-card-text>
								<!-- v-if="typeGuide != 1" -->
								<!-- <v-row v-if="referralGuide.RegID == 0 || referralGuide.RegID == undefined || editArrivalPoint == true">
									<v-col class="s-col-form">
										<s-select-departament
											v-model="referralGuide.DptIDArrivalPoint"
											label="Departamento"
											full
											@input="changeDepartArrival($event)"
										></s-select-departament>
									</v-col>
									<v-col class="s-col-form">
										<s-select-province
											label="Provincia"
											v-model="referralGuide.PrvIDArrivalPoint"
											:DepartmentUbigeo="referralGuide.DptIDArrivalPoint" 
											full
											:SearchText="propaita"
										></s-select-province>
									</v-col>
									<v-col class="s-col-form">
										<s-select-district
											v-model="referralGuide.DtrIDArrivalPoint"
											:DepartmentUbigeo="referralGuide.DptIDArrivalPoint"
											:ProvinceUbigeo="referralGuide.DptIDArrivalPoint + '' + referralGuide.PrvIDArrivalPoint"
											label="Distrito"
											full
											:SearchText="dispaita"
										></s-select-district>
									</v-col>
								</v-row> -->
								<!-- v-if="referralGuide.RegID > 0 && editArrivalPoint == false" -->
								<v-row >
									<v-col class="s-col-form">
										<s-text
											label="Departamento"
											v-model="referralGuide.DptIDArrivalPointName"
											readonly
										></s-text>
									</v-col>
									<v-col class="s-col-form">
										<s-text
											label="Provincia"
											v-model="referralGuide.PrvIDArrivalPointName"
											readonly
										></s-text>
									</v-col>
									<v-col class="s-col-form">
										<s-text
											label="Distrito"
											v-model="referralGuide.DtrIDArrivalPointName"
											readonly
										></s-text>
									</v-col>
								</v-row>
								<v-row>
									<v-col class="s-col-form">
										<s-text
										v-model="referralGuide.RegAddressArrivalPoint"
										label="Dirección detallada"
										/>
									</v-col>
								</v-row>
								<v-row v-if="referralGuide.TypeTransferReason == 12 || referralGuide.TypeTransferReason == 11 || referralGuide.TypeTransferReason == 6">
									<v-col>
										<s-text
											label="Codigo de establecimiento"
											v-model="referralGuide.RegStablishmentCodeArrival"
											:maxlength="8"
										></s-text>
									</v-col>
								</v-row>
							</v-card-text>
						</v-card>
					</v-col>

					<v-col cols="6">
						<v-card dense outlined style="margin-top : -15px">
							<v-card-title style="margin-top : -10px">
								<h5>Punto de partida</h5>
								<v-spacer vertical></v-spacer>
								<v-btn
									x-small
									fab
									color="warning"
									@click="editStartPointEvent()"
								>
									<v-icon>mdi-lead-pencil</v-icon>
								</v-btn>
								<v-spacer vertical></v-spacer>
								<v-radio-group
									v-model="referralGuide.TypeStartPoint"
									row
									hide-details=""
								>
									<v-radio
										v-for="item in itemsStartPoint"
										:label="item.DedDescription"
										:value="item.DedValue"
										:key="item.DedValue"
									></v-radio>
								</v-radio-group>
							</v-card-title>
							<v-card-text>

								<!-- <v-row v-if="referralGuide.TypeStartPoint > 0 && editStartPoint == true || referralGuide.RegID == undefined">
									<v-col class="s-col-form">
										<s-select-departament
											v-model="referralGuide.DptIDStartPoint"
											label="Departamento"
											full
											@input="changeDepartStar($event)"
										></s-select-departament>
									</v-col>
									<v-col class="s-col-form">
										<s-select-province
											label="Provincia"
											v-model="referralGuide.PrvIDStartPoint"
											:DepartmentUbigeo="referralGuide.DptIDStartPoint" 
											full
										></s-select-province>
									</v-col>
									<v-col class="s-col-form">
										<s-select-district
											v-model="referralGuide.DtrIDStartPoint"
											:DepartmentUbigeo="referralGuide.DptIDStartPoint"
											:ProvinceUbigeo="referralGuide.DptIDStartPoint + '' + referralGuide.PrvIDStartPoint"
											label="Distrito"
											full
											@change="changeDistrictStar($event)"
											:SearchText="distambo"
										></s-select-district>
									</v-col>
								</v-row> -->
								<!-- v-if="referralGuide.RegID > 0 && editStartPoint == false" -->
								<v-row >
									<v-col class="s-col-form">
										<s-text
											label="Departamento"
											v-model="referralGuide.DptIDStartPointName"
											readonly
										></s-text>
									</v-col>
									<v-col class="s-col-form">
										<s-text
											label="Provincia"
											v-model="referralGuide.PrvIDStartPointName"
											readonly
										></s-text>
									</v-col>
									<v-col class="s-col-form">
										<s-text
											label="Distrito"
											v-model="referralGuide.DtrIDStartPointName"
											readonly
										></s-text>
									</v-col>
								</v-row>
								<!-- v-if="referralGuide.TypeStartPoint > 0" -->
								<v-row >
									<v-col >
										<s-text
											label="Dirección detallada"
											v-model="referralGuide.RegAddressStartPoint"
										></s-text>
									</v-col>
								</v-row>
								<v-row v-if="referralGuide.TypeTransferReason == 6">
									<v-col>
										<s-text
											label="Codigo de establecimiento"
											v-model="referralGuide.RegStablishmentCodeStart"
											:maxlength="8"
										></s-text>
									</v-col>
								</v-row>
							</v-card-text>
						</v-card>
					</v-col>
				</v-row>

				<!-- datos del transportista y observaciones generales-->
				<v-row>
					<v-col cols="12">
						<v-row>
							<v-col cols="4">
								<v-card dense>
									<v-card-title style="margin-top : -10px">
										<h5>Datos del transportista</h5>
										<v-spacer vertical></v-spacer>
										<v-radio-group
											v-model="referralGuide.TypeTransport"
											row
											hide-details=""
										>
											<v-radio
												v-for="item in itemsTypeTransport"
												:label="item.DedDescription"
												:value="item.DedValue"
												:key="item.DedValue"
											></v-radio>
										</v-radio-group>
									</v-card-title>
									<v-card-text>
										<v-row v-if="referralGuide.TypeTransport > 0">
											<v-col cols="4" class="s-col-form">
												<s-text
													label="N° Ruc"
													number
													:min="0"
													v-model="referralGuide.RegRucTransport"
													@keyupEnter="searchSunat($event, 3)"
												></s-text>
											</v-col>
											<v-col cols="8" class="s-col-form">
												<s-text
													label="Razón social"
													v-model="referralGuide.RegBusinessNameTransport"
												></s-text>
											</v-col>
										</v-row>
										<v-row v-if="referralGuide.TypeTransport > 0">
											<v-col cols="6" class="s-col-form">
												<s-text
													label="Marca Transporte"
													v-model="referralGuide.RegBrandTransport"
												></s-text>
											</v-col>
											<v-col cols="6" class="s-col-form">
												<s-text
													label="Placa Transporte"
													v-model="referralGuide.RegPlateTransport"
													:maxlength="8"
												></s-text>
											</v-col>
											<v-col cols="6" class="s-col-form">
												<!-- :readonly="typeGuide == 2 || typeGuide == 3" -->
												<s-text
													
													label="Licencia Conductor"
													v-model="referralGuide.RegDriverLicenceTransport"
													:maxlength="10"
												></s-text>
											</v-col>
											<v-col cols="6" class="s-col-form">
												<s-text
													label="Constancia de inscripción"
													v-model="referralGuide.RegConstancyInscripcionTransport"
												></s-text>
											</v-col>
											<v-col cols="6" class="s-col-form">
												<s-select-definition
													label="Tipo Documento"
													:def="1036"
													v-model="referralGuide.RegTypeDocumentTransport"
													add
												></s-select-definition>
											</v-col>
											<v-col cols="6" class="s-col-form">
												<s-text
												
													label="N° Doc"
													number
													:min="0"
													v-model="referralGuide.RegDocumentNumberTransport"
													@keyupEnter="searchSunat($event, 2)"
												></s-text>
											</v-col>
											<v-col cols="6" class="s-col-form">
												<s-text
													label="Apellidos chofer"
													v-model="referralGuide.RegLastNameDriver"
												></s-text>
											</v-col>
											<v-col cols="6" class="s-col-form">
												<s-text
													label="Nombres - chofer"
													v-model="referralGuide.RegNamesDriver"
												></s-text>
											</v-col>
										</v-row>
										<v-row>
											<v-col>
												<s-date
													label="Fecha Traslado"
													v-model="referralGuide.RegDateDeliveryTransport"
												></s-date>
											</v-col>
										</v-row>
									</v-card-text>
								</v-card>
							</v-col>
							<v-col cols="4">
								<v-card-title>
									<h5>Datos de vehículos</h5>
									<v-spacer></v-spacer>
									<v-btn
										color="primary"
										small
										@click="openDialogVehicle()"
									>
										<v-icon>mdi-plus</v-icon>{{"Agregar"}}
									</v-btn>
								</v-card-title>
								<v-card-text>
									<v-data-table
										:headers="headersVehicle"
										:items="itemsVehicle"
										dense
										hide-default-footer
									>
										<template v-slot:item.action="{item}">
											<v-btn
												color="error"
												x-small
												@click="deleteVehicle(item)"
											>
												<v-icon x-small>mdi-delete</v-icon>
											</v-btn>
										</template>
									</v-data-table>
								</v-card-text>
							</v-col>
							<v-col cols="4">
								<v-card-title>
									<h5>Datos de conductores</h5>
									<v-spacer></v-spacer>
									<v-btn
										color="primary"
										small
										@click="openDialogDriver()"
									>
										<v-icon>mdi-plus</v-icon>{{"Agregar"}}
									</v-btn>
								</v-card-title>
								<v-card-text>
									<v-data-table
										:headers="headersDriver"
										:items="itemsDriver"
										dense
										hide-default-footer
									>
										<template v-slot:item.RdrDriverName="{item}">
											{{item.RdrLastName + ' ' + item.RdrName}}
										</template>

										<template v-slot:item.action="{item}">
											<v-btn
												color="error"
												x-small
												@click="deleteDriver(item)"
											>
												<v-icon x-small>mdi-delete</v-icon>
											</v-btn>
										</template>
									</v-data-table>
								</v-card-text>
							</v-col>
						</v-row>
					</v-col>
					<v-col cols="12">
						<v-card dense outlined style="margin-top : -15px" height="155">
							<v-card-title style="margin-top : -10px">
								<h5>Observaciones Generales</h5>
							</v-card-title>
							<v-card-text>
								<v-row>
									<v-col>
										<s-textarea
											label="Observaciones"
											v-model="referralGuide.RegObservation"
										></s-textarea>
									</v-col>
								</v-row>
							</v-card-text>
						</v-card>
					</v-col>
				</v-row>

				<!-- datos de contenedor cuando es exportacion // datos del embarque -->
				<v-row v-if="referralGuide.TypeTransferReason == 12 || referralGuide.TypeTransferReason == 11">
					<v-col :cols="referralGuide.TypeTransferReason != 11 ? 12 : 8">
						<v-card dense outlined>
							<v-card-title>
								<h5>Datos de contenedor</h5>
							</v-card-title>
							<v-card-text>
								<v-row>
									<v-col class="s-col-form">
										<s-select-definition
											label="Número de Contenedor 1"
											:def="1414"
											v-model="referralGuide.RegTypeContainer1"
										></s-select-definition>
									</v-col>
									<v-col class="s-col-form">
										<s-text
											label="Contenedor 1"
											v-model="referralGuide.RegNumberContainer1"
										>
										</s-text>
									</v-col>
									<v-col class="s-col-form">
										<s-text
											label="Presinto - Contenedor 1"
											v-model="referralGuide.RegSealContainer1"
										>
										</s-text>
									</v-col>
								</v-row>
								<v-row>
									<v-col class="s-col-form">
										<s-select-definition
											label="Número de Contenedor 2"
											:def="1414"
											v-model="referralGuide.RegTypeContainer2"
										></s-select-definition>
									</v-col>
									<v-col class="s-col-form">
										<s-text
											label="Contenedor 2"
											v-model="referralGuide.RegNumberContainer2"
										>
										</s-text>
									</v-col>
									<v-col class="s-col-form">
										<s-text
											label="Presinto - Contenedor 2"
											v-model="referralGuide.RegSealContainer2"
										>
										</s-text>
									</v-col>
								</v-row>
								<v-row>
									<v-col class="s-col-form">
										<s-text
											label="Número de bultos o pallets"
											v-model="referralGuide.RegNumberLumpsPallet"
											number
											:min="1"
										>
										</s-text>
									</v-col>
								</v-row>
							</v-card-text>
						</v-card>
					</v-col>
					<v-col v-if="referralGuide.TypeTransferReason == 11" :cols="referralGuide.TypeTransferReason == 11 ? 4 : 1">
						<v-card dense outlined>
							<v-card-title>
								<h5>Datos del desembarque</h5>
							</v-card-title>
							<v-card-text>
								<v-row>
									<v-col class="s-col-form">
										<s-select-definition
											label="Tipo Desembarque"
											:def="1416"
											
											v-model="referralGuide.TypeShipment"
										>

										</s-select-definition>
									</v-col>
								</v-row>
								<v-row>
									<v-col class="s-col-form" v-if="referralGuide.TypeShipment == 1">
										<s-select-definition
											label="Puerto"
											:def="1417"
											v-model="referralGuide.TypeAirport"
										></s-select-definition>
									</v-col>
									<v-col class="s-col-form" v-if="referralGuide.TypeShipment == 2">
										<s-select-definition
											label="Aereopuerto"
											:def="1418"
											v-model="referralGuide.TypeAirport"
										></s-select-definition>
									</v-col>
								</v-row>
							</v-card-text>
						</v-card>
					</v-col>
				</v-row>


				<!-- motivo de traslado y razon de traslado -->
				<v-row>
					<v-col>
						<v-card dense outlined style="margin-top : -15px">
							<v-card-title style="margin-top : -10px">
								<h5>Motivo Traslado</h5>
							</v-card-title>
							<v-card-text>
								<v-row>
									<v-col
										v-for="item in itemsReasonTransfer"
										:key="item.DedValue"
										cols="4"
									>
										<v-radio-group
											v-model="referralGuide.TypeTransferReason"
											column
											hide-details
											style="margin-top : -30px"
										>
											<v-radio
												:label="item.DedDescription"
												color="red"
												:value="item.DedValue"
												hide-details
											></v-radio>
										</v-radio-group>
									</v-col>
								</v-row>
								<v-row v-if="referralGuide.TypeTransferReason == 13" style="margin-top : -20px">
									<v-col>
										<s-textarea
											label="Motivo"
											v-model="referralGuide.RegOtherMotive"
										></s-textarea>
									</v-col>
								</v-row>
							</v-card-text>
						</v-card>
					</v-col>
					<v-col>
						<v-card dense outlined style="margin-top : -15px">
							<v-card-title>
								<h5>Documentos Relacionados</h5>
							</v-card-title>
							<v-card-text>
								<v-row>
									<v-col>
										<s-select-definition
											label="Tipo Documento"
											:def="1410"
											v-model="objTypeDocumentRelated"
											return-object
										></s-select-definition>
									</v-col>
									<v-col>
										<s-text
											label="N° Documento"
											v-model="itemRelatedDocument.RdoNumberDocument"
										>

										</s-text>
									</v-col>
									<v-col cols="1">
										<v-btn
											color="success"
											fab
											small
											@click="addItemRelatedDocument()"
										>
											<v-icon> mdi-plus </v-icon>
										</v-btn>
									</v-col>
								</v-row>
								<v-row>
									<v-col>
										<v-data-table
											:headers="headersRelatedDocuments"
											:items="itemsRelatedDocuments"
											dense
										>
											<template v-slot:item.action="{ item }">
												<v-btn
													color="error"
													x-small
													@click="deleteItemRelatedDocument(item)"
												>
													<v-icon x-small>fas fa-trash-alt</v-icon>
												</v-btn>
											</template>
										</v-data-table>
									</v-col>
								</v-row>
							</v-card-text>
						</v-card>
					</v-col>
				</v-row>
			</v-col>
		</v-card>

		<v-dialog
			v-if="dialogEditItemDetail"
			v-model="dialogEditItemDetail"
			width="400"
		>
			<v-card>
				<v-card-title>
					<span class="text-h5">{{"Editar"}}</span>
				</v-card-title>
				<v-card-text>
					<v-container>
						<v-row>
							<v-col>
								<s-textarea
									label="Descripción"
									v-model="itemDetailEdit.RgdDescription"
								></s-textarea>
							</v-col>
						</v-row>
						<v-row>
							<v-col>
								<s-text
									label="Cantidad"
									decimal
									:min="0"
									v-model="itemDetailEdit.RgdQuantity"
								>
								</s-text>
							</v-col>
							<v-col>
								<s-text
									label="Total"
									decimal
									:min="0"
									v-model="itemDetailEdit.RgdTotal"
								>
								</s-text>
							</v-col>
						</v-row>
					</v-container>
				</v-card-text>
				<v-card-actions>
					<v-spacer>
						<v-btn
							color="blue darken-1"
							text
							@click="updateItemItemDetail()"
						>
							Guardar
						</v-btn>
						<v-btn
							color="blue darken-1"
							text
							@click="dialogEditItemDetail = false"
						>
							Cancelar
						</v-btn>
					</v-spacer>
				</v-card-actions>
			</v-card>
		</v-dialog>

		<!-- dialog vehiculo -->
		<v-dialog
			v-model="dialogVehicle"
			v-if="dialogVehicle"
			width="400"
		>
			<v-card dense>
				<v-card-title>
					<span class="text-h5">{{"Vehiculos"}}</span>
				</v-card-title>
				<v-card-text>
					<v-container>
						<v-row>
							<v-col>
								<s-text
									label="Placa"
									v-model="itemVehicle.RgvPlate"
									class="s-col-form"
									:maxlength="8"
								>
								</s-text>
							</v-col>
						</v-row>
					</v-container>
				</v-card-text>
				<v-card-actions>
					<v-spacer>
						<v-btn
							color="blue darken-1"
							text
							@click="addVehicle()"
						>
							Agregar
						</v-btn>
						<v-btn
							color="blue darken-1"
							text
							@click="dialogVehicle = false"
						>
							Cancelar
						</v-btn>
					</v-spacer>
				</v-card-actions>
			</v-card>
		</v-dialog>

		<!-- dialog conductor -->
		<v-dialog
			v-model="dialogDriver"
			v-if="dialogDriver"
			width="400"
		>
			<v-card dense>
				<v-card-title>
					<span class="text-h5">{{"Conductores"}}</span>
				</v-card-title>
				<v-card-text>
					<v-container>
						<v-row>
							<v-col class="s-col-form">
								<s-text
									label="Licencia"
									v-model="itemDriver.RdrLicense"
									class="s-col-form"
								>
								</s-text>
							</v-col>
							<v-col class="s-col-form">
								<s-select-definition
									label="Tipo Documento"
									:def="1036"
									v-model="itemDriver.TypeDocument"
								></s-select-definition>
							</v-col>
						</v-row>
						<v-row>
							<v-col class="s-col-form">
								<s-text
									label="N° Documento"
									v-model="itemDriver.RdrDocumentNumber"
									class="s-col-form"
								>
								</s-text>
							</v-col>
						</v-row>
						<v-row>
							<v-col class="s-col-form">
								<s-text
									label="Apellidos"
									v-model="itemDriver.RdrLastName"
									class="s-col-form"
								>
								</s-text>
							</v-col>
						</v-row>
						<v-row>
							<v-col class="s-col-form">
								<s-text
									label="Nombres"
									v-model="itemDriver.RdrName"
									class="s-col-form"
								>
								</s-text>
							</v-col>
						</v-row>
					</v-container>
				</v-card-text>
				<v-card-actions>
					<v-spacer>
						<v-btn
							color="blue darken-1"
							text
							@click="addDriver()"
						>
							Agregar
						</v-btn>
						<v-btn
							color="blue darken-1"
							text
							@click="dialogDriver = false"
						>
							Cancelar
						</v-btn>
					</v-spacer>
				</v-card-actions>
			</v-card>
		</v-dialog>
	</v-card>
</template>

<script>
	import SArticle from "@/components/Utils/Logistics/SArticleSearch.vue";
	import _sSunarp from "@/services/General/SearchSunarp.js"
	import _sCompany from "@/services/General/GenCompanyService.js"
	import _sParameter from "@/services/General/ParameterService.js";
	import _sReferralGuide from "@/services/Logistics/LgsReferralGuideService.js"
	

	export default {
		components: {
			SArticle,
		},

		props: {
			referralGuideSelected: {
				type: Object,
				default(rawProps){
					return {message: "hola"}
				}
			},
			typeGuide:  { 
				default: 0, 
				type: Number 
			}
		},

		data() {
			return {
				groupGuide: 0,
				dialogVehicle : false,
				headersVehicle : [
					{text: 'Tipo', value : "RgvTypeVehicleName"},
					{text: 'Placa', value : "RgvPlate"},
					{text: 'Acción', value : "action"},
				],
				itemsVehicle : [],
				itemsVehicleDelete : [],
				itemVehicle : {},
				dialogDriver : false,
				headersDriver : [
					{text: 'Tipo', value : "RdrTypeDriverName"},
					{text: 'Licencia', value : "RdrLicense"},
					{text: 'N° Doc.', value : "RdrDocumentNumber"},
					{text: 'Conductor', value : "RdrDriverName"},
					{text: 'Acción', value : "action"},
				],
				itemsDriver : [],
				itemsDriverDelete : [],
				itemDriver : {},
				objTypeDocumentRelated : {},
				headersRelatedDocuments: [
					{text: "Tipo Documento", value : "TypeDocumentName"},
					{text: "N° Documento", value : "RdoNumberDocument"},
					{text: "Acción", value : "action"},
				],
				itemsRelatedDocuments : [],
				itemRelatedDocument : {},
				dialogEditItemDetail : false,
				itemsReasonTransfer: [],
				referralGuide : {
					TypeDetail : 1,
					TypeArrivalPoint : 1,
					RegAddressStartPoint : '',
					TypeTransport : 0,
				},
				referralGuideItem : {},
				referralGuideItems : [],
				isReasonOther : false,
				isTypeDetailArticle : true,
				isTypeDetailService : false,
				headerDetailArticle : [
					{text: "Linea", value : "RgdLine"},
					{text: "Descripción", value : "RgdDescription"}, 
					{text: "Unidad de medida", value : "RgdUnitMeasurement"},
					{text: "Cantidad", value : "RgdQuantity"},
					{text: "Total", value : "RgdTotal"},
					{text: "Acción", value : "action"},
				],
				// referralGuideItems : [],
				itemsTypeDetail : [
					{ value: 1, text: 'Articulo' },
					{ value: 2, text: 'Servicio' },
				],
				supplierDestination : {},
				itemsStartPoint : [],
				itemsTypeTransport : [],
				objUnitMeasurement : {},
				objUnitMeasurementCargo : {},
				company: "",
				referralGuideItemsDelete : [],
				getDistrict : false,
				referralGuideItemsRelatedDocumentsDelete : [],
				itemDetailEdit :{},
				objSerie : {},
				editStartPoint : false,
				editArrivalPoint : false,
				dispaita: "",
				propaita: "",
				distambo: "",
				keyubigeo: 0,
				keyubigeod: 0,
			}
		},

		watch: {
			// "referralGuide.TypeStartPoint"(){
			// 	console.log("this.referralGuide.SorDirDispach", this.referralGuide.SorDirDispach)
			// 	if (this.referralGuide.TypeStartPoint == 2) {
			// 		this.referralGuide.RegAddressStartPoint = this.referralGuide.SorDirDispach;
			// 		// this.distambo = "";
			// 	}
			// 	else{
			// 		this.referralGuide.RegAddressStartPoint = this.referralGuideSelected.RegAddressStartPointBk;
					 
			// 	}
			// },
			//TypeTransferReason
			"referralGuide.TypeTransferReason"(newValue, oldValue) {
				newValue == 13 ? this.isReasonOther = true : this.isReasonOther = false;
			}, 
			"referralGuide.TypeDetail"(newValue, oldValue)
			{
				newValue == 1 ? this.isTypeDetailArticle = true : this.isTypeDetailService = false;
			}, 
			"referralGuide.TypeArrivalPoint"(newValue, oldValue)
			{
				if (this.typeGuide == 1) {
					if(newValue != 1)
					{
						//this.referralGuide.RegAddressStartPoint = '';
					}
					else
					{
						this.referralGuide.RegAddressStartPoint = this.supplierDestination.SunAddress;
					}
				}
			},   
		},

		methods: {
			changeDepartStar(depart){
				console.log("depart", depart)
				console.log("depart", this.keyubigeo)
				if (this.keyubigeo == 4) {
					
					this.distambo = "";
				} 
				this.keyubigeo += 1;
				 
			},
			changeDepartArrival(depart){
				console.log("depart arr", depart)
				console.log("depart arr propaita", this.propaita)
				console.log("depart arr keyubigeod", this.keyubigeod)
				if (this.keyubigeod == 4) {
					
					this.dispaita = "";
					this.propaita = "";
				}
				 
				this.keyubigeod += 1;
				 
			},
			openDialogDriver()
			{
				this.dialogDriver = true;
			},

			addDriver()
			{
				if(this.itemDriver.RdrLicense == "")
				{
					this.$fun.alert("Agregar licencia", "warning");
					return
				}
				this.itemDriver.SecStatus = 1;
				this.itemDriver.UsrCreateID = this.$fun.getUserID();
				this.itemDriver.UsrUpdateID = this.$fun.getUserID();
				this.itemDriver.RdrTypeDriver = 2;
				this.itemDriver.RdrTypeDriverName = 'Secundario';
				this.itemDriver.RdrID = 0;
				this.itemsDriver.push(this.itemDriver);
				this.itemDriver = {};
				this.dialogDriver = false;
			},

			deleteDriver(item)
			{
				if(item.RdrID != 0)
				{
					item.SecStatus = 0;
					item.UsrUpdateID = this.$fun.getUserID();
					this.itemsDriverDelete.push(item);
				}
				this.itemsDriver = this.itemsDriver.filter(element => {
					return element.RdrLicense != item.RdrLicense
				});
			},

			openDialogVehicle()
			{
				this.dialogVehicle = true;
			},

			addVehicle()
			{
				if(this.itemVehicle.RgvPlate == "")
				{
					this.$fun.alert("Agregar placa", "warning");
					return
				}
				this.itemVehicle.SecStatus = 1;
				this.itemVehicle.UsrCreateID = this.$fun.getUserID();
				this.itemVehicle.UsrUpdateID = this.$fun.getUserID();
				this.itemVehicle.RgvTypeVehicle = 2;
				this.itemVehicle.RgvTypeVehicleName = 'Secundario';
				this.itemVehicle.RgvID = 0;
				this.itemsVehicle.push(this.itemVehicle);
				this.itemVehicle = {};
				this.dialogVehicle = false;
			},

			deleteVehicle(item)
			{
				if(item.RgvID != 0)
				{
					item.SecStatus = 0;
					item.UsrUpdateID = this.$fun.getUserID();
					this.itemsVehicleDelete.push(item);
				}
				this.itemsVehicle = this.itemsVehicle.filter(element => {
					return element.RgvPlate != item.RgvPlate
				});
			},

			editArrivalPointEvent()
			{
				this.editArrivalPoint = !this.editArrivalPoint
			},

			editStartPointEvent()
			{
				this.editStartPoint = !this.editStartPoint
			},

			addItemRelatedDocument()
			{
				if(this.objTypeDocumentRelated.DedValue == undefined)
				{
					this.$fun.alert("Ingrese tipo de documento", "warning");
					return;
				}
				if(this.itemRelatedDocument.RdoNumberDocument == "")
				{
					this.$fun.alert("Ingrese número de documento", "warning");
					return;
				}
				this.itemRelatedDocument.RdoID = 0;
				this.itemRelatedDocument.RegID = this.referralGuide.RegID;
				this.itemRelatedDocument.SecStatus = 1;
				this.itemRelatedDocument.UsrCreateID = this.$fun.getUserID();
				this.itemRelatedDocument.UsrUpdateID = this.$fun.getUserID();
				this.itemRelatedDocument.TypeDocumentName = this.objTypeDocumentRelated.DedDescription;
				this.itemRelatedDocument.TypeDocument = this.objTypeDocumentRelated.DedValue;
				this.itemRelatedDocument.RdoLine = parseInt(this.itemsRelatedDocuments.length) + 1;
				this.itemsRelatedDocuments.push(this.itemRelatedDocument);
				this.itemRelatedDocument = {};
			},

			deleteItemRelatedDocument(item)
			{
				this.itemsRelatedDocuments = this.itemsRelatedDocuments.filter(e =>{
					return e.RdoLine != item.RdoLine;
				})
				if(item.RdoID > 0)
				{
					item.SecStatus = 0;
					item.UsrUpdateID = this.$fun.getUserID();
					this.referralGuideItemsRelatedDocumentsDelete.push(item);
				}
				

			},

			editItemDetail(item)
			{
				this.itemDetailEdit = item;
				this.dialogEditItemDetail = true;
			},

			updateItemItemDetail(item)
			{
				this.referralGuideItems.forEach(element => {
					if(element.RgdLine == this.itemDetailEdit)
					{
						element.RgdDescription = this.itemDetailEdit.RgdDescription;
						element.RgdQuantity = this.itemDetailEdit.RgdQuantity;
					}
				});
				if(this.typeGuide == 4)
				{
					this.sumTotalKilosDetail();
				}
				this.itemDetailEdit = {};
				this.dialogEditItemDetail = false;
			},

			changeDistrictStar(items)
			{
			},

			deleteDetail(item)
			{
				this.referralGuideItems = this.referralGuideItems.filter(e =>{
					return e.RgdLine != item.RgdLine;
				})
				if(item.RgdID > 0)
				{
					item.SecStatus = 0;
					item.UsrUpdateID = this.$fun.getUserID();
					this.referralGuideItemsDelete.push(item);
				}
				

			},

			initializeVariables()
			{
				// Copia profunda para evitar que las mutaciones internas del componente
				// modifiquen el objeto del padre (saleOrderSelected)
				this.referralGuide = JSON.parse(JSON.stringify(this.referralGuideSelected));
				this.TypeStartPoint = this.referralGuideSelected.TypeStartPoint;
				this.supplierDestination.SunName = this.referralGuide.RegBusinessNameDestination;
				this.supplierDestination.SunAddress = this.referralGuide.RegStartPointAddressDestination;

				// this.objUnitMeasurementCargo.DedAbbreviation = this.referralGuide.RegUnitMeasurementCargo;
			},

			getDataReasonTransfer(items) {
				this.itemsReasonTransfer = items;
			},

			validationData()
			{
				let errors = {
					error : 0,
					message : 0,
					ref : ''
				};

				if(this.referralGuide.TypeDocumentDestination == 1 && this.referralGuide.RegDocumentNumberDestination.length > 8)
				{
					errors.error = 1;
					errors.message = "Número de documento no valido para tipo de documento";
					return errors;
				}

				if(this.referralGuide.RegDocumentNumberDestination == "")
				{
					errors.error = 1;
					errors.message = "Ingrese N° Doc destinatario";
					return errors;
				};

				if(this.referralGuide.RegUnitMeasurementCargo == "")
				{
					errors.error = 1;
					errors.message = "Ingrese unidad de medida de la carga";
					return errors;
				}

				if(this.referralGuide.RegGrossWeightCargo == "")
				{
					errors.error = 1;
					errors.message = "Ingrese peso bruto de la carga";
					return errors;
				}

				if(this.referralGuide.RegAddressStartPoint == "")
				{
					errors.error = 1;
					errors.message = "Ingrese dirección de partida";
					return errors;
				}

				if(this.referralGuide.RegAddressArrivalPoint == "")
				{
					errors.error = 1;
					errors.message = "Ingrese dirección de llegada";
					return errors;
				}

				if(this.referralGuide.TypeTransport == "" || this.referralGuide.TypeTransport == 0 || this.referralGuide.TypeTransport == undefined)
				{
					errors.error = 1;
					errors.message = "Ingrese tipo de transporte";
					return errors;
				}

				if(this.referralGuide.TypeTransport == 1)
				{
					if(this.referralGuide.RegRucTransport == "")
					{
						errors.error = 1;
						errors.message = "Ingrese número de documento de transporte";
						return errors;
					}
					if(this.referralGuide.RegBusinessNameTransport == "")
					{
						errors.error = 1;
						errors.message = "Ingrese denominación/apellidos y nombres de transporte";
						return errors;
					}
				}

				if(this.referralGuide.TypeTransferReason == "" || this.referralGuide.TypeTransferReason == undefined)
				{
					errors.error = 1;
					errors.message = "Ingrese motivo de traslado";
					return errors;
				}

				if(this.referralGuide.TypeTransferReason == 13)
				{
					if(this.referralGuide.RegOtherMotive == "" || this.referralGuide.RegOtherMotive == undefined)
					{
						errors.error = 1;
						errors.message = "Ingrese otro motivo de traslado";
						return errors;
					}
				}

				if(this.referralGuide.TypeTransferReason == 12  && this.typeGuide == 1 && this.itemsRelatedDocuments.length <= 0)
				{
					errors.error = 1;
					errors.message = "Ingrese el documento relacionado";
					return errors;
				}

				if(this.referralGuide.TypeTransferReason == 12 && this.itemsRelatedDocuments.length <= 0)
				{
					errors.error = 1;
					errors.message = "Ingrese el documento relacionado";
					return errors;
				}

				/* if(this.typeGuide == 4 && this.referralGuide.RegConstancyInscripcionTransport == "") //guoa de acopio
				{
					errors.error = 1;
					errors.message = "Ingrese la constancia de inscripción";
					return errors;
				} */

				if(this.objSerie.DedValue == undefined)
				{
					errors.error = 1;
					errors.message = "Ingrese serie";
					return errors;
				}

				if(this.referralGuide.TypeTransferReason == 12)
				{
					if(this.referralGuide.RegTypeContainer1 == 1)
					{
						if(this.referralGuide.RegNumberContainer1 == "" || this.referralGuide.RegSealContainer1 == "")
						{
							errors.error = 1;
							errors.message = "Ingrese numero de contenedor1 o precinto1";
							return errors;
						}
					}
					if(this.referralGuide.RegTypeContainer1 == 3 && this.referralGuide.RegNumberLumpsPallet <= 0)
					{
						errors.error = 1;
						errors.message = "Ingrese numbero de bultos o pallets";
						return errors;
					}
				}

				/* if(this.itemsVehicle.length == 0 && this.referralGuide.TypeTransport == 2)
				{
					errors.error = 1;
					errors.message = "Ingrese datos de vehículo";
					return errors;
				}

				if(this.itemsDriver.length == 0 && this.referralGuide.TypeTransport == 2)
				{
					errors.error = 1;
					errors.message = "Ingrese datos de conductor";
					return errors;
				} */


				/* if(this.referralGuide.TypeTransferReason == 12 || this.referralGuide.TypeTransferReason == 11 && this.referralGuide.RegStablishmentCodeArrival == "")
				{
					errors.error = 1;
					errors.message = "Ingrese codigo de establecimiento de llegada";
					return errors;
				} */

				if(this.referralGuideItems.length == 0)
				{
					errors.error = 1;
					errors.message = "Ingrese detalles de la guía";
					return errors;
				}

				return errors;
			},

			save()
			{
				var errors = this.validationData();
				if(errors.error > 0)
				{
					this.$fun.alert(errors.message, "warning");
					return;
				}
				this.referralGuide.RegSerie = this.objSerie.DedDescription;
				this.referralGuide.TypeGuide = this.typeGuide;
				this.referralGuide.RgdUnitMeasurementCargo = this.objUnitMeasurementCargo.DedAbbreviation;
				this.referralGuide.RegBusinessNameDestination = this.supplierDestination.SunName;
				this.referralGuide.RegStartPointAddressDestination = this.supplierDestination.SunAddress;
				this.referralGuide.SecStatus = 1;
				this.referralGuide.UsrCreateID = this.$fun.getUserID();
				this.referralGuide.UsrUpdateID = this.$fun.getUserID();
				let detalles = this.referralGuideItems;
				detalles.push(...this.referralGuideItemsDelete)
				let relatedDocuments = this.itemsRelatedDocuments;
				let vehicles = this.itemsVehicle;
				vehicles.push(...this.itemsVehicleDelete);
				let drivers = this.itemsDriver;
				drivers.push(...this.itemsDriverDelete);
				relatedDocuments.push(...this.referralGuideItemsRelatedDocumentsDelete);
				this.referralGuide.LgsReferralGuideDetails = detalles;
				this.referralGuide.LgsReferralGuideRelatedDocuments = relatedDocuments;
				this.referralGuide.LgsReferralGuideVehicles = vehicles;
				this.referralGuide.LgsReferralGuideDrivers = drivers;

				console.log("saveeeeee ", this.referralGuide);

				this.$fun.alert("¿Seguro de guardar?", "question")
				.then(r => {
					if(r.value)
					{
						console.log('saveeee ', this.referralGuide);
						_sReferralGuide
						.save(this.referralGuide, this.$fun.getUserID())
						.then(resp => {
							if(resp.status == 200)
							{
								this.$fun.alert("Guía generada correctamente", "success");
								this.$emit("closeDialogReferral");
								return;
							}
						});
					}
				})
				
			},

			closeDialogReferral()
			{
				this.$emit("closeDialogReferral");
			},

			inputArticle(item)
			{
				
			},

			addReferralGuideItems()
			{
				if(this.referralGuideItem.RgdDescription == "" || this.referralGuideItem.RgdDescription == undefined)
				{
					this.$fun.alert("Ingrese descripción");
					return;
				}
				if(this.referralGuideItem.TypeDetail == 1)
				{
					this.referralGuideItem.RgdDescription = this.referralGuideItem.RgdDescription.ArtName;
				}
				this.referralGuideItem.RgdUnitMeasurement = this.objUnitMeasurement.DedAbbreviation;
				this.referralGuideItem.TypeUnitMeasurement = this.objUnitMeasurement.DedValue;
				
				if(this.referralGuideItem.RgdUnitMeasurement == "" || this.referralGuideItem.RgdUnitMeasurement == null)
				{
					this.$fun.alert("Ingrese Unidad de medida");
					return;
				}

				if(this.referralGuideItem.RgdQuantity <= 0)
				{
					this.$fun.alert("Ingrese Cantidad");
					return;
				}

				if(this.referralGuideItem.RgdTotal <= 0)
				{
					this.$fun.alert("Ingrese Total");
					return;
				}

				this.referralGuideItem.SecStatus = 1;
				this.referralGuideItem.RegID = this.referralGuide.RegID;
				this.referralGuideItem.UsrCreateID = this.$fun.getUserID();
				this.referralGuideItem.UsrUpdateID = this.$fun.getUserID();
				this.referralGuideItems.push(this.referralGuideItem);
				this.referralGuideItem = {};
			},

			sumTotalKilosDetail()
			{
				if(this.typeGuide == 4)
				{
					this.referralGuide.RegNetWeightCargo = 0;
					this.referralGuideItems.forEach(element => {
						console.log('elementelementelementelement ', element);
						this.referralGuide.RegNetWeightCargo = parseFloat(this.referralGuide.RegNetWeightCargo) + parseFloat(element.RgdTotal == undefined ? 0 : element.RgdTotal);
					});
					
				}
			},

			searchSunat(documentNumber, typesearch)
			{
				if(typesearch == 1)
				{
					if(documentNumber != "")
					{
						_sSunarp
						.Search(documentNumber, this.$fun.getUserID())
						.then(resp => {
							if(resp.status == 200)
							{
								this.supplierDestination = resp.data;
								//this.referralGuide.RegAddressStartPoint = resp.data.SunAddress;
								
							}
						})
					}
				}
				
				if(typesearch == 2)
				{
					if(documentNumber != "")
					{
						_sSunarp
						.Search(documentNumber, this.$fun.getUserID())
						.then(resp => {
							if(resp.status == 200)
							{
								this.referralGuide.RegNamesDriver = resp.data.SunNames;
								this.referralGuide.RegLastNameDriver = resp.data.SunFatherName + ' ' + resp.data.SunMotherName;
							}
						})
					}
				}

				if(typesearch == 3)
				{
					if(this.referralGuide.RegRucTransport != "")
					{
						_sSunarp
						.Search(documentNumber, this.$fun.getUserID())
						.then(resp => {
							if(resp.status == 200)
							{
								this.referralGuide.RegBusinessNameTransport = resp.data.SunName;
							}
						})
					}
				}
			},

			getCompany()
			{
				let a = {
						PrmName: "SunshineRuc"
					};
						
					_sParameter
					.search(a, this.$fun.getUserID())
					.then((r) => {
						var SunshineRuc = r.data.PrmValue;

						if(SunshineRuc != "")
						{
							_sCompany
							.searchbyruc(SunshineRuc, this.$fun.getUserID())
							.then(resp => {
								if(resp.status == 200)
								{
									this.company = resp.data;

									if (this.typeGuide == 2 || this.typeGuide == 3 || this.typeGuide == 4) {
										this.referralGuide.TypeDocumentDestination = 3;//RUC
										this.referralGuide.RegDocumentNumberDestination = this.company.CpyRuc;
										this.supplierDestination.SunName = this.company.CpyBusinessName; 
										this.supplierDestination.SunAddress = this.company.CpyAddress;
										if(this.typeGuide != 5)
										{
											this.referralGuide.RegAddressArrivalPoint = this.company.CpyAddress;
										}
										
									}
								}
							});
						}
					});
				
			},

			getDataTypeArrivalPoint(items)
			{
				this.itemsStartPoint = items;
			},

			getDataTypeTransport(items)
			{
				this.itemsTypeTransport = items;
			}

		},

		created () {
			
			var areId = 0
			var areAlow = this.$fun.getSecurity().AreasAllow
			if (areAlow.length > 0) {
				var areId = areAlow[0].AreID;
			}
			if (areId == 7) {
				this.groupGuide = 67
			}
			if (areId == 9) {
				this.groupGuide = 68
			}
			if (areId == 73) {
				this.groupGuide = 66
			}
 
			if (this.typeGuide == 5) {
				this.groupGuide = 68
			}
			console.log("this.groupGuide", this.groupGuide)
			this.getCompany();
			this.initializeVariables();

			
		},
		mounted(){
			console.log("referralGuideSelected" , this.referralGuideSelected)
			console.log("this.typeGuide" , this.typeGuide)

			this.referralGuideItems = this.referralGuideSelected.referralGuideItems;
			this.itemsRelatedDocuments = this.referralGuideSelected.itemsRelatedDocuments != undefined ? this.referralGuideSelected.itemsRelatedDocuments : [];
			this.itemsVehicle = this.referralGuideSelected.LgsReferralGuideVehicles != undefined ? this.referralGuideSelected.LgsReferralGuideVehicles : [];
			this.itemsDriver = this.referralGuideSelected.LgsReferralGuideDrivers != undefined ? this.referralGuideSelected.LgsReferralGuideDrivers : [];
			
			this.objSerie = this.referralGuideSelected.objSerie;
			this.referralGuide.TypeShipment = this.referralGuideSelected.TypeShipment;
			//this.referralGuideSelected.DtrIDStartPointOriginal;
			if(this.typeGuide == 4)
			{
				this.referralGuide.RegPlateTransport = this.referralGuideSelected.VehPlate;
				this.referralGuide.RegDriverLicenceTransport = this.referralGuideSelected.NpdDocumentNumberDriver;
				this.referralGuide.RegDocumentNumberTransport = this.referralGuideSelected.PrsDocumentNumberDriver;
				this.referralGuide.RegNamesDriver = this.referralGuideSelected.NpdFullNameDriver;
				this.referralGuide.TypeTransferReason = 13;
			}
			if (this.typeGuide == 2 || this.typeGuide == 3) {

				this.referralGuide.TypeTransferReason = 13;
				// this.referralGuide.TypeStartPoint = 1;
				this.referralGuide.TypeTransport = 1;
				

				//this.referralGuide.DptIDArrivalPoint = "20";
				// this.referralGuide.PrvIDArrivalPoint = "01";
				// this.referralGuide.DtrIDArrivalPoint = "14";
				
			
				// this.SunAddress = this.company.CpyRuc;

				
				// PrsDocumentNumberDriver  
				// 	NpdFullNameDriver 
				// 	NpdDocumentNumberDriver 
				this.referralGuide.RegPlateTransport = this.referralGuideSelected.VehPlate;
				this.referralGuide.RegDriverLicenceTransport = this.referralGuideSelected.NpdDocumentNumberDriver;
				this.referralGuide.RegDocumentNumberTransport = this.referralGuideSelected.PrsDocumentNumberDriver;
				this.referralGuide.RegNamesDriver = this.referralGuideSelected.NpdFullNameDriver;
			}
			console.log('datos traidos ',this.referralGuide.DtrIDStartPoint, this.referralGuide);


			this.referralGuide.TypeUnitMeasurement = 3;
			this.referralGuide.TypeTransferReason = 12;


			//agregamos la DAM 
			if(this.referralGuideSelected.SorDam != null)
			{ 
				this.itemRelatedDocument.RdoNumberDocument = this.referralGuideSelected.SorDam;
				this.itemRelatedDocument.RdoID = 0;
				this.itemRelatedDocument.RegID = this.referralGuide.RegID;
				this.itemRelatedDocument.SecStatus = 1;
				this.itemRelatedDocument.UsrCreateID = this.$fun.getUserID();
				this.itemRelatedDocument.UsrUpdateID = this.$fun.getUserID();
				this.itemRelatedDocument.TypeDocumentName = "DAM";
				this.itemRelatedDocument.TypeDocument = 50;
				this.itemRelatedDocument.RdoLine = parseInt(this.itemsRelatedDocuments.length) + 1;
				this.itemsRelatedDocuments.push(this.itemRelatedDocument);
				this.itemRelatedDocument = {};
			}

			this.referralGuide.RegNumberLumpsPallet = this.referralGuideSelected.SorQuantityBox;
			this.referralGuide.RegNumberContainer1 = this.referralGuideSelected.SorNumberContainer;
			this.referralGuide.RegSealContainer1 = this.referralGuideSelected.SorSealAduana;

 

			//PLACA SECUNDARIA
			if(this.referralGuideSelected.SorPlateVehicle != null)
			{
				 
				this.itemVehicle.RgvPlate = this.referralGuideSelected.SorPlateVehicle;
				this.itemVehicle.SecStatus = 1;
				this.itemVehicle.UsrCreateID = this.$fun.getUserID();
				this.itemVehicle.UsrUpdateID = this.$fun.getUserID();
				this.itemVehicle.RgvTypeVehicle = 2;
				this.itemVehicle.RgvTypeVehicleName = 'Secundario';
				this.itemVehicle.RgvID = 0;
				this.itemsVehicle.push(this.itemVehicle);
				this.itemVehicle = {};
			}

			this.referralGuide.TypeTransport = 1;
			this.referralGuide.TypeStartPoint = 1;
			this.referralGuide.RegAddressStartPoint = this.referralGuide.SorDirDispach;
			console.log("this.referralGuide levantando", this.referralGuide)  
		},
	}
</script>
