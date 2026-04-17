<template>
	<v-card class="ios-tabs-container elevation-0 transparent pa-0 overflow-visible rounded-lg">
		<!-- ── Tabs Estilo iOS Segmented Control ── -->
		<div class="ios-segmented-wrapper elevation-0">
			<v-tabs v-model="currentItem" class="ios-segmented-tabs" background-color="transparent" grow slider-size="34">
				<v-tab class="ios-tab text-none font-weight-black" :ripple="false">
					<v-icon left size="18">mdi-table</v-icon>
					<span>Programación ADDON</span>
				</v-tab>
				<v-tab class="ios-tab text-none font-weight-black" :ripple="false">
					<v-icon left size="18">mdi-history</v-icon>
					<span>Registro de Pagos</span>
				</v-tab>
			</v-tabs>
		</div>

		<v-tabs-items v-model="currentItem" class="bg-transparent rounded-xl">
			<v-tab-item :value="0" class="bg-transparent">
				<transport-payment-new v-if="currentItem === 0" />
			</v-tab-item>

			<v-tab-item :value="1" class="bg-transparent">
				<transport-payment-record v-if="currentItem === 1" />
			</v-tab-item>
		</v-tabs-items>
	</v-card>
</template>

<script>
//Component
import TransportPaymentNew from "./TransportPaymentNew.vue";
import TransportPaymentRecord from "./TransportPaymentRecord.vue";

export default {
	components: { TransportPaymentNew, TransportPaymentRecord },
	props: {},
	data: () => ({
		currentItem: 0 // 0: Cálculo, 1: Historial
	}),
};
</script>

<style scoped>
/* Contenedor principal de pestañas estilo iOS */
.ios-segmented-wrapper {
	background-color: #e5e7eb; 
	border-radius: 12px !important;
	padding: 8px !important;
	margin-bottom: 12px;
	max-width: 480px;
	margin-left: auto;
	margin-right: auto;
	position: relative;
	display: flex;
	align-items: center;
	border: 1px solid rgba(0, 0, 0, 0.05);
}

.ios-segmented-tabs {
	height: 36px !important;
	border-radius: 9px !important;
}

/* Estilo individual de cada Tab */
.ios-tab {
	height: 36px !important;
	border-radius: 12px !important;
	transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1) !important;
	color: #6b7280 !important;
	font-size: 0.82rem !important;
	letter-spacing: -0.01em;
	min-width: 0 !important;
	z-index: 2 !important; /* Por encima del slider */
	text-transform: none !important;
	border: 1px solid rgba(0, 0, 0, 0.05);
}

/* Efecto de la pestaña activa */
.ios-tab.v-tab--active {
	color: white !important;
	background-color: transparent !important; /* El fondo lo da el slider */
}

/* Redefiniendo el Slider de Vuetify como la Píldora Deslizante */
::v-deep .v-tabs-bar {
	height: 36px !important;
	border-radius: 9px !important;
	background-color: transparent !important;
}

::v-deep .v-slide-group__content {
	height: 36px !important;
}

::v-deep .v-tabs-slider-wrapper {
	height: 36px !important; /* Altura de la píldora */
	z-index: 1 !important;
	bottom: 0 !important;
	transition: 0.35s cubic-bezier(0.4, 0, 0.2, 1) !important;
}

::v-deep .v-tabs-slider {
	/* background-color: white !important; */
	border-radius: 9px !important;
	height: 36px !important; /* Altura exacta del tab-bar */
	box-shadow: 0 1px 3px 0 rgba(0, 0, 0, 0.1), 0 1px 2px 0 rgba(0, 0, 0, 0.06);
}

/* Ajustes de iconos */
::v-deep .v-tab .v-icon {
	margin-right: 6px !important;
	opacity: 0.6;
	transition: color 0.3s ease;
}

::v-deep .v-tab--active .v-icon {
	color: white !important;
	opacity: 1;
}

/* Espaciado del contenido inferior */
.transparent-bg {
	background: transparent !important;
}


/* Animaciones suaves para el cambio de contenido */
::v-deep .v-window-x-transition-enter-active,
::v-deep .v-window-x-transition-leave-active,
::v-deep .v-window-x-reverse-transition-enter-active,
::v-deep .v-window-x-reverse-transition-leave-active {
	transition: 0.4s cubic-bezier(0.25, 0.8, 0.5, 1) !important;
}
</style>

