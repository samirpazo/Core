import Service from "../../Service";
const resource = "HmnDigitalConsentAri/";

export default {
    list(parameters, requestID) {
        return Service.post(resource + "list", parameters, {
            params: { requestID: requestID },
        });
    },
};