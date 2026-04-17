<template>
  <div class="node-container">
    <dept-box
      :managerNameView="managerNameView"
      :department-data="node"
      :level="level"
      :type="'column'"
    ></dept-box>
    <div
      v-if="node.children && node.children.length > 0"
      class="children-container"
    >
      <org-node
        v-for="child in node.children"
        :key="child.value"
        :node="child"
        :managerNameView="managerNameView"
      ></org-node>
    </div>
  </div>
</template>

<script>
import DeptBox from "./OrgBox";

export default {
  name: "OrgNode",
  components: { DeptBox },
  props: {
    node: { type: Object, required: true },
    managerNameView: { type: Boolean, required: true },
  },
};
</script>

<style scoped>
.node-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  margin: 0 10px; /* Espacio entre nodos */
}

.children-container {
  display: flex;
  flex-direction: row;
  margin-top: 20px; /* Espacio entre padres e hijos */
}
</style>
