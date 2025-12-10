function Egy() {
    fetch("https://dog.ceo/api/breeds/image/random").then(r => r.json()).then(d => {
        document.getElementById("szo").innerText = "Kép url-je" + d.message;
    });
}
function Ketto() {
    fetch("https://uselessfacts.jsph.pl/api/v2/facts/random?language=en").then(r => r.json()).then(d => {
        document.getElementById("szoveg").innerText = d.text;
    });
}