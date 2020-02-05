import { Chip } from "./Chip.js?v=rezo";
import { Resources } from "../Resources.js?v=rezo";
export class ChipAmount extends PIXI.Container {
    constructor(amount) {
        super();
        this.amounts = [1, 5, 25, 100, 500, 2500, 10000, 50000, 100000];
        this.labelTextStyle = new PIXI.TextStyle({ fill: 0xffffff, fontFamily: "Arial", fontSize: 20, fontStyle: "bold" });
        this.row = 0;
        this.col = 0;
        this.nextType = -1;
        this.labelContainer = new PIXI.Container();
        this.chipsContainer = new PIXI.Container();
        this.addChild(this.labelContainer, this.chipsContainer);
    }
    setChips(amount) {
        this.addNextChip(amount);
        this.chipsContainer.pivot.set(this.chipsContainer.width / 2, this.chipsContainer.height / 2);
        //debugger
        this.addlabel(amount);
    }
    addlabel(amount) {
        var labelTextfield = new PIXI.Text("$" + (amount / 100).toFixed(2), this.labelTextStyle); //amount.toString()
        labelTextfield.anchor.set(0, 0.5);
        labelTextfield.x = this.chipsContainer.width / 2 + 10;
        var labelTextbg = new PIXI.Sprite(Resources.images.betAmountBG.texture);
        labelTextbg.y = -13.5;
        labelTextbg.scale.x = labelTextfield.x + labelTextfield.width + 10;
        var labelTextSuffix = new PIXI.Sprite(Resources.images.betAmountSuffix.texture);
        labelTextSuffix.x = labelTextbg.scale.x;
        labelTextSuffix.y = labelTextbg.y;
        //var .setTransform(-15, -13.5) as PIXI.Sprite;
        this.labelContainer.addChild(labelTextbg, labelTextSuffix, labelTextfield);
    }
    addNextChip(amount) {
        //console.log("addNextChip", amount)
        if (amount == 0) {
            return;
        }
        var crrentIndex = this.getAmountIndex(amount);
        var chip = new Chip(crrentIndex);
        this.chipsContainer.addChild(chip);
        if (this.nextType < 0) {
            this.nextType = crrentIndex;
        }
        else if (this.nextType != crrentIndex) {
            if (this.row < 4) {
                this.row++;
            }
            this.nextType = crrentIndex;
            this.col = 0;
        }
        else {
            this.col++;
        }
        // chip.x = 36 * this.row;
        // chip.y = -5 * this.col;
        // debugger
        chip.x = this.chipTypePositions[this.row].x;
        chip.y = this.chipTypePositions[this.row].y - 5 * this.col;
        this.addNextChip(amount - this.amounts[crrentIndex]);
    }
    getAmountIndex(amount) {
        for (let i = this.amounts.length - 1; i > -1; i--) {
            if (amount / this.amounts[i] >= 1) {
                return i;
            }
        }
        return -1;
    }
}
