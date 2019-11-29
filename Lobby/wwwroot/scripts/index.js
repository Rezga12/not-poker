
const fetchPromise = fetch("/generateSession");
let sessionId = "";
fetchPromise.then((result) => {
    return result.json();
}).then((info) => {
    
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/PokerHub")
        .configureLogging(signalR.LogLevel.Information)
        .build();

    connection.start().then(() => {
        console.log("Connected Successfully");
        const invokePromise = connection.invoke("GetTableInfoList");
        invokePromise.then((resp) => handleTableList(resp));
        sessionId = info.id;
    });
});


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

