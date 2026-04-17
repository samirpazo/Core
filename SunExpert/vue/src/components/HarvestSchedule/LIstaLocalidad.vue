<template>
    <div style="padding-top:-2px;margin-top:-2px;">
      <v-label ><b>{{label}}</b></v-label>
    <s-select-generic
      autocomplete  class="text"
      itemtext="GenDescription"
      itemvalue="GenID" :disabled=disabled
      id="GenDescription"
      :value="value" :return-object=returnObject
      @input="input($event)" 
      :config="config" 
      :full="full" :autofocus=autofocus
      :text="text" :clearable=clearable :noDefault=noDefault
    >
    </s-select-generic>
  </div>
</template>