<template>
  <!-- Overlay transparente para cerrar al clic fuera -->
  <div v-show="visible" class="ctx-menu-overlay" @click="$emit('close')" @contextmenu.prevent="$emit('close')">
    <div :style="styleObj" class="ctx-menu" @click.stop @contextmenu.prevent>
      <ul>
        <li v-for="(item, i) in items" :key="i" @click="click(item)">{{ item.label }}</li>
      </ul>
    </div>
  </div>
</template>

<script>
export default {
  name: 'MapContextMenu',
  props: { visible: Boolean, x: Number, y: Number, items: { type: Array, default: ()=>[] } },
  computed: {
    styleObj(){ return { position:'fixed', top: (this.y||0)+'px', left:(this.x||0)+'px', zIndex: 10001 } }
  },
  mounted() {
    document.addEventListener('keydown', this.onEscape)
  },
  beforeDestroy() {
    document.removeEventListener('keydown', this.onEscape)
  },
  methods: {
    click(item){ this.$emit('select', item); this.$emit('close'); },
    onEscape(e){ if(e.key === 'Escape' && this.visible) this.$emit('close') }
  }
}
</script>

<style scoped>
.ctx-menu-overlay{ position:fixed; top:0; left:0; right:0; bottom:0; z-index:10000; background:transparent; }
.ctx-menu{ background:#fff; border:1px solid #ddd; border-radius:6px; box-shadow:0 4px 12px rgba(0,0,0,.15); min-width:180px; }
.ctx-menu ul{ list-style:none; padding:6px 0; margin:0; }
.ctx-menu li{ padding:8px 12px; cursor:pointer; font-size:14px; }
.ctx-menu li:hover{ background:#f5f5f5; }
</style>
