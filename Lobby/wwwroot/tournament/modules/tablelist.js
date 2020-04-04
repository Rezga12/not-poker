import {createElement} from './utils.js'
import TableListItem from "./tablelistitem.js";
import TableInfo from "./tableinfo.js";

export default class TableList {
    
    constructor(){
        this.container = document.getElementById('table-list');
        this.container.innerHTML = '';
        this.currentList = [];
        this.selectedItem = null;
        this.elemDictionary = {};
        this.tableInfo = new TableInfo();
    }
    
    displayTableList(tableList){
        const set = new Set();
        tableList.forEach((table) => {
            set.add(table.id);
            if(table.id in this.elemDictionary){
                const listItem = this.elemDictionary[table.id];
                listItem.setInfoModel(table);
            }else{
                const listItem = new TableListItem(table, this.handleSelect);
                this.container.appendChild(listItem.element);
                this.elemDictionary[table.id] = listItem;
            }
        });

        Object.entries(this.elemDictionary).forEach(([key, value]) => {
            if(!set.has(value.infoModel.id)){
                value.element.remove();
                delete this.elemDictionary[key];
            }
        });
        
        if(this.selectedItem == null || !set.has(this.selectedItem.infoModel.id)){
            this.selectedItem = null;
            this.tableInfo.displaySeatList([]);
        }else{
            this.tableInfo.displaySeatList(this.selectedItem.infoModel.seats);
        }
    }
    
    clearList(){
        this.container.innerHTML = '';
    }
    
    handleSelect = (listItem) => {
        console.log(this);
        if(this.selectedItem !== null){
            this.selectedItem.unselect();
        }
        
        this.selectedItem = listItem;
        this.selectedItem.select();
        this.tableInfo.displaySeatList(this.selectedItem.infoModel.seats);
    }
}