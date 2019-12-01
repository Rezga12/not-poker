

const markup = `<label>
                    Username
                <input type="text" id ='username'/>
                </label>

                <label>
                    Password
                    <input type="password" id="password"/>
                </label>
        
                <button onclick="login()">Log In</button>`;

const container = document.getElementById("container");

const promise = fetch('/login', {
    method : "GET",
    headers: {
        "Content-Type" : 'Application/json'
    },
});

promise.then((obj) => {
    return obj.json();
}).then((result) => {
    if(result.sessionExists){
        window.location.replace(`/lobby.html?sessionId=${result.id}`);
    }else{
        container.innerHTML = markup;
    }
});



function login(){
    const username = document.getElementById('username');
    const password = document.getElementById('password');
    
    const data = {
        "Username" : username.value
    };
    
    const promise = fetch('/login',{
        method : 'POST',
        headers: {
            "Content-Type" : 'Application/json'
        },
        body: JSON.stringify(data),
    });
    
    promise.then((obj) => {
        return obj.json();
    }).then((sessionInfo) => {
        if(sessionInfo.success){
            window.location.replace(`/lobby.html?sessionId=${sessionInfo.id}`);
        }else{
            alert("Username or password is incorrect");
            username.value = "";
            password.value = "";
        }
        
    });
}
