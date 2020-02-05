import { PlayerItem } from "./PlayerItem.js?v=rezo";
export class Players extends PIXI.Container {
    constructor() {
        super();
        this.playerProps = [[0, 288, 1], [377, 0, 1], [1015, 0, 0], [1469, 288, 0], [1015, 554, 0], [377, 554, 1]];
        this.players = [];
        this.onPassiveClick = (ev) => {
            for (let i = 0; i < this.players.length; i++) {
                this.players[i].off("passiveClick");
                this.players[i].disable();
            }
            this.emit("requestSit", ev.seatID);
        };
        this.createInstances();
    }
    upDateSeats(seats) {
        for (let i = 0; i < this.players.length; i++) {
            this.players[i].updateState(seats[i]);
        }
    }
    createInstances() {
        for (let i = 0; i < 6; i++) {
            var playerItem = new PlayerItem(this.playerProps[i]);
            playerItem.seatID = i + 1;
            playerItem.on("passiveClick", this.onPassiveClick);
            this.players.push(playerItem);
            this.addChild(playerItem);
        }
    }
}
