import Service from "../Service";
const resource = "MngRoomReservation/";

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

    list(filter, requestID) {
        return Service.post(resource + "list", filter, {
          params: { requestID: requestID },
        });
    },
};