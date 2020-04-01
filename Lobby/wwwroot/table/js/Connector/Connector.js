import { serverURL } from '../Game/GameConfig.js';
import { ServerEvent } from '../Constants/Events.js';
export class Connector extends PIXI.utils.EventEmitter {
    constructor() {
        super();
        this.onAjaxResponse = (result) => {
            if (result.success) {
                // signalR: any = signalR
            }
        };
        this.onMesage = (ev) => {
            debugger;
            this.emit(ServerEvent.Message, ev.data);
        };
        this.onConnect = () => {
            console.log("connected");
            this.connection.invoke("JoinTable", {
                "SessionId": this.sessionID,
                "TableId": parseInt(this.getQueryVariable("tableId")),
            }).then((tableInfo) => {
                this.emit(ServerEvent.Connect, tableInfo);
            });
            //};
        };
        this.onClose = () => {
            this.emit(ServerEvent.Close);
        };
        this.onError = (e) => {
            console.log("Connector error: " + e.type);
        };
        this.url = serverURL;
    }
    login() {
        var data = {};
        data.Username = this.getQueryVariable("username");
        this.sessionID = data.Username;
        // $.ajax({
        //     "method": "POST",
        //     "contentType": "application/json; charset=utf-8",
        //     "dataType": "json",
        //     "url": "http://" + this.url + "/login",
        //     "data": JSON.stringify(data),
        //     "success": this.onAjaxResponse
        // });
        this.connection = new signalR.HubConnectionBuilder()
            .withUrl("/PokerHub") //"http://" + this.url + 
            .configureLogging(signalR.LogLevel.Information)
            .build();
        this.connection.on("TableInfoUpdate", tableInfo => this.emit(ServerEvent.TableInfoUpdate, tableInfo));
        this.connection.on("TableListUpdate", tableListInfo => this.emit(ServerEvent.TableListUpdate, tableListInfo));
        this.connection.on("YourTurn", turnNotification => this.emit(ServerEvent.UserTurn, turnNotification));
        this.connection.on("OnStandUp", (info) => {
            console.log(info);
            if(info.isTournament){
                const wind = document.getElementById('el-window');
                wind.style.display = 'flex';
                const ok = document.getElementById('elimination-okay');
                ok.onclick = () => {
                    window.close();
                }
            }else{
                window.close();
            }
        });
        this.connection.on("DisconnectedFromPokerRoom", () => {
            window.close();
        });
        this.connection.start().then(this.onConnect);
    }
    send(method, data, callBack) {
        var tableId = parseInt(this.getQueryVariable("tableId"));
        var sendData = { TableId: tableId, SessionId: this.sessionID };
        Object.assign(sendData, data);
        console.log("sending... ", method, JSON.stringify(sendData));
        this.connection.invoke(method, sendData).then(callBack);
    }
    getQueryVariable(variable) {
        var query = window.location.search.substring(1);
        var vars = query.split("&");
        for (var i = 0; i < vars.length; i++) {
            var pair = vars[i].split("=");
            if (pair[0] == variable) {
                return pair[1];
            }
        }
    }
}
