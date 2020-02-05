export var GameEvent;
(function (GameEvent) {
    GameEvent["GameStart"] = "start";
    GameEvent["Keypad"] = "keypad";
})(GameEvent || (GameEvent = {}));
export var ServerEvent;
(function (ServerEvent) {
    ServerEvent["Connect"] = "connect";
    ServerEvent["Message"] = "message";
    ServerEvent["TableInfoUpdate"] = "infoUpdate";
    ServerEvent["TableListUpdate"] = "TableListUpdate";
    ServerEvent["UserTurn"] = "YourTurn";
    ServerEvent["Close"] = "close";
})(ServerEvent || (ServerEvent = {}));
export var PlayerEvent;
(function (PlayerEvent) {
    PlayerEvent["RequestSit"] = "RequestSeat";
    PlayerEvent["ReserveSeat"] = "ReserveSeat";
    PlayerEvent["CancelReservation"] = "CancelReservation";
    PlayerEvent["LeaveTable"] = "LeaveTable";
    PlayerEvent["SitOnTable"] = "SitOnTable";
    PlayerEvent["PlayerAction"] = "PlayerAction";
})(PlayerEvent || (PlayerEvent = {}));
export var ButtonEvent;
(function (ButtonEvent) {
    ButtonEvent["Fold"] = "fold";
    ButtonEvent["Call"] = "call";
    ButtonEvent["Check"] = "check";
    ButtonEvent["Bet"] = "bet";
    ButtonEvent["Raise"] = "raise";
    ButtonEvent["Muck"] = "muck";
    ButtonEvent["Show"] = "show";
    ButtonEvent["LeaveTable"] = "leaveTable";
})(ButtonEvent || (ButtonEvent = {}));
