import Service from "../Service"

const resource = "packinglines/"

export default {

    save(cmp, requestID){
        return Service.post(resource + "save", cmp,{
            params: {requestID: requestID},
        });
    },
    pagination(dtr, requestID){
        return Service.post(resource + "pagination", dtr,{
            params:{requestID: requestID},
        });
    },
    get(fas, requestID) {
        return Service.post(resource + "list", fas, {
          params: { requestID: requestID },
        });
    },
    getactive(fas, requestID) {
        return Service.post(resource + "listactive", fas, {
          params: { requestID: requestID },
        });
    },
}