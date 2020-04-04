export default class Participants{
    constructor(){
        this.container = document.getElementById('participants');
    }
    
    updateData(info){
        this.container.innerHTML = '';
        if(info.state === 6){
            info.leaderBoard.forEach(award => {
                this.container.innerHTML += `
                    <div class="table-row table-row-unselected">
                        <div>${award.nickname}</div>
                        <div>${award.amount > 0 ? award.amount.toFixed(2) + "$" : '-'}</div>
                        <div>${award.place}</div>
                    </div>`;
            });
        }else{
            info.players.sort((a, b) => b.stack - a.stack);
            info.players.forEach(player => {
                this.container.innerHTML += `
                    <div class="table-row table-row-unselected">
                        <div>${player.name}</div>
                        <div>${player.stack > 0 ? player.stack : '-'}</div>
                        <div>-</div>
                    </div>`;
            });
        }
        
    }
}