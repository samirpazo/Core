<template>
    <div>
        <v-col lg=6 md=6 xs=12 sm=12>
            <s-crud title="Trabajadores" :config=config>

            </s-crud>
        </v-col>
    </div>
</template>
<script>
import signalr from 'signalr'
export default {
  name: 'TimeRealReserve',
  components: {  }, 


  data: () => ({
      config: {
      model: {
        MenuTypeText: "string",
        MealTypeText: "string",
        MntID: "int",
        MltID: "int",
        MlrID: "ID",
      },
    //  service: MenuDailyNoSchedulingService,
      headers: [
          { text: "Trabajador", value: "MealTypeText" ,sortable:false},
        { text: "Area", value: "MenuTypeText" ,sortable:false},   
      ],
    },
   messages:[],
    userName:'',userMessage:''
  }),
  mounted(){

  var connection = $.hubConnection();
this.proxy = connection.createHubProxy('http://localhost:63130/Notification');

this.proxy.on('recibe',(name, message) =>{
 this.messages.push(message)
});

connection.start().done(function() { });

  },
  
  methods: {
   submitCard: function() {
      this.proxy.invoke('envia', 'SIGNALr', 'signalr');
       
      }
  },
  created(){

  }
}
</script>