<template>
  <div>
    <h1>{{ msg }}</h1>
  </div>
</template>
<script>
export default {
  name: "",
  components: {},
  props: {},
  data: () => ({
    msg: "¡Hola, fanáticos de Tableau!",

    opciones: {
      hideTabs: verdadero,
    },
  }),
};
</script>
