<template>
	<div>
	  <s-crud
		title="Lista de mermas"
		@rowSelected="rowSelected($event)"
		:config="config"
		:filter="filter"
		search-input
		ref="crudLtos"
	  >
	  <!-- @dblClick="dblclick($event)" -->
	  		<template v-slot:filter>
				<v-container>
					<v-row justify="center">
						<v-col cols="6" md="3" lg="3">
							<s-date
								label="Fecha Inicio"
								v-model="DateBegin"
								@input="palletGroupID()"
							></s-date>
						</v-col>
						<v-col cols="6" md="3" lg="3">
							<s-date
								label="Fecha Fin"
								v-model="DateEnd"
								@input="palletGroupID()"
							></s-date>
						</v-col>
						<v-col cols="6" md="3" lg="3">
							<s-select
								label="N° Pallet Ticket"
								v-model="filter.PalletGroupID"
								:items="itemsPalletGroupID"
								item-value="PalletGroupID"
								item-text="PalletGroupID"
								clearable    
							></s-select>
						</v-col>
					</v-row>
				</v-container>
			</template>
			<template v-slot:PalletGroupID="{ row }">
				<v-chip small :style="[{backgroundColor: genColor()}]">
					{{ row.PalletGroupID }}
				</v-chip>
			</template>
		
  
	  </s-crud>
	</div>
  </template>
  
  
  <script> 

  import _sFrzChamberDetailLosseService from "@/services/FrozenProduction/FrzChamberDetailLosseService.js";

  export default { 

	props: {
	  parentID: { type: Number, default: 0 },
	},
  
	data: () => ({

		filter: { },
		lotsSelected: [],
		selected: {},
		config: {
			service: _sFrzChamberDetailLosseService,
			model: {
				// FagID: "int",
          		// CplID: "ID",
				PacID : "ID",
				SecCreate: "date",
				PalletGroupID:"",
			},
			headers: [
				{ text: "ID", value: "PapID", width: 40 },
				{ text: "Pallet Ticket", value: "PalletGroupID", width: 100 },
				{ text: "ID de Trazabilidad", value: "TraceabilityID", width: 100 },
				{ text: "N° de Cajas", value: "NumberBoxes", width: 100 },
				{ text: "Peso (Kg)", value: "WeightNetBoxes", width: 60 },
				{ text: "Presentación", value: "TypePackingName", width: 100 },
				{ text: "Cultivo", value: "TypeCultiveName", width: 100 },
				{ text: "Tipo Cultivo", value: "TypeCropName", width: 160 },
			],
		},
		itemsPalletGroupID : [],
		DateBegin: '',
		DateEnd : '',
	}),
  
	
	methods: {
		Initialize() {
			// this.filter = { CplID: -1 };
			this.filter = { PacID: -1 };
		},
  
		rowSelected(rows) {
			if (rows.length > 0) {
				this.$emit('rowSelectHeader', rows[0].PacID);
				this.selected = rows[0];
				console.log('seleccionado dds', this.selected);
			}
		},
		palletGroupID(){
			console.log('lista de palletticket')
			if ( this.DateBegin == null || this.DateEnd == null) {
                return;
            }
			let data = {
				DateBegin : this.DateBegin,
				DateEnd	  : this.DateEnd,
			}
			_sFrzChamberDetailLosseService.listPalletGroupID(data,this.$fun.getUserID())
			.then(r =>{
				if(r.status == 200)
				{
					this.itemsPalletGroupID = r.data;
				}
			});
		},
		genColor(){
			let rojo = Math.floor(Math.random() * 256)
			let verde = Math.floor(Math.random() * 256)
			let azul = Math.floor(Math.random() * 256)

			return `rgb(${rojo}, ${verde}, ${azul})`
		}
  
	 
	},
	watch: {
		parentID() {
			this.Initialize();
			this.palletGroupID();
		},
	},
	created() {
		// this.filter = { CplID: -1};
		this.filter = { PacID: -1};
	},
  };
  </script>
  