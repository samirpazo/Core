<template>
  <div class="ks-root">
    <!-- ── Header ── -->
    <header class="ks-header">
      <button class="ks-back-btn" @click="closeSprint">
        <v-icon small>mdi-arrow-left</v-icon>
      </button>

      <div class="ks-header-info">
        <span class="ks-label">Sprint activo</span>
        <h1 class="ks-sprint-name">{{ activeSprint?.TspName || "Sprint" }}</h1>
        <span class="ks-dates">
          {{ formatDate(activeSprint?.TspStartDate) }} &mdash;
          {{ formatDate(activeSprint?.TspEndDate) }}
        </span>
      </div>

      <div class="ks-header-actions">
        <div class="ks-stat">
          <span class="ks-stat-val">{{
            activeSprint?.TspStoryPoints || 0
          }}</span>
          <span class="ks-stat-lbl">puntos</span>
        </div>
        <div class="ks-divider-v"></div>
        <div class="ks-stat">
          <span class="ks-stat-val">{{ totalTasks }}</span>
          <span class="ks-stat-lbl">tareas</span>
        </div>
        <button
          class="ks-complete-btn"
          @click.stop="completeSprint(activeSprint)"
          title="Completar Sprint"
        >
          <v-icon small>mdi-check</v-icon>
          <span>Completar</span>
        </button>
      </div>
    </header>

    <!-- ── Loading ── -->
    <div v-if="loading" class="ks-loading">
      <div class="ks-spinner"></div>
      <p>Cargando tareas…</p>
    </div>

    <!-- ── Normal Tasks Kanban ── -->
    <!--
      PERF: v-else-if evita renderizar el board mientras carga.
      PERF: tasksByStatusMap (computed) precalcula los grupos una sola vez
            en lugar de llamar getTasksByStatus() O(n) en cada render por columna.
    -->
    <section v-else-if="normalTasks.length > 0" class="ks-section">
      <div class="ks-section-header">
        <span class="ks-section-label">Tareas del sprint</span>
        <span class="ks-badge">{{ normalTasks.length }}</span>
      </div>

      <div class="ks-board">
        <div v-for="col in boardColumns" :key="col.TskStatus" class="ks-column">
          <div class="ks-col-header">
            <span class="ks-col-dot" :style="colDotStyle(col.Color)"></span>
            <span class="ks-col-name">{{ col.ColumnName }}</span>
            <span class="ks-col-count">{{
              (tasksByStatusMap[col.TskStatus] || []).length
            }}</span>
          </div>

          <div
            class="ks-cards"
            @drop="onDrop($event, col.TskStatus)"
            @dragover.prevent
            @dragenter.prevent
          >
            <!-- PERF: :key por TskID + TskStatus evita re-renders innecesarios al mover -->
            <div
              v-for="task in tasksByStatusMap[col.TskStatus] || []"
              :key="task.TskID"
              class="ks-card"
              draggable="true"
              @dragstart="onDragStart($event, task)"
            >
              <div class="ks-card-top">
                <span
                  class="ks-priority-dot"
                  :style="dotStyle(task.TskPriorityColor)"
                  :title="task.TskPriorityName"
                ></span>
                <span class="ks-task-id">#{{ task.TskID }}</span>
                <v-icon x-small color="#555" class="ks-drag-icon"
                  >mdi-drag-horizontal-variant</v-icon
                >
              </div>

              <h4 class="ks-card-title">{{ task.TskTitle }}</h4>

              <!-- PERF: v-if antes de substring evita procesamiento si no hay descripción -->
              <p v-if="task.TskDescription" class="ks-card-desc">
                {{
                  task.TskDescription.length > 90
                    ? task.TskDescription.substring(0, 90) + "…"
                    : task.TskDescription
                }}
              </p>

              <div class="ks-card-tags">
                <span v-if="task.NameTypeTask" class="ks-tag">{{
                  task.NameTypeTask
                }}</span>
                <span
                  v-if="task.TskCriticalityName"
                  class="ks-tag"
                  :style="criticalityStyle(task.TskCriticalityColor)"
                >
                  {{ task.TskCriticalityName }}
                </span>
              </div>

              <!-- Subtareas Badge + Toggle -->
              <div v-if="task.SubtaskCount > 0" class="ks-subtasks-header">
                <button
                  class="ks-subtasks-toggle"
                  @click.stop="toggleTaskSubtasks(task.TskID)"
                >
                  <v-icon x-small>{{expandedTaskSubtasks.includes(task.TskID) ? 'mdi-chevron-up' : 'mdi-chevron-down'}}</v-icon>
                  <span class="ks-subtasks-count">{{ task.SubtaskCount }} subtareas</span>
                </button>
              </div>

              <div class="ks-card-footer">
                <div v-if="task.WorkerName" class="ks-worker">
                  <!-- PERF: getInitials() es O(n) string ops; memoizada via workerInitials computed map -->
                  <div class="ks-avatar">
                    {{ workerInitials[task.WorkerName] || "?" }}
                  </div>
                  <span>{{ task.WorkerName }}</span>
                </div>
                <span
                  class="ks-status-dot"
                  :style="dotStyle(task.TskStatusColor)"
                ></span>
              </div>

              <!-- Expandible Subtareas -->
              <div v-show="expandedTaskSubtasks.includes(task.TskID)" class="ks-subtasks-list">
                <div v-for="sub in task.Children || []" :key="sub.TskID" class="ks-subtask-row" draggable="true" @dragstart="onSubtaskDragStart($event, sub, task.TskID)">
                  <span class="ks-subtask-id">#{{ sub.TskID }}</span>
                  <span class="ks-subtask-title">{{ sub.TskTitle }}</span>
                  <span
                    class="ks-subtask-status"
                    :style="dotStyle(sub.TskStatusColor)"
                    :title="sub.TskStatusName"
                  ></span>
                </div>
              </div>
            </div>

            <div
              v-if="!(tasksByStatusMap[col.TskStatus] || []).length"
              class="ks-empty"
            >
              <v-icon color="#ccc">mdi-inbox-outline</v-icon>
              <span>Sin tareas</span>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- ── Parent Tasks ── -->
    <!--
      PERF: subtasksByParentMap (computed) agrupa subtareas por padre una vez,
            evitando O(n) filter en cada columna × cada padre.
    -->
    <section v-if="parentTasks.length > 0" class="ks-section">
      <div class="ks-section-header">
        <span class="ks-section-label">Tareas padre</span>
        <span class="ks-badge">{{ parentTasks.length }}</span>
      </div>

      <div class="ks-parent-grid">
        <div
          v-for="parent in parentTasks"
          :key="parent.TskID"
          class="ks-parent-card"
        >
          <div class="ks-parent-head">
            <div class="ks-parent-meta">
              <span class="ks-task-id">#{{ parent.TskID }}</span>
              <h3 class="ks-parent-title">{{ parent.TskTitle }}</h3>
              <div class="ks-progress-row">
                <div class="ks-progress-bar">
                  <!-- PERF: parentProgressMap (computed) precalcula porcentaje por padre -->
                  <div
                    class="ks-progress-fill"
                    :style="{ width: parentProgressMap[parent.TskID] + '%' }"
                  ></div>
                </div>
                <span class="ks-progress-text"
                  >{{ parent.SubtaskCompletedCount }}/{{
                    parent.SubtaskCount
                  }}</span
                >
              </div>
            </div>
            <div class="ks-parent-right">
              <span class="ks-tag">{{ parent.TskPriorityName }}</span>
              <button
                class="ks-toggle-btn"
                @click="toggleParentKanban(parent.TskID)"
              >
                <v-icon small>{{
                  expandedParents.includes(parent.TskID)
                    ? "mdi-chevron-up"
                    : "mdi-chevron-down"
                }}</v-icon>
              </button>
            </div>
          </div>

          <!-- PERF: v-show en lugar de v-if para paneles que se alternan frecuentemente,
               evita destruir/recrear el DOM en cada toggle. -->
          <div
            v-show="expandedParents.includes(parent.TskID)"
            class="ks-mini-kanban"
          >
            <div class="ks-mini-board">
              <div
                v-for="col in boardColumns"
                :key="col.TskStatus"
                class="ks-mini-col"
              >
                <div class="ks-mini-col-header">
                  <span
                    class="ks-col-dot"
                    :style="colDotStyle(col.Color)"
                  ></span>
                  <span>{{ col.ColumnName }}</span>
                  <span class="ks-col-count">
                    {{
                      (
                        (subtasksByParentMap[parent.TskID] || {})[
                          col.TskStatus
                        ] || []
                      ).length
                    }}
                  </span>
                </div>

                <div
                  class="ks-mini-cards"
                  @drop="onSubtaskDrop($event, parent.TskID, col.TskStatus)"
                  @dragover.prevent
                  @dragenter.prevent
                >
                  <div
                    v-for="sub in (subtasksByParentMap[parent.TskID] || {})[
                      col.TskStatus
                    ] || []"
                    :key="sub.TskID"
                    class="ks-mini-card"
                    draggable="true"
                    @dragstart="onSubtaskDragStart($event, sub, parent.TskID)"
                  >
                    <div class="ks-card-top">
                      <span
                        class="ks-priority-dot"
                        :style="dotStyle(sub.TskPriorityColor)"
                      ></span>
                      <span class="ks-task-id">#{{ sub.TskID }}</span>
                    </div>
                    <p class="ks-mini-title">{{ sub.TskTitle }}</p>
                    <span class="ks-mini-worker">{{
                      sub.WorkerName || "Sin asignar"
                    }}</span>
                  </div>

                  <div
                    v-if="
                      !(
                        (subtasksByParentMap[parent.TskID] || {})[
                          col.TskStatus
                        ] || []
                      ).length
                    "
                    class="ks-empty ks-empty--sm"
                  >
                    <v-icon x-small color="#ddd">mdi-inbox-outline</v-icon>
                  </div>
                </div>
              </div>
            </div>

            <div class="ks-mini-footer">
              <button
                class="ks-close-btn"
                @click="toggleParentKanban(parent.TskID)"
              >
                <v-icon x-small>mdi-close</v-icon> Cerrar
              </button>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- ── Empty ── -->
    <div v-if="!loading && totalTasks === 0" class="ks-empty-full">
      <v-icon size="48" color="#ddd">mdi-inbox-outline</v-icon>
      <p>No hay tareas en este sprint</p>
    </div>
  </div>
</template>

<script>
import _sTicSprintService from "@/services/InformationTechnology/TicSprintService.js";
import _sTaskService from "@/services/InformationTechnology/TaskService.js";

export default {
  name: "TaskKanbanSprint",
  data() {
    return {
      activeSprint: null,
      tasks: [],
      boardColumns: [],
      expandedParents: [],
      expandedTaskSubtasks: [], // ✅ Track expandibles de subtareas
      loading: false,
      draggedTask: null,
    };
  },

  computed: {
    normalTasks() {
      return this.tasks.filter((t) => t.SubtaskCount === 0);
    },
    parentTasks() {
      return this.tasks.filter((t) => t.SubtaskCount > 0);
    },
    totalTasks() {
      return this.tasks.length;
    },

    // 1 — Agrupa tareas normales por estado
    tasksByStatusMap() {
      const map = {};
      for (const task of this.normalTasks) {
        const key = task.TskStatus === 4 ? 1 : task.TskStatus;
        if (!map[key]) map[key] = [];
        map[key].push(task);
      }
      return map;
    },

    // 2 — Agrupa Children de cada tarea padre por estado
    subtasksByParentMap() {
      const map = {};
      for (const parent of this.parentTasks) {
        map[parent.TskID] = {};
        // Agrupar directamente los Children por estado
        for (const child of (parent.Children || [])) {
          const key = child.TskStatus === 4 ? 1 : child.TskStatus;
          if (!map[parent.TskID][key]) map[parent.TskID][key] = [];
          map[parent.TskID][key].push(child);
        }
      }
      return map;
    },

    // 3 — Precalcula progreso de tareas padre
    parentProgressMap() {
      const map = {};
      for (const p of this.parentTasks) {
        map[p.TskID] = p.SubtaskCount
          ? Math.round((p.SubtaskCompletedCount / p.SubtaskCount) * 100)
          : 0;
      }
      return map;
    },

    // 4 — Memoiza iniciales de workers
    workerInitials() {
      const map = {};
      for (const task of this.tasks) {
        if (task.WorkerName && !map[task.WorkerName]) {
          map[task.WorkerName] = task.WorkerName.split(" ")
            .map((n) => n[0])
            .join("")
            .substring(0, 2)
            .toUpperCase();
        }
      }
      return map;
    },
  },

  methods: {
    dotStyle(color) {
      return { background: color };
    },
    colDotStyle(color) {
      return { background: color };
    },
    criticalityStyle(color) {
      return { background: color + "22", color };
    },
    async init() {
      this.loading = true;
      try {
        const sprintData = sessionStorage.getItem("activeSprint");
        if (sprintData) this.activeSprint = JSON.parse(sprintData);

        if (!this.activeSprint?.TspID) {
          this.$fun.alert("No hay sprint activo seleccionado", "warning");
          this.$router.push({ name: "TIC_BACKLOG" });
        }

        await this.loadBoardColumns();
        await this.loadSprintTasks();
      } catch (error) {
        this.$fun.alert("Error al cargar datos del sprint", "error");
      } finally {
        this.loading = false;
      }
    },

    async loadBoardColumns() {
      this.boardColumns = this.getDefaultColumns();
    },

    getDefaultColumns() {
      return [
        {
          TskStatus: 1,
          ColumnName: "Por hacer",
          Color: "#6366f1",
          SortOrder: 1,
        },
        {
          TskStatus: 2,
          ColumnName: "En progreso",
          Color: "#f59e0b",
          SortOrder: 2,
        },
        { TskStatus: 6, ColumnName: "Pausado", Color: "#ef4444", SortOrder: 3 },
        {
          TskStatus: 3,
          ColumnName: "Completado",
          Color: "#10b981",
          SortOrder: 4,
        },
      ];
    },

    async loadSprintTasks() {
      try {
        const response = await _sTicSprintService.getTasksBySprint(
          { TspID: this.activeSprint.TspID },
          this.$fun.getUserID()
        );

        // Deserializar ItemsDetail (JSON string) si viene del backend sin Children
        this.tasks = (response.data || []).map((task) => {
          // Si ItemsDetail viene como string JSON pero Children está vacío, deserializar
          if (task.ItemsDetail && typeof task.ItemsDetail === "string" && (!task.Children || task.Children.length === 0)) {
            try {
              const parsed = JSON.parse(task.ItemsDetail);
              task.Children = Array.isArray(parsed) ? parsed : [];
              task.SubtaskCount = task.Children.length;
              task.SubtaskCompletedCount = task.Children.filter(c => c.TskStatus === 3).length;
            } catch (e) {
              task.Children = [];
            }
          } else if (!task.Children) {
            task.Children = [];
          }
          return task;
        });

        // Por cada tarea padre, mostrar sus subtareas
        this.parentTasks.forEach(parent => {
          const subs = this.subtasksByParentMap[parent.TskID] || {};
        });
      } catch (error) {
        this.$fun.alert("Error al cargar tareas del sprint", "error");
      }
    },

    getTasksByStatus(statusValue) {
      return this.normalTasks.filter((t) =>
        statusValue === 1
          ? t.TskStatus === 1 || t.TskStatus === 4
          : t.TskStatus === statusValue
      );
    },

    getSubtasksByStatus(parentTaskId, statusValue) {
      return this.tasks.filter((t) => {
        const isChild = t.TskParentID === parentTaskId;
        return statusValue === 1
          ? isChild && (t.TskStatus === 1 || t.TskStatus === 4)
          : isChild && t.TskStatus === statusValue;
      });
    },

    onDragStart(event, task) {
      event.dataTransfer.effectAllowed = "move";
      event.dataTransfer.setData("taskId", task.TskID);
      event.dataTransfer.setData("oldStatus", task.TskStatus);
      event.dataTransfer.setData("isSubtask", "false");
      this.draggedTask = task;
    },

    async onDrop(event, newStatus) {
      const taskId = parseInt(event.dataTransfer.getData("taskId"));
      const oldStatus = parseInt(event.dataTransfer.getData("oldStatus"));
      if (oldStatus === newStatus) return;
      const task = this.tasks.find((t) => t.TskID === taskId);
      if (!task) return;
      if (task.SubtaskCount > 0) {
        this.$fun.alert(
          "No se pueden mover tareas padre. Usa el mini-kanban.",
          "warning"
        );
        return;
      }
      await this.updateTaskStatus(task, newStatus);
    },

    onSubtaskDragStart(event, subtask, parentTaskId) {
      event.dataTransfer.effectAllowed = "move";
      event.dataTransfer.setData("taskId", subtask.TskID);
      event.dataTransfer.setData("oldStatus", subtask.TskStatus);
      event.dataTransfer.setData("isSubtask", "true");
      this.draggedTask = subtask;
    },

    async onSubtaskDrop(event, parentTaskId, newStatus) {
      const taskId = parseInt(event.dataTransfer.getData("taskId"));
      const oldStatus = parseInt(event.dataTransfer.getData("oldStatus"));
      if (oldStatus === newStatus) return;
      
      // Buscar la subtarea dentro de parent.Children
      const parent = this.tasks.find((t) => t.TskID === parentTaskId);
      if (!parent || !parent.Children) return;
      
      const subtask = parent.Children.find((child) => child.TskID === taskId);
      if (!subtask) return;
      
      // Actualizar estado
      await this.updateTaskStatus(subtask, newStatus);
    },

    async updateTaskStatus(task, newStatus) {
      try {
        const payload = {
          ...task,
          TskStatus: newStatus,
          UsrUpdateID: this.$fun.getUserID(),
        };
        const response = await _sTaskService.save(
          payload,
          this.$fun.getUserID()
        );
        if (response.status === 200) {
          // Actualizar directamente el objeto (funciona para tareas y subtareas)
          task.TskStatus = newStatus;
          
          // Si es una tarea padre, recalcular subtaskCompletedCount
          const parent = this.tasks.find(t => t.TskID === task.TskParentID);
          if (parent && parent.Children) {
            parent.SubtaskCompletedCount = parent.Children.filter(c => c.TskStatus === 3).length;
          }
          
          // Forzar actualización reactiva
          this.$forceUpdate();
          this.$fun.alert("Tarea actualizada", "success");
        }
      } catch (error) {
        this.$fun.alert("Error al actualizar tarea", "error");
      }
    },

    formatDate(date) {
      if (!date) return "";
      return this.$moment(date).format("DD/MM/YYYY");
    },

    getInitials(name) {
      if (!name) return "";
      return name
        .split(" ")
        .map((n) => n[0])
        .join("")
        .substring(0, 2)
        .toUpperCase();
    },

    calculateParentProgress(parentTask) {
      if (!parentTask.SubtaskCount) return 0;
      return Math.round(
        (parentTask.SubtaskCompletedCount / parentTask.SubtaskCount) * 100
      );
    },

    toggleParentKanban(id) {
      const idx = this.expandedParents.indexOf(id);
      idx > -1
        ? this.expandedParents.splice(idx, 1)
        : this.expandedParents.push(id);
    },

    toggleTaskSubtasks(taskId) {
      const idx = this.expandedTaskSubtasks.indexOf(taskId);
      idx > -1
        ? this.expandedTaskSubtasks.splice(idx, 1)
        : this.expandedTaskSubtasks.push(taskId);
    },

    closeSprint() {
      sessionStorage.removeItem("activeSprint");
      this.$router.back();
    },

    async completeSprint(sprint) {
      const response = await _sTicSprintService.complete(
        { TspID: sprint.TspID },
        this.$fun.getUserID()
      );
      if (response.data) {
        this.$router.push({ name: "TIC_BACKLOG" });
        sessionStorage.removeItem("activeSprint");
      }
    },
  },

  created() {
    this.init();
  },
};
</script>
<style scoped>
/* ── Root ── */
.ks-root {
  font-family: "DM Sans", "Segoe UI", sans-serif;
  background: #f7f7f5;
  min-height: 100vh;
  padding: 28px 32px;
  color: #1a1a1a;
}

/* ── Header ── */
.ks-header {
  display: flex;
  align-items: center;
  gap: 20px;
  background: #ffffff;
  border: 1px solid #e8e8e4;
  border-radius: 10px;
  padding: 20px 24px;
  margin-bottom: 32px;
}

.ks-back-btn {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 36px;
  height: 36px;
  border: 1px solid #e8e8e4;
  border-radius: 8px;
  background: transparent;
  cursor: pointer;
  color: #1a1a1a;
  flex-shrink: 0;
  transition: background 0.15s;
}
.ks-back-btn:hover {
  background: #f7f7f5;
}

.ks-header-info {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 2px;
}

.ks-label {
  font-size: 10px;
  font-weight: 600;
  letter-spacing: 0.08em;
  text-transform: uppercase;
  color: #10b981;
}

.ks-sprint-name {
  font-size: 20px;
  font-weight: 700;
  letter-spacing: -0.02em;
  margin: 0;
  line-height: 1.2;
}

.ks-dates {
  font-size: 12px;
  color: #10b981;
}

.ks-header-actions {
  display: flex;
  align-items: center;
  gap: 20px;
}

.ks-stat {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 1px;
}
.ks-stat-val {
  font-size: 22px;
  font-weight: 700;
  letter-spacing: -0.03em;
  line-height: 1;
}
.ks-stat-lbl {
  font-size: 10px;
  color: #10b981;
  text-transform: uppercase;
  letter-spacing: 0.06em;
}

.ks-divider-v {
  width: 1px;
  height: 32px;
  background: #e8e8e4;
}

.ks-complete-btn {
  display: flex;
  align-items: center;
  gap: 6px;
  padding: 8px 16px;
  background: #1a1a1a;
  color: #fff;
  border: none;
  border-radius: 8px;
  font-size: 13px;
  font-weight: 600;
  cursor: pointer;
  transition: opacity 0.15s;
}
.ks-complete-btn:hover {
  opacity: 0.85;
}

/* ── Section ── */
.ks-section {
  margin-bottom: 40px;
}

.ks-section-header {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 16px;
}

.ks-section-label {
  font-size: 12px;
  font-weight: 600;
  letter-spacing: 0.07em;
  text-transform: uppercase;
  color: #10b981;
}

.ks-badge {
  font-size: 11px;
  font-weight: 700;
  background: #1a1a1a;
  color: #fff;
  border-radius: 20px;
  padding: 1px 8px;
}

/* ── Board ── */
.ks-board {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 16px;
}
@media (max-width: 1100px) {
  .ks-board {
    grid-template-columns: repeat(2, 1fr);
  }
}
@media (max-width: 740px) {
  .ks-board {
    grid-template-columns: 1fr;
  }
}

/* ── Column ── */
.ks-column {
  background: #ffffff;
  border: 1px solid #e8e8e4;
  border-radius: 10px;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  min-width: 200px;
  max-height: 550px;
}

.ks-col-header {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 14px 16px;
  border-bottom: 1px solid #e8e8e4;
}

.ks-col-dot {
  width: 8px;
  height: 8px;
  border-radius: 50%;
  flex-shrink: 0;
}

.ks-col-name {
  flex: 1;
  font-size: 12px;
  font-weight: 600;
  letter-spacing: 0.02em;
}

.ks-col-count {
  font-size: 11px;
  font-weight: 700;
  color: #10b981;
  background: #f7f7f5;
  border-radius: 20px;
  padding: 1px 7px;
}

.ks-cards {
  flex: 1;
  padding: 12px;
  overflow-y: auto;
  display: flex;
  flex-direction: column;
  gap: 8px;
  /* PERF: will-change limita repaints al área de scroll */
  will-change: scroll-position;
}

/* ── Task Card ── */
.ks-card {
  background: #f7f7f5;
  border: 1px solid #e8e8e4;
  border-radius: 8px;
  padding: 12px;
  cursor: grab;
  transition: box-shadow 0.15s, transform 0.15s;
  /* PERF: contain evita que cambios internos propaguen layout al resto del árbol */
  contain: layout style;
}
.ks-card:hover {
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.08);
  transform: translateY(-1px);
}
.ks-card:active {
  cursor: grabbing;
}

.ks-card-top {
  display: flex;
  align-items: center;
  gap: 6px;
  margin-bottom: 6px;
}

.ks-priority-dot {
  width: 6px;
  height: 6px;
  border-radius: 50%;
  flex-shrink: 0;
}

.ks-task-id {
  font-size: 10px;
  font-weight: 600;
  color: #10b981;
  letter-spacing: 0.04em;
}

.ks-drag-icon {
  margin-left: auto;
  opacity: 0.3;
}

.ks-card-title {
  font-size: 13px;
  font-weight: 600;
  line-height: 1.4;
  margin: 0 0 6px;
  color: #1a1a1a;
}

.ks-card-desc {
  font-size: 11px;
  color: #10b981;
  line-height: 1.5;
  margin: 0 0 8px;
}

.ks-card-tags {
  display: flex;
  flex-wrap: wrap;
  gap: 4px;
  margin-bottom: 10px;
}

.ks-tag {
  font-size: 10px;
  font-weight: 600;
  padding: 2px 8px;
  border-radius: 4px;
  background: rgba(0, 0, 0, 0.06);
  color: #1a1a1a;
  letter-spacing: 0.02em;
}

.ks-card-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding-top: 8px;
  border-top: 1px solid #e8e8e4;
}

.ks-worker {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 11px;
  color: #10b981;
}

.ks-avatar {
  width: 20px;
  height: 20px;
  border-radius: 50%;
  background: #1a1a1a;
  color: #fff;
  font-size: 9px;
  font-weight: 700;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.ks-status-dot {
  width: 6px;
  height: 6px;
  border-radius: 50%;
}

/* ── Subtareas ── */
.ks-subtasks-header {
  padding: 8px 0 0 0;
  border-top: 1px solid #e8e8e4;
}

.ks-subtasks-toggle {
  display: flex;
  align-items: center;
  gap: 4px;
  width: 100%;
  padding: 6px 0;
  background: transparent;
  border: none;
  border-radius: 4px;
  color: #10b981;
  font-size: 10px;
  font-weight: 600;
  cursor: pointer;
  transition: background 0.15s;
}
.ks-subtasks-toggle:hover {
  background: rgba(16, 185, 129, 0.08);
}

.ks-subtasks-count {
  text-transform: uppercase;
  letter-spacing: 0.02em;
}

.ks-subtasks-list {
  padding: 8px 0 0 0;
  border-top: 1px solid #ececea;
}

.ks-subtask-row {
  display: flex;
  align-items: center;
  gap: 6px;
  padding: 6px 0;
  font-size: 10px;
  color: #10b981;
}

.ks-subtask-id {
  font-weight: 600;
  opacity: 0.7;
  min-width: fit-content;
}

.ks-subtask-title {
  flex: 1;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  font-size: 9px;
}

.ks-subtask-status {
  width: 5px;
  height: 5px;
  border-radius: 50%;
  flex-shrink: 0;
}

/* ── Empty ── */
.ks-empty {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 6px;
  padding: 32px 12px;
  color: #ccc;
  font-size: 11px;
}
.ks-empty--sm {
  padding: 16px 8px;
}

/* ── Parent Grid ── */
.ks-parent-grid {
  display: grid;
  gap: 16px;
}
@media (max-width: 860px) {
  .ks-parent-grid {
    grid-template-columns: 1fr;
  }
}

/* ── Parent Card ── */
.ks-parent-card {
  background: #ffffff;
  border: 1px solid #e8e8e4;
  border-radius: 10px;
  overflow: hidden;
}

.ks-parent-head {
  display: flex;
  align-items: flex-start;
  gap: 16px;
  padding: 18px 20px;
}

.ks-parent-meta {
  flex: 1;
}

.ks-parent-title {
  font-size: 15px;
  font-weight: 600;
  margin: 4px 0 10px;
  line-height: 1.3;
}

.ks-progress-row {
  display: flex;
  align-items: center;
  gap: 10px;
}

.ks-progress-bar {
  flex: 1;
  height: 3px;
  background: #e8e8e4;
  border-radius: 99px;
  overflow: hidden;
}

.ks-progress-fill {
  height: 100%;
  background: #10b981;
  border-radius: 99px;
  transition: width 0.4s ease;
}

.ks-progress-text {
  font-size: 11px;
  color: #10b981;
  white-space: nowrap;
}

.ks-parent-right {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 8px;
  flex-shrink: 0;
}

.ks-toggle-btn {
  width: 28px;
  height: 28px;
  display: flex;
  align-items: center;
  justify-content: center;
  border: 1px solid #e8e8e4;
  border-radius: 6px;
  background: transparent;
  cursor: pointer;
  color: #1a1a1a;
  transition: background 0.15s;
}
.ks-toggle-btn:hover {
  background: #f7f7f5;
}

/* ── Mini Kanban ── */
.ks-mini-kanban {
  border-top: 1px solid #e8e8e4;
  background: #f7f7f5;
}

.ks-mini-board {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 10px;
  padding: 14px 16px;
}
@media (max-width: 700px) {
  .ks-mini-board {
    grid-template-columns: repeat(2, 1fr);
  }
}

.ks-mini-col {
  background: #ffffff;
  border: 1px solid #e8e8e4;
  border-radius: 8px;
  overflow: hidden;
}

.ks-mini-col-header {
  display: flex;
  align-items: center;
  gap: 6px;
  padding: 8px 10px;
  border-bottom: 1px solid #e8e8e4;
  font-size: 10px;
  font-weight: 600;
  letter-spacing: 0.03em;
}

.ks-mini-cards {
  padding: 8px;
  display: flex;
  flex-direction: column;
  gap: 6px;
  max-height: 260px;
  overflow-y: auto;
  will-change: scroll-position;
}

.ks-mini-card {
  background: #f7f7f5;
  border: 1px solid #e8e8e4;
  border-radius: 6px;
  padding: 8px;
  cursor: grab;
  transition: box-shadow 0.15s;
  contain: layout style;
}
.ks-mini-card:hover {
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.07);
}

.ks-mini-title {
  font-size: 11px;
  font-weight: 600;
  color: #1a1a1a;
  margin: 4px 0;
  line-height: 1.35;
}

.ks-mini-worker {
  font-size: 10px;
  color: #10b981;
}

.ks-mini-footer {
  display: flex;
  justify-content: center;
  padding: 10px;
  border-top: 1px solid #e8e8e4;
}

.ks-close-btn {
  display: flex;
  align-items: center;
  gap: 4px;
  font-size: 11px;
  font-weight: 600;
  color: #10b981;
  background: transparent;
  border: 1px solid #e8e8e4;
  border-radius: 6px;
  padding: 5px 12px;
  cursor: pointer;
  transition: background 0.15s;
}
.ks-close-btn:hover {
  background: #ffffff;
}

/* ── Loading ── */
.ks-loading {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 16px;
  padding: 80px 20px;
  color: #10b981;
  font-size: 13px;
}

.ks-spinner {
  width: 28px;
  height: 28px;
  border: 2px solid #e8e8e4;
  border-top-color: #1a1a1a;
  border-radius: 50%;
  animation: ks-spin 0.7s linear infinite;
}
@keyframes ks-spin {
  to {
    transform: rotate(360deg);
  }
}

/* ── Full Empty ── */
.ks-empty-full {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 12px;
  padding: 80px 20px;
  color: #10b981;
  font-size: 13px;
}

/* ── Scrollbar ── */
.ks-cards::-webkit-scrollbar,
.ks-mini-cards::-webkit-scrollbar {
  width: 4px;
}
.ks-cards::-webkit-scrollbar-track,
.ks-mini-cards::-webkit-scrollbar-track {
  background: transparent;
}
.ks-cards::-webkit-scrollbar-thumb,
.ks-mini-cards::-webkit-scrollbar-thumb {
  background: #ddd;
  border-radius: 4px;
}
</style>