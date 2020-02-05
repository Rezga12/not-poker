export var GameEvent;
(function (GameEvent) {
    GameEvent["GameStart"] = "start";
})(GameEvent || (GameEvent = {}));
export var ServerEvent;
(function (ServerEvent) {
    ServerEvent["Connect"] = "connect";
    ServerEvent["Message"] = "message";
    ServerEvent["Close"] = "close";
})(ServerEvent || (ServerEvent = {}));
