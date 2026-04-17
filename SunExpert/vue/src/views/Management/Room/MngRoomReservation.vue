<template>
  <div>
    <s-crud
      title="Reservas de Sala"
      :config="config"
      :filter="filter"
      add
      :edit="itemSelected.RsvStatus == 1"
      :remove="itemSelected.RsvStatus == 1"
      @save="save($event)"
      ref="ScrudRoomReservation"
      search-input
      @rowSelected="rowSelected($event)"
      :approve="itemSelected.RsvStatus == 1 && $fun.isAdmin()"
      @approved="approvedVacationDetail(itemSelected)"
      @disapproved="disapprovedVacationDetail(itemSelected)"
    >
      <template v-slot:filter>
        <v-container>
          <v-row>
            <v-col cols="12" md="3">
              <s-date label="Fecha Desde" v-model="filter.RsvDateBegin" />
            </v-col>
            <v-col cols="12" md="3">
              <s-date label="Fecha Hasta" v-model="filter.RsvDateEnd" />
            </v-col>
          </v-row>
        </v-container>
      </template>

      <template v-slot="props">
        <v-container>
          <v-row>
            <v-col cols="12" md="2">
              <s-select-definition label="Sala" v-model="props.item.RsvRoom" :def="1551"/>
            </v-col>
            <v-col cols="12" md="2">
              <s-date label="Fecha" v-model="props.item.RsvDate" />
            </v-col>
            <v-col cols="12" md="2">
              <s-text type="time" label="Hora Inicio" v-model="props.item.RsvStartTime" clearable/>
            </v-col>
            <v-col cols="12" md="2">
              <s-text type="time" label="Hora Fin" v-model="props.item.RsvEndTime" clearable/>
            </v-col>
            <v-col cols="12" md="1">
              <s-text type="number" label="No. Personas" v-model="props.item.RsvPersonQuantity" clearable/>
            </v-col>
            <v-col cols="12" md="3">
              <s-text label="Motivo de Reunión" v-model="props.item.RsvObservation" />
            </v-col>
          </v-row>
          </v-container>
        </template>

        <template v-slot:RsvStatus="{ row }">
          <v-chip x-small 
              :color="
              row.RsvStatus == 1 ? 'yellow' : 
              row.RsvStatus == 2 ? 'success' : 'error'">
          {{ row.RsvStatusName }}
          </v-chip>
			</template>
    </s-crud>
  </div>
</template>

<script>
import _sRoomReservationService from '@/services/Management/RoomReservationService.js';

export default {
  data() {
    return {
      config: {
        model: { 
          RsvID: 'ID',
          RsvDate: 'date'
        },
        service: _sRoomReservationService,
        headers: [
          { text: 'ID', value: 'RsvID' },
          { text: 'Sala', value: 'RsvRoomName' },
          { text: 'Fecha', value: 'RsvDate' },
          { text: 'Hora Inicio', value: 'RsvStartTime' },
          { text: 'Hora Fin', value: 'RsvEndTime' },
          { text: 'Solicitado por:', value: 'NtpFullName' },
          { text: 'Motivo de Reunión', value: 'RsvObservation' },
          { text: 'Estado', value: 'RsvStatus' },
          { text: 'Area', value: 'AreName' },
          { text: 'No. Personas', value: 'RsvPersonQuantity' },
        ]
      },
      filter: {
        IsAdmin : this.$fun.isAdmin() ? 1 : 0,
        NtpID: this.$fun.getUserInfo().NtpID
      },
      itemSelected: {}
    }
  },
  methods: {
    save(item) {
      
      if(!item.RsvID){
        item.NtpID = this.$fun.getUserInfo().NtpID;
        item.RsvStatus = 1;
      }

      if (item.NtpID === 0) {
        this.$fun.alert('El usuario es obligatorio', 'error')
        return
      }
      if (item.RsvRoom === 0) {
        this.$fun.alert('La sala es obligatoria', 'error')
        return
      }
      if (item.RsvDate === null) {
        this.$fun.alert('La fecha es obligatoria', 'error')
        return
      }
      if (!item.RsvStartTime) {
        this.$fun.alert('La hora de inicio es obligatoria', 'warning')
        return
      }
      if (!item.RsvEndTime) {
        this.$fun.alert('La hora de fin es obligatoria', 'warning')
        return
      }
      if (item.RsvStartTime > item.RsvEndTime) {
        this.$fun.alert('La hora de inicio no puede ser mayor a la hora fin', 'warning')
        return
      }
      
      _sRoomReservationService.save(item, this.$fun.getUserID()).then(resp => {
        if (resp.status === 200) {
          if (item.RsvID) {
            this.$fun.alert('Registro actualizado correctamente', 'success')
            this.$refs.ScrudRoomReservation.refresh()
            return
          }
          this.$fun.alert('Registro guardado correctamente', 'success')
          this.$refs.ScrudRoomReservation.refresh()
        }
      })
    },
    rowSelected(item) {
      if(item.length > 0){
        this.itemSelected = item[0];
      } 
    },
    approvedVacationDetail(item) {
      const itemData = {...item};

      itemData.RsvStatus = 2;
      itemData.UsrCreateID = this.$fun.getUserID();

      this.$fun.alertFull("¿Seguro de aprobar la reserva?", "question")
        .then(r => {
            if (r.value) {
              _sRoomReservationService.save(itemData, this.$fun.getUserID()).then((res) => {
                    if (res.status == 200){
                        this.$fun.alert("Vacaciones Aprobadas","success");
                        this.$refs.ScrudRoomReservation.refresh();
                    }
                })
            }
      })
    },
    disapprovedVacationDetail(item) {
      const itemData = {...item};

      itemData.RsvStatus = 3;
      itemData.UsrCreateID = this.$fun.getUserID();

      this.$fun.alertFull("¿Seguro de desaprobar la reserva?", "question")
        .then(r => {
            if (r.value) {
              _sRoomReservationService.save(itemData, this.$fun.getUserID()).then((res) => {
                    if (res.status == 200){
                        this.$fun.alert("Vacaciones Desaprobadas","success");
                        this.$refs.ScrudRoomReservation.refresh();
                    }
                })
            }
      })
    }
  }
}
</script>
