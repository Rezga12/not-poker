import ConnectedPlayer from "./player.js";

const button = document.getElementById('but');
button.onclick = () => startHandler();

function startHandler(){
    const input = document.getElementById("input-number");
    const number = parseInt(input.value);

    const username = document.getElementById("username").value;
    const connections = [];
    for(let i=0;i<number;i++){
        const connection = new signalR.HubConnectionBuilder()
            .withUrl("/PokerHub")
            .configureLogging(signalR.LogLevel.Information)
            .build();

        connection.start().then(() => {
            const data = {
                "SessionId" : username + i
            };
            connection.invoke("Login", data).then(response => {
                connection.stop().then(() => {
                  //  console.log("stopped");
                });
                
            }); 
        });
    }

    const tourneyConnection = new signalR.HubConnectionBuilder()
        .withUrl("/PokerHub")
        .configureLogging(signalR.LogLevel.Information)
        .build();

    tourneyConnection.start().then(() => {
        tourneyConnection.invoke("GetTournamentList").then(info => {
            const cont = document.getElementById("cont");
            cont.innerHTML = "";
            info.forEach(t => {
                cont.innerHTML += `<div id='t${t.id}'>${t.name}</div>`;
                document.getElementById(`t${t.id}`).onclick = () =>{
                    createTournamentConnections(t.id);
                }
            });
        });
    });
}

function createTournamentConnections(tId){
    const input = document.getElementById("input-number");
    const number = parseInt(input.value);
    const username = document.getElementById("username").value;
    for(let i=0;i<number;i++){
        const player = new ConnectedPlayer(username + i);    
        player.registerOnTournament(tId);
    }
}