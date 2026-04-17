import Service from "../Service";

const resource = "orderpurchaseapprovals/";

export default {


    pagination(parameters, requestID) {
        return Service.post(resource + "pagination", parameters, {
            params: { requestID: requestID },
        });
    },

};