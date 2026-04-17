<template>
    <div>
        <v-card>
            <s-toolbar dense dark color="primary" save @save="saveTypeArmed()" close @close="close()"></s-toolbar>
            <v-card-text>
                <v-row style="margin:auto" justify="center">
                    <v-col cols="4" lg="4" md="6" sm="12">
                        <s-select-definition
                            label="Tipo de Envio"
                            v-model="typeArmed"
                            :def="1446"
                        >

                        </s-select-definition>
                    </v-col>
                </v-row>     
            </v-card-text>
        </v-card>
    </div>
</template>

<script>
import SToolbar from '../../../../components/Utils/SToolbar.vue'
import _sFrzIncomePalletRepackingService from "@/services/FrozenProduction/FrzIncomePalletRepacking.js";
   
    export default {
        props:{     
            itemRepacking:{
                default: null,
                type:Object,
            }
        },
        data(){
            return {
                typeArmed : 0,
            }
        },
        methods:{
            close(){
                this.$emit("closeTypeArmed");
            },
            saveTypeArmed(){
                let item = {
                    AbbID : this.itemRepacking.AbbID,
                    UsrUpdate : this.$fun.getUserID(),
                    typeArmed : this.typeArmed,

                }
                console.log('item',item);
                // return
                this.$fun.alert("Esta de seguro de guardar ?", "question")
                .then(res => {
                    if (res.value) {
                        _sFrzIncomePalletRepackingService
                        .UpdTypeArmed(item, this.$fun.getUserID())
                        .then(r => {
                            if (r.status == 200) {
                                this.$fun.alert("Guardado correctamente", "success");
                                this.close()
                            }
                        });
                    }
                });
            }
        }
    }
</script>