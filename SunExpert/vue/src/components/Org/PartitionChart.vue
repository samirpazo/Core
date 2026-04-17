<template> </template>

<script>
import * as d3 from "d3";

export default {
  name: "PartitionChart",
  props: {
    data: Object,
  },
  mounted() {
    this.createChart();
  },
  methods: {
    createChart() {
      const width = 928;
      const height = width;
      const radius = width / 6;

      const color = d3.scaleOrdinal(
        d3.quantize(d3.interpolateRainbow, this.data.children.length + 1)
      );

      const hierarchy = d3
        .hierarchy(this.data)
        .sum((d) => d.value)
        .sort((a, b) => b.value - a.value);
      const root = d3.partition().size([2 * Math.PI, hierarchy.height + 1])(
        hierarchy
      );
      root.each((d) => (d.current = d));

      const arc = d3
        .arc()
        .startAngle((d) => d.x0)
        .endAngle((d) => d.x1)
        .padAngle((d) => Math.min((d.x1 - d.x0) / 2, 0.005))
        .padRadius(radius * 1.5)
        .innerRadius((d) => d.y0 * radius)
        .outerRadius((d) => Math.max(d.y0 * radius, d.y1 * radius - 1));

      const svg = d3
        .create("svg")
        .attr("viewBox", [-width / 2, -height / 2, width, width])
        .style("font", "10px sans-serif");

      const path = svg
        .append("g")
        .selectAll("path")
        .data(root.descendants().slice(1))
        .join("path")
        .attr("fill", (d) => {
          while (d.depth > 1) d = d.parent;
          return color(d.data.name);
        })
        .attr("d", (d) => arc(d.current));

      this.$refs.chart.appendChild(svg.node());
    },
  },
};
</script>
