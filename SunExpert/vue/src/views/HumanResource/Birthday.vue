<template>
    <v-card>
        <s-toolbar label="Fotos de Cumpleaños" dark color="#8e8f91"></s-toolbar>
        <v-container>
            <v-row>
                <v-col cols="12" md="3">
                    <s-text v-model="NtpName" label="Nombres" placeholder="Prueba"></s-text>
                </v-col>
                <v-col cols="12" md="3">
                    <s-text v-model="NtpPaternalSurname" label="Apellidos" placeholder="Prueba"></s-text>
                </v-col>
                <v-col cols="12" md="3">
                    <s-text v-model="Email" label="Email" placeholder="email@example.com"></s-text>
                </v-col>
                <v-col cols="12" md="3" class="d-flex align-end justify-center">
                    <v-btn color="primary" @click="birthdayDemo">Generar Imagen</v-btn>
                </v-col>
            </v-row>
            <v-row>
                <v-col class="d-flex justify-center">
                    <img v-if="imgSrc" :src="imgSrc" style="max-width: 400px; cursor: pointer;" @click="downloadImage"/>
                </v-col>
            </v-row>
            <v-row>
                <v-col class="d-flex justify-center">
                    <v-btn block color="success" :disabled="!isFormValid" @click="sendBirthday">Enviar Correo</v-btn>
                </v-col>
            </v-row>
        </v-container>
    </v-card>
</template>

<script>
import _sWorkerAllowance from "@/services/HumanResource/WorkerAllowanceService";

export default {
    data() {
        return {
            NtpName: "",
            NtpPaternalSurname: "",
            Email: "",
            imgSrc: null,
        };
    },
    computed: {
        isFormValid() {
            return this.NtpName && this.NtpPaternalSurname && this.Email && this.isValidEmail(this.Email) && this.imgSrc;
        }
    },
    methods: {
        isValidEmail(email) {
            const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            return regex.test(email);
        },
        async birthdayDemo() {
            if (!this.NtpName || !this.NtpPaternalSurname) {
                return this.$fun.alert("Los campos Nombres y Apellidos son obligatorios", "warning");
            }

            try {
                const response = await _sWorkerAllowance.birthdayDemo(this.NtpName, this.NtpPaternalSurname, this.$fun.getUserID());
                if (response.status === 200) {
                    this.imgSrc = `data:image/jpeg;base64,${response.data.image}`;
                } else {
                    this.$fun.alert("Error al generar la imagen", "error");
                }
            } catch (error) {
                console.error("Error en birthdayDemo:", error);
                this.$fun.alert("Ocurrió un error al generar la imagen", "error");
            }
        },
        async sendBirthday() {
            if (!this.isFormValid) {
                return this.$fun.alert("Todos los campos son obligatorios y deben ser válidos", "warning");
            }

            const obj = {
                NtpName: this.NtpName,
                NtpPaternalSurname: this.NtpPaternalSurname,
                Email: this.Email,
                imgSrc: this.imgSrc
            };

            try {
                const confirm = await this.$fun.alertFull("¿Seguro de enviar?", "question");
                if (confirm.value) {
                    const response = await _sWorkerAllowance.sendBirthday(obj, this.$fun.getUserID());
                    if (response.status === 200) {
                        this.$fun.alert("Correo Enviado", "success");
                    } else {
                        this.$fun.alert("Error al enviar el correo", "error");
                    }
                }
            } catch (error) {
                console.error("Error en sendBirthday:", error);
                this.$fun.alert("Ocurrió un error al enviar el correo", "error");
            }
        },
        downloadImage() {
            if (this.imgSrc) {
                const link = document.createElement('a');
                link.href = this.imgSrc;
                link.download = 'birthday_image.jpeg';
                link.click();
            }
        }
    }
};
</script>