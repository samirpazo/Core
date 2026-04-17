<!-- <template lang="">
    <v-card>
        <div id="containerIA" v-show="!dialogIA">
            <div id="circleIA" style="position: relative; width: 100%; height: 100%;">
                <button id="manguitoIA" @click="dialogIA = true">
                    <img src="/static/ManguitoIA.png" width="40"/>
                </button>
                <div id="iconIA">
                </div>
            </div>
        </div>
        <div id="containerIADialog" v-show="dialogIA">
            <div id="contentIADialog">
                <div id="headerIADialog" style="padding: 5px; display: flex; align-items: center; flex-direction: row; justify-content: space-between; border-radius: 10px; box-shadow: 0px 2px 2px 0px rgba(0, 0, 0, 0.3); user-select: none; background-color: #fffffff2; backdrop-filter: blur(5px);">
                    <img src="/static/ManguitoIA.png" width="30"/>
                    <div style="display: flex; align-items: center; flex-direction: row; justify-content: space-between; width: 100%; padding: 0px 10px;">
                        <b style="font-size: 14px; letter-spacing: 0.5px;">SunExpert IA</b> 
                        <button style="display: flex; align-items: center; justify-content: center;" @click="dialogIA = false">
                            <i style="font-size: 14px;" class="fas fa-compress-alt"></i>
                        </button>
                    </div>   
                </div>
                <div id="bodyIADialog" style="position: relative; width: 100%; height: 100%; overflow: hidden; background-color: #ffffffc3; backdrop-filter: blur(5px); border-radius: 10px; display: flex; gap: 5px; flex-direction: column; padding: 5px">
                    <div style="flex: 1; border-radius: 10px; overflow-x: hidden; display: flex; flex-direction: column; justify-content: end;">
                        <div id="messagesIADialog" style="overflow-x: hidden; overflow-y: auto; padding: 0px 5px; display: flex; gap: 5px; flex-direction: column;">
                        </div>
                    </div>
                    <div style="background-color: #fffffff2; height: 35px; display: flex; align-items: center; border-radius: 10px; box-shadow: 0px 2px 2px 0px rgba(0, 0, 0, 0.3);">
                        <input :disabled="asking" @keydown.enter="handleEnter" v-model="textUser" type="text" style="width: 100%; height: 100%; border: none; outline: none; padding: 0px 0px 0px 10px; font-size: 14px; border-radius: 10px;"
                            :placeholder="asking ? 'Generando respuesta...' : '¿En que puedo ayudarte?'"
                        ><i class="fas fa-search" style="padding: 0px 10px"></i></input>
                    </div>
                </div>
            </div>
            <div id="iconIADialog">
            </div>
        </div>
        <s-crud
            :config="config"
            title="Programación de Pagos"
            :filter="filter"
            search-input
            add
            edit
            remove
            @addEvent="addNewPays()"
            @save="savePays($event)"
            @rowSelected="rowSelected($event)"
            @EditEvent="rowSelected($event)"
            @removed="removedPays()"
        >
            <template v-slot:filter>
                <v-container>
                    <v-row style="margin-bottom: 5px;">
                        <v-col>
                            <s-text
                                label="Cuenta"
                                v-model="filter.PsgAccount"
                            ></s-text>
                        </v-col>
                        <v-col>
                            <s-date
                                v-model="filter.PsgDateDesde"
                                label="Fecha Desde"
                            ></s-date>
                        </v-col>
                        <v-col>
                            <s-date
                                v-model="filter.PsgDateHasta"
                                label="Fecha Hasta"
                            ></s-date>
                        </v-col>
                    </v-row>
                </v-container>
            </template>
            <template v-slot="props">
                <v-container>
                    <v-row>
                        <v-col style="font-weight: bold; font-size: 20px;">POR PROGRAMAR PAGO</v-col>   
                    </v-row>
                    <v-row >                                        
                         <v-col cols="12">
                            <v-data-table
                                dense
                                fixed-header=""
                                :items="itemsSearch"
                                :headers="headersSearch"
                                :items-per-page="5"
                            >
                            <template v-slot:item.AsgAction="{ item }">
                                <v-btn
                                color="primary"
                                x-small
                                @click="AsgAddCard(item)"
                                block
                                >
                                <v-icon small>mdi-calendar-plus</v-icon>
                                </v-btn>
                            </template>
                            </v-data-table>
                        </v-col>
                    </v-row>
                    <hr style="margin: 20px 0px;">
                    <v-row>
                        <v-col style="font-weight: bold; font-size: 20px;">PROGRAMADOS</v-col>   
                    </v-row>
                    <v-row >
                        <v-col sm="3">
                            <s-date
                                v-model="props.item.PsgDate"
                                label="Fecha"
                            ></s-date>
                        </v-col>
                        <v-col sm="3">
                            <s-text
                                label="Cuenta"
                                v-model="props.item.PsgAccount"
                            ></s-text>
                        </v-col>
                    </v-row>
                    <v-row >                                        
                         <v-col cols="12">
                            <v-data-table
                                dense
                                fixed-header=""
                                :items="filtereditemsScheduled"
                                :headers="headersScheduled"
                                :items-per-page="5"
                            >
                            <template v-slot:item.AsgActionScheduled="{ item }">
                                <v-btn
                                color="error"
                                x-small
                                @click="AsgDeleteCard(item)"
                                block
                                >
                                <v-icon small>mdi-calendar-remove</v-icon>
                                </v-btn>
                            </template>
                            </v-data-table>
                        </v-col>
                    </v-row>
                    <hr style="margin: 20px 0px;">
                </v-container>
            </template>
        </s-crud>
    </v-card>
</template>

<script>

import SText from '../../../components/Utils/SText.vue';
import PaymentScheduling from '@/services/Treasury/PaymentScheduling';
import axios from "../../../services/Service";

export default {
    components: {
        SText
    },
    data() {
        return {
            asking: false,
            dialogIA: false,
            apiKey: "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",
            textUser: "",
            dataRemove: {},
            PsgId: 0,
            PsgIdRemove: 0,
            filterUsers: {
                searchText: ""
            },
            filter: {
                PsgAccount: "",
                PsgDateDesde: "",
                PsgDateHasta: ""
            },
            config: {
                service: PaymentScheduling,
                model: {
                    PsgId: "ID",
                    PsgDate: "date",
                },
                headers: [
                    { text: "ID", value: "PsgId" },
                    { text: "Fecha", value: "PsgDate" },
                    { text: "Monto", value: "PsgAmount" },
                    { text: "Cuenta", value: "PsgAccount" },
                    { text: "Semana", value: "PsgWeek" },
                ]
            },
            headersSearch: [
				// { text: "ID", value: "RcfID" },
				{ text: "Cod", value: "PrdCardCodeRc" },
				{ text: "Proveedor", value: "PrdCardNameRc" },
				{ text: "Guia", value: "RcfNumberReferralGuide" },
				{ text: "Monto", value: "AsgAmount" },
				{ text: "Semana", value: "PsgWeek" },
				{ text: "Nave", value: "TypeShipName" },
				{ text: "Acción", value: "AsgAction", width: 100, align: "center" },
			],
            headersScheduled: [
                // { text: "ID", value: "RcfID" },
				{ text: "Cod", value: "PrdCardCodeRc" },
				{ text: "Proveedor", value: "PrdCardNameRc" },
				{ text: "Guia", value: "RcfNumberReferralGuide" },
				{ text: "Monto", value: "AsgAmount" },
				{ text: "Semana", value: "PsgWeek" },
				{ text: "Nave", value: "TypeShipName" },
                { text: "Acción", value: "AsgActionScheduled", width: 100, align: "center" },
            ],
            itemsSearch: [
                // {
                //     RcfID: 9856,
                //     PrdCardCodeRc: "PP20604284865",
                //     PrdCardNameRc: "EXPORTACIONES & IMPORTACIONES AGRICOLA DEL VALLE SOCIEDAD ANONIMA CERRADA",
                //     RcfNumberReferralGuide: "5524-84356",
                //     AsgAmount: "5000.00",
                //     PsgWeek: "43",
                //     TypeShip: "1",
                // },
                // {
                //     RcfID: 9854,
                //     PrdCardCodeRc: "PP00003222111",
                //     PrdCardNameRc: "HUAMAN CRUZ ERMILDO",
                //     RcfNumberReferralGuide: "1231-23123",
                //     AsgAmount: "6000.00",
                //     PsgWeek: "43",
                //     TypeShip: "1",
                // }
            ], //Listado
            itemsScheduled: [], //Listado Programados
            AsgAction: "",
            AsgActionScheduled: "",
        }
    },
    methods: {
        markdownToHTML(inputText) {
        let sections = inputText.split(/###\s*/).filter(Boolean);

        let formattedSections = sections.map((section) => {
            section = section.replace(/\*\*(.*?)\*\*/g, '<b>$1</b>');

            section = section.replace(/-\s*(.*?)(?=\n|$)/g, '<li>$1</li>');

            section = section.replace(/([^\n]+(?:-\s[^\n]+)+)/g, (match) => {
                const listItems = match.split(' - ').map(item => `<li>${item.trim()}</li>`).join('');
                return `<ul>${listItems}</ul>`;
            });

            return section;
        });

        return formattedSections.join('<br>'); 
        },
        async handleEnter() {
            if(this.asking) return;
            if (this.textUser.trim() === "") return;
            // console.log("Pregunta enviada:", this.textUser);
            this.asking = true;

            let messageUser = `
            <div class="userMessage">
                <p>${this.textUser}</p>
            </div>
            `
            document.getElementById("messagesIADialog").innerHTML += messageUser;

            let messageIA = this.textUser;

            this.textUser = "";

            const context = "Eres un asistente virtual llamado SunExpert IA y trabajas para Sunshine Export SAC.";

            let data = {
                model: 'gpt-4o-mini',
                messages: [
                    { role: 'system', content: context },
                    { role: 'user', content: messageIA }
                ],
                temperature: 0.7,
            };

            try {
                let response = await axios.post('https://api.openai.com/v1/chat/completions', data, {
                    headers: {
                        'Content-Type': 'application/json',
                        Authorization: `Bearer ${this.apiKey}`,
                    },
                });

                console.log(response);

                let respuesta = response.data.choices[0].message.content;

                let formattedRespuesta = this.markdownToHTML(respuesta);

                let messageIA = `
                <div class="iaMessage">
                    <div>${formattedRespuesta}</div>
                </div>
                `
                document.getElementById("messagesIADialog").innerHTML += messageIA;

                this.asking = false;
            } catch (error) {
                console.error(error.response ? error.response.data : error.message);
            }
        },
        savePays(item){
            item.UsrCreateID = this.$fun.getUserID()
            
            item.PsgAmount = this.itemsScheduled.reduce((sum, item) => {
                return sum + parseFloat(item.AsgAmount);
            }, 0);

            if(item.PsgAccount.length < 8){
                this.$fun.alert("El campo Cuenta debe tener minimo 8 caracteres","warning");
                return;
            }

            if(this.itemsScheduled.length == 0){
                this.$fun.alert("Seleccione Pagos","warning");
                return;
            }

            this.itemsScheduled.forEach(item => {item.UsrCreateID = this.$fun.getUserID();});

            item.itemsDetail = this.itemsScheduled;

            item.save();
        },
        rowSelectedRemove(item) {
            this.PsgIdRemove = item.PsgId;
            
            PaymentScheduling.GetItemsPays(this.PsgIdRemove, this.$fun.getUserID())
            .then((r) => {               
                if (r.status == 200) { 
                    item.itemsDetail = r.data;
                    // console.log("item",item);
                    this.savePaysRemove(this.dataRemove);                  
                }
            });
        },
        savePaysRemove(item){
            item.SecStatus = 0;
            item.itemsDetail.forEach((detail) => {detail.SecStatus = 0;});

            PaymentScheduling
                .save(item, this.$fun.getUserID())
                .then(resp => {
                    if (resp.status == 200) {
                        this.$fun.alert("Eliminado correctamente", "success");
                        PaymentScheduling.listPays(this.$fun.getUserID())
                        .then((r) => {             
                            if (r.status == 200) { 
                                this.itemsSearch = r.data;         
                            }
                        });
                        return;
                    }
                })
        },
        addNewPays() {
            this.itemsScheduled = [];
            PaymentScheduling.listPays(this.$fun.getUserID())
            .then((r) => {           
                if (r.status == 200) { 
                    this.itemsSearch = r.data;         
                }
            });
        },
        removedPays() {
            this.rowSelectedRemove(this.dataRemove);
        },
        rowSelected(item) {
            if(item.length > 0 ){
                this.dataRemove = { ...item[0]};
                this.PsgId = item[0].PsgId;
                PaymentScheduling.GetItemsPays(this.PsgId, this.$fun.getUserID())
                .then((r) => {               
                    if (r.status == 200) {
                        this.itemsScheduled = r.data;                       
                    }
                });
            }
        },
        AsgAddCard(row) {
            this.itemsSearch.splice(this.itemsSearch.indexOf(row), 1);
            this.itemsScheduled.push(row);
        },
        AsgDeleteCard(row) {
            if(row.PsgDId == null){
                this.itemsScheduled.splice(this.itemsScheduled.indexOf(row), 1);
                this.itemsSearch.push(row);
            }else{
                const index = this.itemsScheduled.indexOf(row);
                if (index !== -1) {
                    this.itemsScheduled[index].SecStatus = 0;
                }
            }
        },
        // llama(){
        //     PaymentScheduling.sapLoginNew( this.$fun.getUserID() )
        //     .then((r) => {
        //         console.log("res", r);
        //     })
        // },
        // llama2(){
        //     PaymentScheduling.loadSapNew( this.$fun.getUserID() )
        //     .then((r) => {
        //         console.log("res", r);
        //     })
        // }
    },
    computed: {
    filtereditemsScheduled() {
        return this.itemsScheduled.filter(item => item.SecStatus !== 0);
        },
    },
    created() {
        PaymentScheduling.listPays(this.$fun.getUserID())
        .then((r) => {             
            if (r.status == 200) { 
                this.itemsSearch = r.data;         
            }
        });
    }
}

</script>

<style>

.iaMessage div, .userMessage p{
    background: #fffffff2;
    width: 80%;
    border-radius: 10px;
    padding: 5px;
    margin: 0px;
}

.userMessage{
    display: flex;
    justify-content: flex-end;
    width: 100%;
}

.iaMessage{
    display: flex;
    justify-content: flex-start;
    width: 100%;
}

#containerIADialog{
    position: fixed; 
    bottom: 35px; 
    right: 10px;
    width: 300px; 
    height: 450px; 
    overflow: hidden;
    border-radius: 10px;
    z-index: 10;
    box-shadow: 3px 5px 5px 0px rgba(0, 0, 0, 0.3);
}

#iconIADialog {
    position: absolute;
    left: -50%;
    top: -50%;
    width: 800px;
    height: 800px;
    margin: auto;
    padding: 3px;
    border-radius: 50%;
    background: linear-gradient(0deg, #f7ba2b, #ea5358);
    animation: rotateGradient 2s linear infinite;
}

#containerIA{
    position: fixed; 
    bottom: 35px; 
    right: 10px;
    width: 60px; 
    height: 60px; 
    border-radius: 50%;
    overflow: hidden;
}
#iconIA {
    position: absolute;
    width: 60px;
    height: 60px;
    border-radius: 50%;
    top: 0;
    left: 0;
    display: flex; 
    justify-content: center; 
    align-items: center;
    padding: 3px;
    background: linear-gradient(0deg, #f7ba2b, #ea5358);
    animation: rotateGradient 2s linear infinite;
}

@keyframes rotateGradient {
    0% {
        transform: rotate(0deg);
    }
    100% {
        transform: rotate(360deg);
    }
}

#contentIADialog {
    width: 290px;
    height: 440px;
    overflow: hidden;
    display: flex;
    flex-direction: column;
    gap: 5px;
    border-radius: 10px; 
    position: absolute;
    top: 5px;
    left: 5px;
    z-index: 10;
    padding: 2px;
}

#manguitoIA {
    width: 54px;
    height: 54px;
    display: flex;
    justify-content: center;
    align-items: center;
    background-color: #ffffff80;
    backdrop-filter: blur(5px);
    border-radius: 50%; 
    cursor: pointer;
    position: absolute;
    top: 3px;
    left: 3px;
    z-index: 10;
}
</style> -->

<!-- <template>
  <div id="app">
    <video ref="video" autoplay muted playsinline style="display: none;"></video>
    <canvas ref="canvas" width="640" height="480"></canvas>
    <div style="margin-top: 10px; font-size: 20px;">Puntaje: {{ score }}</div>
  </div>
</template>

<script>
import { Hands } from '@mediapipe/hands';
import { Camera } from '@mediapipe/camera_utils';

export default {
  data() {
    return {
      ctx: null,
      ducks: [],
      fingerPos: { x: 0, y: 0 },
      camera: null,
      duckImage: null,
      fingerImage: null,
      score: 0,
    };
  },
  mounted() {
    Promise.all([this.loadDuckImage(), this.loadFingerImage()]).then(() => {
        this.initCanvas();
        this.initMediaPipe();
    });
  },
  methods: {
    async loadDuckImage() {
      return new Promise((resolve) => {
        const img = new Image();
        img.src = '/static/ManguitoIA.png'; // Asegúrate de tener esta imagen en /public
        img.onload = () => {
          this.duckImage = img;
          resolve();
        };
      });
    },
    async loadFingerImage() {
        return new Promise((resolve) => {
            const img = new Image();
            img.src = '/static/logoSunDrive.png'; // pon la imagen en /public
            img.onload = () => {
            this.fingerImage = img;
            resolve();
            };
        });
    },
    initCanvas() {
      const canvas = this.$refs.canvas;
      this.ctx = canvas.getContext('2d');
      this.spawnDucks();
      this.animate();
    },
    spawnDucks() {
      const count = Math.floor(Math.random() * 4) + 3; // entre 3 y 6
      for (let i = 0; i < count; i++) {
        this.ducks.push({
          x: Math.random() * (640 - 60),
          y: Math.random() * (480 - 60),
          size: 60,
          vx: (Math.random() - 0.5) * 2, // velocidad x
          vy: (Math.random() - 0.5) * 2, // velocidad y
        });
      }
    },
    updateDuckPositions() {
      this.ducks.forEach((duck) => {
        duck.x += duck.vx;
        duck.y += duck.vy;

        // Rebote en bordes
        if (duck.x <= 0 || duck.x + duck.size >= 640) duck.vx *= -1;
        if (duck.y <= 0 || duck.y + duck.size >= 480) duck.vy *= -1;
      });
    },
    drawScene() {
      const ctx = this.ctx;
      ctx.save();

      ctx.clearRect(0, 0, 640, 480);

      ctx.translate(640, 0);
      ctx.scale(-1, 1);

      this.updateDuckPositions();

      // Dibujar patos
      this.ducks.forEach((duck) => {
        if (this.duckImage) {
          ctx.drawImage(this.duckImage, duck.x, duck.y, duck.size, duck.size);
        }
      });

      // Dedo índice
      // Dedo índice como imagen
        if (this.fingerImage) {
            ctx.drawImage(this.fingerImage, this.fingerPos.x - 20, this.fingerPos.y - 20, 40, 40);
        }

      // Colisión
      const nuevosDucks = [];
      this.ducks.forEach((duck) => {
        const dx = duck.x + duck.size / 2 - this.fingerPos.x;
        const dy = duck.y + duck.size / 2 - this.fingerPos.y;
        const distance = Math.sqrt(dx * dx + dy * dy);
        if (distance > duck.size / 2) {
          nuevosDucks.push(duck);
        } else {
          this.score++;
          // Aquí podrías reproducir sonido si quieres
        }
      });
      this.ducks = nuevosDucks;

      if (this.ducks.length === 0) {
        this.spawnDucks();
      }

      ctx.restore();
    },
    animate() {
      requestAnimationFrame(this.animate);
      this.drawScene();
    },
    initMediaPipe() {
      const video = this.$refs.video;

      const hands = new Hands({
        locateFile: (file) => `https://cdn.jsdelivr.net/npm/@mediapipe/hands/${file}`,
      });

      hands.setOptions({
        maxNumHands: 1,
        modelComplexity: 1,
        minDetectionConfidence: 0.7,
        minTrackingConfidence: 0.5,
      });

      hands.onResults((results) => {
        if (results.multiHandLandmarks && results.multiHandLandmarks.length > 0) {
          const indexFinger = results.multiHandLandmarks[0][8];
          this.fingerPos = {
            x: indexFinger.x * 640,
            y: indexFinger.y * 480,
          };
        }
      });

      this.camera = new Camera(video, {
        onFrame: async () => {
          await hands.send({ image: video });
        },
        width: 640,
        height: 480,
      });

      this.camera.start();
    },
  },
  beforeDestroy() {
    if (this.camera) {
      this.camera.stop();
    }
  },
};
</script>

<style>
canvas {
  border: 2px solid #000;
}
</style> -->

<template>
  <InstructionPDF />
</template>

<script>
import InstructionPDF from '../../Management/Instruction/New/InstructionPDF.vue';

export default {
  components: {
    InstructionPDF,
  },
};
</script>