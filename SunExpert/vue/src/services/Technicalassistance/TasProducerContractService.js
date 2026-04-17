import Service from "../Service";
const resource = "TasProducerContract/";
import Vue from "vue";


export default {
    save(cmp, requestID) {
        return Service.post(resource + "save", cmp, {
            params: { requestID: requestID },
        });
    },

    pagination(parameters, requestID) {
        return Service.post(resource + "pagination", parameters, {
            params: { requestID: requestID },
        });
    },

    getUrllistProducerFarmLot() {
        return Vue.prototype.$http.defaults.baseURL + "/TasProducerContract/listProducerFarmLot";
    },

};