<template>
    <div class="d-flex align-center flex-column">
        <v-card>
            <s-toolbar
                label="Additives Declaration"
                dark
                :color="'#8e8f91'"
                close
                @close="$emit('close')"
                class="mb-6"
            >
                <template v-slot:options v-if="!hideOptions">
                    <v-btn icon small @click="signDocument" title="Firmar documento" class="ml-2">
                        <v-icon small color="white">mdi-fountain-pen-tip</v-icon>
                    </v-btn>
                    <v-btn icon small @click="saveChanges" title="Guardar cambios" class="ml-2">
                        <v-icon small color="white">mdi-content-save</v-icon>
                    </v-btn>
                </template>
            </s-toolbar>
            <v-card-title style="font-size: small;">
                <v-row align="center">
                    <v-col cols="auto">
                        <v-switch
                            v-model="data.StrAdditives"
                            label="Contiene Aditivos"
                            dense
                            hide-details
                            :true-value="1"
                            :false-value="0"
                            class="mt-0 pt-0"
                            color="info"
                        ></v-switch>
                    </v-col>
                    <v-spacer></v-spacer>
                    <v-col align="right">
                        <v-btn 
                            fab     
                            x-small
                            color="info"
                            @click="downloadPdf()"
                        >   <v-icon medium>mdi-printer</v-icon>                
                        </v-btn>
                    </v-col>
                </v-row>    
            </v-card-title>
            <hr>

            <vue-html2pdf
                :show-layout="true"
                :float-layout="false"
                :enable-download="false"
                :preview-modal="false"
                :filename="`AdditivesDeclaration_${data.StrID || 'Batch'}`"
                :paginate-elements-by-height="1200"
                :pdf-quality="2"
                pdf-format="a4"
                pdf-orientation="portrait"
                pdf-content-width="800px"
                :manual-pagination="true"
                :margin="1"
                @progress="onProgress($event)"
                @startPagination="startPagination()"
                @hasPaginated="hasPaginated()"
                @beforeDownload="beforeDownload($event)"
                @hasDownloaded="hasDownloaded($event)"
                ref="html2Pdf">

                <section slot="pdf-content">
                    <div style="
                        position: relative;
                        min-height: 124.5vh;
                        font-family: Helvetica, sans-serif;
                    ">
                        <!-- CONTENIDO PRINCIPAL -->
                        <div style="padding: 60px 80px; font-family: Helvetica, sans-serif; line-height: 1.6; font-size: 13px;">

                            <!-- Logo -->
                            <div style="margin-bottom: 40px;">
                                <img src="/static/logo_sp.png" alt="Sunshine Logo" style="height: 40px;" />
                            </div>

                            <!-- Fecha alineada a la derecha con superíndice -->
                            <div style="text-align: right; margin-bottom: 30px; font-size: 13px;">
                                Piura, {{ dateParts.dia }}<sup>{{ dateParts.diaOrdinal }}</sup> {{ dateParts.mesAnio }}
                            </div>

                            <!-- To whom it may concern -->
                            <div style="margin-bottom: 25px;">
                                To whom it may concern,
                            </div>

                            <!-- Título centrado -->
                            <div style="text-align: center; margin-bottom: 25px;">
                                <span style="font-size: 18px; font-family: 'Times New Roman', serif;">
                                    "Additives declaration"
                                </span>
                            </div>

                            <!-- Párrafo introductorio -->
                            <div style="margin-bottom: 20px; font-size: 13px;">
                                The fresh mangoes (<i>Mangifera Indica L.</i>) packed and exported by Sunshine 
                                Export SAC in the following container (s):
                            </div>

                            <!-- Tabla de contenedores -->
                            <table style="
                                width: 100%;
                                border-collapse: collapse;
                                font-size: 12px;
                                margin-bottom: 30px;
                            ">
                                <thead>
                                    <tr style="border-bottom: 1px solid #000;">
                                        <th style="text-align: left; padding: 4px 8px; font-weight: normal; border-top: 1px solid #ccc;">Date of<br/>loading</th>
                                        <th style="text-align: left; padding: 4px 8px; font-weight: normal; border-top: 1px solid #ccc;">Container<br/>number</th>
                                        <th style="text-align: left; padding: 4px 8px; font-weight: normal; border-top: 1px solid #ccc;">Ocean vessel &amp; Voyage</th>
                                        <th style="text-align: left; padding: 4px 8px; font-weight: normal; border-top: 1px solid #ccc;">Customer</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr v-for="(item, index) in data.itemsDetail" :key="index" style="border-bottom: 1px solid #ccc;">
                                        <td style="padding: 4px 8px;">{{ $fun.formatDateView(item.U_SYP_FGUIA) }}</td>
                                        <td style="padding: 4px 8px;">{{ item.U_SYP_CONTENEDOR }}</td>
                                        <td style="padding: 4px 8px;">{{ item.U_SYP_NAVE }} / {{ item.U_SYP_VIAJE }}</td>
                                        <td style="padding: 4px 8px;">{{ item.CardName }}</td>
                                    </tr>
                                </tbody>
                            </table>

                            <!-- Párrafo de cera (EDITABLE) -->
                            <div style="margin-bottom: 10px; font-size: 13px; line-height: 1.6; position: relative;" ref="editContainer">
                                <div 
                                    v-if="!isEditing"
                                    v-html="formattedDescription"
                                    style="min-height: 20px; cursor: pointer; border: 1px dashed transparent;"
                                    title="Click para editar"
                                    @click="activateEditing"
                                    class="hover-border"
                                ></div>
                                <v-textarea
                                    v-else
                                    v-model="data.StrDescription"
                                    auto-grow
                                    outlined
                                    dense
                                    hide-details
                                    style="font-size: 13px;"
                                    @blur="isEditing = false"
                                    autofocus
                                ></v-textarea>
                            </div>

                            <!-- Párrafo de regulación (STATIC) -->
                            <div style="margin-bottom: 40px; font-size: 13px; line-height: 1.8;">
                                The product fulfils the requirements of Regulation (EC) No 1333/2008 of the 
                                European Parliament and of the Council of 16 December 2008
                            </div>

                            <!-- Yours Faithfully -->
                            <div style="margin-bottom: 15px; font-size: 13px;">
                                Yours Faithfully
                            </div>

                            <!-- Firma -->
                            <div style="margin-bottom: 6px;">
                                <img 
                                    v-if="data.StrSignature"
                                    :src="data.StrSignature"
                                    alt="Firma"
                                    style="width: 180px; max-height:100px; display: block; object-fit: contain;"
                                />
                                <!-- Nombre y cargo -->
                                <div v-if="data.StrName" style="font-size: 13px; margin-top: 8px; font-weight: bold;">
                                    {{ data.StrName }}
                                </div>
                                <div v-if="data.StrSignature" style="font-size: 13px;">
                                    Head Quality Assurance
                                </div>
                            </div>

                        </div>

                        <!-- FOOTER FIJO ABAJO -->
                        <div style="
                            position: absolute;
                            bottom: 0;
                            left: 0;
                            width: 100%;
                        ">
                            <!-- Línea separadora -->
                            <div style="border-top: 1px solid #999; margin: 0 80px;"></div>

                            <div style="
                                text-align: center;
                                font-size: 11px;
                                padding: 12px 20px;
                                color: #333;
                            ">
                                Sunshine Export S.A.C. Carretera Tambo Grande Las Lomas Km 1077 + 179 Mt. Tambo <br> Grande 20201 - Piura – Peru &nbsp; Web www.sunshineperu.com
                            </div>
                        </div>

                    </div>
                </section>
            </vue-html2pdf>
        </v-card>
    </div>
</template>

<script>
    import VueHtml2pdf from 'vue-html2pdf'
    import qrCode from "vue-qr-generator";

    export default {
        props: {
            data: {
                type: Object,
                default: () => ({})
            },
            hideOptions: {
                type: Boolean,
                default: false
            }
        },
        components: {
            VueHtml2pdf,
            qrCode
        },
        data() {
            return {
                progress: 0,
                isEditing: false
            }
        },
        computed: {
            dateParts() {
                // Si ya tiene una fecha guardada (StrDate), usamos esa. 
                // Si no, usamos la fecha actual.
                const date = this.data.StrDate ? this.$moment(this.data.StrDate) : this.$moment();
                const dia = date.format('D');
                const lastDigit = dia.slice(-1);
                let diaOrdinal = 'th';
                
                if (dia !== '11' && dia !== '12' && dia !== '13') {
                    if (lastDigit === '1') diaOrdinal = 'st';
                    else if (lastDigit === '2') diaOrdinal = 'nd';
                    else if (lastDigit === '3') diaOrdinal = 'rd';
                }

                return {
                    dia: dia,
                    diaOrdinal: diaOrdinal,
                    mesAnio: date.format('MMMM YYYY')
                };
            },
            formattedDescription() {
                const text = this.data.StrDescription || "Are coated with a polyethylene wax (E 914) branded ECOWAX EXPORT MG.";
                return text.replace(/\n/g, "<br>");
            }
        },
        methods: {
            activateEditing() {
                this.isEditing = true;
                this.data.StrDescription = "Are coated with a polyethylene wax (E 914) branded ECOWAX EXPORT MG.";
            },
            signDocument() {
                const signature = this.$fun.getSignatureBase64();
                if (signature) {
                    this.data.StrSignature = "data:image/png;base64," + signature;
                    
                    // Guardamos la fecha de la firma (formato yyyy-mm-dd)
                    this.data.StrDate = this.$moment().format('YYYY-MM-DD');

                    const userInfo = this.$fun.getUserInfo();
                    if (userInfo) {
                        const name = userInfo.NtpName || '';
                        const pLastName = userInfo.NtpPaternalSurname || '';
                        const mLastName = userInfo.NtpMaternalSurname || '';
                        this.data.StrName = `${name} ${pLastName} ${mLastName}`.replace(/\s+/g, ' ').trim();
                        this.data.NtpID = userInfo.NtpID;
                    }

                    this.$fun.alert("Documento firmado con éxito", "success");
                } else {
                    this.$fun.alert("No se encontró una firma configurada en tu perfil", "warning");
                }
            },
            saveChanges() {
                if(!this.data.StrDescription){
                    this.data.StrDescription = "Are coated with a polyethylene wax (E 914) branded ECOWAX EXPORT MG.";
                }
                this.$emit('save', this.data);
            },
            downloadPdf() {
                this.$refs.html2Pdf.generatePdf();
            },
            onProgress(progress) {
                this.progress = progress;
            },
            startPagination() {
                console.log(`PDF has started pagination`)
            },
            hasPaginated() {
                console.log(`PDF has been paginated`)
            },
            beforeDownload({ html2pdf, options, pdfContent }) {
                html2pdf().set(options).from(pdfContent).toPdf().get('pdf').then((pdf) => {
                }).save()
            },
            hasDownloaded(e) {
                console.log('PDF descargado', e)
            }
        }
    }
</script>

<style scoped>
.hover-border:hover {
    border: 1px dashed #ccc !important;
}
</style>