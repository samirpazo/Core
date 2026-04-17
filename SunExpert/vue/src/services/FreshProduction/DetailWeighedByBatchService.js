import Service from "../Service";

const resource = "detailWeighedByBatch/"

export default {

  pagination(parameters, requestID) {
    return Service.post(resource + "pagination", parameters, {
        params: { requestID: requestID },
    });
  },   

}