<template>
  <div class="weekly-report-container">
    <div class="report-header">
      <h4 class="report-title">Proyección vs Real</h4>
      <p class="report-subtitle">Análisis semanal de jabas</p>
    </div>

    <v-row dense style="align-items: center; display: flex">
      <v-col cols="12" sm="4" md="3">
        <S-select
          :items="years"
          label="Año"
          dense
          outlined
          hide-details
          v-model="yearLocal"
          clearable
        />
      </v-col>
      <v-col cols="12" sm="4" md="4">
        <s-select-lot label="Sub Lote" clearable v-model="fltIdLocal" full noDefault />
      </v-col>
      <v-col class="s-col-form" md="3">
        <s-select-campaign-area
          label="Campaña"
          v-model="cmaIdLocal"
          noDefault
          clearable
          typeArea="1"
          full
        />
      </v-col>
    </v-row>

    <div v-if="loading" class="loading-state">
      <v-progress-circular indeterminate color="primary" size="48"></v-progress-circular>
      <p class="mt-4">Cargando datos...</p>
    </div>
    <div v-else ref="chartContainer" class="chart-wrapper"></div>
  </div>
</template>

<script>
import WeeklyProjectionService from "@/services/Technicalassistance/WeeklyProjectionService";
import * as d3 from "d3";
import fun from "@/plugins/fun";
import SSelectLot from "@/components/HarvestSchedule/SSelectLot.vue";

export default {
  name: "TasReportWeeklyProyectionXReal",
  components: { SSelectLot },
  props: {
    cmaId: { type: [Number, String], default: null },
    fltId: { type: [Number, String], default: null },
  },
  data() {
    const currentYear = new Date().getFullYear();
    return {
      loading: false,
      chartInstance: null, // no usado en d3; mantenido para compat
      years: [],
      yearLocal: currentYear, // excepción: año con valor desde inicio
      cmaIdLocal: null, // independiente: iniciar en null
      fltIdLocal: null, // independiente: iniciar en null
      // opciones de chart
      chartSize: {
        width: 1100,
        height: 420,
        margin: { top: 80, right: 70, bottom: 50, left: 70 },
      },
    };
  },
  created() {
    const ys = fun.getTop5LastYears?.();
    this.years = Array.isArray(ys) && ys.length ? ys : [this.yearLocal];
    // Mantener yearLocal con un valor (excepción del año)
    if (!this.yearLocal && this.years.length) this.yearLocal = this.years[0];
  },
  mounted() {
    this.load();
  },
  beforeDestroy() {
    const el = this.$refs.chartContainer;
    if (el) el.innerHTML = "";
  },
  watch: {
    yearLocal() {
      this.load();
    },
    cmaIdLocal() {
      this.load();
    },
    fltIdLocal() {
      this.load();
    },
  },
  methods: {
    fmtDate(d) {
      try {
        const dt = new Date(d);
        const y = dt.getFullYear();
        const m = String(dt.getMonth() + 1).padStart(2, "0");
        const day = String(dt.getDate()).padStart(2, "0");
        return `${y}-${m}-${day}`;
      } catch {
        return String(d || "");
      }
    },
    buildChart(rows) {
      const container = this.$refs.chartContainer;
      if (!container) return;
      container.innerHTML = ""; // limpiar

      // Datos: barras=Real, puntos rojos=Proyectado, línea=%cumplimiento (real/proy)
      const data = rows.map((r) => {
        const real = Number(r.WptRealJabas ?? r.HvsRealJabas ?? r.Real ?? 0);
        const proj = Number(r.WptProjectedJabas ?? r.Projected ?? 0);
        const pct = proj > 0 ? (real / proj) * 100 : 0;
        const label = `Sem ${r.WeekNumber || ""}-${new Date(
          r.WptDateBegin || r.DateBegin || Date.now()
        ).getFullYear()}`;
        const color = r.Color || null;
        return { label, real, proj, pct, color, r };
      });

      const labels = data.map((d) => d.label);
      const { width, height, margin } = this.chartSize;

      const svg = d3
        .select(container)
        .append("svg")
        .attr("viewBox", `0 0 ${width} ${height}`)
        .attr("width", "100%")
        .attr("height", height);

      const innerW = width - margin.left - margin.right;
      const innerH = height - margin.top - margin.bottom;

      const g = svg
        .append("g")
        .attr("transform", `translate(${margin.left},${margin.top})`);

      // Tooltip personalizado
      const tooltip = d3
        .select(container)
        .append("div")
        .attr("class", "custom-tooltip")
        .style("opacity", 0)
        .style("position", "absolute")
        .style("pointer-events", "none")
        .style("background", "rgba(255, 255, 255, 0.98)")
        .style("border", "1px solid rgba(148, 163, 184, 0.2)")
        .style("border-radius", "10px")
        .style("padding", "14px 16px")
        .style("box-shadow", "0 4px 20px rgba(0, 0, 0, 0.12)")
        .style("font-size", "13px")
        .style("z-index", "1000")
        .style("backdrop-filter", "blur(8px)");

      const showTooltip = (event, d) => {
        const formatNumber = (n) =>
          n.toLocaleString("es-ES", { maximumFractionDigits: 0 });
        const containerRect = container.getBoundingClientRect();
        const x = event.clientX - containerRect.left;
        const y = event.clientY - containerRect.top;

        tooltip.transition().duration(200).style("opacity", 1);
        tooltip
          .html(
            `
          <div style="font-weight: 600; color: #1e293b; margin-bottom: 8px; font-size: 14px;">${
            d.label
          }</div>
          <div style="display: flex; align-items: center; margin-bottom: 4px;">
            <div style="width: 12px; height: 12px; background: linear-gradient(90deg, #2B9F0B 0%, #FCF915 100%); border-radius: 2px; margin-right: 8px;"></div>
            <span style="color: #64748b; margin-right: 8px;">Real:</span>
            <span style="font-weight: 600; color: #1e293b;">${formatNumber(
              d.real
            )} jabas</span>
          </div>
          <div style="display: flex; align-items: center; margin-bottom: 4px;">
            <div style="width: 12px; height: 12px; background: #ef4444; border-radius: 50%; margin-right: 8px;"></div>
            <span style="color: #64748b; margin-right: 8px;">Proyectado:</span>
            <span style="font-weight: 600; color: #1e293b;">${formatNumber(
              d.proj
            )} jabas</span>
          </div>
          <div style="display: flex; align-items: center; padding-top: 6px; border-top: 1px solid #e2e8f0;">
            <div style="width: 12px; height: 2px; background: #22c55e; margin-right: 8px;"></div>
            <span style="color: #64748b; margin-right: 8px;">Cumplimiento:</span>
            <span style="font-weight: 700; color: ${
              d.pct >= 100 ? "#22c55e" : d.pct >= 80 ? "#f59e0b" : "#ef4444"
            };">${d.pct.toFixed(1)}%</span>
          </div>
        `
          )
          .style("left", `${x + 10}px`)
          .style("top", `${y - 80}px`);
      };

      const hideTooltip = () => {
        tooltip.transition().duration(200).style("opacity", 0);
      };

      // Leyenda en la parte superior derecha
      const legend = svg
        .append("g")
        .attr("class", "chart-legend")
        .attr("transform", `translate(${width - 200}, 20)`);

      const legendData = [
        { label: "Real", color: "#3b82f6", type: "bar" },
        { label: "Proyectado", color: "#ef4444", type: "line-dot" },
        { label: "% Cumplimiento", color: "#22c55e", type: "line" },
        { label: "Meta 100%", color: "#e57373", type: "dashed" },
      ];
      const defs = svg.append("defs");

      const gradient = defs
        .append("linearGradient")
        .attr("id", "barGradient")
        .attr("x1", "0%")
        .attr("x2", "100%")
        .attr("y1", "0%")
        .attr("y2", "0%");

      gradient.append("stop").attr("offset", "0%").attr("stop-color", "#2B9F0B");
      gradient.append("stop").attr("offset", "100%").attr("stop-color", "#FCF915");
      legendData.forEach((item, i) => {
        const legendRow = legend.append("g").attr("transform", `translate(0, ${i * 22})`);

        if (item.type === "bar") {
          legendRow
            .append("rect")
            .attr("x", 0)
            .attr("y", 0)
            .attr("width", 16)
            .attr("height", 12)
            .attr("fill", "url(#barGradient)")
            .attr("rx", 2);
        } else if (item.type === "line-dot") {
          legendRow
            .append("line")
            .attr("x1", 0)
            .attr("x2", 16)
            .attr("y1", 6)
            .attr("y2", 6)
            .attr("stroke", item.color)
            .attr("stroke-width", 1.5);
          legendRow
            .append("circle")
            .attr("cx", 8)
            .attr("cy", 6)
            .attr("r", 3)
            .attr("fill", item.color);
        } else if (item.type === "line") {
          legendRow
            .append("line")
            .attr("x1", 0)
            .attr("x2", 16)
            .attr("y1", 6)
            .attr("y2", 6)
            .attr("stroke", item.color)
            .attr("stroke-width", 2.25);
        } else if (item.type === "dashed") {
          legendRow
            .append("line")
            .attr("x1", 0)
            .attr("x2", 16)
            .attr("y1", 6)
            .attr("y2", 6)
            .attr("stroke", item.color)
            .attr("stroke-width", 1.5)
            .attr("stroke-dasharray", "4,2");
        }

        legendRow
          .append("text")
          .attr("x", 22)
          .attr("y", 6)
          .attr("dy", "0.35em")
          .attr("font-size", "12px")
          .attr("font-weight", "400")
          .attr("fill", "#64748b")
          .text(item.label);
      });

      // Escalas
      const x = d3.scaleBand().domain(labels).range([0, innerW]).padding(0.2);

      const yLeftMax = d3.max(data, (d) => Math.max(d.real, d.proj)) || 0;
      const yLeft = d3
        .scaleLinear()
        .domain([0, yLeftMax * 1.15])
        .nice()
        .range([innerH, 0]);

      const pctMax = d3.max(data, (d) => d.pct) || 0;
      const yRight = d3
        .scaleLinear()
        .domain([0, Math.max(100, Math.ceil(pctMax / 10) * 10)])
        .range([innerH, 0]);

      // Ejes con estilo minimalista
      const axisBottom = d3.axisBottom(x).tickSizeOuter(0);
      g.append("g")
        .attr("class", "x-axis")
        .attr("transform", `translate(0,${innerH})`)
        .call(axisBottom)
        .selectAll("text")
        .attr("font-size", "11px")
        .attr("font-weight", "400")
        .attr("fill", "#64748b")
        .attr("transform", "rotate(-30)")
        .style("text-anchor", "end");

      g.append("g")
        .attr("class", "y-axis-left")
        .call(d3.axisLeft(yLeft).ticks(6))
        .call((g) =>
          g.selectAll("text").attr("font-size", "11px").attr("fill", "#64748b")
        )
        .append("text")
        .attr("fill", "#475569")
        .attr("x", -50)
        .attr("y", -12)
        .attr("font-size", "12px")
        .attr("font-weight", "500")
        .attr("text-anchor", "start")
        .text("Jabas");

      g.append("g")
        .attr("class", "y-axis-right")
        .attr("transform", `translate(${innerW},0)`)
        .call(
          d3
            .axisRight(yRight)
            .ticks(6)
            .tickFormat((d) => `${d}%`)
        )
        .call((g) =>
          g.selectAll("text").attr("font-size", "11px").attr("fill", "#64748b")
        )
        .append("text")
        .attr("fill", "#475569")
        .attr("x", 40)
        .attr("y", -12)
        .attr("font-size", "12px")
        .attr("font-weight", "500")
        .attr("text-anchor", "end");
      //.text("% Cumplimiento");

      // Estilo de líneas de ejes
      g.selectAll(".y-axis-left line, .y-axis-right line, .x-axis line").attr(
        "stroke",
        "#e2e8f0"
      );
      g.selectAll(".y-axis-left path, .y-axis-right path, .x-axis path").attr(
        "stroke",
        "#cbd5e1"
      );

      // Target 100% con estilo mejorado
      g.append("line")
        .attr("x1", 0)
        .attr("x2", innerW)
        .attr("y1", yRight(100))
        .attr("y2", yRight(100))
        .attr("stroke", "#f87171")
        .attr("stroke-dasharray", "5,3")
        .attr("stroke-width", 1.8)
        .attr("opacity", 0.8);

      // Puntos para % Cumplimiento con estilo refinado y tooltip
      g.selectAll(".dot-pct")
        .data(data)
        .enter()
        .append("circle")
        .attr("class", "dot-pct")
        .attr("cx", (d) => (x(d.label) || 0) + x.bandwidth() / 2)
        .attr("cy", (d) => yRight(d.pct))
        .attr("r", 3.5)
        .attr("fill", "#22c55e")
        .attr("stroke", "#fff")
        .attr("stroke-width", 1.5)
        .style("cursor", "pointer")
        .on("mouseover", function (event, d) {
          d3.select(this).attr("r", 5).attr("stroke-width", 2.5);
          showTooltip(event, d);
        })
        .on("mouseout", function () {
          d3.select(this).attr("r", 3.5).attr("stroke-width", 1.5);
          hideTooltip();
        })
        .on("mousemove", function (event) {
          const containerRect = container.getBoundingClientRect();
          const x = event.clientX - containerRect.left;
          const y = event.clientY - containerRect.top;
          tooltip.style("left", `${x + 10}px`).style("top", `${y - 80}px`);
        });

      // Barras (Real) con estilo refinado y tooltip
      g.selectAll(".bar-real")
        .data(data)
        .enter()
        .append("rect")
        .attr("class", "bar-real")
        .attr("x", (d) => x(d.label))
        .attr("y", (d) => yLeft(d.real))
        .attr("width", x.bandwidth())
        .attr("height", (d) => innerH - yLeft(d.real))
        .attr("fill", (d) => d.color || "#3b82f6")
        .attr("rx", 3)
        .attr("opacity", 0.85)
        .style("cursor", "pointer")
        .on("mouseover", function (event, d) {
          d3.select(this).attr("opacity", 1);
          showTooltip(event, d);
        })
        .on("mouseout", function () {
          d3.select(this).attr("opacity", 0.85);
          hideTooltip();
        })
        .on("mousemove", function (event) {
          const containerRect = container.getBoundingClientRect();
          const x = event.clientX - containerRect.left;
          const y = event.clientY - containerRect.top;
          tooltip.style("left", `${x + 10}px`).style("top", `${y - 80}px`);
        });

      // Puntos rojos (Proyectado) con estilo refinado y tooltip
      g.selectAll(".dot-proj")
        .data(data)
        .enter()
        .append("circle")
        .attr("class", "dot-proj")
        .attr("cx", (d) => (x(d.label) || 0) + x.bandwidth() / 2)
        .attr("cy", (d) => yLeft(d.proj))
        .attr("r", 4)
        .attr("fill", "#ef4444")
        .attr("stroke", "#fff")
        .attr("stroke-width", 1.5)
        .style("cursor", "pointer")
        .on("mouseover", function (event, d) {
          d3.select(this).attr("r", 6).attr("stroke-width", 2.5);
          showTooltip(event, d);
        })
        .on("mouseout", function () {
          d3.select(this).attr("r", 4).attr("stroke-width", 1.5);
          hideTooltip();
        })
        .on("mousemove", function (event) {
          const containerRect = container.getBoundingClientRect();
          const x = event.clientX - containerRect.left;
          const y = event.clientY - containerRect.top;
          tooltip.style("left", `${x + 10}px`).style("top", `${y - 80}px`);
        });

      // Línea para Proyectado (conecta los puntos rojos)
      const lineProj = d3
        .line()
        .x((d) => (x(d.label) || 0) + x.bandwidth() / 2)
        .y((d) => yLeft(d.proj))
        .curve(d3.curveMonotoneX);
      g.append("path")
        .datum(data)
        .attr("fill", "none")
        .attr("stroke", "#ef4444")
        .attr("stroke-width", 1.5)
        .attr("opacity", 0.85)
        .attr("d", lineProj)
        .append("title");
      //.text("Proyectado");

      // Línea % Cumplimiento con estilo refinado
      const line = d3
        .line()
        .x((d) => (x(d.label) || 0) + x.bandwidth() / 2)
        .y((d) => yRight(d.pct))
        .curve(d3.curveMonotoneX);
      const pctPath = g
        .append("path")
        .datum(data)
        .attr("fill", "none")
        .attr("stroke", "#22c55e")
        .attr("stroke-width", 2.5)
        // .attr("d", line)
        .attr("opacity", 0.9);
      // Tooltip del path de %
      pctPath.append("title");
      //.text("% Cumplimiento");

      // Tooltips simples (nativo title)
      g.selectAll(".bar-real")
        .append("title")
        .text((d) => `Real: ${d.real.toLocaleString()}`);
      g.selectAll(".dot-proj").append("title");
      //.text((d) => `Proyectado: ${d.proj.toLocaleString()}`);
    },
    async load() {
      this.loading = true;
      try {
        const requestID = fun.getUserID?.() || null;
        const CmaID = this.cmaIdLocal; // no auto-set desde props
        const FltID = this.fltIdLocal; // no auto-set desde props
        const year = this.yearLocal; // excepción: siempre con valor
        const { data } = await WeeklyProjectionService.realVsExpected(
          CmaID,
          FltID,
          year,
          requestID
        );
        const rows = Array.isArray(data) ? data : [];
        this.loading = false;
        await this.$nextTick();
        if (this.$refs.chartContainer) this.buildChart(rows);
      } catch (e) {
        console.error("Error cargando reporte Proyección vs Real:", e);
        this.loading = false;
        await this.$nextTick();
        if (this.$refs.chartContainer) this.buildChart([]);
      }
    },
  },
};
</script>

<style scoped>
.weekly-report-container {
  background: linear-gradient(135deg, #f8fafc 0%, #ffffff 100%);
  border-radius: 16px;
  padding: 28px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05), 0 10px 40px rgba(0, 0, 0, 0.03);
  border: 1px solid rgba(148, 163, 184, 0.1);
}

.report-header {
  margin-bottom: 24px;
  padding-bottom: 16px;
  border-bottom: 1px solid rgba(148, 163, 184, 0.15);
}

.report-title {
  font-size: 24px;
  font-weight: 600;
  color: #1e293b;
  margin: 0 0 4px 0;
  letter-spacing: -0.02em;
}

.report-subtitle {
  font-size: 14px;
  font-weight: 400;
  color: #64748b;
  margin: 0;
}

.filter-row {
  margin-bottom: 28px;
  padding: 16px;
  background: rgba(255, 255, 255, 0.6);
  border-radius: 10px;
  border: 1px solid rgba(148, 163, 184, 0.1);
}

.chart-wrapper {
  margin-top: 16px;
  padding: 12px;
  background: #ffffff;
  border-radius: 12px;
  border: 1px solid rgba(148, 163, 184, 0.08);
}

.loading-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 80px 20px;
  color: #64748b;
  font-size: 14px;
}

/* Estilos para elementos del gráfico D3 */
:deep(.chart-legend) {
  font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif;
}

:deep(.x-axis path),
:deep(.y-axis-left path),
:deep(.y-axis-right path) {
  stroke: #cbd5e1;
  stroke-width: 1px;
}

:deep(.x-axis line),
:deep(.y-axis-left line),
:deep(.y-axis-right line) {
  stroke: #e2e8f0;
  stroke-width: 1px;
}

:deep(.bar-real),
:deep(.dot-proj),
:deep(.dot-pct) {
  transition: all 0.25s cubic-bezier(0.4, 0, 0.2, 1);
}

:deep(.bar-real:hover) {
  filter: brightness(1.1);
}

/* Estilos del tooltip personalizado */
:deep(.custom-tooltip) {
  font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue",
    Arial, sans-serif;
  line-height: 1.6;
  min-width: 220px;
  animation: tooltipFadeIn 0.2s ease-out;
}

@keyframes tooltipFadeIn {
  from {
    opacity: 0;
    transform: translateY(-5px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}
</style>
