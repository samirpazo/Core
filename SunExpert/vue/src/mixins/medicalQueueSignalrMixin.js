export default function medicalQueueSignalrMixin({
  onMessage,
  groupName = "updateMedicalQueue",
} = {}) {
  return {
    data() {
      return {
        _medicalQueueSignalrLoaded: false,
        _callbackId: null,
      };
    },

    mounted() {
      if (typeof onMessage !== "function") {
        console.error("onMessage debe ser una función");
        return;
      }

      console.log("🔌 Inicializando SignalR para grupo:", groupName);
      this.initializeSignalR();
    },

    methods: {
      buildSignalRUrl(path) {
        const base = String(this.$const.URL || "").replace(/\/+$/, "");
        const p = String(path || "").startsWith("/") ? path : `/${path}`;
        return `${base}${p}`;
      },

      loadScriptOnce(url, scriptId) {
        return new Promise((resolve, reject) => {
          if (!url) {
            reject(new Error("URL inválida para script"));
            return;
          }

          if (scriptId) {
            const existingById = document.getElementById(scriptId);
            if (existingById) {
              if (existingById.dataset.loaded === "1") {
                resolve();
                return;
              }
              existingById.addEventListener("load", () => resolve(), { once: true });
              existingById.addEventListener("error", () => reject(new Error(`Error cargando ${url}`)), { once: true });
              return;
            }
          }

          const existingBySrc = Array.from(document.scripts).find((s) => s.src === url);
          if (existingBySrc) {
            if (existingBySrc.dataset.loaded === "1") {
              resolve();
              return;
            }
            existingBySrc.addEventListener("load", () => resolve(), { once: true });
            existingBySrc.addEventListener("error", () => reject(new Error(`Error cargando ${url}`)), { once: true });
            return;
          }

          const script = document.createElement("script");
          if (scriptId) script.id = scriptId;
          script.setAttribute("src", url);
          script.setAttribute("type", "text/javascript");
          script.async = true;
          script.onload = () => {
            script.dataset.loaded = "1";
            resolve();
          };
          script.onerror = () => reject(new Error(`Error cargando ${url}`));
          document.head.appendChild(script);
        });
      },

      async ensureSignalRClientLoaded() {
        if (typeof window.$ === "undefined" || typeof window.jQuery === "undefined") {
          console.error("❌ jQuery no está disponible");
          return false;
        }

        if (typeof $.hubConnection !== "undefined" || typeof $.signalR === "function") {
          return true;
        }

        // Intentar primero el paquete npm (si está bundlado en el front).
        try {
          require("signalr");
          if (typeof $.hubConnection !== "undefined" || typeof $.signalR === "function") {
            console.log("✅ Cliente SignalR cargado desde paquete npm");
            return true;
          }
        } catch (e) {
          // noop: continuamos con carga por script.
        }

        const candidates = [
          // Importante: /signalr/js (o /signalr/hubs) es proxy dinámico de hubs,
          // NO es la librería cliente jquery.signalR.
          this.buildSignalRUrl("/Scripts/jquery.signalR-2.4.3.min.js"),
          this.buildSignalRUrl("/Scripts/jquery.signalR-2.3.0.min.js"),
          this.buildSignalRUrl("/scripts/jquery.signalR-2.4.3.min.js"),
          this.buildSignalRUrl("/scripts/jquery.signalR-2.3.0.min.js"),
          "/Scripts/jquery.signalR-2.4.3.min.js",
          "/Scripts/jquery.signalR-2.3.0.min.js",
          "/scripts/jquery.signalR-2.4.3.min.js",
          "/scripts/jquery.signalR-2.3.0.min.js",
        ];

        for (const candidate of candidates) {
          try {
            console.log("📥 Intentando cargar cliente SignalR:", candidate);
            // No usamos scriptId fijo: si un intento falla (404), el siguiente debe poder inyectarse.
            await this.loadScriptOnce(candidate);
            if (typeof $.hubConnection !== "undefined" || typeof $.signalR === "function") {
              console.log("✅ Cliente SignalR cargado");
              return true;
            }
          } catch (e) {
            console.warn("⚠️ No se pudo cargar:", candidate);
          }
        }

        console.error("❌ No se pudo cargar jquery.signalR-x.js. Verifica que el paquete npm 'signalr' esté instalado o expón /Scripts/jquery.signalR-2.3.0.min.js");
        return false;
      },

      async ensureHubProxyLoaded() {
        if (typeof $.connection === "undefined") {
          return false;
        }

        // Si ya existe al menos un proxy de hub, no recargar.
        if ($.connection.notification || $.connection.notificationHub) {
          return true;
        }

        const proxyCandidates = [
          this.buildSignalRUrl("/signalr/js"),
          this.buildSignalRUrl("/signalr/hubs"),
        ];

        for (const proxyUrl of proxyCandidates) {
          try {
            console.log("📥 Cargando proxy de hubs desde:", proxyUrl);
            await this.loadScriptOnce(proxyUrl);
            if ($.connection.notification || $.connection.notificationHub) {
              console.log("✅ Proxy de hubs SignalR cargado");
              return true;
            }
          } catch (e) {
            console.warn("⚠️ No se pudo cargar proxy:", proxyUrl);
          }
        }

        return false;
      },

      initializeSignalR() {
        // Verificar que jQuery esté disponible
        if (typeof window.$ === "undefined" || typeof window.jQuery === "undefined") {
          console.error("❌ jQuery no está disponible");
          return;
        }

        this.ensureSignalRClientLoaded().then(async (clientLoaded) => {
          if (!clientLoaded) return;

          // Si SignalR ya está inicializado, solo registrar callback y unirse al grupo
          if (window.signalRInitialized && typeof $.connection !== "undefined") {
            console.log("✅ SignalR ya inicializado globalmente, uniéndose al grupo...");
            await this.ensureHubProxyLoaded();
            this.registerCallback();
            this.joinGroup();
            return;
          }

          // Si el cliente ya está cargado, aseguremos primero el proxy de hubs.
          if (typeof $.connection !== "undefined" && typeof $.connection.hub !== "undefined") {
            await this.ensureHubProxyLoaded();
            console.log("✅ SignalR ya está cargado, configurando hub...");
            this.setupHub();
            return;
          }

          await this.ensureHubProxyLoaded();
          this.setupHub();
        });
      },

      setupHub() {
        if (typeof $.connection === "undefined" || typeof $.connection.hub === "undefined") {
          console.error("❌ $.connection.hub no está disponible");
          return;
        }

        if (this._medicalQueueSignalrLoaded) {
          console.log("ℹ️ SignalR ya configurado para este componente");
          return;
        }

        try {
          // Configurar la URL del hub
          $.connection.hub.url = this.buildSignalRUrl("/signalr");
          console.log("🔗 URL del hub SignalR:", $.connection.hub.url);

          // Obtener referencia al hub de notificación y guardarla GLOBALMENTE
          const hub = $.connection.notification || $.connection.notificationHub;

          if (!hub) {
            console.error("❌ Hub 'notification' no encontrado");
            const hubsDisponibles = Object.keys($.connection).filter((k) => {
              const v = $.connection[k];
              return v && typeof v === "object" && v.client && v.server;
            });
            console.error("Hubs disponibles:", hubsDisponibles);
            return;
          }

          // GUARDAR HUB GLOBALMENTE
          window.signalRHub = hub;
          console.log("✅ Hub 'notification' encontrado y guardado globalmente");

          // Inicializar array de callbacks si no existe
          if (!window.signalRCallbacks) {
            window.signalRCallbacks = [];
          }

          // Configurar el callback MAESTRO solo UNA VEZ
          if (!window.signalRCallbackConfigured) {
            console.log("🔧 Configurando callback maestro de SignalR...");

            hub.client.sendMessageMedicalQueue = function () {
              console.log("📨 SignalR: Mensaje recibido! Llamando a", window.signalRCallbacks.length, "callbacks");
              window.signalRCallbacks.forEach((callbackObj) => {
                try {
                  if (typeof callbackObj.callback === "function") {
                    callbackObj.callback();
                  }
                } catch (e) {
                  console.error("❌ Error en callback", callbackObj.id, ":", e);
                }
              });
            };

            window.signalRCallbackConfigured = true;
            console.log("✅ Callback maestro configurado");
          }

          // Registrar el callback de este componente
          this.registerCallback();

          // Configurar eventos de conexión
          $.connection.hub.error((error) => {
            console.error("❌ SignalR Error:", error);
          });

          $.connection.hub.stateChanged((change) => {
            const states = {
              0: "connecting",
              1: "connected",
              2: "reconnecting",
              4: "disconnected"
            };
            console.log(`🔄 Estado: ${states[change.oldState]} → ${states[change.newState]}`);
          });

          // Verificar si ya hay una conexión activa
          if ($.connection.hub.state === 1) {
            console.log("✅ SignalR ya está conectado");
            this.joinGroup();
            this._medicalQueueSignalrLoaded = true;
            window.signalRInitialized = true;
            return;
          }

          // Iniciar la conexión si no está conectada
          console.log("🔌 Iniciando conexión SignalR...");
          $.connection.hub
            .start({ jsonp: true })
            .done(() => {
              console.log("✅ SignalR conectado exitosamente");
              console.log("🆔 Connection ID:", $.connection.hub.id);
              this._medicalQueueSignalrLoaded = true;
              window.signalRInitialized = true;
              this.joinGroup();
            })
            .fail((error) => {
              console.error("❌ Error al conectar SignalR:", error);
              console.error("Detalles:", JSON.stringify(error));
            });

        } catch (error) {
          console.error("❌ Error al configurar SignalR:", error);
        }
      },

      registerCallback() {
        // Generar ID único para este callback
        this._callbackId = `callback_${Date.now()}_${Math.random().toString(36).substr(2, 9)}`;

        if (!window.signalRCallbacks) {
          window.signalRCallbacks = [];
        }

        // Registrar el callback con su contexto
        window.signalRCallbacks.push({
          id: this._callbackId,
          callback: onMessage.bind(this),
        });

        console.log("✅ Callback registrado:", this._callbackId);
        console.log("Total callbacks activos:", window.signalRCallbacks.length);
      },

      joinGroup() {
        // Usar el hub global
        const hub = window.signalRHub;

        if (!hub) {
          console.error("❌ Hub global no inicializado");
          return;
        }

        console.log("👥 Uniéndose al grupo:", groupName);
        hub.server.addToGroup(groupName)
          .done(() => {
            console.log("✅ Unido al grupo exitosamente:", groupName);
          })
          .fail((error) => {
            console.error("❌ Error al unirse al grupo:", error);
          });
      },
    },

    beforeDestroy() {
      console.log("🔌 Desmontando componente SignalR");

      // Remover el callback de este componente
      if (this._callbackId && window.signalRCallbacks) {
        const index = window.signalRCallbacks.findIndex(cb => cb.id === this._callbackId);
        if (index !== -1) {
          window.signalRCallbacks.splice(index, 1);
          console.log("✅ Callback removido:", this._callbackId);
          console.log("Callbacks restantes:", window.signalRCallbacks.length);
        }
      }

      this._medicalQueueSignalrLoaded = false;
      this._callbackId = null;

      // NO limpiar window.signalRHub ni window.signalRInitialized
      // Permitir que la conexión persista para otros componentes
    },
  };
}
