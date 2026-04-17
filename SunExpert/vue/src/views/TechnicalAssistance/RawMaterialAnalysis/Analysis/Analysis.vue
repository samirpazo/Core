<template>
	<div>
		<v-row>
			<v-col cols="12" lg="12" md="12">
				<s-crud
					title="Analisis"
					add
					edit
					remove
                    search-input
					:config="config"
                    @rowSelected="rowSelected($event)"
					@save="save($event)"
					:filter="filter"
                    ref="crudAnalysis"
				>
					<template v-slot="props">
						<v-container class="">
							<v-row>
								<v-col cols="2" class="s-col-form">
									<s-search-lot-by-cod-senasa
                                        @searchSenasa="lot => updateLotInfo(props.item, lot)"
                                    />
								</v-col>
								<v-col cols="2" class="s-col-form">
									<s-text
                                        ref="refCodSenasa"
                                        readonly
                                        label="ID Lote"
                                        v-model="props.item.FltID">
                                    </s-text>
								</v-col>
								<v-col cols="2" class="s-col-form">
									<s-text
                                        ref="refCodSenasa"
                                        readonly
                                        label="Lote"
                                        v-model="props.item.FltName">
                                    </s-text>
								</v-col>
								<v-col cols="4" class="s-col-form">
									<s-text
                                        ref="refCodSenasa"
                                        readonly
                                        label="Nombre de Fundo"
                                        v-model="props.item.FagName">
                                    </s-text>
								</v-col>
                                <v-col cols="2" class="s-col-form">
									<s-text
                                        ref="refCodSenasa"
                                        readonly
                                        label="Productor"
                                        v-model="props.item.PrdCardName">
                                    </s-text>
								</v-col>
                                <v-col cols="3" class="s-col-form">
									<s-date 
                                        type="date" 
                                        label="Fecha de Analisis" 
                                        v-model="props.item.RmnDateAnalysis">
                                    </s-date>
								</v-col>
                                <v-col cols="3" class="s-col-form">
                                    <s-text
                                        label="Nro Documento"
                                        v-model="props.item.RmnDocumentNumber">
                                    </s-text>
                                </v-col>
                                <v-col cols="3" class="s-col-form">
                                    <v-file-input
                                        label="Anexo"
                                        v-model="Attach1"
                                        hide-details
                                    />
                                </v-col>
                                <v-col cols="3" class="s-col-form">
                                    <s-select-definition
                                        label="Tipo de Analisis"
                                        :def="1549"
                                        v-model="props.item.RmnTypeAnalysis">
                                    </s-select-definition>
                                </v-col>
							</v-row>
						</v-container>
					</template>

                    <template v-slot:RmnFilePathDownload="{ row }">
						<v-btn v-if="row.RmnFilePath != ''" color="success" :disabled=false icon x-small @click='openFile(row.RmnFilePath)'> <v-icon>mdi-download</v-icon>  </v-btn>
					</template>
				</s-crud>
			</v-col>
		</v-row>
	</div>
</template>
<script>
	import _sService from "../../../../services/Technicalassistance/TasRawMaterialAnalysisService";
    import SSearchLotByCodSenasa from "@/components/HarvestSchedule/sSearchLotByCodSenasa.vue";
    import _sGeneral from "@/services/HelperService.js";

	export default {
		components: {
            SSearchLotByCodSenasa
        },
        props: {},
		data: () => ({
            item: {},
            filter: {},
            Attach1: null,
            selectedItem: {},
			config: {
				model: {
					RmnID: "ID",
					RmnDateAnalysis: "date"
				},
				service: _sService,
				headers: [
					{ text: "ID", value: "RmnID" },
					{ text: "ID Lote", value: "FltID" },
					{ text: "Fecha de Analisis", value: "RmnDateAnalysis" },
					{ text: "Nro Documento", value: "RmnDocumentNumber" },
                    { text: "Tipo de Analisis", value: "RmnTypeAnalysisName" },
					{ text: "Anexo", value: "RmnFilePath" },
					{ text: "Descargar", value: "RmnFilePathDownload" },
				],
			},
		}),
		methods: {
			save(item) {
                if (!item.FltID) {
                    this.$fun.alert("Debe seleccionar un Lote", "warning");
                    return;
                }

                item.UsrUpdateID = this.$fun.getUserID();
                item.UsrCreateID = this.$fun.getUserID();

                _sService.save(item, this.$fun.getUserID())
                    .then(resp => {
                        if (resp.status === 200) {
                            const RmnID = resp.data.RmnID;

                            if (this.Attach1 instanceof File) {
                                const originalName = this.Attach1.name;
                                const newName = `A${RmnID}_${originalName}`;

                                const renamedFile = new File([this.Attach1], newName, {
                                    type: this.Attach1.type
                                });

                                const formData = new FormData();
                                formData.append("0", renamedFile);

                                _sGeneral.uploadfile("Analysis", this.$fun.getUserID(), formData, 3)
                                    .then(response => {
                                        if (response.status === 200) {
                                            console.log("Archivo subido correctamente");

                                            item.RmnFilePath = newName;
                                            item.RmnID = RmnID;
                                            item.SecStatus = 1;

                                            _sService.save(item, this.$fun.getUserID())
                                                .then(() => {
                                                    this.$fun.alert("Se agregó correctamente", "success");
                                                    this.$refs.crudAnalysis.refresh();
                                                });
                                        }
                                    });
                            } else {
                                this.$fun.alert("Se agregó correctamente", "success");
                                this.$refs.crudAnalysis.refresh();
                            }
                        }
                    });
            },
            updateLotInfo(item, lot) {
                item.FltID = lot.FltID;
                item.FltName = lot.FltName;
                item.FagName = lot.FagName;
                item.PrdCardName = lot.PrdCardName;
                item.RmnLotSenasa = lot.FltCodSenasa;
            },
            rowSelected(rows) {
                this.Attach1 = null;
                if (rows.length > 0) {
                    const selected = rows[0];
                    this.selectedItem = selected;
                    this.$emit("rowSelected", rows);

                    if (selected.RmnFilePath) {
                        this.Attach1 = { name: selected.RmnFilePath };
                    } else {
                        this.Attach1 = null;
                    }
                }
            },
            openFile(nameFile) {
				_sGeneral.download(nameFile, this.$fun.getUserID()).then((r) => {
					if (r.status === 200) {
                        this.$fun.download(r.data, nameFile);
					}       
				});
			},
		},
	};
</script>
