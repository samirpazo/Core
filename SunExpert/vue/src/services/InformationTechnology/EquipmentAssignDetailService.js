import Service from "../Service";
import Vue from "vue";
const resource = "technology/equipmentAssignDetail/";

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
    list(asgID, requestID) {
        return Service.post(resource + "list", {}, {
            params: { requestID: requestID, asgID: asgID },
        });
    },

};