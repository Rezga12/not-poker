const checkbox_bb = document.getElementById('bb');
const checkbox_muck = document.getElementById('muck');
const checkbox_hand = document.getElementById('hand');


const states = [false, false, false];

function handleBBCheck(e) {
    standardCheckboxBehaviour(e, 0);
    const checked = states[0];
}

function handleMuckCheck(e) {
    standardCheckboxBehaviour(e, 1);
    const checked = states[1];
}

function handleHandCheck(e) {
    standardCheckboxBehaviour(e, 2);
    const checked = states[2];
}

function standardCheckboxBehaviour(element, stateIndex) {
    const svg = element.getElementsByTagName('svg')[0];

    if (states[stateIndex]) {
        states[stateIndex] = false;
        element.classList.add('my-checkbox-not-checked');
        element.classList.remove('my-checkbox-checked');
        //e.childNodes[0].classList.add('invisible');
        svg.classList.add('invisible');
    } else {
        states[stateIndex] = true;
        element.classList.remove('my-checkbox-not-checked');
        element.classList.add('my-checkbox-checked');
        //e.childNodes[0].classList.remove('invisible');
        svg.classList.remove('invisible');
    }
}