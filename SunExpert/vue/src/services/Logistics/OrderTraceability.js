import Service from "../Service";
 
const resource = "LgsOrderTraceability/";

export default {

    list(ArtCode, requestID) {
        return Service.post(resource + "list", {}, {
            params: { ArtCode:ArtCode, requestID: requestID },
        });
    },
};