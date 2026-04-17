import Service from "../Service";
const resource = "AdvanceProducer/";

export default {
  pagination(parameters, requestID) {
    // console.log('Pafination', parameters, requestID);
    return Service.post(resource + "pagination", parameters, {
      params: { requestID },
    });
  },
  save(advanceProducer, requestID) {
    return Service.post(resource + "save", advanceProducer, {
      params: { requestID },
    });
  },
  byID(parameters, requestID) {
    return Service.post(resource + "byId", parameters, {
      params: { requestID },
    });
  },
  getAdvanceProducerDetails(parameters, AdpID, requestID) {
    return Service.post(resource + "Details", parameters, {
      params: { requestID, AdpID },
    });
  },
  saveOrUpdateDetail(parameters, requestID) {
    return Service.post(resource + "SaveItemDetail", parameters, {
      params: { requestID },
    });
  },
  users(parameters, requestID) {
    return Service.post(resource + "user", parameters, {
      params: { requestID },
    });
  },
  getCircuits(parameters, requestID) {
    return Service.post(resource + "getCircuits", parameters, {
      params: { requestID },
    });
  },
  getResponsibles(parameters, requestID) {
    return Service.post(resource + "getResponsibles", parameters, {
      params: { requestID, ...parameters },
    });
  },

  saveListAttachment(list, requestID) {
    return Service.post(resource + "saveListAttachment", list, {
      params: { requestID: requestID },
    });
  },

  listTasAdvanceProducerAttachment(AdpID, requestID) {
    return Service.get(resource + "listTasAdvanceProducerAttachment", {
      params: { AdpID: AdpID, requestID: requestID }
    });
  },
  getAdvanceProducerFarmLots(parameters, AdpID, requestID) {
    return Service.post(resource + "FarmLots", parameters, {
      params: { requestID, AdpID },
    });
  },
  syncSAP(AdpID, requestID) {
    return Service.post(resource + "SyncSAP", {}, {
      params: { requestID, AdpID },
    });
  },
};
