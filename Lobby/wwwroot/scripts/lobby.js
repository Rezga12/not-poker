
const SeatStatus = {
    None: 0,
    Empty : 1,
    Reserved : 2,
    Occupied : 3,
};


let sessionId = findGetParameter('sessionId');
let connection;

connection = new signalR.HubConnectionBuilder()
    .withUrl("/PokerHub")
    .configureLogging(signalR.LogLevel.Information)
    .build();

connection.start().then(() => {
    console.log("Connected Successfully");
    login();
    
    connection.on("TableListUpdate",(tableList) => {
        handleTableList(tableList);
    });
    
    connection.on("ReceiveOne", (one) => {
        console.log(one);
    });
});

function login(){
    const loginInfoModel = {
        "SessionId" : sessionId,
    };
    
    const promise = connection.invoke("Login",loginInfoModel);
    promise.then((response) => {
        if(response.success){
            loginSuccess();
        }
    });
}

function loginSuccess(){
    const invokePromise = connection.invoke("GetTableInfoList");
    invokePromise.then((resp) => handleTableList(resp));
}

function handleTableList(tableList){
    console.log(tableList);
    const container = document.getElementById('container');
    container.innerHTML = '';
    //console.log(sessionId);
   
    tableList.forEach((table,i) => {
        let takenSeatNum = 0;
        table.seats.forEach(seat => {
            if(!(seat.status === SeatStatus.Empty)){
                takenSeatNum++;
            }
        });
        container.innerHTML += `<div class ='tableInfo' onclick="joinTable(${table.id})">Table name: '${table.name}' seats: '${takenSeatNum}/${table.seats.length}' </div>`;
    });
}

function joinTable(tableId){
    window.open(`http://localhost:3000/table.html?sessionId=${sessionId}&tableId=${tableId}`,'','resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=900,height=500,left=0,top=0,status'); 
}

function findGetParameter(parameterName) {
    let result = null,
        tmp = [];
    location.search
        .substr(1)
        .split("&")
        .forEach(function (item) {
            tmp = item.split("=");
            if (tmp[0] === parameterName) result = decodeURIComponent(tmp[1]);
        });
    return result;
}