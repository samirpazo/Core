<template lang="">
    <v-card>
        <s-crud
            :config="config"
            title="Cuadre de Comedor"
            :filter="filter"
            search-input
            @save="savePrueba($event)"
            ref="scrudDinningRoom"
        >
            <template v-slot:filter>
                <v-container>
                    <v-row justify="center">
                            <v-col cols="12" lg="2" style="padding-bottom:0px">
                                <s-select dense outlined label="Tipo Planilla" v-model="filter.TypeWorker" hide-details="" :items="itemsPayRoll"></s-select>
                            </v-col>
                            <v-col cols="12" lg="2" md="6" v-if="filter.TypeWorker != 0&&filter.TypeWorker!=2" style="padding-bottom:0px">
                                <s-select label="Año" :items="years" outlined hide-details dense v-model="year"></s-select>
                            </v-col>
                            <v-col cols="12" lg="2" md="6" v-if="filter.TypeWorker == 14 " style="padding-bottom:0px">
                                <s-select label="Mes" :items="itemsMonth" outlined hide-details dense v-model="month"></s-select>
                            </v-col>
                            <v-col cols="12" lg="2" md="6" v-if="filter.TypeWorker == 13 || filter.TypeWorker == 1">
                                <s-periods label="Periodo Semana" v-model="week" :year="year" :type="1" return-object></s-periods>
                            </v-col>
                            <v-col cols="12" lg="2" md="6">
                                <s-date label="Fecha Inicio" disabled v-model='filter.BeginDate'/>
                            </v-col>
                            <v-col cols="12" lg="2" md="6"> 
                                <s-date label="Fecha Fin" disabled v-model='filter.EndDate'></s-date>
                            </v-col>
                        </v-row>
                </v-container>
            </template>
            <template v-slot:AsgAction="{ row }">
				<v-btn x-small style="margin-right: 10px;" color="primary" @click="AsgViewCard(row)">
					<i class="fas fa-edit"></i>
				</v-btn>
			</template>
            <template v-slot="props">
                <v-container>
                </v-container>
            </template>
        </s-crud>
    </v-card>

</template>

<script>
import sToolbarPerson from "@/components/Utils/Person/sToolbarPerson";
import BalanceDinningRoomService from '@/services/DinningHall/BalanceDinningRoomService'

export default {
    components: {
        sToolbarPerson
    },
    data() {
        return {
            itemsPayRoll: [
                { value: 14, text: "EMPLEADO" },
                { value: 13, text: "OBRERO" },
                { value: 1, text: "SIN DESCUENTO" },
                { value: 2, text: "EXCEPCIÓNES" },
            ],
            week: null,
            month: null,
            year: null,
            filter: {
                TypeWorker: 14,
            },
            config: {
                service: BalanceDinningRoomService,
                model: {
                    McsID: "ID",
                    McsReservationDate: "date",
                },
                headers: [
                    { text: "ID", value: "McsID" },
                    { text: "Fecha de Reserva", value: "McsReservationDate" },
                    { text: "Nombre", value: "NtpFullName" },
                    { text: "Documento", value: "McsPersonDocumentNumber" },
                    { text: "Tipo de Plato", value: "TypeMealName" },
                    { text: "Precio", value: "McsPrice" },
                    { text: "Descuento", value: "McsDiscount" },
                    { text: "Observación", value: "MltObservation" },
                ]
            }
        }
    },
    methods: {
        savePrueba(item){
            console.log(item);

            item.UsrCreateID = this.$fun.getUserID()
            item.save();
        },
        selection() {
            if (this.filter.TypeWorker == 13 || this.filter.TypeWorker == 1) {} 
            else if (this.filter.TypeWorker == 14 || this.filter.TypeWorker == 2) {
                if(this.month!=null){
                let dd = 19;
                let m = this.month - 1;
                if (m < 1)
                    this.filter.BeginDate = this.$moment(this.year - 1 + "1220").format(
                        "YYYY-MM-DD"
                    );
                else {
                    let mo = m <= 9 ? "0" + m : m;
                    this.filter.BeginDate = this.$moment(
                            this.year.toString() + mo.toString() + "01"
                        )
                        .add(dd, "days")
                        .format("YYYY-MM-DD");
                }

                let d = 18;
                this.filter.EndDate = this.$moment(
                        this.year.toString() +
                        "" +
                        (this.month <= 9 ? "0" + this.month.toString() : this.month) +
                        "01"
                    )
                    .add(d, "days")
                    .format("YYYY-MM-DD");
            }
            }
        }
    },
    watch: {
        month() {
            this.selection();
        },
        week() {
            this.filter.BeginDate = this.week.PdsDateBegin;
            this.filter.EndDate = this.week.PdsDateEnd;
        },
        year() {
            this.week   =[];
        },
    },
    created(){
        this.itemsMonth = this.$const.Months;
        
        this.years = this.$fun.getTop5LastYears();
        this.year = this.$moment().year();
    }
}

</script>