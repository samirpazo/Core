<template
  ><div style="padding-top:-2px;margin-top:-2px;">
    <v-label
      ><b>{{ label }}</b></v-label
    >
    <s-select-generic
      autocomplete
      :autofocus="autofocus"
      class="text"
      itemvalue="OcrCustomerID"
      :disabled="disabled"
      :value="value"
      id="OcrCustomerID"
      itemtext="OcrCustomerName"
      :return-object="returnObject"
      @input="input($event)"
      :config="config"
      :full="full"
      :text="text"
      :clearable="clearable"
      :noDefault="noDefault"
      @onClearClicked="onClearClicked()"
    >
    </s-select-generic>
  </div>
</template>

<script>
import _sPackingService from "@/services/FreshProduction/PackingService";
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
    autofocus: {
      type: Boolean,
      default: false,
    },

    noDefault: {
      type: Boolean,
      default: false,
    },
    full: {
      type: Boolean,
      default: false,
    },

    onClear: {
      type: Boolean,
      default: false,
    },
  },
  watch: {
    text() {},
    value(value) {
      this.item = value;
    },
  },
  methods: {
    onClearClicked() {
      this.$emit("onClearClicked");
    },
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
    this.config = {
      url: _sPackingService.GetCustomer(),
      title: this.label,
      params: { search: "123", requestID: this.$fun.getUserID() },
    };
  },
};
</script>
