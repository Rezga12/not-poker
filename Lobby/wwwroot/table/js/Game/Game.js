import { GameEvent, ServerEvent, PlayerEvent, ButtonEvent } from "../Constants/Events.js";
import { Players } from "./Player/Players.js";
import { Connector } from "../Connector/Connector.js";
import { Keypad } from "./Keypad/Keypad.js";
import { Resources } from "./Resources.js";
import { Community } from "./Cards/CommunityCards.js";
import { Dealer } from "./Chips/Dealer.js";
import { PlayerChips } from "./Chips/PlayerChips.js";
import { Modal } from "./User/Modal.js";
export class Game extends PIXI.Container {
    constructor() {
        super();
        this.connector = new Connector();
        this.players = new Players();
        this.communityCards = new Community();
        this.keypad = new Keypad();
        this.dealer = new Dealer();
        this.playerChips = new PlayerChips();
        this.pokerHandRank = new PIXI.Text("");
        this.interval = -1;
        this.isUserRebuy = false;
        this.time = 0;
        this.combination = [
            'None',
            'High Card',
            'One Pair',
            'Two Pair',
            'Three Of A Kind',
            'Straight',
            'Flush',
            'Full House',
            'Four Of A Kind',
            'Straight Flush',
            'Royal Flush',
        ];
        this.onKeypadEvent = (event, data) => {
            switch (event) {
                case ButtonEvent.Fold:
                    this.onFold();
                    break;
                case ButtonEvent.Call:
                    this.onCall();
                    break;
                case ButtonEvent.Check:
                    this.onCheck();
                    break;
                case ButtonEvent.Raise:
                    this.onRaise(data);
                    break;
                case ButtonEvent.Bet:
                    this.onBet(data);
                    break;
                case ButtonEvent.Muck:
                    this.onMuck();
                    break;
                case ButtonEvent.Show:
                    this.onShow();
                    break;
                case ButtonEvent.LeaveTable:
                    this.onLeaveTable();
                    break;
            }
        };
        this.onConnect = (e) => {
            this.emit(GameEvent.GameStart);
            this.updateTable(e);
            Modal.setParams(e);
        };
        this.onTableInfoUpdate = (e) => {
            this.updateTable(e);
        };
        this.onUserTurn = (e) => {
            console.log("onUserTurn", e);
            this.keypad.onUserTurn(e);
        };
        this.onTableListpdate = (e) => {
            //debugger
        };
        this.onPlayerSeatRequest = (seatID) => {
            this.connector.send(PlayerEvent.ReserveSeat, { Number: seatID }, this.onPlayerSeatReserve);
        };
        this.onPlayerSeatReserve = (e) => {
            this.selectedSeatNumber = e.seatNumber;
            Modal.show(this.onSeatConfirm, this.onSeatCancel);
        };
        this.onSeatConfirm = (buyInAmount) => {
            this.connector.send(PlayerEvent.SitOnTable, { Result: true, BuyInAmount: buyInAmount, SeatNumber: this.selectedSeatNumber }, this.onUserSeatComplete);
        };
        this.onSeatCancel = () => {
            this.connector.send(PlayerEvent.CancelReservation, { SeatNumber: this.selectedSeatNumber }, this.onUserSeatComplete);
        };
        this.onUserSeatComplete = (e) => {
            console.log("onUserSeatComplete", e);
            if (e && e.success) {
                this.players.onUserSit();
            }
        };
        this.onUserLeaveComplete = (e) => {
            this.players.onUserLeave();
        };
    }
    init() {
        var table = new PIXI.Sprite(Resources.images.table.texture).setTransform(291, 177);
        this.pokerHandRank.anchor.set(0.5, 0.5);
        this.pokerHandRank.setTransform(1920 / 2, 500);
        // this.pokerHandRank.visible = false;
        this.players.setTransform(61, 123);
        this.players.on(PlayerEvent.RequestSit, this.onPlayerSeatRequest);
        this.keypad.on(GameEvent.Keypad, this.onKeypadEvent);
        this.connector.on(ServerEvent.Connect, this.onConnect);
        this.connector.on(ServerEvent.TableInfoUpdate, this.onTableInfoUpdate);
        this.connector.on(ServerEvent.TableListUpdate, this.onTableListpdate);
        this.connector.on(ServerEvent.UserTurn, this.onUserTurn);
        /*this.connector.on("OnStandUp", (info) => {
            
        });*/
        this.connector.login();
        this.addChild(table, this.dealer, this.playerChips, this.players, this.communityCards, this.keypad);
    }
    onFold() {
        this.connector.send(PlayerEvent.PlayerAction, { ActionType: 1 }, this.onUserFold);
    }
    onCheck() {
        this.connector.send(PlayerEvent.PlayerAction, { ActionType: 2 }, this.onUserCall);
    }
    onCall() {
        this.connector.send(PlayerEvent.PlayerAction, { ActionType: 3 }, this.onUserCall);
    }
    onBet(data) {
        this.connector.send(PlayerEvent.PlayerAction, { ActionType: 4, Amount: data, }, this.onUserRaise);
    }
    onRaise(data) {
        this.connector.send(PlayerEvent.PlayerAction, { ActionType: 5, Amount: data, }, this.onUserRaise);
    }
    onMuck() {
        this.connector.send(PlayerEvent.PlayerAction, { ActionType: 6 }, this.onUserRaise);
    }
    onShow() {
        this.connector.send(PlayerEvent.PlayerAction, { ActionType: 7 }, this.onUserRaise);
    }
    onLeaveTable() {
        this.connector.send(PlayerEvent.LeaveTable, {}, this.onUserLeaveComplete);
        window.close();
    }
    onUserFold() {
    }
    onUserCall() {
    }
    onUserRaise() {
    }
    updateTable(e) {
        console.log("onTableInfoUpdate", e);
        this.players.update(e);
        this.dealer.update(e.seats);
        this.playerChips.update(e.seats);
        this.communityCards.update(e);
        this.keypad.update(e.isUserTurn);
        this.updateWinnersContainer(e.winners);
        this.updatePokerHandRank(e.combination);
        

        const breakWindow = document.getElementById('break-window');

        const title = document.getElementById('break-window-title');
        const data = {
            TableId: parseInt(this.connector.getQueryVariable("tableId")),
            SessionId: this.connector.sessionID ,
        };


        this.isUserRebuy = e.isUserReBuy
        if(e.isBreak){
            title.innerText = 'Break...';
            const but = document.getElementById('add-on-button');
            but.style.display = e.isAddOnPossible ? 'flex' : 'none';
            breakWindow.style.display = 'flex';
            this.time = e.breakTimeRemaining;
            this.updateTime(this.time);
            but.addEventListener('click', ()=>{
                
                this.connector.connection.invoke("AddOn",data).then((info) => {
                    console.log("addOn: ", info.success);
                });
            });
            
            // start job
            if(this.interval === -1){
                this.interval = setInterval(() => {
                    this.time -= 1000;
                    console.log(this.time);
                    this.updateTime(this.time);
                },1000);
            }
            
        }
        else if(e.reBuy){
            const but = document.getElementById('add-on-button');
            title.innerText = "Re-Buy";
            
            but.style.display = 'none';
            breakWindow.style.display = 'flex';
            this.time = e.reBuyTime;
            const panel = document.getElementById('rebuy-panel');
            if(e.isUserReBuy){
                const cancel = document.getElementById('rebuy-cancel');
                const ok = document.getElementById('rebuy-ok');
                
                panel.style.display = 'flex';
                
                cancel.onclick = () => {
                    data.ReBuy = false;
                    this.connector.connection.invoke("ReBuy",data).then((info) => {
                        console.log("ReBuy: ", info.success);
                    });
                };
                
                ok.onclick = () => {
                    data.ReBuy = true;
                    this.connector.connection.invoke("ReBuy",data).then((info) => {
                        console.log("ReBuy: ", info.success);
                    });
                };
                
                
            }else{
                panel.style.display = 'none';
            }

            if(this.interval === -1){
                this.interval = setInterval(() => {
                    this.time -= 1000;
                    console.log(this.time);
                    this.updateTimeForRebuy(this.time);
                },1000);
            }
        }
        else{
            breakWindow.style.display = 'none';
            if(this.interval !== -1){
                clearInterval(this.interval);
                this.interval = -1;
            }
        }
    }
    
    updateTimeForRebuy(time){
        let seconds = Math.round(time / 1000);

        const label = document.getElementById('break-label');
        if(this.isUserRebuy){
            label.innerText = `time left for rebuy: ${seconds}s`;
        }else{
            label.innerText = `waiting for players to rebuy: ${seconds}s`;
        }
        
    }
    
    updateTime(time){
        let seconds = Math.round(time / 1000);
        const minutes = Math.floor(seconds / 60);
        seconds -= minutes * 60;
        
        const label = document.getElementById('break-label');
        label.innerText = `Break Will End in ${minutes}m ${seconds}sec`;
    }
    
    setGameState(state) {
    }
    updateWinnersContainer(winners) {
        const winnerCont = document.getElementById('winner-continer');
        winnerCont.innerHTML = '';
        winners.forEach((winner) => {
            const name = `<div>${winner}</div>`;
            winnerCont.innerHTML += name;
        });
    }
    updatePokerHandRank(index) {
        if (index == 0) {
            this.pokerHandRank.visible = false;
        }
        else {
            this.pokerHandRank.text = this.combination[index];
            this.pokerHandRank.visible = true;
        }
    }
}
