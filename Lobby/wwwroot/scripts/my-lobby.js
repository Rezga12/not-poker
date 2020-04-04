
let sessionId = findGetParameter('sessionId');
let CashConnection;
let TournamentConnection;

const usernameField = document.getElementById('username');
const pointAmount = document.getElementById('point-amount');

const shopButton = document.getElementById('shop');

CashConnection = new signalR.HubConnectionBuilder()
    .withUrl("/PokerHub")
    .configureLogging(signalR.LogLevel.Information)
    .build();

CashConnection.start().then(() => {
    console.log("Connected Successfully");
    login();

    CashConnection.on("TableListUpdate",(tableList) => {
        handleTableList(tableList);
    });
    
    CashConnection.on("TournamentStart", (info) => {
        window.open(`/tournament/index.html?username=${sessionId}&tournamentId=${info.tournamentId}&tableId=${info.tableId}`,'',
            'resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=1200,height=800,left=0,top=0,status');
    });
    
    CashConnection.on("AchievementUnlocked", (achievement) => {
        console.log("achievement unlocked", achievement);
        pointAmount.innerText = achievement.points;
        getAchievements();
    });
    

    tournament.addEventListener('click', () => RequestTournaments());
    cashButton.addEventListener('click', () => requestTableList());

    shopButton.addEventListener('click', () => {
        window.open(`shop.html?username=${sessionId}`,'',
            'resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=900,height=600,left=0,top=0,status');
    })
});

function login(){
    const loginInfoModel = {
        "SessionId" : sessionId,
    };

    const promise = CashConnection.invoke("Login",loginInfoModel);
    promise.then((response) => {
        if(response.success){
            loginSuccess();
            getAchievements();
            
            usernameField.innerText = response.username;
            pointAmount.innerText = response.points;
        }
    });
}

const imgs = {
    "1" : "./assets/two_pairs.png",
    "2" : "./assets/three_of_a_kind.jpg",
};

function getAchievements(){
    const model = {
        sessionId : sessionId
    };
    
    CashConnection.invoke("GetAchievements", model).then((info) => {
        const container = document.getElementById('achievement-list');
        container.innerHTML = '';
        
        info.forEach(achievement => {
            const markup = `<div class="player-list-item ${achievement.level === 0 ? 'achievement-locked' : ''}">
                                <div class="item item-country">
                                    <img class='achievement-icon' src="${imgs[achievement.id]}" />
                                </div>
                                <div class="item item-player">${achievement.name}</div>
                                <div class="item-points">${achievement.reward}p</div>
                            </div>`;
            
            container.innerHTML += markup;
        });
    });
}

function loginSuccess(){
    const invokePromise = CashConnection.invoke("GetTableInfoList");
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

const tournament = document.getElementById('tournament');
const cashButton = document.getElementById('cash');

let selected = cashButton;

function joinTable(tableId){
    window.open(`table/index.html?username=${sessionId}&tableId=${tableId}`,'','resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=700,height=400,left=0,top=0,status');
}

function openTournament(tournamentId){
    window.open(`tournament/index.html?username=${sessionId}&tournamentId=${tournamentId}`,'','resizable=yes,location=no,menubar=no,scrollbars=yes,status=no,toolbar=no,fullscreen=no,dependent=no,width=1200,height=800,left=0,top=0,status');
}

function RequestTournaments(){
    selected.classList.remove('poker-option-button-selected');
    selected = tournament;
    selected.classList.add('poker-option-button-selected');
    CashConnection.invoke('GetTournamentList').then((tournamentList) => {
        HandleTournamentList(tournamentList);
    });
}

function requestTableList(){
    selected.classList.remove('poker-option-button-selected');
    selected = cashButton;
    selected.classList.add('poker-option-button-selected');
    CashConnection.invoke("GetTableInfoList").then(tableList => {
        handleTableList(tableList);
    });
}

function HandleTournamentList(tournamentList){
    const container = document.getElementById('container');

    container.innerHTML = '';
    
    console.log(tournamentList);
    
    tournamentList.forEach(tournament => {
        const markup = `<div class="list-item" onclick="openTournament(${tournament.id})">
                            <div class="list-item-item">${tournament.name}</div>
                            <div class="list-item-item">No Limit Texas Hold'em</div>
                            <div class="list-item-item">null</div>
                            <div class="list-item-item">null</div>
                        </div>`;

        container.innerHTML += markup;
    });

    
}
