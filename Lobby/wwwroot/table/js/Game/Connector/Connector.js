import { serverURL } from '../GameConfig.js?v=rezo1';
import { ServerEvent } from '../Events/Events.js?v=rezo';
export class Connector extends PIXI.utils.EventEmitter {
    constructor() {
        super();
        this.onMesage = (ev) => {
            this.emit(ServerEvent.Message, ev.data);
        };
        this.onConnect = () => {
            this.emit(ServerEvent.Connect);
        };
        this.onClose = () => {
            this.emit(ServerEvent.Close);
        };
        this.onError = (e) => {
            console.log("Connector error: " + e.type);
        };
        this.url = serverURL;
    }
    connect() {
        console.log("connecting...");
        this.socket = new WebSocket("ws://" + this.url + "/ws");
        this.socket.onopen = this.onConnect;
        this.socket.onmessage = this.onMesage;
        this.socket.onclose = this.onClose;
        this.socket.onerror = this.onError;
    }
    send(data) {
        this.socket.send(data);
    }
}
