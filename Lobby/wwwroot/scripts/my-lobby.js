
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

function handleTableList(tableList) {
    
    const container = document.getElementById('container');

    container.innerHTML = '';
    
    tableList.forEach(table => {
        let activeCount = 0;
        let userSitting = false;
        table.seats.forEach(seat => {
            activeCount += seat.status !== 1 ? 1 : 0;
            if(seat.player.name === sessionId){
                userSitting = true;
            }
        });
        
        
        const markup = `<div class="list-item" id="table${table.id}" onclick="tableClickHandler(${table.id})">
                            <div class="list-item-item">${table.name}</div>
                            <div class="list-item-item">No Limit Texas Hold'em</div>
                            <div class="list-item-item">$${((table.smallBlindAmount)/100).toFixed(2)} / $${((table.bigBlindAMount)/100).toFixed(2)}</div>
                            <div class="list-item-item">${activeCount} / ${table.seats.length}</div>
                        </div>`;
        // console.log(table);
        
        container.innerHTML += markup;

        if(userSitting){
            //console.log();
            const id = `table${table.id}`;
            const element = document.getElementById(id);
            element.style.pointerEvents = 'none';
            element.style.opacity = '0.5';
        }
        
    });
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

let selectedTable = null;

const buttonBox = document.getElementById('play-spectate');
const play = document.getElementById('play-button');

function tableClickHandler(id){
    
    if(selectedTable === null){
        buttonBox.classList.remove('undisplayed');
    }
    
    if(selectedTable !== null && selectedTable.id === 'table' + id){
        joinTable(id);
    }else{
        if(selectedTable !== null){
            selectedTable.classList.remove('list-item-selected');
        }
        
        const table = document.getElementById('table' + id);
        table.classList.add('list-item-selected');
        selectedTable = table;
        
        play.onclick = (e) => {joinTable(id)};
    }
    
}


function joinTable(tableId){
    window.open(`table/index.html?username=${sessionId}&tableId=${tableId}`,'','resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=1200,height=800,left=0,top=0,status');
}
