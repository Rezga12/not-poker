import { ButtonEvent, GameEvent } from "../../Constants/Events.js";
export class Keypad extends PIXI.Container {
    constructor() {
        super();
        this.leaveTableBtn = document.getElementById('leave-table');
        this.foldBtn = document.getElementById('fold');
        this.callBtn = document.getElementById('call');
        this.checkBtn = document.getElementById('check');
        this.raiseBtn = document.getElementById('raise');
        this.betBtn = document.getElementById('bet');
        this.muckBtn = document.getElementById('muck-button');
        this.showBtn = document.getElementById('show-cards-button');
        this.SitOutNextHandCheckBox = document.getElementById('show-cards-button');
        this.slider = document.getElementById('my-slider');
        this.inputField = document.getElementById('number');
        this.onLeaveTable = (ev) => {
            this.emit(GameEvent.Keypad, ButtonEvent.LeaveTable);
            this.actionPanelVisible(false);
            ev.stopPropagation();
            ev.preventDefault();
        };
        this.onFold = (ev) => {
            this.emit(GameEvent.Keypad, ButtonEvent.Fold);
            this.actionPanelVisible(false);
            ev.stopPropagation();
            ev.preventDefault();
        };
        this.onCall = (ev) => {
            this.emit(GameEvent.Keypad, ButtonEvent.Call);
            this.actionPanelVisible(false);
            ev.stopPropagation();
            ev.preventDefault();
        };
        this.onRaise = (ev) => {
            const value = document.getElementById('my-slider').value;
            this.emit(GameEvent.Keypad, ButtonEvent.Raise, parseInt(value));
            this.actionPanelVisible(false);
            ev.stopPropagation();
            ev.preventDefault();
        };
        this.onBet = (ev) => {
            const value = document.getElementById('my-slider').value;
            this.emit(GameEvent.Keypad, ButtonEvent.Bet, parseInt(value));
            this.actionPanelVisible(false);
            ev.stopPropagation();
            ev.preventDefault();
        };
        this.onCheck = (ev) => {
            this.emit(GameEvent.Keypad, ButtonEvent.Check);
            this.actionPanelVisible(false);
            ev.stopPropagation();
            ev.preventDefault();
        };
        this.onMuck = (ev) => {
            this.emit(GameEvent.Keypad, ButtonEvent.Muck);
            this.actionPanelVisible(false);
            ev.stopPropagation();
            ev.preventDefault();
        };
        this.onShow = (ev) => {
            this.emit(GameEvent.Keypad, ButtonEvent.Show);
            this.actionPanelVisible(false);
            ev.stopPropagation();
            ev.preventDefault();
        };
        this.update = (isUserTurn) => {
            isUserTurn ? this.actionPanelVisible(true) : this.actionPanelVisible(false);
        };
        this.sliderChangeHandler = (ev) => {
            if (parseInt(ev.target.value) >= parseInt(ev.target.max)) {
                this.raiseBtn.innerText = 'ALL IN';
                this.betBtn.innerHTML = "ALL IN";
            }
            else {
                this.raiseBtn.innerText = 'RAISE';
                this.betBtn.innerHTML = "BET";
            }
        };
        this.inputChangeHandler = (ev) => {
            if (parseFloat(ev.target.value) * 100 > parseFloat(this.slider.max)) {
                this.slider.value = this.slider.max;
            }
            else if (parseFloat(ev.target.value) * 100 < parseFloat(this.slider.min)) {
                this.slider.value = this.slider.min;
            }
            else {
                this.slider.value = (parseFloat(ev.target.value) * 100).toFixed(2);
            }
        };
        this.actionPanelVisible(false);
        this.setupButtons();
    }
    setupButtons() {
        this.leaveTableBtn.addEventListener('click', this.onLeaveTable);
        this.foldBtn.addEventListener('click', this.onFold);
        this.callBtn.addEventListener('click', this.onCall);
        this.checkBtn.addEventListener('click', this.onCheck);
        this.raiseBtn.addEventListener('click', this.onRaise);
        this.betBtn.addEventListener('click', this.onBet);
        this.muckBtn.addEventListener('click', this.onMuck);
        this.showBtn.addEventListener('click', this.onShow);
        this.leaveTableBtn.addEventListener("touchstart", this.onLeaveTable);
        this.foldBtn.addEventListener("touchstart", this.onFold);
        this.callBtn.addEventListener("touchstart", this.onCall);
        this.checkBtn.addEventListener("touchstart", this.onCheck);
        this.raiseBtn.addEventListener("touchstart", this.onRaise);
        this.betBtn.addEventListener("touchstart", this.onBet);
        this.muckBtn.addEventListener("touchstart", this.onMuck);
        this.showBtn.addEventListener("touchstart", this.onShow);
        this.slider.addEventListener("input", this.sliderChangeHandler);
        this.inputField.addEventListener("keyup", this.inputChangeHandler);
    }
    actionPanelVisible(state) {
        const rangeRow = document.getElementById("range-row");
        const buttonRow = document.getElementById("button-row");
        const unknownRow = document.getElementById("unknown-row");
        const objectArray = [rangeRow, buttonRow, unknownRow];
        let apply;
        if (state) {
            apply = (element) => {
                //element.classList.remove('invisible');
                //element.style.pointerEvents = 'all';
                element.style.display = 'flex';
            };
        }
        else {
            apply = (element) => {
                //element.classList.add('invisible');
                //element.style.pointerEvents = 'none';
                element.style.display = 'none';
            };
        }
        objectArray.forEach(apply);
    }
    onUserTurn(e) {
        this.actionPanelVisible(true);
        if (!e.muckQuestion) {
            this.foldBtn.style.display = e.foldActionModel ? "flex" : "none";
            this.checkBtn.style.display = e.checkActionModel ? "flex" : "none";
            this.raiseBtn.style.display = e.raiseActionModel ? "flex" : "none";
            this.callBtn.style.display = e.callActionModel ? "flex" : "none";
            this.betBtn.style.display = e.betActionModel ? "flex" : "none";
            if (e.callActionModel) {
                const callAmount = document.getElementById('call-amount');
                const callText = document.getElementById('call-text');
                if (e.callActionModel.amountToCall >= e.chipAmount) {
                    callAmount.style.display = 'none';
                    callText.innerText = 'ALL IN';
                }
                else {
                    callAmount.style.display = 'flex';
                    callAmount.innerText = "$" + (e.callActionModel.amountToCall / 100).toFixed(2);
                    callText.innerText = 'CALL';
                }
            }
            this.muckBtn.style.display = "none";
            this.showBtn.style.display = "none";
            if (e.raiseActionModel || e.betActionModel) {
                const slider = document.getElementById('my-slider');
                const maxLabel = document.getElementById('max-val-label');
                const outputLabel = document.getElementById('output');
                const valueLabel = document.getElementById('number');
                const thumb = document.getElementById('my-thumb');
                var min = e.raiseActionModel ? e.raiseActionModel.minAmount : e.betActionModel.minAmount;
                var max = e.raiseActionModel ? e.raiseActionModel.maxAmount : e.betActionModel.maxAmount;
                slider.min = `${min}`;
                slider.max = `${max}`;
                slider.value = slider.min;
                maxLabel.innerText = "$" + (max / 100).toFixed(2);
                outputLabel.innerText = "$" + (min / 100).toFixed(2);
                valueLabel.value = ((min / 100).toFixed(2));
                const offset = slider.getBoundingClientRect().left - slider.parentElement.getBoundingClientRect().left;
                thumb.style.cssText = `left: ${offset + (parseInt(slider.value) - parseInt(slider.min)) * (slider.offsetWidth - 12) / (parseInt(slider.max) - parseInt(slider.min))}px`;
                outputLabel.style.cssText = `left: ${offset + (parseInt(slider.value) - parseInt(slider.min)) * (slider.offsetWidth - 6) / (parseInt(slider.max) - parseInt(slider.min))}px`;
                const sliderRow = document.getElementById('range-row');
                if (parseInt(slider.min) == parseInt(slider.max)) {
                    slider.min = "0";
                    this.raiseBtn.innerText = 'ALL IN';
                    this.betBtn.innerHTML = "ALL IN";
                }
                else {
                    this.raiseBtn.innerText = 'RAISE';
                    this.betBtn.innerHTML = "BET";
                }
                if (parseInt(slider.min) > parseInt(slider.max) || parseInt(slider.value) > parseInt(slider.max)) {
                    sliderRow.style.display = 'none';
                    this.raiseBtn.innerText = 'ALL IN';
                    this.betBtn.innerHTML = "ALL IN";
                }
                else {
                    this.raiseBtn.innerText = 'RAISE';
                    this.betBtn.innerHTML = "BET";
                    sliderRow.style.display = 'flex';
                }
            }
        }
        else {
            this.foldBtn.style.display = "none";
            this.checkBtn.style.display = "none";
            this.raiseBtn.style.display = "none";
            this.betBtn.style.display = "none";
            this.callBtn.style.display = "none";
            this.muckBtn.style.display = "flex";
            this.showBtn.style.display = "flex";
        }
    }
}
var SeatStatus;
(function (SeatStatus) {
    SeatStatus[SeatStatus["None"] = 0] = "None";
    SeatStatus[SeatStatus["Empty"] = 1] = "Empty";
    SeatStatus[SeatStatus["Reserved"] = 2] = "Reserved";
    SeatStatus[SeatStatus["Occupied"] = 3] = "Occupied";
})(SeatStatus || (SeatStatus = {}));
