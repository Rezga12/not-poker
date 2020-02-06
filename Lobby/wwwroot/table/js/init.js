import { Loader } from "./Game/Loader.js";
var loader;
document.body.onload = function () {
    loader = new Loader();
    loader.load();
};
