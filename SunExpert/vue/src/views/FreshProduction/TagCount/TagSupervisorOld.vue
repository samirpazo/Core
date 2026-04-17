<template>
	<div>
		<v-col cols="12">
			<v-card>
				<v-card-actions>
					<v-row>
						<v-col>
							<v-col lg="4">
								<s-select-definition
									label="Area"
									:def="1281"
									:dgr="39"
									v-model="TypeArea"
									@input="loadDataInitial($event)"
								/>
							</v-col>
						</v-col>
						<v-col cols="12" v-for="item in Object.keys(data)" >
							<h2 class="mb-3" v-if="item !== 'null'">{{ item }}</h2>
							<h2  class="mb-3" v-if="item == 'null'">Sin Presentación en Proceso.</h2>
							<v-divider></v-divider>
							<v-data-table
								:headers="headers"
								:items="itemsPresentation"
								:single-select="singleSelect"
								show-select
								item-key="TrpID"
							>
								
							</v-data-table>
							<v-divider></v-divider>
							<v-col class="pt-5 pr-0" cols="12" v-if="item !== 'null'">
								<v-row v-for="d in data[item]">
									<v-col cols="12">
										<v-card outlined>
										<v-card-title>
											<v-row>
												<v-col
													
												>
													<h5></h5>
													<h2>
														<v-checkbox
															color="warning"
														></v-checkbox>
													</h2>
												</v-col>
												
												<v-divider vertical></v-divider>
												<v-col
													
												>
													<h5>Cliente:</h5>
													<h2>
														{{
															d.CustomerName
														}}
													</h2>
												</v-col>
												
												<v-divider vertical></v-divider>
												<v-col
													
												>
													<h5>Presentación:</h5>
													<h2>
														{{
															d.TypeBoxPresentationText
														}}  | {{d.TypePresentationPackingName}}
													</h2>
												</v-col>
												<v-divider vertical></v-divider>
												<v-col
													
												>
													<h5>Cultivo:</h5>
													<h2>
														{{
															d.TypeCultiveText
														}}
													</h2>
												</v-col>
												<v-divider vertical></v-divider>
												<v-col
													
												>
													<h5>Variedad:</h5>
													<h2>
														{{
															d.VrtDescription
														}}
													</h2>
												</v-col>
												<v-divider vertical></v-divider>
												
											</v-row>
										</v-card-title>
										<v-divider class="mx-4"></v-divider>
										
									</v-card>
									</v-col>
									
								</v-row>
							</v-col>
						</v-col>

						<v-col cols="12">
							<v-card-actions>
											<v-col cols="12">
												<v-row>
													<v-col cols="6"> </v-col>
												</v-row>
												<v-row>
													<v-col
														cols="6"
														align="center"
														justify="center"
													>
														<h1>N° Cajas</h1>
														<h1
															class="mt-0"
															style="
																font-size: 150px;
															"
														>
															{{itemDetail.TpsAmount}}
														</h1>
													</v-col>
													<v-divider vertical></v-divider>
													<v-col
														cols="6"
														align="center"
														justify="center"
													>
														<h1>Ticket Impresos</h1>
														<h1
															class="mt-0"
															style="
																font-size: 150px;
															"
														>
															{{itemDetail.TpsAmountPrintReal}}
														</h1>
													</v-col>
												</v-row>
												<v-row>
													<v-col
														cols="6"
														class="pt-0"
													>
														<s-text
															label="Cantidad"
															v-model="itemDetail.TpsAmountPrint"
															number
															:min="0"
															ref="TpsAmountPrint"
														>
														</s-text>
													</v-col>
													<v-col cols="6">
														<v-btn
															color="primary"
															block
															title="Imprimir"
															@click="save()"
														>
															Guardar
														</v-btn>
													</v-col>
												</v-row>
											</v-col>
										</v-card-actions>
						</v-col>
					</v-row>
				</v-card-actions>
			</v-card>
		</v-col>
	</div>
</template>

<script>
	import _sPrfTagPresentationSupervisorService from "../../../services/FreshProduction/PrfTagPresentationSupervisorService";
	export default {
		data() {
			return {
				data: [],
				itemsPresentation: [],
				headers: [
					{text: "Cliente", value: "CustomerName"},
					{text: "Presentación", value: "TypeBoxPresentationText"},
					{text: "Presentación", value: "TypePresentationPackingName"},
					{text: "Cultivo", value: "TypeCultiveText"},
					{text: "Variedad", value: "VrtDescription"},
				],
				/* TagPresentationSupervisor: {

					}, */
				text: "",
				TpsAmountPrint: 0,
				TypeArea: 0,
				itemDetail: {},
				singleSelect: true
				/* TpsAmount: 0, */
				/* min: 0, */
				/* files: [], */

				/* url: null, */
				/* image: null, */
				/* existData: false */
			};
		},


		methods: {
			/* Preview_image() {
					this.url= URL.createObjectURL(this.image)
				}, */

			loadDataInitial(item) {

				
				if(item !== undefined) {

					console.log(item);
					_sPrfTagPresentationSupervisorService
					.list(item, this.$fun.getUserID())
					.then((resp) => {
						if (resp.status == 200) {
							let items = resp.data;
							this.itemsPresentation = resp.data;
							console.log('aaaaaaaaaaaaa ', resp.data);
							this.data = _.groupBy(items, "TypeAreaName");
							this.itemDetail = {}
							if(items.length > 0) {
								if(items[0].itemsDetail.length > 0) {
									this.itemDetail = items[0].itemsDetail[0];
									console.log("ffffffffffffff", this.itemDetail);
								}
							}
							
						}
					});
				}
				
			},

			save(item) {

				console.log('itemmmm ', item);
				if (this.itemDetail.TpsAmountPrint == 0) {
					this.$fun.alert("Ingrese cantidad de etiquetas", "warning");
					//this.$refs.TpsAmountPrint.focus();
					return;
				}

				if (this.itemDetail.TpsAmountPrint > this.itemDetail.TpsAmount) {
					this.$fun.alert(
						"La cantidad excede el numero de cajas",
						"warning"
					);
					//this.$refs.TpsAmountPrint.focus();
					return;
				}


				console.log("Guardar", item);

				this.$fun.alert("¿Seguro de guardar?", "question").then((val) => {
					if (val.value) {
						//item.TpsAmountPrint = this.TpsAmountPrint;
						this.itemDetail.UsrUpdateID = this.$fun.getUserID();

						_sPrfTagPresentationSupervisorService
							.save(
								this.itemDetail,//this.TagPresentationSupervisor,
								this.$fun.getUserID()
							)
							.then((resp) => {
								if (resp.status == 200) {
									this.loadDataInitial();
									//this.TpsAmountPrint = 0;
								}
							});
					}
				});
			},

			/* print()
				{
					if(this.TpsAmountPrint == 0){
						this.$fun.alert("Ingrese cantidad de etiquetas a imprimir", "warning");
						this.$refs.TpsAmountPrint.focus();
						return;
					}

					if(this.TpsAmountPrint > this.TpsAmount){
						this.$fun.alert("La cantidad a imprimir excede el numero de cajas", "warning");
						this.$refs.TpsAmountPrint.focus();
						return;
					}

					this.$fun.alert("¿Seguro de imprimir?", "question")
					.then(val => {
						if(val.value){
							var Pagelink = "about:blank";
							var pwa = window.open(Pagelink, "_new");
							pwa.document.open();
							pwa.document.write("<html><head><scri" + "pt>function step1()		{\n" +
								"setTimeout('step2()', 10);}\n" +
								"function step2(){window.print();window.close()}\n" +
								"</scri" + "pt></head><body onload='step1()'> \n" +
								"<div class='col col-12 justify-center'>");

							for (let index = 0; index < this.TpsAmountPrint; index++) {
								pwa.document.write("<div class='col col-4' style='margin: 20px 20px 20px 20px;'><img alt='Scan me!' style='display: block;'  src='" + this.url + "' /></div>");
							}

							
							
							pwa.document.write('</div></body></html>');
							pwa.document.close();
							
							this.TagPresentationSupervisor.TpsAmountPrint = this.TpsAmountPrint;
							this.TagPresentationSupervisor.UsrUpdateID = this.$fun.getUserID();

							_sPrfTagPresentationSupervisorService.save(this.TagPresentationSupervisor, this.$fun.getUserID())
							.then(resp => {
								if(resp.status == 200){
									this.loadDataInitial();
								}
							})

						}
					})

					
			
				}, */
			/* var imgAll = document.querySelectorAll("img");
	            
					var Pagelink = "about:blank";
					var pwa = window.open(Pagelink, "_new");
					pwa.document.open();
					pwa.document.write("<html><head><scri" + "pt>function step1(){\n" +
									"setTimeout('step2()', 10);}\n" +
									"function step2(){window.print();window.close()}\n" +
									"</scri" + "pt></head><body onload='step1()'> \n" +
									"<div class='col col-12 justify-center'>");

					imgAll.forEach(element => {
						pwa.document.write("<div class='col col-4' style='margin: 20px 20px 20px 20px;'><img alt='Scan me!' style='display: block;'  src='" + element.currentSrc + "' /></div>");
						
					});
					pwa.document.write('</div></body></html>');
					pwa.document.close(); */
		},

		created() {
			this.loadDataInitial();
		},

		mounted() {
			//this.$refs.TpsAmountPrint.focus();
		},
	};
</script>


