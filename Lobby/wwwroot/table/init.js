import {
    Loader
} from "./Game/Loader.js?v=rezo4"
var loader;
document.body.onload = function () {
    loader = new Loader();
    loader.load();
};