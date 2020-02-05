import { Game } from "./Game.js?v=rezo";
import { GameEvent } from "../Constants/Events.js?v=rezo";
import { Resources } from "./Resources.js?v=rezo";
export class Loader {
    constructor() {
        this.app = new PIXI.Application({ width: 1920, height: 862, transparent: true });
        this.scalableContent = new PIXI.Container();
        this.loaderMC = new PIXI.Container();
        this.onImagesComplete = (e) => {
            Resources.images = e.resources;
            window.onresize(new UIEvent("resize"));
            if (!this.soundsLoader.loading) {
                this.onFilesComplete();
            }
        };
        this.onSoundsComplete = (e) => {
            Resources.sounds = e.resources;
            if (!this.imagesLoader.loading) {
                this.onFilesComplete();
            }
        };
        this.onProgress = (e) => {
            var p = ((this.imagesLoader.progress + this.soundsLoader.progress) / 200);
            //console.log((this.imagesLoader.progress + this.soundsLoader.progress) / 200)
        };
        this.onError = (ev) => {
            console.log("FILE ERROR " + ev);
        };
        this.onStart = () => {
            this.scalableContent.removeChild(this.loaderMC);
            this.scalableContent.addChild(this.game);
            window.focus();
        };
        var viewportDiv = document.getElementById('viewport');
        this.app.view.setAttribute("id", "stage");
        viewportDiv.appendChild(this.app.view);
    }
    load() {
        this.scalableContent.addChild(this.loaderMC);
        this.app.stage.addChild(this.scalableContent);
        this.preload();
        this.loadManifests();
    }
    preload() {
    }
    handleFilesComplete() {
    }
    loadManifests() {
        this.loadImages();
        this.loadSounds();
    }
    loadImages() {
        this.imagesLoader = new PIXI.Loader();
        this.imagesLoader.concurrency = 3;
        this.imagesLoader.baseUrl = Resources.imageManifest.path;
        this.imagesLoader.onComplete.add(this.onImagesComplete);
        this.imagesLoader.add(Resources.imageManifest.manifest)
            .on("progress", this.onProgress)
            .on("error", this.onError);
        this.imagesLoader.load();
    }
    ;
    loadSounds() {
        this.soundsLoader = new PIXI.Loader();
        this.soundsLoader.concurrency = 3;
        this.soundsLoader.baseUrl = Resources.soundManifest.path;
        this.soundsLoader.onComplete.add(this.onSoundsComplete);
        this.soundsLoader.add(Resources.soundManifest.manifest)
            .on("progress", this.onProgress)
            .on("error", this.onError);
        this.soundsLoader.load();
    }
    onFilesComplete() {
        Resources.setupTextures();
        this.handleFilesComplete();
        this.loadGame();
    }
    loadGame() {
        this.game = new Game();
        this.game.on(GameEvent.GameStart, this.onStart);
        this.game.init();
    }
}
