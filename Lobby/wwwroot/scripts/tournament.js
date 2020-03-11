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

const username = findGetParameter("username");
const tournamentId = parseInt(findGetParameter("tournamentId"));
const tableId = findGetParameter("tableId");
const button = document.getElementById('button');

const requestModel = {
    Username : username,
    TournamentId : tournamentId,
};

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/PokerHub")
    .configureLogging(signalR.LogLevel.Information)
    .build();

connection.on('TournamentInfoUpdate', (info) => {
    tournamentInfoUpdate(info);
});

connection.on("DisconnectedFromPokerRoom", () => {
   window.close(); 
});

connection.on("TournamentStart", info => {
    console.log("info: ", info);
    handleTableItemClick(info.tableId);
});

connection.start().then(() => {
    requestTournamentInfo();
    if(tableId !== null){
        handleTableItemClick(tableId);
    }
    
    button.onclick = register;
});

function register(){

    connection.invoke('TournamentRegister', requestModel).then((result) => {
        console.log("result", result.success);
    });

    button.onclick = unregister;
    button.innerText = "Unregister";
    button.classList.add("unregister");
    button.classList.remove("register");
}

function unregister(){
    connection.invoke('TournamentUnregister', requestModel).then(result => {
        console.log("result: ", result.success);
    });

    button.onclick = register;
    button.innerText = "Register";
    button.classList.add("register");
    button.classList.remove("unregister");
}

function tournamentInfoUpdate(tournament){
    console.log("tournament: ",tournament);
    updatePlayerList(tournament.players);
    updateTableList(tournament.tables);
    
    if(tournament.userRegistered){
        button.innerText = "Unregister";
        button.classList.add("unregister");
        button.classList.remove("register");
        button.onclick = unregister;
    }
}

function requestTournamentInfo(){
    
    connection.invoke("JoinTournamentLobby", requestModel).then(tournament => {
        tournamentInfoUpdate(tournament);
    });
}

function updateTableList(tableList){
    const container = document.getElementById('table-list');
    container.innerHTML = "";
    
    tableList.forEach((table, i)  => {
            const markup = `<div class="table-list-item" onclick="handleTableItemClick(${table.id})">
                                <div>${i+1}</div>
                                <div>${table.numPlayers}</div>
                                <div>${table.maxStack}</div>
                                <div>${table.minStack}</div>
                            </div>`;

            container.innerHTML += markup;
    });
    
}


function handleTableItemClick(index){
    window.open(`table/index.html?username=${username}&tableId=${index}`,'','resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=800,height=600,left=0,top=0,status');

}

function updatePlayerList(playerList){
    const playerListContainer = document.getElementById('player-list');
    
    playerListContainer.innerHTML = "";
    playerList.sort((a, b) => b.stack - a.stack);
    playerList.forEach(player => {
        const markup = `<div class="player-item">
                            <div>${player.name}</div>
                            <div>${player.stack === 0 ? "..." : player.stack}</div>
                        </div>`;
        
        playerListContainer.innerHTML += markup;
    });
}

