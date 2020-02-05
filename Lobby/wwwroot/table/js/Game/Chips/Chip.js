import { Resources } from "../Resources.js?v=rezo";
export class Chip extends PIXI.Container {
    constructor(type) {
        super();
        this.label = new PIXI.Sprite(Resources.chipsTextures["chip_" + type + ".png"]);
        this.addChild(this.label);
    }
}
