const body = document.getElementsByTagName("BODY")[0];



const modal = document.getElementById('modal');



let slider_modal, thumb_modal, modal_number, min, max;

function modal_show(smallBlind, bigBlind, minBuyIn, maxBuyIn) {

    modal.classList.remove('modal-invisible');

    const close_button = document.getElementById('close-button');
    const cancel_button = document.getElementById('cancel-button');

    slider_modal = document.getElementById('my-slider-modal');
    slider_modal.max = maxBuyIn;
    slider_modal.min = minBuyIn;
    slider_modal.value = slider_modal.min;

    const stakes = document.getElementById('stakes');
    stakes.innerText = `$${smallBlind} - $${bigBlind} No Limit Hold'em`;


    thumb_modal = document.getElementById('my-thumb-modal');
    modal_number = document.getElementById('modal-number');


    min = document.getElementById('min');
    max = document.getElementById('max');

    slider_modal.addEventListener('mousemove', changeHandlerModal);
    slider_modal.addEventListener('mousedown', downHandlerModal);



    modal_number.addEventListener('change', modalInputChangeHandler);

    min.addEventListener('click', minHandler);
    max.addEventListener('click', maxHandler);


    const offset = slider_modal.getBoundingClientRect().left - slider_modal.parentElement.parentElement.getBoundingClientRect().left;
    thumb_modal.style.cssText = `left: ${offset + (slider_modal.value - slider_modal.min) * (slider_modal.offsetWidth - 12) / (slider_modal.max-slider_modal.min)}px`;

    modal_number.value = slider_modal.value;

    close_button.addEventListener('click', e => {
        modal.classList.add('modal-invisible');
    });

    cancel_button.addEventListener('click', e => {
        modal.classList.add('modal-invisible');
    });

    const draggablePart = document.getElementById('header');

    draggablePart.addEventListener('mousedown', e => {
        drag = true;
        lastX = e.clientX;
        lastY = e.clientY;
    });

}

function changeHandlerModal(e) {
    const offset = e.target.getBoundingClientRect().left - e.target.parentElement.parentElement.getBoundingClientRect().left;

    thumb_modal.style.cssText = `left: ${offset + (e.target.value - e.target.min) * (e.target.offsetWidth - 12) / (slider_modal.max - slider_modal.min)}px`;
    modal_number.value = slider_modal.value;
}

function modalInputChangeHandler(e) {
    if (e.target.value === '') {
        slider_modal.value = 0;
    } else {
        slider_modal.value = e.target.value;
    }

    const offset = slider_modal.getBoundingClientRect().left - slider_modal.parentElement.parentElement.getBoundingClientRect().left;

    thumb_modal.style.cssText = `left: ${offset + (e.target.value - e.target.min) * (slider_modal.offsetWidth - 12) / (slider_modal.max - slider_modal.min)}px`;
    modal_number.value = slider_modal.value;

}

function downHandlerModal(e) {
    const newPos = e.clientX - e.target.getBoundingClientRect().x - thumb_modal.offsetWidth / 2;
    const oldPos = thumb_modal.getBoundingClientRect().x - e.target.getBoundingClientRect().x;
    const gap = (newPos - oldPos) / e.target.offsetWidth * e.target.max;


    e.target.value = parseInt(e.target.value) + gap;
    changeHandlerModal(e);
}

function minHandler() {
    slider_modal.value = slider_modal.min;

    const offset = slider_modal.getBoundingClientRect().left - slider_modal.parentElement.parentElement.getBoundingClientRect().left;

    thumb_modal.style.cssText = `left: ${offset + slider_modal.value * (slider_modal.offsetWidth - 12) / slider_modal.max}px`;
    modal_number.value = slider_modal.value;
}

function maxHandler() {
    slider_modal.value = slider_modal.max;

    const offset = slider_modal.getBoundingClientRect().left - slider_modal.parentElement.parentElement.getBoundingClientRect().left;

    thumb_modal.style.cssText = `left: ${offset + slider_modal.value * (slider_modal.offsetWidth - 12) / slider_modal.max}px`;
    modal_number.value = slider_modal.value;
}

let drag = false;
let lastX;
let lastY;


// window.onmouseup = (e) =>{
//     drag = false;
// };

// window.onmousemove = (e) => {
//     if(drag){
//         const diffX = e.clientX - lastX;
//         const diffY = e.clientY - lastY;
//         modal.style.left = `${modal.getBoundingClientRect().x + diffX}px`;
//         modal.style.top = `${modal.getBoundingClientRect().y + diffY}px`;
//         lastX = e.clientX;
//         lastY = e.clientY;
//     }
// };