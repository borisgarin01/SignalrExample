document.getElementById("messages").style.display = 'none';

var connection = new signalR.HubConnectionBuilder()
    .withUrl("/chat")
    .build();

connection.start().catch(e => console.error(e.toString()));

document.getElementById("joinButton")
    .addEventListener("click", (e) => {
        const chatName = document.getElementById("inputChat").value;
        connection.invoke("JoinToChat", chatName).catch(e => console.log(e))
        document.getElementById("join").style.display = "none";
        document.getElementById("messages").style.display = "block";
        e.preventDefault();
    });

document.getElementById("sendButton")
    .addEventListener("click", (e) => {
        const chatName = document.getElementById("inputChat").value;
        const user = document.getElementById("inputUser").value;
        const message = document.getElementById("inputMessage").value;
        connection.invoke("SendMessage", chatName, user, message).catch(e => console.log(e))
        e.preventDefault();
    });

connection.on("ReceiveMessage", (message) => {
    const el = document.createElement("li");
    el.textContent = message;
    document.getElementById("messagesList").appendChild(el);
})