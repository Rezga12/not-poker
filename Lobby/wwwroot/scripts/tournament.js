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

const tourneyStateEnum = {
    0: "None",
    1: "Announced",
    2: "Canceled",
    3: "Registering",
    4: "Seating",
    5: "Running",
    6: "Completed"
};

const username = findGetParameter("username");
const tournamentId = parseInt(findGetParameter("tournamentId"));
const tableId = findGetParameter("tableId");
const button = document.getElementById('button');
const reEntryButton = document.getElementById('re-entry-button');
const tournamentState = document.getElementById('tournament-state');

const tourneyName = document.getElementById('tourney-name');
const tourneyType = document.getElementById('tourney-type');
const startsIn = document.getElementById('starts-in');
const titleLabel = document.getElementById('title-label');

let interval = -1;
let time = 0;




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

connection.on("PlayerReassigned", (info) => {
    window.open(`table/index.html?username=${username}&tableId=${info.tableId}`,'',
        'resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=800,height=600,left=0,top=0,status');
});

connection.start().then(() => {
    requestTournamentInfo();
    if(tableId !== null){
        handleTableItemClick(tableId);
    }
    
    button.onclick = register;
    reEntryButton.addEventListener('click', () => {
        
        connection.invoke('TournamentReEnter',requestModel).then((result) => {
            console.log("reenter: ", result.success);
        });
    });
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
    
    if(tournament.state === 2){
        button.style.display = 'none';
    }
    else if(tournament.userRegistered){
        if(!tournament.unregisterAvailable){
            button.style.display = 'none';
        }
        
        button.innerText = "Unregister";
        button.classList.add("unregister");
        button.classList.remove("register");
        button.onclick = unregister;
    }else if(!tournament.registerAvailable){
        // register avaiable
        button.style.display = 'none';
    }
    
    tourneyName.innerText = tournament.name;
    
    tournamentState.innerText = `State: ${tourneyStateEnum[tournament.state]}`;
    
    // sit & go
    if(tournament.startType === 1){
        startsIn.innerText = `Players To Start: ${tournament.players.length}/${tournament.maxPlayers}`;
        tourneyType.innerText = 'Type: Sit & Go';
    }else{
        tourneyType.innerText = 'Type: Scheduled';
    }
    
    // scheduled
    if(tournament.startType === 2 && tournament.timeLeft > 0){
        time = tournament.timeLeft;
        setTime();
        if(interval === -1 && tournament.state === 3){
            interval = setInterval(setTime, 1000);
        }
            
        if(tournament.state !== 3){
            startsIn.style.display = 'none';
        }
    }
    
    if(tournament.state === 5){
        console.log(1);
        if(tournament.registerAvailable){
            startsIn.style.display = 'block';
            time = tournament.lateRegistrationTimeLeft;

            console.log(time);
            setTime();
            titleLabel.innerText = "Late Registration Time Remaining: ";
            if(interval === -1){
                interval = setInterval(setTime,1000);
            }
        }
        else  {
            startsIn.style.display = 'none';
        }
        
    }
    
    if(tournament.userCanReenter){
        reEntryButton.style.display = 'flex';
    }else{
        reEntryButton.style.display = 'none';
    }
    
}

function setTime(){
    time -= 1000;

    if(time <= 0){
        clearInterval(interval);
        interval = -1;
        startsIn.style.display = 'none';
        return;
    }
    
    let seconds = Math.round(time / 1000);
    let minutes = Math.floor(seconds / 60);
    seconds -= minutes * 60;
    const hours = Math.floor(minutes / 60);
    minutes -= hours * 60;
    
    const label = document.getElementById('label');
    label.innerText = `${hours}h ${minutes}m ${seconds}sec`;
    
    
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
    window.open(`table/index.html?username=${username}&tableId=${index}`,'',
        'resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=800,height=600,left=0,top=0,status');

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

