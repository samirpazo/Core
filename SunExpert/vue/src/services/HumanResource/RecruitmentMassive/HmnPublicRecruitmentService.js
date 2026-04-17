import Service from "../../Service";

const resource = "HmnPublicRecruitment/";

export default {
  pagination(dtr, requestID) {
    return Service.post(resource + "paginate", dtr, {
      params: { requestID: requestID },
    });
  },
  paginate(dtr, requestID) {
    return Service.post(resource + "paginate", dtr, {
      params: { requestID: requestID },
    });
  },
  list(requestID, mrcID = null) {
    return Service.post(resource + "list", null, {
      params: { requestID: requestID, ...(mrcID ? { MrcID: mrcID } : {}) },
    });
  },
  save(item, requestID) {
    return Service.post(resource + "save", item, {
      params: { requestID: requestID },
    });
  },
  publicSave(item, recaptchaToken) {
    return Service.post(resource + "public-save", {
      item,
      recaptchaToken,
    });
  },
  verifyRecaptcha(recaptchaToken) {
    return Service.post(resource + "verify-recaptcha", {
      recaptchaToken,
    });
  },
};
