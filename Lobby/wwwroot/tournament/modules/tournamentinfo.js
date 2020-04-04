
export default class TournamentInfo{
    
    constructor(){
        this.container = document.getElementById('tournament-info');
        this.nameElement = document.getElementById('tournament-name');
        this.levelElement = document.getElementById('level-value');
        this.stakesElement = document.getElementById('stakes-value');
        this.anteElement = document.getElementById('ante-value');
        this.statusElement = document.getElementById('status');
        
        this.timerContainer = document.getElementById('timer-label');
        this.timerValue = document.getElementById('timer-value');
        this.timerTitle = document.getElementById('timer-title'); 
        this.playersToStart = document.getElementById('players-to-start');
        this.playersToStartValue = document.getElementById('pv');
        
        this.interval = -1;
        this.timeLeft = 0;
        
        this.tourneyStateEnum = {
            0: "None",
            1: "Announced",
            2: "Canceled",
            3: "Registering",
            4: "Seating",
            5: "Running",
            6: "Completed"
        };
    }
    
    addPair(key, value){
        this.container.innerHTML += `<div class="key">${key}<label class="value">${value}</label></div>`;
    }
    
    clearContainer(){
        this.container.innerHTML = '';
    }
    
    setName(name){
        this.nameElement.innerText = name;
    }
    
    setBuyIn(buyInAmount){
        this.buyInElement.innerText = buyInAmount;
    }
    
    setStatus(status){
        this.statusElement.innerText = this.tourneyStateEnum[status];
    }
    
    setLevel(level, stakes){
        this.levelElement.innerText = level;
        this.stakesElement.innerText = `${stakes.smallBlind} / ${stakes.bigBlind}`;
        this.anteElement.innerText = stakes.ante;
    }
    
    setTimer(info){
        console.log(info);
        if(info.startType === 1){
            this.timerContainer.style.display = 'none';
            this.playersToStart.style.display = 'block';
            this.playersToStartValue.innerText = `${info.numEntries} / ${info.maxPlayers}`;
        }else{
            this.playersToStart.style.display = 'none';
        }
        //if scheduled
        if(info.startType === 2 && info.timeLeft > 0) {
            if(info.state === 2 || info.state === 5 && !info.registerAvailable || info.state === 4){
                this.timerContainer.style.display = 'none';
                return;
            }
            
            this.time = info.timeLeft;
            this.setTime();

            if(this.interval === -1 && info.state === 3){
                this.interval = setInterval(this.setTime, 1000);
            }
        }

        if(info.state === 5 && info.registerAvailable){
            this.timerContainer.style.display = 'block';
            this.timerTitle.innerText = 'Till Late Registration Ends: ';

            this.time = info.lateRegistrationTimeLeft;
            this.setTime();

            if(this.interval === -1){
                console.log('late reg');
                this.interval = setInterval(this.setTime, 1000);
            }
        }

    }
    
    setTime = () => {
        this.time -= 1000;

        if(this.time <= 0){
            clearInterval(this.interval);
            this.interval = -1;
            this.timerContainer.style.display = 'none';
            return;
        }
        
        let seconds = Math.round(this.time / 1000);
        let minutes = Math.floor(seconds / 60);
        seconds -= minutes * 60;
        const hours = Math.floor(minutes / 60);
        minutes -= hours * 60;
        
        this.timerValue.innerText = `${hours}h ${minutes}m ${seconds}sec`;
    }
}