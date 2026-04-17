import Vue from 'vue'

const menu="position/";

export default {

    pagination(dtr){
        return Vue.prototype.$http.post(menu+"workingconditions",dtr);},

    save(obj,usr){
       
        return Vue.prototype.$http.post(menu+"createworkingconditions",obj,{params:{usrID:usr}});
    }
}