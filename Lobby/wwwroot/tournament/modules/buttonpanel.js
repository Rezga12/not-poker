
export default class ButtonPanel{
    constructor(){
        this.watchButton = document.getElementById('watch');
        this.joinButton = document.getElementById('join');
        this.registerButton = document.getElementById('register');
        this.unregisterButton = document.getElementById('unregister');
        this.exitButton = document.getElementById('exit');
        this.reEnterButton = document.getElementById('re-enter');
    }
    
    updateButtonPositions(info){
        
        if(info.tables.length > 0){
            this.watchButton.style.display = 'flex';
        }else{
            this.watchButton.style.display = 'none';
        }
        
        if(info.userRegistered){
            this.registerButton.style.display = 'none';
            
            if(info.unregisterAvailable){
                this.unregisterButton.style.display = 'flex';
            }else{
                this.unregisterButton.style.display = 'none';
            }
            
            if(info.userCanReenter){
                this.reEnterButton.style.display = 'flex';
            }else{
                this.reEnterButton.style.display = 'none';
            }
            
            if(info.userTableId !== 0){
                this.joinButton.style.display = 'flex';
            }else{
                this.joinButton.style.display = 'none';
            }
            
        }else{
            if(info.registerAvailable){
                this.registerButton.style.display = 'flex';
            }else{
                this.registerButton.style.display = 'none';
            }
            this.reEnterButton.style.display = 'none';
            this.joinButton.style.display = 'none';
            this.unregisterButton.style.display = 'none';
        }
    }
    
    setWatchEvent(handler){
        this.watchButton.onclick = handler;
    }
    
    setJoinEvent(handler){
        this.joinButton.onclick = handler;
    }
    
    setRegisterEvent(handler){
        this.registerButton.onclick = handler;
    }
    
    setUnregisterEvent(handler){
        this.unregisterButton.onclick = handler;
    }
    
    setExitEvent(handler){
        this.exitButton.onclick = handler;
    }
    
    setReEnterEvent(handler){
        this.reEnterButton.onclick = handler;
    }
}