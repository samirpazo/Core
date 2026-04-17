<template>
	<div class="kanban-sprint-container">
		<!-- Header -->
		<div class="kanban-header">
			<div class="header-content">
				<v-icon large color="primary">mdi-view-column</v-icon>
				<h2 class="ml-3">Tablero Kanban - Gestión de Tareas</h2>
			</div>
			<v-btn icon @click="opendialogResult" color="primary" class="mr-2">
				<v-icon>mdi-chart-bar</v-icon>
			</v-btn>
			<v-btn
				icon
				@click="opendialogTaskProceso"
				color="grey darken-2"
				class="mr-2"
				v-if="$fun.isAdmin()"
			>
				<v-icon>mdi-circle-edit-outline</v-icon>
			</v-btn>
			<v-btn color="primary" @click="openAddTask" :disabled="!selectedProject">
				<v-icon left>mdi-plus</v-icon>
				Nueva Tarea
			</v-btn>
		</div>

		<!-- Projects Horizontal Scroll -->
		<div class="projects-scroll-container">
			<div class="projects-header">
				<v-icon class="mr-2">mdi-laptop</v-icon>
				<span>Proyectos</span>
			</div>
			<!-- Filter Chips -->
			<div class="mb-2">
				<v-chip-group 
					v-model="selectedFilter" 
					mandatory 
				>
					<v-chip 
						small
						v-for="filter in filters" 
						:key="filter.value"
						:value="filter.value"
						:color="selectedFilter === filter.value ? 'primary' : 'default'"
						@click="filterProjects(filter.value)"
						class="mr-2"
						:class="selectedFilter === filter.value ? 'white--text' : ''"
					>
						{{ filter.label }}
					</v-chip>
				</v-chip-group>
			</div>
			<div class="projects-scroll">
				<v-chip-group 
					v-model="selectedProjectIndex" 
					mandatory 
					show-arrows
				>
					<v-chip 
						v-for="proyecto in Proyectic" 
						:key="proyecto.TkpID"
						:value="proyecto.TkpID"
						class="project-chip"
						@click="selectProject(proyecto)"
						:color="selectedProject?.TkpID === proyecto.TkpID ? 'primary' : ''"
						:outlined="selectedProject?.TkpID !== proyecto.TkpID"
						:class="selectedProject?.TkpID === proyecto.TkpID ? 'white--text' : ''"
					>
						<v-icon left small>mdi-laptop</v-icon>
						{{ proyecto.TkpTitle }}
						<v-chip 
							x-small 
							color="success" 
							class="ml-2" 
							v-if="proyecto.TypeNivelUsr == 1"
						>
							{{ proyecto.TypeNivelUsrName }}
						</v-chip>
					</v-chip>
				</v-chip-group>
			</div>
		</div>

		<!-- Filters -->
		<div class="filters-section" v-if="selectedProject">
			<v-expansion-panels>
				<v-expansion-panel>
					<v-expansion-panel-header>
						<div class="d-flex align-center">
							<v-icon class="mr-2">mdi-filter-variant</v-icon>
							<span>Filtros</span>
						</div>
					</v-expansion-panel-header>
					<v-expansion-panel-content>
						<v-container>
							<v-row>
								<v-col cols="12" md="3" v-if="filter.IsAdmin == 1">
									<s-select-assigned
										:projectID="filter.TkpID"
										full
										return-object
										label="Responsable"
										clearable
										v-model="filter.PrsID"
									></s-select-assigned>
								</v-col>
								<v-col cols="6" md="2">
									<s-select-definition
										label="Prioridad"
										:def="1392"
										v-model="filter.TskPriority"
										clearable
									></s-select-definition>
								</v-col>
								<v-col cols="6" md="2">
									<s-select-definition
										label="Tipo Tarea"
										:def="1476"
										v-model="filter.TypeTask"
										clearable
									></s-select-definition>
								</v-col>
								<v-col cols="6" md="2">
									<s-select-definition
										label="Clasificación"
										:def="1528"
										v-model="filter.TypeClasification"
										clearable
									></s-select-definition>
								</v-col>
								<v-col cols="12" md="3">
									<s-text
										v-model="searchText"
										label="Buscar tarea"
										prepend-inner-icon="mdi-magnify"
										dense
										hide-details
										clearable
									></s-text>
								</v-col>
							</v-row>
						</v-container>
					</v-expansion-panel-content>
				</v-expansion-panel>
			</v-expansion-panels>
		</div>

		<!-- Kanban Board -->
		<div class="kanban-board" v-if="selectedProject">
			<div 
				v-for="status in statusColumns" 
				:key="status.value"
				class="kanban-column"
				:style="{ borderTopColor: status.color }"
			>
				<!-- Column Header -->
				<div class="column-header" :style="{ backgroundColor: status.color }">
					<div class="column-title">
						<v-icon color="white" class="mr-2">{{ status.icon }}</v-icon>
						<span>{{ status.label }}</span>
					</div>
					<v-chip small dark :color="status.color" class="column-count">
						{{ getTasksByStatus(status.value).length }}
					</v-chip>
				</div>

				<!-- Tasks Container with Drag & Drop -->
				<div 
					class="tasks-container"
					@drop="onDrop($event, status.value)"
					@dragover.prevent
					@dragenter.prevent
				>
					<div
						v-for="task in getTasksByStatus(status.value)"
						:key="task.TskID"
						class="task-card"
						draggable="true"
						@dragstart="onDragStart($event, task)"
					>
						<!-- Task Priority Badge -->
						<div class="task-header">
							<v-chip 
								x-small 
								:color="task.TskPriorityColor"
								dark
								class="priority-chip"
							>
								{{ task.TskPriorityName }}
							</v-chip>
							<v-menu offset-y>
								<template v-slot:activator="{ on, attrs }">
									<v-btn
										icon
										x-small
										v-bind="attrs"
										v-on="on"
									>
										<v-icon small>mdi-dots-vertical</v-icon>
									</v-btn>
								</template>
								<v-list dense>
									<v-list-item @click="editTask(task)">
										<v-list-item-icon>
											<v-icon small>mdi-pencil</v-icon>
										</v-list-item-icon>
										<v-list-item-content>
											<v-list-item-title>Editar</v-list-item-title>
										</v-list-item-content>
									</v-list-item>
									<v-list-item @click="clickActionTask(task)" v-if="task.TskStatus == 1">
										<v-list-item-icon>
											<v-icon small>mdi-play</v-icon>
										</v-list-item-icon>
										<v-list-item-content>
											<v-list-item-title>Iniciar</v-list-item-title>
										</v-list-item-content>
									</v-list-item>
									<v-list-item @click="clickActionTask(task)" v-if="task.TskStatus == 2 && task.TskPaused == 0">
										<v-list-item-icon>
											<v-icon small>mdi-stop</v-icon>
										</v-list-item-icon>
										<v-list-item-content>
											<v-list-item-title>Finalizar</v-list-item-title>
										</v-list-item-content>
									</v-list-item>
									<v-list-item @click="clickPausedTask(task)" v-if="task.TskStatus != 1 && task.TskStatus != 3">
										<v-list-item-icon>
											<v-icon small>{{ task.TskPaused == 1 ? 'mdi-play-circle-outline' : 'mdi-pause-circle-outline' }}</v-icon>
										</v-list-item-icon>
										<v-list-item-content>
											<v-list-item-title>{{ task.TskPaused == 1 ? 'Reanudar' : 'Pausar' }}</v-list-item-title>
										</v-list-item-content>
									</v-list-item>
									<v-list-item @click="TskHistory(task)">
										<v-list-item-icon>
											<v-icon small>mdi-eye-outline</v-icon>
										</v-list-item-icon>
										<v-list-item-content>
											<v-list-item-title>Ver Historial</v-list-item-title>
										</v-list-item-content>
									</v-list-item>
								</v-list>
							</v-menu>
						</div>

						<!-- Task Title -->
						<h4 class="task-title">{{ task.TskTitle }}</h4>

						<!-- Task Description -->
						<p class="task-description" v-if="task.TskDescription">
							{{ task.TskDescription.substring(0, 100) }}{{ task.TskDescription.length > 100 ? '...' : '' }}
						</p>

						<!-- Task Meta Info -->
						<div class="task-meta">
							<div class="meta-item" v-if="task.NameTypeTask">
								<v-chip 
									x-small 
									:color="task.TypeTask === 1 ? '#abd5f5' : '#fdeb65'"
								>
									{{ task.NameTypeTask }}
								</v-chip>
							</div>
							<div class="meta-item" v-if="task.TskCriticalityName">
								<v-chip 
									x-small 
									:color="task.TskCriticalityColor"
								>
									{{ task.TskCriticalityName }}
								</v-chip>
							</div>
						</div>

						<!-- Task Footer -->
						<div class="task-footer">
							<div class="assigned-user" v-if="task.AsgWorkerName">
								<v-avatar size="24" color="primary">
									<span class="white--text text-caption">{{ getInitials(task.AsgWorkerName) }}</span>
								</v-avatar>
								<span class="ml-2 text-caption">{{ task.AsgWorkerName }}</span>
							</div>
							<div class="task-date" v-if="task.TskRequestDate">
								<v-icon x-small class="mr-1">mdi-calendar</v-icon>
								<span class="text-caption">{{ $fun.formatDateView(task.TskRequestDate) }}</span>
							</div>
						</div>

						<!-- Paused Indicator -->
						<div v-if="task.TskPaused == 1" class="paused-indicator">
							<v-icon small color="orange">mdi-pause-circle</v-icon>
							<span class="ml-1">Pausada</span>
						</div>
					</div>

					<!-- Empty State -->
					<div v-if="getTasksByStatus(status.value).length === 0" class="empty-state">
						<v-icon large color="grey lighten-2">{{ status.icon }}</v-icon>
						<p class="grey--text">No hay tareas</p>
					</div>

					<!-- Load More Button -->
					<div v-if="hasMoreTasks(status.value)" class="load-more">
						<v-btn 
							text 
							small 
							color="primary"
							@click="loadMoreTasks(status.value)"
							:loading="loadingMore[status.value]"
						>
							<v-icon small class="mr-1">mdi-chevron-down</v-icon>
							Cargar más
						</v-btn>
					</div>
				</div>
			</div>
		</div>

		<!-- No Project Selected -->
		<div v-else class="no-project-selected">
			<v-icon size="64" color="grey lighten-2">mdi-laptop-off</v-icon>
			<h3 class="grey--text mt-4">Selecciona un proyecto para comenzar</h3>
		</div>

		<!-- Dialogs from original Task.vue -->
		<v-dialog v-model="dialogTransfer" width="500">
			<v-card>
				<v-container>
					<v-row>
						<v-col>
							<s-select
								label="Transferir a"
								:items="workerstic"
								autocomplete
								clearable
								item-text="WorkerName"
								item-value="PrsID"
								v-model="datatransfer.PrsIDTraslate"
							></s-select>
						</v-col>
					</v-row>
					<v-row>
						<v-col>
							<s-textarea
								label="Motivo"
								v-model="datatransfer.TskReasonTraslate"
							></s-textarea>
						</v-col>
					</v-row>
					<v-row>
						<v-col>
							<v-btn color="primary" @click="sendTransfer()">
								{{"Transferir"}}
							</v-btn>
						</v-col>
						<v-col>
							<v-btn color="warning" @click="cancelTransferTask()">
								{{"Cancelar"}}
							</v-btn>
						</v-col>
					</v-row>
				</v-container>
			</v-card>
		</v-dialog>

		<v-dialog v-model="dialogPaused" width="500">
			<v-card>
				<v-container>
					<v-row>
						<v-col>
							<s-textarea
								label="Motivo"
								v-model="dataPaused.TskReasonTraslate"
							></s-textarea>
						</v-col>
					</v-row>
					<v-row>
						<v-col>
							<v-btn color="primary" @click="sendPaused()">
								{{selected.TskPaused == 0 ? "Pausar" : "Reanudar"}}
							</v-btn>
						</v-col>
						<v-col>
							<v-btn color="warning" @click="cancelPausedTask()">
								{{"Cancelar"}}
							</v-btn>
						</v-col>
					</v-row>
				</v-container>
			</v-card>
		</v-dialog>

		<v-dialog v-model="dialogTask" max-width="800px" persistent>
			<v-card>
				<v-card-title class="headline primary white--text">
					<span class="headline">{{ editedTask.TskID ? 'Editar Tarea' : 'Nueva Tarea' }}</span>
					<v-spacer></v-spacer>
					<v-btn icon dark @click="closeTaskDialog">
						<v-icon>mdi-close</v-icon>
					</v-btn>
				</v-card-title>

				<v-card-text class="pt-4">
					<v-container>
						<v-row>
							<v-col cols="12">
								<s-text
									label="Título"
									v-model="editedTask.TskTitle"
								></s-text>
							</v-col>
							
							<v-col cols="12">
								<s-textarea
									label="Descripción"
									v-model="editedTask.TskDescription"
								></s-textarea>
							</v-col>

							<v-col cols="12" sm="6" md="4">
								<s-select-definition
									label="Clasificación"
									:def="1528"
									v-model="editedTask.TypeClasification"
								></s-select-definition>
							</v-col>
							
							<v-col cols="12" sm="6" md="4" v-show="editedTask.TypeClasification == 2">
								<v-file-input
									v-if="editedTask.TypeClasification == 2"
									label="Anexo"
									v-model="Attach1"
									hide-details
								/>
							</v-col>

							<template v-if="editedTask.TypeClasification !== 2">
								<v-col cols="12" sm="6" md="4">
									<s-select-definition
										label="Prioridad"
										:def="1392"
										v-model="editedTask.TskPriority"
									></s-select-definition>
								</v-col>

								<v-col cols="12" sm="6" md="4">
									<s-select-definition
										label="Criticidad"
										:def="1392"
										v-model="editedTask.TskCriticality"
										clearable
									></s-select-definition>
								</v-col>

								<v-col cols="12" sm="6" md="4">
									<s-select-definition
										label="Tipo Tarea"
										:def="1476"
										v-model="editedTask.TypeTask"
									></s-select-definition>
								</v-col>
								
								<v-col cols="12" sm="6" md="4">
									<s-select-area
										label="Área"
										:text="editedTask.AreNameTask"
										v-model="editedTask.AreIDTask"
									/>
								</v-col>

								<v-col cols="12" sm="6" md="4">
									<s-select
										label="Objetivos"
										:items="targetTic"
										autocomplete
										clearable
										v-model="editedTask.TpoID"
										item-text="TargetName"
										item-value="TpoID"
									></s-select>
								</v-col>

								<v-col cols="12" sm="6" md="4">
									<s-date 
										label="Fecha Solicitud" 
										type="datetime" 
										v-model="editedTask.TskRequestDate"
										clearable
									></s-date>
								</v-col>

								<v-col cols="12" md="4" v-if="filter.IsAdmin == 1">
									<s-select-assigned
										:projectID="editedTask.TkpID"
										full
										return-object
										label="Asignado a"
										clearable
										v-model="editedTask.PrsID"
									></s-select-assigned>
								</v-col>
							</template>

							<v-col cols="12" sm="4" md="4" class="s-col-form mt-2">
								<s-toolbar-person 
									noCamera 
									noEdit 
									label="Usuario Atendido" 
									v-model="editedTask.PrsDocumentNumberAttended" 
									@returnPerson="returnPerson($event)"
								/>
							</v-col>

							<v-col cols="12" sm="8" md="4" class="s-col-form mt-2">
								<s-text 
									readonly 
									label="Persona" 
									v-model="editedTask.NtpFullNameAttended"
								>
									<template v-slot:append-outer>
										<v-icon
											color="error"
											style="margin-top:4px; cursor: pointer;"
											@click="
												editedTask.NtpFullNameAttended = null;
												editedTask.NtpIDAttended = null;
											"
										>
											mdi-close-circle-outline
										</v-icon>
									</template>
								</s-text>
							</v-col>
							
							<v-col cols="6" sm="3" md="2">
								<s-text
									label="Tiempo Requerido"
									v-model="editedTask.TskTimeRequired"
									type="time"
									placeholder="HH:mm:ss"
								></s-text>
							</v-col>

							<v-col cols="4" md="3">
								<v-checkbox
									label="Validar Tiempo Requerido"
									v-model="editedTask.TskValidateRequiredTime"
								></v-checkbox>
							</v-col>

							<v-col cols="6" md="3" v-if="$fun.hasSpecialPermission('advanced')">
								<s-date 
									label="Fecha de Inicio" 
									type="datetime" 
									v-model="editedTask.TskDateBegin"
									clearable
								></s-date>
							</v-col>
						</v-row>
					</v-container>
				</v-card-text>

				<v-card-actions>
					<v-spacer></v-spacer>
					<v-btn color="error" text @click="closeTaskDialog">Cancelar</v-btn>
					<v-btn color="primary" @click="saveTask">Guardar</v-btn>
				</v-card-actions>
			</v-card>
		</v-dialog>
		<TaskWeeklySummary
			v-model="dialogResult"
			:are-id="filter.AreID"
		/>

		<TaskActiveProcess
			v-model="dialogProccess"
		/>
	</div>
</template>

<script>
import _sTicSprintService from "@/services/InformationTechnology/TicSprintService.js";
import _sTaskService from "@/services/InformationTechnology/TaskService.js";

export default {
	name: 'TaskKanban',
	data() {
		return {
			activeSprint: null,
			tasks: [],
			boardColumns: [],
			expandedParents: [],
			loading: false,
			draggedTask: null,
		};
	},

	computed: {
		normalTasks() {
			return this.tasks.filter(task => task.SubtaskCount === 0);
		},

		parentTasks() {
			return this.tasks.filter(task => task.SubtaskCount > 0);
		},

		totalTasks() {
			return this.tasks.length;
		},
	},

	methods: {
		// Cargar datos iniciales
		async init() {
			this.loading = true;
			try {
				// Obtener sprint activo desde sessionStorage
				const sprintData = sessionStorage.getItem('activeSprint');
				if (sprintData) {
					this.activeSprint = JSON.parse(sprintData);
				}

				if (!this.activeSprint?.TspID) {
					this.$fun.alert('No hay sprint activo seleccionado', 'warning');
					return;
				}

				// Cargar columnas del tablero
				await this.loadBoardColumns();

				// Cargar tareas del sprint
				await this.loadSprintTasks();
			} catch (error) {
				console.error('Error inicializando:', error);
				this.$fun.alert('Error al cargar datos del sprint', 'error');
			} finally {
				this.loading = false;
			}
		},

		async loadBoardColumns() {
			try {
				const response = await _sTicSprintService.getBoardColumns(this.$fun.getUserID());
				this.boardColumns = response.data || [];
			} catch (error) {
				console.error('Error cargando columnas:', error);
				// Fallback a columnas por defecto
				this.boardColumns = [
					{ TskStatus: 1, ColumnName: 'Por Hacer', Color: '#2196f3', SortOrder: 1 },
					{ TskStatus: 2, ColumnName: 'En Progreso', Color: '#ff9800', SortOrder: 2 },
					{ TskStatus: 6, ColumnName: 'Pausado', Color: '#f44336', SortOrder: 3 },
					{ TskStatus: 3, ColumnName: 'Completado', Color: '#4caf50', SortOrder: 4 },
				];
			}
		},

		async loadSprintTasks() {
			try {
				const response = await _sTicSprintService.getTasksBySprint(
					{ TspID: this.activeSprint.TspID },
					this.$fun.getUserID()
				);
				this.tasks = response.data || [];
			} catch (error) {
				console.error('Error cargando tareas:', error);
				this.$fun.alert('Error al cargar tareas del sprint', 'error');
			}
		},

		// Obtener tareas por estado (solo normales)
		getTasksByStatus(statusValue) {
			return this.normalTasks.filter(task => task.TskStatus === statusValue);
		},

		// Obtener subtareas por estado para una tarea padre
		getSubtasksByStatus(parentTaskId, statusValue) {
			return this.tasks
				.filter(task => task.TskParentID === parentTaskId && task.TskStatus === statusValue);
		},

		// Drag & Drop - Tareas Normales
		onDragStart(event, task) {
			event.dataTransfer.effectAllowed = 'move';
			event.dataTransfer.setData('taskId', task.TskID);
			event.dataTransfer.setData('oldStatus', task.TskStatus);
			event.dataTransfer.setData('isSubtask', 'false');
			this.draggedTask = task;
		},

		async onDrop(event, newStatus) {
			const taskId = parseInt(event.dataTransfer.getData('taskId'));
			const oldStatus = parseInt(event.dataTransfer.getData('oldStatus'));
			const isSubtask = event.dataTransfer.getData('isSubtask') === 'true';

			if (oldStatus === newStatus) return;

			const task = this.tasks.find(t => t.TskID === taskId);
			if (!task) return;

			// Validar que no es una tarea padre
			if (task.SubtaskCount > 0) {
				this.$fun.alert('No se pueden mover tareas padre. Usa el mini-kanban.', 'warning');
				return;
			}

			await this.updateTaskStatus(task, newStatus);
		},

		// Drag & Drop - Subtareas
		onSubtaskDragStart(event, subtask, parentTaskId) {
			event.dataTransfer.effectAllowed = 'move';
			event.dataTransfer.setData('taskId', subtask.TskID);
			event.dataTransfer.setData('oldStatus', subtask.TskStatus);
			event.dataTransfer.setData('isSubtask', 'true');
			this.draggedTask = subtask;
		},

		async onSubtaskDrop(event, parentTaskId, newStatus) {
			const taskId = parseInt(event.dataTransfer.getData('taskId'));
			const oldStatus = parseInt(event.dataTransfer.getData('oldStatus'));

			if (oldStatus === newStatus) return;

			const subtask = this.tasks.find(t => t.TskID === taskId);
			if (!subtask) return;

			await this.updateTaskStatus(subtask, newStatus);
		},

		async updateTaskStatus(task, newStatus) {
			try {
				const payload = {
					...task,
					TskStatus: newStatus,
					UsrUpdateID: this.$fun.getUserID(),
				};

				const response = await _sTaskService.save(payload, this.$fun.getUserID());
				if (response.status === 200) {
					// Actualizar localmente
					const taskIndex = this.tasks.findIndex(t => t.TskID === task.TskID);
					if (taskIndex !== -1) {
						this.$set(this.tasks[taskIndex], 'TskStatus', newStatus);
					}

					this.$fun.alert(`Tarea actualizada correctamente`, 'success');
				}
			} catch (error) {
				console.error('Error actualizando tarea:', error);
				this.$fun.alert('Error al actualizar tarea', 'error');
			}
		},

		// Utilidades
		formatDate(date) {
			if (!date) return '';
			return this.$moment(date).format('DD/MM/YYYY');
		},

		getInitials(name) {
			if (!name) return '';
			return name.split(' ').map(n => n[0]).join('').substring(0, 2).toUpperCase();
		},

		calculateParentProgress(parentTask) {
			if (parentTask.SubtaskCount === 0) return 0;
			return Math.round((parentTask.SubtaskCompletedCount / parentTask.SubtaskCount) * 100);
		},

		toggleParentKanban(parentTaskId) {
			const index = this.expandedParents.indexOf(parentTaskId);
			if (index > -1) {
				this.expandedParents.splice(index, 1);
			} else {
				this.expandedParents.push(parentTaskId);
			}
		},

		closeSprint() {
			sessionStorage.removeItem('activeSprint');
			this.$router.back();
		},
	},

	created() {
		this.init();
	},
};
</script>

<style scoped>
.kanban-sprint-container {
	padding: 20px;
	background: #f5f7fa;
	min-height: 100vh;
}

.sprint-header {
	display: flex;
	justify-content: space-between;
	align-items: center;
	padding: 20px;
	background: white;
	border-radius: 12px;
	margin-bottom: 30px;
	box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.header-left {
	display: flex;
	align-items: center;
	flex: 1;
}

.sprint-title {
	margin: 0;
	color: #2c3e50;
	font-size: 24px;
	font-weight: 600;
}

.sprint-meta {
	color: #7f8c8d;
	margin: 0;
}

.header-right {
	display: flex;
	gap: 12px;
}

.section-title {
	display: flex;
	align-items: center;
	font-size: 18px;
	font-weight: 600;
	color: #2c3e50;
	margin-bottom: 20px;
}

.section-title i {
	margin-right: 12px;
}

/* Kanban Principal */
.kanban-board-section {
	margin-bottom: 40px;
}

.kanban-board {
	display: grid;
	grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
	gap: 20px;
}

.kanban-column {
	background: white;
	border-radius: 12px;
	box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
	display: flex;
	flex-direction: column;
	border-top: 4px solid;
	overflow: hidden;
	min-height: 500px;
}

.column-header {
	padding: 16px;
	display: flex;
	justify-content: space-between;
	align-items: center;
	color: white;
}

.column-title {
	display: flex;
	align-items: center;
	font-weight: 600;
}

.tasks-container {
	flex: 1;
	padding: 12px;
	overflow-y: auto;
}

.task-card {
	background: #fafafa;
	border: 1px solid #e0e0e0;
	border-radius: 8px;
	padding: 12px;
	margin-bottom: 12px;
	cursor: move;
	transition: all 0.2s ease;
}

.task-card:hover {
	box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
	transform: translateY(-2px);
}

.task-header {
	display: flex;
	justify-content: space-between;
	align-items: center;
	margin-bottom: 8px;
}

.task-title {
	font-size: 14px;
	font-weight: 600;
	color: #2c3e50;
	margin: 8px 0;
	line-height: 1.4;
}

.task-description {
	font-size: 12px;
	color: #7f8c8d;
	margin-bottom: 8px;
}

.task-meta {
	display: flex;
	gap: 6px;
	flex-wrap: wrap;
	margin-bottom: 8px;
}

.task-footer {
	display: flex;
	justify-content: space-between;
	align-items: center;
	padding-top: 8px;
	border-top: 1px solid #ecf0f1;
}

.worker-info {
	display: flex;
	align-items: center;
}

.empty-state {
	display: flex;
	flex-direction: column;
	align-items: center;
	justify-content: center;
	padding: 40px 20px;
	text-align: center;
	color: #bdc3c7;
}

/* Tareas Padre y Mini Kanban */
.parent-tasks-section {
	margin-bottom: 40px;
}

.parent-task-card {
	border-radius: 12px;
	overflow: hidden;
}

.parent-header {
	padding: 16px;
	display: flex;
	justify-content: space-between;
	align-items: flex-start;
	color: white;
}

.parent-info {
	flex: 1;
}

.parent-title {
	margin: 0;
	font-size: 16px;
	font-weight: 600;
}

.parent-meta {
	margin: 0;
	opacity: 0.9;
}

.mini-kanban-wrapper {
	background: #f9f9f9;
}

.mini-kanban-board {
	display: grid;
	grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
	gap: 12px;
	padding: 16px;
}

.mini-kanban-column {
	background: white;
	border-radius: 8px;
	border-top: 3px solid;
	overflow: hidden;
	display: flex;
	flex-direction: column;
}

.mini-column-header {
	padding: 8px 12px;
	display: flex;
	justify-content: space-between;
	align-items: center;
	color: white;
	font-size: 12px;
}

.mini-tasks-container {
	flex: 1;
	padding: 8px;
	overflow-y: auto;
	max-height: 300px;
}

.mini-task-card {
	background: white;
	border: 1px solid #e0e0e0;
	border-radius: 6px;
	padding: 8px;
	margin-bottom: 8px;
	cursor: move;
	transition: all 0.2s ease;
	font-size: 12px;
}

.mini-task-card:hover {
	box-shadow: 0 2px 6px rgba(0, 0, 0, 0.1);
}

.mini-task-header {
	margin-bottom: 4px;
}

.mini-task-title {
	margin: 4px 0;
	font-weight: 600;
	color: #2c3e50;
	font-size: 11px;
	line-height: 1.3;
}

.mini-task-footer {
	padding-top: 4px;
	border-top: 1px solid #ecf0f1;
}

.mini-empty-state {
	display: flex;
	flex-direction: column;
	align-items: center;
	justify-content: center;
	padding: 20px 8px;
	text-align: center;
	color: #bdc3c7;
}

.loading-container {
	display: flex;
	flex-direction: column;
	align-items: center;
	justify-content: center;
	padding: 60px 20px;
}

.empty-container {
	display: flex;
	flex-direction: column;
	align-items: center;
	justify-content: center;
	padding: 60px 20px;
	text-align: center;
}

/* Scrollbar */
.tasks-container::-webkit-scrollbar,
.mini-tasks-container::-webkit-scrollbar {
	width: 6px;
}

.tasks-container::-webkit-scrollbar-track,
.mini-tasks-container::-webkit-scrollbar-track {
	background: #f1f1f1;
}

.tasks-container::-webkit-scrollbar-thumb,
.mini-tasks-container::-webkit-scrollbar-thumb {
	background: #888;
	border-radius: 3px;
}

.tasks-container::-webkit-scrollbar-thumb:hover,
.mini-tasks-container::-webkit-scrollbar-thumb:hover {
	background: #555;
}

/* Responsive */
@media (max-width: 768px) {
	.kanban-board {
		grid-template-columns: 1fr;
	}

	.sprint-header {
		flex-direction: column;
		gap: 16px;
	}

	.header-right {
		width: 100%;
		justify-content: flex-start;
	}

	.mini-kanban-board {
		grid-template-columns: 1fr;
	}
}
</style>
