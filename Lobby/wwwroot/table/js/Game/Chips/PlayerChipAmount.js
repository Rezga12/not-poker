import { ChipAmount } from "./ChipAmount.js?v=rezo";
export class PlayerChipAmount extends ChipAmount {
    constructor(amount) {
        super(amount);
        this.chipTypePositions = [{ x: 0, y: 0 }, { x: 33, y: 0 }, { x: 16.5, y: 16.5 }, { x: 0, y: 33 }, { x: 33, y: 33 }, { x: 16.5, y: 49.5 }];
        this.setChips(amount);
    }
}
