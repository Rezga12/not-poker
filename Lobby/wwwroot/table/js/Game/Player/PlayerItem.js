import { Resources } from "../Resources.js";
import { Card } from "../Cards/Card.js";
import { PlayerSeatState } from "../../Constants/States.js";
export class PlayerItem extends PIXI.Container {
    constructor(props) {
        super();
        this.onPassiveOver = (ev) => {
            this.vacantLabel.alpha = 0.75;
        };
        this.onPassiveOut = (ev) => {
            this.vacantLabel.alpha = 1;
        };
        this.onPassiveClick = (ev) => {
            ev.stopPropagation();
            this.emit("passiveClick", this);
        };
        this.x = props[0];
        this.y = props[1];
        this.seatType = props[2];
        // type 0 - left, 1 -right
        var nameTextStyle = new PIXI.TextStyle({ fill: 0xd5d9f3, fontFamily: "Arial", fontSize: 20, fontStyle: "bold" });
        this.nameTextfield = new PIXI.Text("", nameTextStyle).setTransform(207 - this.seatType * 86, 28);
        this.nameTextfield.anchor.set(0.5, 0);
        var balanceTextfielStyle = new PIXI.TextStyle({ fill: 0x142614, fontFamily: "Arial", fontSize: 25, fontStyle: "bold" });
        this.balanceTextfield = new PIXI.Text("", balanceTextfielStyle).setTransform(209 - this.seatType * 89, 66);
        this.balanceTextfield.anchor.set(0.5, 0);
        this.avatar = new PIXI.Graphics().beginFill(0x000000).drawCircle(0, 0, 35);
        this.avatar.setTransform(80 + this.seatType * 170, 67);
        this.timerContainer = new PIXI.Container().setTransform(37 + this.seatType * 171, 25);
        this.occupiedLabel = new PIXI.Container();
        this.occupiedLabel.addChild(new PIXI.Sprite(Resources.images["playerPT" + this.seatType].texture), this.nameTextfield, this.balanceTextfield, this.timerContainer, this.avatar);
        this.vacantLabel = new PIXI.Sprite(Resources.images["playerBT" + this.seatType].texture).setTransform(34 - this.seatType * 27, 22);
        this.vacantLabel.interactive = true;
        this.emptyLabel = new PIXI.Sprite(Resources.images["playerEL" + this.seatType].texture).setTransform(34 - this.seatType * 27, 22);
        this.reservedText = new PIXI.Text("Reserved", { fill: 0xaeb5d6, fontFamily: "Arial", fontSize: 25, fontStyle: "bold" });
        this.loadingSign = new PIXI.Sprite(Resources.images["playerReservedLoading"].texture);
        this.reservedText.anchor.set(0.5, 0.5);
        if (this.seatType == 1) {
            this.loadingSign.setTransform(34 - this.seatType * 27 + 19, 22 + 18);
            this.reservedText.setTransform(34 - this.seatType * 27 + 180, 22 + 43);
        }
        else {
            this.loadingSign.setTransform(34 - this.seatType * 27 + 269, 22 + 18);
            this.reservedText.setTransform(34 - this.seatType * 27 + 107, 22 + 43);
        }
        this.cardContainer = new PIXI.Container().setTransform(37 - this.seatType * 27, -50);
        this.timer = new PlayerTimer();
    }
    setSeatState(seatCommand) {
        this.seatState = seatCommand.state;
        //debugger
        switch (seatCommand.state) {
            case PlayerSeatState.Empty:
                this.setStateEmpty();
                break;
            case PlayerSeatState.Vacant:
                this.setStateVacant();
                break;
            case PlayerSeatState.Occupied:
                this.setStateOccupied(seatCommand.data);
                break;
            case PlayerSeatState.Reserved:
                this.setStateReserved(seatCommand.data);
                break;
            default:
                console.log("unknown seat status " + seatCommand);
        }
    }
    startTimer(timeToAct, maxTimeToAct) {
        this.timerContainer.addChild(this.timer);
        this.timer.start(timeToAct, maxTimeToAct);
    }
    stopTimer() {
        this.timerContainer.removeChild(this.timer);
        this.timer.stop();
    }
    enableVacant() {
        this.vacantLabel.alpha = 1;
        this.vacantLabel.cursor = "pointer";
        this.vacantLabel.on("mouseover", this.onPassiveOver);
        this.vacantLabel.on("mouseout", this.onPassiveOut);
        this.vacantLabel.on("click", this.onPassiveClick);
        this.vacantLabel.on("touchstart", this.onPassiveClick);
    }
    disableVacant() {
        this.vacantLabel.cursor = "arrow";
        this.vacantLabel.off("mouseover");
        this.vacantLabel.off("mouseout");
        this.vacantLabel.off("click");
        this.vacantLabel.off("touchstart");
    }
    setStateEmpty() {
        this.cardContainer.removeChildren();
        this.disableVacant();
        this.removeChild(this.occupiedLabel);
        this.removeChild(this.vacantLabel);
        this.removeChild(this.loadingSign);
        this.removeChild(this.reservedText);
        this.addChild(this.emptyLabel);
    }
    setStateVacant() {
        this.cardContainer.removeChildren();
        this.enableVacant();
        this.removeChild(this.occupiedLabel);
        this.removeChild(this.emptyLabel);
        this.removeChild(this.loadingSign);
        this.removeChild(this.reservedText);
        this.addChild(this.vacantLabel);
    }
    setStateOccupied(player) {
        this.setPlayerState(player);
        this.setPlayerCards(player.holeCards);
        this.nameTextfield.text = player.name;
        this.removeChild(this.vacantLabel);
        this.removeChild(this.loadingSign);
        this.removeChild(this.reservedText);
        this.addChild(this.cardContainer, this.occupiedLabel);
    }
    setStateReserved(player) {
        this.cardContainer.removeChildren();
        this.disableVacant();
        this.removeChild(this.occupiedLabel);
        this.removeChild(this.vacantLabel);
        this.addChild(this.emptyLabel);
        this.addChild(this.loadingSign);
        this.addChild(this.reservedText);
    }
    setPlayerCards(cards) {
        this.cardContainer.removeChildren();
        
        if(cards.length === 2){
            for (let i = 0; i < cards.length; i++) {
                var e = new Card(cards[i]);
                e.x = i * 86 + 60;
                this.cardContainer.addChild(e);
            }
        }else{
            for (let i = 0; i < cards.length; i++) {
                var e = new Card(cards[i]);
                e.x = i * 24 + 60;
                this.cardContainer.addChild(e);
            }
        }
        
    }
    setPlayerState(player) {
        switch (player.playerState) {
            case PlayerState.SittingOut:
                this.occupiedLabel.alpha = 0.60;
                this.balanceTextfield.text = "Sitting Out";
                break;
            case PlayerState.Playing:
                this.occupiedLabel.alpha = 1;
                this.balanceTextfield.text = player.chipAmount;
                break;
            default:
                //debugger
                this.occupiedLabel.alpha = 1;
                this.balanceTextfield.text = player.chipAmount;
                break;
        }
    }
}
class PlayerTimer extends PIXI.Container {
    constructor() {
        super();
        this.maskContainer = new PIXI.Container();
        this.currentTime = 0;
        this.maxTime = 0;
        this.timeTick = () => {
            this.currentTime -= 16.6;
            if (this.currentTime < 0) {
                this.stop();
            }
            this.updateTime();
        };
        this.bg = new PIXI.Graphics().beginTextureFill({ texture: this.gradientCircle('#c45a1d', '#fd9a2a') }).drawRect(0, 0, 84, 84);
        // this.maskGR = new PIXI.Graphics().beginFill(5, 0xffffff).arc(0, 0, 44, 0.5 * Math.PI, 1.5 * Math.PI).setTransform(42, 42) as PIXI.Graphics;
        this.maskGR = new PIXI.Graphics().setTransform(42, 42);
        this.bg.mask = this.maskContainer;
        this.maskContainer.addChild(this.maskGR);
        this.addChild(this.bg, this.maskContainer);
        this.visible = false;
    }
    start(currentTime, maxTime) {
        if (!this.visible) {
            this.visible = true;
            this.currentTime = currentTime;
            this.maxTime = maxTime;
            this.updateTime();
            PIXI.Ticker.shared.add(this.timeTick);
        }
    }
    stop() {
        PIXI.Ticker.shared.remove(this.timeTick);
        this.visible = false;
    }
    updateTime() {
        var num = this.currentTime / this.maxTime;
        var a = 2 * num - 2.501; //(- 0.501 - 2 * num);
        this.maskGR.clear();
        this.maskGR.beginFill(0xffffff);
        this.maskGR.arc(0, 0, 100, Math.PI * -0.5, Math.PI * a);
        this.maskGR.lineTo(0, 0);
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
var PlayerState;
(function (PlayerState) {
    PlayerState[PlayerState["None"] = 0] = "None";
    PlayerState[PlayerState["WaitingNextHandToStart"] = 1] = "WaitingNextHandToStart";
    PlayerState[PlayerState["WaitingBigBlindToStart"] = 2] = "WaitingBigBlindToStart";
    PlayerState[PlayerState["Playing"] = 3] = "Playing";
    PlayerState[PlayerState["WaitingNextHandToSitOut"] = 4] = "WaitingNextHandToSitOut";
    PlayerState[PlayerState["WaitingBigBlindToSitOut"] = 5] = "WaitingBigBlindToSitOut";
    PlayerState[PlayerState["SittingOut"] = 6] = "SittingOut";
})(PlayerState || (PlayerState = {}));
;
