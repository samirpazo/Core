import Service from "../Service";

const resource = "transaction/";

export default {


    byAlert(alert, requestID) {
        return Service.post(
            resource + "byalert",
            alert, {
                params: { requestID: requestID },
            }
        );
    },

};