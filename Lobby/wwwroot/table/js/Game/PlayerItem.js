import { Resources } from "./Player/Resources.js?v=rezo";
export class PlayerItem extends PIXI.Container {
    constructor(props) {
        super();
        this.onPassiveOver = (ev) => {
            this.passiveLabel.alpha = 0.75;
        };
        this.onPassiveOut = (ev) => {
            this.passiveLabel.alpha = 1;
        };
        this.onPassiveClick = (ev) => {
            this.emit("passiveClick", this);
        };
        this.x = props[0];
        this.y = props[1];
        this.type = props[2];
        var nameTextStyle = new PIXI.TextStyle({ fill: 0xd5d9f3, fontFamily: "Arial", fontSize: 20, fontStyle: "bold" });
        this.nameTextfield = new PIXI.Text("", nameTextStyle).setTransform(207 - this.type * 86, 28);
        this.nameTextfield.anchor.set(0.5, 0);
        var balanceTextfielStyle = new PIXI.TextStyle({ fill: 0x142614, fontFamily: "Arial", fontSize: 25, fontStyle: "bold" });
        this.balanceTextfield = new PIXI.Text("", balanceTextfielStyle).setTransform(209 - this.type * 89, 66);
        this.balanceTextfield.anchor.set(0.5, 0);
        this.activeLabel = new PIXI.Container();
        this.activeLabel.addChild(new PIXI.Sprite(Resources.images["playerPT" + this.type].texture), this.nameTextfield, this.balanceTextfield);
        this.passiveLabel = new PIXI.Sprite(Resources.images["playerBT" + this.type].texture).setTransform(7 + this.type * 27, 22);
        this.passiveLabel.interactive = true;
        this.passiveLabel.cursor = "pointer";
        this.passiveLabel.on("mouseover", this.onPassiveOver);
        this.passiveLabel.on("mouseout", this.onPassiveOut);
        this.passiveLabel.on("click", this.onPassiveClick);
        this.timer = new PlayerTimer().setTransform(37 + this.type * 171, 25);
    }
    updateState(seatState) {
        this.seatState = seatState;
        switch (seatState.status) {
            case SeatStatus.Empty:
                this.setStateEmpty();
                break;
            case SeatStatus.Reserved:
                break;
            case SeatStatus.Occupied:
                this.setStateOccupied();
                break;
            default:
                console.log("unknown seat status " + seatState.status);
        }
    }
    disable() {
        this.passiveLabel.cursor = "arrow";
        this.passiveLabel.off("mouseover");
        this.passiveLabel.off("mouseout");
    }
    setStateEmpty() {
        this.removeChild(this.activeLabel);
        this.addChild(this.passiveLabel);
    }
    setStateOccupied() {
        this.nameTextfield.text = this.seatState.player.name;
        this.balanceTextfield.text = this.seatState.player.chipAmount.toString();
        this.removeChild(this.passiveLabel);
        this.addChild(this.activeLabel);
    }
}
class PlayerTimer extends PIXI.Container {
    constructor() {
        super();
        this.maskContainer = new PIXI.Container();
        this.currentTime = 0;
        this.changeMaskAngle = () => {
            this.maskL.rotation += 0.01;
        };
        this.bg = new PIXI.Graphics().beginTextureFill({ texture: this.gradientCircle('#c45a1d', '#fd9a2a') }).drawRect(0, 0, 84, 84);
        this.maskR = new PIXI.Graphics().beginFill(5, 0xffffff).arc(0, 0, 44, 0.5 * Math.PI, 1.5 * Math.PI).setTransform(42, 42);
        this.maskL = new PIXI.Graphics().beginFill(5, 0xffffff).arc(0, 0, 44, 0.5 * Math.PI, 1.5 * Math.PI).setTransform(42, 42);
        this.bg.mask = this.maskContainer;
        this.maskContainer.addChild(this.maskR, this.maskL);
        this.addChild(this.bg, this.maskContainer);
        //setInterval(this.changeMaskAngle, 10);
        this.updateTime();
    }
    updateTime() {
        this.maskL.rotation = 180 * PIXI.DEG_TO_RAD;
    }
    gradientCircle(from, to) {
        let c = document.createElement("canvas");
        let ctx = c.getContext("2d");
        let grd = ctx.createLinearGradient(0, 0, 84, 84);
        grd.addColorStop(0, from);
        grd.addColorStop(1, to);
        ctx.beginPath();
        ctx.arc(42, 42, 42, 0, 2 * Math.PI);
        ctx.fillStyle = grd;
        ctx.fill();
        return PIXI.Texture.from(c);
    }
}
var SeatStatus;
(function (SeatStatus) {
    SeatStatus[SeatStatus["None"] = 0] = "None";
    SeatStatus[SeatStatus["Empty"] = 1] = "Empty";
    SeatStatus[SeatStatus["Reserved"] = 2] = "Reserved";
    SeatStatus[SeatStatus["Occupied"] = 3] = "Occupied";
})(SeatStatus || (SeatStatus = {}));
