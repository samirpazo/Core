import Service from "../Service";
import Vue from "vue";
const resource = "physicalitem/";

export default {
    save(cmp, requestID) {
        return Service.post(resource + "save", cmp, {
            params: { requestID: requestID },
        });
    },

    pagination(parameters, requestID) {
        alert('ss');
        return Service.post(resource + "pagination", parameters, {
            params: { requestID: requestID },
        });
    },
    find(extSerie, requestID) {
        return Service.post(resource + "find", {}, {
            params: { requestID: requestID, extSerie: extSerie },
        });
    },

};