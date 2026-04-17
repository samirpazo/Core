import Vue from 'vue'

const menu="position/";

export default {

    pagination(dtr){
        return Vue.prototype.$http.post(menu+"profileexperience",{},
    {params:{pstid:dtr.filter.PstID}});},

    save(obj,usr){
       
        return Vue.prototype.$http.post(menu+"createprofile",obj,{params:{usrID:usr}});
    }
}