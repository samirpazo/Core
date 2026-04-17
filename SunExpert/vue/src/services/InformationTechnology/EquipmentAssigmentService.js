import Service from "../Service";
const resource = "equipmentassignament/";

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

    search(parameters, requestID) {
        return Service.post(resource + "search", parameters, {
            params: { requestID: requestID },
        });
    },

    deliverycharge(parameters, requestID) {
        return Service.post(resource + "deliverycharge", parameters, {
            params: { requestID: requestID },
        });
    },

};