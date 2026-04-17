<template>
  <div class="org-chart-table">
    <!-- Columna de niveles -->
    <!-- <div class="levels-column">
      <div
        v-for="levelData in levels"
        :key="levelData.DedValue"
        class="level-label"
        v-if="getChildrenByLevel(levelData.DedValue).length > 0"
      >
        {{ levelData.DedDescription }}
      </div>
    </div -->
    <!-- Columna de puestos -->
    <div class="org-column">
      <div
        v-for="levelData in levels"
        :key="levelData.DedValue"
        class="level-row"
        v-if="getChildrenByLevel(levelData.DedValue).length > 0"
      >
        <div class="level-nodes">
          <div
            v-for="child in getChildrenByLevel(levelData.DedValue)"
            :key="child.value"
            :style="getChildStyle(child)"
          >
            <dept-box
              :managerNameView="managerNameView"
              :department-data="child"
              :level="child.level"
              type="column"
            ></dept-box>
          </div>
        </div>
      </div>
    </div>
    <!-- Las líneas del organigrama -->
    <!-- <draw-lines
      @loadLines="loadLines()"
      :refreshLine="refreshLine"
      v-if="chartV"
      :chart="chartV"
    ></draw-lines> -->
  </div>
</template>
<script>
import DeptBox from "./OrgBox";
import DrawLines from "./DrawLines";
import _sDefinition from "@/services/General/DefinitionService.js";

export default {
  name: "ShowDept",
  components: { DeptBox, DrawLines },
  props: {
    managerNameView: Boolean,
    parent: {
      type: Object,
      required: true,
      default: null,
    },
    level: {
      type: Number,
      required: true,
      default: 0,
    },
    TypeNivel: {
      type: Number,
      required: true,
      default: 0,
    },
  },

  data() {
    return {
      showChildren: false,
      nivel: 0,
      refreshLine: false,
      chartV: null,
      levels: [],
    };
  },
  watch: {
    parent() {
      this.$nextTick(function() {
        this.$emit("up");
      });
    },
    managerNameView() {
      this.$nextTick(function() {
        this.$emit("up");
      });
    },
  },
  mounted() {
    this.$nextTick(function() {
      this.$emit("up");
    });
  },

  computed: {
    hierarchyChildren() {
      let children = this.parent.children.filter((e) => e.OrgIsAsistent == 0);
      this.nivel = this.level + 1;
      return children;
    },
    staffChildren() {
      var staff = this.parent.children.filter((e) => e.OrgIsAsistent == 1);
      var result = [];
      staff.forEach((e, i) => {
        if (i % 2 === 0) result.push({ left: e, right: null });
        else result[result.length - 1].right = e;
      });
      return result;
    },
    unassignedChildren() {
      return this.getAllChildren(this.parent).filter(
        (child) => child.level === 0 && !child.parent
      );
    },
  },
  methods: {
    getChildrenByLevel(level) {
      const roots = [];
      if (this.parent && this.parent.level === level) {
        roots.push(this.parent);
      }

      // Obtener todos los hijos del nivel actual
      const children = this.getAllChildren(this.parent).filter((child) => {
        if (child.level === 0 && child.parent) {
          return child.parent.level === level - 1;
        }
        return child.level === level;
      });

      // Evitar procesar nodos ficticios y manejar correctamente los niveles
      const validChildren = children.filter((child) => !child.isFake);

      // Centrar hijos debajo de sus padres
      const maxItems = Math.max(
        ...this.levels.map((l) => validChildren?.length)
      );
      const mappedChildren = validChildren.map((child, index) => {
        const offset = Math.floor((maxItems - validChildren?.length) / 2);
        child.gridPosition = index + offset;
        return child;
      });

      // Retorna la raíz si corresponde, o los hijos del nivel
      return roots.length > 0 ? roots : mappedChildren;
    },

    getChildStyle(child) {
      const parent = child.parent;

      if (parent) {
        let marginPY = 0;
        let marginPX = 0;
        if (parent.children?.length > 0) {
          marginPY = 8 * Math.max(1, 8 - parent.level * 1.5);
          marginPX = 5 * Math.max(1, 8 - parent.level * 1.5);
        }
        return {
          margin: `0 ${marginPX + "px 0" + marginPY}px`, // Espacio entre nodos
        };
      }
      return {};
    },

    getParentStyle(child) {
      var count = 0;
      // Calcular el margen para centrar los hijos debajo del padre
      const marginPX = count > 0 ? 5 * count : 0;
      const marginPY = count > 0 ? 8 * count : 0;
      const top = 40;
      return {
        //padding: `0 ${top + marginPX}px`,
        //hacer flotar
        //margin: `${(marginPY) + 'px ' + marginPX}px`, // Espacio entre nodos
        //display: `flex`,
        //marginTop: `${top}px`,
        //border: `blue 5px solid`, // Estilo para los padres (azul)
      };
    },

    getColspan(child) {
      if (child.children && child.children.length > 0) {
        return child.children.length;
      }
      return 1;
    },

    getRowspan(child) {
      if (child.children && child.children.length > 0) {
        return 1;
      }
      return 1;
    },

    getLevel(child) {
      if (child.level === 0 && child.parent) {
        return child.parent.level + 1;
      }
      return child.level;
    },

    getAllChildren(parent) {
      let children = [];
      if (parent.children) {
        parent.children.forEach((child) => {
          if (!child.isFake && !children.some((c) => c.value === child.value)) {
            children.push(child);
            children = children.concat(this.getAllChildren(child));
          }
        });
      }
      return children;
    },

    loadLines(v) {
      this.$nextTick().then(() => {
        this.refreshLine = !this.refreshLine;
      });
    },
  },
  created() {
    const objSelectDefinition = {};
    objSelectDefinition.defID = 1519;
    objSelectDefinition.dgrID = 0;
    objSelectDefinition.requestID = this.$fun.getUserID();
    this.$http
      .post(
        _sDefinition.definitiongroupURL(),
        {},
        {
          params: objSelectDefinition,
        }
      )
      .then((r) => {
        if (r.status == 200) {
          this.levels = r.data;
        }
      });
  },
  mounted() {
    this.$nextTick(() => {
      setTimeout(() => {
        this.$emit("up");
        this.refreshLine = !this.refreshLine;
      }, 100);
    });
  },
};
</script>

<style scoped>
.org-chart-table {
  display: flex;
  flex-direction: row;
  align-items: flex-start;
  position: relative;
}

.levels-column {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  margin-right: 20px;
  min-width: 120px;
}

.level-label {
  height: 120px;
  display: flex;
  align-items: center;
  justify-content: flex-end;
  font-weight: bold;
  flex-direction: row;
}

.org-column {
  flex: 1;
  display: flex;
  flex-direction: column;
  align-items: center;
}
.level-row {
  height: 120px;
  display: flex;
  flex-direction: row;
  width: 100%;
}

.level-nodes {
  display: flex;
  flex-direction: row;
  justify-content: space-evenly;
  gap: 50px;
  width: 100%;
}
</style>
