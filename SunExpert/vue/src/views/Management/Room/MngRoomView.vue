<template>
  <v-container fluid>
    <v-row>
      <v-col cols="12" md="8">
        <v-card class="elevation-2 mb-6">
          <v-card-title>
            <v-icon left color="dark">mdi-widgets</v-icon>
            Vista de Salas
          </v-card-title>
          <v-card-text>
            <v-row>
              <v-col
                v-for="(room, index) in rooms"
                :key="index"
                cols="12"
                sm="6"
                md="6"
                lg="6"
              >
              <v-card
                :color="room.statusColor"
                dark
                class="room-card rounded-xl elevation-4"
                @click="selectRoom(room)"
                hover
              >
                <v-card-title class="text-h6 d-flex align-center">
                  <v-icon class="mr-2">mdi-send-variant</v-icon>
                  {{ room.DedDescription }}
                  <v-spacer></v-spacer>
                  <v-chip
                    small
                    :color="room.chipColor"
                    text-color="white"
                  >
                  {{ room.status }}
                  </v-chip>
                </v-card-title>

                <v-card-text class="d-flex align-center flex-wrap">
                  <span class="d-flex align-center">
                    <v-icon class="mr-2">mdi-account-multiple</v-icon>
                    Capacidad: {{ room.DedHelper || 'N/A' }} personas
                  </span><br>
                  <span v-if="room.status == 'Reservado 😎'">
                    <v-icon small class="mr-1">mdi-alarm</v-icon>
                    Proxima reserva: {{ room.nextMeeting || 'N/A' }}
                  </span><br>
                  <span v-if="room.status != 'Disponible ☑️'">
                    <v-icon small class="mr-1">mdi-account</v-icon>
                    Responsable: {{ room.responsible || 'N/A' }}
                  </span>
                </v-card-text>

                <v-card-actions>
                  <v-btn text color="white" @click.stop="ViewTransition(room)">
                    Ver reservas
                    <v-icon right>mdi-calendar-clock</v-icon>
                  </v-btn>
                </v-card-actions>
              </v-card>

              </v-col>
            </v-row>
          </v-card-text>
        </v-card>
      </v-col>

      <!-- Panel de información -->
      <v-col cols="12" md="4">
        <v-card class="elevation-2 mb-6 rounded-xl" height="100%">
          <v-card-title>
            <v-icon left color="dark">mdi-information</v-icon>
            Información de la Sala
          </v-card-title>
          <v-card-text v-if="selectedRoom">
            <v-list>
              <v-list-item>
                <v-list-item-icon>
                  <v-icon color="primary">mdi-door</v-icon>
                </v-list-item-icon>
                <v-list-item-content>
                  <v-list-item-title>{{ selectedRoom.DedDescription }}</v-list-item-title>
                  <v-list-item-subtitle>
                    Capacidad: {{ selectedRoom.DedHelper }} personas
                  </v-list-item-subtitle>
                </v-list-item-content>
              </v-list-item>

              <v-list-item>
                <v-list-item-icon>
                  <v-icon color="primary">mdi-clock-outline</v-icon>
                </v-list-item-icon>
                <v-list-item-content>
                  <v-list-item-title>Estado</v-list-item-title>
                  <v-list-item-subtitle>
                    <v-chip
                      small
                      :color="selectedRoom.chipColor"
                      text-color="white"
                    >
                      {{ selectedRoom.status }}
                    </v-chip>
                  </v-list-item-subtitle>
                </v-list-item-content>
              </v-list-item>

              <v-divider class="my-3"></v-divider>
              <v-subheader>Reservas para hoy</v-subheader>

              <!-- Primera reserva estática -->
              <template v-if="selectedRoom.rooms.length">
                <v-list-item
                  v-for="(reservation, index) in selectedRoom.rooms"
                  :key="index"
                >
                  <v-list-item-icon>
                    <v-icon :color="getReservationColor(reservation)">
                      mdi-clock
                    </v-icon>
                  </v-list-item-icon>
                  <v-list-item-content>
                    <v-list-item-title>
                      {{ reservation.RsvStartTime }} - {{ reservation.RsvEndTime }}
                    </v-list-item-title>
                    <v-list-item-subtitle>
                      {{ reservation.NtpFullName }} - {{ reservation.RsvObservation || 'Sin asunto' }}
                    </v-list-item-subtitle>
                  </v-list-item-content>
                </v-list-item>
              </template>

              <template v-else>
                <v-list-item>
                  <v-list-item-content>
                    <v-list-item-subtitle class="text-center">
                      No hay reservas para hoy 😀
                    </v-list-item-subtitle>
                  </v-list-item-content>
                </v-list-item>
              </template>
            </v-list>
          </v-card-text>
          <v-card-text v-else class="text-center">
            <v-icon size="64" color="grey lighten-1">mdi-door</v-icon>
            <p class="text-subtitle-1 mt-3">
              Selecciona una sala para ver detalles
            </p>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>

    <!-- Diálogo para ver todas las reservas -->
    <v-dialog v-model="viewReservationsDialog" max-width="800px">
      <v-card>
        <v-card-title>
          <span class="text-h5">
            Reservas de {{ selectedRoom ? selectedRoom.DedDescription : 'Sala' }}
          </span>
          <v-spacer></v-spacer>
          <v-btn icon @click="viewReservationsDialog = false">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </v-card-title>
        <v-card-text>
          <v-data-table
            :headers="reservationHeaders"
            :items="selectedRoom ? selectedRoom.rooms : []"
            :items-per-page="5"
            class="elevation-1"
          >
            <template v-slot:item.RsvObservation="{ item }">
              {{ item.RsvObservation || 'Sin asunto' }}
            </template>
            <template v-slot:item.NtpFullName="{ item }">
              {{ item.NtpFullName }}
            </template>
            <template v-slot:item.RsvStartTime="{ item }">
              {{ item.RsvStartTime }}
            </template>
            <template v-slot:item.RsvEndTime="{ item }">
              {{ item.RsvEndTime }}
            </template>
          </v-data-table>
        </v-card-text>
      </v-card>
    </v-dialog>

  </v-container>
</template>

<script>
import _sRoomReservationService from '@/services/Management/RoomReservationService.js';
import _sDefinition from "@/services/General/DefinitionService";

export default {
  name: "RoomReservationSystem",
  data() {
    return {
      rooms: {},
      Hall: {},
      item: {},
      selectedRoom: null,
      viewReservationsDialog: false,
      reservationHeaders: [
        { text: "Hora inicio", value: "RsvStartTime" },
        { text: "Hora fin", value: "RsvEndTime" },
        { text: "Solicitante", value: "NtpFullName" },
        { text: "Asunto", value: "RsvObservation" }
      ]
    };
  },
  mounted() {
    // Cargamos las salas y reservas al iniciar
    this.loadRooms();
  },
  methods: {
    selectRoom(room) {
      this.selectedRoom = room;
      console.log("selectedRoom", this.selectedRoom);
    },
    loadRooms() {
      this.item.RsvDate = new Date().toISOString().substr(0, 10);

      _sDefinition.definitiongroup(1551, 0, this.$fun.getUserID()).then((r) => {
        this.rooms = r.data.map(room => ({
          ...room,
          rooms: [],
          status: '',
          statusColor: '',
          chipColor: '',
          nextMeeting: '',
          responsible: ''
        }));

        _sRoomReservationService.list(this.item, this.$fun.getUserID()).then(resp => {
          if (resp.status === 200) {
            const reservations = resp.data;
            const now = new Date();
            const currentTime = `${now.getHours().toString().padStart(2, '0')}:${now.getMinutes().toString().padStart(2, '0')}`;

            this.rooms.forEach(room => {
              room.rooms = reservations.filter(r => r.RsvRoom === room.DedValue);

              // Identificar reservas actuales y futuras
              const currentReservation = room.rooms.find(r =>
                r.RsvStartTime <= currentTime && currentTime < r.RsvEndTime
              );

              const upcomingReservation = room.rooms
                .filter(r => r.RsvStartTime > currentTime)
                .sort((a, b) => a.RsvStartTime.localeCompare(b.RsvStartTime))[0];

              if (currentReservation) {
                room.status = 'Ocupado 🧑‍💻';
                room.responsible = currentReservation.NtpFullName;
                room.nextMeeting = '';
              } else if (upcomingReservation) {
                room.status = 'Reservado 😎';
                room.responsible = upcomingReservation.NtpFullName;
                room.nextMeeting = `${upcomingReservation.RsvStartTime} - ${upcomingReservation.RsvEndTime}`;
              } else {
                room.status = 'Disponible ☑️';
                room.responsible = '';
                room.nextMeeting = '';
              }

              // Asignar colores según estado
              switch (room.status) {
                case 'Disponible ☑️':
                  room.statusColor = 'success darken-1';
                  room.chipColor = 'green accent-4';
                  break;
                case 'Reservado 😎':
                  room.statusColor = 'orange darken-1';
                  room.chipColor = 'orange accent-4';
                  break;
                case 'Ocupado 🧑‍💻':
                  room.statusColor = 'red darken-1';
                  room.chipColor = 'red accent-4';
                  break;
                default:
                  room.statusColor = 'grey darken-1';
                  room.chipColor = 'grey accent-4';
              }
            });

            console.log("Salas con estado, color y reservas:", this.rooms);
          }
        });
      });
    },
    getReservationColor(reservation) {
      const now = new Date();
      const currentTime = `${now.getHours().toString().padStart(2, '0')}:${now.getMinutes().toString().padStart(2, '0')}`;

      if (reservation.RsvStartTime <= currentTime && currentTime < reservation.RsvEndTime) {
        return 'red';
      } else if (reservation.RsvStartTime > currentTime) {
        return 'info';
      } else {
        return 'grey';
      }
    },
    ViewTransition(room) {
      this.selectedRoom = room;
      this.viewReservationsDialog = true;
    },
    formatDate(date) {
      if (!date) return '';
      return new Date(date).toLocaleDateString();
    },
    formatTime(time) {
      return time || '';
    },
    cancelReservation(room, reservation) {
      // Implementar la lógica para cancelar reservas si es necesario
      console.log("Cancelar reserva:", reservation);
    }
  },
};
</script>

<style scoped>
.room-card {
  transition: all 0.3s;
  height: 100%;
}

.room-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 8px 16px rgba(0, 0, 0, 0.2) !important;
}

.current-reservation {
  background-color: rgba(255, 0, 0, 0.05);
}
</style>