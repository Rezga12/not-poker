import { baseURL, soundExtension } from "./GameConfig.js";
export class Resources {
    ;
    static setupTextures() {
        Resources.chipsTextures = Resources.images.chipsSpriteSheet.spritesheet.textures;
        Resources.cardsTextures = Resources.images.cardsSpriteSheet.spritesheet.textures;
    }
}
Resources.imageManifest = {
    path: baseURL + "assets/images/",
    manifest: [
        { url: "table.png", name: "table" },
        { url: "playerPT0.png", name: "playerPT0" },
        { url: "playerPT1.png", name: "playerPT1" },
        { url: "playerBT0.png", name: "playerBT0" },
        { url: "playerBT1.png", name: "playerBT1" },
        { url: "playerEL0.png", name: "playerEL0" },
        { url: "playerEL1.png", name: "playerEL1" },
        { url: "playerEmpty.png", name: "playerEmpty" },
        { url: "playerReservedLoading.png", name: "playerReservedLoading" },
        { url: "dealer.png", name: "dealer" },
        { url: "betAmountBG.png", name: "betAmountBG" },
        { url: "betAmountSuffix.png", name: "betAmountSuffix" },
        { url: "chipsSpriteSheet.json", name: "chipsSpriteSheet" },
        { url: "cardsSpriteSheet.json", name: "cardsSpriteSheet" }
    ]
};
Resources.soundManifest = {
    path: baseURL + "assets/sounds/",
    manifest: [
        { name: "cardFlip", url: "cardFlip" + soundExtension },
    ]
};
