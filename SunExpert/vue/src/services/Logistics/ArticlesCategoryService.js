import Service from "../Service";
import Vue from "vue";
const resource = "articles/";

export default {
    getArticlesCategoryURL() {   
        return Vue.prototype.$http.defaults.baseURL + "/articles/articleslist";
    },
}; 