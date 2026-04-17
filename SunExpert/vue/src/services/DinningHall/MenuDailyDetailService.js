import Vue from 'vue'

const menu="dinningHall/menudailydetail/";

export default {

    pagination(dtr){return Vue.prototype.$http.post(menu+"pagination",dtr);},
    save(obj,usr){
        return Vue.prototype.$http.post(menu+"save",obj,{    params:{usr:usr}});
    },
    
} 