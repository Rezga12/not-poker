const SeatStatus = {
    None: 0,
    Empty : 1,
    Reserved : 2,
    Occupied : 3,
};

const url_string = window.location.href;
const url = new URL(url_string);
const sessionId = url.searchParams.get("sessionId");
const tableId = parseInt(url.searchParams.get("tableId"));

seats = [];


const connection = new signalR.HubConnectionBuilder()
    .withUrl("/PokerHub")
    .configureLogging(signalR.LogLevel.Information)
    .build();

connection.start().then(() => {
    console.log("Connected Successfully");
    getTableInfo();

    connection.on("TableInfoUpdate",  (tableInfo) => {
        console.log(tableInfo);
        renderTable(tableInfo);
    });
    
    connection.on("GameStartInfo", (startGameInfo) => {
        HandleGameStartInfo(startGameInfo);
    });
});

function HandleGameStartInfo(startGameInfo){
    
    const dealerNumber = startGameInfo.dealerSeatNumber - 1;
    const dealerSign = document.getElementById(`butt${dealerNumber}`);
    dealerSign.classList.remove('dealer-invisible');
    dealerSign.classList.add('dealer-visible');
}

function getTableInfo(){
    
    const tableInfoRequest = {
        "SessionId" : sessionId,
        "TableId" : tableId,
    };
    
    const connectedPromise = connection.invoke("JoinTable", tableInfoRequest);
}

let table = null;

function renderTable(tableInfo){
    table = tableInfo;
    const container = document.getElementById('container');
    const title = document.getElementById('title');
    //console.log();
    title.innerHTML = tableInfo.name;

    container.innerHTML = `<div class = 'row' id = 'row0'></div>`;
    let row = document.getElementById('row0');
    
    let playerSitting = false;
    
    
    tableInfo.seats.forEach((seat,i) => {
        if(i % 2 === 0 && i/2 > 0){
            container.innerHTML += `<div class = 'row' id = 'row${i/2}'></div>`;
            row = document.getElementById(`row${i/2}`);
        }

        row.innerHTML += `<div class = 'seat' id = 'seat_${i}'></div>`;
        const seatComponent = document.getElementById(`seat_${i}`);

        seatComponent.innerHTML += `<h3>Seat ${seat.number}</h3>`;
        seatComponent.innerHTML += `<h3 id = 'butt${i}' class ='dealer-invisible'>D</h3>`;
        switch (seat.status) {
            case SeatStatus.Empty:
                const request = {
                    "Number" : seat.number,
                    "TableId" : tableInfo.id,
                    "SessionId" : sessionId,
                };
                const str = JSON.stringify(request);
                if(tableInfo.isSitting){
                    seatComponent.innerHTML += `<h5>Empty :(</h5>`;
                }else{
                    seatComponent.innerHTML += `<Button onclick='sitHandler(${str})'>Sit</Button>`;
                }
                
                break;
            case SeatStatus.Reserved:
                
                seatComponent.innerHTML += `<h5>Reserved</h5>`;
                break;
            case SeatStatus.Occupied:
                seatComponent.innerHTML += `<div>
                                                <h5>${seat.player.name} is sitting</h5>
                                                <h6>Chips: ${seat.player.chipAmount}</h6>
                                            </div>`;
        }
        
        
    });
}

function sitHandler(request){
    console.log(request);
    
    const promise = connection.invoke("ReserveSeat",request);
    
    promise.then((reserveSeatResponseModel) => {showSitPopup(reserveSeatResponseModel);});
   
}

let seatNumber;

function showSitPopup(reserveSeatResponseModel){
    const popup = document.getElementById('popup');

    togglePopup(false);
    
    const amountLabel = document.getElementById('amount');
    amountLabel.innerText = table.minBuyIn;
    
    //popup.innerHTML += `<input id = 'range' type="range" min ='${table.minBuyIn}' value="${table.minBuyIn}" max='${table.maxBuyIn}' "/>`;
    const range = document.getElementById("range");
    range.max = table.maxBuyIn;
    range.min = table.minBuyIn;
    range.value = table.minBuyIn;
    
    seatNumber = reserveSeatResponseModel.seatNumber;
}

function changeHandler(value){
    const amountLabel = document.getElementById('amount');
    
    amountLabel.innerText = value;
    
}

function SitOkHandler(){

    const range = document.getElementById("range");
    const SitResponse = {
        "Result" : true,
        "BuyInAmount" : parseInt(range.value),
        "SeatNumber" : seatNumber,
        "TableId" : table.id,
        "SessionId" : sessionId,
    };

    const promise = connection.invoke("SitOnTable",SitResponse);

    togglePopup(true);
}

function togglePopup(dissapear){
    const popup = document.getElementById('popup');
    
    if(!dissapear){
        popup.classList.add('popup-visible');
        popup.classList.remove('popup-invisible');
    }else{
        
        popup.classList.add('popup-invisible');
        popup.classList.remove('popup-visible');
    }
}

function SitCancelHandler(){
    
    const cancelSitModel = {
        "SeatId" : seatNumber,
        "TableId" : table.id,
        "SessionId" : sessionId,
    };
    
    const promise = connection.invoke("CancelReservation",cancelSitModel);

    togglePopup(true);
}

