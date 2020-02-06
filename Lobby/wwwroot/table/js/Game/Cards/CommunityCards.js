import { Card } from "./Card.js";
import { CommunityAmount } from "../Chips/CommunityAmount.js";
export class Community extends PIXI.Container {
    constructor() {
        super();
        this.cardsContainer = new PIXI.Container().setTransform(734, 359);
        this.chipsContainer = new PIXI.Container().setTransform(734, 359);
        this.addChild(this.cardsContainer, this.chipsContainer);
    }
    update(info) {
        this.cardsContainer.removeChildren();
        for (let i = 0; i < info.windowCards.length; i++) {
            var e = new Card(info.windowCards[i]);
            e.x = i * 93;
            this.cardsContainer.addChild(e);
        }
        this.chipsContainer.removeChildren();
        for (let i = 0; i < info.pots.length; i++) {
            if (info.pots[i] > 0) {
                var amount = new CommunityAmount(info.pots[i]).setTransform(226, 147);
                this.chipsContainer.addChild(amount);
            }
            else {
                this.chipsContainer.removeChildren();
            }
        }
    }
}
