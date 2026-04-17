<template>
  <div id="draw-lines" class="">
    <svg id="svg" class="graph_lines">
      <path
        v-if="lines.length > 0"
        v-for="line in lines"
        :d="line.d"
        :style="line.style"
        fill="transparent"
      ></path>
    </svg>
  </div>
</template>

<script>
export default {
  name: "draw-lines",
  props: { refreshLine: Boolean, chart: Object },
  data: function() {
    return {
      lines: [],
      branchColors: {}, // Almacena los colores por rama (PstParentID)
    };
  },
  methods: {
    refreshLines() {
      this.lines = [];
      this.$nextTick(() => {
        this.addLine();
      });
    },
    addLine() {
      if (this.chart) {
        this.lines = this.updateLines(this.chart, []);
      }
    },
    getLineStyle(line, color, width) {
      // Devuelve el string de style para la línea
      return `stroke:${color};stroke-width:${width};transition:stroke-width 0.2s,stroke 0.2s;`;
    },
    updateLines(position, lines) {
      var svg = document.getElementById("svg");
      var xparent = document.getElementById("org"); // Este es el div#org de Org.vue

      if (!svg || !xparent) {
        // console.warn("SVG o elemento padre 'org' no encontrado en DrawLines");
        return lines;
      }
      const orgActualWidth = Math.max(xparent.offsetWidth, xparent.scrollWidth);
      const orgActualHeight = Math.max(
        xparent.offsetHeight,
        xparent.scrollHeight
      );

      svg.style.width = orgActualWidth + "px";
      svg.style.height = orgActualHeight + "px";

      // Asignar color al nodo actual
      if (position.level === 1) {
        // Nivel 1: Color fijo (gris)
        position.color = "#b6b4b4";
      } else {
        // A partir del nivel 2: Color único por rama (PstParentID)
        if (!this.branchColors[position.value]) {
          let newColor;
          do {
            newColor = this.getRandomColor();
          } while (Object.values(this.branchColors).includes(newColor)); // Verificar si el color ya está en uso
          this.branchColors[position.value] = newColor;
        }
        position.color = this.branchColors[position.value];
      }
      if (!position || !position.children) return lines; // Añadir guarda

      var line;
      position.children.forEach((child) => {
        // Pasar el color del padre al hijo
        child.color = position.color;

        line = this.getLine(child);
        if (line && line.d) {
          // Guarda el color original para restaurar en mouseleave
          line.originalColor = child.color;
          line.style = this.getLineStyle(line, child.color, 1);
          lines.push(line);
          this.updateLines(child, lines); // Continuar con los hijos
        }
      });
      //console.log("lines", lines);

      return lines;
    },
    getLine(position) {
      if (position.isFake) {
        return { d: "", style: "height: 150px;" };
      }

      var pos = this.getPosOfElement(position);
      if (!pos.parent) return null;

      var x = document.getElementById("org");
      var scale = x.offsetWidth
        ? 1 / (x.getBoundingClientRect().width / x.offsetWidth)
        : 1;

      const startX = Math.round(pos.parent.x + pos.parent.width / 2) * scale;
      const startY = Math.round(pos.parent.y + pos.parent.height) * scale;
      const endX = Math.round(pos.element.x + pos.element.width / 2) * scale;
      const endY = Math.round(pos.element.y) * scale;

      let d = `M${startX} ${startY} V${startY + 6} H${endX} V${endY}`;
      let style = `stroke:${position.color || "#b6b4b4"};stroke-width:3`;

      // const controlPointOffset = 40;
      // if (position.level - position.parent.level > 1) {
      //   d = `
      // M${startX} ${startY}
      // L${startX} ${startY + 20}
      // L${endX} ${startY + 20}
      // V${endY}`;
      // } else {
      //   d = `
      // M${startX} ${startY}
      // C${startX} ${startY + controlPointOffset}, ${endX} ${startY + controlPointOffset
      //     }, ${endX} ${endY}`;
      // }

      return { d, style };
    },
    getPosOfElement(dept) {
      if (dept.value === undefined) {
        return { parent: null, element: null };
      }

      var parentElement = document.getElementById("ID_" + dept.parent.value);
      var childElement = document.getElementById("ID_" + dept.value);
      if (!parentElement || !childElement) return { parent: null };

      var pos = {
        parent: parentElement.getBoundingClientRect(),
        element: childElement.getBoundingClientRect(),
      };

      var chartpos = document.getElementById("org").getBoundingClientRect();

      if (pos.parent) {
        pos.parent.x = pos.parent.left - chartpos.left;
        pos.parent.y = pos.parent.top - chartpos.top;
      }
      pos.element.x = pos.element.left - chartpos.left;
      pos.element.y = pos.element.top - chartpos.top;
      return pos;
    },
    getRandomColor() {
      const letters = "0123456789ABCDEF";
      let color = "#";
      for (let i = 0; i < 6; i++) {
        color += letters[Math.floor(Math.random() * 16)];
      }
      return color;
    },
  },
  watch: {
    refreshLine: function() {
      this.$nextTick(() => {
        if (this.chart) this.refreshLines();
      });
    },
    TypeDiagram(val) {
      this.$nextTick(() => {
        if (!val && this.$refs.drawLines) {
          this.$refs.drawLines.refreshLine &&
            this.$refs.drawLines.refreshLine();
        }
      });
    },
    chart: {
      // Observar cambios en el chart directamente
      handler(newChart) {
        if (newChart) {
          this.$nextTick(() => {
            this.refreshLines();
          });
        }
      },
      deep: true, // Por si la estructura interna del chart cambia
    },
  },
  mounted() {
    this.$nextTick().then(() => {
      this.$emit("loadLines");
    });
    if (this.chart) {
      // Asegurarse que chart exista
      this.refreshLines();
    }
  },
};
</script>

<style scoped>
.graph_lines {
  width: 100%; /* O un ancho dinámico si es necesario */
  position: absolute;
  top: 0px;
  left: 0px;
  z-index: 0;
  /* cursor: pointer; */
}
</style>
