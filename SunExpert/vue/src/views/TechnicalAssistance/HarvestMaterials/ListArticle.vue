<template>
    <v-container>
        <v-row>
            <!-- Detalle de artículos -->
            <v-col :lg='!isEditable?12:8'>
                <s-toolbar label="Detalle de Artículos" ></s-toolbar>                  
                    <v-card rounded="" class="elevation-0"  >       
                        <v-col style="padding:0px" >                     
                            <v-data-table mobile-breakpoint="0"
                                item-key="DerNumLine"
                                dense
                                :items="items"
                                :height='!isEditable?"290": $vuetify.breakpoint.xs?"auto":"272"'
                                :headers="headersDetail"
                                class="elevation-0" 
                                v-model="selected"
                                :items-per-page="-1"
                                @click:row="rowClick"
                                >
                            </v-data-table>
                        </v-col>
                    </v-card>                        
            </v-col>
        </v-row>
    </v-container>   
</template>