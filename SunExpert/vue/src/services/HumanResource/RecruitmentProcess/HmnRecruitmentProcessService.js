import Service from "../../Service";

const resource = "HmnRecruitmentProcess/";

export default {
  save(item, requestID) {
    return Service.post(resource + "save", item, {
      params: { requestID: requestID },
    });
  },
  pagination(parameters, requestID, axiosSource) {
    const config = {
      params: { requestID: requestID },
    };

    if (axiosSource) config.cancelToken = axiosSource.token;

    return Service.post(resource + "paginate", parameters, config);
  },
  byID(RprID, requestID) {
    return Service.post(resource + "byID", null, {
      params: { RprID: RprID, requestID: requestID },
    });
  },
  update(item, requestID) {
    return Service.post(resource + "update", item, {
      params: { requestID: requestID },
    });
  },
  getCandidates(RprID, requestID) {
    return Service.post(resource + "getCandidates", null, {
      params: { RprID: RprID, requestID: requestID },
    });
  },
  getInterviewQuestions(RprID,requestID) {
    return Service.post(resource + "getInterviewQuestions", null, {
      params: { RprID: RprID,requestID: requestID },
    });
  },
  ExportInterviewByRequirement(ReqID, requestID) {    
    return Service.post(resource + "ExportInterviewByRequirement", null, {
      params: { ReqID: ReqID, requestID: requestID },
    });
  }
};
