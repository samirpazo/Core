import Service from "../../Service";

const resource = "reportmaduration/"


export default {

    kardexMadurationExcel(dtr, requestID){
        return Service.post(resource + "kardexMadurationExcel", dtr, {
            responseType: "blob",
            headers: {
                "Content-Type": "application/json",
            },
            params: {},
        });
    },  

    kardexMadurationPDF(dtr, requestID){
        return Service.post(resource + "kardexMadurationPDF", dtr, {
            responseType: "blob",
            headers: {
                "Content-Type": "application/json",
            },
            params: {requestID}
        });
    }

}
