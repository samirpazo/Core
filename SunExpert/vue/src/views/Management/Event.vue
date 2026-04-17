<template>
  <v-row>
    <v-container>
      <v-col lg="3" md="3" sm="3">
        <v-card class="mx-auto" max-width="300" tile>
          <v-list rounded>
            <v-subheader>Menu</v-subheader>
            <v-list-item-group v-model="item" color="primary">
              <v-list-item v-for="(item, i) in items" :key="i" id="i">
                <v-list-item-icon>
                  <v-icon v-text="item.icon"></v-icon>
                </v-list-item-icon>
                <v-list-item-content>
                  <v-list-item-title @click="addevent($event)" v-text="item.text"></v-list-item-title>
                </v-list-item-content>
              </v-list-item>
            </v-list-item-group>
          </v-list>
        </v-card>
      </v-col>
      <v-col lg="9" md="9" sm="9">
        <v-sheet height="64">
          <v-toolbar flat color="white">
            <v-btn outlined class="mr-4" color="grey darken-2" @click="setToday">Hoy</v-btn>
            <v-btn fab text small color="grey darken-2" @click="prev">
              <v-icon small>mdi-chevron-left</v-icon>
            </v-btn>
            <v-btn fab text small color="grey darken-2" @click="next">
              <v-icon small>mdi-chevron-right</v-icon>
            </v-btn>
            <v-toolbar-title v-if="$refs.calendar">{{ $refs.calendar.title }}</v-toolbar-title>
            <v-spacer></v-spacer>
            <v-menu bottom right>
              <template v-slot:activator="{ on, attrs }">
                <v-btn outlined color="grey darken-2" v-bind="attrs" v-on="on">
                  <span>{{ typeToLabel[type] }}</span>
                  <v-icon right>mdi-menu-down</v-icon>
                </v-btn>
              </template>
              <v-list>
                <v-list-item @click="type = 'day'">
                  <v-list-item-title>Dia</v-list-item-title>
                </v-list-item>
                <v-list-item @click="type = 'week'">
                  <v-list-item-title>Semana</v-list-item-title>
                </v-list-item>
                <v-list-item @click="type = 'month'">
                  <v-list-item-title>Mes</v-list-item-title>
                </v-list-item>
                <v-list-item @click="type = '4day'">
                  <v-list-item-title>4 dias</v-list-item-title>
                </v-list-item>
              </v-list>
            </v-menu>
          </v-toolbar>
        </v-sheet>
        <v-sheet height="600">
          <v-calendar
            ref="calendar"
            v-model="focus"
            color="primary"
            :events="events"
            :event-color="getEventColor"
            :type="type"
            @click:event="showEvent"
            @click:more="viewDay"
            @click:date="viewDay"
            @change="updateRange"
            locale="es"
          ></v-calendar>
          <v-menu v-model="selectedOpen" :close-on-content-click="false" :activator="selectedElement" offset-x>
            <v-card color="grey lighten-4" min-width="350px" flat>
              <v-toolbar :color="selectedEvent.color" dark>
                <v-btn icon>
                  <v-icon>mdi-pencil</v-icon>
                </v-btn>
                <v-toolbar-title v-html="selectedEvent.name"></v-toolbar-title>
                <v-spacer></v-spacer>
                <v-btn icon>
                  <v-icon>mdi-heart</v-icon>
                </v-btn>
                <v-btn icon>
                  <v-icon>mdi-dots-vertical</v-icon>
                </v-btn>
              </v-toolbar>
              <v-card-text>
                <span v-html="selectedEvent.details"></span>
              </v-card-text>
              <v-card-actions>
                <v-btn text color="secondary" @click="selectedOpen = false">Cancel</v-btn>
              </v-card-actions>
            </v-card>
          </v-menu>
        </v-sheet>
      </v-col>
    </v-container>
    <v-dialog v-model="dialog" fullscreen hide-overlay transition="dialog-bottom-transition">
      <v-card>
        <v-toolbar dark color="primary">
          <v-btn icon dark @click="dialog = false">
            <v-icon>mdi-close</v-icon>
          </v-btn>
          <v-toolbar-title>Registro de Evento</v-toolbar-title>
          <v-spacer></v-spacer>
          <v-toolbar-items>
            <v-btn dark text @click="dialog = false">Guardar</v-btn>
          </v-toolbar-items>
        </v-toolbar>
        <v-divider></v-divider>
        <v-container class="white lighten-5">
          <!-- Stack the columns on mobile by making one full-width and the other half-width -->
          <v-row>
            <v-col cols="3" md="3">
              <s-select-definition :def="1067" label="Tipo" hide-details v-model="ins.TypeInstruction"></s-select-definition>
            </v-col>
            <v-col cols="3" md="3">
              <v-menu v-model="menu2" :close-on-content-click="false" :nudge-right="40" transition="scale-transition" offset-y min-width="90px">
                <template v-slot:activator="{ on, attrs }">
                  <v-text-field
                    v-model="ins.InsDate"
                    label="Fecha de Evento"
                    outlined
                    dense
                    readonly
                    hide-details="false"
                    v-bind="attrs"
                    v-on="on"
                  ></v-text-field>
                </template>
                <v-date-picker locale="es" v-model="ins.InsDate" @input="menu2 = false"></v-date-picker>
              </v-menu>
            </v-col>
            <v-col cols="6" md="6">
              <v-text-field
                dense
                outlined
                autofocus
                v-model="ins.IsbSubject"
                label="Ingrese el Evento"
                maxlength="100"
                hide-details="false"
              ></v-text-field>
            </v-col>
          </v-row>

          <!-- Columns start at 50% wide on mobile and bump up to 33.3% wide on desktop -->
          <v-row>
            <v-col cols="6" md="6">
              <s-textarea
                label="Descripción de Evento"
                v-model="ins.IsbDescription"
                auto-grow
                outlined
                rows="1"
                row-height="15"
                hide-details="false"
              ></s-textarea>
            </v-col>
            <v-col cols="6" md="6">
              <s-textarea
                label="Observacion del evento"
                auto-grow
                outlined
                rows="1"
                row-height="2"
                v-model="ins.IsbDescription"
                hide-details="false"
              ></s-textarea>
            </v-col>
          </v-row>

          <!-- Columns are always 50% wide, on mobile and desktop -->
          <v-row>
            <v-col cols="11">
              <s-toolbar-person
                :persona="persona"
                defaultDocument
                label="Nombre del responsable"
                cabecera="Listado de Personas Registradas"
                @returnPerson="returnPerson($event)"
                :typeperson="1"
                :dgr="2"
                :predetermined="true"
              ></s-toolbar-person>
            </v-col>
            <v-speed-dial
              v-model="fab"
              :top="top"
              :bottom="bottom"
              :right="right"
              :left="left"
              :direction="direction"
              :open-on-hover="hover"
              :transition="transition"
            >
              <template v-slot:activator>
                <v-btn v-model="fab" color="blue darken-2" dark fab>
                  <v-icon v-if="fab">mdi-close</v-icon>
                  <v-icon v-else>mdi-account-circle</v-icon>
                </v-btn>
              </template>
              <v-btn fab dark small color="green">
                <v-icon>mdi-pencil</v-icon>
              </v-btn>
              <v-btn fab dark small color="indigo">
                <v-icon>mdi-plus</v-icon>
              </v-btn>
              <v-btn fab dark small color="red">
                <v-icon>mdi-delete</v-icon>
              </v-btn>
            </v-speed-dial>
          </v-row>
        </v-container>
      </v-card>
    </v-dialog>
  </v-row>
</template>

<script>
import sToolbarPerson from "@/components/Utils/Person/sToolbarPerson";
export default {
  components: {
    sToolbarPerson,
  },
  data: () => ({
    dialog: false,
    ins: {},
    menu2: false,
    direction: "right",
    fab: true,
    fling: true,
    hover: false,
    tabs: null,
    top: true,
    right: false,
    bottom: true,
    left: true,
    transition: "slide-y-reverse",
    persona: {},
    focus: "",
    type: "month",
    typeToLabel: {
      month: "Mes",
      week: "Semana",
      day: "Dia",
      "4dia": "4 Dias",
    },
    item: 1,
    items: [
      {
        text: "Registrar-Evento",
        icon: "mdi-clock",
      },
      {
        text: "Audience",
        icon: "mdi-account",
      },
      {
        text: "Conversions",
        icon: "mdi-flag",
      },
    ],
    selectedEvent: {},
    selectedElement: null,
    selectedOpen: false,
    events: [],
    colors: ["blue", "indigo", "deep-purple", "cyan", "green", "orange", "grey darken-1"],
    names: ["Meeting", "Holiday", "PTO", "Travel", "Event", "Birthday", "Conference", "Party"],
  }),
  mounted() {
    this.$refs.calendar.checkChange();
  },
  methods: {
    viewDay({ date }) {
      this.focus = date;
      this.type = "day";
    },
    getEventColor(event) {
      return event.color;
    },
    setToday() {
      this.focus = "";
    },
    prev() {
      this.$refs.calendar.prev();
    },
    next() {
      this.$refs.calendar.next();
    },
    showEvent({ nativeEvent, event }) {
      const open = () => {
        this.selectedEvent = event;
        this.selectedElement = nativeEvent.target;
        setTimeout(() => (this.selectedOpen = true), 10);
      };

      if (this.selectedOpen) {
        this.selectedOpen = false;
        setTimeout(open, 10);
      } else {
        open();
      }

      nativeEvent.stopPropagation();
    },
    updateRange({ start, end }) {
      const events = [];

      const min = new Date(`${start.date}T00:00:00`);
      const max = new Date(`${end.date}T23:59:59`);
      const days = (max.getTime() - min.getTime()) / 86400000;
      const eventCount = this.rnd(days, days + 20);

      for (let i = 0; i < eventCount; i++) {
        const allDay = this.rnd(0, 3) === 0;
        const firstTimestamp = this.rnd(min.getTime(), max.getTime());
        const first = new Date(firstTimestamp - (firstTimestamp % 900000));
        const secondTimestamp = this.rnd(2, allDay ? 288 : 8) * 900000;
        const second = new Date(first.getTime() + secondTimestamp);

        events.push({
          name: this.names[this.rnd(0, this.names.length - 1)],
          start: first,
          end: second,
          color: this.colors[this.rnd(0, this.colors.length - 1)],
          timed: !allDay,
        });
      }

      this.events = events;
    },
    rnd(a, b) {
      return Math.floor((b - a + 1) * Math.random()) + a;
    },
    addevent(event) {
      console.log(event);
      this.dialog = true;
      console.log("registro");
      console.log(this.dialog);
    },
    returnPerson(dataperson) {
      if (dataperson != null) {
        console.log(dataperson);
      }
    },
  },
  created() {
    this.ins.InsDate = new Date().toISOString().substr(0, 10);
  },
  watch: {
    top(val) {
      console.log(val);
      this.bottom = !val;
    },
    right(val) {
      this.left = !val;
    },
    bottom(val) {
      this.top = !val;
    },
    left(val) {
      this.right = !val;
    },
  },
  computed: {
    activeFab() {
      switch (this.tabs) {
        case "one":
          return { class: "purple", icon: "account_circle" };
        case "two":
          return { class: "red", icon: "edit" };
        case "three":
          return { class: "green", icon: "keyboard_arrow_up" };
        default:
          return {};
      }
    },
  },
};
</script>
