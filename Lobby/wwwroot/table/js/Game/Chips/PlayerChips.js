import { PlayerChipAmount } from "./PlayerChipAmount.js?v=rezo";
export class PlayerChips extends PIXI.Container {
    constructor() {
        super();
        this.betPositions = [{ x: 424, y: 475 }, { x: 696, y: 288 }, { x: 1123, y: 288 }, { x: 1492, y: 475 }, { x: 1123, y: 595 }, { x: 696, y: 595 }];
        this.betAmounts = [];
        this.setupBetAmounts();
        // var i = 0
        // var amount = new PlayerChipAmount(4526);
        // var p = this.betPositions[i];
        // amount.x = p.x;
        // amount.y = p.y;
        // this.addChild(amount);
    }
    update(seats) {
        // debugger
        for (let i = 0; i < seats.length; i++) {
            if (this.betAmounts[i].children.length > 0) {
                this.betAmounts[i].removeChildren();
            }
            if (seats[i].player.betAmount > 0) {
                // debugger;
                var amount = new PlayerChipAmount(seats[i].player.betAmount);
                this.betAmounts[i].addChild(amount);
            }
            else {
                // debugger;
                if (this.betAmounts[i].children.length > 0) {
                    this.betAmounts[i].removeChildren();
                }
            }
        }
    }
    setupBetAmounts() {
        for (let i = 0; i < this.betPositions.length; i++) {
            var betAmount = new PIXI.Container();
            var p = this.betPositions[i];
            betAmount.x = p.x;
            betAmount.y = p.y;
            this.addChild(betAmount);
            this.betAmounts.push(betAmount);
        }
    }
}
