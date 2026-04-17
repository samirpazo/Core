import Service from '../Service';

const resource = "lotdiscartbrix/"

export default {

    save(ldb, requestID) {
        return Service.post(resource + 'save', ldb, {
            params: { requestID }
        });
    },

    list(RcfID, requestID) {
        return Service.post(resource + 'list', {}, {
            params: { RcfID, requestID }
        });
    }
}