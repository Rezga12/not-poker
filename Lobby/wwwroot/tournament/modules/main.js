import TournamentInfo from './tournamentinfo.js'
import TableList from "./tablelist.js";
import {findGetParameter} from './utils.js'
import Participants from "./participants.js";
import ButtonPanel from "./buttonpanel.js";
import PrizeInfo from "./prizeinfo.js";

const username = findGetParameter("username");
const tournamentId = parseInt(findGetParameter("tournamentId"));
const tableId = findGetParameter("tableId");
const requestModel = {
    Username : username,
    TournamentId : tournamentId,
};
let model = null;

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/PokerHub")
    .configureLogging(signalR.LogLevel.Information)
    .build();

const tableList = new TableList();
const tournamentInfo = new TournamentInfo();
const participants = new Participants();
const buttonPanel = new ButtonPanel();
const prizeInfo = new PrizeInfo();

connection.start().then(() => {
    console.log('connection started');
    connection.invoke("JoinTournamentLobby", requestModel).then(tournament => {
        tournamentInfoUpdate(tournament);
    });

    if(tableId !== null){
        window.open(`../table/index.html?username=${username}&tableId=${tableId}`,'',
            'resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=800,height=600,left=0,top=0,status');
    }
    
    buttonPanel.setExitEvent(onExit);
    buttonPanel.setJoinEvent(onJoin);
    buttonPanel.setReEnterEvent(onReEnter);
    buttonPanel.setUnregisterEvent(onUnregister);
    buttonPanel.setRegisterEvent(onRegister);
    buttonPanel.setWatchEvent(onWatch);
});

connection.on('TournamentInfoUpdate', info => {
    tournamentInfoUpdate(info);
    model = info;
});

connection.on("TournamentStart", info => {
    window.open(`../table/index.html?username=${username}&tableId=${info.tableId}`,'',
        'resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=800,height=600,left=0,top=0,status');
});

connection.on("PlayerReassigned", (info) => {
    window.open(`../table/index.html?username=${username}&tableId=${info.tableId}`,'',
        'resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=800,height=600,left=0,top=0,status');
});

connection.on("DisconnectedFromPokerRoom", () => {
    window.close();
});

function tournamentInfoUpdate(info){
    tableList.displayTableList(info.tables);
    participants.updateData(info);
    tournamentInfo.setName(info.name);
    tournamentInfo.setStatus(info.state);
    tournamentInfo.setTimer(info);
    buttonPanel.updateButtonPositions(info);
    prizeInfo.displayPrizeInfo(info);
    tournamentInfo.setLevel(info.currentLevel, info.currentStakes);
}


function onExit(){
    window.close();
}

function onRegister(){
    connection.invoke('TournamentRegister', requestModel).then((result) => {
        console.log("register result", result.success);
    });
}

function onUnregister(){
    connection.invoke('TournamentUnregister', requestModel).then(result => {
        console.log("unregister result: ", result.success);
    });
}

function onWatch(){
    if(tableList.selectedItem === null){
        return;
    }
    window.open(`../table/index.html?username=${username}&tableId=${tableList.selectedItem.infoModel.id}`,'',
        'resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=800,height=600,left=0,top=0,status');
}

function onJoin(){
    if(model === null || model.userTableId === 0){
        return;
    }
    window.open(`../table/index.html?username=${username}&tableId=${model.userTableId}`,'',
        'resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=800,height=600,left=0,top=0,status');
}

function onReEnter() {
    connection.invoke('TournamentReEnter',requestModel).then((result) => {
        console.log("reenter result: ", result.success);
    });
}