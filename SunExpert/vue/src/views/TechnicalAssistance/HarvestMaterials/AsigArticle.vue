<template>
<v-container>
    <template>
        <v-row>
            <v-col>hola
                <s-text label="Saludo"></s-text>
                <br>
                <v-text-field label="" outlined  dense  ></v-text-field>
                <v-alert type="success" color="red"> Revisar</v-alert>
            </v-col>
            <v-col>
                <s-select-list-supplies-new label="productos">wsss</s-select-list-supplies-new>
            </v-col>
        </v-row>
    </template>
</v-container>
    


    
    
    
</template>

<script>
import SSelectListSuppliesNew from '../../../components/TecnicalAssistence/ListSupplies/SSelectListSuppliesNew.vue'
//import { defineComponent } from '@vue/composition-api'


export default {
    components:{SSelectListSuppliesNew},
    props:{},
    
    
}

</script>
