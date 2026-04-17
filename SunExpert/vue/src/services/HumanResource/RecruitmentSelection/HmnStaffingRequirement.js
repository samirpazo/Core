import Service from "../../Service";

const resource = "HmnStaffingRequirement/";

export default {
  save(item, requestID) {
    return Service.post(resource + "save", item, {
      params: { requestID: requestID },
    });
  },
  list(requestID) {
    return Service.post(resource + "list", null, {
      params: { requestID: requestID },
    });
  },
  pagination(parameters, requestID) {
    console.log("parameters", parameters);
    
    return Service.post(resource + "paginate", parameters, {
      params: { requestID: requestID },
    });
  },
  byID(reqID, requestID) {
    return Service.post(resource + "byID", null, {
      params: { reqID: reqID, requestID: requestID },
    });
  },
}