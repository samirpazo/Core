import Vue from 'vue'

const menu="position/";

export default {

    pagination(dtr){
        return Vue.prototype.$http.post(menu+"profilecompetition",{},
    {params:{pstid:dtr.filter.PstID,grpid:1086}});},

    save(obj,usr){
       
        return Vue.prototype.$http.post(menu+"createprofile",obj,{params:{usrID:usr}});
    }
}