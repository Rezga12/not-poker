
export default class TableInfo{
    
    constructor(){
        this.container = document.getElementById('table-info');
    }
    
    displaySeatList(seatList){
        this.container.innerHTML = '';
        seatList.forEach(seat => {
            if(seat.status === 3){
                this.container.innerHTML += `
                    <div class="table-row table-row-unselected">
                        <div>${seat.player.name}</div>
                        <div>${seat.player.chipAmount}</div>
                    </div>`;
            }
        });
    }
}