const thumb = document.getElementById('my-thumb');
const slider = document.getElementById('my-slider');
const output = document.getElementById('output');
const input = document.getElementById('number');




const plus = document.getElementById('plus');
const minus = document.getElementById('minus');

plus.addEventListener('click', plusHandler);
minus.addEventListener('click', minusHandler);



input.value = slider.value;

slider.addEventListener('mousemove', changeHandler);
slider.addEventListener('mousedown', downHandler);
input.addEventListener('change', inputChangeHandler);

slider.addEventListener('mousedown', downHandler);

changeHandler(slider);


function changeHandler(e) {

    const offset = slider.getBoundingClientRect().left - slider.parentElement.getBoundingClientRect().left;

    thumb.style.cssText = `left: ${offset + (slider.value - slider.min) * (slider.offsetWidth - 12) / (slider.max - slider.min)}px`;
    output.style.cssText = `left: ${offset + (slider.value - slider.min) * (slider.offsetWidth - 6) / (slider.max - slider.min)}px`;
    output.innerText = "$" + (parseInt(slider.value) / 100).toFixed(2);
    input.value = (parseInt(slider.value) / 100).toFixed(2);

    if (slider.value === slider.max) {
        document.getElementById('max-val-label').classList.add('invisible');
    } else {
        document.getElementById('max-val-label').classList.remove('invisible');
    }
}

window.changeHandler = changeHandler;

function inputChangeHandler(e) {
    // if (e.target.value === '') {
    //     //     slider.value = 0;
    //     // } else {
    //     //     slider.value = e.target.value;
    //     // }
    changeHandler(e);
}


function downHandler(e) {
    const newPos = e.clientX - e.target.getBoundingClientRect().x - thumb.offsetWidth / 2;
    const oldPos = thumb.getBoundingClientRect().x - e.target.getBoundingClientRect().x;

    const gap = (newPos - oldPos) / e.target.offsetWidth * e.target.max;
    e.target.value = parseInt(e.target.value) + gap;
    changeHandler();
}


function plusHandler(e) {
    if (slider.disabled) {
        return;
    }
    const newVal = parseInt(slider.value) + 1;
    if (newVal <= parseInt(slider.max)) {
        slider.value = newVal;
        changeHandler();
    }
}

function minusHandler(e) {
    if (slider.disabled) {
        return;
    }
    const newVal = parseInt(slider.value) - 1;
    if (newVal >= parseInt(slider.min)) {
        slider.value = newVal;
        changeHandler();
    }
}


const gameContainer = document.getElementById('game-container');




window.onresize = e => {
    resize();
    changeHandler(slider);
};

function resize() {
    const stage = document.getElementById('stage');

    if (stage === null) {
        return;
    }

    if (gameContainer.offsetWidth / gameContainer.offsetHeight < 1920 / 862) {
        //stage.classList.add('align-width');

        stage.style.width = `${gameContainer.offsetWidth}px`;
        stage.style.height = `${gameContainer.offsetWidth * 862 / 1920}px`;

        //stage.classList.remove('align-height');
    } else {
        //stage.classList.add('align-height');
        //stage.classList.remove('align-width');
        stage.style.width = `${gameContainer.offsetHeight * 1920 / 862}px`;
        stage.style.height = `${gameContainer.offsetHeight}px`;
    }


    // console.log(`${gameContainer.offsetWidth} / ${gameContainer.offsetHeight}`);
}

let realMaxValue = 0;

function setSliderLimits(minValue, maxValue, step) {
    const slider = document.getElementById('my-slider');

    if (minValue > maxValue) {
        slider.min = 0;
        slider.max = maxValue;
        slider.value = slider.max;
        slider.disabled = true;
    } else {
        slider.min = minValue;
        slider.max = maxValue;
        slider.value = slider.min;
        slider.step = step;
        slider.disabled = false;
        slider.realMaxValue = maxValue;
    }

    changeHandler();

}