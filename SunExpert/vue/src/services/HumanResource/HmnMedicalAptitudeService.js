import Service from "../Service";

const resource = "medicalAptitude/";

export default {
   getRealtimeQueue(params) {
    return Service.get(resource + "realtimeQueue", { params });
  }
};