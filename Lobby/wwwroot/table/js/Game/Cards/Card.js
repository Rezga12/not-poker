import { Resources } from "../Resources.js?v=rezo";
export class Card extends PIXI.Container {
    constructor(cardValue) {
        super();
        this.Suits = { 0: "back_black", 1: "D", 2: "C", 3: "H", 4: "S" };
        var cardname;
        if (cardValue.suit > 0) {
            var s = this.Suits[cardValue.suit];
            var r = cardValue.rank - 1;
            cardname = s + r + ".png";
        }
        else {
            cardname = this.Suits[0] + ".png";
        }
        this.addChild(new PIXI.Sprite(Resources.cardsTextures[cardname]));
    }
}
