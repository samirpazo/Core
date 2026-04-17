import Service from "../Service";
const resource = "articlecategory/";

export default {
    save(obj, requestID) {
      console.log(obj)
      return Service.post(resource + "save", obj, {
        params: { requestID: requestID },
      });
    },
    pagination(parameters, requestID) {
      return Service.post(resource + "pagination", parameters, {
        params: { requestID: requestID },
      });
    },
  };