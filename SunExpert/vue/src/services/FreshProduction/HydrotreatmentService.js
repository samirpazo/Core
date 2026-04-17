import Service from "../Service";

const resource = "hydrotreatment/"

export default {
    pagination(parameters, requestID) {
        return Service.post(resource + "pagination", parameters, {
          params: { requestID },
        });
      },

    save(obj, requestID) {
        return Service.post(resource + 'save', obj, {
            params: { requestID }
        });
    },
 
}