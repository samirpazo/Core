<template>
  <div style="padding-top:-2px;margin-top:-2px;">
    <v-label><b>{{ label }}</b></v-label>
    <s-select-generic autocomplete class="text" itemvalue="CtgID" :disabled="disabled" :value="value" id="CtgID"
      itemtext="CtgDescription" :return-object="returnObject" @input="input($event)" :config="config" :full="full"
      :text="text" :clearable="clearable" :noDefault="noDefault" auto-select>
    </s-select-generic>
  </div>
</template>

<script>
import _sService from "@/services/Technicalassistance/ConfigurationPrice.js";
export default {
  components: {},
  props: {
    disabled: {
      type: Boolean,
      default: false,
    },
    clearable: {
      type: Boolean,
      default: false,
    },
    typeCultive: {
      type: Number,
      default: 0,
    },
    TypeDestiny: {
      type: Number,
      default: 0,
    },
    value: null,
    text: { type: String, default: "" },
    label: {
      type: String,
      default: "",
    },
    returnObject: {
      type: Boolean,
      default: false,
    },
    produceID: {
      type: Number,
      default: 0,
    },
    noDefault: {
      type: Boolean,
      default: false,
    },
    full: {
      type: Boolean,
      default: false,
    },
  },
  watch: {
    value(value) {
      this.item = value;
    },
    produceID() {
      this.config.params.StatusID = this.produceID
    },
    typeCultive() {
      this.config.params.typeCultive = this.typeCultive;
    },
    TypeDestiny() {
      this.config.params.TypeDestiny = this.TypeDestiny
    }
  },
  methods: {
    input(val) {
      this.$emit("input", val);
    },

  },
  data: () => ({
    item: 0,
    val: "",
    items: [],
    config: {},
  }),

  created() {
    console.log('tipo calibre');
    console.log(this.typeCultive);
    console.log(this.TypeDestiny);
    this.config = {
      url: _sService.getUrllistPaymer(),
      title: this.label,
      params: { search: " ", requestID: this.$fun.getUserID(), StatusID: 0, typeCultive: this.typeCultive, TypeDestiny: this.TypeDestiny },
    };
  },
};
</script>
