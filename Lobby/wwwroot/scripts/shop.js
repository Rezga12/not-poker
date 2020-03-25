let username = findGetParameter('username');
let selectedItem = null;
let selectedItemId = 0;
let selectedItemPrice = 0;
const button = document.getElementById('button');
const amount = document.getElementById('amount');


let points = 0;

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/PokerHub")
    .configureLogging(signalR.LogLevel.Information)
    .build();

connection.start().then(async () => {
    const data = {
        SessionId: username,    
    };
    
    const shopInfo = await connection.invoke('GetShopItems', data);
    
    const container = document.getElementById('item-list');
    container.innerHTML = '';

    shopInfo.shopItems.forEach((item,i) => {
        const markup = `
                        <div class="list-item unselected" onclick="listItemClickHandler(this, ${item.price}, ${item.id})">
                            <div class="image">
                                <img src="${item.imageUrl}" />
                            </div>
                            <div class="desc-container">
                                <div class="title">${item.name}</div>
                                <div class="description">${item.description}</div>
                                <div class="price">Price: ${item.price}p</div>
                            </div>
                        </div>
                        `;
        container.innerHTML += markup;
    });
    
    amount.innerHTML = shopInfo.points;
    points = shopInfo.points;
    
    button.addEventListener('click', buy);
    
});

function listItemClickHandler(obj, price, id){
    if(!selectedItem){
        if(points >= price){
            button.classList.remove('disabled');
            button.classList.add('enabled')
        }else{
            button.classList.remove('enabled');
            button.classList.add('disabled');
        }
    }
    
    if(selectedItem){
        selectedItem.classList.remove('selected');
        selectedItem.classList.add('unselected');
    }
    
    selectedItem = obj;
    selectedItemId = id;
    selectedItemPrice = parseInt(price);
    obj.classList.add('selected');
    obj.classList.remove('unselected');

}


function findGetParameter(parameterName) {
    let result = null,
        tmp = [];
    location.search
        .substr(1)
        .split("&")
        .forEach(function (item) {
            tmp = item.split("=");
            if (tmp[0] === parameterName) result = decodeURIComponent(tmp[1]);
        });
    return result;
}

function buy(){
    const data = {
        SessionId: username,
        ItemId: parseInt(selectedItemId),
    };
    
    connection.invoke('BuyShopItem', data).then((result) => {
        amount.innerHTML = result.newBalance;
        points = parseInt(result.newBalance);
        
        if(points < selectedItemPrice){
            button.classList.remove('enabled');
            button.classList.add('disabled');
        }
    });
}