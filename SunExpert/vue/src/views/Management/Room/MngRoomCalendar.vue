<template>
    <v-card>
      <div class="calendar-header">
        <v-icon @click="changeMonth(-1)" color="white">mdi-chevron-left mdi-24px</v-icon>
        <h2 style="display: flex; align-items: center; gap: 10px;">
            {{ currentMonthYear }}
        </h2>
        <v-icon @click="changeMonth(1)" color="white">mdi-chevron-right mdi-24px</v-icon>
      </div>
      <div class="calendar">
        <div class="calendar-weekdays">
          <div>DOM</div>
          <div>LUN</div>
          <div>MAR</div>
          <div>MIÉ</div>
          <div>JUE</div>
          <div>VIE</div>
          <div>SÁB</div>
        </div>
        <div class="calendar-grid">
          <div 
            v-for="(day, index) in calendarDays" 
            :key="index"
            :class="[
              'calendar-day', 
              { 'other-month': day.isOtherMonth },
              { 'has-events': day.events.length > 0 },
              { 'today': day.isToday },
              { 'selected': isSelectedDay(day) }
            ]"
            @click="selectDay(day)"
            @dblclick="dobleClick"
          >
            <div class="day-number">{{ day.date }}</div>
            <div v-if="day.events.length > 0" class="day-events">
                <div 
                    v-for="(event, eventIndex) in day.events.slice(0, 2)" 
                    :key="eventIndex" 
                    class="event-tag"
                    :style="{ width: dayWidth, backgroundColor: getEventColor(event.title) }"
                >
                    {{ event.title }}
                </div>
                <div v-if="day.events.length > 2" class="event-tag more-events" :style="{ width: dayWidth }">
                    +{{ day.events.length - 2 }} otros
                </div>
            </div>
          </div>
        </div>
      </div>

      <v-dialog v-model="dialogDetailEvent" persistent max-width="800">
        <v-card>
            <s-toolbar label="Detalle de Salas" dark color="#8e8f91" close @close="dialogDetailEvent = false"></s-toolbar>
            <v-container>
                <v-data-table
                    :headers="headers"
                    :items="itemsDetail"
                >
                </v-data-table>
            </v-container>
        </v-card>
      </v-dialog>

    </v-card>
  </template>
  
<script>
import ServiceVacations from "../../../services/HumanResource/HmnVacationsService";
import _sRoomReservationService from '@/services/Management/RoomReservationService.js';

export default {
    data() {
        return {
            calendarWidth: 0,
            currentDate: new Date(),
            selectedDate: null,
            selectDate: null,
            firstFormattedDateBackup: null,
            lastFormattedDateBackup: null,
            firstDayOfMonthFormatted: null,
            yearOfMonth: null,
            lastDayOfMonthFormatted: null,
            events: [],
            dialogDetailEvent: false,
            itemsDetail: [],
            dataList: {},
            headers: [
                { text: "SALA", value: "RsvRoomName" },
                { text: "H. INICIO", value: "RsvStartTime" },
                { text: "H. FIN", value: "RsvEndTime" },
            ]
        }
    },
    computed: {
        currentMonthYear() {
            return this.currentDate.toLocaleString('es', { month: 'long', year: 'numeric' })
                .replace(/^\w/, c => c.toUpperCase())
        },
        calendarDays() {
            const year = this.currentDate.getFullYear()
            const month = this.currentDate.getMonth()
            const today = new Date()

            const firstDay = new Date(year, month, 1)

            const lastDay = new Date(year, month + 1, 0)

            const startingDay = firstDay.getDay()

            const days = []

            for (let i = 0; i < startingDay; i++) {
                const prevMonthDay = new Date(year, month, -startingDay + i + 1)
                days.push({
                    date: prevMonthDay.getDate(),
                    isOtherMonth: true,
                    isToday: this.isSameDay(prevMonthDay, today),
                    events: this.getEventsForDate(prevMonthDay),
                    fullDate: prevMonthDay
                })
            }

            for (let i = 1; i <= lastDay.getDate(); i++) {
                const currentDay = new Date(year, month, i)
                const dayEvents = this.getEventsForDate(currentDay)

                days.push({
                    date: i,
                    isOtherMonth: false,
                    isToday: this.isSameDay(currentDay, today),
                    events: dayEvents,
                    fullDate: currentDay
                })
            }

            const totalDays = days.length
            const remainingDays = 42 - totalDays

            for (let i = 1; i <= remainingDays; i++) {
                const nextMonthDay = new Date(year, month + 1, i)
                days.push({
                    date: i,
                    isOtherMonth: true,
                    isToday: this.isSameDay(nextMonthDay, today),
                    events: this.getEventsForDate(nextMonthDay),
                    fullDate: nextMonthDay
                })
            }

            const firstFormattedDate = days[0].fullDate.toISOString().split('T')[0];
            const lastFormattedDate = days[days.length - 1].fullDate.toISOString().split('T')[0];

            this.firstDayOfMonthFormatted = firstDay.toISOString().split('T')[0];
            this.lastDayOfMonthFormatted = lastDay.toISOString().split('T')[0];
            this.yearOfMonth = firstDay.getFullYear();

            if(this.firstFormattedDateBackup != firstFormattedDate && this.lastFormattedDateBackup != lastFormattedDate){
                this.firstFormattedDateBackup = firstFormattedDate;
                this.lastFormattedDateBackup = lastFormattedDate;
                const PstID = this.$fun.getUserInfo().CtrContract?.PstID ? this.$fun.getUserInfo().CtrContract?.PstID : 0;
                ServiceVacations.listEvent(firstFormattedDate, lastFormattedDate, this.$fun.isAdmin() ? 1 : 0, PstID, this.$fun.getUserID()).then((res) => {
                    if (res.status == 200){
                        if(res.data.length > 0){
                            const transformedData = this.generateDateArray(res.data);
                            this.events = transformedData;
                        }
                    }
                })
            }

            return days
        },
        dayWidth() {
            return this.calendarWidth ? `${this.calendarWidth / 7}px` : 'auto';
        }
    },
    methods: {
        generateDateArray(data) {
            let result = [];

            let groupedData = [];
            let processedTitles = new Set();
            
            data.forEach(item => {
                if (!processedTitles.has(item.NtpFullName)) {
                    let sameTitleItems = data.filter(d => d.NtpFullName === item.NtpFullName);
                    groupedData.push(...sameTitleItems);
                    processedTitles.add(item.NtpFullName);
                }
            });
            
            groupedData.forEach(item => {
                let startDate = new Date(item.VcdDateInit);
                let endDate = new Date(item.VcdDateEnd);
                
                while (startDate <= endDate) {
                    result.push({
                        title: item.NtpFullName,
                        date: startDate.toISOString().split('T')[0]
                    });
                    startDate.setDate(startDate.getDate() + 1);
                }
            });
            
            return result;
        },
        getEventsForDate(date) {
            return this.events.filter(event => {
                const eventDate = new Date(event.date + "T00:00:00");
                return eventDate.getFullYear() === date.getFullYear() &&
                    eventDate.getMonth() === date.getMonth() &&
                    eventDate.getDate() === date.getDate()
            })
        },
        changeMonth(delta) {
            this.currentDate = new Date(
                this.currentDate.getFullYear(),
                this.currentDate.getMonth() + delta,
                1
            )
            this.selectedDate = null;
        },
        isSameDay(date1, date2) {
            return date1.getFullYear() === date2.getFullYear() &&
                date1.getMonth() === date2.getMonth() &&
                date1.getDate() === date2.getDate()
        },
        selectDay(day) {
            if (day.isOtherMonth) {
                const newDate = new Date(day.fullDate)
                this.currentDate = new Date(newDate.getFullYear(), newDate.getMonth(), 1)
            }

            this.selectedDate = day.fullDate

            this.selectDate = this.selectedDate
                ? this.selectedDate.toISOString().split('T')[0]
                : null
        },
        dobleClick() {
            if (this.selectDate) {
                this.itemsDetail = [];
                console.log('selectDate', this.selectDate);
                this.dataList.RsvDate = this.selectDate;
                this.dialogDetailEvent = true;

                _sRoomReservationService.list(this.dataList, this.$fun.getUserID()).then((res) => {
                    console.log('res', res);
                    if (res.status == 200){
                        if(res.data.length > 0){
                            this.itemsDetail = res.data;
                            console.log('itemsDetail', this.itemsDetail);
                        }
                    }
                })
            }
        },
        isSelectedDay(day) {
            return this.selectedDate && this.isSameDay(this.selectedDate, day.fullDate)
        },
        updateCalendarWidth() {
            this.$nextTick(() => {
                const grid = this.$el?.querySelector('.calendar-grid');
                if (grid) {
                    this.calendarWidth = grid.clientWidth - 100;
                }
            });
        },
        getEventColor(title) {
            let hash = 0;
            for (let i = 0; i < title.length; i++) {
                hash = title.charCodeAt(i) + ((hash << 5) - hash);
            }
            
            const hue = (hash * 37) % 400;
            const saturation = 60 + (hash % 30);
            const lightness = 50 + (hash % 20);
            const alpha = 205 / 255;

            return `hsla(${hue}, ${saturation}%, ${lightness}%, ${alpha})`;
        },
    },
    watch: {
        events: {
            deep: true,
            handler() {
                this.$forceUpdate()
            }
        },
    },
    mounted() {
        this.updateCalendarWidth();
        window.addEventListener('resize', this.updateCalendarWidth);
    },
    beforeDestroy() {
        window.removeEventListener('resize', this.updateCalendarWidth);
    }
}
</script>
  
<style scoped>
    .calendar {
        padding: 20px;
    }

    .calendar-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        padding: 15px;
        background-color: #1867C0;
        color: #fff;
    }

    .calendar-weekdays {
        display: grid;
        grid-template-columns: repeat(7, 1fr);
        text-align: center;
        font-weight: bold;
        font-size: 12px;
        margin-bottom: 5px;
        gap: 2px;
    }
    .calendar-weekdays div{
        background-color: #f0f0f0;
        padding: 5px;
        border-radius: 2px;
    }

    .calendar-grid {
        display: grid;
        grid-template-columns: repeat(7, 1fr);
        /* gap: 2px; */
        user-select: none;
    }

    .calendar-day {
        border: 1px solid #ddd;
        min-height: 100px;
        padding: 5px;
        position: relative;
        display: flex;
        flex-direction: column;
        align-items: center;
        cursor: pointer;
        transition: background-color 0.3s;
        /* border-radius: 4px; */
    }

    .calendar-day.other-month {
        background-color: #e9e9e9;
        color: #999;
    }

    .calendar-day.today {
        background-color: #438de1;
        color: white;
    }

    .calendar-day.selected {
        border: 1px solid #1867C0;
        color: #004697;
    }

    .day-number {
        font-weight: bold;
        margin-bottom: 5px;
    }

    .day-events {
        font-size: 0.8em;
        width: 100%;
        text-align: center;
    }

    .event-tag {
        padding: 2px 5px;
        margin: 2px 0;
        border-radius: 3px;
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
        color: white;
        backdrop-filter: blur(5px);
    }

    .more-events {
        color: #999;
        border: 1px solid #999;
    }
</style>