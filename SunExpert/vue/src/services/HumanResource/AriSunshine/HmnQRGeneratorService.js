import Service from "../../Service";
const resource = "HmnQRGenerator/";

export default {
    list(parameters, requestID) {
        return Service.post(resource + "list", parameters, {
            params: { requestID: requestID },
        });
    },
};