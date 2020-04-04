
export default class PrizeInfo{
    constructor(){
        this.container = document.getElementById('prize-info');
        this.prizePoolVal = document.getElementById('total-prize-pool');
        this.EntriesNum = document.getElementById('entries-num');
        this.RebuysNum = document.getElementById('rebuy-num');
        this.AddOnNum = document.getElementById('add-on-num');
        this.placesPaidValue = document.getElementById('places-paid');
    }
    
    displayPrizeInfo(info){
        this.prizePoolVal.innerText = info.prizePool;
        this.EntriesNum.innerText = info.numEntries;
        this.AddOnNum.innerText = info.addOns;
        this.RebuysNum.innerText = info.reBuys;
        this.placesPaidValue.innerText = info.entries.length === 0 ? '-' : info.entries.length;
        
        
        this.container.innerHTML = '';
        info.entries.forEach(entry => {
            this.container.innerHTML += `
                        <div class="place-row">
                            <div class="place-item">${entry.place}</div>
                            <div class="place-item">${entry.money.toFixed(2)}$</div>
                        </div>`;
        })
    }
}