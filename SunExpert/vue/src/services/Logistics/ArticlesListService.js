import Service from "../Service";
import Vue from "vue";
const resource = "articleslist/";

export default {
    getArticlesListURL() {
        return Vue.prototype.$http.defaults.baseURL + "/articleslist/search";
    },
};