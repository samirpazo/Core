<template>
    <s-crud
        title="Grupo de Observaciones"
        :config="this.config"
        @save="saveDed($event)"
        @clearForm="clearForm()"
        add 
        edit
        restore
        @rowSelected="rowSelected($event)" 
        :filter="filter">
        <template slot-scope="props">
            <v-container style="padding-top: 0px;">
                <v-row>
                    <v-col cols="10" class="s-col-form">
                        <s-text autofocus ref="DedDescription" v-model="props.item.DedDescription" label="Descripción Detalle" />
                    </v-col>
                    <v-col cols="2" class="s-col-form">
                        <s-text :disabled="props.item.DedID == 0"  label="Valor" />
                    </v-col>
                    <v-col cols="6" class="s-col-form">
                        <s-text v-model="props.item.DedAbbreviation" label="Abreviatura" />
                    </v-col>
                    <v-col cols="6" class="s-col-form">
                        <s-text v-model="props.item.DedHelper" label="Utilitario" />
                    </v-col>
                </v-row>
            </v-container>
        </template>
        <template v-slot:SecStatus="{ row }">
            <v-chip style="margin:0px" x-small :color="row.SecStatus == 1 ? 'success' : 'error'">
                {{ row.SecStatus == 1 ? "Activo" : "Inactivo" }}
            </v-chip>
        </template> 
    </s-crud>
</template>

<script>

import _sDefinitionDetail from "@/services/General/DefinitionDetailService";

export default {
    props:{
        defID: 0,
        defDescription: "",
    },
    data: () => ({
        dedValue: 0,
        dedValue1: 0,
        config: {
            service: _sDefinitionDetail,
            model: {        
                DedID: "ID",
                DefID: "int",
                DedDescription: "string",
                DedAbbreviation: "string",
                DedHelper: "string",
                DedValue: "int",
                SecStatus: "status",
            },
            headers: [
                { text: "ID", value: "DedID", width: "5%", align: "end", sorteable: true },
                { text: "Definicion", value: "DedDescription", width: "55%", sorteable: true },
                { text: "Abreviatura", value: "DedAbbreviation", width: "15%", sorteable: false },
                { text: "Helper", value: "DedHelper", width: "15%", sorteable: false },
                { text: "Valor", value: "DedValue", width: "5%", align: "center", sorteable: true },
                { text: "Estado", value: "SecStatus", width: "5%", align: "center", sorteable: false },
            ],
        }
    }),
    computed:{
        filter(){
            return { DefID: 1468, SecStatus: 0 }
        }
    }, methods: {
        rowSelected(items) {
     
            if (items.length > 0) {
            this.dedValue = items[0].DedValue;
            this.dedValue1 = items[0].DedID;
            
            }
            this.$emit("rowSelected", items);
        },

        refresh(item){
            this.$emit('refresh',item);
        },
        clearForm() {
            this.$refs.DedDescription.focus();
        },
        saveDed(item) {
            item.DefID = "1468";
            //item.SecStatus=1;
            item.UsrCreateID=0;
            if (item.DedValue == 0) {
                this.$fun.alert("revisar", "warning");
               }
            if (item.DedDescription.length == 0) {
                this.$fun.alert("Registre descripción de valor", "warning");
                return;
            }
            item.save();       
        },
    }
}
</script>