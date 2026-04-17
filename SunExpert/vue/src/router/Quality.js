let children = [];
//------------ CALIDAD -------------------------
// children.push({
//     path: "/Calidad",
//     name: "QA",
//     component: () =>
//         import ("@/views/Quality/RawMaterialSupplier.vue"),
//     meta: {
//         authenticated: true,
//         breadcrumb: [
//             { text: "Inicio", href: "/#/" },
//             // { text: "Producción", disabled: true },
//             { text: "Calidad", href: "/Calidad" },
//         ],
//     },
// });

children.push({
    path: "/Calidad",
    name: "QARMS",
    component: () =>
        import ("@/views/Quality/RawMaterialSupplier.vue"),
    meta: {
        authenticated: true,
        breadcrumb: [
            { text: "Inicio", href: "/#/" },
            // { text: "Producción", disabled: true },
            { text: "Calidad", href: "/Calidad" },
        ],
    },
});
export { children }