<template>
  <div>
    <v-card dense>
      <v-card-title class="text-h7" style="font-weight: bold">
        <v-row justify="center">
          <v-col cols="6" class="d-flex justify-center">
            <span>IZQUIERDA</span>
          </v-col>
          <v-col cols="6" class="d-flex justify-center">
            <span>DERECHA</span>
          </v-col>
        </v-row>
      </v-card-title>
      <v-card-text>
        <v-row justify="center">
          <v-col cols="12" class="d-flex justify-center">
            <div style="position: relative; display: inline-block">
              <v-img
                lazy-src="@/assets/hands1.png"
                max-height="400"
                max-width="700"
                src="@/assets/hands1.png"
                class="d-flex justify-center align-center"
              />
              <div
                v-for="(finger, index) in fingers"
                :key="index"
                class="finger"
                :style="{
                  position: 'absolute',
                  top: finger.position.top,
                  left: finger.position.left,
                  cursor: 'pointer',
                  width: '30px',
                  height: '30px',
                  borderRadius: '50%',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  fontWeight: 'bold',
                  color: 'black',
                  transition: 'background-color 0.3s',
                }"
              >
                <v-btn
                  :style="{
                    backgroundColor:
                      selectedFinger === index
                        ? 'orange'
                        : finger.isActive
                        ? '#53f773'
                        : finger.isInBiometric && !finger.isInDB
                        ? 'orange'
                        : 'transparent',
                    width: '10px',
                    height: '30px',
                    minWidth: '10px',
                    borderRadius: '50%',
                  }"
                  @mouseover="highlightFinger(index)"
                  @mouseleave="resetHighlight"
                  @click="selectFinger(index)"
                  :disabled="!enabled"
                >
                  <!-- Número de la huella -->
                  {{ index + 1 }}
                </v-btn>
              </div>
            </div>
          </v-col>
        </v-row>
        <v-row justify="center" class="mt-4">
          <v-col cols="12" class="d-flex justify-center">
            <v-chip color="#53f773" class="mr-2">Huella activa</v-chip>
            <v-chip color="orange" class="mr-2">Huella eliminada en el sistema</v-chip>
          </v-col>
        </v-row>
      </v-card-text>
    </v-card>
  </div>
</template>

<script>
export default {
  name: "FingerprintDisplay",
  props: {
    fingers: {
      type: Array,
      required: true
    },
    enabled: {
      type: Boolean,
      default: true
    }
  },
  data() {
    return {
      selectedFinger: null
    };
  },
  methods: {
    highlightFinger(index) {
      this.selectedFinger = index;
    },
    resetHighlight() {
      this.selectedFinger = null;
    },
    selectFinger(index) {
      this.selectedFinger = index;
      this.$emit('finger-selected', index);
    }
  }
};
</script>