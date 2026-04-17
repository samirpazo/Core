import Service from "../Service";

const resource = "sciresap/";

export default {
    pagination(dtr, requestID) {
        return Service.post(resource + "pagination", dtr, {
            params: { requestID: requestID },
        });
    },
    loadsap(requestID) {
        return Service.post(
            resource + "loadsap", {}, {
                params: { requestID: requestID },
            }
        );
    },
    save(obj, requestID) {
        return Service.post(resource + "save", obj, {
            params: { requestID: requestID },
        });
    },
    loadsap_api(requestID) {
        return Service.post(
            resource + "loadsap_api", {}, {
                params: { requestID: requestID },
            }
        );
    },
};