import Service from "../Service";

const resource = "hmnAgreement/";

export default {
    // pagination(parameters, requestID) {
    //     // console.time("Tiempo de paginado");
    //     return Service.post(resource + "pagination", parameters, {
    //         params: {
    //             requestID: requestID,
    //         },
    //     });
    // },
    async pagination(parameters, requestID) {
        const startTime = performance.now(); // Inicia el cronómetro (en ms)
        console.log("⌛ Iniciando petición de paginado...");

        try {
            const response = await Service.post(resource + "pagination", parameters, {
                params: { requestID },
            });

            const endTime = performance.now();
            const durationInSeconds = (endTime - startTime) / 1000; // Convertir a segundos
            console.log(`✅ Paginado recibido en ${durationInSeconds.toFixed(3)}s`); // 3 decimales
            return response;

        } catch (error) {
            const endTime = performance.now();
            const durationInSeconds = (endTime - startTime) / 1000;
            console.error(`❌ Error después de ${durationInSeconds.toFixed(3)}s`, error);
            throw error;
        }
    },
    workerPerson(WkrID, AgtID,requestID) {
        return Service.post(
            resource + "workerPerson", {}, {
                params: { WkrID: WkrID,AgtID: AgtID, requestID: requestID },
            }
        );
    },
    workerByNtpID(NtpID, requestID) {
        return Service.post(
            resource + "workerByNtpID", {}, {
                params: { NtpID: NtpID, requestID: requestID },
            }
        );
    },
    searchContractByWkrID(WkrID,requestID){
        return Service.post(resource + "contractByWkrID", {}, {
            params: { WkrID: WkrID, requestID: requestID },
            }
        );
    },

    create(ntp, requestID) {
        return Service.post(resource + "create", ntp, {
            params: { usrID: requestID },
        });
    },
    Positionlist(parameters,requestID) {
        return Service.post(resource + "Positionlist", parameters, {
            params: { requestID: requestID },
        });
    },
    captureFingerprint() {
        return Service.post(resource + "startfingerprintcapture")
            .then(response => {

                return response.data; 
            })
            .catch(error => {
                console.error("Error capturing fingerprint:", error);
                throw error;
            });
    },
    InitialFingerprint(parameters,requestID) {
        console.log("parameters en el servicio:", parameters, requestID);
        
        return Service.post(resource + "initializefingerprint", parameters, {
            params: { requestID: requestID },
        });
    },
    closeDevice() {
        return Service.post(resource + "close")
            .then(response => {
                return response.data; 
            })
            .catch(error => {
                console.error("Error closing the device:", error);
                throw error;
            });
    },
    FingerPrintListBy(document, requestID) {
        console.log("document en el servicio:", document, requestID);
        
        return Service.post(
            resource + "FingerprintTempByDni", {}, {
                params: { document: document, requestID: requestID },
            }
        );
    },
    FingerprintByNtp(NtpID, requestID) {
        return Service.post(
            resource + "FingerprintByNtpID", {}, {
                params: { NtpID: NtpID, requestID: requestID },
            }
        );
    },
    IPListByUsrID(UsrID, requestID) {
        return Service.post(
            resource + "IPListByUsrID", {}, {
                params: { UsrID: UsrID, requestID: requestID },
            }
        );
    },
    saveUserIp(obj, requestID) {
        return Service.post(resource + "saveUserIp", obj, {
            params: { requestID: requestID },
        });
    },
    saveFingerTemp(obj, requestID) {
        return Service.post(resource + "saveFingerTemp", obj, {
            params: { requestID: requestID },
        });
    },

    searchContract(AgtID, requestID) {
        return Service.post(
            resource + "searchContract", {}, {
                params: { AgtID: AgtID, requestID: requestID },
            }
        );
    },

    savePrint(items, requestID) {
        return Service.post(
            resource + "savePrint", items, {
                params: { requestID: requestID },
            }
        );
    },

    SaveFingerprints(obj, requestID) {
        return Service.post(resource + "SaveFingerprints", obj, {
            params: { requestID: requestID },
        });
    },

    closefingerprint(requestID) {
        return Service.post(resource + "closefingerprint", {}, {
            params: { requestID: requestID },
        });
    },
};