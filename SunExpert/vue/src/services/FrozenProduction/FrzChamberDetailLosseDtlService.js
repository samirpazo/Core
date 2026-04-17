import Service from "../Service";

const resource = "FrzChamberPalletLossesDtl/";

export default {
    pagination(dtr, requestID){
        return Service.post(resource + "pagination", dtr,{
            params:{requestID: requestID},
        });
    },
    
    

}