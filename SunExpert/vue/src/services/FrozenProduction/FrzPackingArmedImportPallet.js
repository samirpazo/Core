import Service from "../Service";

const resource = "FrzPackingImportPallet/";

export default {

    pagination(parameters, requestID) {        
        return Service.post(resource + "pagination", parameters, {
            params: { requestID: requestID },
        });
    },

    save(abt, requestID){
        return Service.post(resource + "save", abt,{
            params: { requestID: requestID }
        });
    },

    getList(ids, requestID) {
        console.log("ids", ids, requestID);
        return Service.post(resource + "getList", { PalIDs: ids }, {
            params: { requestID: requestID },
        });
    },

    getHeaderList(shipmentNumber, requestID) {
        console.log("shipmentNumber", shipmentNumber, requestID);
        return Service.post(resource + "getHeaderList", { PalShipmentNumber: shipmentNumber }, {
            params: { requestID: requestID },
        });
    },

    /**
     * Lee los datos directamente del Google Sheet configurado en el backend.
     * El backend autentica con Service Account y retorna los datos parseados.
     * @param {number} requestID - ID del usuario autenticado
     */
    readGoogleSheet(requestID) {
        return Service.get(resource + "readGoogleSheet", {
            params: { requestID: requestID },
        });
    },
}