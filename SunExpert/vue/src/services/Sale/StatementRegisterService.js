import Service from "../Service";
const resource = "StatementRegister/";

export default {
    save(cmp, requestID) {
        return Service.post(resource + "save", cmp, {
            params: { requestID: requestID },
        });
    },

    pagination(parameters, requestID) {
        return Service.post(resource + "pagination", parameters, {
            params: { requestID: requestID },
        });
    },

    list(StrID, requestID) {
        return Service.post(resource + "list", { StrID: StrID }, {
            params: { requestID: requestID },
        });
    },
};