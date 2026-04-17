import Service from "./Service";
const menu = "account/";

export default {
    login(UsrName, UsrPassword, captchaToken) {

        //console.log(UsrName)
        // localStorage.clear();
        const keepKeys = ["recordateFilters","processInitial","notFireWorks","animate5Years","filterDoll","managementReportTheme","vacationControlTheme","workerHistoryTheme"];
        const preserved = {};
        keepKeys.forEach(key => {
        const value = localStorage.getItem(key);
        if (value !== null) preserved[key] = value;
        });
        localStorage.clear();
        Object.keys(preserved).forEach(key => {
        localStorage.setItem(key, preserved[key]);
        });

        return Service.post(menu + "login", {
            UsrName: UsrName,
            UsrPassword: UsrPassword,
        }, {
            headers: {
                "X-Recaptcha-Token": captchaToken
            }
        });
    },
    logout() {
        return Service.post(menu + "logout", {
            UsrName: UsrName,
            UsrPassword: UsrPassword,
        });
    },
    initialize(UsrID, token) {
        return Service.get(menu + "ApplicationUserInitialize", {
            params: { usrID: UsrID, showMobile:false },
        });
    },
    userOption(UsrID, optCode) {
        return Service.get(menu + "ApplicationUserOptionAllow", {
            params: { optCode: optCode, UsrID: UsrID, requestID: UsrID },
        });
    },
    changePassword(password, usr) {
        usr.UsrPassword = password;
        return Service.post(menu + "ApplicationChangePassword", usr, {
            params: { requestID: usr.UsrID },
        });
    },
    refreshToken(UsrID) {
        return Service.post(
            menu + "RefreshToken", {}, {
                params: {
                    requestID: UsrID,
                },
            }
        );
    },
};