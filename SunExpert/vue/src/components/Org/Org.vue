<template>
  <div id="org" class="print-container">
    <show-dept
      v-if="chartV"
      :parent="chartV"
      :TypeNivel="TypeNivel"
      :level="level"
      @up="up()"
      :managerNameView="managerNameView"
      :report="report"
    ></show-dept>
    <draw-lines
      ref="drawLines"
      @loadLines="loadLines()"
      :refreshLine="refreshLine"
      v-if="chartV"
      :chart="chartV"
    />
  </div>
</template>

<script>
import ShowDept from "./ShowDep";
import DrawLines from "./DrawLines";

export default {
  name: "Org",
  components: { ShowDept, DrawLines },

  data() {
    return {
      isLoading: false,
      showOrgChart: true,
      loadBox: false,
      refreshLine: false,
      orgArray: [],
      data: [],
      chartV: null,
      chart: null,
      people: [],
      nodes: [],
      config: {
        nodeBaseWidth: 70, // Corresponde a --dept-width en OrgBox.vue en .department
        nodeBaseHeight: 50, // Corresponde a --dept-height en OrgBox.vue en .department
        nodeMarginTop: 10, // Corresponde a --dept-margin-top en OrgBox.vue en .department
        nodeMarginBottom: 2, // Corresponde a --dept-margin-bottom en OrgBox.vue en .department
        // Espaciado adicional deseado entre nodos
        extraVerticalSpacing: 1,
        extraHorizontalSpacing: 5,
      },
    };
  },
  props: {
    parent: { type: Object, default: {} },
    level: { type: Number, default: 0 },
    managerNameView: Boolean,
    id: 0,
    report: false,
    TypeWorker: { type: Number, default: 0 },
    TypePosition: { type: Number, default: 0 },
    TypeNivel: { type: Number, default: 0 },
  },
  methods: {
    assignTreePositions(root) {
      let x = 0;
      const self = this.config; // Para acceder a this.nodeBaseWidth, etc.

      function dfs(node) {
        // Espaciado vertical total = altura del nodo + margen superior + margen inferior + espaciado extra
        const verticalSpacePerLevel =
          self.nodeBaseHeight +
          self.nodeMarginTop +
          self.nodeMarginBottom +
          self.extraVerticalSpacing;
        node.y = (node.level ?? 0) * verticalSpacePerLevel;

        if (node.children && node.children.length > 0) {
          for (let i = node.children.length - 1; i >= 0; i--) {
            dfs(node.children[i]);
          }
          node.x =
            (node.children[0].x + node.children[node.children.length - 1].x) /
            2;
        } else {
          // Espaciado horizontal total = ancho del nodo + espaciado extra horizontal
          const horizontalSpacePerNode =
            self.nodeBaseWidth + self.extraHorizontalSpacing;
          node.x = x * horizontalSpacePerNode;
          x++;
        }
      }
      dfs(root);

      let minX = Infinity;
      function findMinX(node) {
        if (node.x < minX) minX = node.x;
        if (node.children) node.children.forEach(findMinX);
      }
      findMinX(root);

      const initialLeftMargin = 60; // Margen izquierdo base para todo el gráfico
      const offset = initialLeftMargin - minX;
      function applyOffset(node) {
        node.x += offset;
        if (node.children) node.children.forEach(applyOffset);
      }
      applyOffset(root);
    },
    onInit: function(panzoomInstance, id) {
      const container = document.getElementById(id);
      const {
        width: containerWidth,
        height: containerHeight,
      } = container.getBoundingClientRect();

      const content = container.firstElementChild;
      const {
        width: contentWidth,
        height: contentHeight,
      } = content.getBoundingClientRect();

      const offsetX = (containerWidth - contentWidth) / 2;
      const offsetY = (containerHeight - contentHeight) / 2;

      panzoomInstance.setMaxZoom(1);
      panzoomInstance.setMinZoom(1);
      panzoomInstance.zoomAbs(0, 0, 1);

      panzoomInstance.moveTo(offsetX, offsetY);
    },
    processData(dept, orgArray) {
      let positionChild = 1;

      if (dept.level >= this.level) {
        dept.OrgIsAsistent = dept.OrgIsAsistent == 1 ? true : false;
        dept.showChildren = true;
        orgArray.push(dept);

        // Inicializar el array de posiciones de hijos en el parent si no existe
        if (!dept.childPositions) {
          dept.childPositions = [];
        }

        dept.children = dept.children || [];
        dept.children.forEach((c) => {
          c.parent = dept;
          c.position = positionChild;

          // Añadir la posición del hijo al array del parent
          dept.childPositions.push({
            childId: c.value,
            position: positionChild,
          });

          // Guardar la posición del padre como hijo en el hijo
          c.parentPositionAsChild = positionChild;

          positionChild++;
          c.parentHierarchy = dept.level;

          this.processData(c, orgArray);
        });
      }

      return { dept: dept, orgArray: orgArray };
    },
    loadLines() {
      this.$nextTick().then(() => {});
    },
    up() {
      this.refreshLine = !this.refreshLine;
      this.$nextTick(function() {
        this.$emit("upOrg");
        this.$emit("printImg");
      });
    },
    load() {
      if (this.isLoading) return;
      this.isLoading = true;
      this.chartV = this.parent;
      // Asigna posiciones antes de renderizar
      if (this.chartV) {
        this.assignTreePositions(this.chartV);
      }
    },
    exportChartAsImage() {
      const orgElement = document.getElementById("org");
      html2canvas(orgElement).then((canvas) => {
        const imgData = canvas.toDataURL("image/png");
        const pdf = new jsPDF();
        pdf.addImage(imgData, "PNG", 10, 10, 180, 160);
        pdf.save("org-chart.pdf");
      });
    },
  },
  mounted() {
    this.load();
  },
  updated() {
    //emitir el evento de actualización solo 1 vez por llamada
    if (this.chartV) {
      this.load();
    }
  },
  watch: {
    TypeWorker() {},
    TypePosition() {},
    id: function(val, val2) {},
    level: function(val, val2) {},
  },
};
</script>

<style scoped>
#print-container {
  width: 100%;
  height: auto;
  display: flex;
  align-items: center;
  justify-content: center;
}

#org {
  position: relative;
  display: inline-block;
  text-align: center;
  box-sizing: border-box;
  /* min-width: 300px; */
  -ms-user-select: none;
  user-select: none;
  background-color: white;
  cursor: grab;
  height: auto !important;
}

.chart-container {
  margin: 0px;
  display: inline-block;
}

.arrow {
  font-size: 30px;
  position: absolute;
  bottom: 0px;
  right: 0px;
  margin: -8px;
}

.down {
  cursor: zoom-in;
}

.up {
  cursor: zoom-out;
}

.panzom {
  height: auto !important;
  width: 100%;
}

@media print {
  #print-container {
    transform: scale(1);
    transform-origin: top left;
  }
}
</style>
