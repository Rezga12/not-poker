import { Resources } from "../Resources.js?v=rezo";
export class Dealer extends PIXI.Container {
    constructor() {
        super();
        this.positions = [{ x: 351, y: 508 }, { x: 712, y: 223 }, { x: 1049, y: 223 }, { x: 1533, y: 407 }, { x: 1074, y: 660 }, { x: 712, y: 660 }];
        this.currentIndex = -1;
        this.dealerChip = new PIXI.Sprite(Resources.images.dealer.texture);
    }
    update(seats) {
        this.currentIndex = this.getIndex(seats);
        if (this.currentIndex > 0) {
            this.addChild(this.dealerChip);
            var p = this.positions[this.currentIndex];
            this.setTransform(p.x, p.y);
        }
        else {
            this.removeChild(this.dealerChip);
        }
    }
    getIndex(seats) {
        for (let i = 0; i < seats.length; i++) {
            if (seats[i].isDealer) {
                return i;
            }
        }
        return -1;
    }
}
// Dealer three - x=351 y = 508
// Dealer four - x=712 y = 223
// Dealer five - x=1049 y = 223
// Dealer six - x=1533 y = 407
// Dealer one - x=1074 y = 660
// Dealer two - x=712 y = 660
