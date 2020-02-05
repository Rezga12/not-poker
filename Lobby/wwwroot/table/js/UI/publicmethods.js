
function panelSetVisible(state){
    const rangeRow = document.getElementById("range-row");
    const buttonRow = document.getElementById("button-row");
    const unknownRow = document.getElementById("unknown-row");

    const objectArray = [rangeRow, buttonRow, unknownRow];
    let apply;

    if(state){
        apply = (element) => {
            element.classList.remove('invisible');
            element.style.pointerEvents = 'all';
        }
    }else{
        apply = (element) => {
            element.classList.add('invisible');
            element.style.pointerEvents = 'none';
        }
    }

    objectArray.forEach(apply);

    removeButtons();
}

function setEnabledAutoMuck(state){
    const checkboxDiv = document.getElementById('auto-muck-checkbox');
    const checkMark = document.getElementById('muck');

    setEnabledCheckbox(checkboxDiv, checkMark, state);
}

function setEnabledSitOutNextHand(state){
    const checkboxDiv = document.getElementById('sit-out-checkbox');
    const checkMark = document.getElementById('hand');

    setEnabledCheckbox(checkboxDiv, checkMark, state);
}

function setEnabledSitOutNextBB(state){
    const checkboxDiv = document.getElementById('sit-out-bb-checkbox');
    const checkMark = document.getElementById('bb');

    setEnabledCheckbox(checkboxDiv, checkMark, state);
}

function setEnabledCheckbox(checkboxDiv, checkMark, state){

    if(state){
        checkboxDiv.style.color = '#eaeaff';
        checkMark.classList.remove('my-checkbox-disabled');
        checkMark.classList.add('my-checkbox-not-checked');
        checkMark.classList.remove('my-checkbox-checked');

        checkMark.style.pointerEvents = 'all';
    }else{
        checkboxDiv.style.color = '#414e5c';
        checkMark.classList.add('my-checkbox-disabled');
        checkMark.classList.remove('my-checkbox-not-checked');
        checkMark.classList.remove('my-checkbox-checked');

        checkMark.style.pointerEvents = 'none';
    }
}

function setFoldButtonVisible(state){
    setButtonVisible(state, 'fold');
}

function setCallButtonVisible(state) {
    setButtonVisible(state, 'call');
}

function setRaiseButtonVisible(state) {
    setButtonVisible(state, 'raise');
}

function setCheckButtonVisible(state) {
    setButtonVisible(state, 'check');
}

function setMuckOptionsState(state) {
    const muck_button = document.getElementById('muck-button');
    const show_cards_button = document.getElementById('show-cards-button');

    if(state){
        muck_button.style.display = 'flex';
        show_cards_button.style.display = 'flex';
    }else{
        muck_button.style.display = 'none';
        show_cards_button.style.display = 'none';
    }
}



function setButtonVisible(state, id){
    const button = document.getElementById(id);
    if(state){
        button.style.display = 'flex';
    }else{
        button.style.display = 'none';
    }
}


function setCallValue(value){
    const callAmount = document.getElementById('call-amount');
    callAmount.innerText= value;
}


function leave() {
    console.log("leave");
}

document.getElementById('leave-table').addEventListener('click', (e) => {

});

// Raise value
const value = document.getElementById('my-slider').value;
