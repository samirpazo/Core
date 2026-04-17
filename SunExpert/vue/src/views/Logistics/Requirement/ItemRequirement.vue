<template>
     <v-col lg="4" v-if=isEditable>
              <s-toolbar color="" label="Nuevo Item" :add=isEditable :edit=isEditable :remove=isEditable 
              @add=add() @edit=edit() @removed=removeItem() @save=add() @clear=clearForm() :clear=isEditable 
              />  
               <v-divider ></v-divider>
              <v-card rounded="" class="elevation-0" >
                <v-col style="padding-bottom:24px;">
                  <v-row justify="center">
                    <v-col class="s-col-form" lg="12">
                      <s-text v-if="Type == 3" autofocus label="Descripción" ref="DerDescription" v-model="item.DerDescription"/>
                      <s-article-search v-else v-model="article" />
                    </v-col>
                  </v-row>
                  <v-row justify="center" v-if="Type != 3">
                    <v-col class="s-col-form" lg="5" cols="12">
                      <s-text label="Cantidad" number  ref="DerQuantity" v-model="item.DerQuantity" />
                    </v-col>
                    <v-col class="s-col-form" lg="7" cols="12">
                      <s-text label="Unidad de Medida" disabled v-if="article" v-model="article.UserUnitOfMeasuarement"/>
                    </v-col>
                  </v-row>
                  <v-row justify="center">
                    <v-col class="s-col-form" lg="5" cols="12">
                      <s-select-definition label="Tipo Costo" itemtext="GenHelper" :def="1045" return-object v-model="item.TypeCostObject"/>
                    </v-col>
                    <v-col lg="7" class="s-col-form" cols="12">
                      <s-select-area label="Centro de Costos" centercost full return-object v-model="item.CceObject" :typeCost="item.TypeCostObject.DedValue"/>
                    </v-col>
                    <v-col lg="12" class="s-col-form">
                      <s-select-business-line v-model="item.BslObject" noDefault :cceID="item.CceObject.GenID" return-object autocomplete />
                    </v-col>
                    <v-col lg="12" class="s-col-form">
                      <s-select-project label="Proyecto"  return-object v-model="item.PrjObject" />
                      </v-col>
                    <v-col lg="6"  class="s-col-form" cols="12">
                      <s-select-companysituation clearable label="Ubicación" return-object v-model="item.SitObject"/>
                    </v-col>
                    <v-col lg="6"  class="s-col-form" cols="12">
                      <s-select-company-system clearable v-model="item.SisObject" v-if='item.SitObject' :SitID="item.SitObject.GenID" return-object label="Sistema"/>
                    </v-col>
                    <v-col lg="12" class="s-col-form" clearable>
                      <s-select-companycomponent :SisID="item.SisObject.GenID" v-if='item.SisObject&&item.SitObject'  label="Componente" return-object v-model="item.ComObject"/>
                    </v-col>
                    <v-col lg="6" v-if="Type == 3" class="s-col-form" >
                      <s-select item-value="ConName" clearable
                        item-text="ConName" label="Concepto Servicio" v-model="ConName" :items="itemsConcept" />
                    </v-col>
                    <v-col lg="6" v-if="Type == 3" class="s-col-form" >
                      <s-select label="Cuenta Contable" clearable item-value="CsaAccount" item-text="CsaDescription" v-model="AcoID"
                        :items="itemsAccount" />
                    </v-col>
                  </v-row>
                  <v-row justify="center">
                    <v-col lg="12"  class="s-col-form">
                      <s-text label="Comentario" v-model="item.DerObservation" />
                    </v-col>        
                  </v-row>
                </v-col>
              </v-card>
            </v-col>
</template>