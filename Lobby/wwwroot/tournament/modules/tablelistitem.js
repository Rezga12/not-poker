import {createElement} from "./utils.js";

export default class TableListItem{
    
    constructor(tableInfoModel, selectHandler){
        this.infoModel = tableInfoModel;
        this.element = createElement(`
                    <div class="table-row table-row-unselected">
                        <div>${this.infoModel.name}</div>
                        <div>${this.infoModel.numPlayers}</div>
                        <div>${this.infoModel.maxStack}</div>
                        <div>${this.infoModel.minStack}</div>
                    </div>`);
        this.selected = false;
        this.element.addEventListener('click', () => {selectHandler(this)});
    }
    
    select(){
        if(!this.selected){
            this.element.classList.remove('table-row-unselected');
            this.element.classList.add('table-row-selected');
            this.selected = true;
        }
    }
    
    unselect(){
        if(this.selected){
            this.element.classList.remove('table-row-selected');
            this.element.classList.add('table-row-unselected');
            this.selected = false;
        }
    }
    
    setInfoModel(tableInfo){
        this.infoModel = tableInfo;
        this.element.innerHTML = `
            <div>${tableInfo.name}</div>
            <div>${tableInfo.numPlayers}</div>
            <div>${tableInfo.maxStack}</div>
            <div>${tableInfo.minStack}</div>
        `;
    }
}