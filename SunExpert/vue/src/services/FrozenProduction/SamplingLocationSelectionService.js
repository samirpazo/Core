import Service from "../Service";
import Vue from "vue";
const resource = "samplinglocationselection/";

export default {
    save(prd, requestID) {
        return Service.post(resource + "save", prd, {
            params: { requestID: requestID },
        });
    },

    pagination(parameters, requestID) {
        return Service.post(resource + "pagination", parameters, {
            params: { requestID: requestID },
        });
    },

    list(obj, requestID) {
        return Service.post(resource + "list", obj, {
            params: { requestID: requestID },
        });
    },

    GetUrllistVariaty() {
        return Vue.prototype.$http.defaults.baseURL + "/samplinglocation/list";
    },

};