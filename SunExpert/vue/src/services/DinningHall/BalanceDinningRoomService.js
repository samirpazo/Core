import Service from "../Service";
const resource = "DghBalanceDinningRoom/";

export default {
    pagination(parameters, requestID) {
        return Service.post(resource + "pagination", parameters, {
            params: { requestID: requestID },
        });
    },
};