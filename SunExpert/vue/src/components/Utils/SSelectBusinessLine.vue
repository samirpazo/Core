<template>
  <div style="padding-top:-2px;margin-top:-2px;">
    <template v-if="check == false && radio == false && checkList == false && multiple == false">
      <s-select-generic autocomplete itemtext="GenDescription" itemvalue="GenID" id="GenDescription" :value="value"
        @input="input($event)" :config="config" :label="label" :return-object=returnObject placeholder="Selecciona área"
        :full="full" :text="text" :clearable=clearable :disabled="disabled">
      </s-select-generic>
    </template>


    <div v-if="checkList || multiple">
      <v-select multiple v-model="selected" :items="items" item-text="GenDescription" item-value="GenID"
        :return-object="returnObject" :label="label" :clearable="clearable" :disabled="disabled" :readonly="readonly"
        hide-details @input="input($event)">
        <template v-slot:selection="{ item, index }">
          <v-chip v-if="index < 1" x-small class="" color="teal" label outlined>
            <span class="text-truncate d-inline-block" style="max-width: 120px;">
              {{ item.GenDescription }}
            </span>
          </v-chip>
          <span v-else-if="index === 1" class="grey--text text--darken-1">
            +{{ selected.length - 1 }}
          </span>
        </template>
      </v-select>
    </div>
  </div>
</template>

<script>
import _sGenericService from "./../../services/General/GenericService";
export default {
  name: "",
  components: {},
  props: {
    clearable: {
      type: Boolean,
      default: false,
    },
    cceID: {
      type: Number,
      default: 0,
    },
    noDefault: {
      type: Boolean,
      default: false,
    },
    value: null,
    text: { type: String, default: "" },
    label: {
      type: String,
      default: "Linea de Negocio",
    },
    returnObject: {
      type: Boolean,
      default: false,
    },
    centercost: {
      type: Boolean,
      default: false,
    },
    full: {
      type: Boolean,
      default: true,
    },
    disabled: {
      type: Boolean,
      default: false,
    },
    check: {
      type: Boolean,
      default: false,
    },
    radio: {
      type: Boolean,
      default: false,
    },
    checkList: {
      type: Boolean,
      default: false,
    },
    multiple: {
      type: Boolean,
      default: false,
    },
    readonly: {
      type: Boolean,
      default: false,
    },
  },
  watch: {
    value(value) {
      this.item = value;
      // console.log(this.item)
    },
    cceID() {
      this.config.params.CceID = this.cceID
      this.config.params.AllLine = this.allline

      this.loadData();
    },
    // 🔧 WATCHER MEJORADO PARA SELECTED
    selected: {
      handler(newValue) {
        if (this.multiple || this.checkList || this.check) {
          //console.log("Selected changed:", newValue);
          this.emitMultipleValue(newValue);
        } else {
          // Para selección única
          let foundItem = this.items.find((x) => x[this.id] == newValue);
          if (!this.returnObject) {
            this.$emit("input", newValue);
          } else {
            this.$emit("input", foundItem);
          }
        }
      },
      deep: true, // 🔑 Importante para detectar cambios en arrays
      immediate: false,
    },
  },
  methods: {
    input(val) {
      this.$emit("input", val);
    },

    emitMultipleValue(value) {
      if (!this.returnObject) {
        // Emitir como JSON string para compatibilidad
        const strObj = JSON.stringify(value);
        this.$emit("input", strObj);
      } else {
        // Emitir objetos completos
        const objValues = value.map((val) => this.items.find((x) => x[this.id] === val)).filter(Boolean);
        this.$emit("input", objValues);
      }
    },

    loadData() {
      this.$http.post(this.config.url, {}, { params: this.config.params }).then((r) => {
        if (r.status == 200) {
          this.items = r.data;
          // console.log(this.items)
          // this.$emit("change", this.items);
          // if (first || ((this.text != null || this.text != "") && !this.textNull)) {
          //   if (!this.returnObject)
          //     this.value = this.items.length > 0 ? this.items[0][this.itemvalue] : this.value;
          //   else {
          //     this.value = this.items.length > 0 ? this.items[0] : this.value;
          //   }
          //   this.$emit("input", this.value);
          // }
        }
      });
    }

  },
  data: () => ({
    item: 0,
    selected: [],
    val: '',
    items: [],
    config: {},
    allline: 0,
  }),

  created() {

    if (this.$fun.hasSpecialPermission('AllLine')) {
      this.allline = 1;
    }
    //console.log("this.cceid",this.CceID);
    this.config = {
      url: _sGenericService.getUrlSearchBusinessLine(),
      title: this.label,
      params: { search: '', CceID: this.cceID, requestID: this.$fun.getUserID(), AllLine: this.allline }
    }

    // this.loadData();
    // console.log("this.allline permits", this.allline)
    // console.log("permiso de allline", this.$fun.hasSpecialPermission('AllLine'))
  }

}

</script>
