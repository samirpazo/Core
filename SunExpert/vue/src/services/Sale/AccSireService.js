import Service from "../Service";

const resource = "sire/";

export default {
    datasire(parameters, requestID) {
        return Service.post(resource + "datasire", parameters, {
            params: { requestID }
        })
    },

}