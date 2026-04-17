import Service from "../Service";

const resource = "FrzTypeExitCategory/";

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
    list( obj ,requestID) {
        return Service.post(resource + "list", obj, {
            params: { requestID: requestID },
        });
    },

    listexitcategoria( obj ,requestID) {
        return Service.post(resource + "listexitcategoria", obj, {
            params: { requestID: requestID },
        });
    },
}; 