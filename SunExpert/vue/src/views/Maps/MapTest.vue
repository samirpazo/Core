<template>
  <v-container fluid>
    <v-row>
      <v-col cols="12" md="3">
        <v-text-field v-model="apiBase" label="MapService API Base" hint="Ej: http://localhost:5001" persistent-hint></v-text-field>
        <v-btn color="primary" small @click="loadAll">Cargar</v-btn>
        <v-divider class="my-4"></v-divider>
        <div class="mb-4">
          <div><strong>Crear</strong></div>
          <v-radio-group v-model="mode" row>
            <v-radio label="Fundo" value="fundos"></v-radio>
            <v-radio label="Lote" value="lotes"></v-radio>
            <v-radio label="Sublote" value="sublotes"></v-radio>
          </v-radio-group>
          <v-text-field v-if="mode==='lotes'" v-model.number="parentId" label="FundoId"></v-text-field>
          <v-text-field v-if="mode==='sublotes'" v-model.number="parentId" label="LoteId"></v-text-field>
          <v-text-field v-model="nombre" label="Nombre"></v-text-field>
          <v-text-field v-if="mode==='fundos'" v-model="propietario" label="Propietario"></v-text-field>
          <v-text-field v-if="mode==='lotes'" v-model="uso" label="Uso"></v-text-field>
          <v-alert type="info" dense outlined class="mt-2">Haz clic en el botón Dibujar y traza el polígono en el mapa.</v-alert>
          <v-btn color="success" small class="mr-2" @click="startDraw">Dibujar</v-btn>
          <v-btn color="warning" small class="mr-2" @click="startEdit">Editar</v-btn>
          <v-btn color="error" small @click="startDelete">Eliminar</v-btn>
        </div>
        <v-divider class="my-4"></v-divider>
        <div>
          <div><strong>Capas</strong></div>
          <v-checkbox v-model="visible.fundos" label="Fundos"></v-checkbox>
          <v-checkbox v-model="visible.lotes" label="Lotes"></v-checkbox>
          <v-checkbox v-model="visible.sublotes" label="Sublotes"></v-checkbox>
        </div>
      </v-col>
      <v-col cols="12" md="9">
        <div id="map" style="height: calc(100vh - 140px);"></div>
      </v-col>
    </v-row>
  </v-container>
</template>

<script>
import L from 'leaflet'
import 'leaflet/dist/leaflet.css'
import 'leaflet-draw/dist/leaflet.draw.css'

export default {
  name: 'MapTest',
  data(){
    return {
      apiBase: localStorage.getItem('mapsApi') || 'http://localhost:25736',
      map: null,
      layers: { fundos: null, lotes: null, sublotes: null },
      visible: { fundos: true, lotes: true, sublotes: true },
      mode: 'fundos',
      parentId: null,
      nombre: '',
      propietario: '',
      uso: ''
    }
  },
  watch: {
    visible: {
      deep: true,
      handler(){ this.updateVisibility() }
    },
    apiBase(val){ localStorage.setItem('mapsApi', val) }
  },
  mounted(){
    this.map = L.map('map').setView([-5.19449, -80.63282], 14)
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', { attribution: '© OSM' }).addTo(this.map)

    this.editGroup = L.featureGroup().addTo(this.map)

    const onEach = (feature, layer)=>{ layer.feature = feature; this.editGroup.addLayer(layer) }
    this.layers.fundos = L.geoJSON(null, { style: { color:'#0a7', weight:2 }, onEachFeature: onEach }).addTo(this.map)
    this.layers.lotes = L.geoJSON(null, { style: { color:'#07a', weight:1.5 }, onEachFeature: onEach }).addTo(this.map)
    this.layers.sublotes = L.geoJSON(null, { style: { color:'#a70', weight:1 }, onEachFeature: onEach }).addTo(this.map)

    this.map.on('moveend', this.loadAll)
    this.loadAll()
  },
  methods: {
    startDraw(){
      if(!window.L) window.L = L;
      if(!window.L.Draw){ try { require('leaflet-draw'); } catch(e){} }
      if(!L.Control || !L.Draw){ this.$fun && this.$fun.alert('Leaflet.draw no cargó', 'warning'); return; }
      if(this.drawControl){ this.map.removeControl(this.drawControl); }
      this.drawControl = new L.Control.Draw({
        draw: { polygon:true, rectangle:false, polyline:false, circle:false, marker:false, circlemarker:false },
        edit: false
      })
      this.map.addControl(this.drawControl)
      const once = async (e)=>{
        const layer = e.layer
        const gj = layer.toGeoJSON()
        const feature = { type:'Feature', geometry: gj.geometry, properties: { nombre: this.nombre } }
        try{
          if(this.mode==='fundos'){
            feature.properties.propietario = this.propietario
            await fetch(`${this.apiBase}/api/fundos`, { method:'POST', headers:{'Content-Type':'application/json'}, body: JSON.stringify(feature) })
          }else if(this.mode==='lotes'){
            if(!this.parentId){ this.$fun && this.$fun.alert('FundoId requerido', 'warning'); return; }
            feature.properties.uso = this.uso
            await fetch(`${this.apiBase}/api/lotes?fundoId=${this.parentId}`, { method:'POST', headers:{'Content-Type':'application/json'}, body: JSON.stringify(feature) })
          }else{
            if(!this.parentId){ this.$fun && this.$fun.alert('LoteId requerido', 'warning'); return; }
            await fetch(`${this.apiBase}/api/sublotes?loteId=${this.parentId}`, { method:'POST', headers:{'Content-Type':'application/json'}, body: JSON.stringify(feature) })
          }
          this.loadAll()
        }catch(err){ console.error(err); this.$fun && this.$fun.alert('No se pudo guardar', 'error') }
        this.map.off(L.Draw.Event.CREATED, once)
        this.map.removeControl(this.drawControl)
      }
      this.map.on(L.Draw.Event.CREATED, once)
    },
    startEdit(){
      if(!window.L) window.L = L;
      if(!window.L.Draw){ try { require('leaflet-draw'); } catch(e){} }
      if(this.drawControl){ this.map.removeControl(this.drawControl); }
      this.drawControl = new L.Control.Draw({ draw:false, edit: { featureGroup: this.editGroup, edit: true, remove: false }})
      this.map.addControl(this.drawControl)
      const onEdited = async (e)=>{
        const layers = e.layers.getLayers()
        for(const layer of layers){
          const f = layer.toGeoJSON()
          const props = layer.feature?.properties || {}
          const id = props.id
          const nivel = (props.nivel||'').toLowerCase()
          const tabla = nivel==='fundo' ? 'fundos' : nivel==='lote' ? 'lotes' : 'sublotes'
          if(id && tabla){ await fetch(`${this.apiBase}/api/${tabla}/${id}`, { method:'PUT', headers:{'Content-Type':'application/json'}, body: JSON.stringify(f) }) }
        }
        this.map.off('draw:edited', onEdited)
        this.map.removeControl(this.drawControl)
        this.loadAll()
      }
      this.map.on('draw:edited', onEdited)
    },
    startDelete(){
      if(!window.L) window.L = L;
      if(!window.L.Draw){ try { require('leaflet-draw'); } catch(e){} }
      if(this.drawControl){ this.map.removeControl(this.drawControl); }
      this.drawControl = new L.Control.Draw({ draw:false, edit: { featureGroup: this.editGroup, edit: false, remove: true }})
      this.map.addControl(this.drawControl)
      const onDeleted = async (e)=>{
        const layers = e.layers.getLayers()
        for(const layer of layers){
          const props = layer.feature?.properties || {}
          const id = props.id
          const nivel = (props.nivel||'').toLowerCase()
          const tabla = nivel==='fundo' ? 'fundos' : nivel==='lote' ? 'lotes' : 'sublotes'
          if(id && tabla){ await fetch(`${this.apiBase}/api/${tabla}/${id}`, { method:'DELETE' }) }
        }
        this.map.off('draw:deleted', onDeleted)
        this.map.removeControl(this.drawControl)
        this.loadAll()
      }
      this.map.on('draw:deleted', onDeleted)
    },
    async loadAll(){
      try{
        const b = this.map.getBounds()
        const q = `?minLon=${b.getWest()}&minLat=${b.getSouth()}&maxLon=${b.getEast()}&maxLat=${b.getNorth()}`
        const [fundos, lotes, sublotes] = await Promise.all([
          fetch(`${this.apiBase}/api/fundos${q}`).then(r=>r.json()),
          fetch(`${this.apiBase}/api/lotes`).then(r=>r.json()),
          fetch(`${this.apiBase}/api/sublotes`).then(r=>r.json())
        ])
        this.editGroup.clearLayers()
        this.layers.fundos.clearLayers().addData(fundos)
        this.layers.lotes.clearLayers().addData(lotes)
        this.layers.sublotes.clearLayers().addData(sublotes)
        this.updateVisibility()
      }catch(e){
        console.error(e)
        this.$fun && this.$fun.alert('No se pudo cargar capas', 'warning')
      }
    },
    updateVisibility(){
      Object.keys(this.layers).forEach(k => {
        const layer = this.layers[k]
        if(!layer) return
        if(this.visible[k]){
          if(!this.map.hasLayer(layer)) layer.addTo(this.map)
        }else{
          if(this.map.hasLayer(layer)) this.map.removeLayer(layer)
        }
      })
    }
  }
}
</script>

<style scoped>
#map :deep(.leaflet-container) { background: #f9f9f9; }
</style>
