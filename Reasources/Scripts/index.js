// Fantasy Golf - add/remove players from your team

let golfers = [
    "Scottie Scheffler",
    "Rory Mcilroy",
    "Cam Young",
    "Matt Fitzpatrick",
    "Wyndham Clark",
    "Russell Henly",
    "Chris Gotterup",
    "Tommy Fleetwood",
    "Sam Burns",
    "Collin Morikowa"
];

let team = [];

window.onload = function () {
    let golferList = document.getElementById("golferList");

    for (let i = 0; i < golfers.length; i++) {
        let golfer = golfers[i];

        let li = document.createElement("li");
        li.textContent = golfer + " ";

        let addBtn = document.createElement("button");
        addBtn.textContent = "Add to Team";

        addBtn.onclick = (function (name) {
            return function () {
                addToTeam(name);
            };
        })(golfer);

        li.appendChild(addBtn);
        golferList.appendChild(li);
    }
};

function addToTeam(golfer) {
    if (team.indexOf(golfer) !== -1) {
        alert(golfer + " is already on your team.");
        return;
    }
    team.push(golfer);

    let teamList = document.getElementById("myTeam");

    let li = document.createElement("li");
    li.id = "team-" + golfer;
    li.textContent = golfer + " ";

    let removeBtn = document.createElement("button");
    removeBtn.textContent = "Remove";
    removeBtn.onclick = function () {
        removeFromTeam(golfer);
    };
    li.appendChild(removeBtn);

    teamList.appendChild(li);
}

function removeFromTeam(golfer) {
    let index = team.indexOf(golfer);
    if (index === -1) {
        return;
    }
    team.splice(index, 1);

    let li = document.getElementById("team-" + golfer);
    if (li) {
        li.remove();
    }
}
