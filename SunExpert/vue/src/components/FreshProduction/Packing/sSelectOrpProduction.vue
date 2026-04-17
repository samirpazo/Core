<template
  ><div style="padding-top:-2px;margin-top:-2px;">
    <v-label
      ><b>{{ label }}</b></v-label
    >
    <s-select-generic
      autocomplete
      :autofocus="autofocus"
      class="text"
      itemvalue="UwoOrderPID"
      :disabled="disabled"
      :value="value"
      id="UwoOrderPID"
      itemtext="UwoOrderPFull"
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
    uwoCustomerID: {
      type: String,
      default: "",
    },
    typeCultive: {
      type: Number,
      default: 0,
    },
  },
  watch: {
    text() {},
    value(value) {
      this.item = value;
    },
    uwoCustomerID() {
      if (this.uwoCustomerID != 0) {
        this.config.params.UwoCustomerID = this.uwoCustomerID;
      }
    },
    typeCultive() {
      if (this.typeCultive != 0) {
        this.config.params.TypeCultive = this.typeCultive;
      }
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
      url: _sPackingService.GetOrderProduction(),
      title: this.label,
      params: {
        UwoCustomerID: "",
        TypeCultive: 0,
        search: "",
        requestID: this.$fun.getUserID(),
      },
    };
  },
};
</script>
