<template>
  <div class="map-container">
    <l-map :zoom="zoom" :center="center" style="height: 400px; width: 100%;">
      <!-- 🌍 Satélite StadiaMaps -->
      <l-tile-layer :url="stadiaSatelliteUrl" :attribution="attribution" />

      <!-- 📍 Marcadores desde JSON -->
      <l-marker
        v-for="(point, index) in points"
        :key="index"
        :lat-lng="[point.lat, point.lng]"
        :icon="customIcon"
      >
        <l-popup>{{ point.name }}</l-popup>
      </l-marker>
    </l-map>

    <button @click="exportKML" style="margin-top: 10px;">
      📤 Exportar KML
    </button>
  </div>
</template>

<script>
import { LMap, LTileLayer, LMarker, LPopup } from 'vue2-leaflet';
import L from 'leaflet';

export default {
  name: 'MapWithKMLExport',
  components: { LMap, LTileLayer, LMarker, LPopup },
  data() {
    return {
      zoom: 6,
      center: [-9.19, -75.0152], // Centro del Perú
      stadiaSatelliteUrl: 'https://tiles.stadiamaps.com/tiles/alidade_satellite/{z}/{x}/{y}{r}.jpg',
      attribution: '© Stadia Maps | © OpenStreetMap',
      customIcon: L.icon({
        iconUrl: 'https://cdn-icons-png.flaticon.com/256/684/684908.png',
        iconSize: [32, 32]
      }),
      // 📌 JSON de ejemplo
      points: [
        { name: 'Piura', lat: -5.1945, lng: -80.6328 },
        { name: 'Lima', lat: -12.0464, lng: -77.0428 },
        { name: 'Cusco', lat: -13.5319, lng: -71.9675 }
      ]
    };
  },
  methods: {
    exportKML() {
      let kml =
        `<?xml version="1.0" encoding="UTF-8"?>\n` +
        `<kml xmlns="http://www.opengis.net/kml/2.2">\n` +
        `<Document>\n` +
        `<name>Puntos exportados</name>\n`;

      this.points.forEach(p => {
        kml += `
          <Placemark>
            <name>${p.name}</name>
            <Point>
              <coordinates>${p.lng},${p.lat},0</coordinates>
            </Point>
          </Placemark>
        `;
      });

      kml += `</Document>\n</kml>`;

      const blob = new Blob([kml], { type: 'application/vnd.google-earth.kml+xml' });
      const url = URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = 'Lotes.kml';
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
    }
  }
};
</script>

<style scoped>
@import "~leaflet/dist/leaflet.css";
</style>
