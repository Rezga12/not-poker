export var Modal;
(function (Modal) {
    const modal = document.getElementById('modal');
    const draggablePart = document.getElementById('header');
    var slider_modal;
    var modal_number;
    var thumb_modal;
    var min;
    var max;
    var drag = false;
    var lastX, lastY;
    var callback;
    draggablePart.addEventListener('mousedown', e => {
        drag = true;
        lastX = e.clientX;
        lastY = e.clientY;
    });
    window.onmouseup = (e) => {
        drag = false;
    };
    window.onmousemove = (e) => {
        if (drag) {
            const diffX = e.clientX - lastX;
            const diffY = e.clientY - lastY;
            modal.style.left = `${modal.getBoundingClientRect().x + diffX}px`;
            modal.style.top = `${modal.getBoundingClientRect().y + diffY}px`;
            lastX = e.clientX;
            lastY = e.clientY;
        }
    };
    var smallBlind, bigBlind, minBuyIn, maxBuyIn;
    function setParams(e) {
        smallBlind = e.smallBlindAmount;
        bigBlind = e.bigBlindAMount;
        minBuyIn = e.minBuyIn;
        maxBuyIn = e.maxBuyIn;
    }
    Modal.setParams = setParams;
    function show(confirmCallback, cancelcallback) {
        modal.classList.remove('modal-invisible');
        slider_modal = document.getElementById('my-slider-modal');
        slider_modal.max = maxBuyIn.toString();
        slider_modal.min = minBuyIn.toString();
        slider_modal.value = slider_modal.min;
        const stakes = document.getElementById('stakes');
        stakes.innerText = `$${(smallBlind / 100).toFixed(2)} - $${(bigBlind / 100).toFixed(2)} No Limit Hold'em`;
        thumb_modal = document.getElementById('my-thumb-modal');
        modal_number = document.getElementById('modal-number');
        min = document.getElementById('min');
        max = document.getElementById('max');
        slider_modal.addEventListener('mousemove', changeHandlerModal);
        slider_modal.addEventListener('mousedown', downHandlerModal);
        const close_button = document.getElementById('close-button');
        const cancel_button = document.getElementById('cancel-button');
        modal_number.addEventListener('change', modalInputChangeHandler);
        min.addEventListener('click', minHandler);
        max.addEventListener('click', maxHandler);
        min.addEventListener('touchstart', minHandler);
        max.addEventListener('touchstart', maxHandler);
        const offset = slider_modal.getBoundingClientRect().left - slider_modal.parentElement.parentElement.getBoundingClientRect().left;
        thumb_modal.style.cssText = `left: ${offset + (parseInt(slider_modal.value) - parseInt(slider_modal.min)) * (slider_modal.offsetWidth - 12) / (parseInt(slider_modal.max) - parseInt(slider_modal.min))}px`;
        modal_number.value = (parseInt(slider_modal.value) / 100).toFixed(2);
        close_button.onclick = () => {
            cancelcallback();
            modal.classList.add('modal-invisible');
        };
        cancel_button.onclick = () => {
            modal.classList.add('modal-invisible');
            cancelcallback();
        };
        var okButton = document.getElementById("ok-button");
        okButton.onclick = () => {
            confirmCallback(parseInt(slider_modal.value));
            modal.classList.add('modal-invisible');
        };
    }
    Modal.show = show;
    function changeHandlerModal(e) {
        const offset = e.target.getBoundingClientRect().left - e.target.parentElement.parentElement.getBoundingClientRect().left;
        thumb_modal.style.cssText = `left: ${offset + (e.target.value - e.target.min) * (e.target.offsetWidth - 12) / (parseInt(slider_modal.max) - parseInt(slider_modal.min))}px`;
        modal_number.value = (parseInt(slider_modal.value) / 100).toFixed(2);
    }
    function modalInputChangeHandler(e) {
        if (e.target.value === '' || parseFloat(e.target.value) * 100 < parseFloat(slider_modal.min)) {
            slider_modal.value = slider_modal.min;
        }
        else if (parseInt(e.target.value) * 100 > parseFloat(slider_modal.max)) {
            slider_modal.value = slider_modal.max;
        }
        else {
            slider_modal.value = (parseFloat(e.target.value) * 100).toFixed(2);
        }
        const offset = slider_modal.getBoundingClientRect().left - slider_modal.parentElement.parentElement.getBoundingClientRect().left;
        thumb_modal.style.cssText = `left: ${offset + (e.target.value - e.target.min) * (slider_modal.offsetWidth - 12) / (parseInt(slider_modal.max) - parseInt(slider_modal.min))}px`;
        modal_number.value = (parseInt(slider_modal.value) / 100).toFixed(2);
    }
    function downHandlerModal(e) {
        const newPos = e.clientX - e.target.getBoundingClientRect().x - thumb_modal.offsetWidth / 2;
        const oldPos = thumb_modal.getBoundingClientRect().x - e.target.getBoundingClientRect().x;
        const gap = (newPos - oldPos) / e.target.offsetWidth * e.target.max;
        e.target.value = parseInt(e.target.value) + gap;
        changeHandlerModal(e);
    }
    function minHandler(ev) {
        slider_modal.value = slider_modal.min;
        const offset = slider_modal.getBoundingClientRect().left - slider_modal.parentElement.parentElement.getBoundingClientRect().left;
        thumb_modal.style.cssText = `left: ${offset + parseInt(slider_modal.value) * (slider_modal.offsetWidth - 12) / parseInt(slider_modal.max)}px`;
        modal_number.value = (parseInt(slider_modal.value) / 100).toFixed(2);
        ev.stopPropagation();
        ev.preventDefault();
    }
    function maxHandler(ev) {
        slider_modal.value = slider_modal.max;
        const offset = slider_modal.getBoundingClientRect().left - slider_modal.parentElement.parentElement.getBoundingClientRect().left;
        thumb_modal.style.cssText = `left: ${offset + parseInt(slider_modal.value) * (slider_modal.offsetWidth - 12) / parseInt(slider_modal.max)}px`;
        modal_number.value = (parseInt(slider_modal.value) / 100).toFixed(2);
        ev.stopPropagation();
        ev.preventDefault();
    }
})(Modal || (Modal = {}));
