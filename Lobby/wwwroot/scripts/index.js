
const fetchPromise = fetch("/generateSession");
let sessionId = "";
let connection;
fetchPromise.then((result) => {
    return result.json();
}).then((info) => {

    sessionId = info.id;
    
    connection = new signalR.HubConnectionBuilder()
        .withUrl("/PokerHub")
        .configureLogging(signalR.LogLevel.Information)
        .build();

    connection.start().then(() => {
        console.log("Connected Successfully");
        login();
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
    
    const container = document.getElementById('container');
    container.innerHTML = '';
    //console.log(sessionId);
    tableList.forEach((table,i) => {
        container.innerHTML += `<div class ='tableInfo' onclick="joinTable()">Table name: '${table.name}' number of seats: '${table.seats.length}' </div>`; 
    });
}

function joinTable(){
    const win = window.open("./table.html?id=" + sessionId);
}

