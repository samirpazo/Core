import Service from "../../Service";

const resource = "HmnCandidateInterviewResponse/";

export default {
  save(payload, requestID) {
    return Service.post(resource + "save", payload, {
      params: { requestID: requestID },
    });
  },
  byCprID(CprID, requestID) {
    return Service.post(resource + "getByCprID", null, {
      params: { CprID: CprID, requestID: requestID },
    });
  },
};
