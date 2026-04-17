<template>
  <div>
    <s-crud
      title="Grupo Ocupacional"
      ref="scrudOccupationalGroup"
      :config="configOccupationalGroup"
      add
      edit
      remove
      @save="saveOcupationalGroup($event)"
      @removed="onRemovedOgr"
    >
      <template v-slot="props">
        <v-container>
          <v-row>
            <v-col class="s-col-form">
              <s-text label="Código de Grupo" v-model="props.item.OgrCode"></s-text>
            </v-col>
            <v-col class="s-col-form">
              <s-text label="Nombre de Grupo" v-model="props.item.OgrName"></s-text>
            </v-col>
            <v-col class="s-col-form">
              <s-text label="Descripción" v-model="props.item.OgrDescription"></s-text>
            </v-col>
          </v-row>
        </v-container>
      </template>
    </s-crud>
    <s-crud
      title="Nivel Jerárquico"
      :config="configHierarchicalLevel"
      add
      edit
      remove
      ref="scrudHierarchicalLevel"
      @save="saveHierarchicalLevel($event)"
    >
      <template v-slot="props">
        <v-container>
          <v-row>
            <v-col class="s-col-form">
              <s-text label="Código de Nivel" v-model="props.item.HlvCode"></s-text>
            </v-col>
            <v-col class="s-col-form">
              <s-text label="Nombre de Nivel" v-model="props.item.HlvName"></s-text>
            </v-col>
            <v-col class="s-col-form">
              <s-text label="Descripción" v-model="props.item.HlvDescription"></s-text>
            </v-col>
            <v-col class="s-col-form">
              <s-select
                :key="listOgrKey" 
                label="Grupo Ocupacional"
                v-model="props.item.OgrID"
                :items="List_occupationalGroup"
                @input="onSelectOgr(props.item, $event)"
              ></s-select>
            </v-col>
          </v-row>
        </v-container>
      </template>
    </s-crud>
  </div>
</template>

<script>
import _sHierarchicalLevelService from "@/services/HumanResource/OrganizationalStructure/HmnHierarchicalLevelService.js";
import _sOccupationalGroupService from "@/services/HumanResource/OrganizationalStructure/HmnOccupationalGroupService.js";

export default {
  components: {},
  data() {
    return {
      configOccupationalGroup: {
        model: {
          OgrID: "ID",
        },
        service: _sOccupationalGroupService,
        headers: [
          { text: "ID", value: "OgrID" },
          { text: "Código", value: "OgrCode" },
          { text: "Nombre", value: "OgrName" },
          { text: "Descripción", value: "OgrDescription" },
        ],
        filter: {},
      },
      configHierarchicalLevel: {
        model: {
          HlvID: "ID",
        },
        service: _sHierarchicalLevelService,
        headers: [
          { text: "ID", value: "HlvID" },
          { text: "Codigo", value: "HlvCode" },
          { text: "Nivel", value: "HlvName" },
          { text: "Descripción", value: "HlvDescription" },
          { text: "Grupo Ocupacional", value: "OgrName" },
        ],
        filter: {},
      },
      List_occupationalGroup: [],
      listOgrKey: 0,
    };
  },
  watch: {},
  computed: {},
  methods: {
    onSelectOgr(row, val) {
      const found = this.List_occupationalGroup.find(x => x.value === val || x.OgrID === val);
      if (found) row.OgrCode = found.OgrCode || found.text;
    },
    async onRemovedOgr() {
      await this.refresfhOcupationalGroup();
      const validIDs = new Set(this.List_occupationalGroup.map(g => g.value));
      if (this.$refs.scrudHierarchicalLevel?.desserts) {
        this.$refs.scrudHierarchicalLevel.desserts.forEach(h => {
          if (h.OgrID && !validIDs.has(h.OgrID)) {
            h.OgrID = null;
            h.OgrCode = "";
          }
        });
      }
      this.$refs.scrudHierarchicalLevel.refresh();
    },
    saveOcupationalGroup(item) {
      _sOccupationalGroupService.save(item, this.$fun.getUserID())
        .then(() => this.$fun.alert("Grupo Ocupacional guardado", "success"))
        .finally(async () => {
          this.$refs.scrudOccupationalGroup.refresh();
          await this.refresfhOcupationalGroup();
        });
    },
    saveHierarchicalLevel(item) {
      _sHierarchicalLevelService.save(item, this.$fun.getUserID())
        .then(() => this.$fun.alert("Nivel Jerárquico guardado", "success"))
        .finally(() => this.$refs.scrudHierarchicalLevel.refresh());
    },
    async refresfhOcupationalGroup() {
      const resp = await _sOccupationalGroupService.list(this.$fun.getUserID(), { t: Date.now() }); // evita caché si tu método añade params
      const arr = resp?.data || resp || [];
      this.List_occupationalGroup = arr.map(o => ({
        ...o,
        text: o.OgrCode,
        value: o.OgrID
      }));
      this.listOgrKey++;
    },
  },
  async mounted() {
    await this.refresfhOcupationalGroup();
  }
};
</script>
