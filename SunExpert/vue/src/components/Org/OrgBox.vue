<template>
  <div id="dept-box">
    <template v-if="departmentData">
      <template>
        <div
          v-if="departmentData.nName != '' || departmentData?.name == null"
          class="department"
          :id="'ID_' + departmentData.value"
          :class="[type, { worker: managerNameView }]"
          :style="{
            position: 'absolute',
            left: departmentData.x + 'px',
            top: departmentData.y + 'px',
          }"
        >
          <div
            class="level_indicator"
            :style="{ backgroundColor: '#000000' }"
          ></div>
          <template>
            <div class="name1" v-html="departmentData?.name"></div>
            <div class="name_manager" v-if="managerNameView">
              {{ departmentData.Workers }}
            </div>
          </template>
        </div>
        <div
          v-else
          class="line"
          :id="'ID_' + departmentData.value"
          :class="[type, { worker: managerNameView }]"
        >
          <div class="linev" :class="[{ worker: managerNameView }]"></div>
        </div>
      </template>
    </template>
  </div>
</template>
<script>
export default {
  name: "dept-box",
  props: {
    departmentData: {
      type: Object,
      default: null,
    },
    managerNameView: false,
    type: { type: String, default: "" },
  },
  data: function() {
    return {
      processedData: null, // Datos procesados con nodos ficticios
    };
  },
  mounted() {
    if (this.departmentData) {
      const levelDifference =
        this.departmentData.level - this.departmentData.parent?.level;

      if (levelDifference > 1) {
        // Crear nodos ficticios
        let fakeParent = { ...this.departmentData };
        fakeParent.isFake = true;

        let currentParent = fakeParent;
        for (let i = 1; i < levelDifference; i++) {
          const newFakeParent = {
            value: `fake_${i}_${this.departmentData.value}`,
            name: "Ficticio",
            level: this.departmentData.parent.level - i,
            isFake: true,
            parent: currentParent,
          };
          currentParent.children = [newFakeParent];
          currentParent = newFakeParent;
        }

        currentParent.children = [this.departmentData];
        this.processedData = fakeParent;
      } else {
        this.processedData = this.departmentData;
      }
    }
  },
};
</script>
<style scoped>
.worker {
  height: 120px !important;
}

.down-icon1 {
  width: 20px;
  height: auto;
  margin: 3px 0px 0px 0px;
}

.profile {
  width: 55px;
  max-height: 55px;
  display: block;
  margin: auto;
  border-radius: 30px;
}

.active_department {
  background-color: yellow !important;
  color: black !important;
}

.arrow {
  font-size: 30px;
  position: relative;
  bottom: 0px;
  right: 0px;
  margin: -8px;
}

.down {
  cursor: zoom-in;
}

.up {
  cursor: zoom-out;
}

.view_button {
  font-size: 24px;
  position: absolute;
  top: 0px;
  right: 0px;
  margin: 0px;
  color: black;
}

.linev {
  width: 120px;
  height: 60px;
  border-left: 2px solid rgb(180, 180, 180);
  border-right: 0px solid rgb(180, 180, 180);
  position: absolute;
  margin-left: -3px;
  top: 0;
  left: 52%;
}

.line {
  width: 120px;
  height: 60px;
  margin: 40px 50px 5px 0px;
  /* Increased margin to give more space */
  text-align: center;
  font-size: 11px;
  vertical-align: middle;
  display: flex;
  border-radius: 3px;
  align-items: center;
  cursor: pointer;
  box-sizing: border-box;
  -moz-box-sizing: border-box;
  -webkit-box-sizing: border-box;
  background-color: white;
  margin-left: auto;
  margin-right: auto;
  padding: 2px 2px;
  position: relative;
}

.department {
  --dept-width: 70px; /* Variable para el ancho base */
  --dept-height: 50px; /* Variable para el alto base */
  --dept-margin-top: 5px; /* si se mueve esto ir a Drawlines.vue y modificar linea 102 valor entre () */
  --dept-margin-bottom: 2px;
  /* Espaciado adicional deseado entre nodos*/
  --dept-font-size: 5px;
  --dept-padding: 0.5px;

  width: var(--dept-width);
  height: var(--dept-height);
  border: 1px solid rgb(180, 180, 180);
  margin: var(--dept-margin-top) 0px var(--dept-margin-bottom) 0px;
  text-align: center;
  font-size: var(--dept-font-size);
  vertical-align: middle;
  display: flex;
  flex-direction: column;
  justify-content: center;
  border-radius: 3px;
  align-items: center;
  cursor: pointer;
  box-sizing: border-box;
  background-color: white;
  margin-left: auto;
  margin-right: auto;
  padding: var(--dept-padding);
  position: relative;
}

.manager_photo {
  width: 180px;
  height: 60px;
  margin-top: 20px;
}

.invisible {
  visibility: hidden;
}

.level_indicator {
  position: absolute;
  height: calc(
    var(--dept-height) * 0.03
  ); /* Ejemplo: 3% de la altura del nodo */
  min-height: 3px; /* Mínimo para visibilidad */
  width: calc(
    var(--dept-width) - 20px
  ); /* Ancho del nodo menos un pequeño margen */
  right: 10px;
  top: calc(var(--dept-padding) + 2px); /* Basado en el padding superior */
  border-radius: 5px;
}

.textdiv {
  width: calc(
    var(--dept-width) - (2 * var(--dept-padding))
  ); /* Ancho del nodo menos padding total */
  height: auto;
  position: relative;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
}

.column {
  margin-top: 1px;
  margin-bottom: 0px;
}

.staff,
.staff_column {
  margin: 2px 80px 2px 80px;
}

.staff_child {
  margin: 2px 80px 2px 100px;
}

.name,
.name1,
.name2 {
  text-align: center;
  overflow-wrap: break-word;
  min-width: 1%;
  width: calc(
    var(--dept-width) - (2 * var(--dept-padding)) - 10px
  ); /* Ancho del textdiv menos un pequeño margen */
  display: inline-block;
  position: static;
  margin-bottom: 5px;
}

.name1 {
  font-weight: bold;
}

.name2 {
  top: 14px;
}

.name_manager {
  text-align: center;
  overflow-wrap: break-word;
  width: calc(var(--dept-width) - (2 * var(--dept-padding)) - 20px);
  color: grey;
  font-size: calc(var(--dept-font-size) - 1px); /* Ligeramente más pequeño */
}

.hidden_dept {
  position: absolute;
  bottom: 10px;
  right: 1px;
  width: 140px;
  background-color: white;
  color: red;
  font-size: 12px;
  padding: 0px 2px;
  border-radius: 4px;
}

.ppl_count {
  position: absolute;
  bottom: 1px;
  left: 1px;
  background-color: white;
  color: grey;
  font-size: 12px;
  padding: 0px 2px;
  border-radius: 4px;
}

.hidden_parents,
.hidden_parents1 {
  position: absolute;
  top: -24px;
  left: 78px;
  font-size: 24px;
  color: grey;
}

.hidden_parents1 {
  left: 50px;
}
</style>
