import { PlayerItem } from "./PlayerItem.js";
import { PlayerEvent } from "../../Constants/Events.js";
import { PlayerSeatState, SeatStatus } from "../../Constants/States.js";
export class Players extends PIXI.Container {
    constructor() {
        super();
        this.playerProps = [[0, 288, 1], [377, 0, 1], [1015, 0, 0], [1469, 288, 0], [1015, 554, 0], [377, 554, 1]];
        this.isUserSitting = false;
        this.playersItems = [];
        this.onPassiveClick = (ev) => {
            if (!this.isUserSitting) {
                this.emit(PlayerEvent.RequestSit, ev.seatID);
            }
        };
        this.createInstances();
    }
    update(tableInfo) {
        this.isUserSitting = tableInfo.isSitting;
        for (let i = 0; i < this.playersItems.length; i++) {
            this.SetPlayerItemState(this.playersItems[i], tableInfo.seats[i]);
            if ((i + 1) == tableInfo.playerToActSeatNumber) {
                this.playersItems[i].startTimer(tableInfo.timeToAct, tableInfo.maxTimeToAct);
            }
            else {
                this.playersItems[i].stopTimer();
            }
        }
        // if (tableInfo.playerToActSeatNumber > 0) {
        //     debugger
        //     this.setTimer(tableInfo.playerToActSeatNumber, tableInfo.timeToAct, tableInfo.maxTimeToAct);
        // }
    }
    // private setTimer(playerToActSeatNumber: number, timeToAct: number, maxTimeToAct: number) {
    //     this.playersItems[playerToActSeatNumber - 1].setTimer(timeToAct, maxTimeToAct);
    // }
    onUserLeave() {
        this.isUserSitting = false;
    }
    onUserSit() {
        this.isUserSitting = true;
    }
    SetPlayerItemState(playerItem, seatState) {
        var state = NaN;
        var data;
        switch (seatState.status) {
            case SeatStatus.Empty:
                state = this.isUserSitting ? PlayerSeatState.Empty : PlayerSeatState.Vacant;
                break;
            case SeatStatus.Occupied:
                data = seatState.player;
                state = PlayerSeatState.Occupied;
                break;
            case SeatStatus.Reserved:
                data = seatState.player;
                state = PlayerSeatState.Reserved;
                break;
        }
        playerItem.setSeatState({ state: state, data: data });
    }
    createInstances() {
        for (let i = 0; i < 6; i++) {
            var playerItem = new PlayerItem(this.playerProps[i]);
            playerItem.seatID = i + 1;
            playerItem.on("passiveClick", this.onPassiveClick);
            this.playersItems.push(playerItem);
            this.addChild(playerItem);
        }
    }
}
