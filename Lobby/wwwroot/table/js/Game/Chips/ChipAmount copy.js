import { Chip } from "./Chip.js?v=rezo";
import { Resources } from "../Resources.js?v=rezo";
export class ChipAmount extends PIXI.Container {
    constructor(amount, seatIndex) {
        super();
        this.amounts = [1, 5, 25, 100, 500, 2500, 10000, 50000, 100000];
        this.chipTypePositions = [{ x: -33, y: -16.5 }, { x: -16.5, y: -33 }, { x: 0, y: -16.5 }, { x: -16.5, y: 0 }, { x: 0, y: -3 }, { x: -24, y: -4 }];
        this.labelTextStyle = new PIXI.TextStyle({ fill: 0xffffff, fontFamily: "Arial", fontSize: 20, fontStyle: "bold" });
        this.row = 0;
        this.col = 0;
        this.nextType = -1;
        this.setChips(amount);
        //this.pivot.set(this.width / 2, this.height / 2);
    }
    setChips(amount) {
        this.addlabel(amount);
        this.addNextChip(amount);
    }
    addlabel(amount) {
        var labelTextfield = new PIXI.Text(amount.toString(), this.labelTextStyle).setTransform(77, -12);
        labelTextfield.anchor.set(0.5, 0);
        var labelTextbg = new PIXI.Sprite(Resources.images.betAmountBG.texture).setTransform(-15, -13.5);
        this.addChild(labelTextbg, labelTextfield);
    }
    addNextChip(amount) {
        //console.log("addNextChip", amount)
        if (amount == 0) {
            return;
        }
        var crrentIndex = this.getAmountIndex(amount);
        var chip = new Chip(crrentIndex);
        this.addChild(chip);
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
