<template>
	<div class="dashboard-wrapper">
		<v-container fluid class="pa-4">
			<!-- Panel de Filtros -->
			<v-card class="filters-card mb-6" elevation="3">
				<v-card-title>
					<v-icon left color="primary" size="32">mdi-clipboard-list</v-icon>
					<span class="text-h5 font-weight-bold">Empacadores en Turno</span>
				</v-card-title>
				<v-card-text>
					<v-row dense>
						<v-col cols="12" sm="6" md="3">
							<s-select-definition label="Destino" :def="1181" v-model="TypeDestinyTk"
								@change="clickSwitch($event)" outlined dense></s-select-definition>
						</v-col>
						<v-col cols="12" sm="6" md="3">
							<s-select-definition :dgr="dgr" label="Línea Empaque" :def="1315" v-model="TypeLineProcess"
								clearable :add="$fun.isAdmin()" @change="clickSwitch($event)" outlined
								dense></s-select-definition>
						</v-col>
						<v-col cols="12" sm="6" md="3">
							<s-select-definition label="Turno de Empaque" :def="1278" v-model="TypeTurn"
								@change="clickSwitch($event)" outlined dense></s-select-definition>
						</v-col>
						<v-col cols="12" sm="6" md="3">
							<s-date label="Fecha de Turno" v-model="CbpBeginDate" @change="clickSwitch($event)" outlined
								dense></s-date>
						</v-col>
					</v-row>
					<v-row dense>
						<v-col cols="12" md="6">
							<s-select :items="itemsPresentation" item-value="PrcID" full autocomplete
								item-text="PresentationName" label="Seleccione una Presentación" v-model="PrcID"
								@change="clickSwitch($event)" clearable outlined dense
								prepend-inner-icon="mdi-package-variant"></s-select>
						</v-col>
						<v-col cols="12" sm="6" md="3">
							<s-text type="time" label="Hora Inicio" v-model="StartTime" @input="clickSwitch($event)" outlined dense clearable></s-text>
						</v-col>
						<v-col cols="12" sm="6" md="3">
							<s-text type="time" label="Hora Fin" v-model="EndTime" @input="clickSwitch($event)" outlined dense clearable></s-text>
						</v-col>
					</v-row>

					<!-- Dashboard con datos -->
					<div v-if="itemsAll.length !== 0" class="mt-6">
						<!-- Tarjetas de Empacadores con animación de reordenamiento -->
						<transition-group name="card-move" tag="div" class="workers-grid">
							<v-col v-for="(item, index) in sortedItems" :key="getWorkerKey(item)" 
								cols="12" xs="12" sm="6" md="4" lg="3" xl="2"
								class="worker-col">
								<v-card class="worker-card" elevation="6" :class="{
									'top-performer': isTop3Performer(item),
									'bottom-performer': isBottomPerformer(item),
									'card-flash': isCardFlashing(item),
									'first-place': isTopPerformer(item),
									'position-changed': hasPositionChanged(item)
								}">

									<!-- MODO 0: Badges de diseño -->
									<template v-if="designMode == '0'">
										<!-- Insignia de Primer Lugar -->
										<div class="champion-badge" v-if="isTopPerformer(item)">
											<v-icon color="white" size="20">mdi-crown</v-icon>
											<span>1°</span>
										</div>

										<!-- Ribbon TOP para los 3 mejores -->
										<div class="card-ribbon" v-if="isTop3Performer(item)">
											<v-icon small color="white">mdi-star</v-icon>
											TOP
										</div>

										<!-- Badge triste para los 2 últimos -->
										<div class="sad-badge" v-if="isBottomPerformer(item)">
											<v-img src="/static/sad.gif" alt="Sad GIF" class="sad-gif" />
										</div>
									</template>

									<!-- MODO 1: Imágenes personalizadas -->
									<template v-if="designMode == '1'">
										<!-- Imagen para TOP 3 -->
										<div class="custom-image-badge" v-if="isTop3Performer(item)">
											<img :src="getTopImageUrl(getWorkerRank(item))" alt="Top Badge" />
										</div>

										<!-- Imagen para los 2 últimos -->
										<div class="custom-image-sad" v-if="isBottomPerformer(item)">
											<img :src="getBottomImageUrl(item)" alt="Bottom Badge" />
										</div>
									</template>

									<v-card-text class="pa-4">
										<!-- Contenedor en línea -->
										<div class="d-flex justify-space-between align-center flex-wrap">
											<!-- Izquierda: Nombre del trabajador -->
											<div class="text-left worker-info">
												<div class="worker-name">
													{{ item.CbpBalerName }}
												</div>
												<div class="worker-lastname">
													{{ item.CbpBalerPaternal }} {{ item.CbpBalerMaternal }}
												</div>
											</div>

											<!-- Derecha: Contador de cajas CON ANIMACIÓN -->
											<div class="box-counter text-right">
												<v-icon left
													:color="item.CbpRanking === '2' ? 'red darken-2' : 'orange darken-2'"
													:size="boxIconSize">mdi-package-variant</v-icon>
												
												<!-- Contenedor para la animación del número -->
												<div class="box-number-container">
													<transition name="slide-up">
														<span 
															:key="item.CbpBoxNumber" 
															class="box-number"
															:class="{ 'red-text': item.CbpRanking === '2' }">
															{{ item.CbpBoxNumber }}
														</span>
													</transition>
												</div>
												
												<span class="box-label"
													:class="{ 'red-text': item.CbpRanking === '2' }">CAJAS</span>
											</div>
										</div>
									</v-card-text>
								</v-card>
							</v-col>
						</transition-group>

						<!-- Tarjetas de estadísticas -->
						<v-row class="mb-4 mt-8 justify-end">
							<v-col cols="12" sm="6" md="4" lg="3">
								<v-card class="stat-card" color="primary" dark elevation="4">
									<v-card-text class="text-center pa-4">
										<v-icon :size="statIconSize" class="mb-2">mdi-account-group</v-icon>
										<div class="stat-number-container">
											<transition name="slide-up" mode="out-in">
												<div :key="itemsAll.length" class="stat-number">{{ itemsAll.length }}</div>
											</transition>
										</div>
										<div class="stat-label">Empacadores Activos</div>
									</v-card-text>
								</v-card>
							</v-col>
							<v-col cols="12" sm="6" md="4" lg="3">
								<v-card class="stat-card" color="success" dark elevation="4">
									<v-card-text class="text-center pa-4">
										<v-icon :size="statIconSize" class="mb-2">mdi-package-variant-closed</v-icon>
										<div class="stat-number-container">
											<transition name="slide-up" mode="out-in">
												<div :key="totalBoxes" class="stat-number">{{ totalBoxes }}</div>
											</transition>
										</div>
										<div class="stat-label">Total de Cajas</div>
									</v-card-text>
								</v-card>
							</v-col>
							<v-col cols="12" sm="6" md="4" lg="3">
								<v-card class="stat-card" color="orange" dark elevation="4">
									<v-card-text class="text-center pa-4">
										<v-icon :size="statIconSize" class="mb-2">mdi-chart-line</v-icon>
										<div class="stat-number-container">
											<transition name="slide-up" mode="out-in">
												<div :key="averageBoxes" class="stat-number">{{ averageBoxes }}</div>
											</transition>
										</div>
										<div class="stat-label">Promedio por Empacador</div>
									</v-card-text>
								</v-card>
							</v-col>
						</v-row>
					</div>

					<!-- Estado vacío -->
					<div v-else>
						<v-card class="empty-state" elevation="3">
							<v-card-text class="text-center pa-12">
								<v-icon :size="emptyIconSize" color="grey lighten-1" class="mb-6">
									mdi-package-variant-closed-remove
								</v-icon>
								<h1 :class="emptyTitleClass">
									Aún no se ha comenzado a empacar
								</h1>
								<p class="text-subtitle-1 grey--text">
									Seleccione los filtros apropiados y espere a que comience el turno de empaque
								</p>
								<v-btn color="primary" large class="mt-6" @click="loadData" outlined>
									<v-icon left>mdi-refresh</v-icon>
									Actualizar
								</v-btn>
							</v-card-text>
						</v-card>
					</div>
				</v-card-text>
			</v-card>
		</v-container>
	</div>
</template>

<script>
import _sPrfCountingBoxesPresentationService from "../../../services/FreshProduction/PrfCountingBoxesPresentation";
import signalr from "signalr";
import _sHelper from "@/services/HelperService.js";
import _sGenParamService from "../../../services/General/ParameterService";
import _servicePresentation from "@/services/FreshProduction/PrfPresentationConfigService.js";

export default {
	data() {
		return {
			items: [],
			itemsAll: [],
			image: "",
			text: "",
			valParamImg: "",
			TypeView: false,
			LinePacking: 0,
			TypeDestinyTk: 1,
			TypeLineProcess: 1,
			TypeTurn: 1,
			dgr: 70,
			CbpBeginDate: null,
			itemsPresentation: [],
			PrcID: null,
			topPerformerThreshold: 400,
			previousBoxCounts: {},
			previousPositions: {},
			flashingCards: new Set(),
			positionChangedCards: new Set(),
			windowWidth: window.innerWidth,
			designMode: '0',
			topImages: {
				first: "/static/25.png",
				second: "/static/24.png",
				third: "/static/23.png"
			},
			bottomImages: {
				last: "/static/0.png",
				secondLast: "/static/0.png"
			},
			itemsTotal: [],
			StartTime: null,
			EndTime: null,
		};
	},

	computed: {
		// Items ordenados por cantidad de cajas (descendente)
		sortedItems() {
			return [...this.items].sort((a, b) => b.CbpBoxNumber - a.CbpBoxNumber);
		},
		
		totalBoxes() {
			return this.itemsTotal.reduce((sum, item) => sum + (item.CbpBoxNumber || 0), 0);
		},
		
		averageBoxes() {
			if (this.items.length === 0) return 0;
			return Math.round(this.totalBoxes / this.items.length);
		},
		
		topPerformer() {
			if (this.sortedItems.length === 0) return null;
			return this.sortedItems[0];
		},
		
		top3Workers() {
			return this.sortedItems.slice(0, 3);
		},
		
		boxIconSize() {
			if (this.windowWidth < 600) return 24;
			if (this.windowWidth < 960) return 28;
			return 32;
		},
		
		statIconSize() {
			if (this.windowWidth < 600) return 32;
			if (this.windowWidth < 960) return 36;
			return 40;
		},
		
		emptyIconSize() {
			if (this.windowWidth < 600) return 80;
			if (this.windowWidth < 960) return 100;
			return 120;
		},
		
		emptyTitleClass() {
			if (this.windowWidth < 600) return 'text-h5 mb-4 grey--text text--darken-1';
			return 'text-h4 mb-4 grey--text text--darken-1';
		}
	},

	watch: {
		LinePacking(newValue, oldValue) {
			this.loadData();
		},
		CbpBeginDate() {
			this.loadData();
		}
	},

	methods: {
		Initialize() {
			let USA = this.$fun.hasSpecialPermission('USA');
			let EUR = this.$fun.hasSpecialPermission('EUR');
			let KOR = this.$fun.hasSpecialPermission('KOR');

			if (USA) {
				this.LinePacking = 3;
			}
			if (EUR) {
				this.LinePacking = 2;
			}
			if (KOR) {
				this.LinePacking = 9;
			}
		},

		getWorkerKey(item) {
			return `${item.CbpBalerName}_${item.CbpBalerPaternal}`;
		},

		isTopPerformer(item) {
			return this.topPerformer && 
				item.CbpBalerName === this.topPerformer.CbpBalerName &&
				item.CbpBalerPaternal === this.topPerformer.CbpBalerPaternal;
		},

		isTop3Performer(item) {
			return this.top3Workers.some(worker =>
				worker.CbpBalerName === item.CbpBalerName &&
				worker.CbpBalerPaternal === item.CbpBalerPaternal
			);
		},

		isBottomPerformer(item) {
			return item.CbpRanking === "2";
		},

		getWorkerRank(item) {
			const index = this.top3Workers.findIndex(worker =>
				worker.CbpBalerName === item.CbpBalerName &&
				worker.CbpBalerPaternal === item.CbpBalerPaternal
			);
			return index >= 0 ? index + 1 : null;
		},

		getTopImageUrl(rank) {
			switch (rank) {
				case 1: return this.topImages.first;
				case 2: return this.topImages.second;
				case 3: return this.topImages.third;
				default: return "";
			}
		},

		getBottomImageUrl(item) {
			return this.bottomImages.last;
		},

		isCardFlashing(item) {
			const key = this.getWorkerKey(item);
			return this.flashingCards.has(key);
		},

		hasPositionChanged(item) {
			const key = this.getWorkerKey(item);
			return this.positionChangedCards.has(key);
		},

		handleResize() {
			this.windowWidth = window.innerWidth;
		},

		loadPresentation() {
			_servicePresentation
				.listPresentation("", this.$fun.getUserID())
				.then(r => {
					console.log("Item de Presentation", r.data);
					this.itemsPresentation = r.data;
				});
		},

		loadParameter() {
			_sGenParamService
				.search({ PrmName: "ImagenFondoEmpaque" }, this.$fun.getUserID())
				.then(resp => {
					if (resp.status == 200) {
						this.valParamImg = resp.data.PrmValue;
					}
				});

			_sGenParamService.search(
				{ PrmName: "designModecajasporempacadora" },
				this.$fun.getUserID(),
			)
				.then(resp => {
					if (resp.data != null) {
						this.designMode = resp.data.PrmValue;
						console.log("designMode", this.designMode);
					}
				});
		},

		clickSwitch(val) {
			this.loadData();
		},

		loadData() {
			console.log("data", this.itemsAll);
			var type = 2;
			if (this.TypeView) {
				type = 1;
			} else {
				type = 2;
			}

			let filters = {
				TypeView: type,
				LinePacking: this.LinePacking,
				TypeDestiny: this.TypeDestinyTk,
				TypeLine: this.TypeLineProcess,
				TypeTurn: this.TypeTurn,
				CbpBeginDate: this.CbpBeginDate == null ? this.$fun.getDate() : this.CbpBeginDate,
				PrcID: this.PrcID,
				StartHour: this.StartTime,
				EndHour: this.EndTime,
			}

			console.log('fechaaaaa ', this.$fun.getDate());
			console.log('fffffffffffffffff ', filters);

			_sPrfCountingBoxesPresentationService
				.packingboxes(filters, this.$fun.getUserID())
				.then(resp => {
					if (resp.status == 200) {
						this.itemsAll = resp.data;
						if (this.itemsAll.length > 0) {
							const newItems = resp.data[0].details;
							const newItems2 = resp.data;

							// Calcular posiciones actuales
							const sortedNewItems = [...newItems].sort((a, b) => b.CbpBoxNumber - a.CbpBoxNumber);
							const currentPositions = {};
							sortedNewItems.forEach((item, index) => {
								currentPositions[this.getWorkerKey(item)] = index;
							});

							newItems.forEach(item => {
								const key = this.getWorkerKey(item);
								const previousCount = this.previousBoxCounts[key];
								const previousPosition = this.previousPositions[key];
								const currentPosition = currentPositions[key];

								// Flash cuando cambia el número de cajas
								if (previousCount !== undefined && previousCount !== item.CbpBoxNumber) {
									this.flashingCards.add(key);

									setTimeout(() => {
										this.flashingCards.delete(key);
										this.$forceUpdate();
									}, 1000);
								}

								// Animación cuando cambia de posición
								if (previousPosition !== undefined && previousPosition !== currentPosition) {
									this.positionChangedCards.add(key);

									setTimeout(() => {
										this.positionChangedCards.delete(key);
										this.$forceUpdate();
									}, 800);
								}

								this.previousBoxCounts[key] = item.CbpBoxNumber;
								this.previousPositions[key] = currentPosition;
							});

							this.items = newItems;
							this.itemsTotal = newItems2;
						}
						console.log("data", resp.data);
					}
				});
		},
	},

	created() {
		this.loadData();
		this.loadParameter();
		this.Initialize();
		this.loadPresentation();
	},

	mounted() {
		window.addEventListener('resize', this.handleResize);

		let recaptchaScript = document.createElement("script");
		recaptchaScript.setAttribute("src", this.$const.URL + "/signalr/hubs");
		document.head.appendChild(recaptchaScript);

		recaptchaScript.addEventListener("load", () => {
			$.connection.hub.url = this.$const.URL + "/signalr";
			var chat = $.connection.notification;
			chat.client.SendMessageTagCountPacking = group => {
				this.loadData();
			};

			$.connection.hub.start({ jsonp: true }).done(e => {
				chat.invoke("addToGroup", "updateCountPacking");
			});
		});
	},

	beforeDestroy() {
		window.removeEventListener('resize', this.handleResize);
	},
};
</script>
<style scoped>
.dashboard-wrapper {
	background: linear-gradient(135deg, #f5f7fa 0%, #e8eef5 100%);
	min-height: 100vh;
	padding-bottom: 40px;
}

.filters-card {
	border-radius: 12px !important;
	background: white;
}

.filters-header {
	background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
	color: white !important;
	border-radius: 12px 12px 0 0 !important;
}

.stat-card {
	border-radius: 12px !important;
	transition: transform 0.3s ease, box-shadow 0.3s ease;
	height: 100%;
}

.stat-card:hover {
	transform: translateY(-5px);
	box-shadow: 0 8px 20px rgba(0, 0, 0, 0.15) !important;
}

.stat-number {
	font-size: 2.5rem;
	font-weight: bold;
	margin: 8px 0;
}

.stat-label {
	font-size: 0.9rem;
	opacity: 0.9;
	text-transform: uppercase;
	letter-spacing: 1px;
}

/* Grid de trabajadores con flexbox para animaciones fluidas */
.workers-grid {
	display: flex;
	flex-wrap: wrap;
	margin: -12px;
}

.worker-col {
	padding: 12px;
	transition: all 0.6s cubic-bezier(0.4, 0, 0.2, 1);
}

.worker-card {
	border-radius: 16px !important;
	transition: all 0.3s ease;
	position: relative;
	overflow: visible;
	border: 2px solid transparent;
	height: 100%;
	display: flex;
	flex-direction: column;
}

.worker-card:hover {
	transform: translateY(-8px);
	box-shadow: 0 12px 28px rgba(0, 0, 0, 0.2) !important;
	border-color: #667eea;
}

.worker-card.top-performer {
	background: linear-gradient(135deg, #fff9e6 0%, #ffffff 100%);
	border-color: #ffa726;
}

/* Badge de posición en la esquina superior derecha */
.position-badge {
	position: absolute;
	top: 8px;
	right: 8px;
	background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
	color: white;
	font-weight: bold;
	font-size: 0.85rem;
	padding: 4px 10px;
	border-radius: 12px;
	box-shadow: 0 2px 8px rgba(102, 126, 234, 0.4);
	z-index: 2;
	transition: all 0.3s ease;
}

.worker-card:hover .position-badge {
	transform: scale(1.1);
}

.card-ribbon {
	position: absolute;
	top: -12px;
	right: -5px;
	background: linear-gradient(135deg, #ffa726 0%, #ff6f00 100%);
	color: white;
	padding: 4px 12px;
	font-size: 0.7rem;
	font-weight: bold;
	border-radius: 10px !important;
	box-shadow: 0 2px 8px rgba(255, 167, 38, 0.4);
	z-index: 1;
	display: flex;
	align-items: center;
	gap: 4px;
}

.worker-info {
	flex: 1 1 auto;
	min-width: 0;
}

.worker-name {
	font-size: 1.3rem;
	font-weight: bold;
	color: #2c3e50;
	margin-bottom: 4px;
	word-wrap: break-word;
}

.worker-lastname {
	font-size: 1rem;
	color: #7f8c8d;
	font-weight: 500;
	word-wrap: break-word;
}

.box-counter {
	display: flex;
	flex-direction: column;
	align-items: center;
	gap: 4px;
	flex-shrink: 0;
	margin-left: 8px;
}

/* ============================================
   CONTENEDOR PARA ANIMACIÓN DEL NÚMERO
   ============================================ */
.box-number-container {
	position: relative;
	height: 3rem;
	overflow: hidden;
	display: flex;
	align-items: center;
	justify-content: center;
}

.box-number {
	font-size: 3rem;
	font-weight: bold;
	color: #f57c00;
	line-height: 1;
	display: block;
}

.box-label {
	font-size: 1rem;
	color: #f57c00;
	font-weight: 600;
	letter-spacing: 2px;
}

/* Contenedor para las estadísticas */
.stat-number-container {
	position: relative;
	height: 3rem;
	overflow: hidden;
	display: flex;
	align-items: center;
	justify-content: center;
}

.empty-state {
	border-radius: 16px !important;
	margin-top: 40px;
	background: white;
}

.champion-badge {
	position: absolute;
	top: -12px;
	left: -12px;
	background: linear-gradient(135deg, #FFD700 0%, #FFA500 50%, #FF8C00 100%);
	width: 45px;
	height: 45px;
	border-radius: 50%;
	display: flex;
	flex-direction: column;
	align-items: center;
	justify-content: center;
	box-shadow:
		0 4px 15px rgba(255, 215, 0, 0.6),
		0 0 20px rgba(255, 215, 0, 0.4),
		inset 0 2px 5px rgba(255, 255, 255, 0.5);
	z-index: 10;
	border: 3px solid white;
	animation: crownBounce 2s ease-in-out infinite;
}

.champion-badge span {
	color: white;
	font-weight: bold;
	font-size: 0.85rem;
	text-shadow: 0 2px 4px rgba(0, 0, 0, 0.3);
	margin-top: -2px;
}

.first-place {
	border: 3px solid #FFD700 !important;
	background: linear-gradient(135deg, #fffef0 0%, #ffffff 100%);
	position: relative;
	overflow: visible;
}

/* Tarjetas de bajo rendimiento */
.bottom-performer {
	background: linear-gradient(135deg, #ffe6e6 0%, #ffffff 100%);
	border: 2px solid #e57373 !important;
}

.bottom-performer:hover {
	border-color: #ef5350 !important;
}

/* Badge triste para los 2 últimos */
.sad-badge {
	position: absolute;
	top: -12px;
	left: -12px;
	background: linear-gradient(135deg, #e57373 0%, #ef5350 100%);
	width: 45px;
	height: 45px;
	border-radius: 50%;
	display: flex;
	align-items: center;
	justify-content: center;
	box-shadow:
		0 4px 15px rgba(229, 115, 115, 0.6),
		0 0 20px rgba(229, 115, 115, 0.4);
	z-index: 10;
	border: 3px solid white;
	animation: sadShake 3s ease-in-out infinite;
}

/* Imágenes personalizadas - Modo 1 */
.custom-image-badge {
	position: absolute;
	top: -15px;
	left: -15px;
	width: 55px;
	height: 55px;
	z-index: 10;
	animation: crownBounce 2s ease-in-out infinite;
}

.custom-image-badge img {
	width: 100%;
	height: 100%;
	object-fit: contain;
	filter: drop-shadow(0 4px 8px rgba(0, 0, 0, 0.3));
}

.custom-image-sad {
	position: absolute;
	top: -15px;
	left: -15px;
	width: 55px;
	height: 55px;
	z-index: 10;
	animation: sadShake 3s ease-in-out infinite;
}

.custom-image-sad img {
	width: 100%;
	height: 100%;
	object-fit: contain;
	filter: drop-shadow(0 4px 8px rgba(0, 0, 0, 0.3));
}

.sad-gif {
	width: 55px;
}

.red-text {
	color: #e53935 !important;
	font-weight: bold;
}

/* ============================================
   ANIMACIÓN SLIDE-UP PARA LOS NÚMEROS
   ============================================ */

/* El número que sale - se va hacia arriba y desaparece */
.slide-up-leave-active {
	transition: all 0.4s cubic-bezier(0.4, 0, 1, 1);
	position: absolute;
}

.slide-up-leave-to {
	opacity: 0;
	transform: translateY(-100%);
}

/* El número que entra - viene desde arriba */
.slide-up-enter-active {
	transition: all 0.5s cubic-bezier(0, 0, 0.2, 1);
}

.slide-up-enter {
	opacity: 0;
	transform: translateY(100%);
}

.slide-up-enter-to {
	opacity: 1;
	transform: translateY(0);
}

/* ============================================
   ANIMACIONES DE TRANSICIÓN DE TARJETAS
   ============================================ */

/* Animación de movimiento de tarjetas (lo más importante) */
.card-move-move {
	transition: all 0.8s cubic-bezier(0.4, 0, 0.2, 1);
}

/* Animación cuando una tarjeta entra */
.card-move-enter-active {
	transition: all 0.6s cubic-bezier(0.34, 1.56, 0.64, 1);
}

/* Animación cuando una tarjeta sale */
.card-move-leave-active {
	transition: all 0.4s ease-out;
	position: absolute;
}

/* Estado inicial al entrar */
.card-move-enter {
	opacity: 0;
	transform: translateY(30px) scale(0.9);
}

/* Estado final al salir */
.card-move-leave-to {
	opacity: 0;
	transform: translateY(-30px) scale(0.9);
}

/* Efecto especial cuando cambia de posición */
.position-changed {
	animation: positionChange 0.8s cubic-bezier(0.4, 0, 0.2, 1);
}

/* Efecto de destello al cambiar posición */
@keyframes positionChange {
	0% {
		transform: scale(1);
		box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
	}
	
	25% {
		transform: scale(1.05);
		box-shadow: 0 0 30px rgba(102, 126, 234, 0.6);
	}
	
	50% {
		transform: scale(1.08) translateY(-10px);
		box-shadow: 0 0 40px rgba(102, 126, 234, 0.8);
	}
	
	75% {
		transform: scale(1.05);
		box-shadow: 0 0 30px rgba(102, 126, 234, 0.6);
	}
	
	100% {
		transform: scale(1);
		box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
	}
}

/* ============================================
   OTRAS ANIMACIONES
   ============================================ */

@keyframes fadeInUp {
	from {
		opacity: 0;
		transform: translateY(20px);
	}

	to {
		opacity: 1;
		transform: translateY(0);
	}
}

@keyframes flashPulse {
	0%, 100% {
		box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
		transform: scale(1);
	}

	25% {
		box-shadow: 0 0 30px rgba(102, 126, 234, 0.8), 0 0 60px rgba(102, 126, 234, 0.4);
		transform: scale(1.05);
	}

	50% {
		box-shadow: 0 0 40px rgba(102, 126, 234, 1), 0 0 80px rgba(102, 126, 234, 0.6);
		transform: scale(1.08);
	}

	75% {
		box-shadow: 0 0 30px rgba(102, 126, 234, 0.8), 0 0 60px rgba(102, 126, 234, 0.4);
		transform: scale(1.05);
	}
}

@keyframes crownBounce {
	0%, 100% {
		transform: translateY(0) rotate(-15deg);
	}

	50% {
		transform: translateY(-5px) rotate(-15deg);
	}
}

@keyframes sadShake {
	0%, 100% {
		transform: translateX(0) rotate(0deg);
	}

	25% {
		transform: translateX(-3px) rotate(-5deg);
	}

	75% {
		transform: translateX(3px) rotate(5deg);
	}
}

.card-flash {
	animation: flashPulse 1s ease-in-out;
}

.worker-card {
	animation: fadeInUp 0.5s ease forwards;
}

.worker-card:nth-child(1) {
	animation-delay: 0.1s;
}

.worker-card:nth-child(2) {
	animation-delay: 0.2s;
}

.worker-card:nth-child(3) {
	animation-delay: 0.3s;
}

.worker-card:nth-child(4) {
	animation-delay: 0.4s;
}

/* Responsive ajustes adicionales */
@media (max-width: 599px) {
	.worker-name {
		font-size: 1.1rem;
	}

	.worker-lastname {
		font-size: 0.9rem;
	}

	.box-number-container {
		height: 2.5rem;
	}

	.box-number {
		font-size: 2.5rem;
	}

	.box-label {
		font-size: 0.85rem;
	}

	.stat-number-container {
		height: 2.5rem;
	}

	.stat-number {
		font-size: 2rem;
	}

	.champion-badge {
		width: 38px;
		height: 38px;
	}

	.sad-badge {
		width: 38px;
		height: 38px;
	}

	.position-badge {
		font-size: 0.75rem;
		padding: 3px 8px;
	}
}

@media (min-width: 600px) and (max-width: 959px) {
	.worker-name {
		font-size: 1.2rem;
	}

	.box-number-container {
		height: 2.8rem;
	}

	.box-number {
		font-size: 2.8rem;
	}
}

@media (min-width: 1904px) {
	.stat-number-container {
		height: 3.5rem;
	}

	.stat-number {
		font-size: 3rem;
	}

	.box-number-container {
		height: 3.5rem;
	}

	.box-number {
		font-size: 3.5rem;
	}
}
</style>