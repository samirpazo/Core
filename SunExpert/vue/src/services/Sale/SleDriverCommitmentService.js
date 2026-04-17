import Service from "../Service";
const resource = "sledrivercommitment/";

export default {
    pagination(parameters, requestID) {
        return Service.post(resource + "pagination", parameters, {
            params: { requestID },
        });
    },

    save(dcm, requestID) {
        return Service.post(resource + "save", dcm, {
            params: { requestID }
        });
    },


}