
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/PokerHub")
    .configureLogging(signalR.LogLevel.Information)
    .build();

connection.start().then(() => {
    console.log("Connected Successfully");
    const invokePromise = connection.invoke("GetTableInfoList");
    invokePromise.then(handleTableList);
});

function handleTableList(tableList){
    console.log(tableList);
    
    const container = document.getElementById('container');
    container.innerHTML = '';
    tableList.forEach((table,i) => {
        container.innerHTML += `<div class ='tableInfo' onclick="joinTable()">Table name: '${table.name}' number of seats: '${table.seats.length}' </div>`; 
    });
}

function joinTable(){
    window.location.replace("./table.html");
}

