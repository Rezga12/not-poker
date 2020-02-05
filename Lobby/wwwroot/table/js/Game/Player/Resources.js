import { baseURL, soundExtension } from "../GameConfig.js?v=rezo1";
export class Resources {
    ;
    static setupTextures() {
        //Resources.cardsTextures = Resources.images.cardsSpriteSheet.spritesheet!.textures;
    }
}
Resources.imageManifest = {
    path: baseURL + "assets/images/",
    manifest: [
        { url: "bg.jpg", name: "background" },
        { url: "table.png", name: "table" },
        { url: "playerPT0.png", name: "playerPT0" },
        { url: "playerPT1.png", name: "playerPT1" },
        { url: "playerBT0.png", name: "playerBT0" },
        { url: "playerBT1.png", name: "playerBT1" },
    ]
};
Resources.soundManifest = {
    path: baseURL + "assets/sounds/",
    manifest: [
        { name: "cardFlip", url: "cardFlip" + soundExtension },
    ]
};
