
export default class ConnectedPlayer{
    
    constructor(username) {
        this.username = username;
        this.lobbyConnection = new signalR.HubConnectionBuilder()
            .withUrl("/PokerHub")
            .configureLogging(signalR.LogLevel.Information)
            .build();
        
        this.tableConnection = new signalR.HubConnectionBuilder()
            .withUrl("/PokerHub")
            .configureLogging(signalR.LogLevel.Information)
            .build();
        
        this.lobbyConnection.on("TournamentStart", this.handleTournamentStart);
        this.lobbyConnection.on("PlayerReassigned", this.handleReassignment);
        
        this.tableConnection.on("YourTurn", this.handleYourTurn);
        this.tableId = 0;
    }
    
    registerOnTournament(tournamentId){
        const model = {
            Username : this.username,
            TournamentId : tournamentId,
        };
        
        this.lobbyConnection.start().then(() => {
            this.lobbyConnection.invoke("JoinTournamentLobby", model).then((tournament) => {
                this.lobbyConnection.invoke("TournamentRegister", model).then(() => {
                    
                });
            });
        });
    }
    
    handleTournamentStart = (info) => {
        //tableid, tournamentid
        this.tableConnection.start().then(() => {
            const model = {
                SessionId : this.username,
                TableId : info.tableId,
            };
            
            this.tableConnection.invoke("JoinTable", model).then();
        });
        
        this.tableId = info.tableId;
        
    };
    
    handleYourTurn = (info) => {
        setTimeout(() => {

            const rand = Math.round(Math.random() * 10) % 2;

            if(info.muckQuestion){
                const model = {
                    TableId : this.tableId,
                    SessionId : this.username,
                    ActionType : 6,
                };

                if (rand === 1) {
                    model.ActionType = 7;
                }

                this.tableConnection.invoke("PlayerAction", model).then();
            }else{
                
                const model = {
                    TableId : this.tableId,
                    SessionId : this.username,
                    ActionType : 1,
                    Amount : info.chipAmount,
                };
                if(rand === 1){
                    if(info.raiseActionModel){
                        model.ActionType = 5;
                        model.Amount = info.raiseActionModel.maxAmount;
                    }else if(info.callActionModel){
                        model.ActionType = 3;
                        model.Amount = info.callActionModel.amountToCall;
                    }
                }
                this.tableConnection.invoke("PlayerAction", model).then();
            }
        },2000);
    };


    handleReassignment = (info) => {
        this.tableConnection.stop().then(() => {
            
        });

        this.tableConnection = new signalR.HubConnectionBuilder()
            .withUrl("/PokerHub")
            .configureLogging(signalR.LogLevel.Information)
            .build();

        this.tableConnection.on("YourTurn", this.handleYourTurn);

        
        this.handleTournamentStart(info);
        
    }
    
}