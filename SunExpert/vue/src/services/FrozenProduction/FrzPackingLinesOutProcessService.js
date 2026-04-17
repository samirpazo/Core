import Service from "../Service";

const resource = "FrzPackingLinesOutProcess/";

export default {
    save(prd, requestID) { // no usado
        return Service.post(resource + "save", prd, {
            params: { requestID: requestID },
        });
    },
 
    listLineas(obj,requestID) { // observado n ousado
        return Service.post(resource + "listLineas", obj, {
            params: { requestID: requestID },
        });
    },

    listLineasAll(requestID) {
        return Service.post(resource + "listLineasAll",{}, {
            params: { requestID: requestID },
        });
    },

    saveResponsablesLine(item,requestID) {
        return Service.post(resource + "saveResponsablesLine", item, {
            params: { requestID: requestID },
        });
    },
}