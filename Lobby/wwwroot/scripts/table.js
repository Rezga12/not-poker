const SeatStatus = {
    None: 0,
    Empty : 1,
    Reserved : 2,
    Occupied : 3,
};


const connection = new signalR.HubConnectionBuilder()
    .withUrl("/PokerHub")
    .configureLogging(signalR.LogLevel.Information)
    .build();

connection.start().then(() => {
    console.log("Connected Successfully");
    getTableInfo();
});



function getTableInfo(){
    const connectedPromise = connection.invoke("GetTableInfo", "Minnesota II");

    connectedPromise.then((result) => {
        console.log(result);
        renderTable(result);
    });
}

function renderTable(tableInfo){
    const container = document.getElementById('container');
    const title = document.getElementById('title');
    //console.log();
    title.innerHTML = tableInfo.name;

    container.innerHTML = `<div class = 'row' id = 'row0'></div>`;
    let row = document.getElementById('row0');

    tableInfo.seats.forEach((seat,i) => {
        if(i % 2 === 0 && i/2 > 0){
            container.innerHTML += `<div class = 'row' id = 'row${i/2}'></div>`;
            row = document.getElementById(`row${i/2}`);
        }

        row.innerHTML += `<div class = 'seat' name = '${i}' id = 'seat_${i}'></div>`;
        const seatComponent = document.getElementById(`seat_${i}`);

        seatComponent.innerHTML += `<h3>Seat ${seat.number}</h3>`;

        switch (seat.status) {
            case SeatStatus.Empty:
                seatComponent.innerHTML += `<Button>Sit</Button>`;
                break;
            case SeatStatus.Reserved:
                seatComponent.innerHTML += `<h5>Reserved</h5>`;
                break;
            case SeatStatus.Occupied:
                seatComponent.innerHTML += `<h5>${seat.player.name} is sitting</h5>`;
        }


    });
}


