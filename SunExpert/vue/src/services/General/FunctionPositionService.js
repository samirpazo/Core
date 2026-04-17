import Vue from 'vue'

const menu="position/";

export default {

    pagination(dtr){return Vue.prototype.$http.post(menu+"positionfuctions",dtr,{})},

    save(obj,usr){
       
        return Vue.prototype.$http.post(menu+"createfuction",obj,{params:{usrID:usr}});
    }
}