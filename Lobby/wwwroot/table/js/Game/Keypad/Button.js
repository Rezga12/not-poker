export class Button extends PIXI.Container {
    constructor(name) {
        super();
        this.interactive = true;
        this.cursor = "pointer";
        var nameTextField = new PIXI.Text(name, { fill: 0x142614, fontFamily: "Arial", fontSize: 20, fontStyle: "bold" }).setTransform(50, 10);
        nameTextField.anchor.set(0.5, 0);
        var bg = new PIXI.Graphics().beginFill(0xffffff).drawRect(0, 0, 100, 50);
        this.addChild(bg, nameTextField);
    }
}
