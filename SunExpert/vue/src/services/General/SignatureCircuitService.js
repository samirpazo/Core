import Service from '../Service';

const API_URL = 'SignatureCircuit';

export default {
    create(formData, requestID) {
        return Service.post(`${API_URL}/create?requestID=${requestID}`, formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        });
    },
    get(id) {
        return Service.get(`${API_URL}/get/${id}`);
    },
    listPending(requestID) {
        return Service.get(`${API_URL}/pending?requestID=${requestID}`);
    },
    // Lista documentos de un circuito
    listDocuments(sciID, requestID) {
        return Service.get(`${API_URL}/${sciID}/documents?requestID=${requestID}`);
    },
    // Descarga un documento específico (PDF) - opcional para más adelante
    downloadDocument(sciID, docID, requestID) {
        return Service.get(`${API_URL}/${sciID}/document/${docID}?requestID=${requestID}`, {
            responseType: 'blob'
        });
    },
    sign(formData, requestID) {
        return Service.post(`${API_URL}/sign?requestID=${requestID}`, formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        });
    }
};
